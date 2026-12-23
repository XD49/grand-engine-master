src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index("def tin(")].replace("H=3900","H=9000"))
SNOW=(214,224,232); WATER=(38,74,104); ICE=(150,196,222); ROCK=(92,98,106); EARTH=(62,58,55)
def man(x,y,c=INK,pack=False):
    E(x-9,y-74,x+9,y-56,c); R(x-10,y-54,x+10,y-22,c,5); L([(x-5,y-24),(x-7,y)],7,c); L([(x+5,y-24),(x+7,y)],7,c)
    if pack: R(x-30,y-60,x-10,y-20,WARM,5)
def bot(x,y,c=RED): R(x-15,y-24,x+15,y-8,c,5); L([(x-10,y-10),(x-15,y)],5,c); L([(x+10,y-10),(x+15,y)],5,c); E(x+4,y-20,x+10,y-14,INK)
def crack(x,y):
    for a,b in ((-46,10),(-20,20),(18,20),(44,9)): L([(x,y),(x+a*.5,y+b*.35),(x+a,y+b)],3,INK)
def flame(x,y,s=1): G([(x,y-52*s),(x+18*s,y-20*s),(x+13*s,y),(x-13*s,y),(x-18*s,y-18*s),(x-7*s,y-26*s)],WARM); G([(x,y-22*s),(x+8*s,y-6*s),(x,y),(x-8*s,y-6*s)],INK)
def rows(y,rs,w=280):
    for a,b in rs: T(48,y,a,28,WARM,True); y=max(P(48+w,y,b,28,1000-w-10),y+36)+8
    return y
T(40,26,"Ice, water, stone, oil",52,INK,True)
y=P(40,96,"Approved: ice and water, and five answers. One change since: marked NEW.",29,1000,DIM)+16
T(40,y,"The catch, first",36,RED,True); y+=52
for t in ("All four are ways to be hurt. Each needs a use for him, or it is only punishment.","Ice is the easiest one to make unfair, because snow hides it.","Falling stone costs the most to build. Nothing like it exists.","Oil failed once. It must pour as one pool first."): y=P(48,y,"- "+t,28,980)+4
# ICE
y+=26; T(40,y,"1. Ice: a road that counts weight",38,COLD,True); y+=62
R(30,y,1050,y+330,TILE); t=y+150
G([(30,t),(120,t),(330,t+140),(740,t+140),(940,t),(1050,t),(1050,y+316),(30,y+316)],EARTH)
G([(120,t),(330,t+140),(740,t+140),(940,t)],WATER)
G([(120,t),(940,t),(880,t+12),(700,t+44),(400,t+44),(190,t+12)],ICE)
man(215,t,INK,True); crack(215,t+2); man(360,t); [bot(500+i*34,t) for i in range(5)]; R(700,t-60,800,t-12,GREY,8); R(690,t-14,812,t,GREY,6)
T(150,t-112,"full pack: cracks",24,WARM,True); T(478,t-62,"machines",24,RED,True); T(690,t-94,"crawler: through",24,INK,True)
T(100,y+286,"edge 6 cm (now 7.5)",24,INK); T(470,y+296-6,"middle 30 cm",24,INK); T(850,y+286,"edge 6 cm",24,INK)
y+=348
y=rows(y,(("Silent","It holds, with room to spare. Alone with an empty pack, he is always silent at the edge."),("Creaks","From 90% of the limit. It holds, but nothing more: no jump, no second body."),("Cracks","Over the limit. He has 1.2 s to step back. At an edge he only wets his feet."),("Opened by","fire, blast, axe or shovel. A hole freezes over in one night."),("His use","A flat road. A trap: 14 small machines break river ice."),("NEW","Weights add up over 8 m, not 2 m. Machines walk spread out, so at 6 m the trap never broke. The price: at a 6 cm edge, he breaks through with one machine or one friend within 4 m. A loaded sled crosses only alone. Today's 7.5 cm edge holds all of these.")))
y+=14; T(40,y,"How thick must it be?",32,INK,True); y+=48
for nm,v,c in (("Small machine",4.1,RED),("Him, empty",4.8,WARM),("Motor sled",5.9,WARM),("Him, full pack",7.2,WARM),("Breaker",24,RED),("Crawler",34,WARM)):
    T(48,y,nm,27); q=max(6,v*17); R(300,y+5,300+q,y+33,c,4); T(312+q,y,f"{v:g} cm",27,INK,True); y+=42
y=P(48,y+6,"River ice is 15 cm. Pond middle is 30 cm.",27,980,COLD,True)
# WATER
y+=34; T(40,y,"2. Water: cold you carry with you",38,COLD,True); y+=56
y=P(48,y,"He cannot drown: ponds are waist deep. He gets wet, and wet makes the cold much stronger.",28,980)+16
T(48,y,"Seconds until his warmth is gone",30,INK,True); y=P(48,y+40,"In 0.9 m of water: a river mouth or an opened hole. Full bar, no wind.",25,980,DIM)+6
for nm,v in (("Day, with coat",124),("Day",89),("Night, with coat",94),("Night",73)):
    T(48,y,nm,27); q=v*4.6; R(300,y+5,300+q,y+33,COLD,4); T(312+q,y,f"{v} s",27,INK,True); y+=42
y+=10
y=rows(y,(("Dry again","At a good fire: 24 to 45 s. In the open: 8 minutes."),("Machines","New: water stops the small ones. A breaker only slows."),("His use","A moat. And a river that carries his logs down to him.")))
T(40,y,"Fire on ice",32,INK,True); y+=48
R(30,y,1050,y+250,TILE)
for i,(a,b,s) in enumerate((("5 min","dark pool",1.1),("10 min","hiss, steam",.75),("15 min","drops in, out",0))):
    x=60+i*330; th=(40,22,0)[i]; R(x,y+96,x+290,y+160,WATER,4); R(x,y+96,x+290,y+140,ICE,4)
    G([(x+70,y+96),(x+220,y+96),(x+205,y+140-th),(x+85,y+140-th)],WATER)
    if i==2: R(x+72,y+96,x+218,y+141,WATER,0)
    yy=y+(100,108,128)[i]
    L([(x+118,yy),(x+172,yy-8)],8,(120,92,64)); L([(x+118,yy-8),(x+172,yy)],8,(120,92,64))
    if s: flame(x+145,yy-4,s)
    if i==1:
        for k in (-34,0,34): L([(x+145+k,y+58),(x+139+k,y+42),(x+151+k,y+26),(x+145+k,y+10)],4,INK)
    T(x,y+170,a,27,WARM,True); T(x,y+206,b,26)
y+=262
y=P(48,y,"A camp fire on river ice. A big fire takes a third of the time. On a base of stones or green logs it never happens.",26,980,DIM)+12
T(40,y,"Wind and fire",32,INK,True); y+=48
y=rows(y,(("Small fire","Wind can blow it out. A wall or a pit saves it."),("Big fire","Wind feeds it: hotter, and it eats its wood faster.")))
# STONE
y+=26; T(40,y,"3. Falling stone: one good push",38,COLD,True); y+=62
R(30,y,1050,y+380,TILE); b=y+340
G([(30,y+366),(30,y+70),(190,y+70),(520,b),(1050,b),(1050,y+366)],ROCK)
for x,yy,r in ((130,y+48,24),(178,y+52,20),(152,y+22,16),(300,y+140,24),(395,y+222,22),(480,y+290,18)): E(x-r,yy-r,x+r,yy+r,SNOW)
for x in (600,650,705): bot(x,b)
for x,r in ((800,20),(858,14)): E(x-r,b-2*r,x+r,b,GREY)
man(980,b); L([(520,b+14),(870,b+14)],4,INK); T(560,b-86,"in its way",24,RED,True)
T(225,y+24,"loose ledge: a blast starts it",26,WARM,True); T(440,y+130,"4 to 6 s to the bottom",26,INK,True); T(735,b-122,"old stones: it runs this far",23,DIM)
y+=398
y=rows(y,(("It warns","Dust and small stones for one second. Then it comes."),("It runs on","26 m over bare flat ground, 10 m in deep snow."),("It stays","The stones lie there for good: steps up a cliff, or a closed path."),("His use","Clears a group below, once at each place. Opens a cave or a coal band.")))
# OIL
y+=26; T(40,y,"4. Oil: fire where he drew it",38,COLD,True); y+=62
R(30,y,1050,y+240,TILE)
for i,(nm,sub,top) in enumerate((("Dug channel","burns well",EARTH),("Snow","soaks in, dies",SNOW),("Still water","burns if held",WATER),("River","drifts, dies",WATER))):
    x=48+i*250; R(x,y+110,x+232,y+150,top,6)
    if i in (0,2): R(x+14,y+104,x+218,y+114,(18,18,20),4); [flame(x+40+k*50,y+106,.9) for k in range(4)]
    if i==1: R(x+60,y+110,x+170,y+140,(110,108,104),6); flame(x+116,y+110,.55)
    if i==3: R(x+20,y+106,x+60,y+113,(18,18,20),3); flame(x+40,y+108,.6); R(x+150,y+107,x+178,y+112,(18,18,20),2); L([(x+80,y+130),(x+140,y+130),(x+128,y+122)],4,INK)
    T(x+4,y+158,nm,27,INK,True); T(x+4,y+194,sub,25,DIM)
y+=258
y=rows(y,(("Too little","A 3 litre can makes a 3 m line. 10 litres make 10 m."),("Burns","50 seconds."),("His use","A trap lit when they stand in it. On a pond it burns them, then drops them through.")))
# ORDER
y+=26; T(40,y,"Build in this order",38,WARM,True); y+=56
for i,t in enumerate(("Ice warns and breaks","Water kills small machines","Fire, blast and tools open ice. He plays 1 to 3 together","A river that pushes, and carries logs","One stone rolls. Does it feel heavy?","A ledge of stones, started by a blast","Oil that runs and joins","Burning oil hurts machines. Oil on ice and water")): T(48,y,str(i+1),28,WARM,True); y=P(90,y,t,28,940)+6
y+=24; T(40,y,"First playground: ice and water",38,COLD,True); y+=56
y=P(48,y,"Steps 1 to 3 in one play. A medium job. Grey blocks stand in for the sled and the crawler.",28,980)+14
R(30,y,1050,y+560,SNOW); k=8; X=lambda m:60+m*k; Y=lambda m:y+30+m*6.6
DK=(30,40,48)
R(X(0),Y(58),X(60),Y(70),ICE,8); R(X(60),Y(58),X(118),Y(70),WATER,8)
E(X(20),Y(8),X(66),Y(42),ICE); E(X(28),Y(14),X(58),Y(36),(112,164,196))
G([(X(60),Y(58)),(X(70),Y(58)),(X(63),Y(29)),(X(54),Y(33))],WATER)
T(X(32),Y(18),"Pond 40 x 30 m",25,DK,True); T(X(34),Y(24),"30 cm thick",23,DK); T(X(3),Y(8),"edge 6 cm",25,DK,True)
T(X(71),Y(42),"river mouth: he falls in here",25,DK,True)
T(X(3),Y(61),"River ice 15 cm: lead 20 machines here",25,DK,True); T(X(84),Y(61),"open water",25,INK,True)
flame(X(100),Y(24),1); L([(X(96),Y(24)),(X(68),Y(38))],4,(190,90,30)); T(X(84),Y(9),"fire, 40 m away",25,DK,True)
[bot(X(8+m*4),Y(56)) for m in range(5)]
y+=580
y=rows(y,(("It passes if","he knows why the ice broke, and he leads machines onto it again without being asked."),("Can wait","Freezing over and saving the holes. The river's push comes in the second round.")))
y+=24; T(40,y,"Decided",38,WARM,True); y+=56
for t in ("Falling through the ice does not kill him.","Water kills the small machines and slows a breaker.","Fallen stones stay for good.","A rock fall kills him only if he is already hurt.","The oil can is 10 litres."): y=P(48,y,"- "+t,28,980)+4
y+=24; T(40,y,"Idea for later: the blue flame",38,(92,150,255),True); y+=56
for t in ("A weapon: a flamethrower or a grenade.","Oil and one rare substance that makes it hotter.","Machines stand heat up to a limit. This passes it, a wood fire does not."): y=P(48,y,"- "+t,28,980)+4
y=int(y+24); print(y); im=im.crop((0,0,W*S,y*S)).resize((W,y),Image.LANCZOS); im.save("SYS-ENV-1_sheet.png")
import sys
for i in range(0,y,1300): im.crop((0,i,W,min(y,i+1300))).save(sys.argv[1]+f"/c{i//1300}.png")
