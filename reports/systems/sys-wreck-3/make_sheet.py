import cold as K, numpy as np
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
W=K.W; S30=K.S30; BEST={'1':'up','2':'up','3':'near'}; ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
T(40,26,"Room for error",52,INK,True); y=P(40,96,"The first trip above the cliff, by the marked hand way. A proposal. Nothing is decided and nothing is built.",29,1000,DIM)+14
R(30,y,1050,y+368,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
for t in ("Today a little wind kills him on all three seeds: 1.4 m/s.","Even at the crash, in made clothes, that wind kills him in 11 minutes.","With my change, 3 m/s still kills him. He must stay home on such a day.","With my change he can reach the wreck without the suit, if he makes no mistake.","With my change, nights behind walls get milder too.","All of this is counted, not played."):
    E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y+=40; H1("He dies or he lives")
y=P(40,y,"Each square is one walk from the crash to the wreck, with the suit found at the top.",27,1000,DIM)+14
def grid(x0,y0,s,**k):
    for j,f_ in enumerate((1,.85,.7)):
        for i,v in enumerate((1.2,1.4,1.7,2.)):
            z=K.first(s,1/f_,v,**k); ok=z.dead is None; c=RED if not ok else GREEN if z.lowh>=99 else (214,168,84); a,b=x0+i*62,y0+j*56; R(a,b,a+56,b+50,c,6)
            if not ok: L([(a+18,b+15),(a+38,b+35)],5,BG); L([(a+38,b+15),(a+18,b+35)],5,BG)
for n,kk in (("Today",lambda s:{}),("With the two changes",lambda s:dict(chill=K.late,to=BEST[s]))):
    T(40,y,n,31,INK,True); y+=46
    for q,s in enumerate('123'):
        X=196+q*290; T(X,y,"Seed "+s,25,DIM,True); grid(X,y+36,s,**kk(s))
        for i,v in enumerate(("1.2","1.4","1.7","2.0")): T(X+i*62+9,y+208,v,22,DIM)
    for j,t in enumerate(("Normal","15% slower","30% slower")): T(40,y+46+j*56,t,25,INK)
    T(40,y+208,"Wind, m/s",22,DIM); y+=262
x=40
for c,t in ((GREEN,"Lives, not hurt"),((214,168,84),"Lives, hurt by the cold"),(RED,"Dead")): R(x,y+4,x+30,y+30,c,5); T(x+42,y,t,25,INK); x+=80+d.textlength(t,font=f(25,False))/S
y+=62; H1("The two changes")
def pic(x0,t1,t2): R(x0,y,x0+500,y+504,TILE); T(x0+22,y+14,t1,30,INK,True); P(x0+22,y+344,t2,26,456)
def man(x,yb,c,h=74): E(x-9,yb-h,x+9,yb-h+18,INK); L([(x,yb-h+20),(x,yb-28)],16,c); L([(x-1,yb-30),(x-9,yb)],7,INK); L([(x+1,yb-30),(x+9,yb)],7,INK)
pic(30,"1. Clothes keep out a light wind","Clothes from the bench and the suit stop a wind up to 2 m/s. One number. Bare or in a coat, the wind bites as today.")
b=y+310; G([(52,b),(508,b),(508,b+16),(52,b+16)],SNOW)
for i in range(4): L([(70,y+130+i*38),(178,y+130+i*38)],5,COLD); G([(178,y+120+i*38),(198,y+130+i*38),(178,y+140+i*38)],COLD)
L([(226,y+96),(226,b)],5,GREEN); man(290,b,WARM,120)
T(350,y+120,"2 m/s",28,COLD,True); T(350,y+160,"stopped",26,INK); T(350,y+212,"3 m/s",28,COLD,True); T(350,y+252,"bites",26,RED)
pic(550,"2. Seed 3: a nearer wreck","4 minutes past the top, not 12. Then a slow man is inside before dark. Seeds 1 and 2 stay as they are.")
for i,(s,to,c) in enumerate((("Today",'up',DIM),("Nearer",'near',WARM))):
    yy=y+120+i*100; k=430/26; t=[sum(q[1] for q in W['3'][n])/60*S30 for n in('low','climb',to)]; t=np.cumsum(t)+[0,.5,.5]
    T(572,yy-32,s,25,c,True); L([(572,yy+20),(572+t[2]*k,yy+20)],12,c); E(572+t[1]*k-10,yy+10,572+t[1]*k+10,yy+30,INK); R(572+t[2]*k-13,yy+7,572+t[2]*k+13,yy+33,WARM,4)
    L([(572+20*k,yy-6),(572+20*k,yy+46)],4,RED)
T(572,y+276,"30% slower.",23,DIM); T(572+20*430/26-92,y+276,"Dark, 20 min",23,RED); y+=534
H1("His warmth on the way")
y=P(40,y,"30% slower in a 2 m/s wind. Dot: the suit at the top.",27,1000,DIM)+14
for s in '123':
    R(30,y,1050,y+230,TILE); T(50,y+12,"Seed "+s,27,INK,True); X0=170; k=850/22; yb=y+190; L([(X0,yb),(X0+20.7*k,yb)],2,GREY); L([(X0+20*k,y+24),(X0+20*k,yb)],3,RED)
    for m in(5,10,15): T(X0+m*k-10,yb+6,str(m),21,DIM)
    T(X0+20*k-58,yb+6,"20, dark",21,RED); T(50,y+60,"Warmth",22,DIM)
    for kk,c in(({},RED),(dict(chill=K.late,to=BEST[s]),GREEN)):
        tr=[]; o=K.R.tick
        def tick(z,*a,**b): o(z,*a,**b); tr.append((z.t/60,z.w))
        K.R.tick=tick; z=K.first(s,S30,2.,**kk); K.R.tick=o; pts=[(X0+t*k,yb-w*1.4) for t,w in tr[::6]]; L(pts,6,c); e=pts[-1]
        if z.dead: T(e[0]+10,yb-42,"dead",25,RED,True)
        else: E(X0+z.log[2][0]*k-9,yb-z.log[2][1]*1.4-9,X0+z.log[2][0]*k+9,yb-z.log[2][1]*1.4+9,INK); R(e[0]-10,e[1]-10,e[0]+10,e[1]+10,WARM,4)
    y+=244
T(40,y,"Red: today.",25,RED,True); T(190,y,"Green: with the changes.",25,GREEN,True); T(510,y,"Orange: the wreck.",25,WARM,True); y+=62
H1("What does not help")
for t in ("A stronger suit alone. A slow man dies before he finds it.","Fires on the way. Even four of them save him only on seed 1.","A wreck nearer on seeds 1 and 2. The wind is the killer there."): E(41,y+13,51,y+23,DIM); y=P(66,y,t,28,960)+6
y+=30; H1("The Watcher, much later")
y=P(40,y,"Degrees he must wear to go from the cold camp to 300 m and back in one day. Nothing here is decided.",27,1000,DIM)+16
for s,n in zip('123',(10,16,11)):
    T(40,y+4,"Seed "+s,26,INK,True); k=46; R(170,y,170+9*k,y+38,WARM,5); T(184,y+3,"Suit 9",25,BG,True); R(170+9*k+3,y,170+n*k,y+38,COLD,5); T(170+n*k+12,y+3,f"needs {n}",25,INK,True); y+=54
y=P(40,y+4,"Blue is what he must still earn:",28,1000,INK,True)+6
for a,b_ in (("Warmer layers","the next clothes, already the plan for height"),("Heat pack on his back","it must come from somewhere first"),("Hot meal at the camp","+4, but 4 minutes at most"),("A wall and a fire at the camp","without it he dies there at night"),("A nearer camp","he walks 19 of 20 minutes on seeds 1 and 2")):
    E(41,y+13,51,y+23,COLD); T(66,y,a,27,INK,True); T(450,y,b_,25,DIM); y+=44
im=im.crop((0,0,im.width,int(y+30)*S)).resize((1080,int(y+30)),Image.LANCZOS); im.save("SYS-WRECK-3_sheet.png"); print(im.size)
