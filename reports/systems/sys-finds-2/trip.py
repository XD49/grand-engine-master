# The night in the small wreck on the 8 km land: arrival clock, warmth, health and height from LD-TRIP-UP-1 (trips.json), burnt in many ways. Run: python -B trip.py
import json; from tall import *; import tall
from types import SimpleNamespace as NS
WS={str(r['seed']):r for r in json.load(open(O+'/../../level/ld-trip-up-1/trips.json'))['worlds'] if 'night' in r}
ST.clear(); ST.update({s:(NS(t=r['wreck_arrive']['minute']*60,w=float(r['wreck_arrive']['warmth']),hp=float(r['wreck_arrive']['health'])),r['wreck']['up']) for s,r in WS.items()})
K3=('1','2','3')
if __name__=='__main__':
    print('seeds with a wreck he reaches',len(ST),'\narrives',{k:(ck(NOON(ST[k][0])),ST[k][0].w,ST[k][0].hp,ST[k][1]) for k in K3})
    print('SAME AS THE LEVEL DESIGNER? ten on arrival, usual/worst',{k:([show(S(k,10,-99,sh)) for sh in SH],[WS[k]['night']['ten on arrival, '+sh]['dead'] for sh in SH]) for k in K3})
    def row(nm,n,L,pl,tb=SH):
        a=[[S(k,n,L,sh,pl,tb) for sh in SH] for k in ST]; b=dict(zip(ST,a))
        print(f'{nm:30}',{k:[show(r) for r in b[k]] for k in K3},'| all seeds: dead usual/worst',*[sum(x[i]['dead'] is not None for x in a) for i in(0,1)],'under 60',*[sum(x[i]['dead'] is None and x[i]['lh']<60 for x in a) for i in(0,1)])
    print('TEN PIECES'); row('10 on arrival',10,-99,None)
    for c in(19,20,21,22): row(f'10 at {c}:00',10,real(c),None)
    for a in(1,2,3,4,5,6):
        for c in(19,20,21,22): row(f'{a} now, {10-a} at {c}:00',10,-99,(a,real(c)))
    row('10 on arrival, beside',10,-99,None,SPOT); row('2 now, 8 at 20:00, beside',10,-99,(2,real(20)),SPOT)
    print('OTHER NUMBERS, all on arrival')
    for n in range(8,19): row(f'{n} on arrival',n,-99,None)
    print('OTHER NUMBERS, 2 now and the rest at 20:00')
    for n in(6,7,8,9,10,12,14): row(f'2 now, {n-2} at 20:00',n,-99,(2,real(20)))
    print('HE MISSES THE 4 OUTSIDE')
    for c in(19,20,21,22): row(f'2 now, 4 at {c}:00',6,-99,(2,real(c)))
    print('least on arrival, 60 health, usual/worst',{k:[least(k,-99,sh) for sh in SH] for k in K3})
    print('THE LINE ON THE FIRE: all on arrival, 8 to 18 pieces, all seeds, both sides. fire lasts to 07:00 or not, he lives or not')
    c={}
    for k in ST:
        for sh in SH:
            for n in range(8,19): r=S(k,n,-99,sh); q=('lasts' if r['out'] is None else 'goes out','dead' if r['dead'] else 'lives'); c[q]=c.get(q,0)+1
    print(c)
