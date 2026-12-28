from PIL import Image, ImageDraw, ImageFont
import os
S=2; W=1080
f=lambda z,b=False: ImageFont.truetype("C:/Windows/Fonts/"+("segoeuib.ttf" if b else "segoeui.ttf"), z*S)
BG=(24,28,33); TILE=(38,44,51); CUTT=(31,34,38); INK=(238,240,242); DIM=(168,176,184); WARM=(255,170,84); COLD=(134,190,226); RED=(232,98,84)
H=2470
im=Image.new("RGB",(W*S,H*S),BG); d=ImageDraw.Draw(im)
def T(x,y,t,z,c=INK,b=False): d.text((x*S,y*S),t,font=f(z,b),fill=c)
def wrap(t,z,w,b=False):
    out=[""]
    for k in t.split():
        n=(out[-1]+" "+k).strip()
        if d.textlength(n,font=f(z,b))<=w*S: out[-1]=n
        else: out.append(k)
    return out
def P(x,y,t,z,w,c=INK,b=False,lh=1.28):
    for l in wrap(t,z,w,b): T(x,y,l,z,c,b); y+=z*lh
    return y
class I:   # icons in a 100x100 box
    def __init__(s,x,y,c): s.x,s.y,s.c=x,y,c
    def q(s,p): return [((s.x+a)*S,(s.y+b)*S) for a,b in p]
    def poly(s,p,c=None): d.polygon(s.q(p),fill=c or s.c)
    def line(s,p,w=5,c=None): d.line(s.q(p),fill=c or s.c,width=w*S,joint="curve")
    def ell(s,a,b,e,g,c=None,o=None,w=5): d.ellipse([v*S for v in (s.x+a,s.y+b,s.x+e,s.y+g)],fill=c,outline=o,width=w*S)
    def rect(s,a,b,e,g,c=None,r=5): d.rounded_rectangle([v*S for v in (s.x+a,s.y+b,s.x+e,s.y+g)],radius=r*S,fill=c or s.c)
def coat(i): i.poly([(34,8),(66,8),(94,30),(84,58),(74,50),(76,94),(24,94),(26,50),(16,58),(6,30)]); i.line([(50,12),(50,92)],4,TILE); i.line([(34,8),(50,30),(66,8)],4,TILE)
def tin(i):
    i.rect(22,44,78,94); i.ell(22,36,78,54,c=INK); i.rect(22,62,78,78,TILE,0)
    for x in (36,50,64): i.line([(x,30),(x-5,22),(x+5,14),(x,5)],4,INK)
def matches(i): i.rect(8,56,70,92); i.rect(8,68,70,76,TILE,0); i.line([(48,52),(82,26)],6,INK); i.poly([(82,2),(96,22),(88,36),(74,34),(70,20)],WARM)
def flare(i):
    i.line([(12,90),(56,46)],15,RED)
    for a,b in ((66,8),(94,34),(88,10),(60,24),(78,42)): i.line([(62,40),(a,b)],5,WARM)
    i.ell(54,30,72,48,c=INK)
def blanket(i): i.line([(4,14),(96,14)],5,DIM); i.poly([(14,14),(86,14),(80,40),(88,66),(80,90),(56,84),(36,92),(16,84),(22,56),(12,34)]); [i.line([(x,20),(x-3,80)],3,TILE) for x in (36,60)]
def ammo(i):
    i.rect(8,46,92,92); i.line([(34,46),(34,36),(66,36),(66,46)],5)
    for x in (28,46,64): i.rect(x-5,58,x+5,84,TILE,3)
def craft(i): i.rect(4,56,96,68); i.rect(12,68,22,96); i.rect(78,68,88,96); i.rect(22,34,42,56,DIM); T(i.x+46,i.y+28,"+",20,INK,True); i.poly([(62,56),(84,56),(90,24),(70,20)],WARM)
def scarf(i): i.ell(20,14,80,56,o=i.c,w=13); i.line([(60,50),(66,94)],14); i.line([(44,50),(38,82)],14)
def gloves(i):
    i.rect(28,46,72,94)
    for x,t in ((29,20),(40,12),(51,12),(62,20)): i.rect(x,t,x+9,56)
    i.line([(74,70),(90,48)],10)
def goggles(i): i.ell(6,30,48,72,o=i.c,w=8); i.ell(52,30,94,72,o=i.c,w=8); i.line([(46,46),(54,46)],7)
T(40,28,"What the wreck finds do",52,INK,True)
P(40,98,"The director agreed to these items on 12-23. All numbers are still proposals.",30,1000,DIM)
P(40,142,"Seconds = extra time in the open before he shivers. With nothing on: 33 s at 21:00, 29 s at 23:00.",30,1000,COLD)
items=[(coat,"Coat","Makes every place feel a little warmer.","+3°","+8 s at 21:00, +6 s at 23:00"),
(tin,"Tin of food","Heat and eat it at a fire. Next trip: warmer and stronger. A climb lasts 22 s, not 15.","+4° for 90 s","+11 s at 21:00, +8 s at 23:00"),
(matches,"Matches","Start a fire where none burns. Needs kindling.","2 matches","+0 s, but a new place to warm up"),
(flare,"Flare","Throw it: machines walk to its light and heat.","burns 40 s","+0 s"),
(blanket,"Blanket","Hang it up: no wind behind it.","1 side, 2 m","+0 s calm, about +11 s in the blizzard"),
(ammo,"Ammo case","Gives rifle rounds and powder.","45 rounds","+0 s"),
(craft,"First craft: ammo","Powder + metal at the bench = a magazine.","1 + 1 = 45","+0 s. The bench costs 4 wood")]
x0,y0,tw,th,g=30,236,503,318,14
def tile(k,y,n):
    fn,nm,job,num,sec=items[k]; x=x0+(k%2)*(tw+g); w=tw if not(k==6) else 2*tw+g
    h=th if k<6 else 190
    d.rounded_rectangle([x*S,y*S,(x+w)*S,(y+h)*S],radius=16*S,fill=TILE); fn(I(x+20,y+24,COLD))
    T(x+140,y+16,nm,34,INK,True); T(x+140,y+64,num,38,WARM,True)
    if k<6: yy=P(x+22,y+142,job,29,w-44); P(x+22,y+h-86 if len(wrap(sec,27,w-44))>1 else y+h-50,sec,27,w-44,COLD)
    else: T(x+390,y+66,sec,28,COLD); P(x+140,y+124,job,29,w-160)
for k in range(7): tile(k,y0+(k//2)*(th+g),k)
y=y0+3*(th+g)+190+24
T(40,y,"Cut for now",38,RED,True); y+=58
cw=(1020-2*g)//3
for n,(fn,nm,why) in enumerate(((scarf,"Scarf","Only a second, smaller coat."),(gloves,"Gloves","He would not feel it. Keep for climbing."),(goggles,"Goggles","No use before the blizzard. Keep for storms."))):
    x=x0+n*(cw+g); d.rounded_rectangle([x*S,y*S,(x+cw)*S,(y+262)*S],radius=16*S,fill=CUTT); fn(I(x+18,y+16,(110,118,126))); T(x+134,y+44,nm,32,DIM,True); P(x+20,y+128,why,27,cw-36,DIM)
y+=286
T(40,y,"Health lost to cold in the first evening",38,INK,True); y+=52
T(40,y,"Same route, same wood. Grey: no items. Orange: coat and a meal.",28,DIM); y+=50
rows=[("Careful",0,0),("Careful + patrol fight",0,0),("Greedy",18,0),("Greedy + patrol fight",76,26)]
for nm,a,b in rows:
    T(40,y+12,nm,30)
    for v,c,yy in ((a,(140,148,156),y),(b,WARM,y+36)):
        w=max(4,v*7); d.rectangle([390*S,(yy+4)*S,(390+w)*S,(yy+31)*S],fill=c); T(390+w+12,yy-4,str(v),28,INK,True)
    y+=88
y=P(40,y+4,"The coat takes the cold damage out of a greedy evening. The patrol still makes greed expensive. Bites are not counted.",30,1000,INK)
print("end",y,"of",H)
im.crop((0,0,W*S,int(y+30)*S)).resize((W,int(y+30)),Image.LANCZOS).save(os.path.join(os.path.dirname(os.path.abspath(__file__)),"SYS-WRECK-1_sheet.png"))
