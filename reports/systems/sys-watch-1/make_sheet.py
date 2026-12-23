import math
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=8600"))
AMB=(120,92,58); PALE=(104,113,122); LIT=(205,211,216); SNOW=(70,79,88)
def man(x,y,c=INK): E(x-8,y-58,x+8,y-42,c); L([(x,y-42),(x,y-20)],9,c); L([(x,y-20),(x-8,y)],6,c); L([(x,y-20),(x+8,y)],6,c); L([(x-2,y-34),(x+18,y-30)],5,c)
def eye(x,y,r=15,lit=True): E(x-r*1.7,y-r,x+r*1.7,y+r,INK if lit else GREY); E(x-r*.5,y-r*.5,x+r*.5,y+r*.5,BG)
def mount(x,y,s=1): G([(x-95*s,y),(x-30*s,y-105*s),(x,y-130*s),(x+34*s,y-100*s),(x+100*s,y)],GREY)
def sleeper(x,y,hot=True): R(x-34,y-50,x+34,y,GREY,6); E(x-13,y-38,x+13,y-12,WARM if hot else BG)
def fl(x,y,s=.45): G([(x,y-60*s),(x+20*s,y-20*s),(x+12*s,y),(x-12*s,y),(x-20*s,y-22*s)],WARM)
def bug(x,y,c=RED,s=1): E(x-13*s,y-20*s,x+13*s,y-6*s,c); [L([(x+k*7*s,y-12*s),(x+k*13*s,y)],2.5,c) for k in (-1,0,1)]
def scout(x,y,c=COLD,way=-1): R(x-13,y-66,x+13,y-38,c,5); L([(x-7,y-38),(x-13,y)],5,c); L([(x+7,y-38),(x+13,y)],5,c); E(x+way*13-6,y-60,x+way*13+6,y-48,WARM)
def ring(x,y,r,c=WARM): d.ellipse([v*S for v in (x-r,y-r*.32,x+r,y+r*.32)],outline=c,width=3*S)

def bl(ls,c=INK,dot=COLD,z=28,step=44):
    global y
    for t in ls: E(61,y+15,71,y+25,dot); T(86,y,t,z,c); y+=step
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bomb(x,y): R(x-13,y-30,x+13,y+22,INK,5); R(x-7,y-42,x+7,y-28,GREY,2); R(x-13,y-8,x+13,y+2,WARM,0)
def house(x,y,c=INK): G([(x-46,y-44),(x,y-84),(x+46,y-44)],c); R(x-36,y-46,x+36,y,c,2); R(x-10,y-28,x+10,y,WARM,1)
T(40,26,"The Watcher brings the raid",50,INK,True)
y=P(40,96,"What is under \"Decided\" is fixed. The rest is a proposal.",29,1000,DIM)+14
R(30,y,1050,y+226,TILE); T(56,y+12,"The rule, in one sentence",32,WARM,True)
P(56,y+62,"Once the Watcher has found him, the only way to be free is to let the wanted level run down to zero. It rises while the Watcher sees him, and falls while it cannot see him well.",30,960,INK,True); y+=250
R(30,y,1050,y+294,TILE); T(56,y+12,"The risks",32,RED,True); y+=60
bl(("Getting free is slower now: 30 to 100 s.","If hiding means sitting still, it is dull.","If he cannot tell he is in the wide light, it is unfair.","A base hit after a clean escape can feel unfair.","Flashbangs can feed themselves: a quarter core saves a core."),dot=RED); y+=40
H1("Decided")
R(30,y,1050,y+26+10*44,TILE); y+=14
bl(("The beat only starts it. Then the core plays no part.","Found: the Watcher follows him, and the raid keeps coming.","It keeps coming even after the fire is gone.","He gets free by letting wanted run down.","A blizzard and trees help hide him. Fog in the light does not.","The flashbang breaks the gaze. He carries two at most.","A raid called at home still hits home, even if he escapes.","He reads it from the light, the scouts and the sound.","The light is white: wide to search, small on lock-on.","The world dims only while the gaze is on him."),COLD); y+=36
H1("The chain")
def panel(n,head,say,brk,draw):
    global y
    R(30,y,1050,y+232,TILE); draw(50,y+20); T(400,y+14,n+". "+head,33,INK,True); q=P(400,y+62,say,28,620); P(400,y+232-58,brk,28,620,COLD,True); y+=244
def a1(x,y): ring(x+150,y+160,130); ring(x+150,y+160,80); sleeper(x+150,y+166); fl(x+212,y+170)
def a2(x,y): mount(x+108,y+190,1.15); eye(x+108,y+52); L([(x+225,y+150),(x+150,y+68)],3,WARM); sleeper(x+280,y+190)
def a3(x,y): mount(x+90,y+190,1.0); G([(x+100,y+66),(x+185,y+190),(x+318,y+190)],PALE); E(x+180,y+178,x+322,y+202,LIT); eye(x+90,y+68); sleeper(x+250,y+188)
def a4(x,y): E(x+184,y+178,x+244,y+198,LIT); sleeper(x+270,y+186); man(x+214,y+190,RED); [bug(x+20+(i%3)*44+(i//3)*16,y+110+(i//3)*40) for i in range(6)]

panel("1","A core beats","A warm sleeper's core. Seen and heard, as today.","Stop it: fire out at once.",a1)
panel("2","The Watcher notices","Always, from anywhere. The beat goes through the ground, even in fog.","Stop it: he cannot.",a2)
panel("3","The gaze settles","Up to 5 s to turn, then it holds for 5 s.","Stop it: fire out in time, or a flash.",a3)
panel("4","Found","The light narrows onto him and follows. The world dims. Machines keep coming.","Stop it: let wanted run down.",a4)
y+=10
H1("The raid has two parts")
for n,a,b in (("1. The assault","Aimed at the place. The first raid: 9 waves, 2 up to 16 machines, as today.",WARM),("2. The chase","Aimed at him. 8 machines each 15 s, down to 1 as wanted falls.",RED)):
    R(30,y,1050,y+112,TILE); T(56,y+12,n,32,b,True); P(56,y+58,a,28,960); y+=124
y+=16
H1("The light has two sizes")
R(30,y,1050,y+340,TILE); g=y+236; L([(50,g),(1030,g)],5,SNOW)
G([(150,y+36),(236,g),(262,g)],LIT); eye(150,y+36); man(249,g,RED)
G([(590,y+36),(620,g),(1010,g)],PALE); eye(590,y+36)
T(60,g+14,"Locked on: 12 m wide",28,RED,True); T(60,g+52,"the world dims",27,DIM)
T(600,g+14,"Searching: 160 m wide",28,INK,True); T(600,g+52,"not to scale",27,DIM); y+=352
R(30,y,1050,y+246,TILE); y+=14
bl(("Walking never shakes it.","A sprint leaves the small light in about 5 s.","It waits there 5 s, then opens wide and searches.","3 s in the open: locked on again, and wanted rises 10.","So one sprint buys about 45 m to reach cover.")); y+=36
H1("How well does it see him?")
R(30,y,1050,y+360,TILE); g=y+300
G([(150,y+30),(330,g),(610,g),(610,g-84)],PALE); L([(50,g),(1030,g)],5,SNOW)
eye(150,y+34); R(604,g-86,622,g,INK,2); man(470,g,RED); man(660,g,COLD); man(925,g,COLD)
T(405,g+8,"rises",27,RED,True); T(610,g+8,"falls fast",27,COLD,True); T(862,g+8,"falls fast",27,COLD,True)
y+=372
for x,h,c,ls in ((30,"Not at all",COLD,("Rock, roof, cave","Close to a wall","Outside the light","Falls 2 a second")),(374,"Poorly",WARM,("Blizzard","Trees","","Falls 1 a second")),(718,"Well",RED,("In the open light","Fog and night","do not help","Rises 4 in 10 s"))):
    R(x,y,x+332,y+256,TILE); T(x+20,y+12,h,31,c,True)
    for i,t in enumerate(ls): T(x+20,y+62+i*44+(6 if i==3 else 0),t,28,c if i==3 else INK,i==3)
y+=272
R(30,y,1050,y+246,TILE); T(56,y+12,"Time to be free",31,INK,True); T(560,y+16,"wanted 60",27,DIM); T(800,y+16,"wanted 100",27,DIM)
for i,(t,a,b,c) in enumerate((("Hidden completely","30 s","50 s",COLD),("Blizzard or trees","60 s","100 s",WARM),("In the open light","never","never",RED))): T(56,y+66+i*56,t,29); T(560,y+66+i*56,a,29,c,True); T(800,y+66+i*56,b,29,c,True)
y+=262
R(30,y,1050,y+202,TILE); y+=16
bl(("Found sets wanted to 60. Machines come until it is 0.","A shot while hidden stops the fall for 5 s.","Killing machines never raises it.","When it loses him, the light searches round that spot.")); y+=26
y=P(40,y,"If the sleeper is still thawing after he is free, its next beat starts it again.",28,1000,DIM)+22
H1("The flashbang breaks the gaze")
R(30,y,1050,y+330,TILE); T(56,y+12,"Thrown at his own feet, in the light",31,INK,True); bx,bw=60,960; sc=bw/40; by=y+122
for a0,a1_,c,t in ((0,10,GREY,"eye blind"),(10,30,WARM,"stay hidden, it searches"),(30,40,COLD,"free")):
    R(bx+a0*sc,by,bx+a1_*sc-4,by+56,c,6); T(bx+a0*sc+16,by+8,t,28,BG,True)
E(bx-2,by-34,bx+22,by-10,INK); T(bx+30,by-44,"flash",27,INK,True)
for v,t in ((0,"0"),(10,"10 s"),(30,"30 s")): T(bx+v*sc-(0 if v==0 else 26),by+62,t,26,DIM)
P(56,y+232,"From wanted 60. All machines are stunned for 2 s. He has 18 s, about 60 m of sprint, to reach cover.",27,960); y+=342
R(30,y,1050,y+202,TILE); y+=16
bl(("The core's last blast is the same flash, free.","One core makes 4. He carries two at most.","Then the eye cannot be blinded again for 20 s.","He wants the same core for gear. That is the real choice."),dot=WARM); y+=32
H1("How he reads it")
for i,(h,t,c) in enumerate((("Found","Small white light on him. The world dims. A low tone climbs.",RED),("Losing him","It flickers, or opens wide and searches. The tone sinks.",WARM),("Free","The light swings away. The tone lets go. Wind.",COLD))):
    x=30+i*344; R(x,y,x+332,y+344,TILE); mount(x+70,y+130,.7); ex,ey=x+70,y+44
    if i==0: G([(ex+8,ey),(x+232,y+130),(x+280,y+130)],PALE); E(x+226,y+122,x+286,y+142,LIT); man(x+256,y+134,RED)
    if i==1: [G([(ex+8,ey),(x+a,y+130),(x+a+16,y+130)],PALE) for a in (170,206,240)]; man(x+306,y+134,COLD)
    if i==2: L([(ex,ey),(x+320,y+66)],3,DIM); man(x+256,y+134,COLD)
    eye(ex,ey,12); T(x+20,y+150,h,31,c,True); P(x+20,y+194,t,27,296)
y+=358
y=P(40,y,"To test, not decided: on lock-on the light turns from white to orange, with a strong sound.",28,1000,DIM)+16
R(30,y,1050,y+150,TILE); T(56,y+12,"Only if that fails: one small mark on the right",31,INK,True)
cy=y+98
eye(100,cy,14); T(136,cy-20,"found",28)
E(376,cy-7,424,cy+7,INK); T(440,cy-20,"losing him",28); L([(690,cy),(738,cy)],3,GREY); T(754,cy-20,"free: it goes away",28); y+=176
H1("Does home still get hit?")
R(30,y,1050,y+250,TILE); T(56,y+12,"Yes, if the raid was called there",32,RED,True)
g=y+168; L([(50,g),(430,g)],5,SNOW); house(330,g); [bug(80+k*48,g-(k%2)*8) for k in range(4)]
P(470,y+64,"Three waves, about 14 machines, even if he escapes. The chase follows him, not the house.",28,560); T(56,y+200,"Called in the wild: home is safe, unless he leads them there.",28,COLD,True); y+=276
H1("Scouts")
y=P(40,y-4,"Lone walkers with one lamp. They never bite. They look, and they call.",28,1000,DIM)+10
R(30,y,1050,y+270,TILE); g=y+194
G([(188,g-54),(420,g-110),(420,g)],AMB); L([(50,g),(1030,g)],5,SNOW); scout(172,g,way=1); man(380,g,RED)
T(60,y+14,"Sees him: calls for 8 s",28,RED,True); T(60,g+14,"within 40 m, then he is found",26,DIM)
scout(600,g,way=1); R(730,g-86,748,g,INK,2); man(850,g,COLD); fl(920,g,.8)
T(590,y+14,"A wall between: walks past",28,COLD,True); T(590,g+14,"no warmth or light to see",26,DIM); y+=284
R(30,y,1050,y+114,TILE); y+=14
bl(("Four rifle shots stop it. The noise brings other scouts.","Or axe it, flash it, or step out of its sight.")); y+=40
H1("The first playground, in order")
R(30,y,1050,y+246,TILE); y+=16
bl(("1. The light turns, lands on the snow and follows him.","2. One sleeper's beat calls it. One raid on its own clock.","3. Wanted, trees, a roof, the chase. First play.","4. Two flashbangs. Second play.","5. Two scouts. Third play.")); y+=26
y=P(40,y,"The raid on home is not in this first version.",28,1000,DIM)+20
H1("To decide")
for q,a in (("1. Is the one sentence at the top the rule you meant?","Yes. Hiding makes wanted fall. It does not free him by itself."),("2. Should real cover work twice as fast as trees?","Yes. Rock, wall or roof: 30 s. Blizzard or trees: 60 s. Otherwise he has no reason to look for good cover."),("3. May a scout find an open fire at his camp and bring a raid?","Yes, but not on the first night, and never through walls. This changes your 19 Dec rule that the camp stays calm.")):
    y=P(40,y,q,30,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],28,1000,DIM)+14
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-WATCH-1_sheet.png"); print(y,H)
import sys
if len(sys.argv)>1:
    n=0
    for t in range(0,im.height,1500): im.crop((0,t,W,min(t+1500,im.height))).save(sys.argv[1]+f"/w{n}.png"); n+=1
