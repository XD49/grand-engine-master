# python sheet_crate.py <renders> <still wb7_side.jpg> <out.png>
import sys
from PIL import Image,ImageDraw,ImageFont
R,ST,O=sys.argv[1:4];f=lambda s:ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf',s);W=1540
cons=['Not seen in Unity yet. The two lower rows are Blender with back faces hidden, as Unity hides them.',
 'Two things on the crate changed: a 3 cm base board under it, and the dented lower edge is now straight.',
 'In the light test the crate also stands on its end and has no texture. Neither comes from the model: see the report.',
 'The base board uses the crate\'s back-wall texture. The texture file is unchanged, so it is still 73 px per metre, not 128.']
im=Image.new('RGB',(W,2330),(24,26,29));d=ImageDraw.Draw(im);d.text((20,14),'ART-CRATE-1: the supply crate is closed on every side',font=f(38),fill=(240,240,240));y=76
d.text((20,y),'Cons first',font=f(26),fill=(230,190,130));y+=38
for c in cons:d.text((20,y),'-  '+c,font=f(22),fill=(205,208,214));y+=31
def head(t):
    global y;y+=10;d.text((20,y),t,font=f(26),fill=(230,190,130));y+=42
head('What you saw (Coder 2\'s stills, Unity): it stands on its end, and you look into the open bottom')
s=Image.open(ST).convert('RGB');a=s.crop((330,270,560,400)).resize((760,430),1);b=s.crop((1180,270,1410,400)).resize((760,430),1);im.paste(a,(5,y));im.paste(b,(775,y));y+=436
d.text((20,y),'No lock light, enlarged',font=f(20),fill=(170,175,182));d.text((790,y),'Lock light, enlarged',font=f(20),fill=(170,175,182));y+=28
for h,p in(('Same pose in Blender: open bottom toward you','end'),('Lying as it should','flat')):
    head(h);
    for i,(k,n,l) in enumerate((('old','Old','day'),('new','New','day'),('old','Old, firelight','night'),('new','New, firelight','night'))):
        q=Image.open(f'{R}/{k}_{p}_{l}.png').convert('RGB').resize((380,298),1) if 0 else Image.open(f'{R}/{k}_{p}_{l}.png').convert('RGB').resize((760,595),1)
        q=q.crop((0,120,760,560)) if p=='flat' else q
        q=q.resize((380,round(q.height/2)),1) if p=='flat' else q.crop((40,0,420,595))
        im.paste(q,(5+i*383,y+30));d.text((14+i*383,y),n,font=f(20),fill=(170,175,182))
    y+=30+q.height
im.crop((0,0,W,y+14)).save(O);print(im.size,y)
