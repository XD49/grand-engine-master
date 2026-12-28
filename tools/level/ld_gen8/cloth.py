# LD-CRAFT-CLOTHES-1, version 2: where the cloth for made clothes lies, as beat3.py's rule places it, and what happens to him in the coat alone. 8 km land, 1 m ground.
# LDGEN2_DATA, FINE as beat3.py: python cloth.py <folder with f2_N.pkl> <folder with wsN.json> <out.json> <seeds...>
import sys; _c=sys.argv; sys.argv=[_c[0],_c[1],_c[2]]
from beat3 import *
COAT=3
def coat(way,wind,stay):   # 07:00, full warmth, the found coat; the torn suit (+9, keeps out 2 m/s) after `stay` seconds with the pilot; home again
    z=T1.SY.mk(1.,wind,*T1.P,'coat'); z.go(way,COAT); up=dict(alive=z.dead is None,warmth=round(z.w),health=round(z.hp)); z.stand(stay,way[-1][0],COAT); z.ch=T1.SY.K['made'][1]; z.go(way[::-1],9); return dict(up=up,home=dict(alive=z.dead is None,warmth=round(z.w),health=round(z.hp)))
def one_(s):
    L=Land1(s); d=L.d; F=fixed(s)[0]; rule(L,F); G=graph(d,cost(d)); st=d['start']; up=(d['H']-d['h0'])
    P=pickle.load(open(f'{_c[1]}/f2_{s}.pkl','rb'))['o']['pilot']; D,R=dijkstra(G,indices=[d['i0'],P['k']],return_predecessors=True); D=D/60; pa=np.asarray(path(R[0],P['k'])); X,Z=d['X'].ravel()-st[0],d['Z'].ravel()-st[1]
    a=np.radians(np.arange(0,360,10)); ring=np.sin(a)*45,np.cos(a)*45; O=[]
    for o in [o for o in L.squares if 'cloth' in o]:
        i=int(np.argmin((X-o['x'])**2+(Z-o['z'])**2)); q=(o['x'],o['z']); r=dict(at=list(q),up=round(o['up'],1),cloth=o['cloth'],was_empty=bool(o['r']<300 and not np.random.default_rng([s,int(q[0]//160)+500,int(q[1]//160)+500,77]).random()<=.75),min=round(float(D[0][i]),1),back_min=round(float(D[0][i]),1))
        if o['kind']=='soldier': r['seen_from_the_crash_fields_edge']=round(float(L.sees(*ring,q,K['soldier'][0]).mean()),2); r['kind']='soldier'
        else: r.update(kind='chute',detour=round(float(D[0][i]+D[1][i]-D[0][P['k']]),1),seen_on_the_way=bool(L.sees(X[pa[::5]],Z[pa[::5]],q,5.).any()))
        O.append(r)
    w=leg(D[0],up,pa); return dict(seed=s,pilot=dict(xz=P['xz'],up=P['up'],min=round(float(D[0][P['k']]),1)),soldiers=[o for o in O if o['kind']=='soldier'],parachute=next(o for o in O if o['kind']=='chute'),coat_alone={f'wind {v}, {t} s with the pilot':coat(w,v,t) for v in(1.2,2.) for t in(10,60)},way=[[round(float(X[k])),round(float(Z[k]))] for k in pa[::3]])
if __name__=='__main__':
    O=[one_(int(s)) for s in _c[4:]]; json.dump(O,open(_c[3],'w'))
