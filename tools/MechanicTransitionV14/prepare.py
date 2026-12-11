"""Calibrate a single BigImage against both real WPF frames; no image switching."""
from pathlib import Path
import json
import cv2
import numpy as np
from PIL import Image, ImageDraw
from inspect_assets import ROOT, ASSETS, OUT, read

def premultiply(rgba):
    a=rgba.astype(np.float32)/255
    a[:,:,:3]*=a[:,:,3:4]
    return a

def over(fg,bg):
    return fg+bg*(1-fg[:,:,3:4])

def unpremultiply(a):
    a=a.copy(); a[:,:,:3]/=np.maximum(a[:,:,3:4],1e-6)
    return np.uint8(np.clip(a*255+.5,0,255))

def warp(a,s,tx,ty,w,h):
    return cv2.warpAffine(a,np.float32([[s,0,tx],[0,s,ty]]),(w,h),flags=cv2.INTER_LINEAR)

def endpoint(big,clean,p,clip):
    h,w=clean.shape[:2]
    fg=warp(big,*p,w,h)
    x,y,r,b=clip
    mask=np.zeros((h,w,1),np.float32); mask[y:b,x:r]=1
    return over(fg*mask,clean)

def calibrate(big,native,clean,p,clip):
    x,y,r,b=clip; crop=(slice(y,b),slice(x,r)); n=native[crop]; c=clean[crop]
    def loss(v):
        s,tx,ty=v
        fg=warp(big,s,tx-x,ty-y,r-x,b-y)
        d=over(fg,c)-n
        return float(np.mean(d[:,:,:3]**2))
    best=loss(p)
    for steps in [[.0008,.3,.3],[.0002,.08,.08],[.00005,.02,.02],[.00001,.005,.005]]:
        for _ in range(80):
            changed=False
            for i,step in enumerate(steps):
                for sign in [-1,1]:
                    q=p.copy(); q[i]+=sign*step; l=loss(q)
                    if l<best:
                        p,best=q,l; changed=True
            if not changed: break
    return p,best

def main():
    OUT.mkdir(parents=True,exist_ok=True)
    big=premultiply(read('mechanic-big.png'))
    result={}
    for name,start,clip in [('bp',[.44428531,-52.781,609.501],[0,616,141,777]),('cutscene',[1.00387,-98.066,110.0566],[0,110,360,420])]:
        n=read(name+'-native.png'); c=read(name+'-clean-v2.png')
        np_,cp=premultiply(n),premultiply(c)
        # WPF's strongly minified Half bitmap is prefiltered. A scale-aware
        # sampler on the same Big texture reproduces that footprint.
        sigma=.7 if name=='bp' else 0
        sampled=cv2.GaussianBlur(big,(0,0),sigma) if sigma else big
        p,loss=calibrate(sampled,np_,cp,start,clip)
        composite=endpoint(sampled,cp,p,clip)
        Image.fromarray(unpremultiply(composite)).save(OUT/(name+'-reconstructed.png'))
        # Composite every reference on the same neutral grey for an honest alpha comparison.
        bg=np.ones_like(composite); bg[:,:,:3]=np.array([.16,.20,.23]);
        nr=unpremultiply(over(np_,bg))[:,:,:3]; cr=unpremultiply(over(composite,bg))[:,:,:3]
        delta=np.abs(cr.astype(float)-nr)
        x,y,r,b=clip; region=delta[y:b,x:r]
        result[name]={'bigToNative':{'scale':p[0],'translate':p[1:]},'visibleClip':clip,'minificationSigmaSourcePx':sigma,
          'clipRgbMeanAbsError255':float(region.mean()),'clipRgbP99AbsError255':float(np.percentile(region,99)),
          'wholeFrameRgbMeanAbsError255':float(delta.mean()),'loss':loss,
          'foreground':'Clean plate retains name strip, dividers, icons; actor clipped to measured native image viewport.'}
        Image.fromarray(np.uint8(np.clip(delta*8,0,255))).save(OUT/(name+'-difference-x8.png'))
        pad=12; x=max(0,x-pad); y=max(0,y-pad); r+=pad; b+=pad
        tiles=[nr[y:b,x:r],cr[y:b,x:r],np.uint8(np.clip(delta[y:b,x:r]*8,0,255))]
        scale=2 if name=='cutscene' else 3; tw=(r-x)*scale; th=(b-y)*scale
        sheet=Image.new('RGB',(tw*3,th+48),'#29343b'); d=ImageDraw.Draw(sheet)
        for i,(label,tile) in enumerate(zip(['Native WPF','Clean + single Big','Absolute difference x8'],tiles)):
            sheet.paste(Image.fromarray(tile).resize((tw,th)),(i*tw,48)); d.text((i*tw+12,15),label,fill='white')
        sheet.save(OUT/(name+'-endpoint-comparison.png'))
    reg=json.loads((OUT/'registration-initial.json').read_text())
    pts=[p for p in reg['points'] if p['inlier']]
    # Regions include the puppet and the red joystick; match identity beyond just the face.
    regions={'mechanic-head':[100,0,275,175],'mechanic-body':[120,150,320,350],
      'puppet-head':[315,15,455,175],'puppet-arm':[330,200,480,365],'remote-and-joystick':[65,235,245,345]}
    reg['regionChecks']={}
    for name,(x,y,r,b) in regions.items():
        pp=[p for p in pts if x<=p['big'][0]<=r and y<=p['big'][1]<=b]
        reg['regionChecks'][name]={'inliers':len(pp),'medianErrorHalfPx':float(np.median([p['error'] for p in pp]))}
    reg['endpoints']=result
    (OUT/'registration.json').write_text(json.dumps(reg,indent=2),encoding='utf-8')
    calibration={k:v for k,v in reg.items() if k!='points'}
    (Path(__file__).resolve().parent/'calibration.json').write_text(json.dumps(calibration,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'regions':reg['regionChecks'],'endpoints':result},indent=2))

if __name__=='__main__': main()
