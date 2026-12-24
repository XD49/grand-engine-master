from grow import *
WAYS=W; os.chdir(os.path.dirname(os.path.abspath(__file__))); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
W=WAYS; ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140); AMB=(214,168,84); PR,GG=(0,40),1.7; way0=way
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
T(40,26,"Time to turn back",52,INK,True); y=P(40,96,"The wind above the cliff grows as he walks. A proposal. Counted, not played.",29,1000,DIM)+14
y0=y; y+=62; bad=("If it grows before the top, he loses time and one to three suit walks fail.","On a windy day seed 2 still gives him only 40 seconds.","The howl, the snow at the edge and the bent walk are new work.","On 2 of 15 new worlds the wreck is so near that he gets there without the suit. 5 minutes past the top is safe.")
hh=62+len(bad)*42+52; R(30,y0,1050,y0+hh,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+hh+36; H1("The rule")
R(30,y,1050,y+480,TILE); b=y+430; e=y+230
G([(52,b),(300,b-8),(440,e),(1028,e-14),(1028,y+462),(52,y+462)],ROCK); L([(52,b),(300,b-8)],10,SNOW); L([(440,e),(1028,e-14)],10,SNOW)
def arrow(x,yy,l,w): L([(x,yy),(x+l,yy)],w,COLD); G([(x+l,yy-10),(x+l+18,yy),(x+l,yy+10)],COLD)
for i,(x,l) in enumerate(((452,24),(540,44),(640,70),(760,100),(900,100))): arrow(x,e-44-i*2,l,3+i); arrow(x,e-74-i*2,l,3+i)
for x in(80,190): arrow(x,b-60,24,3)
T(60,y+18,"He hears it here",30,INK,True); T(60,y+58,"A howl from above, all the climb",26,INK)
T(52,b-124,"Wind as today",26,COLD,True); T(600,y+18,"He feels it here",30,WARM,True); T(600,y+58,"Grows over the first 40 m",26,INK); T(600,y+94,"1.7 m/s stronger at the end",26,INK)
L([(440,e+30),(760,e+30)],4,INK); L([(440,e+20),(440,e+40)],4,INK); L([(760,e+20),(760,e+40)],4,INK); T(560,e+38,"40 m",28,INK,True)
y+=516; H1("What he feels, without the suit")
y=P(40,y,"Normal day. Seconds from the top of the climb. Green: he can still turn back and live.",27,1000,DIM)+16
X=lambda t: 150+(t+90)*2.82
for s in '123':
    z=walkY(s,1,1.2,PR,False,GG); g={k:round(t-z.top) for k,(t,_) in z.sg.items()}; dead=round(z.dead*60-z.top); l=latest(s,PR,G=GG); ye=y+44
    T(40,ye+8,"Seed "+s,27,INK,True)
    for a,bb,c in((-90,0,(86,104,120)),(0,l,GREEN),(l,dead,RED)): R(X(a),ye,X(bb),ye+50,c,3)
    T(X(-90)+12,ye+9,"Climb, he hears it",25,INK); T(X(0)+8,ye+9,f"{l} s",27,BG,True); T(X(l)+10,ye+9,"Too late",25,BG,True)
    T(X(dead)-110,ye-36,f"Dead {dead}",25,RED,True)
    sh=g['shiver']; L([(X(sh),ye-8),(X(sh),ye+74)],5,INK); T(X(sh)-20,ye+76,f"First shiver {sh}",25,INK,True)
    if g['w70']>0: bx=g['w70']; L([(X(bx),ye-8),(X(bx),ye+58)],4,WARM); T(X(bx)-64,ye-38,f"Bends {bx}",25,WARM,True)
    else: bx=g['w70']; T(X(bx)-110,ye-38,f"Bends {-bx} before",25,WARM,True); L([(X(bx),ye-8),(X(bx),ye+58)],4,WARM)
    y+=164
y=P(40,y+4,"If he turns back at the first shiver he lives, on all 15 new worlds too. He walks home with no warmth left and reaches the crash with 66 health or more.",29,1000,COLD,True)+30
H1("Seconds he has past the top")
y=P(40,y,"The last moment he can turn and live. The old ways of seeds 1 to 3.",27,1000,DIM)+10
T(46,y,"The wind grows over",25,DIM); T(330,y,"Seed 1",25,DIM); T(480,y,"Seed 2",25,DIM); T(630,y,"Seed 3",25,DIM); T(780,y,"Suit walks lived",25,DIM); y+=40
for nm,p,gg in(("40 m before the top",(40,0),1.6),("20 m before the top",(20,0),1.6),("10 m before the top",(10,0),1.6),("One step at the top",(0,0),1.6),("40 m past the top",PR,GG)):
    pick=p==PR; R(30,y,1050,y+54,TILE if pick else BG); T(46,y+9,nm,27,WARM if pick else INK,pick)
    for i,s in enumerate('123'): v=latest(s,p,G=gg); T(345+i*150,y+9,str(v),29,GREEN if v>=60 else AMB if v>=45 else RED,True)
    n=sum(walkY(s,x,v,p,True,gg).dead is None for s in W for x,v in CASES); T(800,y+9,f"{n} of 36",29,GREEN if n==36 else RED,True); y+=58
y=P(40,y+10,"Nobody lives without the suit in any row, on the old walks. My row uses 1.7 m/s, the others 1.6.",27,1000,DIM)+20
y+=16; H1("On a windy day, 2 m/s")
for i,s in enumerate('123'):
    v=latest(s,PR,wind=2.,G=GG); T(40+i*340,y,f"Seed {s}",27,DIM); T(40+i*340,y+34,f"{v} s",44,GREEN if v>=60 else RED,True)
y+=120
im=im.crop((0,0,W_*S if 'W_' in globals() else 1080*S,int(y+20)*S)).resize((1080,int(y+20)),Image.LANCZOS); im.save("SYS-WRECK-5_sheet.png"); print(im.size)
