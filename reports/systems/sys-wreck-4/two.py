# SYS-WRECK-4: made clothes keep out a little wind, the suit more. Searches the numbers. Run: python -B two.py
# Rule: a wind up to L at his place chills nothing. From L to L+w the chill grows evenly to the whole. ups = extra wind above the cliff (1 = today's 3.3% per 10 m only).
import os,sys; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-wreck-3'); sys.path.insert(0,O+'/..')
import cold as Q, cold_rules as C
from cold_rules import *
W=Q.W; S30=Q.S30; BEST={'1':'up','2':'up','3':'near'}
def keep(L,w):
    def f(a,v):
        if v<=L: return a
        return a+(C.chill(a,v)-a)*(1 if w<=0 else min(1,(v-L)/w))
    return f
def walk(s,slow,wind,made,suit,ups=1.,cs=9,to=None,got=True):      # crash -> top in made clothes -> 30 s for the suit -> wreck. got=False: walks past it
    q=W[s]; z=Q.R(slow,wind,made); top=q['climb'][-1][0]; z.go(q['low'],6).go(q['climb'],6)
    z.wind=wind*ups
    if got: z.stand(30,top,6); z.ch=suit
    z.go(q[to or BEST[s]],cs if got else 6); return z
CASES=Q.CASES
def test(Lm,Ls,w,ups=1.,to=None):
    m,u=keep(Lm,w),keep(Ls,w); r={}
    r['lives']=sum(walk(s,a,b,m,u,ups,to=to).dead is None for s in W for a,b in CASES)
    r['worst']=min(0 if (z:=walk(s,a,b,m,u,ups,to=to)).dead else z.lowh for s in W for a,b in CASES)
    r['nosuit']={s:(z:=walk(s,1,1.2,m,u,ups,got=False,to=to)) and (0 if z.dead else round(z.hp)) for s in W}
    r['nosuit30']={s:(z:=walk(s,S30,1.2,m,u,ups,got=False,to=to)) and (0 if z.dead else round(z.hp)) for s in W}
    r['at3']=sum(walk(s,1,3.,m,u,ups,to=to).dead is not None for s in W)
    r['home']={v:(z:=Q.R(1,v,m).stand(1200,0,6)) and (f'dead {z.dead:.0f}' if z.dead else f'w{z.w:.0f}') for v in(1.2,1.5,2.,3.)}
    return r
if __name__=='__main__':
    print('wind at the wreck on a 1.2 day',{s:round(1.2*(1+.0033*W[s][BEST[s]][-1][0]),2) for s in W})
    print('1 today', {s:str(walk(s,1,1.2,C.chill,C.chill,got=False)) for s in W})
    for w in(0,.5,1,1.5,2):
        for Lm in(1.3,1.5,1.7,2.0,2.4):
            for Ls in(2.5,3.0): print('w',w,'made',Lm,'suit',Ls,test(Lm,Ls,w))
