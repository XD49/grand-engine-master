# LD-GIANT-6: which of the eight boss places, and the summit, a man sees from the start and from the best lookout within 1 km of it. Clear day.
# LDGEN2_DATA=<lands> python eight_sight.py <biome cache> <out.json> <seeds...>
import sys,json; _s=sys.argv; import numpy as np; from biomes12 import field; from eight import PLACES; from scipy.ndimage import map_coordinates
EYE=1.7; MIN=2.; NEAR=1000.; STEP=80.; STACK=30.; CODES=[*PLACES,50]   # m; ha of a place that must show; m; m between the lookouts tried; m, a building's stack in the middle of a place
def rays(d,eye,T,top):   # which targets T (cells) at `top` m over their ground are in view from the eye's cell; samples every 8 m or closer
    c=d['cell']; up=d['up']; y,x=eye; ez=up[y,x]+EYE; n=max(60,int(np.hypot(T[:,0]-y,T[:,1]-x).max()*c/8)); v=np.ones(len(T),bool); tz=up[T[:,0],T[:,1]]+top
    for q in np.array_split(np.linspace(0,1,n+2)[1:-1],max(1,n//60)):
        i=np.flatnonzero(v)
        if not len(i): break
        Y=y+(T[i,0]-y)*q[:,None]; X=x+(T[i,1]-x)*q[:,None]; far=np.hypot(Y-T[i,0],X-T[i,1])>1.; h=map_coordinates(up,[Y,X],order=1,mode='nearest'); v[i]=((h<=ez+(tz[i]-ez)*q[:,None]+.3)|~far).all(0)
    return v
def one(F,s):
    d=field('n',s); c=d['cell']; ha=c*c/1e4; up=d['up']; o=json.load(open(f'{F}/b{s}.json')); B=np.load(f'{F}/b{s}.npz')['B']; cells=[np.argwhere(B==b) for b in CODES]; own=np.concatenate([np.full(len(q),i) for i,q in enumerate(cells)]); T=np.concatenate(cells); H=np.array([q[np.hypot(*(q-q.mean(0)).T).argmin()] for q in cells])
    def look(e,full=False):
        g=rays(d,e,T,0.); a=np.bincount(own[g],minlength=9)*ha; r=dict(ha=a,n=int((a[:8]>=MIN).sum()))
        if full: r['man']=np.bincount(own[rays(d,e,T,EYE)],minlength=9)*ha; r['stack']=rays(d,e,H,STACK)
        return r
    i0=d['i']; k=int(STEP/c); w=int(NEAR/c); C=[]
    for y in range(i0[0]-w,i0[0]+w+1,k):
        for x in range(i0[1]-w,i0[1]+w+1,k):
            y0,x0=max(0,y-k//2),max(0,x-k//2); Z=np.where(d['L']&np.isfinite(d['t']),up,-9e9)[y0:y0+k,x0:x0+k]   # the highest spot of each square that he can walk to
            if Z.size and Z.max()>-1e9:
                a=np.unravel_index(Z.argmax(),Z.shape); p=(y0+int(a[0]),x0+int(a[1]))
                if np.hypot(p[0]-i0[0],p[1]-i0[1])*c<=NEAR: C.append(p)
    R=[look(p) for p in C]; b=max(range(len(C)),key=lambda j:(R[j]['n'],R[j]['ha'].sum())); out=dict(seed=s,tried=len(C))
    for name,e in(('start',tuple(i0)),('lookout',C[b])):
        r=look(e,True); out[name]=dict(cell=[int(v) for v in e],walk=round(float(d['t'][e])),above_start=round(float(up[e])),sees=[CODES[j] for j in range(9) if r['ha'][j]>=MIN],sees_man=[CODES[j] for j in range(9) if r['man'][j]>=MIN],sees_stack=[CODES[j] for j in range(9) if r['stack'][j]],ha=[round(float(v),1) for v in r['ha']])
    out['any']=[CODES[j] for j in range(9) if any(r['ha'][j]>=MIN for r in R)]
    return out
if __name__=='__main__':
    O=[]
    for s in _s[3:]: O.append(one(_s[1],int(s))); print(json.dumps(O[-1]),flush=True)
    json.dump(O,open(_s[2],'w'),indent=1)
