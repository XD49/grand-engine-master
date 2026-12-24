# The pick: made 2, suit 4, 1.5 m/s more above the cliff, and the nights. Run: python -B nights.py
import math; from gust import *
sys.path.insert(0,O+'/../sys-finds-1'); import wood as F
MADE,SUIT,RAMP,G=2.,4.,1.,1.5; LO,HI=12.,25.
def extra(h): return G*min(1,max(0,(h-LO)/(HI-LO)))          # only for htrip and the nights; every wreck stands above 25 m
class H(Q.R):
    def tick(z,h,c,dt,heat=0,cut=0):
        b=z.wind; z.wind=b+extra(h)/min(2,1+.0033*h)*1.; 
        try: super().tick(h,c,dt,heat,cut)
        finally: z.wind=b
def trip(s,slow,wind,got=True,to=None,G=G): return walkg(s,slow,wind,MADE,SUIT,RAMP,G,got=got,to=to)      # the extra wind starts at the cliff line
def home(s,slow,wind):
    q=W[s]; z=Q.R(slow,wind+G,keep(SUIT,RAMP)).go(q[BEST[s]][::-1],9); z.wind=wind; return z.go(q['climb'][::-1],9).go(q['low'][::-1],9)
def htrip(s,slow,wind):                                     # the same by height alone: does not work, seed 2's low way climbs to 26 m
    q=W[s]; z=H(slow,wind,keep(MADE,RAMP)).go(q['low'],6).go(q['climb'],6).stand(30,q['climb'][-1][0],6); z.ch=keep(SUIT,RAMP); return z.go(q[BEST[s]],9)
def turn(s,sec):                                            # without the suit: this many seconds past the top, then back to the top. Health there
    q=W[s]; z=Q.R(1,1.2,keep(MADE,RAMP)).go(q['low'],6).go(q['climb'],6); z.wind=1.2+G
    way=[];left=sec
    for h,t in q[BEST[s]]: way.append((h,min(t,left))); left-=t; 
    way=[p for p in way if p[1]>0]; return z.go(way,6).go(way[::-1],6)
def night(h,sf,sb,c,ch,fire=True,g=True,w=100.):               # as in SYS-FINDS-1, with the extra wind
    hp=100.;low=w;t=0.;x0=99
    while t<NIGHT:
        v=nwind(t)*min(2,1+.0033*h)+(extra(h) if g else 0); wf=v*(1-.85*sf); wb=v*(1-.85*sb)
        x=ch(nair(t)-.06*h,wb)+c+(F.RAW*math.exp(-.5*(wf+wb)/6.2) if fire else 0); w,hp=step(w,hp,x,1); x0=min(x0,x)
        if x>=0 and w>=50: hp=min(100,hp+.67)
        low=min(low,w); t+=1/60
        if hp<=0: return f'dead {t:.1f}'
    return f'w{low:.0f} h{hp:.0f} coldest {x0:+.1f}'
def pieces(h,sf,g=True):
    s=0;t=F.real(20)
    while t<F.real(29.5): s+=1+.25*(nwind(t)*min(2,1+.0033*h)+(extra(h) if g else 0))*(1-.85*sf); t+=1/60
    return round(s/F.PIECE,1)
if __name__=='__main__':
    P=print; P('lowest and highest place above the top',{s:(min(p[0] for p in W[s][BEST[s]]),max(p[0] for p in W[s][BEST[s]]),'the low way at most',max(p[0] for p in W[s]['low'])) for s in W})
    a={(s,x,v):trip(s,x,v) for s in W for x,v in CASES}; P('36 walks: lives',sum(z.dead is None for z in a.values()),'lowest health',round(min(hp(z) for z in a.values())),'lowest warmth',round(min(z.low for z in a.values())))
    P('at 1.2',{s:str(trip(s,1,1.2)) for s in W},'| 2.5',{s:str(trip(s,1,2.5)) for s in W},'| 3',{s:str(trip(s,1,3.)) for s in W})
    P('without the suit at 1.2',{s:(str(trip(s,1,1.2,got=False)),'15% faster',str(trip(s,1/1.15,1.2,got=False)),'seconds past the top',round((trip(s,1,1.2,got=False).dead or 0)*60-sum(q[1] for n in('low','climb') for q in W[s][n]))) for s in W})
    P('seed 3, the wreck where it stands today, in the suit',str(trip('3',1,1.2,to='up')),str(trip('3',S30,2.,to='up')))
    P('by height alone: lives',sum(htrip(s,x,v).dead is None for s in W for x,v in CASES)); P('without the suit, turn back after 30, 60, 90 s',{s:[str(turn(s,n)) for n in(30,60,90)] for s in W})
    P('Lead: 1.5 and 2.5, no extra wind',test(1.5,2.5,1.)); P('home next day',{s:(str(home(s,1,1.2)),str(home(s,S30,2.))) for s in W})
    P('20 min at the crash in made clothes',{v:str(Q.R(1,v,keep(MADE,RAMP)).stand(1200,0,6)) for v in(1.2,1.5,2.,2.25,2.5,3.)})
    P('NIGHT at the crash (hull 0.96 fire, 0.91 body)'); none=C.chill
    for n,c,ch in(('bare',0,none),('coat +3',3,none),('made +6 today',6,none),('made +6 new',6,keep(MADE,RAMP)),('suit +9 today',9,none),('suit +9 new',9,keep(SUIT,RAMP))):
        P(f'  {n:15} hull and fire {night(0,.96,.91,c,ch):28} hull only {night(0,.96,.91,c,ch,False):12} fire only {night(0,0,0,c,ch)}')
    P('NIGHT in the small wreck T'); 
    for s in W:
        h=W[s][BEST[s]][-1][0]
        for n,ch,g in(('today',none,False),('new',keep(SUIT,RAMP),True)):
            P(f'  seed {s} {n:6} average {night(h,.92,.89,9,ch,g=g):26} worst {night(h,.75,.71,9,ch,g=g):26} no fire {night(h,.92,.89,9,ch,False,g):10} fire only {night(h,0,0,9,ch,g=g):10} wood {pieces(h,.92,g)} / {pieces(h,.75,g)}')
        P(f'         made +6 new, average {night(h,.92,.89,6,keep(MADE,RAMP))} worst {night(h,.75,.71,6,keep(MADE,RAMP))}')
    P('the Watcher much later: degrees needed, camp to 300 m and back, suit rule, today / new',{s:(next((c for c in range(6,40) if (z:=Q.R(1,1.2,C.chill).go(W[s]['last'],c).go(W[s]['last'][::-1],c)).dead is None and z.lowh>=99),None),next((c for c in range(6,40) if (z:=H(1,1.2,keep(SUIT,RAMP)).go(W[s]['last'],c).go(W[s]['last'][::-1],c)).dead is None and z.lowh>=99),None)) for s in W})
