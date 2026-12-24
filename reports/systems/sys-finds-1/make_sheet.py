from wood import *
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GREEN=(120,176,140); A="../../art/"
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def pic(p,box,x,y0,w,h):
    q=Image.open(A+p).convert("RGB").crop(box).resize((w*S,h*S),Image.LANCZOS); im.paste(q,(x*S,int(y0*S)))
T(40,26,"What the finds hold",52,INK,True); y=P(40,96,"The first trip above the cliff. A proposal. Nothing is decided and nothing is built. Pictures: Art, Blender, not the game.",28,1000,DIM)+14
WK=("8 pieces do not feed one fire from his arrival. He needs two short fires.","The roof hole sits over the fire. A heap falling in is not tested.","The snow in the door is a model. In the game it must be snow he can dig.","Seed 2 has no small find before the wreck. He gets less there.","The crash world allows only the rifle today. The pistol must be allowed first.","All of this is counted, not played.")
R(30,y,1050,y+72+len(WK)*42,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
for t in WK: E(57,y+13,67,y+23,RED); T(82,y,t,26); y+=42
y+=44; H1("What lies where")
C=[("The pilot, at the top","art-pilot-1/look_seat.jpg",(170,90,690,430),[("Flight suit, +9","worn at once"),("Nothing else","so he looks at the suit")]),
("The wreck","art-wreck-s1/close.jpg",(1050,570,1750,1028),[("4 wood inside, 4 outside","2 on arrival, 6 at dark"),("2 matches, kindling","without them he dies"),("1 injector",""),("1 officer's ration","hot: +4 for 4 minutes"),("A worn pistol","beside a dead crewman"),("2 powder, 40 metal","he can carry about 17 metal")]),
("Crate under a chute","art-sign-1/sheet.jpg",(180,500,640,801),[("1 rifle magazine",""),("1 tin of food","")]),
("Dead soldier's camp","art-sign-1/sheet.jpg",(1010,900,1540,1247),[("1 rifle magazine","in the open case"),("2 matches, no wood","he froze with matches left"),("1 cloth","his coat stays on him")]),
("Torn wing","art-sign-1/sheet.jpg",(230,40,690,341),[("1 powder","in the bag")])]
for n,p,b,it in C:
    h=max(300,76+len(it)*66); R(30,y,1050,y+h,TILE); w=400; ph=int(w*(b[3]-b[1])/(b[2]-b[0])); pic(p,b,46,y+16,w,ph); T(474,y+12,n,31,WARM,True); yy=y+64
    for a,c in it:
        E(476,yy+12,486,yy+22,COLD); T(500,yy,a,27,INK,True); yy+=33
        if c: T(500,yy,c,24,DIM); yy+=31
    y+=h+14
y+=26; H1("The night in the wreck"); y=P(40,y,"From full warmth, in the suit, seed 2. Night starts at 0 minutes, morning is at 10.",27,1000,DIM)+14
R(30,y,1050,y+330,TILE); X0=150; k=84; yb=y+270; s='2'; h=SEED[s][0]
L([(X0,yb),(X0+10*k,yb)],2,GREY); T(50,y+20,"Full",24,DIM); T(50,yb-22,"Empty",24,DIM)
for m in(0,2,4,6,8,10): T(X0+m*k-6,yb+10,str(m),23,DIM)
for r,c,t,dx in ((run(s,.92,.89),GREEN,"Wreck and fire",0),(run(s,.92,.89,on=lambda t:0),RED,"No fire: dead",0),(run(s,0,0),WARM,"No wreck: dead",0)):
    q=r['tr']; L([(X0+a*k,yb-w*2.2) for a,w,_,_ in q[::4]],6,c)
    if r['dead']: X=X0+r['dead']*k; L([(X-10,yb-10),(X+10,yb+10)],5,c); L([(X-10,yb+10),(X+10,yb-10)],5,c); T(X-60,yb-54,t,24,c,True) if c==WARM else T(X-62,yb-54,t,24,c,True)
    else: T(X0+7.2*k,yb-262+58,t,24,c,True)
y+=360
H1("How much wood"); y=P(40,y,"Pieces he needs until the storm is over, and what there is.",27,1000,DIM)+14
def row(t,parts,note=""):
    global y; T(40,y+4,t,25,INK); x=400
    for n,c in parts:
        for _ in range(n): R(x,y,x+38,y+36,c,4); x+=45
    T(x+8,y+3,note,24,DIM); y+=54
row("Two fires",[(2,GREEN),(6,GREEN)],"2 + 6"); row("Lit at dark, 20:00",[(6,GREEN)],"6"); row("From arrival, seed 1",[(12,RED)],"12"); row("Seed 2",[(10,RED)],"10"); row("Seed 3",[(8,RED)],"8"); row("Seed 3, nearer wreck",[(13,RED)],"13"); y+=10
row("What there is",[(4,WARM),(4,COLD),(4,GREY)],"12"); x=400
for t,c in(("In the wreck",WARM),("Outside",COLD),("From home",GREY)): R(x,y+2,x+26,y+28,c,4); T(x+36,y-2,t,25,INK); x+=66+d.textlength(t,font=f(25))/S
y+=54; y=P(40,y,"Numbers are for the worst wind direction. The four from home weigh 20 of 500. They are his room for error, not a must.",26,1000,DIM)+20
H1("Questions for the director")
for i,t in enumerate(("Enough wood lies at the wreck, if he makes two short fires? My pick: yes. He cannot know on the first trip that he will sleep there.","A worn pistol in the wreck? My pick: yes. Otherwise the wreck gives only more of what he has.")):
    T(40,y,f"{i+1}.",28,WARM,True); y=P(84,y,t,28,940)+10
im=im.crop((0,0,im.width,int(y+30)*S)).resize((1080,int(y+30)),Image.LANCZOS); im.save("SYS-FINDS-1_sheet.png"); print(im.size)
