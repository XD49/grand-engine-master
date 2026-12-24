# SYS-LADDER-1: eight steps up, the cold side. The game's cold rules (cold_rules.py), my wind rule (SYS-WRECK-4, 5). Run: python -B ladder.py
# One tier: (ceiling m, degrees he wears, wind kept out m/s, extra open wind past its line m/s, metres over which it grows). The line of a tier = the ceiling of the tier before.
import os,sys,json; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/..')
from cold_rules import *
T=[(25,6,2,0,0),(50,9,4,1.7,40),(100,13,6.5,3.6,40),(175,17,9,5.7,80),(275,23,12,7.8,120),(400,30,14,10,150),(560,40,14,10,150),(765,52,14,10,150)]
UP=[(0,0),(25,2),(50,3),(100,7),(175,12),(275,21),(400,33),(560,40),(700,46),(765,49.5)]    # land_out.txt: middle of the 15 worlds, minutes to a height (the last one stretched)
def g(h): return min(2,1+.0033*h)
def wind(n,h,d,v):                        # d = metres walked past the line of tier n (0..7); below the line the extra of the tier before
    e0=T[n-1][3] if n else 0; e=T[n][3]; k=T[n][4]; return v*g(h)+e0+(e-e0)*(min(1,max(0,d/k)) if k else 1)
def feel(a,v,c,L): return a+(chill(a,v)-a)*min(1,max(0,v-L))+c
def rate(n): lo=T[n-1][0] if n else 0; f=lambda h:float(np.interp(h,*zip(*UP))); return (T[n][0]-lo)/((f(T[n][0])-f(lo))*60)   # metres up a second
def past(n,c,L,v,secs,slow=1.,air=DAY,back=None,w=100.,hp=100.):    # walks up from the line of tier n; back = turns round after so many seconds
    lo=T[n-1][0] if n else 0; r=rate(n)/slow; s=1.5/slow; t=0.; low=w; x=0.; hist=[]
    while t<secs:
        if back is not None and t>=back: x-=1.; 
        else: x+=1.
        if back is not None and x<=0: return dict(dead=None,w=w,hp=hp,low=low,t=t)
        h=min(T[n][0],lo+r*x); f=feel(air-.06*h,wind(n,h,s*x,v),c,L); w,hp=step(w,hp,f,1); low=min(low,w); t+=1; hist.append(f)
        if hp<=0: return dict(dead=t,h=h,w=0,hp=0,low=0,t=t,f=f)
    return dict(dead=None,w=w,hp=hp,low=low,t=t,h=h,f=f)
def last(n,c,L,v):
    b=0
    while b<1500 and past(n,c,L,v,9999,back=b+5)['dead'] is None: b+=5
    return b
def night(h,c,L,n,shelter=HULL,fire=0.):    # the night at a height. Behind walls the wind is cut first. fire = degrees of a fed fire
    w=hp=100.; low=100.; t=0.
    while t<NIGHT:
        v=(nwind(t)*g(h)+T[n][3])*(1-.85*shelter); w,hp=step(w,hp,feel(nair(t)-.06*h,v,c,L)+fire,1); low=min(low,w); t+=1/60
        if hp<=0: return f'dead {t:.1f}'
    return f'w{low:.0f} h{hp:.0f}'
if __name__=='__main__':
    print('metres up a minute',[round(rate(n)*60,1) for n in range(8)])
    for n in range(8):
        h,c,L,E,k=T[n]; lo=T[n-1][0] if n else 0; line=f'TIER {n+1} {lo}-{h} m wears +{c} keeps out {L}: air at the ceiling {DAY-.06*h:.1f}, wind calm/windy {1.2*g(h)+E:.1f}/{2*g(h)+E:.1f}, feels like bare {chill(DAY-.06*h,1.2*g(h)+E):.0f}/{chill(DAY-.06*h,2*g(h)+E):.0f}'
        r=[past(n,c,L,v,1800,s) for v in(1.2,2.) for s in(1,1/.7)]; line+=f' | new gear, 30 min: '+', '.join('DEAD %d'%q['dead'] if q['dead'] else 'w%d h%d'%(q['low'],q['hp']) for q in r)
        if n:
            _,co,Lo,_,_=T[n-1]
            for v in(1.2,2.): q=past(n,co,Lo,v,3600); line+=f"\n     old gear, wind {v}: "+(f"dead after {q['dead']:.0f} s at {q['h']:.0f} m (feels {q['f']:.0f}), last turn {last(n,co,Lo,v)} s" if q['dead'] else f"LIVES w{q['w']:.0f} h{q['hp']:.0f}")
            q=past(n,c,Lo,1.2,3600); line+=f"\n     right degrees but old wind limit: "+(f"dead {q['dead']:.0f}" if q['dead'] else 'lives'); q=past(n,co,L,1.2,3600); line+=f"; right wind limit but old degrees: "+(f"dead {q['dead']:.0f} at {q['h']:.0f} m" if q['dead'] else f"lives {q['low']:.0f}")
        line+=f"\n     nights at the ceiling: open {night(h,c,L,n,0)}, open+fire17 {night(h,c,L,n,0,17)}, walls {night(h,c,L,n)}, walls 70% {night(h,c,L,n,.7)}, walls+fire29 {night(h,c,L,n,HULL,29)}, 70%+fire20 {night(h,c,L,n,.7,20)}; the home night in the open {night(0,c,L,0,0)}"
        print(line)
    print('the pack goes out at the ceiling (clothes +13): seconds to live, warmth full',{n+1:round((100/K+100/K/HX)/-(DAY-.06*T[n][0]+13)) for n in range(3,8)},'last turn: no')
    print('20% faster in the old gear, calm day, reaches the next ceiling:',{n+1:(lambda q:'yes' if q['dead'] is None and q['h']>=T[n][0]-.5 else 'dead at %d m'%(q['h']))(past(n,T[n-1][1],T[n-1][2],1.2,(T[n][0]-T[n-1][0])/rate(n)/1.2+1,1/1.2)) for n in range(1,8)})
    f=lambda c,fire:max([h for h in range(0,800,25) if not (r:=night(h,c,14,5 if h>275 else 4,HULL,fire)).startswith('dead') and int(r.split()[0][1:])>=30] or [0])
    print('highest camp for a night behind walls with a fed fire, pack off: clothes +9',f(9,29),', +13',f(13,29),', +17',f(17,29),'; pack on +30, no fire',f(30,0))
    for c,L in((13,6.5),(23,12),(30,14),(52,14)): print('blizzard ring on low ground, wind 20 m/s, day',f'+{c}:',round(feel(DAY,20,c,L),1),'night',round(feel(-20.5,20,c,L),1))
    t=lambda s:s/60; a=json.load(open(O+'/land.json')); H=(25,50,100,175,275,400,560); u=[float(np.median([w['under'][str(h)] for w in a.values()])) for h in H]+[100]; print('share of the map in each tier',[round(y-x) for x,y in zip([0]+u,u)]); print('eight equal areas would end at',[round(float(np.interp(p,[31]+u,(0,)+H+(765,)))) for p in (37.5,50,62.5,75,87.5,100)],'(two of the eight lie below the crash)')
