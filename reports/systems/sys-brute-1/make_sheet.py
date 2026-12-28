import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4200"))
GRN=(120,176,140); DK=(44,50,57)
def E(a,b,c,e,fill): d.ellipse([v*S for v in (a,b,c,e)],fill=fill)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def poly(p,c): d.polygon([(a*S,b*S) for a,b in p],fill=c)
T(40,26,"The big one in the swarm",50,INK,True); y=P(40,96,"A proposal. Nothing is built. The bodies are sketches at true size, not Art's drawings. Numbers with * are stand-ins.",28,1000,DIM)+16
bad=("It makes the first raid harder: he holds 76 of 100, not 100.","At one hit in five he holds only 25 of 100.","How often a person hits is a guess. Nothing was run in Unity.","There is little for it to drop today.","The charger comes in the same raid, as a third big body.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=40; H1("What he sees")
M=78; g=y+5.3*M+30; R(30,y,1050,g+92,(196,203,209)); K=(52,58,65); L([(40,g),(1040,g)],3,(150,158,165))
def swarf(x,k,load=False):          # side view, k = size against the small one in the game
    l,w,b,h=1.05*k*M,0,.63*k*M,.33*k*M; t=g-b-h
    for i in range(4):
        a=x+l*(.12+.25*i); q=-1 if i<2 else 1; L([(a,g-b),(a+q*.16*k*M,g-b-.12*k*M),(a+q*.26*k*M,g)],max(3,.06*k*M),K)
    poly([(x+.06*l,t+h*.35),(x+.3*l,t),(x+.8*l,t),(x+l,t+h*.45),(x+.92*l,t+h),(x+.05*l,t+h)],K); e=.07*k*M; E(x+l-2*e,t+h*.5-e,x+l,t+h*.5+e,(255,140,50))
    if load:
        R(x+.24*l,t-.30*M,x+.72*l,t+4,(120,92,62),5); L([(x+.36*l,t-.30*M),(x+.36*l,t+4)],3,K); L([(x+.6*l,t-.30*M),(x+.6*l,t+4)],3,K); E(x+.44*l,t-.44*M,x+.44*l+18,t-.44*M+18,(255,196,70))
x=60; E(x+4,g-1.8*M,x+30,g-1.8*M+26,K); R(x,g-1.46*M,x+34,g-.8*M,K,8); R(x+2,g-.85*M,x+14,g,K,3); R(x+20,g-.85*M,x+32,g,K,3)
swarf(150,1); swarf(300,1.7,True)
cx=520; R(cx,g-1.5*M-6,cx+3*M,g-.45*M,K,8); [R(cx+a*M,g-.5*M,cx+(a+.25)*M,g,K,3) for a in (.15,.8,1.9,2.6)]; R(cx+2.72*M,g-1.3*M,cx+3*M,g-1.05*M,(255,140,50),3)
kx=850; R(kx,g-4.6*M,kx+1.5*M,g-2.3*M,K,10); R(kx+.45*M,g-5.3*M,kx+1.05*M,g-4.55*M,K,8); [R(kx+a*M,g-2.4*M,kx+(a+.42)*M,g,K,5) for a in (.1,.95)]; R(kx-.55*M,g-4.4*M,kx-.15*M,g-1.6*M,K,6); R(kx-.95*M,g-1.75*M,kx-.02*M,g-.95*M,K,5)
D=(38,44,50)
for x0,a,b in ((40,"He","1.8 m"),(146,"Small","1.0 m"),(300,"THE BIG ONE","1.6 m high*"),(548,"Charger","in the raid now"),(836,"Knocker","next zone, 5.3 m")): T(x0,g+10,a,26,(150,70,10) if "BIG" in a else D,True); T(x0,g+46,b,24,D)
y=g+116; y=P(40,y,"Its load is tied on its back with a light on it. He sees what he will get. It never charges and has no hammer.",27,1000,DIM)+36
H1("How it is different")
for a,t in (("1","It comes straight at him. It does not circle or wait for its turn."),("2","Shots do not push it back."),("3","It rears up for 0.8 s* before it bites. Then he steps away or shoots its eye.")):
    R(40,y,84,y+44,WARM,8); T(54,y+1,a,30,BG,True); y=max(P(104,y+3,t,28,920)+12,y+58)
y+=20
for x0,t in ((430,"Small"),(700,"Big")): T(x0,y,t,28,WARM if t=="Big" else INK,True)
y+=44
for a,b,c in (("Health","20","60*"),("Body hits","2","6"),("Eye hits","1","2*"),("Speed","his walk, 2.2 m/s","2.6 m/s*"),("Bite","14","28*")):
    R(30,y,1050,y+48,TILE,6); T(50,y+6,a,27); T(430,y+6,b,27); T(700,y+6,c,27,WARM,True); y+=54
y+=36; H1("How often: every sixth machine")
for i in range(18):
    bg=i%6==5; X=50+i*55; r=22 if bg else 12; E(X+22-r,y+26-r,X+22+r,y+26+r,WARM if bg else GREY)
y+=70
for a,b in (("Raid of 27 machines","23 small and 4 big"),("Raid of 40 machines","34 small and 6 big"),("53, until the ice is off","45 small and 8 big")): T(40,y,a,28); T(430,y,b,28,WARM,True); y+=42
y=P(40,y+4,"The first one comes with wave 3. He kills about 4 before the ice is off.",27,1000,DIM)+36
H1("Does he hold until the ice is off?"); T(430,y,"one hit in four",26,DIM); T(745,y,"30% hit",26,DIM); y+=40
for t,a,b in (("No big ones, as today",100,100),("Every sixth (my pick)",76,97),("One big in five waves",96,99),("One added to every five",40,77)):
    T(40,y+4,t,28,INK,"pick" in t)
    for x0,v in ((430,a),(745,b)):
        R(x0,y,x0+200,y+42,DK,6); R(x0,y,x0+2*v,y+42,GRN if v>=90 else WARM if v>=50 else RED,4); T(x0+212,y+4,f"{v}%",27)
    y+=56
y=P(40,y+4,"Machines sent: 53, 53, 54 and 63.",27,1000,DIM)+36
H1("Health 60 or 40? He holds"); T(430,y,"one hit in five",26,DIM); T(745,y,"one hit in four",26,DIM); y+=40
for t,a,b in (("No big ones",93,100),("Health 40",63,96),("Health 60 (my pick)",25,76)):
    T(40,y+4,t,28,INK,"pick" in t)
    for x0,v in ((430,a),(745,b)):
        R(x0,y,x0+200,y+42,DK,6); R(x0,y,x0+2*v,y+42,GRN if v>=90 else WARM if v>=50 else RED,4); T(x0+212,y+4,f"{v}%",27)
    y+=56
y+=36
H1("What it drops: four big ones")
for i in range(4):
    X=40+i*255; q=i==2; R(X,y,X+235,y+190,TILE); E(X+100,y+18,X+136,y+54,(255,196,70) if q else GREY)
    T(X+20,y+66,"Gear" if q else "Supplies",28,(255,196,70) if q else INK,True); P(X+20,y+104,"a gun, clothes or an injector" if q else "1 magazine* and its part",25,200,DIM)
y+=206; y=P(40,y,"Always one of every four* carries gear; which one changes. He walks over supplies to take them. Only gear needs his hand. If it leaves alive, it takes its load with it. Small ones still drop only ammo and scrap.",27,1000,DIM)+36
H1("Questions, with my pick")
for t in ("1. How often? Every sixth machine (my pick), or one in every five waves.","2. Does every big one drop something? My pick: yes, and one in four carries gear.","3. How tough at first? Health 60 (my pick), or 40."): y=P(40,y,t,28,1000)+10
im=im.crop((0,0,W*S,int((y+30)*S))); im.resize((W,int(y+30)),Image.LANCZOS).save("SYS-BRUTE-1_sheet.png"); print(y)
