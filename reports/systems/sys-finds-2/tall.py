# The wind that grows with height (approved 24 Dec; the curve 0.05 m/s a metre above 20 m, at most 1.5, is Systems' proposal in SYS-COLD-GATE-1) in place of the 1.7 step. 10 pieces (approved). Run: python -B tall.py
from wood2 import *
import wood2
from types import SimpleNamespace as NS
CUR=lambda h:min(1.5,.05*max(0,h-20))
_t=Y.tick
def tick(z,h,c,dt,heat=0,cut=0): z.ex=CUR(h); _t(z,h,c,dt,heat,cut)
Y.tick=tick
ST.clear(); ST.update({k:arrive(k) for k in('1','2','3','3 today')})
def S(k,n,lit,sh='average',plan=None,tab=SH): wood2.G=CUR(ST[k][1]); return sim(k,n,lit,sh,plan,tab=tab)
def least(k,lit,sh,plan=False): return next((n for n in range(1,40) if (r:=S(k,n,lit,sh))['dead'] is None and r['lh']>=60),None)
def table(ks):
    for nm,L,pl in(('10 on arrival',-99,None),('10 at 19:00',0.,None),('10 at 20:00',real(20),None),('10 at 21:00',real(21),None),('10 at 22:00',real(22),None),('2 now, 8 at 20:00',-99,(2,real(20))),('2 now, 8 at 21:00',-99,(2,real(21)))):
        for tb,t in((SH,'bed'),(SPOT,'beside')):
            for sh in SH: print(f'  {nm:18}{t:7}{sh:8}',{k:show(S(k,10,L,sh,pl,tb)) for k in ks})
    print('  least on arrival (average, worst), 60 health',{k:[least(k,-99,sh) for sh in SH] for k in ks}); print('  8 on arrival',{k:[show(S(k,8,-99,sh)) for sh in SH] for k in ks}); print('  only the 2 loose ones',{k:[show(S(k,2,-99,sh)) for sh in SH] for k in ks})
if __name__=='__main__':
    OLD=dict(W); OB=dict(BEST)
    print('arrives',{k:(ck(NOON(z)),round(z.w),round(z.hp),h,'extra wind',round(CUR(h),2)) for k,(z,h) in ST.items()}); table(list(ST))
    def byday(ks):
        print('BY DAY on the bed, no fire: felt, warmth and health at 19:00 and 20:00, dead')
        for k in ks:
            z,h=ST[k]; r=S(k,0,99); g=lambda T:next(((round(w),round(p)) for t,w,p in r['tr'] if t>=T),None); print('  ',k,round(SUITF(DAY-.06*h,(1.2*(1+.0033*h)+CUR(h))*(1-.85*.89))+9,1),g(0),g(real(20)),ck(r['dead']))
    byday('123')
    print('WRECK HIGHER UP, where the new wind puts it (GUESS: he arrives 14:00, 80 warmth, 100 health)')
    ST.clear(); ST.update({f'{h} m':(NS(t=(20-5*100/60)*60,w=80.,hp=100.),h) for h in(80,95,110)}); print('arrives',{k:ck(NOON(z)) for k,(z,h) in ST.items()}); table(list(ST))
    byday(list(ST))
    J=__import__('json').load(open(O+'/../sys-wreck-5/ways15.json')); W.clear(); W.update(J); BEST.update({s:'up' for s in J}); ST.clear(); ST.update({s:(walkY(s,1,1.2,PR,True,0.),W[s]['up'][-1][0]) for s in W})
    print('THE 15 NEW WORLDS. wreck height, warmth on arrival',{s:(round(h),round(z.w),round(z.hp)) for s,(z,h) in ST.items()})
    for nm,n,L,pl in(('10 on arrival',10,-99,None),('10 at 20:00',10,real(20),None),('2 then 8 at 20:00',10,-99,(2,real(20))),('2 then 8 at 21:00',10,-99,(2,real(21)))):
        for tb,t in((SH,'bed'),(SPOT,'beside')): print(f'  {nm:18}{t:7}','dies average / worst',*[[s for s in W if S(s,n,L,sh,pl,tb)['dead']] for sh in SH],'lowest health of the living',round(min(r['lh'] for s in W for sh in SH if not (r:=S(s,n,L,sh,pl,tb))['dead'])))
    print('IF HE MISSES THE 4 OUTSIDE (the Lead\'s 2 loose, 4 under the bed, 4 outside): 2 now, 4 later')
    for nm,q in(('20:00',real(20)),('21:00',real(21))):
        for tb,t in((SH,'bed'),(SPOT,'beside')): print('  15 worlds, 4 at',nm,t,'dies average / worst',*[[s for s in W if S(s,6,-99,sh,(2,q),tb)['dead']] for sh in SH])
    W.clear(); W.update(OLD); BEST.update(OB); ST.clear(); ST.update({k:arrive(k) for k in '123'})
    for nm,q in(('20:00',real(20)),('21:00',real(21))):
        for tb,t in((SH,'bed'),(SPOT,'beside')): print('  4 at',nm,t,{k:[show(S(k,6,-99,sh,(2,q),tb)) for sh in SH] for k in ST})
