from PIL import Image, ImageDraw, ImageFont
S=2; W=1080; H=2900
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
def fish(x,y): E(x+4,y+32,x+66,y+76,COLD); G([(x+58,y+54),(x+88,y+32),(x+88,y+76)],COLD); E(x+16,y+46,x+24,y+54,TILE)
T(40,26,"The food system",52,INK,True)
y=P(40,96,"A proposal. No hunger bar, no slots, nothing bad when it ends. One meal at a time.",29,1000,DIM)+12
for x,c,h,t in ((30,WARM,"Hot","Heated at a burning fire, eaten there. Gives warmth, stamina and health."),(547,COLD,"Cold","Eaten anywhere, even frozen. Gives stamina and health only, and less.")):
    R(x,y,x+503,y+196,TILE); R(x,y,x+503,y+8,c,4); T(x+22,y+18,h,36,c,True); P(x+22,y+70,t,28,460)
y+=214
FOODS=[(tin,"Tin","The plain meal. Wrecks near home.",("+4°","+2","40","90 s"),("0°","+1","20","45 s")),
(bar,"Ration bar","For the trail and the wall: nearly as good cold. On frozen soldiers.",("+2°","+1.5","30","90 s"),("0°","+1.5","25","75 s")),
(box,"Officer's ration","For the long trip: lasts longest. High and far wrecks.",("+4°","+2","60","240 s"),("0°","+1","30","120 s")),
(fish,"Fish (maybe later)","Never runs out, but poor when raw. Under river ice.",("+4°","+2","40","90 s"),("0°","+0.5","10","45 s"))]
cx=(250,430,650,830)
for fn,nm,job,hot,cold in FOODS:
    R(30,y,1050,y+286,TILE); fn(48,y+16); T(156,y+14,nm,36,INK,True); P(156,y+62,job,27,870,DIM)
    for x,t in zip(cx,("warmth","stamina a second","health","lasts")): T(x,y+140,t if t!="stamina a second" else "stamina/s",24,DIM)
    for r,(n,c,v) in enumerate((("Hot",WARM,hot),("Cold",COLD,cold))):
        yy=y+172+r*50; T(56,yy,n,32,c,True)
        for x,t in zip(cx,v): T(x,yy,t,32,GREY if t=="0°" else INK,t!="0°")
    y+=300
y+=10
def bars(title,note,rows,full):
    global y
    T(40,y,title,34,INK,True); y+=46
    if note: y=P(40,y,note,26,1000,DIM)+4
    for nm,v,lab,c in rows:
        T(40,y,nm,27); R(400,y+5,400+max(5,470*v/full),y+33,c,4); T(400+max(5,470*v/full)+12,y,lab,27,INK,True); y+=42
    y+=20
bars("Climbing with bare hands","Full stamina to empty.",[("No food",15.4,"15 s",GREY),("Tin, cold",18.2,"18 s",COLD),("Ration bar, cold",20,"20 s",COLD),("Tin, hot",22.3,"22 s",WARM)],25)
bars("After a fight: from 30 health, by a fire","New rule: the fire heals only to half. Food does the rest.",[("Today, no food",100,"100, free",GREY),("New rule, no food",50,"50",GREY),("Tin, cold",70,"70",COLD),("Tin, hot",90,"90",WARM)],100)
bars("300 m at night in made clothes","How far before the warmth is gone. Food helps, a fire halfway is still needed.",[("No food or cold food",163,"163 m",GREY),("Tin, hot",224,"224 m",WARM),("Officer's ration, hot",274,"274 m",WARM)],300)
T(40,y,"To decide",38,WARM,True); y+=56
for q,a in (("1. Fire heals only to half, food does the rest?","My answer: yes. Today the fire heals him fully for free."),("2. Food found only, or fish later too?","My answer: found first, fish later."),("3. Start with tin, ration bar and officer's ration?","My answer: yes.")):
    T(40,y,q,30,INK,True); T(40,y+40,a,28,DIM); y+=92
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-FOOD-2_sheet.png"); print(y,H)
