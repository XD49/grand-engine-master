# LD-TRIP-UP-1: crash, pilot with the mast, small wreck; the night there; and home. On the places of free2.py, with Systems' cold and wood rules. 8 km land.
# LDGEN2_DATA=<dump folder> python trip1.py <folder with f2_N.pkl> <out.json> <seeds...>
import sys; _t=sys.argv; sys.argv=[_t[0],'','']
from free1 import *; from types import SimpleNamespace as NS
SR='D:/Game Dev/Dopamine Factory/reports/systems/'; _c=os.getcwd(); sys.path.insert(0,SR+'sys-finds-2'); sys.path.insert(0,SR+'sys-cold-gate-1'); import curve2 as SY, tall as TA; os.chdir(_c); sys.argv=_t
if os.environ.get('FINE'):   # the ground of land1m.py: 1 m dumps in 2 m cells, creeks and banks in it, no way over open water
    import land1m; sys.argv=_t; base=lambda s: land1m.fine(os.environ['FINE'],s)
HANDS='FINE' not in os.environ   # on 1 m ground he walks all the way: the fastest way climbed up to 78 m by hand in one go, and a full bar is about 13 m
P=(.05,20,1.5); STAY=60; DUSK=20.; real=TA.real   # one minute at each place; the day is 20 minutes, minute 0 = 07:00, dusk = 19:00
ck=lambda m: (lambda x:f'{int(x)//60%24:02d}:{int(x)%60:02d}')(round((7+m*.6 if m<=20 else 19+(m-20)/10*12)*60))
def body(cl,wind,slow,t=0.,w=100.,hp=100.): z=SY.mk(slow,wind,*P,cl); z.t=t*60; z.w=w; z.hp=hp; return z
def leg(t,up,p):   # (metres over the crash, seconds) of every step of a way
    p=np.asarray(p); p=p if t[p[0]]<=t[p[-1]] else p[::-1]; s=np.abs(np.diff(t[p]))*60; h=up.flat[p]; return [(float(max(0,(a+b)/2)),float(c)) for a,b,c in zip(h[:-1],h[1:],s)]
def st(z): return dict(clock=ck(z.t/60),minute=round(z.t/60,1),warmth=round(z.w),health=round(z.hp),low_warmth=round(z.low),dead=None if z.dead is None else ck(z.dead))
def fog(x,h): x=float(x); v=np.interp(x,[0,30,90,135,180],[0,.1,.5,.9,.98]); k=np.clip(1-(h+10)/110,0,1); v=v*(.35+.65*k*k*(3-2*k)); return float(1-(1-v)*(1-np.clip((x-180)/640,0,1)))   # the day fog of first8.py: share of a thing that is hidden
def walk(L,mast=True,wind=1.2,slow=1.,suit=True,t=0.):   # to the pilot in made clothes, a minute, the suit, to the wreck
    z=body('made',wind,slow,t).go(L[0],6); a=st(z); z.stand(STAY,L[0][-1][0],6)
    if suit: z.ch=SY.K['suit'][1]
    z.low=z.w; z.go(L[1],9 if suit else 6); return z,a
def one(s):
    V=pickle.load(open(f'{_t[1]}/f2_{s}.pkl','rb')); o=V['o']; r=dict(seed=s)
    if not o['pilot'] or not o['wreck']: return dict(r,fails='no wreck place 80 to 110 m up that the suit reaches and leaves warm',pilot=o['pilot'] and dict(xz=o['pilot']['xz'],up=o['pilot']['up'],t=o['pilot']['t']))
    q=base(s); d=q['d']; up=(d['H']-d['h0']); kp,kw=o['pilot']['k'],o['wreck']['k']; G=graph(d,cost(d,hands=HANDS)); D,R=dijkstra(G,indices=[d['i0'],kp],return_predecessors=True); D=D/60
    pa,pb,pc=path(R[0],kp),path(R[1],kw),path(R[0],kw); L=[leg(D[0],up,pa),leg(D[1],up,pb),leg(D[0],up,pc)]; home=L[2][::-1]; mins=[sum(x[1] for x in l)/60 for l in L]; X,Z=d['X'],d['Z']; sl=d['sl'].ravel()
    W=lambda p:[[round(float(X.flat[k]-d['start'][0])),round(float(Z.flat[k]-d['start'][1]))] for k in (p if p[0]!=kw else p[::-1])]
    r.update(pilot=dict(xz=o['pilot']['xz'],up=o['pilot']['up'],far=round(float(np.hypot(*o['pilot']['xz'])))),wreck=dict(xz=o['wreck']['xz'],up=o['wreck']['up'],far=round(float(np.hypot(*o['wreck']['xz'])))),walk_min=[round(m,1) for m in mins],top=[round(max(x[0] for x in l)) for l in L],steepest=[round(float(sl[np.asarray(p)].max())) for p in(pa,pb,pc)],turn=round(abs((np.degrees(np.arctan2(*o['pilot']['xz'])-np.arctan2(*o['wreck']['xz']))+180)%360-180)))
    pw=np.hypot(*np.subtract(o['pilot']['xz'],o['wreck']['xz'])); r['through_fog']=dict(lamp_from_crash=round(1-fog(r['pilot']['far'],r['pilot']['up']+14),2),wreck_from_crash=round(1-fog(r['wreck']['far'],r['wreck']['up']),2),wreck_from_pilot=round(1-fog(pw,r['wreck']['up']),2),pilot_to_wreck_m=round(float(pw)))
    z,a=walk(L); r['pilot_arrive']=a; r['wreck_arrive']=st(z); arr=(z.t,z.w,z.hp,z.dead)
    n,_=walk(L,suit=False); r['no_suit']=st(n)
    r['windy']=st(walk(L,wind=2.)[0]); r['slow_windy']=st(walk(L,wind=2.,slow=1/.7)[0]); r['slow']=st(walk(L,slow=1/.7)[0])
    if arr[3] is None:
        h=z.stand(STAY,L[1][-1][0],9).go(home,9); r['home_same_day']=dict(st(h),total=round(sum(mins[1:])+mins[0]+2,1))
        b=None
        for t0 in np.arange(0,20,.25):
            y,_=walk(L,t=t0)
            if y.dead is None and y.t/60<=DUSK and y.w>0: b=t0
        r['latest_start_for_the_wreck']=None if b is None else ck(b)
        k=f's{s}'; hh=float(L[1][-1][0]); TA.ST[k]=(NS(t=arr[0],w=arr[1],hp=arr[2]),hh); N={}
        for nm,num,lit,plan in(('two then eight at 20:00',10,-99,(2,real(20))),('ten on arrival',10,-99,None),('ten at 20:00',10,real(20),None),('no wood',0,99,None)):
            for sh in('average','worst'):
                e=TA.S(k,num,lit,sh,plan); g=next(((w,p) for t,w,p in e['tr'] if t>=0),(e['w'],e['hp']))
                v=dict(dead=None if e['dead'] is None else TA.ck(e['dead']),health_low=round(e['lh']),warmth_19=round(g[0]),health_19=round(g[1]))
                if e['dead'] is None: v['home']=st(body('suit',1.2,1.,30.,e['w'],e['hp']).go(home,9))
                N[nm+', '+sh]=v
        r['night']=N
    else: r['fails']='dies on the way to the wreck'
    if 'open' in d:   # the most height he climbs by hand without a rest, and the minutes from the pilot when he never climbs
        def hand(p):
            m=b_=0.
            for a_,c_ in zip(p[:-1],p[1:]): b_=b_+abs(up.flat[c_]-up.flat[a_]) if max(sl[a_],sl[c_])>42 else 0.; m=max(m,b_)
            return round(float(m),1)
        r['climb_up']=[hand(p) for p in(pa,pb,pc)]
    if 'open' in d: r['ice_m']=[round(float((d['W'].flat[p]>0).sum()*d['cell'])) for p in(pa,pb,pc)]; r['open_m']=[int(d['open'].flat[p].sum()) for p in(pa,pb,pc)]; r['by_hand_m']=[round(float((sl[p]>42).sum()*d['cell'])) for p in(pa,pb,pc)]
    r['ways']=[W(pa),W(pb),W(pc)]; return r
if __name__=='__main__':
    O=[]
    for s in map(int,_t[3:]):
        r=one(s); O.append(r); print(json.dumps({k:v for k,v in r.items() if k!='ways'}),flush=True)
    json.dump(O,open(_t[2],'w'))
