# FLAME LOOK: puts FlameSheet stills into one sheet: python tools/flame/sheet.py <stills dir> <out.png> "<title>"
import sys,os
from PIL import Image, ImageDraw, ImageFont
d=sys.argv[1]; out=sys.argv[2]; title=sys.argv[3] if len(sys.argv)>3 else ""
names=sorted({f.rsplit("_",2)[0] for f in os.listdir(d) if f.endswith(".png")}, key=lambda n:int(n.split("_")[0]))
sizes=names; whens=["day","night","blizzard"]; dists=["03m","10m"]
TW,TH=480,270; LW=150; HH=40
cols=[(w,dd) for w in whens for dd in dists]
img=Image.new("RGB",(LW+TW*len(cols),HH+TH*len(sizes)+30),(20,20,20)); dr=ImageDraw.Draw(img)
try: f=ImageFont.truetype("arial.ttf",22)
except: f=ImageFont.load_default()
dr.text((10,img.height-28),title,fill=(230,230,230),font=f)
for c,(w,dd) in enumerate(cols): dr.text((LW+c*TW+10,8),f"{w}  {dd[:2].lstrip('0')} m",fill=(230,230,230),font=f)
for r,s in enumerate(sizes):
    dr.text((10,HH+r*TH+TH//2-12),s.split("_",1)[1].replace("_"," ").capitalize(),fill=(230,230,230),font=f)
    for c,(w,dd) in enumerate(cols):
        p=os.path.join(d,f"{s}_{w}_{dd}.png")
        if os.path.exists(p): img.paste(Image.open(p).resize((TW,TH)),(LW+c*TW,HH+r*TH))
img.save(out); print(out, img.size)
