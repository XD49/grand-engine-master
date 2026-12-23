# LD-CLIFF-2 picture: a hand way from the side and from the front. python cliff_kit_draw.py <out.png>
import sys; from PIL import Image,ImageDraw,ImageFont
F=lambda n,b=True:ImageFont.truetype('C:/Windows/Fonts/segoeui%s.ttf'%('b' if b else ''),n)
I=(28,30,34); BG=(228,230,232); SNOW=(246,247,249); ROCK=(120,124,130); RUB=(172,174,178); GND=(196,200,205); S=Image.new('RGB',(1080,1660),BG); d=ImageDraw.Draw(S); k=20
def tx(x,y,t,n=26,b=True): d.text((x,y),t,font=F(n,b),fill=I)
def dim(x0,y0,x1,y1): 
    d.line((x0,y0,x1,y1),fill=I,width=3)
    for x,y in((x0,y0),(x1,y1)): d.line((x-7,y,x+7,y) if x0==x1 else (x,y-7,x,y+7),fill=I,width=3)
tx(20,10,'A hand way on the cliff line',44); tx(20,70,'From the side',32)
X,Y=470,720; P=lambda x,y:(X+x*k,Y-y*k)
d.polygon([P(-23,-2.5),P(-10,0),P(3,0),P(5.5,21.9),P(14,21),P(29,24),P(29,-3.5),P(-23,-3.5)],fill=GND)
for r in range(3): d.polygon([P(2*r,8*r),P(2*r+2-.5*(r==2),8*r+8-2*(r==2)),P(2*r+4.5,8*r+8-2*(r==2)),P(2*r+4.5,8*r)],fill=ROCK,outline=I)
d.polygon([P(-5,0),P(.7,3),P(0,0)],fill=RUB,outline=I)
d.line([P(5.6,22.1),P(8.6,21.7),P(14,21.1),P(29,24)],fill=SNOW,width=10); d.line([P(-23,-2.4),P(-10,.1),P(-5,.1)],fill=SNOW,width=10)
d.line([P(4,24),P(14,24)],fill=(150,30,30),width=3); d.line([P(8,24),P(8,22)],fill=(150,30,30),width=4)
x,y=P(12,24.3); tx(x-85,y-42,'Top of the wall beside it',25)
tx(P(15,0)[0],P(0,20)[1],'Here rock and',25); tx(P(15,0)[0],P(0,20)[1]+32,'ground dip 2 m',25); dim(P(-9,0)[0],P(0,0)[1],P(-9,0)[0],P(0,24)[1]); tx(60,P(0,14)[1],'24 m: three',25); tx(60,P(0,14)[1]+32,'rows of 8 m',25)
tx(40,P(0,5)[1]-10,'Cone, 3 m high',25); d.line((222,P(0,5)[1]+8,P(-2,1.7)[0],P(-2,1.7)[1]),fill=I,width=3)
dim(P(-10,0)[0],P(0,-1)[1],P(0,0)[0],P(0,-1)[1]); tx(P(-10,0)[0]-10,P(0,-1)[1]+10,'10 m of room, 20 degrees or less',25)
x,y=P(9,12); tx(x+20,y,'Each row steps back 2 m',25); d.line((x+14,y+18,P(5.6,12)[0],P(0,12)[1]),fill=I,width=3)
tx(20,850,'From the front',32); X,Y=540,1450; L=-24
d.rectangle((20,900,1060,1590),fill=(208,212,217)); 
for c in range(-3,4):
    h=c==0
    for r in range(3):
        a,b=P(c*8-4,8*r+8),P(c*8+4,8*r); q=(max(20,int(a[0])),int(a[1]),min(1060,int(b[0])),int(b[1]))
        if h and r==2: d.polygon([P(-4,16),P(-4,24),P(-2.8,24),P(-1.75,22),P(1.75,22),P(2.8,24),P(4,24),P(4,16)],fill=(140,144,150),outline=(98,101,106)); continue
        d.rectangle(q,fill=ROCK if not h else (140,144,150),outline=(98,101,106))
    if h:
        for y0,w,o in((5.9,5,-.6),(8.8,3,1),(12.1,5,.5),(14.6,3,-1.2),(17.7,5,0),(20,3,1)): d.rectangle((*P(o-w/2,y0+.35),*P(o+w/2,y0)),fill=SNOW)
d.polygon([P(-7.3,0),P(-1.1,2.9),P(1,3),P(7.3,0)],fill=RUB,outline=I); d.rectangle((20,1450,1060,1590),fill=SNOW)
for x0,x1 in((20,P(-2.8,0)[0]),(P(2.8,0)[0],1060)): d.line((x0,P(0,24)[1],x1,P(0,24)[1]),fill=SNOW,width=12)
x=P(-9.5,0)[0]; d.ellipse((x-6,1450-37,x+6,1450-25),fill=I); d.rectangle((x-6,1450-26,x+6,1450),fill=I)
def lab(x,y,t,to):
    w=d.textlength(t,font=F(25)); d.line((x+w/2,y+18,*to),fill=I,width=3); d.rectangle((x,y,x+w+16,y+38),fill=(250,250,250),outline=I); tx(x+8,y,t,25)
lab(620,912,'Notch, 2 m deep, 3.5 m wide',P(1.5,23.2)); lab(60,1480,'Person, 1.8 m',(x,1448)); lab(700,1480,'Cone, about 15 m wide',P(3.5,1.2)); lab(60,1040,'Steep pieces, 8 m wide',P(-14,13)); lab(730,1130,'Hand pieces',P(2.4,15))
tx(20,1604,'The 10 m and the 20 degrees are my guesses. The kit sizes are Art’s (way A).',26,False); S.save(sys.argv[1])
