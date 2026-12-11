"""Measure real art and native endpoints. Outputs stay in .capture/delivery."""
from pathlib import Path
import json
import cv2
import numpy as np
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[2]
ASSETS = ROOT / '.capture/delivery/v14-mechanic-transition-assets'
OUT = ROOT / '.capture/delivery/v14-mechanic-transition'
OUT.mkdir(parents=True, exist_ok=True)

def read(name):
    return np.array(Image.open(ASSETS / name).convert('RGBA'))

def main():
    big, half = read('mechanic-big.png'), read('mechanic-half.png')
    sift = cv2.SIFT_create(nfeatures=8000, contrastThreshold=.015)
    kb, db = sift.detectAndCompute(cv2.cvtColor(big[:,:,:3],cv2.COLOR_RGB2GRAY), (big[:,:,3]>180).astype('uint8')*255)
    kh, dh = sift.detectAndCompute(cv2.cvtColor(half[:,:,:3],cv2.COLOR_RGB2GRAY), (half[:,:,3]>180).astype('uint8')*255)
    pairs = cv2.BFMatcher().knnMatch(db,dh,k=2)
    matches=[m for m,n in pairs if m.distance < .72*n.distance]
    src=np.float32([kb[m.queryIdx].pt for m in matches])
    dst=np.float32([kh[m.trainIdx].pt for m in matches])
    mat,inliers=cv2.estimateAffinePartial2D(src,dst,method=cv2.RANSAC,ransacReprojThreshold=1.5,maxIters=10000)
    good=inliers.ravel()>0
    # Explicitly constrain to a scale+translation; no rotation/shear in final mapping.
    a=[]; b=[]
    for (x,y),(u,v) in zip(src[good],dst[good]):
        a.extend([[x,1,0],[y,0,1]]); b.extend([u,v])
    scale,tx,ty=np.linalg.lstsq(a,b,rcond=None)[0]
    residual=np.linalg.norm(src*scale+[tx,ty]-dst,axis=1)
    registration={'bigToHalf':{'scale':float(scale),'translate':[float(tx),float(ty)],'rotation':0},
      'siftMatches':len(matches),'inliers':int(good.sum()),'inlierMedianErrorPx':float(np.median(residual[good])),
      'points':[{'big':p.tolist(),'half':q.tolist(),'error':float(e),'inlier':bool(g)} for p,q,e,g in zip(src,dst,residual,good)]}
    (OUT/'registration-initial.json').write_text(json.dumps(registration,indent=2),encoding='utf-8')
    mapped=cv2.warpAffine(big,np.float32([[scale,0,tx],[0,scale,ty]]),(560,622),flags=cv2.INTER_CUBIC)
    sheet=Image.new('RGB',(560*3,672),'#29343b'); draw=ImageDraw.Draw(sheet)
    for i,(name,im) in enumerate([('Half original',half),('Big registered',mapped),('50% overlay',((half.astype(float)+mapped)/2).astype('uint8'))]):
        tile=Image.fromarray(im); sheet.paste(tile,(560*i,50),tile); draw.text((560*i+12,15),name,fill='white')
    sheet.save(OUT/'registration-initial.png')
    for prefix in ['bp','cutscene']:
        native=read(prefix+'-native.png'); clean=read(prefix+'-clean-v2.png')
        delta=np.max(np.abs(native.astype(float)-clean),axis=2)
        n,labels,stats,cents=cv2.connectedComponentsWithStats((delta>8).astype('uint8'))
        print(prefix,sorted([s.tolist() for s in stats[1:] if s[4]>4],key=lambda x:-x[4])[:20])
        Image.fromarray(np.uint8(np.clip(delta*4,0,255))).save(OUT/(prefix+'-plate-difference.png'))
        kn,dn=sift.detectAndCompute(cv2.cvtColor(native[:,:,:3],cv2.COLOR_RGB2GRAY), (delta>8).astype('uint8')*255)
        pm=cv2.BFMatcher().knnMatch(db,dn,k=2)
        mm=[m for m,n in pm if m.distance<.7*n.distance]
        ss=np.float32([kb[m.queryIdx].pt for m in mm]); dd=np.float32([kn[m.trainIdx].pt for m in mm])
        nm,ni=cv2.estimateAffinePartial2D(ss,dd,method=cv2.RANSAC,ransacReprojThreshold=1)
        print(prefix,'big to native',nm,'inliers',int(ni.sum()))
    print(json.dumps({k:v for k,v in registration.items() if k!='points'},indent=2))

if __name__=='__main__': main()
