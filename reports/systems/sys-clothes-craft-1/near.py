# The same trips with the wreck where LD-WRECK-SEEN-1 wants it: soonest from the pilot. Run: python -B near.py > near_out.txt
from sums import *
N=[dict(seed=w['seed'],walk_min=w['new_trip']['walk_min'],pilot=w['pilot'],wreck=w['soonest_from_pilot'],warm=w['new_trip']['wreck_arrive']) for w in json.load(open(O+'/../../level/ld-wreck-seen-1/wreck_places.json'))['worlds'] if w.get('new_trip') and w['new_trip'].get('walk_min') and w.get('soonest_from_pilot')]
for name,L in(('OLD PLACE (LD-TRIP-UP-1)',W40),('NEAR THE PILOT (LD-WRECK-SEEN-1)',N)):
    print('==',name,len(L),'seeds')
    if L is N: print('  my even slope against LD, straight on, whole suit: (seed, mine, LD)',[(r['seed'],round(direct(r,'suit').w),r['warm']['warmth']) for r in N[:3]])
    for r in L[:3]: print('  seed',r['seed'],'wreck',r['wreck']['up'],'m | home first',st(home(r)),'| windy',st(home(r,2.)),'| 30% slower',st(home(r,slow=1/.7)),'| straight on, torn',st(direct(r,'torn')))
    for n,kw in(('calm',{}),('windy',dict(wind=2.)),('10% slower',dict(slow=1/.9)),('20% slower',dict(slow=1/.8)),('30% slower',dict(slow=1/.7))):
        h=[home(r,**kw) for r in L]; t=[direct(r,'torn',**kw) for r in L]; d=[direct(r,'suit',**kw) for r in L]; e=sorted((b.t-a.t)/60 for a,b in zip(d,h) if not a.dead and not b.dead)
        print(f'  {n}: home first dies on',[r['seed'] for r,z in zip(L,h) if z.dead],'| there after dark, or dead',sum(z.t>1200 or z.dead is not None for z in h),'| after dark',[r['seed'] for r,z in zip(L,h) if z.t>1200 and not z.dead],'| torn straight on alive',sum(not z.dead for z in t),'| extra min',[round(e[i],1) for i in(0,len(e)//2,-1)])
print('== THE NEXT MORNING: home to the wreck in the mended suit, 3 minutes there with no fire, and home')
def morning(r,wind=1.2,slow=1.):
    c=r['walk_min'][2]; w=r['wreck']['up']; z=mk(1,wind,*P); z.w=100.; z.ch=K['suit'][1]; leg(z,c,0,w,9,slow); there=(z.t/60,z.w,z.dead); z.stand(180,w,9); leg(z,c,w,0,9,slow); return z,there
for name,L in(('old place',W40),('near the pilot',N)):
    c=sorted(r['walk_min'][2] for r in L); print(' ',name,'one way min, lowest/middle/highest',c[0],c[len(c)//2],c[-1])
    for n,kw in(('calm',{}),('windy',dict(wind=2.)),('30% slower',dict(slow=1/.7)),('windy and 30% slower',dict(wind=2.,slow=1/.7))):
        q=[morning(r,**kw) for r in L]; print(f'    {n}: dies on the way up',sum(t[2] is not None for z,t in q),'| dies on the way home',sum(z.dead is not None and t[2] is None for z,t in q),'| minutes in all, seeds 1-3',[round(z.t/60,1) for z,t in q[:3]],'| home before dark and alive',sum(z.dead is None and z.t<=1200 for z,t in q),'| seeds 1-3 warmth there',[round(t[1]) for z,t in q[:3]])
