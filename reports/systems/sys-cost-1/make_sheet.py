import sys
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
WOOD=(186,140,92); WD=(140,102,66); STN=(150,158,166); SD=(108,116,124)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def cube(x,y,w,h,c,s,k=14):
    G([(x,y),(x+w,y),(x+w+k,y-k),(x+k,y-k)],tuple(min(255,v+28) for v in c)); G([(x+w,y),(x+w+k,y-k),(x+w+k,y+h-k),(x+w,y+h)],s); R(x,y,x+w,y+h,c,1)
def planks(x,y,w,h,n=4): [L([(x+w*i/n,y+2),(x+w*i/n,y+h-2)],2,WD) for i in range(1,n)]
def camp(x,y): [E(x+a,y+62,x+a+26,y+82,STN) for a in (2,28,54)]; G([(x+42,y+6),(x+62,y+40),(x+54,y+64),(x+30,y+64),(x+22,y+40)],WARM); G([(x+42,y+32),(x+51,y+50),(x+42,y+64),(x+33,y+50)],INK)
def bench(x,y): cube(x+2,y+36,66,14,WOOD,WD); [R(x+a,y+50,x+a+9,y+84,WD,1) for a in (6,56)]
def lean(x,y): [L([(x+8+a,y+84),(x+42+a,y+14)],5,WOOD) for a in (0,12,24,36)]; L([(x+38,y+16),(x+84,y+16)],6,WD); L([(x+80,y+16),(x+80,y+84)],6,WD); [L([(x+12+b*8,y+76-b*17),(x+50+b*8,y+76-b*17)],3,WD) for b in range(4)]
def wall(x,y): cube(x+8,y+28,58,56,WOOD,WD); planks(x+8,y+28,58,56)
def floor(x,y): cube(x+4,y+54,64,12,WOOD,WD,24)
def stair(x,y): [cube(x+6+a*16,y+70-a*15,62-a*16,14+a*0,WOOD,WD,10) for a in range(4)]
def fbox(x,y): cube(x+6,y+36,58,48,WOOD,WD,24); planks(x+6,y+36,58,48,4); L([(x+6,y+50),(x+64,y+50)],3,WD)
def swall(x,y): cube(x+8,y+28,58,56,STN,SD); [L([(x+8,y+28+h),(x+66,y+28+h)],3,SD) for h in (19,38)]; [L([(x+8+a,y+28+h),(x+8+a,y+47+h)],3,SD) for a,h in ((30,0),(16,19),(44,19),(30,38))]
T(40,26,"What each building costs",50,INK,True)
y=P(40,96,"A proposal. Nothing here was timed in the game.",29,1000,DIM)+14
R(30,y,1050,y+232,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
for t in ("Trips say little for wood: every piece fits in one pack.","The real cost is chopping: one big tree is about 4.6 minutes.","No tree stands near the crash. The first day needs a forest.","Stone cannot be mined yet. Its price is for later."):
    E(61,y+13,71,y+23,RED); T(86,y,t,27); y+=40
y+=30; H1("One table")
y=P(40,y,"The pack is full at 500. The trip is 50 m out and 50 m back, about 1 minute in snow.",27,1000,DIM)+10
T(420,y,"cost",24,DIM); T(680,y,"weight",24,DIM); T(795,y,"trips",24,DIM); T(890,y,"a full pack",24,DIM); y+=34
for fn,n,c,c2,w,p in ((camp,"Campfire","3 stones, 2 sticks","and 3 kindling","11.5","42"),(bench,"Bench","12 sticks","as in the game now","24","20"),(lean,"Lean-to","24 sticks","now: 21 long poles","48","10"),
(wall,"Wood wall","2 sticks","now: 3","4","122"),(floor,"Floor or roof","1 stick","now: 2","2","245"),(stair,"Stairs","2 sticks","now: 3","4","122"),(fbox,"Fence box","12 sticks","4 walls, 4 floors","24","20"),(swall,"Stone wall","3 stone blocks","not in the game yet","60","8")):
    R(30,y,1050,y+104,TILE); fn(50,y+6); T(168,y+30,n,32,INK,True); T(420,y+16,c,30,WARM,True); T(420,y+58,c2,24,DIM); T(680,y+30,w,30); T(810,y+30,"1",30,INK,True); T(890,y+30,"builds "+p,28); y+=114
y+=20; H1("Wood costs chopping. Stone costs hauling.")
y=P(40,y,"The same wall, 10 m long and 2 high:",28,1000)+10
for fn,n,a,k in ((wall,"Wood","40 sticks, weight 80",1),(swall,"Stone","60 blocks, weight 1200",3)):
    R(30,y,1050,y+112,TILE); fn(50,y+8); T(168,y+14,n,32,INK,True); T(168,y+60,a,26,DIM)
    for i in range(k): x=600+i*66; R(x,y+34,x+44,y+84,COLD,9); R(x+8,y+58,x+36,y+78,TILE,3); L([(x+12,y+34),(x+16,y+24),(x+28,y+24),(x+32,y+34)],4,COLD)
    T(820,y+38,f"{k} full pack{'s' if k>1 else ''}",30,WARM,True); y+=122
y+=20; H1("The first hut, in one day")
y0=y; R(30,y,1050,y+300,TILE)
def hut(ox,oy):
    c=46
    for i in range(4):
        for j in range(2):
            if i==1: continue
            R(ox+i*c,oy+j*c,ox+i*c+c,oy+j*c+c,WOOD,1); [L([(ox+i*c+k,oy+j*c+2),(ox+i*c+k,oy+j*c+c-2)],2,WD) for k in (15,30)]
        for j in range(2):
            a=ox+4*c+i*24; b=oy+j*c-i*20; G([(a,b),(a+24,b-20),(a+24,b-20+c),(a,b+c)],WD); L([(a,b),(a,b+c)],2,BG)
    R(ox+c,oy,ox+2*c,oy+2*c,BG,0)
    for i in range(4):
        for j in range(4): a=ox+i*c+j*24; b=oy-j*20; G([(a,b),(a+c-3,b),(a+c+21,b-18),(a+24,b-18)],tuple(v+26 for v in WOOD))
    x=ox+c+23; g=oy+2*c; E(x-9,g-80,x+9,g-62,INK); L([(x,g-62),(x,g-30)],10,INK); L([(x,g-32),(x-8,g)],6,INK); L([(x,g-32),(x+8,g)],6,INK)
hut(70,y+150); T(420,y+24,"22 walls, 16 roof pieces",32,INK,True); T(420,y+74,"4 x 4 m outside, 2 walls high",28,DIM); T(420,y+114,"2.6 x 2.6 m inside, one doorway",28,DIM)
P(420,y+166,"Below: the hut, a bench and a campfire. Chopping, walking and placing. No firewood, no fights.",27,600); y+=318
y=P(40,y,"How much of the 20 minutes of light it takes:",28,1000)+8
X,WW=330,470
for n,s,m,st,c in (("6 a wall, 6 a floor","agreed 12-18",25.6,243,RED),("3 a wall, 2 a floor","in the game now",13.1,113,GREY),("2 a wall, 1 a floor","my pick",9.5,75,WARM)):
    T(40,y,n,26,INK,True); T(40,y+32,s,23,DIM); R(X,y+6,X+WW*m/20,y+52,c,5); T(X+WW*m/20+12 if m<12 else X+14,y+12,f"{m:.0f} min, {st} sticks" if m!=9.5 else "9.5 min, 75 sticks",26,INK,True); y+=78
L([(X+WW,y-240),(X+WW,y-10)],3,COLD); T(X+WW-60,y-6,"sunset",24,COLD); y+=44
H1("To decide")
for q,a in (("1. Wall 2 sticks and floor 1, not 6 and 6? Stairs 2?","My answer: yes. The first hut takes about half a day of light."),("2. Lean-to from 24 sticks, not long poles?","My answer: yes. One kind of wood for all building."),("3. May he split logs at the tree and carry only sticks?","My answer: yes. Then stone is the heavy one.")):
    y=P(40,y,q,30,1000,INK,True); y=P(40,y,a,28,1000,WARM)+16
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-COST-1_sheet.png"); print(im.size)
if len(sys.argv)>1:
    for i in range(0,im.size[1],1400): im.crop((0,i,W,min(i+1400,im.size[1]))).save(f"{sys.argv[1]}/cost_{i//1400}.png")
