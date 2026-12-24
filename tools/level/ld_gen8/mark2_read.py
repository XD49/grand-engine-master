# python mark2_read.py <mark2.pkl> <dump folder> : counts for LD-MARK-2
import pickle,sys,os,numpy as np
R=pickle.load(open(sys.argv[1],'rb')); DATA=sys.argv[2]; SE=sorted({r[0] for r in R}); W={}; G={}; C={}
for s in SE:
    a=np.loadtxt(f'{DATA}/m_{s}.wide',ndmin=2); W[s]={int(v[0]):v for v in a}; G[s]={int(l.split()[0]) for l in open(f'{DATA}/m_{s}.cand')}; d=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb'))[0]; C[s]=int(d['i0'])
L0=dict(t=4.,need=0.,lamp=.9,longer=4.,rmin=250.)
def way(e,L,k='any',):   # the best way that passes
    w=[w for w in e[k] if w[0]<=L['t'] and w[1]<=L['need'] and w[2]>=L['lamp']-1e-9 and w[4]<=L['longer'] and w[5]>=L['rmin'] and e.get('bygate',0)+w[4]<=L.get('all',1e9)]; return min(w,key=lambda w:w[0]) if w else None
def old(e,sl=7.,coal=1e9): return e.get('nsl',0)>0 and e['sleeper']<=sl and e.get('ncoal',0)>0 and e['trees']<=1.6 and len(e['gates'])>=3
def water(s,i): v=W[s].get(i); return v is not None and (v[4]<=300 or v[5]<=150)
def zone(s,i,z):   # which spots count
    v=W[s].get(i)
    if z=='today': return i in G[s]
    if v is None: return i in G[s]
    if z=='near': return i in G[s] or (v[3]>=1500 and 2700<=v[2]<=3700)
    return True
def count(z,L=L0,k='any',o=True,gates=True): return [sum(1 for s,i,e in R if s==q and e and 'err' not in e and zone(s,i,z) and way(e,L,k) and (not o or old(e))) for q in SE]
def show(n,v): print(f'{n:46s}',' '.join(f'{x:4d}' for x in v),'| none on',sum(x==0 for x in v),'| of 1-6:',sum(x==0 for x in v[:6]))
if __name__=='__main__':
    print('spots',len(R),'none',sum(e is None for *_,e in R),'err',[(s,i,e) for s,i,e in R if e and 'err' in e][:4]); print(' '*46,' '.join(f'{s:4d}' for s in SE))
    for z in('today','near','all'): show('spots '+z,[sum(1 for s,i,e in R if s==q and zone(s,i,z)) for q in SE])
    for z in('today','near','all'):
        for k in('ways','any'):
            for o in(False,True): show(f'{z} {k} old rules {o}',count(z,k=k,o=o))
    print('--- sensitivity'); 
    for z in('today','near','all'):
        for n,L in(('4 min -> 3',dict(t=3.)),('4 -> 5',dict(t=5.)),('4 -> 6',dict(t=6.)),('whole mast -> 1 m hidden',dict(need=1.)),('3 m hidden',dict(need=3.)),('lamp 100%',dict(lamp=1.)),('lamp 80%',dict(lamp=.8)),('lamp 70%',dict(lamp=.7)),('longer 2',dict(longer=2.)),('longer 6',dict(longer=6.)),('longer 8',dict(longer=8.)),('longer 0',dict(longer=0.)),('not nearer than 200',dict(rmin=200.)),('300',dict(rmin=300.)),('at most 45 min to the Watcher',dict(all=45.)),('at most 40',dict(all=40.)),('at most 35',dict(all=35.))): show(z+' '+n,count(z,{**L0,**L}))
    print('--- crash today')
    for s,i,e in R:
        if i==C[s]:
            w=way(e,L0); b=min((w for w in e['ways']+e['any']),key=lambda w:w[0],default=None); print(s,i,'passes' if w and old(e) else 'FAILS',w and [round(float(v),2) for v in w[:6]],'nearest',b and [round(float(v),2) for v in b[:6]],{k:(round(float(e[k]),1) if np.isscalar(e[k]) else [round(v,1) for v in e[k]]) for k in('sleeper','coal','sledge','trees','gates','storm','mountain','watcher','bygate')},'old',old(e))
