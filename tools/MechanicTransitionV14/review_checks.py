"""Produce adjacent-frame contact sheets and measured handoff evidence."""
import json
import numpy as np
from PIL import Image,ImageDraw
from inspect_assets import OUT

pairs=[(1469,1470),(1502,1503),(1529,1530),(1579,1580),(1607,1608),(1611,1612),(1649,1650),(1650,1651)]
sheet=Image.new('RGB',(1440,len(pairs)*298),'#20282e'); draw=ImageDraw.Draw(sheet)
measurements=[]
for i,(a,b) in enumerate(pairs):
    aa=np.array(Image.open(OUT/'frames'/f'{a:04d}.png')).astype(float)
    bb=np.array(Image.open(OUT/'frames'/f'{b:04d}.png')).astype(float)
    delta=abs(aa-bb)
    measurements.append({'frames':[a,b],'rgbMeanAbsDifference255':float(delta.mean()),'rgbP99AbsDifference255':float(np.percentile(delta,99))})
    for j,(label,im) in enumerate([(str(a),aa),(str(b),bb),('Difference x8',np.clip(delta*8,0,255))]):
        sheet.paste(Image.fromarray(np.uint8(im)).resize((480,270)),(j*480,i*298+28))
        draw.text((j*480+8,i*298+8),label,fill='white')
sheet.save(OUT/'adjacent-frame-checks.jpg',quality=93)
(OUT/'adjacent-frame-measurements.json').write_text(json.dumps(measurements,indent=2))
print(json.dumps(measurements,indent=2))
