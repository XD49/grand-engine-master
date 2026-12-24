# LD-ABOVE-1: two stops above the cliff, seeds 1 to 3. After cliff8.py. LDGEN2_DATA=<dump folder> python above1.py <name> <outdir> <seeds...>
import sys,contextlib,io; _q=sys.argv; sys.argv=[_q[0],'','']
from mark1 import *; from scipy.ndimage import minimum_filter
sys.argv=_q; CLIMB=1.5   # minutes for 24 m by hand with rests. A guess
def load3(name,s):
    with contextlib.redirect_stdout(io.StringIO()): q=plan8(name,s); q['cr']=np.array(q['d']['start']); w=pickw(q)
    d=q['d']; N,c=d['N'],d['cell']; X,Z=d['X'],d['Z']; GR=graph(d,cost(d,gate=q['A']['G'])); q['GR']=GR; q['w']=w
    def go(i): a,p=dijkstra(GR,indices=i,return_predecessors=True); return (a/60).reshape(N,N),p
    pb=path(q['pr'],q['P']['Body']); gs=[z*N+x for z,x in q['A']['g']]; g=[i for i in pb if min(np.hypot(X.flat[i]-X.flat[k],Z.flat[i]-Z.flat[k]) for k in gs)<=30][-1]
    ht=np.where(d['up']&(d['sl']<=40),np.hypot(X-w['p'][0],Z-w['p'][1]),1e9).argmin(); q['in_']={'gate':(int(g),q['T0'].flat[g]),'hand':(int(ht),w['t']+CLIMB)}
    q['f']={k:go(v[0]) for k,v in q['in_'].items()}; q['b']=go(q['P']['Body']); q['go']=go
    E=q['eye'][0]; e1=(E[0],E[1],q['eye'][1]); H1=d['H']; d['H']=q['H']; q['vis']=seen(d,e1)[0]; d['H']=H1
    q['sl3']=maximum_filter(d['sl'],size=3); q['dw']=edt(d['W']<=0)*c; q['dc']=edt(q['vis'])*c; q['cl']=edt(d['up'])*c; return q
def lampseen(q,i,j,h):   # does a lamp h m over the ground at j show from his eyes at i?
    return los(q['d'],q['H'],q['xy'](i),q['xy'](j),hb=h)[0]
def tella(q,s):
    d=q['d']; T=q['T0']; B=q['P']['Body']; h0=d['h0']; print(f"== seed {s}: Watcher's eye sees {q['vis'][d['up']&(d['D']<2000)].mean()*100:.0f}% of the upper land within 2 km (cliff counted)")
    for k,(i,t) in q['in_'].items():
        f=q['f'][k][0]; p=path(q['f'][k][1],B); v=q['vis'].ravel()[p]; run=max((len(list(g)) for a,g in itertools.groupby(v) if a),default=0); print(f"  in by {k}: at {t:.1f} min, {d['H'].flat[i]-h0:+.0f} m; on to 300 m {f.flat[B]:.1f} min (820 m {f.flat[q['P']['Edge']]:.1f}); crash to 300 m {t+f.flat[B]:.1f}; {v.mean()*100:.0f}% of the way in the Watcher's sight")
    okf=d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>25)
    for cap in(8,12,16):
        ok=okf&(q['sl3']<=cap); out=[]
        for k in('gate','hand'):
            f=q['f'][k][0]; dr=f.flat[B]; 
            for lo,hi in((3,5),(5,8)):
                m=ok&(f>=lo)&(f<=hi); out.append(f"{k} {lo}-{hi} min: {m.sum()} places, least detour {np.where(m,f+q['b'][0]-dr,99).min():.1f}")
        both=ok&(q['f']['gate'][0]<=8)&(q['f']['hand'][0]<=8); print(f"  flat to {cap} deg: "+'; '.join(out)+f"; within 8 min of both {both.sum()}")
def post(q,i,j):   # how high a lamp at j must stand to show from his eyes at i
    p=q['xy'](j); return need(q,q['xy'](i),p,q['H'].flat[j])[0]
def onto(q,p,j,h):   # on his way p to j: the minute (from the start of p) from which the lamp shows without a break, and the share of the way it shows on
    v=np.array([post(q,i,j)<=h for i in p[:-1]]); return v
def stops(q,mode):   # mode 'near': 3-5 min past the marked way, as asked. 'day': so far in that the walk from there to 820 m from the Watcher and back fits in a 20 min day. Stop 2: half way from stop 1 to 300 m from the Watcher
    d=q['d']; top,t0=q['in_']['hand']; f=q['f']['hand'][0]; b=q['b'][0]; dr=f.flat[q['P']['Body']]; base=d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>25)&(f+b-dr<=1)
    if 'e' not in q:
        de=np.hypot(d['X']-q['eye'][0][0],d['Z']-q['eye'][0][1]); q['R']={r:(dijkstra(q['GR'],indices=np.flatnonzero((de<=r)&d['up']),min_only=True)/60).reshape(d['up'].shape) for r in(820,500,300)}; q['e']=q['R'][820]   # minutes to the nearest place at that distance from the Watcher
    e=q['e']
    for cap in((12,16) if mode=='near' else (16,)):
        if mode=='near': m=base&(q['sl3']<=cap)&(f>=3)&(f<=5) if (base&(q['sl3']<=cap)&(f>=3)&(f<=5)).any() else base&(q['sl3']<=cap)&(f>=5)&(f<=6)
        else: m=base&(q['sl3']<=cap)&(e<=9.5)&(t0+f<=16)
        if m.any(): break
    if not m.any(): m=base&(q['sl3']<=16)&(t0+f<=16); m&=e<=np.where(m,e,np.inf).min()+.5; cap=16; print(f'  day: nothing fits, nearest to 820 m is {e[m].min():.1f} min')
    ix=np.flatnonzero(m); po=np.array([post(q,top,i) for i in ix]); A=int(ix[np.argmin(np.minimum(po,30)*.05+q['sl3'].flat[ix]*.15+f.flat[ix]*(.6 if mode=='day' else 0)+(f+b-dr).flat[ix])])
    fa,pa=q['go'](A); ra=fa.flat[q['P']['Body']]; i2=[next(i for i in (np.flatnonzero(d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>25)&(fa+b-ra<=1.5)&(q['sl3']<=sl)&(abs(fa-b)<=k)) for sl,k in((12,2.5),(12,5),(16,5),(16,8))) if len(i))][0]; c=q['sl3'].flat[i2]*.2+abs(fa-b).flat[i2]*.8+(fa+b-ra).flat[i2]; B_=int(i2[np.argmin(c)])
    return dict(A=A,B=B_,fa=fa,pa=pa,n=len(ix),n2=len(i2),cap=cap,po=post(q,top,A))
def tells(q,s):
    d=q['d']; h0=d['h0']; top,t0=q['in_']['hand']; f,pf=q['f']['hand']; b=q['b'][0]; X,Z=d['X'].ravel(),d['Z'].ravel(); E=q['eye'][0]; P=q['P']; q['S']={}; print(f"  on foot {t0-CLIMB:.1f}, top {t0:.1f}, from the top to 820 m {f.flat[P['Edge']]:.1f}, 300 m {f.flat[P['Body']]:.1f}")
    for mode in('near','day'):
        S=stops(q,mode); q['S'][mode]=S; A,B,fa=S['A'],S['B'],S['fa']; _,pb=q['go'](B); S['pb']=pb; R=q['R']; T=t0+f.flat[A]; v=onto(q,path(pf,A),A,8.); w=onto(q,path(S['pa'],B),B,8.); g=q['f']['gate'][0].flat[A]
        for n,i in(('stop 1',A),('stop 2',B)): print(f"  {mode} {n}: {d['H'].flat[i]-h0:+.0f} m, slope {q['sl3'].flat[i]:.0f}, {'in' if q['vis'].flat[i] else 'OUT OF'} the Watcher's sight; {np.hypot(X[i]-E[0],Z[i]-E[1]):.0f} m from the Watcher, {d['D'].flat[i]:.0f} m from the crash, {X[i]-d['start'][0]:+.0f} east {Z[i]-d['start'][1]:+.0f} north; cliff edge {q['cl'].flat[i]:.0f} m, water {q['dw'].flat[i]:.0f} m")
        print(f"     {S['n']} places (to {S['cap']} deg), {S['n2']} for stop 2; crash to stop 1 {T:.1f}, to stop 2 {T+fa.flat[B]:.1f}, to 300 m {T+fa.flat[B]+b.flat[B]:.1f}; hops from the top {f.flat[A]:.1f} / {fa.flat[B]:.1f} / {b.flat[B]:.1f}; from the last gate {g:.1f}, crash to stop 1 by that gate {q['in_']['gate'][1]+g:.1f}, off the way {f.flat[A]+b.flat[A]-f.flat[P['Body']]:.1f}")
        print(f"     there and back: stop 1 to 820 m {2*R[820].flat[A]:.1f}, 500 m {2*R[500].flat[A]:.1f}, 300 m {2*R[300].flat[A]:.1f}; stop 2 to 820 m {2*R[820].flat[B]:.1f}, 300 m {2*R[300].flat[B]:.1f}; lamp must be {S['po']:.0f} m up to show from the top of the way; an 8 m one shows on {v.mean()*100:.0f}% of the way to it, last blind spot {(len(v)-1-np.flatnonzero(~v)[-1])/len(v)*f.flat[A] if (~v).any() else f.flat[A]:.1f} min before it; stop 2's on {w.mean()*100:.0f}%",flush=True)
SAFE=(150,60,90); CAMP=(60,92,150)
def drawa(q,s,out):
    d=q['d']; X,Z=d['X'].ravel(),d['Z'].ravel(); E=q['eye'][0]; cr=np.array(d['start']); top,t0=q['in_']['hand']; f,pf=q['f']['hand']; S=q['S']['day']; A,B=S['A'],S['B']; W=d['N']*d['cell']; P=q['P']; w=q['w']; o=[]
    body=np.where(q['R'][300]<=0,S['pbd'],np.inf).argmin()
    def dot(m,i,col,r=16): a,b=m.p(X[i],Z[i]); m.g.ellipse((a-r,b-r,a+r,b+r),fill=col,outline=(255,255,255),width=4); m.keep(X[i],Z[i],r+3)
    def mast(m): a,b=m.p(*w['p']); m.g.ellipse((a-14,b-14,a+14,b+14),fill=(255,250,235),outline=INK,width=5); m.keep(*w['p'],16)
    def way(m,p,col): m.line(*C4.rs(X[p],Z[p]),col,6,True)
    pts=np.array([cr,E]); h=np.ptp(pts,0).max()/2+650; cn=np.clip(pts.mean(0),h,W-h); m=canvas(d,(cn[0]-h,cn[1]-h,cn[0]+h,cn[1]+h)); c=d['cell']
    a_,b_,e_,f_=int(round(m.b[1]/c)),int(round(m.b[3]/c)),int(round(m.b[0]/c)),int(round(m.b[2]/c)); hd=(d['up']&~q['vis'])[a_:b_,e_:f_][::-1]; im=np.array(m.im).astype(float); k=np.array(Image.fromarray((hd*255).astype('u1')).resize((SZ,SZ),Image.NEAREST))>127; im[k]=im[k]*.45+np.array(HID)*.55; m.im=Image.fromarray(im.astype('u1')); m.g=ImageDraw.Draw(m.im)
    lines(m,line8(d),LINE,6); way(m,path(q['pr'],w['foot']),INK); way(m,path(pf,A),INK); way(m,path(S['pa'],B),INK); way(m,path(S['pb'],body),INK)
    a,b=m.p(*E); [m.g.ellipse((a-r,b-r,a+r,b+r),outline=INK,width=wd) for r,wd in((820/(2*h)*SZ,3),(300/(2*h)*SZ,5))]; m.g.ellipse((a-22,b-22,a+22,b+22),fill=(255,255,255),outline=INK,width=5); m.g.ellipse((a-7,b-7,a+7,b+7),fill=INK); m.keep(*E,24)
    mast(m); dot(m,A,SAFE); dot(m,B,CAMP); scale(m); start(m,'Crash'); T=t0+f.flat[A]; tb=S['fa'].flat[B]; m.tag(X[A],Z[A],f'1. Wreck, {T:.0f} min',24); m.tag(X[B],Z[B],f'2. Camp, {T+tb:.0f} min',24); m.tag(*E,'Watcher',24); m.tag(*w['p'],f"Way up, {w['t']:.0f} min",22)
    leg=[('dot',SAFE,'Stop 1: small wreck with a roof'),('dot',CAMP,'Stop 2: the cold camp'),('dot',(255,250,235),'Way up by hand, with a lamp'),('dash',INK,'His way on foot'),('line',INK,'Rings: 820 m and 300 m from it'),('line',LINE,'Cliff line, closed'),('box',HID,'Above: the Watcher cannot see'),('box',ICE,'Lake')]
    sheet(f'Two stops above the cliff, seed {s}',['Minutes on foot from the crash, one way. A day is 20 minutes.','Real generator land. The places are picked by my rules. Nothing is built.'],[(m.im,'From the crash to the Watcher',leg)],f'{out}/above1_seed{s}.png')
if __name__=='__main__':
    for s in _q[3:]: q=load3(_q[1],s); print('== seed',s); tells(q,s); S=q['S']['day']; S['pbd'],_=q['go'](S['B']); drawa(q,s,_q[2])
