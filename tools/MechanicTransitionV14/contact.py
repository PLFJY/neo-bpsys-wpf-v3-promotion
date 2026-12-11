from pathlib import Path
from PIL import Image,ImageDraw
from inspect_assets import OUT

frames=[1440,1470,1486,1503,1518,1530,1548,1566,1582,1600,1612,1632,1649,1650,1695,1750]
sheet=Image.new('RGB',(1920,1192),(20,25,30))
draw=ImageDraw.Draw(sheet)
for i,f in enumerate(frames):
    row,col=divmod(i,4)
    im=Image.open(OUT/'frames'/f'{f:04d}.png').convert('RGB').resize((480,270))
    sheet.paste(im,(col*480,row*298+28))
    draw.text((col*480+8,row*298+8),str(f),fill='white')
sheet.save(OUT/'contact-sheet.png')
print(sheet.size,sheet.getpixel((700,550)))
