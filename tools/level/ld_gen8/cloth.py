# LD-CRAFT-CLOTHES-1: where the cloth for made clothes lies on the first trips, on the beat of LD-BEAT-3. 8 km land, 1 m ground.
# LDGEN2_DATA, FINE as beat3.py: python cloth.py <folder with f2_N.pkl> <folder with wsN.json> <out.json> <seeds...>
import sys; _c=sys.argv; sys.argv=[_c[0],_c[1],_c[2]]
from beat3 import *
CLOTH=dict(soldier=1.5,chute=3,camp=0)
def one_(s):
    L=Land1(s); d=L.d; F=fixed(s)[0]; T=rule(L,F); G=graph(d,cost(d)); st=d['start']; N=d['N']; up=(d['H']-d['h0']); cell=d['cell']
    P=pickle.load(open(f'{_c[1]}/f2_{s}.pkl','rb'))['o']['pilot']; D,R=dijkstra(G,indices=[d['i0'],P['k']],return_predecessors=True); D=D/60; pa=np.asarray(path(R[0],P['k'])); X,Z=d['X'].ravel()-st[0],d['Z'].ravel()-st[1]
    O=[]
    for x,z,k in T:   # every thing of the beat: the rule below only changes what lies there, never where
        i=int(np.argmin((X-x)**2+(Z-z)**2)); q=path(R[0],i) if np.isfinite(D[0][i]) else None
        O.append(dict(at=[x,z],kind=k,up=round(float(up.flat[i]),1),top=None if q is None else round(float(up.flat[q].max())),min=None if q is None else round(float(D[0][i]),1),from_pilot=None if not np.isfinite(D[1][i]) else round(float(D[1][i]),1),detour=None if q is None else round(float(D[0][i]+D[1][i]-D[0][P['k']]),1)))
    low=sorted([o for o in O if o['min'] and o['up']<=25 and o['top']<=28],key=lambda o:o['min'])[:2]; mid=[o for o in O if o['min'] and 25<o['up']<=45 and o['top']<=50]
    for o in mid: o['seen_on_the_way']=bool(L.sees(X[pa[::5]],Z[pa[::5]],o['at'],5.).any())   # pa ends at the pilot
    mid=sorted(mid,key=lambda o:o['detour']+(0 if o['seen_on_the_way'] else 3))[:1]   # the coat's height: two soldiers soonest from the crash. The made clothes' height: the parachute seen on the way to the pilot if that costs no more than 3 minutes more, else the one with the least extra walk
    for o in low: o['cloth']='soldier'
    for o in mid: o['cloth']='chute'
    return dict(seed=s,pilot=dict(xz=P['xz'],up=P['up'],min=round(float(D[0][P['k']]),1)),man=O,way=[[round(float(X[k])),round(float(Z[k]))] for k in pa[::3]])
if __name__=='__main__':
    O=[one_(int(s)) for s in _c[4:]]; json.dump(O,open(_c[3],'w'))
