# LD-ROCK-1 pictures: python rocks_draw.py <outdir> <groups.npz from rock_groups.py> [groups]
from rocks import *
OUT=sys.argv[1]; SL=(196,140,40)
def rk(m,x,z,col=(40,42,48),k=1.): p,r=m.p(x,z); m.g.polygon([(p-9*k,r+7*k),(p-4*k,r-8*k),(p+6*k,r-9*k),(p+10*k,r+7*k)],fill=col,outline=(255,255,255))
def seedsheet_(s):
    d,p,S,add,R=seedplan(s); a=after(d,R); c=d['cell']; v=d['v']; W=d['N']*c; st=d['start']; z=(d['D']<1000)&(d['sl']<=30)&(d['W']<=0)&v
    x0=min(max(0,st[0]-1000),W-2000); z0=min(max(0,st[1]-1000),W-2000); A,B,E,F_=int(z0/c),int((z0+2000)/c),int(x0/c),int((x0+2000)/c); o=[]
    for k,q in((0,d['dc']),(1,a)):
        im=rgb(shade(d)*.55+.22); mix(im,v,(205,208,212),.4); mix(im,v&(q>45)&(d['sl']<=30),BARE_W,.8); mix(im,~v,HID,.72); mix(im,d['W']>.4,ICE,1); m=M(d,up(im[A:B,E:F_]),(E*c,A*c,F_*c,B*c))
        t=np.linspace(0,2*np.pi,181); m.line(st[0]+1000*np.cos(t),st[1]+1000*np.sin(t),INK,3)
        if k:
            for r in roads(d): m.line(*rs(d['X'].ravel()[r],d['Z'].ravel()[r]),SL,5,True)
            for _,x,y in R: rk(m,x,y)
            for x,y in add: rk(m,x,y,(150,60,90),1.5); m.keep(x,y,14)
        start(m,'Crash')
        dot(m,*S,(236,240,243),11); m.tag(*S,'First sleeper',22); o.append(m.im)
    r1=(np.hypot(R[:,1]-st[0],R[:,2]-st[1])<1000).sum(); w=[round(float(q)) for q in d['runs']]
    leg=[('box',(245,245,246),'Seen, no cover within 45 m'),('box',(165,168,172),'Seen: cover near, or steep'),('box',(75,80,88),'Hidden from the Watcher'),('box',ICE,'Lake')]
    sheet(f'Rocks to hide behind, seed {s}',[f'The land the generator makes, 1 km round the crash. {r1} rock groups, placed by the rule.',f'Longest run home from the first sleeper: {w[0]} m today, {w[2]} m after.'],[(o[0],f'Today: cover near on {(d["dc"][z]<=45).mean()*100:.0f}% of the seen gentle ground',leg),(o[1],f'With the rule: {(a[z]<=45).mean()*100:.0f}%',leg[:3]+[('rock',(40,42,48),'A rock group'),('rock',(150,60,90),f'{len(add)} added for the way home'),('dash',SL,'Sled road, my stand-in')])],f'{OUT}/rocks_seed{s}.png')
BARE_W=(255,255,255)
def dpx(G,rx): return [q[4] for q in G if q[0]==rx][0]
def groupsheet():
    w=1080; I=Image.new('RGB',(w,2500),BG); g=ImageDraw.Draw(I); T=lambda x,y,t,n=25,b=False,c=INK:g.text((x,y),t,font=F(n,b),fill=c)
    T(20,12,'What a rock must be to hide him',44,True); T(20,72,'The Watcher looks down at about 25°. The game tests two points on him,'); T(20,104,'1.6 m and 0.9 m up. If it sees either one, it sees him.')
    T(20,156,'1. From the side: only tall rocks work',32,True); y=210
    for H,txt,ok in((1.9,'Low rock, 1.9 m: he is seen',0),(3.0,'3 m: hidden only close behind it',1),(3.5,'3.5 m: hidden up to 3 m behind it',1)):
        g.rectangle((20,y,1060,y+300),fill=(214,217,220)); gy=y+262; k=52; g.rectangle((20,gy,1060,y+300),fill=(243,244,245)); rx=360; rw=H*1.0*k/2
        g.polygon([(rx-rw,gy),(rx-rw*.62,gy-H*k),(rx+rw*.62,gy-H*k),(rx+rw,gy)],fill=(92,96,104),outline=INK); tn=np.tan(np.radians(25)); ex=rx+rw*.62
        L=H*k/tn; g.polygon([(ex,gy-H*k),(ex+L,gy),(rx+rw,gy)],fill=(158,163,170)); ux=max(ex-330,ex-(gy-H*k-y-6)/tn); g.line((ux,gy-H*k-(ex-ux)*tn,ex+L,gy),fill=(150,60,90),width=5)
        mx=rx+rw+(.5 if H<2 else .45 if H<3.2 else 1.1)*k; g.rounded_rectangle((mx-13,gy-1.8*k,mx+13,gy),12,fill=(30,32,36) if ok else (150,60,90)); 
        for q in(1.6,.9): g.ellipse((mx-7,gy-q*k-7,mx+7,gy-q*k+7),fill=(255,255,255))
        T(600,y+16,txt.split(': ')[0],28,True); T(600,y+54,txt.split(': ')[1],26); y+=316
    T(20,y+8,'Dark line: its sight. Grey behind the rock: out of its sight.',24); y+=60
    T(20,y,'2. The three groups, from above',32,True); y+=54
    Q=np.load(sys.argv[2]) if len(sys.argv)>2 and sys.argv[2].endswith('.npz') else None; k=21; L=Q['g']; o=-L[0]
    for i,(n,sh,rk_,cx0) in enumerate((('Lone rock','4 of 10',(('B',0),('low',4.0)),1.2),('Two stones','4 of 10',(('C',-2.6),('E',2.9),('low',6.6)),1.6),('Long wall','2 of 10',(('A',-3.2),('D',3.2)),0))):
        X0=20+i*350; H,S_=Q[n+'|H'],Q[n+'|S']; im=np.zeros((*H.shape,3),'u1')+np.array((243,244,245),'u1'); im[H]=(150,156,164); im[S_]=(92,96,104); z=int(28.2*k)
        J=Image.fromarray(im).resize((z,z),Image.BICUBIC); cx=(o+cx0)*k; cy0=o*k; J=J.crop((int(cx-170),int(cy0-90),int(cx+170),int(cy0+190))); g.rectangle((X0,y,X0+340,y+420),fill=(243,244,245)); I.paste(J,(X0,y))
        for t_,rx in rk_:
            tw=g.textlength(t_,font=F(22,True)); yy=y+90+(0 if t_!='low' else 1.2*k); g.text((X0+170+(rx-cx0)*k-tw/2,yy-15),t_,font=F(22,True),fill=(255,255,255),stroke_width=3,stroke_fill=(60,64,72))
        r=np.argwhere(H); m=r[np.argmin(((r-r.mean(0))**2).sum(1))]; px,py=X0+170+(L[m[1]]-cx0)*k,y+90+L[m[0]]*k; g.ellipse((px-6,py-6,px+6,py+6),fill=(20,20,24),outline=(255,255,255),width=2)
        T(X0+10,y+290,n,28,True); T(X0+10,y+328,f'{sh} groups',24); T(X0+10,y+362,f'hidden floor: {H.sum()*.04:.0f} m²',24)
    y+=432; T(20,y,"Art's real rocks (ART-ROCK-1), sunk 0.3 m. The Watcher is at the top of each drawing.",24); T(20,y+34,'Grey: he can stand there unseen. Dot: him, to size. "Low" rocks are for the look.',24); y+=80
    I=I.crop((0,0,w,y+10)); I.save(f'{OUT}/rock_groups.png'); print(I.size)
groupsheet()
if (sys.argv+['x','x'])[3]!='groups':
    for s in(1,2,3): seedsheet_(s)
