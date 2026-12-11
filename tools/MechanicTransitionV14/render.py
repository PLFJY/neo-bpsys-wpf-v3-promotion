"""Deterministic 3D-plane compositor for V14 D12/D13, in master frame coordinates.

One persistent Big texture; crop is in texture coordinates. All surfaces use
one camera and world unit. Alpha stays premultiplied through sampling/warps.
No business code, morph, image handoff, or whole-frame crossfade.
"""
import argparse
import json
import math
import subprocess
from pathlib import Path
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from inspect_assets import ROOT, ASSETS, OUT, read
from prepare import premultiply, unpremultiply, over

HERE=Path(__file__).resolve().parent
CFG=json.loads((HERE/'scene.json').read_text(encoding='utf-8'))
REG=json.loads((HERE/'calibration.json').read_text(encoding='utf-8'))
cv2.setNumThreads(6)

def smooth(t):
    t=np.clip(t,0,1)
    return float(t*t*t*(t*(t*6-15)+10))

def ease(f,a,b): return smooth((f-a)/(b-a))

def track(name,f):
    keys=CFG['tracks'][name]
    if f<=keys[0][0]: return keys[0][1]
    for (a,x),(b,y) in zip(keys,keys[1:]):
        if f<=b: return x+(y-x)*ease(f,a,b)
    return keys[-1][1]

def mix(a,b,t): return np.asarray(a)*(1-t)+np.asarray(b)*t

def native(name):
    v=REG['endpoints'][name]
    s=v['bigToNative']['scale']; p=np.array(v['bigToNative']['translate'])
    clip=np.array(v['visibleClip'],float)
    clip=(clip-np.tile(p,2))/s
    return s,p,clip

BP_S=CFG['bp']['width']/1440
BP_O=np.array(CFG['bp']['center'])-np.array([720,405])*BP_S
BPS,BPT,BPC=native('bp'); CTS,CTT,CTC=native('cutscene')
A=np.array(CFG['textureAnchor'],float)
ANCHOR=BP_O+(A*BPS+BPT)*BP_S
ZOOM=CFG['focus']['zoom']
FOCUS=ANCHOR-(np.array(CFG['focus']['screenAnchor'])-[960,540])/ZOOM
CT_S=CFG['cutscene']['closeWidth']/1440/ZOOM
CT_O=ANCHOR-(A*CTS+CTT)*CT_S
CT_CENTER=CT_O+np.array([720,405])*CT_S
WIDE_ZOOM=CFG['cutscene']['wideWidth']/1440/CT_S
WIDE_CAMERA=CT_CENTER-(np.array(CFG['cutscene']['wideCenter'])-[960,540])/WIDE_ZOOM

def geometry(f):
    focus=track('focus',f); lift=track('lift',f); land=track('land',f); wide=track('wide',f)
    camera={'center':mix(mix([960,540],FOCUS,focus),WIDE_CAMERA,wide).tolist(),
      'zoom':float((1-focus)+ZOOM*focus)*(1-wide)+WIDE_ZOOM*wide,
      'yaw':track('cameraYaw',f),'pitch':track('cameraPitch',f)}
    depth=CFG['characterDepth']*lift*(1-land)
    ratio=track('characterScale',f)
    actor_s=float(mix(BPS*BP_S,CTS*CT_S,ratio))
    anchor=ANCHOR+np.array([0,-5*lift*(1-land)])
    crop=mix(mix(BPC,[0,0,554,724],lift),CTC,track('targetCrop',f))
    return {'camera':camera,'actor':{'origin':(anchor-A*actor_s).tolist(),'scale':actor_s,'z':depth,'crop':crop.tolist()},
      'old':{'origin':(BP_O+[track('oldExit',f),0]).tolist(),'scale':BP_S,'z':0},
      'new':{'origin':(CT_O+[track('newEnter',f),0]).tolist(),'scale':CT_S,'z':0}}

def project(points,pose,camera):
    p=np.asarray(points,dtype=float)*pose['scale']+pose['origin']
    p=np.column_stack([p-np.array(camera['center']),np.full(len(p),pose.get('z',0))])
    yaw,pitch=np.deg2rad([camera['yaw'],camera['pitch']])
    ry=np.array([[math.cos(yaw),0,math.sin(yaw)],[0,1,0],[-math.sin(yaw),0,math.cos(yaw)]])
    rx=np.array([[1,0,0],[0,math.cos(pitch),-math.sin(pitch)],[0,math.sin(pitch),math.cos(pitch)]])
    p=p@(ry@rx).T
    focal=CFG['focalLength']; d=focal/(focal-p[:,2])*camera['zoom']
    return p[:,:2]*d[:,None]+[960,540]

def texture(name): return premultiply(read(name))

def split_foreground(clean,name):
    mask=np.zeros(clean.shape[:2]+(1,),np.float32)
    if name=='bp':
        mask[777:810,0:143]=1; mask[616:810,140:143]=1; mask[614:616,0:143]=1
    else:
        mask[:110]=1; mask[420:459,:362]=1; mask[110:810,359:362]=1
    return clean*(1-mask),clean*mask

class Movie:
    """Sequential lossless source access; representative frames use exact seeks."""
    def __init__(self,path,start,w,h):
        self.path=ROOT/path; self.start=start; self.w=w; self.h=h; self.proc=None; self.index=0
    def get(self,index):
        if self.proc is None or index!=self.index:
            self.close()
            cmd=['ffmpeg','-v','error','-ss',str(self.start+index/60),'-i',str(self.path),'-an','-vf','fps=60','-f','rawvideo','-pix_fmt','rgba','pipe:1']
            self.proc=subprocess.Popen(cmd,stdout=subprocess.PIPE,stderr=subprocess.DEVNULL)
            self.index=index
        data=self.proc.stdout.read(self.w*self.h*4)
        if len(data)!=self.w*self.h*4: raise RuntimeError('Unexpected source EOF: '+str(self.path))
        self.index+=1
        return premultiply(np.frombuffer(data,np.uint8).reshape(self.h,self.w,4))
    def close(self):
        if self.proc is not None:
            self.proc.terminate(); self.proc.wait(); self.proc=None

class Renderer:
    def __init__(self,width=1920):
        self.width=width; self.height=width*9//16; self.ratio=width/1920
        self.big=texture('mechanic-big.png')
        self.bp=texture('bp-clean-v2.png'); self.ct=texture('cutscene-clean-v2.png')
        self.reference_bp=texture('bp-native.png')
        self.reference_ct=texture('cutscene-native.png')
        # The native clean/reference pair lacks other players' talent icons.
        # Restore only their real foreground strips from the synchronized take.
        self.front=Movie(CFG['d14']['front'],CFG['d14']['frontSourceIn'],1440,810)
        self.back=Movie(CFG['d14']['backend'],CFG['d14']['baseSourceIn'],1080,810)
        first=self.front.get(0)
        self.supplement_rects=[(362,420,720,458),(0,771,720,810),(1050,754,1200,810)]
        for x,y,r,b in self.supplement_rects:
            self.ct[y:b,x:r]=first[y:b,x:r]
        self.bp_bg,self.bp_fg=split_foreground(self.bp,'bp')
        self.ct_bg,self.ct_fg=split_foreground(self.ct,'cutscene')
        # Small static camera background matches the existing director palette.
        yy,xx=np.mgrid[0:self.height,0:self.width].astype(np.float32)
        rr=np.sqrt(((xx/self.width-.73)/1.10)**2+((yy/self.height-.15)/1.15)**2)
        t=np.clip(rr/1.05,0,1)[:,:,None]
        theme=CFG.get('theme',{})
        stops=theme.get('backgroundStops')
        if stops:
            positions=[s['position'] for s in stops]
            bg=np.stack([np.interp(t[:,:,0],positions,[s['rgb'][c] for s in stops])/255 for c in range(3)],axis=2)
        else:
            rgb=theme.get('backgroundRgb',[[86,108,120],[32,49,59]])
            bg=mix(np.array(rgb[0])/255,np.array(rgb[-1])/255,t)
        self.background=np.concatenate([bg.astype(np.float32),np.ones((self.height,self.width,1),np.float32)],axis=2)
        self.font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',round(70*self.ratio))
        self.text=np.zeros((self.height,self.width,4),np.uint8)
        ti=Image.fromarray(self.text); td=ImageDraw.Draw(ti)
        title_color=tuple(CFG.get('theme',{}).get('textRgb',[242,245,246]))
        td.text((self.width/2,182*self.ratio),'与游戏内一致的天赋特质选择',font=self.font,fill=title_color,anchor='mm')
        self.title=premultiply(np.array(ti))

    def plane(self,img,pose,camera,crop=None):
        h,w=img.shape[:2]
        corners=np.float32([[0,0],[w,0],[w,h],[0,h]])
        dst=np.float32(project(corners,pose,camera)*self.ratio)
        H=cv2.getPerspectiveTransform(corners,dst)
        # Limit work to the projected quad, keeping source and alpha together.
        left=max(0,math.floor(dst[:,0].min())-2); right=min(self.width,math.ceil(dst[:,0].max())+2)
        top=max(0,math.floor(dst[:,1].min())-2); bottom=min(self.height,math.ceil(dst[:,1].max())+2)
        if right<=left or bottom<=top: return None
        sample=img
        if crop is not None:
            x,y,r,b=crop
            # Analytic pixel coverage avoids stair-stepping the moving texture clip.
            xs=np.clip(np.minimum(np.arange(w)+1,r)-np.maximum(np.arange(w),x),0,1)
            ys=np.clip(np.minimum(np.arange(h)+1,b)-np.maximum(np.arange(h),y),0,1)
            sample=img*(ys[:,None]*xs[None,:])[:,:,None]
        # Prefilter minified art continuously; never crossfade two images/LODs.
        if img is self.big:
            s=np.linalg.norm(dst[1]-dst[0])/w
            sig=.7*math.sqrt(max(0,1/(s*s)-1)/(1/(.44420531**2)-1))
            if sig>.06: sample=cv2.GaussianBlur(sample,(0,0),sig)
        H=np.array([[1,0,-left],[0,1,-top],[0,0,1]],float)@H
        warped=cv2.warpPerspective(sample,H,(right-left,bottom-top),flags=cv2.INTER_LINEAR)
        return left,top,warped

    def add(self,canvas,img,pose,camera,crop=None):
        p=self.plane(img,pose,camera,crop)
        if p:
            x,y,im=p; h,w=im.shape[:2]
            canvas[y:y+h,x:x+w]=over(im,canvas[y:y+h,x:x+w])

    def shadow(self,canvas,actor,board,camera,board_img):
        z=actor['z']
        if z<.5: return
        light=CFG['shadow']['lightSlope']
        pose={**actor,'z':0,'origin':(np.array(actor['origin'])+np.array(light)*z).tolist()}
        tex=np.zeros_like(self.big); tex[:,:,3]=self.big[:,:,3]
        p=self.plane(tex,pose,camera,actor['crop'])
        if p is None:return
        x,y,im=p; h,w=im.shape[:2]
        alpha=np.zeros((self.height,self.width),np.float32); alpha[y:y+h,x:x+w]=im[:,:,3]
        alpha=cv2.GaussianBlur(alpha,(0,0),max(.5,z*CFG['shadow']['softness']*camera['zoom']*self.ratio))
        receiver=self.plane(board_img,board,camera)
        if receiver:
            rx,ry,ri=receiver; rh,rw=ri.shape[:2]
            mask=np.zeros_like(alpha); mask[ry:ry+rh,rx:rx+rw]=ri[:,:,3]
            alpha*=mask
        else: return
        alpha*=CFG['shadow']['opacity']*min(1,z/35)
        canvas[:,:,:3]*=(1-alpha[:,:,None])

    def d14(self,f,canvas):
        k=f-1650; cfg=CFG['d14']
        front=self.front.get(k).copy(); back=self.back.get(k)
        # Recorded take has absent team-logo bindings. Preserve the accepted
        # native endpoint logos, using their real native pixels, not redrawing.
        for x,y,r,b in [(8,8,108,100),(1330,8,1420,100)]:
            front[y:b,x:r]=self.reference_ct[y:b,x:r]
        u=ease(f,*cfg['frontMove']); down=ease(f,*cfg['downshift']); ent=ease(f,*cfg['backendEnter'])
        wide_center=CFG['cutscene']['wideCenter']
        center=mix(wide_center,[cfg['frontCenter'][0],wide_center[1]],u)+[0,(cfg['frontCenter'][1]-wide_center[1])*down]
        width=CFG['cutscene']['wideWidth']*(1-u)+cfg['frontWidth']*u
        s=width/1440
        camera={'center':[960,540],'zoom':1,'yaw':0,'pitch':0}
        pose={'origin':(center-np.array([720,405])*s).tolist(),'scale':s,'z':0}
        self.add(canvas,front,pose,camera)
        center=[-560*(1-ent)+cfg['backendCenter'][0]*ent,wide_center[1]+(cfg['backendCenter'][1]-wide_center[1])*down]
        s=cfg['backendWidth']/1080
        self.add(canvas,back,{'origin':(np.array(center)-[540*s,405*s]).tolist(),'scale':s,'z':0},camera)
        opacity=ease(f,1674,1695)
        if opacity:self.add(canvas,self.title*opacity,{'origin':[0,0],'scale':1/self.ratio,'z':0},camera)

    def render(self,f):
        canvas=self.background.copy()
        g=geometry(min(f,1650)); camera=g['camera']; actor=g['actor']
        if f<1470:
            # A settled D11 handle in the approved geometry and exact business state.
            self.add(canvas,self.reference_bp,g['old'],camera)
        elif f>=1650:
            self.d14(f,canvas)
        else:
            if f<1580:
                self.add(canvas,self.bp_bg,g['old'],camera)
                self.shadow(canvas,actor,g['old'],camera,self.bp_bg)
            if f>=1530:
                self.add(canvas,self.ct_bg,g['new'],camera)
                self.shadow(canvas,actor,g['new'],camera,self.ct_bg)
            # Foreground UI is on its true canvas plane. A floating character
            # is in front; at contact it returns below the native name/header.
            if actor['z']>.05:
                if f<1580:self.add(canvas,self.bp_fg,g['old'],camera)
                if f>=1530:self.add(canvas,self.ct_fg,g['new'],camera)
                self.add(canvas,self.big,actor,camera,actor['crop'])
            else:
                self.add(canvas,self.big,actor,camera,actor['crop'])
                if f<1580:self.add(canvas,self.bp_fg,g['old'],camera)
                if f>=1530:self.add(canvas,self.ct_fg,g['new'],camera)
        return unpremultiply(canvas)[:,:,:3]

    def close(self): self.front.close(); self.back.close()

def video(renderer,start,end,path,png=False,output_dir=None):
    cmd=['ffmpeg','-v','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s',f'{renderer.width}x{renderer.height}','-r','60','-i','pipe:0',
      '-an','-vf','scale=in_range=full:out_range=tv:out_color_matrix=bt709','-c:v','libx264','-preset','slow','-crf','16','-pix_fmt','yuv420p',
      '-color_primaries','bt709','-color_trc','bt709','-colorspace','bt709','-color_range','tv','-movflags','+faststart',str(path)]
    proc=subprocess.Popen(cmd,stdin=subprocess.PIPE)
    frame_dir=(output_dir or OUT)/'frames'
    if png:frame_dir.mkdir(parents=True,exist_ok=True)
    try:
        for f in range(start,end):
            im=renderer.render(f)
            proc.stdin.write(im.tobytes())
            if png: Image.fromarray(im).save(frame_dir/f'{f:04d}.png')
            if (f-start)%30==0: print(f'{f}/{end}',flush=True)
    finally:
        proc.stdin.close(); proc.wait(); renderer.close()
    if proc.returncode: raise RuntimeError('Encoder failed')

def main():
    ap=argparse.ArgumentParser(); ap.add_argument('--width',type=int,default=1920)
    ap.add_argument('--frames',type=int,nargs='*'); ap.add_argument('--review',action='store_true')
    ap.add_argument('--png',action='store_true'); ap.add_argument('--geometry',action='store_true')
    ap.add_argument('--theme-json',type=Path); ap.add_argument('--output-dir',type=Path)
    args=ap.parse_args()
    if args.theme_json: CFG['theme']=json.loads(args.theme_json.read_text(encoding='utf-8'))
    output_dir=args.output_dir or OUT
    output_dir.mkdir(parents=True,exist_ok=True)
    r=Renderer(args.width)
    if args.geometry:
        (output_dir/'frame-geometry.json').write_text(json.dumps({'fps':60,'startFrame':1470,'frames':[{'frame':f,**geometry(f)} for f in range(1470,1651)]},indent=2))
    if args.frames:
        for f in args.frames:
            Image.fromarray(r.render(f)).save(output_dir/f'frame-{f:04d}.png')
        r.close()
    else:
        start,end=CFG['review' if args.review else 'transition']
        name='review-D11-D14' if args.review else 'transition-D12-D13'
        video(r,start,end,output_dir/(name+f'-{args.width}x{args.width*9//16}-60.mp4'),args.png,output_dir)

if __name__=='__main__':main()
