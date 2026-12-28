# LD-CLIFF-FREE-1, checks on the 40 seeds: what he sees from where, and on what kind of spot a find lies. python free3.py <folder with f2_N.pkl> <out.json>
import sys,glob,json,pickle,re; sys.argv,_z=[sys.argv[0],'',''],sys.argv
from free1 import *
sys.argv=_z
def kind(H,i,j):   # the land's own shape at the point, over 20 m: bulging out = a top or an edge; hollow = a notch; else the open face, where a ledge must hold the find
    r=2; a=H[i-r:i+r+1,j-r:j+r+1]; c=(a.mean()-H[i,j]); return 'top or edge' if c<-1.5 else 'notch or foot' if c>1.5 else 'face'
def sees(d,A,B):   # one straight line between two points over the land, 400 steps
    f=np.linspace(.005,.997,400); x,z,h=[A[n]+(B[n]-A[n])*f for n in range(3)]; return bool((hat(d,x,z)<=h+.3).all())
def one(f):
    V=pickle.load(open(f,'rb')); d=V['d']; o=V['o']; H=d['H']; N=d['N']; X,Z=d['X'],d['Z']; e=lambda k,h:(float(X.flat[k]),float(Z.flat[k]),float(H.flat[k])+h); r=dict(seed=o['seed'])
    K=[kind(H,q['i'],q['j']) for q in V['F'] if 3<q['i']<N-3 and 3<q['j']<N-3]; r['kind']={k:K.count(k) for k in set(K)}
    if o['pilot']: r['lamp_from_crash']=sees(d,(d['start'][0],d['start'][1],d['h0']+1.7),e(o['pilot']['k'],14.)); r['pilot_far']=float(np.hypot(*o['pilot']['xz']))
    if o['wreck']:
        k=o['wreck']['k']; r['wreck_from_crash']=sees(d,(d['start'][0],d['start'][1],d['h0']+1.7),e(k,4.)); r['wreck_far']=float(np.hypot(*o['wreck']['xz']))
        if o['pilot']: r['wreck_from_pilot']=sees(d,e(o['pilot']['k'],1.7),e(k,4.)); r['pilot_wreck_far']=float(np.hypot(*np.subtract(o['pilot']['xz'],o['wreck']['xz'])))
        r['rock_near_wreck']=float((edt(~V['rock'])*d['cell']).flat[k])
    return r
if __name__=='__main__':
    R=[one(f) for f in sorted(glob.glob(_z[1]+'/f2_*.pkl'),key=lambda f:int(re.findall(r'_(\d+)\.pkl',f)[0]))]; json.dump(R,open(_z[2],'w')); q=lambda k:(lambda v:f'{min(v):.0f}/{np.median(v):.0f}/{max(v):.0f} of {len(v)}')([r[k] for r in R if k in r])
    for k in('pilot_far','wreck_far','pilot_wreck_far','rock_near_wreck'): print(k,q(k))
    for k in('lamp_from_crash','wreck_from_crash','wreck_from_pilot'): print(k,sum(r.get(k,False) for r in R),'of',sum(k in r for r in R))
    T={}
    for r in R:
        for k,v in r['kind'].items(): T[k]=T.get(k,0)+v
    print({k:round(v/sum(T.values()),2) for k,v in T.items()})
