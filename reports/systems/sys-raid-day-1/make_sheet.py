import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GRN=(120,176,140); DK=(44,50,57)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
T(40,26,"The first sleeper raid",52,INK,True); y=P(40,96,"Can he live through it? Counted from the code, setup of 20 Dec. Not played.",28,1000,DIM)+14
for x,c,a,b in ((30,GRN,"By day: yes","Take the core and run. Staying to shoot is death."),(550,WARM,"At dusk: with a camp","The fight can be won. Then he needs warmth within 200 m.")):
    R(x,y,x+500,y+150,TILE); R(x,y,x+10,y+150,c,0); T(x+32,y+14,a,36,c,True); P(x+32,y+66,b,27,440)
y+=180
bad=("At dusk 400 m is too far to walk home.","Up to 40 machines are alive when the core comes free.","The run out is risky: the newest bot died once in 10.","A wall one piece high does not stop them.","Two high, on three sides: 90 sticks.","The rifle and this raid exist in one test scene only.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=44; H1("The fight"); 
X0,X1=80,1020; gx=lambda s:X0+(X1-X0)*s/170; base=y+330
R(gx(120),y,gx(130),base,(52,74,62),0)
AT=[0,22,42,60,75,86,96,103,108]; N=[2,3,5,8,10,12,13,15,16]
for a,n in zip(AT,N):
    s=9.6+a; h=n*13; x=gx(s); R(x-13,base-h,x+13,base,WARM if s<112 else RED,3); T(x-(8 if n<10 else 15),base-h-34,str(n),24,INK,True)
L([(X0,base),(X1,base)],3,GREY); L([(gx(120),y),(gx(120),base)],4,GRN)
R(gx(133),base-150,gx(168),base-66,DK,8); P(gx(133)+12,base-142,"Waves 8 and 9 walk in now",24,170,RED,True)
T(gx(120)-150,y-2,"Core free",26,GRN,True)
for s in (0,30,60,90,120,150): T(gx(s)-12,base+10,f"{s} s",24,DIM)
y=base+54; y=P(40,y,"Bars: machines in each wave. Green band: 10 quiet seconds. That is his time to take the core and go.",26,1000,DIM)+36
H1("How well must he shoot?")
for n,v,t in (("10% hit",0,"overrun at 101 s"),("20% hit",56,"56% see the core free"),("25% hit",95,"95%"),("30% hit",100,"100%")):
    T(40,y+4,n,28,INK,True); R(200,y,700,y+42,DK,6)
    if v: R(200,y,200+5*v,y+42,GRN if v>90 else WARM,6)
    T(720,y+4,t,27,DIM); y+=56
y=P(40,y+6,"About one shot in four must hit. The hit share is a guess, so there is a row for each. He stands still, with no wall. The breaker is not counted.",26,1000,DIM)+36
H1("How far can his next warm place be?")
y=P(40,y,"In made clothes, on firm snow, after the raid. By the hour he lights the fire.",27,1000,DIM)+16
top=y; px=lambda v:330+680*v/800
rows=(("15:24","day",800,GRN),("16:36","day",550,GRN),("17:48","dusk",300,WARM),("19:00","dusk",200,WARM),("21:00","night",100,RED),("22:00","night",0,RED))
for a,b,v,c in rows:
    T(40,y+6,a,28,INK,True); T(140,y+6,b,28,DIM); R(330,y,1010,y+44,DK,6)
    if v: R(330,y,px(v),y+44,c,6)
    T(px(v)+12 if v not in (800,300) else px(v)-90,y+6,f"{v} m" if v else "none",27,INK,True); y+=56
L([(px(400),top-6),(px(400),y)],4,INK); T(px(400)-150,y+4,"The crash is 400 m away",25,INK,True); y+=52
H1("The fix for dusk: his own camp")
m0=y; R(30,m0,1050,m0+270,(196,206,216),12); gy=m0+180
xs,xc,xh=140,490,900
L([(xs,gy),(xh,gy)],5,(60,110,170))
R(xs-34,gy-60,xs+34,gy-6,(92,100,108),6); E(xs-10,gy-44,xs+10,gy-24,WARM); G([(xs+48,gy-6),(xs+60,gy-44),(xs+72,gy-6)],WARM)
R(xc-46,gy-52,xc+46,gy-4,(140,104,70),0); G([(xc-56,gy-52),(xc,gy-92),(xc+56,gy-52)],(96,72,50)); R(xc-12,gy-34,xc+12,gy-4,WARM,0)
R(xh-60,gy-44,xh+60,gy-4,(92,100,108),20)
for x,t in ((xs,"Sleeper"),(xc,"His camp, lit"),(xh,"Crash")): w=d.textlength(t,font=f(28,True))/S; T(x-w/2,gy+12,t,28,(30,36,42),True)
T(xs+110,gy-44,"150 to 200 m",27,(30,36,42),True); T(xc+150,gy-44,"tomorrow",27,(30,36,42),True)
y=m0+286; y=P(40,y,"He runs there with the core and stays the night. Nearer than 150 m the machines still follow him. At 19:00 in the coat, in deep snow, no camp is near enough.",27,1000,DIM)+36
H1("Night: very hard, with no extra rule")
y=P(40,y,"The farthest sleeper he can go for and come home safe, in made clothes.",27,1000,DIM)+14
for a,v in (("Leaves 17:48","225 m"),("Leaves 19:00","150 m"),("Leaves 21:00","50 m"),("22:00 and later","none")):
    R(30,y,1050,y+52,TILE); T(56,y+9,a,28,INK,True); T(560,y+9,v,28,RED if v in("none","50 m") else WARM,True); y+=60
y=P(40,y+4,"In the dark he also sees them later. If he first shoots at 15 m, 30% hits no longer give 100% but 45%. That distance is a guess.",26,1000,DIM)+36
H1("My picks for the first test")
for t in ("Start in the morning. Then the test is about the raid only.","Leave the raid's numbers alone until you have played it.","Watch the run out first. Its first 20 seconds are the most dangerous."): E(45,y+13,57,y+25,GRN); y=P(74,y,t,28,950)+10
y+=30; H1("To decide, when dusk is tested"); y=P(40,y,"May dusk ask him to prepare a camp first?",29,1000,INK,True)+4; y=P(74,y,"My pick: yes. Other choice: the sleeper 200 m from the crash.",28,950,WARM)
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save("SYS-RAID-DAY-1_sheet.png")
