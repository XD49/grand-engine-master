# SYS-FINDS-2: 8, 10, 12 pieces, lit on arrival / 19:00 / 20:00, with the cliff wind 1.7 (SYS-WRECK-5) and Art's 1.3 m door (ART-WRECK-S2). Run: python -B wood2.py
import os,sys,math; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-wreck-5'); sys.path.insert(0,O+'/../sys-finds-1')
from grow import *
import wood as F
G=1.7; PR=(0,40); SUITF=keep(4.,1.); PIECE=F.PIECE
SH={'average':(.89,.89),'worst':(.68,.71)}; SPOT={'average':(.89,.87),'worst':(.68,.56)}       # wind stopped at the fire, on the bed; beside the fire
def arrive(k): s,to=(k[0],'up') if k=='3 today' else (k,None); z=walkY(s,1,1.2,PR,True,G,to=to); return z,W[s][to or BEST[s]][-1][0]
ST={k:arrive(k) for k in('1','2','3','3 today')}
real=F.real; NOON=lambda z:(z.t/60-20)     # real minutes, 0 = 19:00
def sim(k,n,lit,sh='average',plan=None,c=9,ch=SUITF,burnx=1.,tab=SH):
    # n pieces from `lit` on, fed one after another until they are gone. plan=(first,relight): that many now, the rest at relight
    z,h=ST[k]; sf,sb=tab[sh]; w,hp=z.w,z.hp; t=NOON(z); u=0.; left=n; low=w; lh=hp; out=None; em=0; tr=[]; first,rel=plan or (n,None); u=first*PIECE if lit<=t else 0; lt=lit; started=lit<=t; second=False
    while t<NIGHT:
        if not started and t>=lt: u=first*PIECE; started=True
        if rel is not None and not second and t>=rel: u+=(n-first)*PIECE; second=True
        a,v=(nair(t),nwind(t)) if t>=0 else (DAY,1.2); v=v*min(2,1+.0033*h)+G; vf=v*(1-.85*sf); vb=v*(1-.85*sb); q=0
        if u>0: q=1; u-=(1+.25*vf)*burnx; em=33; out=None
        elif em>0: q=.5; em-=1; out=out if out is not None else t
        x=ch(a-.06*h,vb)+c+q*F.RAW*math.exp(-.5*(vf+vb)/6.2); w,hp=step(w,hp,x,1)
        if x>=0 and w>=50: hp=min(100,hp+.67)
        low=min(low,w); lh=min(lh,hp); tr.append((t,w,hp)); t+=1/60
        if hp<=0: return dict(dead=t,out=out,w=0,hp=0,lh=0,tr=tr)
    return dict(dead=None,out=out,w=w,hp=hp,lh=lh,tr=tr)
def ck(t): return '-' if t is None else F.clock(t)
def show(r): return (f"DEAD {ck(r['dead'])}" if r['dead'] else f"lives, health {r['lh']:.0f}")+f" (fire out {ck(r['out'])})"
if __name__=='__main__':
    P=print; P('arrival: clock, warmth, health',{k:(ck(NOON(z)),round(z.w),round(z.hp),h) for k,(z,h) in ST.items()},'piece',round(PIECE),'s')
    for sh in SH:
        for nm,L in(('arrival',-99),('19:00',0.),('20:00',real(20))):
            for n in(8,10,12): P(f'  {sh:8}{nm:9}{n:3}',{k:show(sim(k,n,L,sh)) for k in ST})
    P('least pieces that keep 60 health or his arrival health (average, worst)')
    for nm,L in(('arrival',-99),('19:00',0.),('20:00',real(20))): P('  ',nm,{k:[next(n for n in range(1,30) if (r:=sim(k,n,L,sh))['dead'] is None and r['lh']>=min(60,ST[k][0].hp)) for sh in SH] for k in ST})
    P('two fires: 2 laid on arrival, the rest at 20:00; 21:00; 22:00')
    for n in(6,7,8,10):
        for a in(20,21,22): P('  ',n,a,{k:[show(sim(k,n,-99,sh,(2,real(a)))) for sh in SH] for k in ST})
    P('wood that burns half as fast (banked), 8 from arrival',{k:[show(sim(k,8,-99,sh,burnx=.6)) for sh in SH] for k in ST})
    P('inside T by day, no fire: felt degrees, minutes to full warmth, warmth and health at 19:00, at 20:00, dead')
    for k in ST:
        for sh in SH:
            z,h=ST[k]; v=(1.2*(1+.0033*h)+G)*(1-.85*SH[sh][1]); fe=SUITF(DAY-.06*h,v)+9; r=sim(k,0,99,sh); g=lambda T:next(((round(w),round(p)) for t,w,p in r['tr'] if t>=T),None); f=next((round(t-NOON(z),1) for t,w,p in r['tr'] if w>=99.5),None); vo=1.2*(1+.0033*h)+G; P('  ',k,sh,'inside',round(fe,1),'outside',round(SUITF(DAY-.06*h,vo)+9,1),'full after',f,'19:00',g(0),'20:00',g(real(20)),'dead',ck(r['dead']))
    P('beside the fire, not on the bed, 8 pieces two fires',{k:[show(sim(k,8,-99,sh,(2,real(20)),tab=SPOT)) for sh in SPOT] for k in ST})
    P('latest he can light 6 after 2 on arrival',{k:[next(a for a in(25,24.5,24,23.5,23,22.5,22,21.5,21,20.5,20) if (r:=sim(k,8,-99,sh,(2,real(a))))['dead'] is None and r['lh']>=60) for sh in SH] for k in ST})
