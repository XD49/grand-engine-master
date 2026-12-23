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
y=P(40,96,"A proposal. All new numbers can change.",29,1000,DIM)+12
T(40,y,"Three ways to heal",38,WARM,True); y+=58
for fn,nm,num,job in ((inj,"Injector","50 health in 2.5 s","In the fight. Carries 2. One second to use: he can walk, not fire. Then 15 s before the next."),
(fire,"Warmth","up to 1 health a second","After the fight. The warmer he feels, the faster. Nothing at 0° or colder."),
(tin,"Food","0.4 health a second","On the road. As long as the meal lasts.")):
    R(30,y,1050,y+176,TILE); fn(48,y+30); T(156,y+14,nm,34,INK,True); T(420,y+14,num,34,WARM,True); P(156,y+66,job,28,870); y+=190
y=P(40,y+4,"After any hurt, fire and food healing wait 5 s. The injector does not.",29,1000,COLD,True)+26
def bars(title,note,rows,full):
    global y
    T(40,y,title,34,INK,True); y+=46
    if note: y=P(40,y,note,26,1000,DIM)+4
    for nm,v,lab,c in rows:
        T(40,y,nm,27); R(430,y+5,430+max(5,440*v/full),y+33,c,4); T(430+max(5,440*v/full)+12,y,lab,27,INK,True); y+=42
    y+=22
bars("Bites that kill him in one raid","First raid: a bite takes 14 of 100. Fire healing not counted.",[("No injector",8,"8th bite",GREY),("One injector",11,"11th bite",RED),("Two injectors",15,"15th bite",RED)],16)
bars("Injector against the swarm","Health a second. It does not save him inside a group.",[("Injector gives",20,"+20",WARM),("One machine takes",14,"-14",RED),("Three machines take",42,"-42",RED)],44)
bars("From 30 health to full","",[("Good fire and coat",87,"87 s",WARM),("Same + hot tin",51,"51 s",WARM),("Weak fire",219,"219 s",GREY)],230)
T(40,y,"Food",38,WARM,True); y+=56
y=P(40,y,"Hot: heated at a fire, eaten there. Cold: eaten anywhere, even frozen. The time counts from the moment he eats.",28,1000)+14
FOODS=[(tin,"Tin","The plain meal. Wrecks near home.",("+4°","+2","36","90 s"),("0°","+1","18","45 s")),
(bar,"Ration bar","For the trail and the wall: nearly as good cold. On frozen soldiers.",("+2°","+1.5","36","90 s"),("0°","+1.5","30","75 s")),
(box,"Officer's ration","For the long trip: lasts longest. High and far wrecks.",("+4°","+2","96","240 s"),("0°","+1","48","120 s"))]
cx=(250,430,650,830)
for fn,nm,job,hot,cold in FOODS:
    R(30,y,1050,y+266,TILE); fn(48,y+14); T(156,y+12,nm,36,INK,True); P(156,y+60,job,27,870,DIM)
    for x,t in zip(cx,("warmth","stamina/s","health","lasts")): T(x,y+122,t,24,DIM)
    for r,(n,c,v) in enumerate((("Hot",WARM,hot),("Cold",COLD,cold))):
        yy=y+154+r*50; T(56,yy,n,32,c,True)
        for x,t in zip(cx,v): T(x,yy,t,32,GREY if t=="0°" else INK,t!="0°")
    y+=280
y+=14
bars("Climbing with bare hands","Full stamina to empty.",[("No food",15.4,"15 s",GREY),("Tin, cold",18.2,"18 s",COLD),("Ration bar, cold",20,"20 s",COLD),("Tin, hot",22.3,"22 s",WARM)],25)
T(40,y,"Where food comes from",38,WARM,True); y+=58
for n,h,t in (("1","Found","From the start: wrecks and frozen soldiers. It runs out."),("2","Picked, then fished","From day two: frozen berries. Later, with an axe: fish under the ice."),("3","Farmed","With a factory: a heated grow house. It costs fuel.")):
    R(30,y,1050,y+112,TILE); T(56,y+24,n,44,COLD,True); T(120,y+12,h,32,INK,True); P(120,y+58,t,27,915,DIM); y+=124
y+=18
T(40,y,"To decide",38,WARM,True); y+=56
for q,a in (("1. After a hurt, fire and food healing wait 5 s?","My answer: yes. Else the thaw fire heals him all through the raid."),("2. Carry 2 injectors, 15 s apart?","My answer: yes. Start hard, raise it if raids feel unfair."),("3. No natural healing at 0° or colder?","My answer: yes. The fire is the place to recover.")):
    T(40,y,q,30,INK,True); T(40,y+40,a,28,DIM); y+=92
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-FOOD-2_sheet.png"); print(y,H)
