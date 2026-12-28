# python mark3_read.py <mark3.pkl> <dump folder> : seeds thrown away by the mast rule, and what each limit costs
import pickle,sys,numpy as np
_=pickle.load(open(sys.argv[1],'rb')); R,TB=_['R'],_['base']; DATA=sys.argv[2]; SE=sorted({r[0] for r in R}); BY={s:[(i,e) for q,i,e in R if q==s and e and 'err' not in e] for s in SE}; N=816
L0=dict(t=4.,need=0.,lamp=.9,longer=4.,rmin=250.,all=45.,ice='path',cut=4.,side=2.,rise=3.,how='land',pair='any')
def mast(w,L):   # one of the two sides of the way takes the mast
    if L['cut'] is None: return True
    if L['how']=='one': return any(abs(a-m)<=L['side'] for a,b,m,_ in w['gr'])   # one cloth, one stay, along the edge
    if L['how']=='shelf': return any(abs(a)<=L['side'] and max(b,m)<=L['cut'] for a,b,m,_ in w['gr'])   # the mast stands level with the cliff's top; ground behind it is dug away, at most `cut` m
    return any(abs(a-m)<=L['side'] and -L['side']<=b-m<=L['rise'] for a,b,m,_ in w['gr'])   # the mast stands on the land as it lies; the ground at the two stays is at most `side` lower or higher than its foot, behind it up to `rise` higher
def dryt(w,L): return w['icep']==0 if L['ice']=='path' else w['icep']==0 and w['icel']==0 if L['ice']=='line' else w['dry']<=L['t'] if L['ice']=='round' else True
def ways(e,L): return [w for w in e['any'] if w['t']<=L['t'] and w['need']<=L['need'] and w['lamp']>=L['lamp']-1e-9 and w['all']<=min(L['all'],e['bygate']+L['longer']) and w['r']>=L['rmin'] and dryt(w,L) and mast(w,L)]
def old(e): return e.get('nsl',0)>0 and e.get('ncoal',0)>0 and e['trees']<=1.6 and len(e['gates'])>=3
def good(s,L):
    P={i:ways(e,L) for i,e in BY[s] if old(e) and e['storm']>=L.get('storm',0)}; P={i:w for i,w in P.items() if w}
    ij=lambda i,j:np.hypot(i//N-j//N,i%N-j%N)*9.8
    if L['pair']=='same': P={i:w for i,w in P.items() if any(i!=j and ij(i,j)<=29 and any(np.hypot(a['p'][0]-b['p'][0],a['p'][1]-b['p'][1])<=60 for a in w for b in P[j]) for j in P)}   # a second spot next to it that sees a mast at the same place
    elif L['pair']=='next': P={i:w for i,w in P.items() if any(i!=j and ij(i,j)<=29 for j in P)}
    elif L['pair']=='any' and not any(ij(i,j)>=19 for i in P for j in P): P={}
    return P
def lost(**k): return [s for s in SE if not good(s,{**L0,**k})]
def run(b): return max(len(x) for x in ''.join('x' if s in b else '.' for s in SE).split('.'))
def best(s,L=L0):   # the place the check takes: the shortest whole way to the Watcher, rounded to a minute, then the shortest first walk
    P=good(s,L); return min(((round(w['all']),w['t'],i,w) for i,v in P.items() for w in v),key=lambda q:q[:3]) if P else None
PICK=dict(pair=None,how='shelf',cut=6.)   # my pick: one spot is enough, and the generator cuts a level place for the mast, at most 6 m deep at its back
OFF=dict(ice=None,cut=None,pair=None)
if __name__=='__main__':
    E=[(s,i,e) for s,i,e in R if e and 'err' in e]; print('spots',len(R),'not usable',sum(e is None for *_,e in R),'errors',E[:3]); print('spots a seed',[len([1 for r in R if r[0]==s]) for s in SE])
    def show(n,**k): b=lost(**k); print(f'{n:44s} thrown {len(b):2d} of {len(SE)}, longest run {run(b)}: {b}')
    I={**OFF,'ice':'path'}; print('--- step by step'); show('LD-MARK-2 rule, no 45',**OFF,all=1e9); show('+ 45 minutes',**OFF); show('+ no ice on the walk',**I); show('+ mast ground, land as it lies',**{**I,'cut':4.}); show('+ two spots = the whole rule')
    print('--- each new one alone, on the rule with 45'); show('ice alone',**I); show('ice, straight line too',**{**OFF,'ice':'line'}); show('ice, may walk round it',**{**OFF,'ice':'round'}); show('mast, land as it lies',**{**OFF,'cut':4.}); show('mast, dug level with the top',**{**OFF,'cut':4.,'how':'shelf'}); [show('two spots '+k,**{**OFF,'pair':k}) for k in('any','next','same')]
    print('--- mast ground, with ice and two spots any')
    for n,k in [(f'land: rise {r}, side {s}',dict(rise=r,side=s)) for s in(1.,2.,3.) for r in(2.,3.,4.,6.)]+[(f'dug: {c}',dict(how='shelf',cut=c)) for c in(2.,3.,4.,5.,6.,8.)]+[('none',dict(cut=None))]: show(n,**k)
    print('--- the whole rule, one limit moved')
    for n,k in (('walk 3 min',dict(t=3.)),('3.5 min',dict(t=3.5)),('5 min',dict(t=5.)),('3 m hidden',dict(need=3.)),('lamp 100%',dict(lamp=1.)),('lamp 80%',dict(lamp=.8)),('all 35',dict(all=35.)),('all 40',dict(all=40.)),('all 50',dict(all=50.)),('longer 2',dict(longer=2.)),('longer 8',dict(longer=8.)),('200 m',dict(rmin=200.)),('300 m',dict(rmin=300.)),('ice line',dict(ice='line')),('ice none',dict(ice=None)),('ice round',dict(ice='round')),('two next',dict(pair='next')),('two same mast',dict(pair='same')),('one spot is enough',dict(pair=None))): show(n,**k)
    print('--- my pick'); show('pick',**PICK); show('pick, 8 m deep',**{**PICK,'cut':8.}); show('pick, 4 m deep',**{**PICK,'cut':4.}); show('pick, no limit on digging',pair=None,cut=None); show('one cloth, one stay, one spot',pair=None,how='one'); [show(f'pick, storm {k} m',**PICK,storm=k) for k in(1500,1750,2000)]
    print('--- the storm'); W={s:{int(v[0]):v for v in np.loadtxt(f'{DATA}/m_{s}.wide',ndmin=2)} for s in SE}
    def storm(k): return [s for s in SE if not [i for i in good(s,L0) if dict(BY[s])[i]['storm']>=k]]
    for k in(1500,1600,1700,1800,1900,2000): print('storm at least',k,'thrown',len(storm(k)),storm(k))
    print('--- the place taken')
    for s in SE:
        b=best(s)
        if b: _a,_t,i,w=b; e=dict(BY[s])[i]; print(s,i,f"{len(good(s,L0))} spots; walk {w['t']:.1f}, whole {w['all']:.1f}, gate {e['bygate']:.1f}, r {w['r']:.0f}, storm {e['storm']:.0f}, land2 {e['land2']:.2f}, mountain {e['mountain']:.0f}, watcher {e['watcher']:.0f}, sleeper {e['sleeper']:.1f}, coal {e['coal']:.1f}, mast {[[round(x,1) for x in g] for g in w['gr']]}")
    t={s:sum(e.get('sec',0) for i,e in BY[s]) for s in SE}; print('seconds one core: land',{k:round(v) for k,v in TB.items()},'spots',{k:round(v) for k,v in t.items()},'mean',np.mean(list(t.values())))
    a=np.array([(e['storm'],e['land2']) for v in BY.values() for i,e in v]); [print('storm',lo,hi,'land within 2 km',a[(a[:,0]>=lo)&(a[:,0]<hi),1].mean(),len(a[(a[:,0]>=lo)&(a[:,0]<hi)])) for lo,hi in((1500,1700),(1700,1900),(1900,2100),(2100,2600))]
    print('--- LD-MARK-4 asks: which limit throws away the first row'); B={**OFF,'all':1e9}; b=set(lost(**B)); show('first row',**B)
    for n,k in (('without 4 minutes on foot',dict(t=99.)),('without sight of mast and lamp',dict(need=99.,lamp=0.)),('without 250 m',dict(rmin=0.)),('without 4 min longer to the Watcher',dict(longer=1e9))): show(n,**{**B,**k}); print('   saved',sorted(b-set(lost(**{**B,**k}))))
