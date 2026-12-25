# LD-SEE500-1: from how many of 24 eyes at 500 m a stack of 20, 30, 45 or 60 m shows, standing on the works' ground or on the highest walkable ground of the place. Clear day, bare land without trees
# LDGEN2_DATA=<lands> python see500.py <biome cache> <out.json> <seeds...>
import sys,json; _z=sys.argv; sys.argv=['x','a','b']; import foundry; from foundry import *; from scipy.ndimage import maximum_filter,minimum_filter; foundry.maximum_filter=maximum_filter; foundry.minimum_filter=minimum_filter
TALL=(20,30,45,60); out={}
for s in _z[3:]:
    s=int(s); d=field('n',s); c=d['cell']; z=np.load(f'{_z[1]}/b{s}.npz'); J=json.load(open(f'{_z[1]}/b{s}.json')); k=np.where((d['k']==1)&np.isfinite(d['t']),1,0); r={}
    for b,v in J['eight'].items():
        m=(z['B']==int(b))&(k==1); spot=np.array(v['spot']); a=np.arange(24)*np.pi/12; E=[e for e in ((int(round(spot[0]+500*np.sin(q)/c)),int(round(spot[1]+500*np.cos(q)/c))) for q in a) if 0<=e[0]<d['n'] and 0<=e[1]<d['n'] and d['L'][e]]
        at,_=works(d,z['B'],k,int(b),v['spot']); hi=np.unravel_index(np.where(m,d['up'],-1e9).argmax(),m.shape); q={'before':v['seen_from'],'eyes':len(E)}
        for n,p in(('works',at),('high',hi)): q[n]=[round(100*float(np.mean([rays(d,e,np.array([p]),float(h))[0] for e in E]))) for h in TALL]
        r[b]=q
    out[s]=r; print(s,flush=True)
json.dump(out,open(_z[2],'w'))
