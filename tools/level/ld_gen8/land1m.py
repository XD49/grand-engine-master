# LD-TRIP-UP-1 on 1 m ground: the land dumped by patch/raid.cs.txt (-1000 -1000 2001 2001, metres from the crash) as 2 m cells, and the pilot and the small wreck placed again on it.
# LDGEN2_DATA=<dump folder> python land1m.py <folder with gN_0.bin> <folder with the old f2_N.pkl> <outdir> <seeds...>. trip1.py and trip1_draw.py use this land when FINE=<folder with gN_0.bin>
import sys; _u=sys.argv; sys.argv=[_u[0],'','']
from free1 import *; import free1
from scipy.ndimage import map_coordinates,uniform_filter,binary_dilation
sys.argv=_u; C=2; R=1000; ICE=.05
def fine(F,s):   # open water: water with under 5 cm of ice (the game's own limit). A 2 m cell is open when any metre of it is
    n=2*R+1; h,w,i=np.fromfile(f'{F}/g{s}_0.bin','<f4').reshape(3,n,n).astype(float); wet=w>h; op=wet&(i<ICE); top=np.where(wet,w,h); N=(n-1)//C; k=lambda a,f:f(a[:N*C,:N*C].reshape(N,C,N,C),(1,3)); H=k(top,np.mean); W=k(wet,np.max); O=k(op,np.max)
    b,_=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); st=b['start']; g=-R+(np.arange(N)+.5)*C-.5; X,Z=np.meshgrid(g+st[0],g+st[1]); gz,gx=np.gradient(H,C)
    d=dict(N=N,cell=float(C),s=s,start=st,H=H,ice=H,W=W.astype(float),open=O,land=~O,up=np.zeros((N,N),bool),X=X,Z=Z,sl=np.degrees(np.arctan(np.hypot(gx,gz))),D=np.hypot(X-st[0],Z-st[1]),h0=float(top[R,R]),raw=h,wet=wet,opn=op); d['i0']=int(np.argmin(d['D'])); return dict(d=d,dw=edt(~wet)[:N*C:C,:N*C:C],coarse=b)
def around(d,x,z,r=25):   # the ground round a place, on 1 m: the steepest metre within r, and how far to any water
    a=np.radians(np.arange(0,360,10)); m=np.arange(r+1); p=map_coordinates(d['raw'],[(z+R+np.cos(a)[:,None]*m).ravel(),(x+R+np.sin(a)[:,None]*m).ravel()],order=1,mode='nearest').reshape(36,-1); return round(float(np.degrees(np.arctan(np.abs(np.diff(p,axis=1)).max()))))
ROUGH=.6; MOVE=60.; ROUND=42   # guesses: metres of hump or hollow under the wreck (Art's mound and drift fill up to 2 m), and how far an old place may move before it is searched anew; the steepest metre within 25 m: he can still walk all round it
def sheet(H,c,r=6):   # slope of a flat sheet over 14 x 14 m, about the wreck with its mound, and the largest gap from it
    k=int(r/c); n=2*k+1; v=np.arange(-k,k+1)*c; from scipy.ndimage import convolve,maximum_filter as mf,minimum_filter
    gx=-convolve(H,np.tile(v,(n,1))/(n*(v**2).sum())); gz=-convolve(H,np.tile(v[:,None],(1,n))/(n*(v**2).sum())); m=uniform_filter(H,n); off=np.zeros(H.shape)
    for a in range(-k,k+1):
        for b in range(-k,k+1): off=np.maximum(off,np.abs(np.roll(H,(-a,-b),(0,1))-m-gz*a*c-gx*b*c))
    return np.degrees(np.arctan(np.hypot(gx,gz))),off
def place(F,old,s):
    import free2 as F2; q=fine(F,s); d=q['d']; N=d['N']; up=d['H']-d['h0']; st=d['start']; b=q['coarse']; dw=q['dw']; t,pr=dijkstra(graph(d,cost(d,hands=True)),indices=d['i0'],return_predecessors=True); t=t/60; T=dijkstra(graph(d,cost(d)),indices=d['i0'])/60
    def ok(cl,k): p=np.asarray(path(pr,k)); return F2.trip(cl,t[p],up.flat[p])
    bz,bx=[(d[k]-b[k][0,0])/b['cell'] for k in('Z','X')]; see=map_coordinates(seen(b,(st[0],st[1],b['h0']+1.7),t=14.)[0].astype(float),[bz,bx],order=0)>.5; e8=map_coordinates(b['E8'].astype(float),[bz,bx],order=1); sh,off=sheet(d['H'],C)
    e=lambda x,z:int(round((z+R)/C))*N+int(round((x+R)/C)); xz=lambda k:[round(float(d['X'].flat[k]-st[0])),round(float(d['Z'].flat[k]-st[1]))]
    tell=lambda k:dict(k=int(k),xz=xz(k),up=round(float(up.flat[k])),t=round(float(t[k]),1),walk_only=round(float(T[k]),1),sheet=round(float(sh.flat[k])),rough=round(float(off.flat[k]),1),steep25=around(d,*xz(k)),water_m=round(float(dw.flat[k])),warm_home={c:bool(ok(c,k)) for c in('made','suit')},mast_seen=bool(see.flat[k]))
    o0=pickle.load(open(f'{old}/f2_{s}.pkl','rb'))['o']; r=dict(old_pilot=tell(e(*o0['pilot']['xz'])),old_wreck=o0['wreck'] and tell(e(*o0['wreck']['xz'])))
    inn=np.ones((N,N),bool); inn[:10]=inn[-10:]=False; inn[:,:10]=inn[:,-10:]=False; tt=t.reshape(N,N); TT=T.reshape(N,N)
    def pick(m,old,good):   # the old place if it is good, else the nearest good spot within MOVE of it, else the soonest reached
        w=np.flatnonzero(m); g=np.hypot(d['X'].flat[w]-st[0]-old[0],d['Z'].flat[w]-st[1]-old[1]); a=w[np.argsort(g,kind='stable')][:int((g<=MOVE).sum())]; b_=w[np.argsort(t[w],kind='stable')]
        for how,L in(('moved',a),('new',b_[::5])):
            for k in L:
                if around(d,*xz(k))<=ROUND and good(k): return int(k),how
        return None,'none'
    base_=inn&np.isfinite(TT)&(off<=ROUGH)&(dw>25); n=[]
    pilot,hp=pick(base_&see&(sh<=20)&(up>=25)&(up<=45)&(tt>=4)&(tt<=8),o0['pilot']['xz'],lambda k:ok('made',k))
    wr=None   # the small wreck: the soonest reached good place on ground of 15 degrees or less (Art: 15 is fine, 20 is the limit), else to 20
    for lim in(15,20):
        m=base_&(up>=80)&(up<=110)&(sh<=lim)&(e8>300)&(TT<=14); n.append(int(m.sum())); wr,hw=pick(m,(1e6,1e6),lambda k:ok('suit',k) and not ok('made',k))
        if wr is not None: break
    r['how']=dict(pilot=hp,wreck=hw)
    r.update(cells=n,limit=lim,pilot=pilot and tell(pilot),wreck=wr and tell(wr)); return r
if __name__=='__main__':
    for s in map(int,_u[4:]): r=place(_u[1],_u[2],s); print(s,'\n'.join(f'{a}: {json.dumps(b)}' for a,b in r.items()),flush=True); pickle.dump(dict(o=dict(pilot=r['pilot'],wreck=r['wreck']),r=r),open(f'{_u[3]}/f2_{s}.pkl','wb'))
