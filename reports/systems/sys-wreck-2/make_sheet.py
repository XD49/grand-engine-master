import sys,pickle,numpy as np
SC=sys.argv[1]
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(items,c,z=28,x=40):
    global y
    for t in items: E(x+1,y+13,x+11,y+23,c); y=P(x+26,y,t,z,1010-x-26)+4
ROCK=(92,100,110); SNOW=(214,222,230)
T(40,26,"Above the first cliff",52,INK,True)
y=P(40,96,"A proposal. Nothing is decided and nothing is built.",29,1000,DIM)+14
R(30,y,1050,y+300,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
bl(("A night's wood is light: 30 of the 500 he can carry.","The best find is a shotgun, and the game has none yet.","He cannot know what is up there. A light must call him.","Seed 1 is steep. The second stop needs a ledge cut for it.","A second visit has nothing new."),RED,27,60)
y+=48; H1("The walk today")
y=P(40,y,"Minutes from the crash, one way. A day has 20.",27,1000,DIM)+10
def walk(rows,full=22):
    global y
    for s,g,a,b,end in rows:
        T(40,y+16,"Seed "+s,27,INK,True); X0=170; k=(1010-X0)/full
        L([(X0,y+34),(X0+end*k,y+34)],10,GREY); L([(X0+20*k,y),(X0+20*k,y+66)],3,RED)
        for m,c,r in ((g,INK,11),(a,WARM,17),(b,COLD,14),(end,SNOW,11)):
            if m: E(X0+m*k-r,y+34-r,X0+m*k+r,y+34+r,c)
        for m in (g,a,b,end):
            if m: t=str(int(m+.5)); T(X0+m*k-d.textlength(t,font=f(23,True))/S/2,y+52,t,23,INK,True)
        y+=92
walk((("1",9.0,0,0,20.5),("2",12.7,0,0,21.4),("3",8.8,0,0,20.5)))
y=P(40,y,"First dot: the gate. Last dot: where the Watcher's body can first show. Red line: the day is over. Between the dots there is nothing.",26,1000,DIM)+22
H1("With two stops")
walk((("1",9.0,12.9,16.8,20.5),("2",12.7,16.8,19.8,21.4),("3",8.8,13.7,16.3,20.5)))
E(41,y+8,63,y+30,WARM); T(76,y,"The wreck",27,INK,True); E(301,y+10,321,y+30,COLD); T(334,y,"The cold camp",27,INK,True); y+=44
y=P(40,y,"From the wreck he reaches the body and comes back in 9 to 16 minutes. From the crash it takes 41 to 43.",28,1000)+26
H1("Where, on the real land")
def cmap(s,x0,y0,w,h):
    q=pickle.load(open(f"{SC}/w_{s}.pkl","rb")); H=q['H']; c=q['c']; N=q['N']; X,Z=q['X'],q['Z']; b=q['body']; st=q['stops']; up=q['up']
    pts=np.array([(X[i],Z[i]) for i in b]); cx,cz=(pts.min(0)+pts.max(0))/2; half=max(np.ptp(pts[:,0])/w,np.ptp(pts[:,1])/h)*.5*1.22+.0
    gx=np.linspace(cx-half*w,cx+half*w,w*S); gz=np.linspace(cz+half*h,cz-half*h,h*S); from scipy.ndimage import map_coordinates as mc
    I,J=np.meshgrid((gz-Z.min())/c,(gx-X.min())/c,indexing='ij'); hh=mc(H,[I,J],order=1,mode='nearest'); a,e=np.gradient(H,c); sh=np.clip(.62+.9*(a*.7-e*.7),.15,1.1); sh=mc(sh,[I,J],order=1,mode='nearest'); u=mc(up.astype(float),[I,J],order=1,mode='nearest')>.5; wt=mc((q['W']>.4).astype(float),[I,J],order=1,mode='nearest')>.5
    col=np.where(u[...,None],np.array((150,160,172.)),np.array((96,106,118.)))*sh[...,None]; col[wt]=(96,140,170); edge=(u!=np.roll(u,3,0))|(u!=np.roll(u,3,1)); col[edge]=(40,44,50); im.paste(Image.fromarray(np.clip(col,0,255).astype('u1')),(x0*S,y0*S))
    p=lambda i:(x0+(X[i]-cx+half*w)/(2*half),y0+(cz+half*h-Z[i])/(2*half)); L([p(i) for i in b],4,INK)
    def dot(i,c_,r,t,dx=0,dy=0):
        a_,b_=p(i); E(a_-r-3,b_-r-3,a_+r+3,b_+r+3,BG); E(a_-r,b_-r,a_+r,b_+r,c_)
        if t: tw=d.textlength(t,font=f(24,True))/S; xx=min(max(a_+r+8+dx,x0+6),x0+w-tw-10); yy=min(max(b_-16+dy,y0+4),y0+h-36); R(xx-5,yy-1,xx+tw+5,yy+33,BG,5); T(xx,yy,t,24,INK,True)
    g=st['gate']; dot(g,INK,9,"Gate"); dot(st['A'],WARM,14,"Wreck"); B=st['B'] if s!='1' else int(b[np.abs(q['t']-16.8).argmin()]); dot(b[0],GREY,10,"Crash"); dot(b[-1],SNOW,9,"The body shows",dy=-30 if s=='2' else 0); dot(B,COLD,12,"Cold camp",dx=-170 if s=='1' else 0,dy=26 if s=='1' else 14 if s=='2' else 0)
    T(x0+12,y0+h-42,"Seed "+s,26,INK,True)
for s,h in (("1",430),("2",430),("3",430)): y=int(y); cmap(s,30,y,1020,h); y+=h+12
y=P(40,y,"Dark ground lies below the cliff line, pale ground above it. White line: the shortest way. On seed 1 the cold camp stands on steep ground.",26,1000,DIM)+26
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
for n,j,c in (("A shotgun, 10 shells","By the dead gunner. The reason to climb. A new gun for the game.",WARM),("An officer's ration","Hot, it warms him for 4 minutes of the last walk.",INK),("2 powder","Two magazines at the bench.",INK),("40 metal","Like every wreck. Too heavy to take at once, so he comes back.",INK),("2 pieces of wood","A third of a night. He brings the rest.",COLD)):
    T(40,y,n,30,c,True); y=P(400,y+2,j,27,640,DIM)+10
y+=16; H1("A night there")
y=P(40,y,"Same rule as the first night: roof and fed fire, or he freezes. He is warmer dressed now, but it is colder up here.",28,1000)+10
R(30,y,1050,y+252,TILE)
for x,h_ in ((400,"Crash"),(560,"Seed 1"),(730,"Seed 2"),(900,"Seed 3")): T(x,y+12,h_,26,DIM,True)
for i,(n,v) in enumerate((("Fire fed all night",("Warm",)*4),("Fire out 3 minutes",("-25","-99","Dead","-58")),("No fire, dead after",("6 min","4.5 min","4.5 min","5 min")))):
    T(56,y+62+i*60,n,27,INK,True)
    for x,q in zip((400,560,730,900),v): T(x,y+62+i*60,q,28,WARM if q=="Warm" else RED if q in("Dead","-99") else INK,True)
y+=268; y=P(40,y,"Minus: health lost, of 100. In made clothes. A night takes 5 to 6 wreck pieces. He brings 4.",26,1000,DIM)+26
H1("The second stop")
for n,g_,b_,c in (("A. The cold camp. My pick","Three frozen soldiers round a dead fire, behind a rock. A little laid wood, 2 cloth, a flare.","Cheap, warm, and it tells a story. No big find.",WARM),("B. The buried army sled","The track drive for his first engine sled.","The strongest find. Too heavy to bring home from here.",INK),("C. A dead breaker","Fluid for injectors, one core.","A strong picture. It gives a siege reward for free.",INK)):
    R(30,y,1050,y+158,TILE); T(56,y+12,n,30,c,True); k=P(56,y+54,g_,26,960); P(56,k+2,b_,26,960,DIM); y+=170
y+=14; H1("To decide")
for q,a in (("1. A small wreck with half a roof, about 4 minutes past the gate on the way to the Watcher?","My pick: yes."),("2. Is a shotgun the reason to climb?","My pick: yes. If a new gun must wait, a Rare part for the rifle."),("3. The cold camp as the second stop?","My pick: yes.")):
    y=P(40,y,q,30,1000,INK,True)+2; y=P(40,y,a,28,1000,WARM)+16
y=P(40,y+4,"Times from the Level Designer's land and walking formula. Nobody has walked it in the game.",24,1000,DIM)+20
assert y<5200; im=im.crop((0,0,W*S,int(y)*S)).resize((W,int(y)),Image.LANCZOS); im.save("SYS-WRECK-2_sheet.png"); print(im.size)
n=-(-im.size[1]//1500); o=Image.new("RGB",(W*n,1500))
for i in range(n): o.paste(im.crop((0,i*1500,W,min(im.size[1],i*1500+1500))),(i*W,0))
o.save(SC+"/p.png")
