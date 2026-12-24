import sys,pickle,numpy as np
SC=sys.argv[1]; import sums as Q
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4800"))
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(items,c,z=28,x=40):
    global y
    for t in items: E(x+1,y+13,x+11,y+23,c); y=P(x+26,y,t,z,1010-x-26)+4
SNOW=(214,222,230); OPEN=(24,62,92); BREAK=(226,92,72); DARK=(92,136,164); THICK=(196,216,230); LAND=(70,78,88)
T(40,26,"The frozen lakes",52,INK,True)
y=P(40,96,"On the way to the first gate, seeds 1 and 3. Measured, not played.",29,1000,DIM)+14
R(30,y,1050,y+332,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
bl(("The short cut saves 5 to 19 seconds. So it is no choice yet.","On seed 3 the straight way runs into open water.","These lakes are up to 3.7 m deep. The game has no rule for that.","The creak warns him 0.3 m before the ice breaks. Too late.","Ice does not break in the one world yet, only in the playground."),RED,27,60)
y+=74; H1("The way across, with the first day's pack")
y=P(40,y,"The edge as I planned it: 6 cm thick, 4 m wide.",27,1000,DIM)+10
D={s:pickle.load(open(f"{SC}/w_{s}.pkl","rb")) for s in '13'}
def lk(s,k,name,h):
    global y
    y=int(y); m,F,dep,I,i,j,w,DM=Q.lake(D,s,k); ic=I['plan']; ax,az=m['ax'],m['az']; px,pz=m['px'],m['pz']
    ex,ez=ax[-1]-ax[0],az[-1]-az[0]; rot=ez>ex; W0,H0=(1020,h); aw,ah=(ez,ex) if rot else (ex,ez); sc=max(aw*1.02/W0,ah*1.02/H0); cx,cz=(ax[0]+ax[-1])/2,(az[0]+az[-1])/2
    u,v=np.meshgrid((np.arange(W0*S)/S-W0/2)*sc,(H0/2-np.arange(H0*S)/S)*sc)
    X,Z=(cx-v,cz+u) if rot else (cx+u,cz+v); a=np.round(X-ax[0]).astype(int); b=np.round(Z-az[0]).astype(int); ok=(a>=0)&(a<len(ax))&(b>=0)&(b<len(az)); a=a.clip(0,len(ax)-1); b=b.clip(0,len(az)-1)
    f_=np.where(ok,F[b,a],0); t=ic[b,a]; c=np.full(f_.shape+(3,),0.)+LAND; on=f_>.02; c[on]=THICK; c[on&(t<20)]=DARK; c[on&(3.5*t*t<143)]=BREAK; c[on&(t<5)]=OPEN
    im.paste(Image.fromarray(c.astype('u1')),(30*S,y*S)); q=(px>ax[0]-40)&(px<ax[-1]+40)&(pz>az[0]-40)&(pz<az[-1]+40); dx,dz=px[q]-cx,pz[q]-cz; U,Vv=(dz,-dx) if rot else (dx,dz)
    pts=[(30+W0/2+a_/sc,y+H0/2-b_/sc) for a_,b_ in zip(U[::60],Vv[::60])]; pts=[p_ for p_ in pts if 32<p_[0]<1048 and y+2<p_[1]<y+H0-2]; L(pts,9,BG); L(pts,5,WARM)
    T(48,y+8,name,28,INK,True); L([(840,y+H0-20),(840+50/sc,y+H0-20)],4,INK); T(846,y+H0-54,"50 m",22,INK,True); y+=H0+10
lk('1','Gate',"Seed 1, to the gate",430); y=P(40,y,"206 m of ice, 5 s saved. He breaks through at the shore and goes in up to 1.4 m.",27,1000)+18
lk('3','Gate',"Seed 3, to the gate",430); y=P(40,y,"159 m of ice, 19 s saved. 14 m of it is open water, up to 1.5 m deep.",27,1000)+18
lk('3','Sleeper',"Seed 3, to the sleeper",430); y=P(40,y,"192 m of ice, 7 s saved. The line follows the thin shore: 56 m of it breaks under him.",27,1000)+14
for c,t,x in ((WARM,"His way",40),(OPEN,"Open water",230),(BREAK,"Breaks under him",460),(DARK,"Under 20 cm",770)): R(x,y+4,x+26,y+30,c,4); T(x+36,y,t,25,INK)
y+=62; H1("If he falls in")
y=P(40,y,"He always climbs out. The cold does the rest. Minutes to live without a fire, in made clothes:",28,1000)+10
for n,vv,c in (("Day, knee deep",4.2,GREY),("Day, 1 m",3.2,WARM),("Day, 1.2 m or more",2.3,WARM),("Midnight, knee deep",2.9,COLD),("Midnight, 1 m",1.4,COLD),("Midnight, 1.2 m or more",1.25,COLD)):
    T(40,y+4,n,27,INK,True); X=420; k=135; R(X,y+6,X+k*vv,y+38,c,5); T(max(X+k*vv+12,X+k*1.5+14) if vv<4 else X+16,y+4,"no danger" if vv>4 else str(1.3 if vv==1.25 else vv),27,INK if vv<4 else BG,True); y+=50
yy=y; [L([(420+135*m_,yy-300),(420+135*m_,yy-4)],3,RED) for m_ in (1.5,)]
y=P(40,y+4,"Red line: 1.5 minutes, the walk home from the near shore. From the far shore it takes 3 to 4.",27,1000,RED)+6
y=P(40,y,"By day he can repair the mistake. At night he needs a fire within a minute.",30,1000,INK,True)+26
H1("Can he tell before he steps on?")
R(30,y,1050,y+318,TILE); T(500,y+12,"By day",27,DIM,True); T(790,y+12,"At night",27,DIM,True)
for i,(n,a,b,c1,c2) in enumerate((("Open water","yes, dark","only close",WARM,INK),("Dark, thin ice","barely, 3 m wide","no",INK,RED),("The creak","too late","too late",RED,RED),("The crack","1.2 s to step back","the only sign",WARM,INK),("The shore under snow","hard to see","no",INK,RED))):
    T(56,y+60+i*50,n,27,INK,True); T(500,y+60+i*50,a,27,c1); T(790,y+60+i*50,b,27,c2)
y+=344; H1("What I would change")
for i,(n,t) in enumerate((("No lake deeper than 1.2 m","One number. He can never go under."),("Dark ice from 20 cm down, not 10","The dark ring round open water grows from 3 to 9 m."),("He hears the river under the ice","Within 30 m of open water. The one sign for the night."),("The thin edge 2 m wide, not 4","He goes in less deep. The 56 m become 6."),("Ways and finds stay 35 m from a river mouth","For the Level Designer. Only this one takes away the 14 m of open water."))):
    T(48,y+6,str(i+1),40,COLD,True); T(104,y,n,30,INK,True); T(104,y+38,t,26,DIM); y+=84
y+=12; H1("To decide")
y=P(40,y,"May lakes be 1.2 m deep at most, so he can never go under?",30,1000,INK,True)+2; y=P(40,y,"My pick: yes. Falling in never kills him. The cold does.",28,1000,WARM)+16
y=P(40,y+4,"From the game's ice formula on the Level Designer's land. Single metres can be off.",24,1000,DIM)+20
assert y<4800; im=im.crop((0,0,W*S,int(y)*S)).resize((W,int(y)),Image.LANCZOS); im.save("SYS-ICE-2_sheet.png"); print(im.size)
n=-(-im.size[1]//1500); o=Image.new("RGB",(W*n,1500))
for i in range(n): o.paste(im.crop((0,i*1500,W,min(im.size[1],i*1500+1500))),(i*W,0))
o.save(SC+"/p.png")
