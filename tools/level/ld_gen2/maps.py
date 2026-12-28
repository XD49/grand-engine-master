# LD-GEN-2: three seed maps from the generator's own data (net 9.8 m cells). LDGEN2_DATA=<dump folder> python maps.py <outdir>
import sys; from routes import *; from PIL import Image, ImageDraw, ImageFont
F=lambda n,b=False: ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib' if b else 'segoeui')+'.ttf',n)
OUT=(sys.argv+['.'])[1]; SZ=1040; PAD=20; BG=(228,230,232); INK=(28,30,34)
def shade(d):
    gz,gx=np.gradient(d['H'],d['cell']); n=1/np.sqrt(1+gx**2+gz**2); L=np.clip((-gx*-.6+gz*.6+.55)*n,0,1.2); return .45+.45*L
def rgb(g): return np.repeat((np.clip(g,0,1)*255)[...,None],3,2)
def mix(im,m,col,a): im[m]=im[m]*(1-a)+np.array(col)*a
def up(im): return Image.fromarray(np.clip(im[::-1],0,255).astype('u1')).resize((SZ,SZ),Image.LANCZOS)
class M:
    def __init__(s,d,im,box=None):
        s.d=d; W=d['N']*d['cell']; s.b=box or (0,0,W,W); s.im=im; s.g=ImageDraw.Draw(im); s.used=[]
    def p(s,x,z): x0,z0,x1,z1=s.b; return ((x-x0)/(x1-x0)*SZ,(1-(z-z0)/(z1-z0))*SZ)
    def line(s,x,z,col,w,dash=False):
        P=[s.p(a,b) for a,b in zip(x,z)]
        if not dash: s.g.line(P,fill=col,width=w,joint='curve'); return
        for i in range(0,len(P)-4,8): s.g.line(P[i:i+5],fill=col,width=w)
    def tag(s,x,z,t,n=24,off=(16,-14)):
        px,py=s.p(x,z); f=F(n,True); w=s.g.textlength(t,font=f)+12; h=n+10
        for dx,dy in [off,(16,10),(-w-16,-14),(-w-16,10),(-w/2,24),(-w/2,-h-24),(30,-60),(30,50),(-w-30,-60),(-w-30,50),(60,-100),(60,90),(-w-60,-100),(-w-60,90)]:
            a=min(max(px+dx,4),SZ-w-4); b=min(max(py+dy,4),SZ-h-4); r=(a,b,a+w,b+h)
            if not any(r[0]<q[2] and r[2]>q[0] and r[1]<q[3] and r[3]>q[1] for q in s.used): break
        s.used.append(r); s.g.rectangle(r,fill=(250,250,250),outline=INK); s.g.text((a+6,b+1),t,font=f,fill=INK)
    def keep(s,x,z,r=16): px,py=s.p(x,z); s.used.append((px-r,py-r,px+r,py+r))
def sheet(title,sub,blocks,path):
    H=150; tmp=[]
    for im,cap,leg in blocks: H+=56+SZ+16+44*((len(leg)+1)//2)+26
    S=Image.new('RGB',(SZ+2*PAD,H),BG); g=ImageDraw.Draw(S); g.text((PAD,12),title,font=F(44,True),fill=INK); y=70
    for l in sub: g.text((PAD,y),l,font=F(25),fill=INK); y+=34
    y=150
    for im,cap,leg in blocks:
        assert g.textlength(cap,font=F(32,True))<SZ,cap; g.text((PAD,y),cap,font=F(32,True),fill=INK); y+=56; S.paste(im,(PAD,y)); y+=SZ+16
        for i,(kind,col,t) in enumerate(leg):
            x=PAD+(i%2)*(SZ//2); yy=y+44*(i//2); assert g.textlength(t,font=F(24))<SZ//2-56,(t,g.textlength(t,font=F(24)))
            if kind=='box': g.rectangle((x,yy+4,x+38,yy+32),fill=col,outline=INK)
            elif kind=='tri': g.polygon([(x+19,yy+5),(x+32,yy+30),(x+6,yy+30)],fill=col,outline=INK)
            elif kind=='rock': g.polygon([(x+7,yy+30),(x+13,yy+8),(x+25,yy+7),(x+31,yy+30)],fill=col)
            elif kind=='ramp': g.rectangle((x+11,yy+10,x+27,yy+26),fill=col,outline=(150,30,30),width=4)
            elif kind=='dot': g.ellipse((x+7,yy+6,x+31,yy+30),fill=col,outline=INK,width=3)
            else:
                for q in ([(0,38)] if kind=='line' else [(0,14),(24,38)]): g.line((x+q[0],yy+18,x+q[1],yy+18),fill=col,width=8)
            g.text((x+50,yy),t,font=F(24),fill=INK)
        y+=44*((len(leg)+1)//2)+26
    for l in sub: assert g.textlength(l,font=F(25))<SZ,l
    S.save(path); print(path,S.size)
def eyemark(m):
    x,z,_=m.d['E']; a,b=m.p(x,z); m.g.ellipse((a-22,b-22,a+22,b+22),fill=(255,255,255),outline=INK,width=5); m.g.ellipse((a-7,b-7,a+7,b+7),fill=INK); m.keep(x,z,24); return x,z
def start(m,t='Start'):
    x,z=m.d['start']; a,b=m.p(x,z); m.g.rectangle((a-12,b-12,a+12,b+12),fill=INK,outline=(255,255,255),width=3); m.keep(x,z); m.tag(x,z,t)
HID=(58,64,74); BARE=(255,255,255); ICE=(150,190,215); CLIFF=(92,40,58); SLED=(120,150,120)
def seedsheet(s):
    d=prep(s); N,c=d['N'],d['cell']; sh=shade(d); X,Z=d['X'].ravel(),d['Z'].ravel(); v=d['v']
    im=rgb(sh*.55+.22); bare=v&(d['dc']>50)&(d['sl']<=30); mix(im,v&~bare,(205,208,212),.45); mix(im,bare,BARE,.72); mix(im,~v,HID,.72); m=M(d,up(im))
    P=[dijkstra(graph(d,walkw(d,k)),indices=d['i0'],return_predecessors=True) for k in(0,6)]; info=[]
    for n,(gx,gz) in enumerate(goals(d)):
        i=int(gz/c)*N+int(gx/c); a,b=[path(q[1],i) for q in P]; m.line(X[a],Z[a],(176,150,60),8,True); m.line(X[b],Z[b],(20,20,24),6); A,B=pstat(d,a),pstat(d,b); info.append((n,gx,gz,A,B))
    ex,ez=eyemark(m); start(m)
    m.tag(ex,ez,'Watcher')
    for n,gx,gz,A,B in info:
        a,b=m.p(gx,gz); m.g.ellipse((a-11,b-11,a+11,b+11),fill=(250,250,250),outline=INK,width=4); m.keep(gx,gz,12)
    for n,gx,gz,A,B in info: m.tag(gx,gz,f'{"ABC"[n]}: open {A[1]:.0f} min, {A[2]:.0f}% seen / hidden {B[1]:.0f} min, {B[2]:.0f}%',22)
    im=rgb(sh*.6+.3); L,_=label(d['sl']<=16); fl=d['sl']<=16; join=L==L[int(d['start'][1]/c),int(d['start'][0]/c)]
    mix(im,fl,SLED,.45); mix(im,join,(70,120,78),.75); mix(im,d['sl']>42,CLIFF,.8); m2=M(d,up(im))
    for fr,to,r in d['R']:
        for lo,w in((1.5e6,4),(8e6,9)):
            q=np.where(r[:,2]>=lo)[0]
            if len(q)>1: m2.line(r[q,0],r[q,1],ICE,w)
    wet=up(rgb((d['W']>.4).astype(float))).convert('L').point(lambda t:255 if t>110 else 0); m2.im.paste(ICE,(0,0),wet); m2.g=ImageDraw.Draw(m2.im)
    start(m2); B=[q for q in bases(d) if q[4]<2500]
    for x,z,op,vv,D in B:
        a,b=m2.p(x,z); m2.g.ellipse((a-13,b-13,a+13,b+13),fill=(255,255,255) if vv else (60,64,72),outline=INK,width=4); m2.keep(x,z,13)
    for fr,to,r in d['R']:
        if fr<0: a,b=m2.p(r[0,0],r[0,1]); m2.g.polygon([(a,b-13),(a+12,b+9),(a-12,b+9)],fill=(250,250,250),outline=INK)
    ex,ez=eyemark(m2); m2.tag(ex,ez,'Watcher')
    g5=lambda q:f'{q*100:.0f}%'; cl=(d['sl']>42).mean()
    sheet(f'Seed {s}: the land the game makes today',['Real generator data, the whole 5 km map, cells of 9.8 m. North is up.',f'The Watcher sees {g5(v.mean())} of it. Small rocks, ledges and trees are not in this data.'],[
     (m.im,'1. What the Watcher sees',[('box',(240,240,242),'Seen, no cover within 50 m'),('box',(165,168,172),'Seen: cover near, or steep'),('box',(75,80,88),'Hidden from the Watcher'),('dash',(176,150,60),'Fastest walk'),('line',(20,20,24),'Most hidden walk'),('dot',(250,250,250),'A river source, as a goal')]),
     (m2.im,'2. Sled ground, cliffs, ice',[('box',(84,124,90),'Sled ground joined to the start'),('box',(140,160,142),'Sled ground, cut off (16° limit)'),('box',(110,62,76),'Climb: over 42°'),('box',ICE,'Lakes, rivers, creeks'),('dot',(255,255,255),'Base site, seen'),('dot',(60,64,72),'Base site, hidden'),('tri',(250,250,250),'River source')])],f'{OUT}/seed{s}.png')
    return d
def cover(d):   # step 1 test: rock groups on seen gentle ground within 1 km of the start, tried by script only
    N,c=d['N'],d['cell']; v=d['v']; zone=(d['D']<1000)&(d['sl']<=30)&(d['W']<=0); need=zone&v; rng=np.random.default_rng(1); z,x=np.where(need); o=rng.permutation(len(z)); R=[]
    dc=d['dc'].copy(); before=(dc[need]<=45).mean(); X,Z=d['X'],d['Z']
    for i in o:
        if (dc[need]<=45).mean()>=.70: break
        if dc[z[i],x[i]]<=60: continue
        px,pz=X[z[i],x[i]],Z[z[i],x[i]]; R.append((px,pz)); dc=np.minimum(dc,np.hypot(X-px,Z-pz))
    box=(max(0,d['start'][0]-1000),d['start'][1]-1000,max(0,d['start'][0]-1000)+2000,d['start'][1]+1000); a,b=int(box[1]/c),int(box[3]/c); e,f=int(box[0]/c),int(box[2]/c); o2=[]
    for k,q in((0,d['dc']),(1,dc)):
        im=rgb(shade(d)*.55+.22); mix(im,v,(205,208,212),.4); mix(im,v&(q>45)&(d['sl']<=30),BARE,.8); mix(im,~v,HID,.72); im=im[a:b,e:f]; m=M(d,up(im),(e*c,a*c,f*c,b*c))
        if k:
            for x_,z_ in R: p,r=m.p(x_,z_); m.g.polygon([(p-9,r+7),(p-4,r-8),(p+6,r-9),(p+10,r+7)],fill=(40,42,48),outline=(255,255,255))
        m.g.ellipse((*[t for t in (m.p(d['start'][0]-1000,d['start'][1]+1000))],*m.p(d['start'][0]+1000,d['start'][1]-1000)),outline=INK,width=3); start(m); o2.append(m.im)
    after=(dc[need]<=45).mean(); print('cover test',len(R),'groups',before,after,'zone km2',need.sum()*c*c/1e6)
    leg=[('box',(245,245,246),'Seen, no cover within 45 m'),('box',(165,168,172),'Seen: cover near, or steep'),('box',(75,80,88),'Hidden from the Watcher'),('rock',(40,42,48),'A new rock group, 4-6 m tall')]
    sheet('Step 1: rocks to hide behind',[f'Seed {d["s"]}, 1 km round the start. {len(R)} rock groups, placed by my script, not by the game.','45 m is what one sprint on firm snow buys (Systems). The bare parts left are on purpose.'],[(o2[0],f'Today: cover near on {before*100:.0f}% of the seen gentle ground',leg[:3]),(o2[1],f'After: {after*100:.0f}%',leg)],f'{OUT}/step1_cover.png')
if __name__=='__main__':
    ds=[seedsheet(s) for s in(1,2,3)]; cover(ds[0])
