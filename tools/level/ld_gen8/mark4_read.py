# python mark4_read.py <mark4.pkl> : how many of the worlds are thrown away, which limit does it, and what the generator could make
import pickle,sys,numpy as np
R=pickle.load(open(sys.argv[1],'rb')); SE=sorted({r[0] for r in R}); BY={s:[(i,e) for q,i,e in R if q==s and e and 'err' not in e] for s in SE}
# hid: metres of the 16 m mast hidden from the crash, where it stands. side: the stay along the cliff ends level with the foot or up to 3 m higher, never lower (it would hang in the air). steep: the ground 5 m around the foot, metres up a metre; 0.4 is Art's 22 degrees. rise: the ground 15 m behind may be so much higher (Art's files: from 0 m up to 9 m). place: 'cand' = a hand way fits on the land as it lies; 'shape' = the foot may be made level; 'any' = also where the wall is not straight
L0=dict(t=4.,hid=1.5,lamp=.9,rmin=250.,ice=True,side=(0.,3.),steep=.4,rise=(0.,9.),gate=250.,place='cand',storm=1500.,old=True,free=16.)
def fits(k,p): return not k['wet'] and k['bs']<=35 and k['run5'] and k['fs']<=20 and k['lv']<=2 if p=='cand' else not k['wet'] and k['bs']<=35 and k['run5'] and k['fs']<=30 and k['lv']<=6 if p=='shape' else not k['wet'] and k['bs']<=35 and k['fs']<=30 and k['lv']<=6
def sides(k,L):
    o=[]
    if True:   # the mast takes the place nearest to 10 m beside and 14 m behind that passes, one with a rise under 6 m first
        for S_,B_,j,mn,(a,b,m,_) in k.get('free',[]):
            if S_<=L['free'] and mn<=L['hid'] and (L['side'] is None or L['side'][0]<=a-m<=L['side'][1]) and _<=(L['steep'] or 9) and (L['rise'] is None or L['rise'][0]<=b-m<=L['rise'][1]): o.append((b-m>6,abs(S_-10)+abs(B_-14),max(0,b-m),j,S_,B_,mn,a-m,_))
        return [(h,j,S_,B_,mn,a,sl) for _,_,h,j,S_,B_,mn,a,sl in sorted(o)]
def ways(e,L): return [k for k in e['any'] if k['t']<=L['t'] and k['r']>=L['rmin'] and k['gate']>L['gate'] and fits(k,L['place']) and k.get('lamp',0)>=L['lamp']-1e-9 and (not L['ice'] or k['icep']==0) and sides(k,L)]
def old(e): return e.get('nsl',0)>0 and e.get('ncoal',0)>0 and e['trees']<=1.6 and len(e['gates'])>=3
def good(s,L): return {i:w for i,e in BY[s] if e['storm']>=L['storm'] and (not L['old'] or old(e)) for w in [ways(e,L)] if w}
def lost(**k): return [s for s in SE if not good(s,{**L0,**k})]
def run(b): return max(len(x) for x in ''.join('x' if s in b else '.' for s in SE).split('.'))
def best(s,L=L0):   # a place that needs no third mast file, then the shortest first walk to the hand way. The Watcher is no goal, so no way to it is counted (Lead, 24 Dec)
    P=good(s,L); return min(((w['t'],i,w) for i,v in P.items() for w in v),key=lambda q:(sides(q[2],L)[0][0]>6,)+q[:2]) if P else None
def show(n,**k): b=lost(**k); print(f'{n:52s} thrown {len(b):2d} of {len(SE)}, longest run {run(b)}: {b}'); return b
if __name__=='__main__':
    print('spots',len(R),'usable',sum(map(len,BY.values())),'errors',[e['err'] for *_,e in R if e and 'err' in e][:3])
    print('--- the rule now'); show('no ground limit for the mast',side=None,rise=None,steep=None)
    for fr in(10.,12.,16.,20.):
        for hi in(3,6,9): show(f'mast up to {fr:.0f} m beside, rise 0-{hi}',free=fr,rise=(0,hi))
    for sd in((0,1),(0,2),(-.5,3),(-2,3),(0,6)): show(f'side stay ends from {sd[0]} to {sd[1]} m higher',side=sd)
    for st in(.1,.2,.3,.36,.5,None): show(f'ground at the foot at most {st}',steep=st)
    [show(f'hidden at most {h} m',hid=h) for h in(0.,.8,1.,2.,3.)]; show('storm not looked at',storm=0)
    print('--- one limit taken away'); F=dict(four_minutes=dict(t=6.),sight=dict(hid=4.,lamp=0.),lamp=dict(lamp=0.),metres250=dict(rmin=0.),ice=dict(ice=False),stay=dict(side=None),rise=dict(rise=None),steep=dict(steep=None),gate250=dict(gate=0.),old=dict(old=False),shape=dict(place='shape'),anyfoot=dict(place='any'))
    b0=set(show('the rule')); 
    for n,k in F.items(): b=show('without '+n,**k); print('   saved',sorted(b0-set(b)))
    print('--- the first row of LD-MARK-3 (sight, 4 minutes, 250 m)'); I=dict(side=None,rise=None,steep=None,ice=False,storm=0.); b1=set(show('row 1',**I))
    for n,k in F.items():
        b=show('row 1 without '+n,**{**I,**k}); print('   saved',sorted(b1-set(b)))
    print('--- made by the generator'); show('way first, gates later',gate=0.); show('way first + foot made level',gate=0.,place='shape'); show('way first + any stretch of wall',gate=0.,place='any'); show('the same, foot of the mast free',gate=0.,place='any',side=None,rise=None,steep=None); show('the same, old rules made too',gate=0.,place='any',old=False); show('way first + level foot, old rules made too',gate=0.,place='shape',old=False)
    print('--- both: the ground for the mast made to fit, or the foot made level, or both'); show('mast ground made to fit',side=None,rise=None,steep=None); show('foot made level',place='shape'); show('both',side=None,rise=None,steep=None,place='shape')
    print('--- the place taken: seed, spot, passing spots, walk (min), straight (m), storm (m), mast beside, behind, side, hidden (m), rise at the back stay, side stay higher or lower, steepest at the foot (m a metre), crash x z')
    f=[0,0,0]
    for s in SE:
        b=best(s)
        if b: t,i,w=b; e=dict(BY[s])[i]; h,j,S_,B_,mn,a,sl=sides(w,L0)[0]; f[(h>3)+(h>6)]+=1; print(s,i,len(good(s,L0)),f"{t:.1f} {w['r']:.0f} {e['storm']:.0f} | {S_:.0f} {B_:.0f} {'LR'[j]} {mn:.1f} {h:.1f} {a:.1f} {sl:.2f}")
    print('mast files used: 0-3 m, 3-6 m, 6 m and more',f)
    print('sec a spot',np.mean([e['sec'] for v in BY.values() for _,e in v]))
