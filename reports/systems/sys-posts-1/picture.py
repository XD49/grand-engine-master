import sys,math
o=[]; W="#8a6642"; WD="#6b4c30"; E="#5b534b"; SN="#d3dce1"; RK="#6e7a84"; GO="#8fd694"; BAD="#ff8d7a"; MID="#ffd27a"
def R(x,y,w,h,f,s="none",e=""): o.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{f}" stroke="{s}" {e}/>')
def T(x,y,t,c="#b9c5cc",z=16.5,a="start",b=400): o.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{b}">{t}</text>')
def G(p,f): o.append('<polygon points="'+" ".join(f"{x:.1f},{y:.1f}" for x,y in p)+f'" fill="{f}"/>')
def card(x,y,w,h,t,sub,c): 
    R(x,y,w,h,"#1d2429","#33404a",'rx="8"'); T(x+18,y+32,t,"#fff",20,b=600)
    for k,s in enumerate(sub): T(x+18,y+h-22-24*(len(sub)-1-k),s,c if k==0 else "#b9c5cc")
def man(x,g,P): o.append(f'<circle cx="{x}" cy="{g-1.62*P}" r="{.14*P}" fill="#e8edf0"/>'); R(x-.17*P,g-1.45*P,.34*P,.75*P,"#e8edf0"); R(x-.14*P,g-.72*P,.12*P,.72*P,"#e8edf0"); R(x+.02*P,g-.72*P,.12*P,.72*P,"#e8edf0")
# row 1: slopes
P=36
for i,(a,t,s,c) in enumerate([(25,"25 degrees",["Easy. Longest post 2.1 m above the ground.","A floor can be 10 m deep before a post passes 4 m."],GO),(35,"35 degrees: my pick for the world's works",["Works. Longest post 3.2 m above the ground.","Deeper than about 7 m, he ties the posts or steps the floor."],GO),(45,"45 degrees",["Longest post 4.5 m: over 4 m it is weak without a brace.","The ground is bare rock here, so no post can go in."],BAD)]):
    x=30+i*620; y=100; card(x,y,600,440,t,s,c); t_=math.tan(math.radians(a)); x0=x+150; yb=y+(150 if a>40 else 175); f=lambda q: yb+q*P*t_*1
    L=-3.4; Rr=11.2
    lim=y+375; pts=[(x0+q*P,f(q)) for q in (L,Rr)]
    qe=min(Rr,(lim-yb)/(P*t_)); base=[(x0+L*P,max(y+50,f(L)))]; ql=max(L,(y+50-yb)/(P*t_))
    G([(x0+ql*P,f(ql)),(x0+qe*P,f(qe)),(x0+qe*P,lim),(x0+ql*P,lim)] if qe>=Rr else [(x0+ql*P,f(ql)),(x0+qe*P,lim),(x0+ql*P,lim)],RK if a>40 else E)
    n=.35 if a<40 else .0
    if n: G([(x0+ql*P,f(ql)-n*P),(x0+qe*P,f(qe)-n*P),(x0+qe*P,f(qe)),(x0+ql*P,f(ql))],SN)
    for q in (1.5,4.5):
        R(x0+q*P-.25*P,yb-4,.5*P,f(q)-yb+4+(.5*P if a<40 else 0),W if not(a>40 and q>4) else "#b5573f",WD)
    R(x0,yb-11,6*P,9,W,WD); man(x0+3*P,yb-11,P)
    q=4.5; T(x0+q*P+.45*P,yb+26,f"{q*t_:.1f} m","#fff",17,b=600); T(x0+3*P,yb-11-2.1*P,"6 m deep floor","#dfe6ea",15,"middle")
# row 2: ground
P=52; y=560
T(30,y+22,"What holds a post","#fff",22,b=600); T(660,y+22,"How long before it is weak","#fff",22,b=600); T(1280,y+22,"Later: the foundation block","#fff",22,b=600); y+=40
R(30,y,600,430,"#1d2429","#33404a",'rx="8"')
for i,(n,top,bot,c,reach,s) in enumerate([("Earth","s","e",GO,3,"goes in 0.5 m"),("Rock","","r",MID,3,"needs 2 stones"),("Bare rock, ice","","i",MID,1,"only stands"),("Snow alone","S","",BAD,0,"holds nothing")]):
    cx=30+80+i*146; g=y+240
    R(cx-64,g,128,80,E if bot in("e","") else RK if bot=="r" else "#7fa6b8"); 
    if n=="Earth": R(cx-64,g-22,128,22,SN)
    if n=="Snow alone": R(cx-64,g-70,128,70,SN)
    pb=g+.5*P if n=="Earth" else g-46 if n=="Snow alone" else g; R(cx-.25*P,y+110,.5*P,pb-y-110,W if c!=BAD else "#b5573f",WD)
    if n=="Rock": G([(cx-34,g),(cx-20,g-17),(cx-13,g)],"#aab4bb"); G([(cx+34,g),(cx+20,g-17),(cx+13,g)],"#aab4bb")
    w={3:62,1:26,0:0}[reach]
    if w: R(cx-w,y+100,2*w,10,W,WD)
    T(cx,y+74,f"reach {reach}" if reach else "falls",c,18,"middle",600); T(cx,y+348,n,"#fff",16,"middle",600); T(cx,y+371,s,"#b9c5cc",15,"middle")
T(48,y+410,"Reach = floor pieces out from the post. Today it is 3 everywhere.")
x=650; R(x,y,600,430,"#1d2429","#33404a",'rx="8"'); P=27; g=y+330; R(x+18,g,564,16,SN); R(x+18,g+16,564,22,E)
for cx,h,r,c,l in ((90,4,3,GO,"up to 4 m"),(230,8,2,MID,"4 to 8 m"),(350,9.6,1,BAD,"over 8 m")):
    R(x+cx-7,g-h*P,14,h*P+14,W,WD); R(x+cx-(r+.5)*13,g-h*P-8,(2*r+1)*13,8,W,WD); T(x+cx,g-h*P-18,f"reach {r}",c,17,"middle",600); T(x+cx,g+60,l,"#fff",16,"middle",600)
for cx in (450,540): R(x+cx-7,g-9.6*P,14,9.6*P+14,W,WD)
for h in (4,8,9.6): R(x+430,g-h*P-6,130,8,W,WD)
T(x+495,g-9.6*P-18,"reach 3",GO,17,"middle",600); T(x+495,g+60,"tied every 4 m","#fff",16,"middle",600)
T(x+18,y+415,"A tie starts the count again. So any height can be built.")
x=1270; R(x,y,600,430,"#1d2429","#33404a",'rx="8"'); P=40; 
G([(x+18,y+130),(x+582,y+365),(x+18,y+365)],E); 
for k,(a,b) in enumerate(((2,1),(3,2))): pass
fx=x+230; ft=y+175
for c in range(5):
    gx=fx+c*P; gh=y+130+(gx+P-x-18)*235/564
    q=ft
    while q<gh: R(gx,q,P,P,"#8b949b","#59636b"); q+=P
R(x+60,ft-2,170,8,"none"); 
R(fx,ft-9,5*P,9,W,WD); R(fx+30,ft-9-2.2*P,12,2.2*P,W,WD); R(fx+4.4*P,ft-9-2.2*P,12,2.2*P,W,WD); R(fx,ft-9-2.2*P-9,5*P,9,W,WD); man(fx+2.6*P,ft-9,P)
T(x+18,y+392,"Fills the gap to the ground. It counts as ground itself.",GO); T(x+18,y+415,"Holds on rock, carries heavy machines, holds back a cut bank.")
open(sys.argv[1],"w",encoding="utf8").write('<html><body style="margin:0;background:#151a1e"><svg xmlns="http://www.w3.org/2000/svg" width="1900" height="1050" font-family="Segoe UI"><text x="30" y="46" fill="#fff" font-size="29" font-weight="600">SYS-POSTS-1: a post holds as well as the ground it stands in</text><text x="30" y="78" fill="#b9c5cc" font-size="18">Side views. Slopes, posts and people are to scale in the top row. All limits are stand-ins of the Systems Designer. Nothing is from the game.</text>'+"".join(o)+'</svg></body></html>')
