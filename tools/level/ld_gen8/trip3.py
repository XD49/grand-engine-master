# LD-TRIP-UP-3: the first trip in one day or in two, on both wreck places, and what the height of the wreck costs. LDGEN2_DATA, FINE as trip1.py
# python trip3.py <out.json> <folder today> <folder soonest from the pilot> <seeds...>
import sys; b_=sys.argv; sys.argv=[b_[0],b_[2],'x','x']
from wreck_seen import *; import wreck_seen as WS
light=lambda h: h['minute']<=20 and h['clock']<='19:00'   # home before dusk. 20.0 can be 19:03
def days(tr):   # the answers from one trip of trip1.py
    if 'home_same_day' not in tr: return dict(reach=False,why=tr.get('fails'))
    h=tr['home_same_day']; n=tr['night']['two then eight at 20:00, worst']; hm=n.get('home')
    return dict(reach=True,warm=tr['wreck_arrive']['warmth'],hp=tr['wreck_arrive']['health'],arrive=tr['wreck_arrive']['clock'],up=tr['wreck']['up'],min=tr['walk_min'],one_day=h['dead'] is None and light(h),home=h['clock'],home_dead=h['dead'],night=n['dead'] is None and hm is not None and hm['dead'] is None,windy=tr['windy']['dead'] is None,windy_hp=tr['windy']['health'],latest=tr['latest_start_for_the_wreck'])
def bench(s,f):   # day one pilot and home; day two from the crash with the suit, straight to the wreck and home
    T1._t=['t',f,'x']; V=pickle.load(open(f'{f}/f2_{s}.pkl','rb')); o=V['o']
    if not o['pilot'] or not o['wreck']: return None
    q=T1.base(s); d=q['d']; up=d['H']-d['h0']; G=graph(d,cost(d,hands=False)); D,R=dijkstra(G,indices=[d['i0'],o['pilot']['k']],return_predecessors=True); D=D/60; U=leg(D[1],up,path(R[1],o['wreck']['k'])); L=leg(D[0],up,path(R[0],o['wreck']['k'])); P=leg(D[0],up,path(R[0],o['pilot']['k'])); r={}
    a=body('made',1.2,1.).go(P,6).stand(STAY,P[-1][0],6).go(P[::-1],6); r['day1_home']=st(a)
    for nm,w in(('calm',1.2),('windy',2.)):
        z=body('suit',w,1.).go(L,9); x=st(z); z.stand(STAY,L[-1][0],9).go(L[::-1],9); y=st(z); r[nm]=dict(wreck=x,home=y,works=y['dead'] is None and light(y))
    for nm,w in(('torn',1.2),('torn_windy',2.)):   # SYS-CLOTHES-CRAFT-1, not decided: the pilot's suit is torn (+9, keeps 2 m/s of wind out) and he goes straight on
        z=body('made',w,1.).go(P,6).stand(STAY,P[-1][0],6); z.ch=SY.keep(2.,1.); z.go(U,9); x=st(z); z.stand(STAY,U[-1][0],9).go(L[::-1],9); r[nm]=dict(wreck=x,home=st(z))
    n=body('made',1.2,1.).go(L,6); r['made_only']=st(n)
    z=body('made',2.,1.).go(P,6).stand(STAY,P[-1][0],6); z.ch=SY.K['suit'][1]; z.go(U,9); g=dict(wreck=st(z)); w,hp,t0=z.w,z.hp,z.t; alive=z.dead is None; z.stand(STAY,L[-1][0],9).go(L[::-1],9); y=st(z); g.update(home=y,one_day=y['dead'] is None and light(y))   # the whole trip on a windy day, the whole suit
    if alive: TA.ST['w']=(NS(t=t0,w=w,hp=hp),float(U[-1][0])); e=T1.TA.S('w',10,-99,'worst',(2,real(20))); h=None if e['dead'] is not None else st(body('suit',2.,1.,30.,e['w'],e['hp']).go(L[::-1],9)); g['night']=dict(works=h is not None and h['dead'] is None,dead_in_the_wreck=None if e['dead'] is None else TA.ck(e['dead']),home=h)
    r['windy_all_day']=g; return r
def bands(s,f):   # minutes from the pilot to the soonest good ground, by height; the same rules but for the height
    V=pickle.load(open(f'{f}/f2_{s}.pkl','rb')); o=V['o']
    if not o['pilot']: return None
    q=T1.base(s); d=q['d']; N=d['N']; up=(d['H']-d['h0']); s_=np.array(d['start']); G=graph(d,cost(d)); D=dijkstra(G,indices=[d['i0'],o['pilot']['k']])/60; X,Z=d['X'].ravel()-s_[0],d['Z'].ravel()-s_[1]; sh,off=LM.sheet(d['H'],2); b=q['coarse']; bz,bx=[(d[k]-b[k][0,0])/b['cell'] for k in('Z','X')]; e8=map_coordinates(b['E8'].astype(float),[bz,bx],order=1); inn=np.zeros((N,N),bool); inn[10:-10,10:-10]=True
    m=(inn&(q['dw']>25)&(e8>300)&(sh<=15)&(off<=.6)).ravel()&np.isfinite(D[1]); u=up.ravel(); O={}
    for lo,hi in((45,60),(60,80),(80,110),(110,140)):
        w=np.flatnonzero(m&(u>=lo)&(u<=hi)); O[f'{lo}-{hi}']=None if not len(w) else dict(pilot=round(float(D[1][w].min()),1),crash=round(float(D[0][w[D[1][w].argmin()]]),1))
    return O
if __name__=='__main__':
    O=[]
    for s in map(int,b_[4:]):
        r=dict(seed=s)
        for nm,f in(('today',b_[2]),('soonest',b_[3])): t=json.load(open(f'{f}/trip{s}.json'))[0]; r[nm]=days(t); r[nm]['bench']=bench(s,f) if r[nm]['reach'] else None
        r['bands']=bands(s,b_[2]); O.append(r); print(json.dumps(r),flush=True)
    json.dump(O,open(b_[1],'w'))
