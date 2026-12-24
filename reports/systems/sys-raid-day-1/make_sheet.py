import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GRN=(120,176,140); DK=(44,50,57)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
T(40,26,"The first sleeper raid",52,INK,True); y=P(40,96,"Can he live through it? Counted from the code, setup of 20 Dec. Not played.",28,1000,DIM)+14
for x,c,a,b in ((30,GRN,"By day: yes","Take the core and run. Staying to shoot is death."),(550,RED,"At dusk: no","He can win the fight. He freezes on the way home.")):
    R(x,y,x+500,y+150,TILE); R(x,y,x+10,y+150,c,0); T(x+32,y+14,a,36,c,True); P(x+32,y+66,b,27,440)
y+=180
bad=("Up to 40 machines are alive when the core comes free.","In the bot's runs out, 6 of 24 died.","A wall one piece high does not stop them.","Two high, on three sides: 90 sticks.","The rifle and this raid exist in one test scene only.")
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
H1("Latest hour to light the fire")
y=P(40,y,"To be home, 400 m away, with some warmth left.",27,1000,DIM)+16
cx=lambda h:300+(1020-300)*(h-14)/6; top=y
rows=(("Coat","firm",16.3,16.9),("Coat","deep",None,14.95),("Made","firm",16.75,17.35),("Made","deep",15.25,15.85),("Suit","firm",17.2,17.8),("Suit","deep",15.7,16.3))
R(cx(17.8),top,cx(19),top+6*58,(66,62,70),0); R(cx(19),top,cx(20),top+6*58,(52,66,104),0)
for a,b,s,l in rows:
    T(40,y+8,f"{a}, {b} snow",26,INK,True)
    if s: R(cx(14),y+8,cx(s),y+46,GRN,0)
    R(cx(s or 14),y+8,cx(l),y+46,WARM,0); y+=58
for h in range(14,21): T(cx(h)-26,y+8,f"{h}:00",22,DIM)
y+=50
for c,t,x in ((GRN,"safe",40),(WARM,"just lives",190),((66,62,70),"it looks like dusk",400),((52,66,104),"night",720)): R(x,y+4,x+28,y+32,c,4); T(x+38,y+2,t,25,DIM)
y+=52; y=P(40,y,"When it looks like dusk, it is already too late to start.",29,1000,INK,True)+36
H1("My picks for the first test")
for t in ("Start in the morning. Then the test is about the raid only.","Leave the raid's numbers alone until you have played it.","Fix the run out and the breaker first. That is where the bot dies."): E(45,y+13,57,y+25,GRN); y=P(74,y,t,28,950)+10
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save("SYS-RAID-DAY-1_sheet.png")
