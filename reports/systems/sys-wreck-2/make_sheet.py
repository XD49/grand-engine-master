import sys,pickle,numpy as np
SC=sys.argv[1]
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=6200"))
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(items,c,z=28,x=40):
    global y
    for t in items: E(x+1,y+13,x+11,y+23,c); y=P(x+26,y,t,z,1010-x-26)+4
ROCK=(92,100,110); SNOW=(214,222,230)
T(40,26,"Half way to the Watcher",52,INK,True)
y=P(40,96,"A proposal, version 4. Nothing is decided and nothing is built.",29,1000,DIM)+14
R(30,y,1050,y+346,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
bl(("He cannot reach the Watcher on this trip. It is too cold up there.","Seed 2 does not work. He dies before the wreck.","On seed 1, a walk 12% slower kills him.","A little more wind, 1.4 m/s, kills him before the gate.","The first day is full: 19 to 21 minutes, and a day has 20.","If he turns back at the wing, he dies in the dark."),RED,27,60)
y+=98; H1("The way")
y=P(40,y,"Minutes from the crash, one way. Red line: 20 minutes, the day is over.",27,1000,DIM)+10
Q={s:pickle.load(open(f"{SC}/r_{s}.pkl","rb")) for s in '123'}
for s in '123':
    lg=np.cumsum(Q[s]['legs']); T(40,y+16,"Seed "+s,27,INK,True); X0=170; k=(1000-X0)/32.5
    L([(X0,y+34),(X0+lg[-1]*k,y+34)],10,GREY); L([(X0+20*k,y-4),(X0+20*k,y+20)],4,RED)
    for m,c,r in zip(lg,(INK,COLD,WARM,COLD,SNOW),(11,13,17,13,11)):
        E(X0+m*k-r,y+34-r,X0+m*k+r,y+34+r,c); t=str(int(m+.5)); T(X0+m*k-d.textlength(t,font=f(23,True))/S/2,y+52,t,23,INK,True)
    y+=96
x=40
for c,t in ((INK,"Gate"),(COLD,"Torn wing"),(WARM,"Wreck"),(COLD,"Cold camp"),(SNOW,"300 m from the Watcher")): E(x,y+8,x+22,y+30,c); T(x+32,y,t,25,INK); x+=62+d.textlength(t,font=f(25,False))/S
y+=50; y=P(40,y,"This trip ends at the wreck. The rest is for later, with warmer gear.",28,1000,INK,True)+24
H1("Two days, one night")
for n,j,c in (("Minute 10","The last gate. He is half frozen. A dead pilot in a warm suit.",WARM),("Then","He can still go home. Or on, past the wing, to a blinking lamp.",INK),("Minute 20","The wreck. A roof, his fire, the night.",WARM),("Day 2","Home, warm in the suit. He knows now that the Watcher needs more.",INK)):
    T(40,y,n,30,c,True); y=P(230,y+2,j,27,800)+8
y+=22; H1("Where, on the real land")
def cmap(s,x0,y0,w,h):
    q=pickle.load(open(f"{SC}/r_{s}.pkl","rb")); H=q['H']; c=q['c']; N=q['N']; X,Z=q['X'],q['Z']; b=q['way']; st=q['st']; up=q['up']
    pts=np.array([(X[i],Z[i]) for i in b]); cx,cz=(pts.min(0)+pts.max(0))/2; half=max(np.ptp(pts[:,0])/w,np.ptp(pts[:,1])/h)*.5*1.22+.0
    gx=np.linspace(cx-half*w,cx+half*w,w*S); gz=np.linspace(cz+half*h,cz-half*h,h*S); from scipy.ndimage import map_coordinates as mc
    I,J=np.meshgrid((gz-Z.min())/c,(gx-X.min())/c,indexing='ij'); hh=mc(H,[I,J],order=1,mode='nearest'); a,e=np.gradient(H,c); sh=np.clip(.62+.9*(a*.7-e*.7),.15,1.1); sh=mc(sh,[I,J],order=1,mode='nearest'); u=mc(up.astype(float),[I,J],order=1,mode='nearest')>.5; wt=mc((q['W']>.4).astype(float),[I,J],order=1,mode='nearest')>.5
    col=np.where(u[...,None],np.array((150,160,172.)),np.array((96,106,118.)))*sh[...,None]; col[wt]=(96,140,170); edge=(u!=np.roll(u,3,0))|(u!=np.roll(u,3,1)); col[edge]=(40,44,50); im.paste(Image.fromarray(np.clip(col,0,255).astype('u1')),(x0*S,y0*S))
    p=lambda i:(x0+(X[i]-cx+half*w)/(2*half),y0+(cz+half*h-Z[i])/(2*half)); L([p(i) for i in b],4,INK)
    def dot(i,c_,r,t,dx=0,dy=0):
        a_,b_=p(i); E(a_-r-3,b_-r-3,a_+r+3,b_+r+3,BG); E(a_-r,b_-r,a_+r,b_+r,c_)
        if t: tw=d.textlength(t,font=f(24,True))/S; xx=min(max(a_+r+8+dx,x0+6),x0+w-tw-10); yy=min(max(b_-16+dy,y0+4),y0+h-36); R(xx-5,yy-1,xx+tw+5,yy+33,BG,5); T(xx,yy,t,24,INK,True)
    dot(b[0],GREY,10,"Crash"); dot(st['gate'],INK,9,"Gate"); dot(st['before'],COLD,12,"Wing"); dot(st['wreck'],WARM,14,"Wreck",dy=-34 if s=="3" else 0,dx=-60 if s=="3" else 0); dot(st['after'],COLD,12,"Cold camp"); dot(b[-1],SNOW,9,"300 m from it")
    T(x0+12,y0+h-42,"Seed "+s,26,INK,True)
for s,h in (("1",430),("2",430),("3",430)): y=int(y); cmap(s,30,y,1020,h); y+=h+12
y=P(40,y,"Dark ground lies below the cliff line, pale ground above it. White line: his way. On seed 2 the last part is a steep side.",26,1000,DIM)+26
H1("The cold is the lock")
y=P(40,y,"By day, the game's ordinary light wind. How he gets there:",27,1000,DIM)+10
R(30,y,1050,y+312,TILE)
for x,h_ in ((560,"Seed 1"),(730,"Seed 2"),(900,"Seed 3")): T(x,y+12,h_,26,DIM,True)
for i,(n,v) in enumerate((("Clothes +6, to the gate",("56 warmth","7 warmth","68 warmth")),("Clothes +6, to the wreck",("Dead",)*3),("Suit +9 from the gate",("Lives","Dead","Lives")),("Suit +9, to the Watcher",("Dead",)*3))):
    T(56,y+62+i*60,n,28,WARM if i==2 else INK,True)
    for x,q in zip((560,730,900),v): T(x,y+62+i*60,q,28,WARM if q=="Lives" else RED if q=="Dead" else INK,True)
y+=328; y=P(40,y,"The Watcher needs +14. So it comes later.",30,1000,INK,True)+26
H1("The wreck")
t=y; R(30,t,1050,t+440,(34,41,50)); b=t+430
G([(30,b),(30,t+372),(300,t+360),(760,t+352),(1050,t+330),(1050,b)],SNOW)
G([(250,t+362),(262,t+214),(330,t+160),(560,t+150),(700,t+176),(716,t+352)],(70,78,88)); G([(290,t+356),(300,t+232),(346,t+190),(552,t+180),(640,t+196),(650,t+350)],(26,31,37))
G([(552,t+180),(640,t+196),(716,t+176),(706,t+150),(620,t+138)],(34,41,50)); L([(552,t+178),(566,t+166),(560,t+150)],4,GREY)
G([(716,t+352),(724,t+250),(860,t+300),(900,t+338)],(70,78,88)); G([(860,t+316),(902,t+148),(944,t+148),(934,t+330)],(82,90,100)); E(912,t+126,932,t+146,RED); E(902,t+116,942,t+156,None) if 0 else None
G([(648,t+206),(690,t+214),(700,t+350),(650,t+350)],(128,112,92)); G([(440,t+300),(456,t+350),(424,t+350)],WARM); G([(440,t+322),(448,t+350),(432,t+350)],INK); L([(414,t+352),(466,t+346)],6,(120,92,64)); L([(416,t+346),(464,t+353)],6,(120,92,64))
E(372,t+296,388,t+312,INK); L([(380,t+312),(380,t+336)],9,INK); L([(380,t+336),(402,t+350)],6,INK)
E(540,t+320,554,t+334,COLD); L([(552,t+334),(604,t+346)],10,COLD); L([(560,t+312),(622,t+324)],6,INK)
for i in range(6): L([(760+i*44,t+190+i*13%40),(800+i*44,t+190+i*13%40)],2,GREY)
T(56,t+196,"Half a roof",26,INK,True); T(56,t+228,"and a fire: warm",25,DIM); T(700,t+92,"A lamp still blinks",26,RED,True); T(724,t+216,"Wind",24,DIM); T(330,t+396,"The blanket from the crash closes the open side",25,(40,46,54),True)
y=t+456
for n,j,c in (("A flight suit, +9","NOT here: on the pilot, at the last gate.",WARM),("A roof for the night","And his camp for the later trip to the Watcher.",INK),("An officer's ration","Hot, it warms him for 4 minutes.",INK),("2 powder","Two magazines at the bench.",INK),("40 metal","He can take about 17. So he comes back.",INK),("2 pieces of wood","A third of the night. He brings the rest.",COLD)):
    T(40,y,n,30,c,True); y=P(400,y+2,j,27,640,DIM)+10
y+=16; H1("What he must bring")
y=P(40,y,"One night takes 6 wreck pieces. 2 lie there. He brings 4, a match, kindling and the blanket.",28,1000)+12
R(40,y,1010,y+44,GREY,6); R(40,y,40+970*20/500,y+44,WARM,6); T(110,y+5,"The wood is 20 of the 500 he can carry",26,BG,True); y+=60
y=P(40,y,"The blanket closes the open side. It also hides his fire from scouts.",27,1000,DIM)+26
H1("The night in the wreck, in the suit")
R(30,y,1050,y+312,TILE)
for x,h_ in ((560,"Seed 1"),(730,"Seed 2"),(900,"Seed 3")): T(x,y+12,h_,26,DIM,True)
for i,(n,v) in enumerate((("Wreck and a fed fire",("Warm",)*3),("Fire out for 2 minutes",("Dead",)*3),("No fire",("Dead",)*3),("A fire, but no wreck",("77 health","Dead","50 health")))):
    T(56,y+62+i*60,n,28,INK,True)
    for x,q in zip((560,730,900),v): T(x,y+62+i*60,q,28,WARM if q=="Warm" else RED if q in("Dead","1 health") else INK,True)
y+=328; y=P(40,y,"From full warmth. The fire goes out at minute 5. As he really arrives, with no fire he lives 2.5 to 3.2 minutes.",26,1000,DIM)+26
H1("The stops round it")
for n,g_,b_,c in (("The torn wing, before the wreck","The wing of the same plane, and 1 powder. It shows him the way on.","He must see it from the gate. Not checked yet.",WARM),("The cold camp, after the wreck","Three frozen soldiers round a dead fire, behind a rock. A little laid wood, 2 cloth, a flare.","Only for the later trip. Not needed now.",INK)):
    R(30,y,1050,y+162,TILE); T(56,y+12,n,30,c,True); k=P(56,y+54,g_,26,960); P(56,k+2,b_,26,960,DIM); y+=174
y+=14; H1("To decide")
for q,a in (("1. Two trips instead of one: first the wreck and home, and the Watcher later with warmer gear?","My pick: yes. The cold makes it so."),("2. A warmer flight suit on a dead pilot at the last gate?","My pick: yes. Without it he does not live to see the wreck.")):
    y=P(40,y,q,30,1000,INK,True)+2; y=P(40,y,a,28,1000,WARM)+16
y=P(40,y+4,"Times from the Level Designer's land and walking formula. Nobody has walked it in the game.",24,1000,DIM)+20
assert y<6200; im=im.crop((0,0,W*S,int(y)*S)).resize((W,int(y)),Image.LANCZOS); im.save("SYS-WRECK-2_sheet.png"); print(im.size)
n=-(-im.size[1]//1500); o=Image.new("RGB",(W*n,1500))
for i in range(n): o.paste(im.crop((0,i*1500,W,min(im.size[1],i*1500+1500))),(i*W,0))
o.save(SC+"/p.png")
