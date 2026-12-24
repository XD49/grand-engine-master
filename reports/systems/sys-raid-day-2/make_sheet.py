import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4200"))
GRN=(120,176,140); DK=(44,50,57)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
T(40,26,"The raid: my count and the bot",50,INK,True); y=P(40,96,"Ten bot runs on seed 1, sleeper 1, at noon. All ten died. Counted by Systems, nothing run in Unity.",28,1000,DIM)+16
bad=("My first count was wrong here: 585 rounds. The bot had 71 to 129.","Nobody has won this raid yet.","The run home is not in my count.","The share of shots that hit is a guess for a person.","No bot has tried it in made clothes.","No walls in the count. The approved road allows them.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=40; H1("How the ten runs ended")
x=40
for n,c,t in ((5,RED,"raid, gun empty"),(1,RED,"run home, gun empty"),(2,WARM,"patrol, wood in his arms"),(2,COLD,"froze")):
    for i in range(n): R(x,y,x+88,y+88,c,10); x+=98
x=40; y+=104
for n,c,t in ((5,RED,"5: the raid, gun empty"),(1,RED,"1: the run home, gun empty"),(2,WARM,"2: the patrol, wood in his arms"),(2,COLD,"2: froze")):
    R(40,y+8,62,y+30,c,4); T(78,y,t,28); y+=42
y+=40; H1("Rounds")
gx=lambda v:330+660*v/585
for a,v,c in (("My first count",585,GREY),("Six spare",313,GRN),("The bot, run 1",128,RED)):
    T(40,y+6,a,28,INK,True); R(330,y,gx(v),y+46,c,6); T(gx(v)-70 if v>500 else gx(v)+14,y+6,str(v),28,INK,True); y+=60
y=P(40,y+4,"At the crash lie five cases with one magazine each. The bot opened one. With all five he has six spare magazines, and that is all there are at the crash. The patrol took 4 to 62 rounds before the fire was lit.",27,1000,DIM)+40
H1("Does he live until the ice is off?")
T(330,y,"The bot's 128 (run 1)",27,RED,True); T(700,y,"All cases, 313 rounds",27,GRN,True); y+=46
for h,a,b in (("20% hit",0,93),("25% hit",3,100),("30% hit",24,100),("40% hit",92,100)):
    T(40,y+4,h,28,INK,True)
    for x0,v,c in ((330,a,RED if a<50 else GRN),(700,b,GRN)):
        R(x0,y,x0+240,y+42,DK,6)
        if v: R(x0,y,x0+max(8,2.4*v),y+42,c,4)
        T(x0+254,y+4,f"{v}%",27)
    y+=56
y=P(40,y+6,"With 313 rounds and one hit in four he kills about 29 of 53 machines and uses about 230 rounds. If the patrol costs him 62 first, 20% hits give 83% and 25% still give 100%.",27,1000,DIM)+40
H1("The walk at noon: warmth left")
X0,X1=110,900; base=y+300; px=lambda s:X0+(X1-X0)*s/231; py=lambda w:base-280*w/100
for w in (0,50,100): L([(X0,py(w)),(X1,py(w))],1,GREY); T(50,py(w)-18,str(w),24,DIM)
WM=[(0,97),(30,87),(60,83),(90,73),(120,63),(150,51),(180,38),(210,21),(231,11)]
L([(px(a),py(b)) for a,b in WM],6,RED); L([(px(0),py(97)),(px(231),py(25))],4,GREY); L([(px(0),py(97)),(px(231),py(83))],5,GRN)
T(X1+12,py(83)-20,"83 made",26,GRN,True); T(X1+12,py(25)-24,"25 flat",26,DIM); T(X1+12,py(11)-14,"11 bot",26,RED,True)
for s in (0,60,120,180,231): T(px(s)-20,base+8,f"{s} s",24,DIM)
y=base+52; y=P(40,y,"Red: the bot in the coat (+3). Grey: my rule for the coat on flat ground. Green: my count for made clothes (+6). The day is free only in made clothes. That is the approved rule.",27,1000,DIM)+40
H1("Where he stands when the ice breaks")
m0=y; R(30,m0,1050,m0+560,(196,206,216),12); cx,cy=400,m0+250; k=28; D=(40,46,53)
E(cx-8*k,cy-8*k,cx+8*k,cy+8*k,(226,196,160)); R(cx-1.6*k,cy-1.2*k,cx+1.6*k,cy+1.2*k,COLD,4)
fx,fy=cx,cy+3.4*k; E(fx-14,fy-14,fx+14,fy+14,WARM)
bx,by=cx+1.5*k,cy+6.8*k; E(bx-12,by-12,bx+12,by+12,RED)
E(bx-3-9,by+1.3*k-3,bx-3+9,by+1.3*k+15,D); E(bx+1.2*k-4,by+.9*k-4,bx+1.2*k+14,by+.9*k+14,D)
gx2,gy=cx+2.6*k,cy; E(gx2-12,gy-12,gx2+12,gy+12,(40,130,76))
T(cx-1.35*k,cy-14,"ice",24,D,True); L([(gx2+14,gy),(690,gy-60)],3,D); P(700,gy-96,"Better at the end: beside the block",26,330,(24,96,54),True)
L([(bx+14,by),(690,by-40)],3,D); P(700,by-90,"The bot. Machines behind it are outside the ring",26,330,(160,50,40),True)
P(60,m0+16,"The blast kills inside this ring of 8 m",25,175,D,True); L([(fx-16,fy),(200,fy+76)],3,D); T(140,fy+76,"fire",26,D,True)
T(700,m0+500,"dark dots: machines (my guess)",24,D)
y=m0+590; H1("After the ice is off")
for t in ("120 s: the ice is off. He takes the core.","About 134 s: wave 8 and the breaker. About 139 s: wave 9.","My first page said no new machine comes. That was wrong.","So he goes at once and keeps one full magazine."):
    E(47,y+13,57,y+23,WARM); y=P(72,y,t,28,960)+8
im=im.crop((0,0,W*S,int((y+30)*S))); im.resize((W,int(y+30)),Image.LANCZOS).save("SYS-RAID-DAY-2_sheet.png"); print(y)
