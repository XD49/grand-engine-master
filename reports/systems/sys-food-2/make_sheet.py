from PIL import Image, ImageDraw, ImageFont
S=2; W=1080; H=3900
f=lambda z,b=False: ImageFont.truetype("C:/Windows/Fonts/"+("segoeuib.ttf" if b else "segoeui.ttf"), z*S)
BG=(24,28,33); TILE=(38,44,51); INK=(238,240,242); DIM=(168,176,184); WARM=(255,170,84); COLD=(134,190,226); RED=(240,120,104); GREY=(124,132,139)
im=Image.new("RGB",(W*S,H*S),BG); d=ImageDraw.Draw(im)
def T(x,y,t,z,c=INK,b=False): d.text((x*S,y*S),t,font=f(z,b),fill=c)
def P(x,y,t,z,w,c=INK,b=False):
    l=""
    for k in t.split():
        if d.textlength((l+" "+k).strip(),font=f(z,b))>w*S: T(x,y,l,z,c,b); y+=z*1.28; l=k
        else: l=(l+" "+k).strip()
    T(x,y,l,z,c,b); return y+z*1.28
def R(a,b,c,e,fill,r=14): d.rounded_rectangle([v*S for v in (a,b,c,e)],radius=r*S,fill=fill)
def L(p,w,c): d.line([(a*S,b*S) for a,b in p],fill=c,width=int(w*S),joint="curve")
def G(p,c): d.polygon([(a*S,b*S) for a,b in p],fill=c)
def E(a,b,c,e,fill): d.ellipse([v*S for v in (a,b,c,e)],fill=fill)
def tin(x,y): R(x+16,y+30,x+74,y+88,COLD,5); E(x+16,y+22,x+74,y+40,INK); d.rectangle([(x+16)*S,(y+54)*S,(x+74)*S,(y+68)*S],fill=TILE)
def bar(x,y): G([(x+6,y+62),(x+64,y+20),(x+84,y+44),(x+26,y+86)],COLD); G([(x+54,y+27),(x+64,y+20),(x+84,y+44),(x+74,y+51)],INK); L([(x+22,y+68),(x+34,y+78)],0,TILE)
def box(x,y): R(x+6,y+26,x+84,y+88,COLD,6); R(x+6,y+26,x+84,y+42,INK,5); G([(x+45,y+48),(x+51,y+61),(x+65,y+62),(x+54,y+70),(x+58,y+83),(x+45,y+75),(x+32,y+83),(x+36,y+70),(x+25,y+62),(x+39,y+61)],TILE)
def inj(x,y): R(x+34,y+20,x+58,y+68,COLD,5); R(x+28,y+12,x+64,y+22,INK,3); L([(x+46,y+68),(x+46,y+92)],5,INK); R(x+38,y+36,x+54,y+62,RED,3)
def fire(x,y): G([(x+46,y+6),(x+72,y+46),(x+68,y+78),(x+46,y+90),(x+22,y+78),(x+18,y+50),(x+32,y+38)],WARM); G([(x+46,y+46),(x+58,y+68),(x+46,y+84),(x+34,y+68)],INK)
T(40,26,"Food and healing",52,INK,True)
y=P(40,96,"The main rules were decided on 23 December. The other numbers are proposals.",28,1000,DIM)+12
R(30,y,1050,y+222,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
for t in ("Three ways to heal is a lot. Each needs its own job.","At a good fire, slow single bites no longer matter.","Two injectors double the bites he can take in a raid.","Nothing was played. Food is only partly built."):
    E(61,y+12,71,y+22,RED); T(86,y,t,27); y+=38
y+=34
T(40,y,"Three ways to heal",38,WARM,True); y+=58
for fn,nm,num,job in ((inj,"Injector","50 health in 2.5 s","In the fight. Carries 2, 15 s apart. One second to use: he can walk, not fire."),
(fire,"Warmth","up to 1 health a second","After the fight. The warmer he feels, the faster. Nothing at 0° or colder."),
(tin,"Food","hot 0.4, cold 0.2 a second","On the road. As long as the meal lasts.")):
    R(30,y,1050,y+158,TILE); fn(48,y+26); T(156,y+14,nm,34,INK,True); T(420,y+14,num,34,WARM,True); P(156,y+66,job,28,870); y+=172
y=P(40,y+4,"After any hurt, fire and food healing wait 5 s. The injector does not.",29,1000,COLD,True)+26
def bars(title,note,rows,full):
    global y
    T(40,y,title,34,INK,True); y+=46
    if note: y=P(40,y,note,26,1000,DIM)+4
    for nm,v,lab,c in rows:
        T(40,y,nm,27); R(470,y+5,470+max(5,420*v/full),y+33,c,4); T(470+max(5,420*v/full)+12,y,lab,27,INK,True); y+=42
    y+=22
bars("How long he lives with machines on him","First raid, from full health, if he only stands there.",[("One machine",15,"15 s",GREY),("Three machines",5,"5 s",RED),("Three, more behind",2.4,"2.4 s",RED)],16)
y=P(40,y-14,"One injector undoes 3 to 4 bites. It helps him get away. It does not win the fight.",27,1000)+24
T(40,y,"Food",38,WARM,True); y+=56
y=P(40,y,"Cold gives half of everything, and no warmth.",32,1000,COLD,True)+4
y=P(40,y,"Hot is heated and eaten at a fire. Cold is eaten anywhere, even frozen.",27,1000)+14
FOODS=[(tin,"Tin","The plain meal. Wrecks near home.",("+4°","+2","36","90 s"),("0°","+1","18","90 s")),
(bar,"Ration bar","The spare in the pack. On frozen soldiers.",("+2°","+2","36","90 s"),("0°","+1","18","90 s")),
(box,"Officer's ration","For the long trip. High and far wrecks.",("+4°","+2","96","240 s"),("0°","+1","48","240 s"))]
cx=(250,430,650,830)
for fn,nm,job,hot,cold in FOODS:
    R(30,y,1050,y+262,TILE); fn(48,y+14); T(156,y+12,nm,36,INK,True); P(156,y+60,job,27,870,DIM)
    for x,t in zip(cx,("warmth","stamina/s","health","lasts")): T(x,y+122,t,24,DIM)
    for r,(n,c,v) in enumerate((("Hot",WARM,hot),("Cold",COLD,cold))):
        yy=y+154+r*48; T(56,yy,n,32,c,True)
        for x,t in zip(cx,v): T(x,yy,t,32,GREY if t=="0°" else INK,t!="0°")
    y+=276
y+=14
bars("Climbing a steep wall, with gear","Full stamina to empty.",[("No food",15.4,"15 s",GREY),("Cold meal",18.2,"18 s",COLD),("Hot meal",22.3,"22 s",WARM)],25)
T(40,y,"Where food comes from",38,WARM,True); y+=58
for n,h,t in (("1","Found","From the start: wrecks and frozen soldiers. It runs out."),("2","Picked, then fished","From day two: frozen berries. Later, with an axe: fish under the ice."),("3","Farmed","With a factory: a heated grow house. It costs fuel.")):
    R(30,y,1050,y+112,TILE); T(56,y+24,n,44,COLD,True); T(120,y+12,h,32,INK,True); P(120,y+58,t,27,915,DIM); y+=124
y+=18
T(40,y,"To decide",38,WARM,True); y+=56
for q,a in (("1. May he refill an empty injector at the bench, with fluid from a dead breaker?","My pick: yes. A won raid pays back one. The other way: found only, and one day they run out."),("2. Try 20 s to heat a meal and 3 s to eat it, standing still?","My pick: yes, to try. The tin heats while he does other work."),("3. Are frozen berries the first food that comes back?","My pick: yes, from day two. Weak and always cold, so tins stay worth finding.")):
    y=P(40,y,q,30,1000,INK,True)+2; y=P(40,y,a,28,1000,WARM)+16
y=P(40,y,"Sums from the game's own rules. Not played.",24,1000,DIM)+4
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-FOOD-2_sheet.png"); print(y,H)
import sys
if len(sys.argv)>1:
    n=-(-im.size[1]//1500); o=Image.new("RGB",(W*n,1500))
    for i in range(n): o.paste(im.crop((0,i*1500,W,min(im.size[1],i*1500+1500))),(i*W,0))
    o.save(sys.argv[1]+"/food.png")
