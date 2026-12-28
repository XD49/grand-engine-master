# Which clothes reach how high, and the first trip with a torn suit that is mended at the bench. Run: python -B sums.py > sums_out.txt
import os,sys,json; sys.dont_write_bytecode=True; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-cold-gate-1')
from curve import *; import curve; P=(.05,20,1.5)
K.update({'torn':(9,keep(2.,1.)),'cape25':(6,keep(2.5,1.)),'cape3':(6,keep(3.,1.))})
print('UP, one minute there, and back with warmth left. slope 1 in 10 / 4 / 2, calm (windy 2 m/s)')
for c in('coat','made','torn','suit','cape25','cape3'): print(f'{c:7}',*[f"{updown(c,1.2,*P,slope=s)} ({updown(c,2.,*P,slope=s)})" for s in(.1,.25,.5)],sep='  ')
print('MINUTES until his warmth is empty / until he is dead, standing there, calm day')
f=lambda r:'no limit' if r[0] is None else f"{r[0]:.1f}/{r[1]:.1f}"
for h in(0,20,30,40,50,60,75,80,90,100,110): print(f'{h:4} m',*[f'{c} {f(last(c,h,1.2,*P))}' for c in('coat','made','torn','suit')],sep='  ')
# the first trip on the 8 km land: minutes and heights at both ends from LD-TRIP-UP-1; between them I take an even slope (the Level Designer has the real ground)
W40=[r for r in json.load(open(O+'/../../level/ld-trip-up-1/trips.json'))['worlds'] if r.get('wreck') and r.get('walk_min')]
def leg(z,m,a,b,c,slow):
    n=int(m*60*slow)
    for i in range(n): z.tick(a+(b-a)*i/n,c,1)
def direct(r,cl,wind=1.2,slow=1.):
    a,b,_=r['walk_min']; p,w=r['pilot']['up'],r['wreck']['up']; z=mk(1,wind,*P); leg(z,a,0,p,6,slow); z.stand(60,p,6); z.ch=K[cl][1]; leg(z,b,p,w,K[cl][0],slow); return z
def home(r,wind=1.2,slow=1.,bench=1.):      # pilot, home with the torn suit, a minute at the bench by the fire, then to the wreck in the mended suit
    a,_,c=r['walk_min']; p,w=r['pilot']['up'],r['wreck']['up']; z=mk(1,wind,*P); leg(z,a,0,p,6,slow); z.stand(60,p,6); z.ch=K['torn'][1]; leg(z,a,p,0,9,slow); z.w=100.; z.t+=bench*60; z.low=100.; z.ch=K['suit'][1]; leg(z,c,0,w,9,slow); return z
st=lambda z:f"{'DEAD at' if z.dead else 'there at'} {(z.dead or z.t/60):.1f} min, warmth {z.w:.0f}, health {max(0,z.hp):.0f}"
if __name__=='__main__':
    print('MY EVEN SLOPE AGAINST THE LEVEL DESIGNER, suit, warmth at the wreck and minute (mine | theirs)',[(r['seed'],round(z.w),round(z.t/60,1),r['wreck_arrive']['warmth'],r['wreck_arrive']['minute']) for r in W40[:3] for z in[direct(r,'suit')]])
    for r in W40[:3]: print('seed',r['seed'],'\n  straight on, whole suit:',st(direct(r,'suit')),'\n  straight on, torn suit: ',st(direct(r,'torn')),'\n  straight on, made:      ',st(direct(r,'made')),'\n  home first, mended:     ',st(home(r)),'| windy',st(home(r,2.)),'| 30% slower',st(home(r,slow=1/.7)))
    for n,kw in(('calm',{}),('windy',dict(wind=2.)),('30% slower',dict(slow=1/.7))):
        d=[direct(r,'suit',**kw) for r in W40]; t=[direct(r,'torn',**kw) for r in W40]; h=[home(r,**kw) for r in W40]; al=lambda L:sum(z.dead is None for z in L); lt=lambda L:[r['seed'] for r,z in zip(W40,L) if z.t>1200]
        print(f'ALL {len(W40)} SEEDS, {n}: alive at the wreck whole/torn/home first',al(d),al(t),al(h),'| torn arrives with no warmth',sum(z.dead is None and z.w<=0 for z in t),'| after dusk (day counted on as day), straight on',lt(d),'home first',lt(h),'| extra minutes home first, lowest/middle/highest',[round(sorted((b.t-a.t)/60 for a,b in zip(d,h))[i],1) for i in(0,len(d)//2,-1)])
