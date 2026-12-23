import math
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=7600"))
AMB=(120,92,58); SNOW=(70,79,88)
def man(x,y,c=INK): E(x-8,y-58,x+8,y-42,c); L([(x,y-42),(x,y-20)],9,c); L([(x,y-20),(x-8,y)],6,c); L([(x,y-20),(x+8,y)],6,c); L([(x-2,y-34),(x+18,y-30)],5,c)
def eye(x,y,r=15,lit=True): E(x-r*1.7,y-r,x+r*1.7,y+r,INK if lit else GREY); E(x-r*.5,y-r*.5,x+r*.5,y+r*.5,BG)
def mount(x,y,s=1): G([(x-95*s,y),(x-30*s,y-105*s),(x,y-130*s),(x+34*s,y-100*s),(x+100*s,y)],GREY)
def sleeper(x,y,hot=True): R(x-34,y-50,x+34,y,GREY,6); E(x-13,y-38,x+13,y-12,WARM if hot else BG)
def fl(x,y,s=.45): G([(x,y-60*s),(x+20*s,y-20*s),(x+12*s,y),(x-12*s,y),(x-20*s,y-22*s)],WARM)
def bug(x,y,c=RED,s=1): E(x-13*s,y-20*s,x+13*s,y-6*s,c); [L([(x+k*7*s,y-12*s),(x+k*13*s,y)],2.5,c) for k in (-1,0,1)]
def scout(x,y,c=COLD,way=-1): R(x-13,y-66,x+13,y-38,c,5); L([(x-7,y-38),(x-13,y)],5,c); L([(x+7,y-38),(x+13,y)],5,c); E(x+way*13-6,y-60,x+way*13+6,y-48,WARM)
def ring(x,y,r,c=WARM): d.ellipse([v*S for v in (x-r,y-r*.32,x+r,y+r*.32)],outline=c,width=3*S)
T(40,26,"The Watcher brings the raid",50,INK,True)
y=P(40,96,"A proposal. All new numbers can change.",29,1000,DIM)+14
R(30,y,1050,y+294,TILE); T(56,y+12,"The risks first",32,RED,True); yy=y+60
for t in ("It may feel like the same raid with a light on it.","Fog cannot hide him from the gaze. There is always fog.","Flashbangs can feed themselves: a quarter core saves a core.","If he cannot tell he is in the light, hiding is unfair.","One scout alone is easy with a rifle."):
    E(60,yy+14,70,yy+24,RED); T(86,yy,t,28); yy+=44
y+=320
T(40,y,"The chain",38,WARM,True); y+=56
def panel(n,head,say,brk,draw):
    global y
    R(30,y,1050,y+232,TILE); draw(50,y+20); T(400,y+14,n+". "+head,33,INK,True); q=P(400,y+62,say,28,620); P(400,y+232-58,brk,28,620,COLD,True); y+=244
def a1(x,y): ring(x+150,y+160,130); ring(x+150,y+160,80); sleeper(x+150,y+166); fl(x+212,y+170)
def a2(x,y): mount(x+108,y+190,1.15); eye(x+108,y+52); L([(x+225,y+150),(x+150,y+68)],3,WARM); sleeper(x+280,y+190)
def a3(x,y): mount(x+90,y+190,1.0); G([(x+100,y+66),(x+185,y+190),(x+318,y+190)],AMB); E(x+180,y+178,x+322,y+202,WARM); eye(x+90,y+68); sleeper(x+250,y+188)
def a4(x,y): E(x+178,y+160,x+326,y+204,AMB); sleeper(x+270,y+186); man(x+214,y+190); [bug(x+20+(i%3)*44+(i//3)*16,y+110+(i//3)*40) for i in range(6)]
panel("1","A core beats","The warmer the core, the stronger the beat. Seen and heard, as today.","Break it: put the fire out.",a1)
panel("2","The Watcher notices","Always, from anywhere. The beat goes through the ground, even in fog.","Break it: he cannot.",a2)
panel("3","The gaze turns","Up to 5 s to turn. It holds for 5 s, then it calls.","Break it: fire out in time, or a flash.",a3)
panel("4","The raid comes","Each beat calls one wave, but only while the gaze holds.","Break it: get out of its sight.",a4)
y=P(40,y+6,"The first raid keeps its size: 9 waves, from 2 up to 16 machines, at most 84 in all.",28,1000,DIM)+24
T(40,y,"The escape",38,WARM,True); y+=56
R(30,y,1050,y+390,TILE); g=y+300
L([(50,g),(1030,g)],5,SNOW)
G([(150,y+30),(330,g),(610,g),(610,g-84)],AMB); L([(50,g),(1030,g)],5,SNOW)
eye(150,y+34); R(604,g-86,622,g,INK,2); man(470,g,RED); man(660,g,COLD); man(925,g,COLD)
T(425,g+8,"seen",27,RED,True); T(610,g+8,"hidden by a wall",27,COLD,True); T(832,g+8,"out of the light",27,COLD,True)
T(330,g+44,"pool of light: 60 m wide",26,DIM); y+=404
R(30,y,1050,y+64+4*46,TILE); T(56,y+12,"Throw a flash at his own feet, in the light",31,INK,True)
for i,t in enumerate(("It need not reach the eye. The eye is staring there.","The eye goes blind for 10 s. The light goes out.","Machines near him are stunned for 2 s, then hunt again.","A wave already on the field still comes. No new one does.")): E(61,y+77+i*46,71,y+87+i*46,WARM); T(86,y+62+i*46,t,28)
y+=262
# the 10 s, then the search
R(30,y,1050,y+330,TILE); T(56,y+12,"Then he has 10 seconds",31,INK,True); bx,bw=60,960; sc=bw/32; by=y+122
for a0,a1,c,t in ((0,10,GREY,"eye blind"),(10,30,WARM,"it searches near by"),(30,32,COLD,"")):
    R(bx+a0*sc,by,bx+a1*sc-4,by+56,c,6); T(bx+a0*sc+16,by+8,t,28,BG,True)
E(bx-2,by-34,bx+22,by-10,INK); T(bx+30,by-44,"flash",27,INK,True)
for v,t in ((0,"0"),(10,"10 s"),(30,"30 s")): T(bx+v*sc-(0 if v==0 else 26),by+62,t,26,DIM)
T(bx+10*sc-60,by-44,"run 30 m or get behind cover",27,COLD,True)
P(56,y+232,"Hidden at 10 s: the light has lost him. Still in the open: it finds him at once. After 30 s it goes back to the wide search.",27,960); y+=342
R(30,y,1050,y+104,TILE); T(56,y+12,"No flash? Stay unseen.",31,INK,True); T(56,y+56,"Free, but slow: the light lets go after about 65 s, not 10.",28); y+=130
T(40,y,"The core pays for its own escape",38,WARM,True); y+=56
R(30,y,1050,y+250,TILE); g=y+130
def bomb(x,y): R(x-13,y-30,x+13,y+22,INK,5); R(x-7,y-42,x+7,y-28,GREY,2); R(x-13,y-8,x+13,y+2,WARM,0)
def arr(x,y): L([(x,y),(x+56,y)],5,DIM); G([(x+52,y-12),(x+74,y),(x+52,y+12)],DIM)
E(80,g-44,164,g+40,WARM); E(102,g-22,142,g+18,TILE); arr(190,g)
for i in range(4): bomb(306+i*42,g+4)
arr(466,g); eye(618,g-2,24,False); L([(580,g+34),(656,g-38)],7,RED); arr(690,g); E(810,g-44,894,g+40,WARM); E(832,g-22,872,g+18,TILE)
for x,t in ((76,"1 core"),(286,"4 flashes"),(566,"1 escape"),(790,"the next core")): T(x,y+26,t,28,INK,True)
T(56,y+200,"The first is free: the core's last beat is the same flash.",28,WARM,True); y+=264
for t in ("One escape costs a quarter of a core.","Brakes: two carried at most, and 20 s of rest between.","The same core is wanted for gear. That is the real choice."): E(45,y+15,55,y+25,COLD); T(70,y,t,28); y+=44
y+=26
T(40,y,"Scouts",38,WARM,True); y+=52
y=P(40,y,"Lone walkers with one lamp. They never bite. They look, and they call.",28,1000,DIM)+10
R(30,y,1050,y+300,TILE); g=y+214
L([(50,g),(1030,g)],5,SNOW)
G([(188,g-54),(420,g-110),(420,g)],AMB); L([(50,g),(1030,g)],5,SNOW); scout(172,g,way=1); man(380,g,RED)
T(60,y+14,"Sees him: calls for 8 s",28,RED,True); T(60,g+14,"warmth in sight, within 40 m",26,DIM)
scout(600,g,way=1); R(730,g-86,748,g,INK,2); man(850,g,COLD); fl(920,g,.8)
T(590,y+14,"A wall between: walks past",28,COLD,True); T(590,g+14,"no warmth or light to see",26,DIM); y+=314
rows=(("It comes for","A gunshot within 200 m. A fire it can see within 150 m."),("If it finishes","The gaze turns there, and 4 machines come. It calls again every 20 s."),("Kill it","Four rifle shots. It drops a part, but the noise brings other scouts."),("Or","Axe it, flash it, step out of its sight, or let it pass."))
R(30,y,1050,y+22+len(rows)*88,TILE); yy=y+14
for a,b in rows: T(56,yy,a,28,WARM,True); P(300,yy,b,28,720); yy+=88
y+=22+len(rows)*88+26
T(40,y,"How found he is",38,WARM,True); y+=52
y=P(40,y,"One hidden number. There is no meter. He reads the sky and the snow.",28,1000,DIM)+10
for i,(h,s,c) in enumerate((("Unnoticed","The beam wanders over the whole land.",COLD),("Suspected","The beam keeps coming back. A lamp moves in the fog.",WARM),("Found","The light stays on the snow. The day dims. A low tone climbs.",RED))):
    x=30+i*344; R(x,y,x+332,y+330,TILE); mount(x+70,y+130,.7); ex,ey=x+70,y+44
    if i==0: [L([(ex,ey),(x+k,y+130)],2,DIM) for k in (190,250,310)]
    if i==1: [L([(ex,ey),(x+k,y+130)],3,WARM) for k in (222,250)]; scout(x+290,y+134)
    if i==2: G([(ex+8,ey),(x+200,y+130),(x+310,y+130)],AMB); E(x+196,y+120,x+314,y+142,WARM); man(x+256,y+134)
    eye(ex,ey,12); T(x+20,y+150,h,31,c,True); P(x+20,y+194,s,27,296)
y+=356
T(40,y,"Try it cheaply first",38,WARM,True); y+=56
for h,c,ls in (("In",COLD,("Today's siege, one sleeper, behind a switch.","The eye and its beam. No body, no mountain.","Snow that brightens inside the light.","Two scouts, one raid, two flashbangs in a box.")),("Left out",RED,("Crafting, parts, blizzard, radar rings.","Scouts in the big world, and the climb.")),("It works if",WARM,("He looks up at the beam without being told.","Once, he gets away from the gaze on purpose."))):
    R(30,y,1050,y+66+len(ls)*42,TILE); T(56,y+12,h,32,c,True)
    for i,t in enumerate(ls): E(61,y+75+i*42,71,y+85+i*42,c); T(86,y+60+i*42,t,28)
    y+=78+len(ls)*42
y+=18
T(40,y,"To decide",38,WARM,True); y+=56
for q,a in (("1. Does a core go silent when he pulls it out?","Yes. Today it beats until he is 150 m away."),("2. The flash only has to go off in the light?","Yes. He throws it at his feet and runs."),("3. Two flashbangs carried at most?","Yes. More would take away the danger."),("4. In the light, only solid cover hides him, not fog?","Yes. Outside the light, fog still hides him."),("5. A scout's call brings 4 machines, not only the gaze?","Yes. Or the call is an empty threat.")):
    y=P(40,y,q,30,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],28,1000,DIM)+14
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-WATCH-1_sheet.png"); print(y,H)
import sys
if len(sys.argv)>1:
    n=0
    for t in range(0,im.height,1500): im.crop((0,t,W,min(t+1500,im.height))).save(sys.argv[1]+f"/w{n}.png"); n+=1
