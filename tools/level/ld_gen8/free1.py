# LD-CLIFF-FREE-1: rock where the plain land is steep, and finds on the rock. No line, no gate, no planned way.
# LDGEN2_DATA=<dump folder> python free1.py <outdir> <seeds...>
import sys; _y=sys.argv; sys.argv=[_y[0],'','']
from sleeper1 import *; import os
sys.argv=_y; ROCK=float(os.environ.get('ROCK',42)); SQ=float(os.environ.get('SQ',100)); MINC=6.; HAND=60.   # degrees: rock shows where he can no longer walk. metres: one try in each square of SQ. metres of climbing a find must cost. degrees: bare hands (decided 22 Dec)
BAND=((-99,20,'anyone'),(20,50,'made clothes'),(50,80,'between'),(80,125,'the suit'),(125,9999,'a fire on the way'))   # SYS-COLD-GATE-1 version 2
def climb(d,walk):   # metres of rock he climbs to a point, by the way that climbs least, from any ground he can walk to; bare hands to 60 degrees, and with gear anywhere
    H=d['H'].ravel(); sl=d['sl'].ravel(); w=walk.ravel(); o=[]
    for lim in(HAND,91.):
        f=lambda p,q,L: np.where((sl[p]<=lim)&(sl[q]<=lim)&d['land'].ravel()[p]&d['land'].ravel()[q],np.where(w[p]&w[q],1e-6,np.abs(H[q]-H[p])+1e-6),np.inf)
        o.append(dijkstra(graph(d,f),indices=np.flatnonzero(w),min_only=True).reshape(walk.shape))
    return o
def base(s): return plain(s)   # the land as it is. Tried and dropped: breaking slopes into walls and benches by noise. It gave no more finds near the crash
def world(s):
    q=base(s); d=q['d']; c=d['cell']; N=d['N']; up=d['H']-d['h0']; land=d['land']&(d['W']<=0); rock=land&(d['sl']>ROCK); walk=np.isfinite(q['T0'])&land; hand,gear=climb(d,walk); th=dijkstra(graph(d,cost(d,hands=True)),indices=d['i0']).reshape(N,N)/60
    r=np.random.default_rng(s*7919+11); n=int(N*c/SQ); a,b=np.mgrid[0:n,0:n]; x=(b+r.random((n,n)))*SQ; z=(a+r.random((n,n)))*SQ; i=np.minimum((z/c).astype(int),N-1).ravel(); j=np.minimum((x/c).astype(int),N-1).ravel()
    k=rock[i,j]&np.isfinite(gear[i,j])&(gear[i,j]>=MINC); i,j=i[k],j[k]; F=[dict(i=int(a_),j=int(b_),up=float(up[a_,b_]),dist=float(d['D'][a_,b_]),slope=float(d['sl'][a_,b_]),climb=float(min(hand[a_,b_],gear[a_,b_]) if np.isfinite(hand[a_,b_]) else gear[a_,b_]),hands=bool(np.isfinite(hand[a_,b_])),t=float(th[a_,b_]) if np.isfinite(th[a_,b_]) else None,seen=bool(q['vis'][a_,b_])) for a_,b_ in zip(i,j)]
    lab,m=label(rock,np.ones((3,3))); z_=np.bincount(lab.ravel())[1:]; near=rock&(d['D']<1500)
    out=dict(seed=s,rock_share=float(rock.sum()/land.sum()),faces=int((z_>=3).sum()),nearest_rock=float(d['D'][rock].min()),finds=len(F),bands=[])
    for lo,hi,who in BAND:
        G=[f for f in F if lo<=f['up']<hi]; g=[f for f in G if f['hands']]; m_=rock&(up>=lo)&(up<hi); out['bands'].append(dict(who=who,rock_ha=float(m_.sum()*c*c/1e4),rock_ha_1500=float((m_&near).sum()*c*c/1e4),nearest_rock=float(d['D'][m_].min()) if m_.any() else None,finds=len(G),by_hand=len(g),finds_1500=sum(f['dist']<1500 for f in G),by_hand_1500=sum(f['dist']<1500 for f in g),nearest_find=min((f['dist'] for f in G),default=None),min10=sum(f['t'] is not None and f['t']<=10 for f in g),climb=float(np.median([f['climb'] for f in G])) if G else None))
    return out,dict(F=F,rock=rock,hand=hand,gear=gear,vis=q['vis'],d={k:v for k,v in d.items() if k in('N','cell','start','H','W','sl','X','Z','D','h0','land','E')})
if __name__=='__main__':
    O=[]
    for s in map(int,_y[2:]):
        o,V=world(s); O.append(o); print(s,f"rock {o['rock_share']*100:.1f}% nearest {o['nearest_rock']:.0f} finds {o['finds']}",[(b['who'],round(b['rock_ha_1500'],1),b['nearest_rock'] and round(b['nearest_rock']),'finds',b['finds'],'hand',b['by_hand'],'in1500',b['finds_1500'],b['by_hand_1500'],'10min',b['min10'],'climb',b['climb'] and round(b['climb'])) for b in o['bands']],flush=True); pickle.dump(V,open(f'{_y[1]}/fr_{s}.pkl','wb'))
    json.dump(O,open(f'{_y[1]}/fr_{_y[2]}.json','w'))
