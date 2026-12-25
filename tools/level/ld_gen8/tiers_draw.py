# LD-TIERS-1 pictures. LDGEN2_DATA=<net dumps> python tiers_draw.py <dump folder> <folder with rN.json, l1.json> <outdir>
import sys,json; _v=sys.argv; sys.argv=[_v[0],'','']
from tiers import *; from maps import M,sheet,F,start,eyemark,Image,ImageDraw,SZ,BG,INK
sys.argv=_v; T8=[np.array((236,241,246))*(1-t)+np.array((22,44,74))*t for t in np.linspace(0,1,8)]; LOW=(206,200,188); SNOW=(250,250,250); GATE=(255,255,255); t8=lambda k:tuple(int(v) for v in T8[k])
def base(d,edges,low,box=None,step=25):
    n=d['n']; H,L=d['H']-d['h0'],d['L']; k=np.clip(np.searchsorted(edges,H,'right')-1,-1,7); im=np.zeros((n,n,3)); im[:]=SNOW
    for q in range(8): im[(k==q)&L]=T8[q]
    if low: im[(k<0)&L]=LOW
    gz,gx=np.gradient(H,C); s=np.clip(1+.16*((gx*.6-gz*.6)/np.sqrt(1+gx**2+gz**2)),.82,1.12)[...,None]; im=np.where(L[...,None],im*s,im)
    w=n*C; b=box or (0,0,w,w); a=[int(v/C) for v in b]; cut=np.clip(im[a[1]:a[3],a[0]:a[2]],0,255).astype('u1')[::-1]; S=SZ*2; hh=np.array(Image.fromarray(np.where(L,H,-99)[a[1]:a[3],a[0]:a[2]][::-1].astype('f4')).resize((S,S),Image.BICUBIC)); I=np.array(Image.fromarray(cut).resize((S,S),Image.BICUBIC)).astype(float); ll=np.array(Image.fromarray((L[a[1]:a[3],a[0]:a[2]][::-1]*255).astype('u1')).resize((S,S)))>127
    def line(v,wd):
        q=np.digitize(hh,v); m=np.zeros((S,S),bool); m[1:]|=q[1:]!=q[:-1]; m[:,1:]|=q[:,1:]!=q[:,:-1]; m&=ll; return binary_dilation(m,np.ones((wd,wd))) if wd>1 else m
    thin=line(np.arange(-100,800,step),1 if box is None else 2); dark=I.mean(2)<120; I[thin]=np.where(dark[thin][:,None],I[thin]*.55+255*.45,I[thin]*.6)
    fat=line(np.array(edges[1:-1]),4); I[fat]=np.where(dark[fat][:,None],(240,240,240),(30,34,42))
    return M(dict(N=n,cell=C,start=d['st'],E=(*d['seat'],0)),Image.fromarray(np.clip(I,0,255).astype('u1')).resize((SZ,SZ),Image.LANCZOS),b)
def marks(m,d,top,far=True):
    m.g=ImageDraw.Draw(m.im); a,q=m.p(*d['peak']); m.g.polygon([(a,q-17),(a+17,q+13),(a-17,q+13)],fill=(250,250,250),outline=INK,width=3); m.keep(*d['peak']); x,z=eyemark(m); m.tag(x,z,'Watcher'); m.tag(*d['peak'],f'Top, {top:.0f} m up')
    if far: start(m,'Start')
    b=m.b; L=1000 if far else 200; x0,y0=30,SZ-30; w=L/(b[2]-b[0])*SZ; m.g.line((x0,y0,x0+w,y0),fill=INK,width=7); m.g.text((x0,y0-40),'1 km' if far else '200 m',font=F(28,True),fill=INK)
NOTE='A map from my tools, not a picture from the game.'
def chart(o,out):
    W,RH=SZ+40,62; f=o['fifty']; n=len(f); im=Image.new('RGB',(W,250+n*RH-20),BG); g=ImageDraw.Draw(im); g.text((20,12),'How much land lies at each height',font=F(44,True),fill=INK); g.text((20,72),'The round 8 km land, seed 1. Height above the start, in steps of 50 m.',font=F(26),fill=INK); g.text((20,106),'A count from my tools, not from the game. Counted every 4 m.',font=F(26),fill=INK)
    x0,x1=190,700; g.text((20,160),'Height',font=F(26,True),fill=INK); g.text((x0,160),'Share of the land',font=F(26,True),fill=INK); g.text((800,160),'8 equal heights',font=F(26,True),fill=INK); y0=205; mx=max(v for _,v in f); top=o['top']; y=lambda h:y0+(f[-1][0]+50-h)/50*RH
    for a,v in f:
        t=y(a+50); g.text((20,t+12),f'{a} to {a+50} m' if a>=0 else 'below start',font=F(25),fill=INK); w=max(3,v/mx*(x1-x0-90)); g.rectangle((x0,t+8,x0+w,t+RH-8),fill=(96,120,150)); g.text((x0+w+10,t+12),f'{v:.1f} %' if v>=.95 else f'{v:.2f} %',font=F(25,True),fill=INK)
    for r in o['A']:
        k=r['band']-1; a,b=y(top*(k+1)/8),y(top*k/8); g.rectangle((800,a+1,1040,b-1),fill=t8(k),outline=INK); c=INK if k<4 else (255,255,255); g.text((812,(a+b)/2-32),f'Tier {k+1}',font=F(25,True),fill=c); g.text((812,(a+b)/2),f'{r["share"]:.1f} % of the land',font=F(24),fill=c)
    g.line((20,y(0),1040,y(0)),fill=INK,width=3); g.text((560,y(0)+14),'The line is the start ground',font=F(24),fill=INK); im.save(out); print(out,im.size)
def main():
    D,J,O=_v[1:4]; o=json.load(open(f'{J}/r1.json'))['r1']; d=land(D,'r1'); chart(o,f'{O}/heights_seed1.png')
    A=np.linspace(0,o['top'],9); m=base(d,A,True); marks(m,d,o['top']); leg=[('box',t8(k),f"Tier {k+1}: {o['A'][k]['lo']} to {o['A'][k]['hi']} m, {o['A'][k]['share']:.1f} %") for k in range(8)]; leg=[leg[i] for p in zip(range(4),range(4,8)) for i in p]
    sheet('Split A: 8 tiers of equal height',['The round 8 km land, seed 1. Metres above the start.',NOTE],[(m.im,'Tiers 5 to 8 are one mountain',leg+[('box',LOW,f"Below the start: {o['below']:.1f} %"),('line',(120,124,130),'Thin line: every 25 m')])],f'{O}/split_a_seed1.png')
    B=o['Bedges']; m=base(d,B,False); marks(m,d,o['top']); leg=[('box',t8(k),f"Tier {k+1}: {B[k]} to {B[k+1]} m") for k in range(8)]; leg=[leg[i] for p in zip(range(4),range(4,8)) for i in p]
    sheet('Split B: 8 tiers with the same land each',['The round 8 km land, seed 1. Each tier holds 6.25 square km.',NOTE],[(m.im,'Tier 8 alone runs from 220 m to the top',leg+[('box',SNOW,'Flat snow and storm'),('line',(120,124,130),'Thin line: every 25 m')])],f'{O}/split_b_seed1.png')
    px,pz=d['peak']; h=1300; box=(px-h,pz-h,px+h,pz+h); m=base(d,A,True,box); G=[]
    for r in o['A']:
        q=r.get('gate_hand') if r['band']>=5 else r.get('gate_foot') if r['band']==4 else None
        if q: G+=[(r['band'],b) for i,b in enumerate(q['best']) if b['shuts']>=5 and all(np.hypot(b['x']-a['x'],b['z']-a['z'])>60 for a in q['best'][:i])]
    marks(m,d,o['top'],False)
    for k,b in G: a,q=m.p(b['x'],b['z']); m.g.ellipse((a-15,q-15,a+15,q+15),fill=(214,196,120),outline=INK,width=4); m.keep(b['x'],b['z'],17)
    U=[]
    for k,b in G:
        u=next((u for u in U if np.hypot(u[0]-b['x'],u[1]-b['z'])<60),None)
        if u: u[2].append(f"{b['shuts']:.0f} % of {k}")
        else: U.append([b['x'],b['z'],[f"{b['shuts']:.0f} % of tier {k}"]])
    for x,z,q in U: m.tag(x,z,', '.join(q),24)
    sheet('Where a guardian could shut the way',['The big mountain on the round 8 km land, seed 1.',NOTE],[(m.im,'Share of the part he can reach there',[('dot',(214,196,120),'60 m across, shuts this much'),('box',t8(3),'Tier 4, on foot'),('box',t8(5),'Tiers 5 to 7: only with hands'),('box',t8(7),'Tier 8: not even with hands')])],f'{O}/gates_seed1.png')
main()
