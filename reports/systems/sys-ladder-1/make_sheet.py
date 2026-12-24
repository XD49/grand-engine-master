import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140); AMB=(214,168,84)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def P2(x,y,t,z,w,c=INK,b=False): return P(x,y,t,z,w,c,b)
T(40,26,"Eight steps up",52,INK,True); y=P(40,96,"The cold side. A proposal. Counted, not played. Heights are first numbers.",29,1000,DIM)+14
y0=y; y+=62; bad=("Cold alone is a weak lock on steps 7 and 8.","The best gear makes the blizzard ring warm.","Steps 6 to 8 hold only about 7% of the land.","It needs eight lines where the wind steps up. None is built."); hh=62+len(bad)*42+14; R(30,y0,1050,y0+hh,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+hh+36; H1("The mountain"); y=P(40,y,"Each line: stronger wind. In the gear of the step before, he dies.",27,1000,DIM)+16
D=[("25 m","+6","Made clothes",None),("50 m","+9","Flight suit","3.5 min"),("100 m","+13","The last clothes","3.3 min"),("175 m","+17","Heat pack","3.4 min"),("275 m","+23","Pack, vehicle to here","3.5 min"),("400 m","+30","Pack, climbing gear","3.1 min"),("560 m","+40","Pack, climbing gear","6.3 min"),("765 m, the top","+52","Pack, climbing gear","6.7 min")]
rh=104; T(620,y,"He must wear",24,DIM); T(850,y,"Old gear: dead in",24,DIM); y+=40; top=y
for i in range(8):
    k=7-i; yy=top+i*rh; w=70+i*62; R(30,yy,1050,yy+rh-6,TILE,8); G([(30,yy+rh-6),(30,yy),(30+w-34,yy),(30+w+28,yy+rh-6)],ROCK); L([(30,yy+2),(30+w-34,yy+2)],6,SNOW)
    h,c,g_,dd=D[k]; col=GREEN if k<3 else WARM; tx=580
    T(44,yy+30,str(k+1),38,INK,True)
    T(tx-20,yy+12,c,36,col,True); T(tx+80,yy+12,h,27,INK,True); T(tx+80,yy+50,g_,25,DIM)
    if dd: T(910,yy+30,dd,27,RED if k<6 else AMB,True)
y=top+8*rh+10
x=40
for c,t in((GREEN,"Clothes"),(WARM,"Clothes and a heat pack that burns fuel"),(AMB,"Too slow: a weak lock")): R(x,y+4,x+30,y+30,c,5); T(x+42,y,t,25,INK); x+=74+d.textlength(t,font=f(25,False))/S
y+=66; H1("Clothes stop, the pack takes over"); y=P(40,y,"Degrees he wears on each step. Clothes stop at +13, or the night at home gets free.",27,1000,DIM)+14
k=15.5
for i,(a,b_) in enumerate(((6,0),(9,0),(13,0),(13,4),(13,10),(13,17),(13,27),(13,39))):
    T(40,y+4,f"Step {i+1}",26,INK,True); R(160,y,160+a*k,y+36,GREEN,5)
    if b_: R(160+a*k+3,y,160+(a+b_)*k,y+36,WARM,5)
    T(172+(a+b_)*k,y+3,f"+{a+b_}",25,INK,True); y+=46
y+=26; H1("When the pack goes out"); y=P(40,y,"How long he lives at the end of the step, by day.",27,1000,DIM)+14
for i,(n,t,c) in enumerate((("Step 4","7.6 min",GREEN),("Step 5","2.8 min",AMB),("Step 6","94 s",RED),("Step 7","60 s",RED),("Step 8","41 s",RED))): T(40+i*204,y,n,26,DIM); T(40+i*204,y+34,t,38,c,True)
y+=112; H1("Where things run out")
for a,b_ in (("Clothes","After step 3. My choice: it keeps the night at home dangerous."),("Walking ground","At about 400 m. Above it he climbs."),("Wind","At 14 m/s, step 6. More would push him about."),("One day","On step 5. The top is about 50 minutes away. So he needs camps."),("Camp without the pack","At 400 m. Higher, the pack must burn all night.")): T(40,y,a,27,INK,True); y=P(360,y,b_,27,680,DIM)+10
y+=26; H1("To decide"); y=P(40,y,"Do his clothes stop getting warmer after step 3, and a heat pack that burns fuel carries him from there?",30,1000,INK,True)+6; y=P(40,y,"My pick: yes. The other choice: ever warmer clothes. Simpler, but from step 4 the night at home is free.",28,1000,WARM)
im=im.crop((0,0,im.width,int(y+30)*S)).resize((1080,int(y+30)),Image.LANCZOS); im.save(HERE+"/SYS-LADDER-1_sheet.png"); print(im.size)
