# LD-FOUNDRY-1: how far home is from the mother's gate and from the kill ground, how much of the wall he sees from home, and how flat the ground under each daughter is. Counts only, changes nothing
# LDGEN2_DATA=<lands> python gate50.py <biome cache> <out.json> <seeds...>
import sys,json; _z=sys.argv; sys.argv=['x','a','b']; from foundry import *
import foundry; from scipy.ndimage import maximum_filter,minimum_filter; foundry.maximum_filter=maximum_filter; foundry.minimum_filter=minimum_filter
out={}
for s in map(int,_z[3:]):
    d=field('n',s); c=d['cell']; n=d['n']; z=np.load(f'{_z[1]}/b{s}.npz'); J=json.load(open(f'{_z[1]}/b{s}.json')); t=np.where(d['k']==1,d['t'],np.inf); w,a,b,g,floor,al,o,tall=dam(d); o=o/np.hypot(*o); st=d['i']; zz,xx=np.indices(t.shape); P=np.stack([(xx+.5)*c,(zz+.5)*c],-1)
    T=cKDTree(np.stack([a+(b-a)*q for q in np.linspace(0,1,200)])); near=np.hypot(P[...,0]-g[0],P[...,1]-g[1])<w+200; dw=np.full(t.shape,9e9); dw[near]=T.query(P[near])[0]; wall=(dw<=14)&d['L']
    front=np.argwhere(np.isfinite(t)&(dw>14)&near&(((P-g)@o)>0)); gate=tuple(front[np.hypot((front[:,1]+.5)*c-(g+o*40)[0],(front[:,0]+.5)*c-(g+o*40)[1]).argmin()]); walk=float(t[gate]); kill=float(np.clip(KILL[0]*walk,KILL[1],KILL[2])); W=np.argwhere(wall)
    E=[tuple(st)]+[(int(st[0]+r*np.sin(q)/c),int(st[1]+r*np.cos(q)/c)) for r in(100,200,300) for q in np.arange(8)*np.pi/4]; E=[e for e in E if d['L'][e] and d['k'][e]==1]; v=[round(float(rays(d,e,W,tall).mean())*100) for e in E]
    r=dict(straight=round(float(np.hypot((st[1]+.5)*c-g[0],(st[0]+.5)*c-g[1]))),walk=round(walk),kill=round(kill),home_to_kill=round(walk-kill),wall=round(w),tall=tall,seen=v[0],seen300=max(v),ground={})
    kw=np.where(np.isfinite(t),1,0); H=d['H']; q=int(round(80/c))//2
    for b_,e in J['eight'].items():
        at,f=works(d,z['B'],kw,int(b_),e['spot']); y=H[at[0]-q:at[0]+q+1,at[1]-q:at[1]+q+1]; m=np.median(y); r['ground'][b_]=dict(climb=f[80],climb40=f[40],climb120=f[120],kept=f['kept'],beside=f.get('beside',0),at=at,gate=round(float(np.hypot((at[1]+.5)*c-g[0],(at[0]+.5)*c-g[1]))),up=round(float(y.max()-m),1),down=round(float(m-y.min()),1),earth=round(float(np.maximum(y-m,0).sum()*c*c)))
    out[s]=r; print(s,{k:v for k,v in r.items() if k!='ground'},flush=True)
json.dump(out,open(_z[2],'w'))
