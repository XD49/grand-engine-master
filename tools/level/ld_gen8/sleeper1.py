# LD-SLEEPER-1: where the first sleeper stands, about 400 m from the crash, on the worlds of LD-MARK-4 (crash places of LD-ABOVE-2 version 2).
# TODAY=1: the crash place the generator gives today, not the one of LD-ABOVE-2 (then the mast in the output means nothing)
# LDGEN2_DATA=<dump folder> python sleeper1.py <mark4b.pkl> <outdir> <seeds...>
import sys; _y=sys.argv; sys.argv=[_y[0],_y[1],'x']
from above3 import *
sys.argv=_y; REP='D:/Game Dev/Dopamine Factory/reports/level/'
import os; RULE=dict(near=340.,far=460.,walk=7.,flat=6.,off=.6,bank=20.,bankm=25.,water=60.,cliff=60.,ways=2,trees=4.); RULE.update(json.loads(os.environ.get('RULE','{}')))   # metres and degrees. bank: nothing steeper within bankm of the place, all round. water, cliff: the machines start 40-55 m out (SwarmSleeper.spawnM), so neither lies in that ring
def rays(d,x,z,n=36,R=55.,st=2.5):   # from the place outwards: the steepest stretch of each ray, up to 25 m and up to R; and whether a machine can walk in along it
    r=np.arange(0,R+.1,st); a=np.arange(n)*2*np.pi/n; px=x+np.sin(a)[:,None]*r; pz=z+np.cos(a)[:,None]*r; dd=dict(d); dd['R_']=d['H']; h=hat(dd,px.ravel(),pz.ravel(),'R_').reshape(n,-1); s=np.degrees(np.arctan(np.abs(np.diff(h,axis=1))/st)); c=d['cell']; i,j=(pz/c).astype(int),(px/c).astype(int)
    free=((d['W'][i,j]<=0)&d['home'][i,j]).all(1)&(s.max(1)<=35); return s,free,h[:,0].mean()
def sides(free):   # separate directions: 12 sides of 30 degrees, a side is open when all three of its rays are
    o=free.reshape(12,3).all(1); return int(o.sum()),o
def search(q,**k):
    L={**RULE,**k}; d=q['d']; c=d['cell']; X,Z,D=d['X'],d['Z'],d['D']; sl,off,_=q['pl']; T0=q['T0']; m=int(np.ceil(L['bankm']/c)); y,x=np.mgrid[-m:m+1,-m:m+1]; disc=np.hypot(x,y)*c<=L['bankm']; bank=maximum_filter(d['sl'],footprint=disc); q['bank']=bank; q['cd']=edt(d['home'])*c
    grow=((d['sl']<=30)&(d['W']<=0)&d['land']).astype(float); r=int(100/c); y,x=np.mgrid[-r:r+1,-r:r+1]; K=(np.hypot(x,y)*c<=100).astype(float); from scipy.signal import fftconvolve; q['trees']=fftconvolve(grow,K,'same')*c*c/1600*.35   # expected standing dead trees within 100 m: one chance of 35% per 40 m cell, on ground up to 30 degrees (TerrainTrees)
    t=dict(distance=(D>=L['near'])&(D<=L['far']),walk=d['home']&(T0<=L['walk']),flat=(sl<=L['flat'])&(off<=L['off']),bank=bank<=L['bank'],water=q['dw']>L['water'],cliff=q['cd']>L['cliff'],trees=q['trees']>=L['trees'],seen=q['vis']); return t,np.flatnonzero(np.logical_and.reduce(list(t.values())))
def one(s,i,w):
    q=load('m',s,i,w); q['pl']=slopes(q); d=q['d']; X,Z=d['X'],d['Z']; t,ix=search(q); r=dict(seed=s,crash_spot=int(i),crash=[float(v) for v in d['start']],left={n:0 for n in t}); base=np.ones(X.shape,bool)
    for n,v in t.items(): base&=v; r['left'][n]=spots(np.flatnonzero(base)[::1][:4000],X,Z)
    r['alone']={}
    for n in t: b=np.logical_and.reduce([v for m_,v in t.items() if m_!=n]); r['alone'][n]=int(b.sum())
    C=[]; good=[]; hd=edt(~(d['land']&~q['vis']))*d['cell']   # good: his way there is dry and never steeper than 20 degrees
    for k in ix:
        s_,fr,_=rays(d,X.flat[k],Z.flat[k]); n,o=sides(fr)
        if n<RULE['ways']: continue
        p=np.asarray(path(q['pr'],k)); ic=float((d['W'].flat[p]>0).sum()*d['cell']); st=float(d['sl'].flat[p].max()); good+=[int(k)]*(ic==0 and st<=20); C.append((abs(d['D'].flat[k]-400)/40+q['bank'].flat[k]/8+(12-n)*.25+ic/30+max(0,st-15)/5+max(0,45-hd.flat[k])/45,int(k),n,o))
    r['cells']=len(C); r['easy_places']=spots(good,X,Z); r['places']=spots([k for _,k,*_ in sorted(C)],X,Z)
    if C:
        _,k,n,o=min(C,key=lambda a:a[0]); s_,fr,_=rays(d,X.flat[k],Z.flat[k]); p=np.asarray(path(q['pr'],k)); hid=d['land']&~q['vis']; g=np.hypot(X-X.flat[k],Z-Z.flat[k]); h=int(np.where(hid,g,1e9).argmin()); L=float(np.hypot(np.diff(X.flat[p]),np.diff(Z.flat[p])).sum()); out=p[::-1]; far=np.flatnonzero(np.hypot(X.flat[out]-X.flat[k],Z.flat[out]-Z.flat[k])<=150); P=lambda a:[round(float(X.flat[a]-d['start'][0]),1),round(float(Z.flat[a]-d['start'][1]),1)]
        home=np.degrees(np.arctan2(d['start'][0]-X.flat[k],d['start'][1]-Z.flat[k]))%360; e2=q['eye'][0]
        r.update(xz=P(k),k=k,straight=round(float(d['D'].flat[k])),walk_m=round(L),walk_min=round(float(q['T0'].flat[k]),1),slope=round(float(q['pl'][0].flat[k]),1),rough=round(float(q['pl'][1].flat[k]),2),steepest25=round(float(q['bank'].flat[k]),1),rays25=[round(float(v),1) for v in s_[:,:10].max(1)],rays55=[round(float(v),1) for v in s_.max(1)],sides_open=n,sides=[bool(v) for v in o],steepest_home150=round(float(d['sl'].flat[out[far]].max()),1),steepest_way=round(float(d['sl'].flat[p].max()),1),ice_way=round(float((d['W'].flat[p]>0).sum()*d['cell'])),home_bearing=round(float(home)),trees100=round(float(q['trees'].flat[k]),1),hidden_m=round(float(g.flat[h])),hidden_xz=P(h),watcher_m=round(float(np.hypot(X.flat[k]-e2[0],Z.flat[k]-e2[1]))),watcher_bearing=round(float(np.degrees(np.arctan2(e2[0]-X.flat[k],e2[1]-Z.flat[k]))%360)),water_m=round(float(q['dw'].flat[k])),cliff_m=round(float(q['cd'].flat[k])),mast_m=round(float(np.hypot(*(np.array(w['p'])-q['xy'](k))))),height=round(float(d['H'].flat[k]-d['h0']),1),way=[P(a) for a in p],seen_way=round(float(q['vis'].flat[p].mean()),2))
    q['r']=r; return q
if __name__=='__main__':
    P={p['seed']:p for p in json.load(open(REP+'ld-above-2/places.json'))}; O=[]
    for s in map(int,_y[3:]):
        g=MR.good(s,MR.L0); i=P[s]['crash_spot'] if s in P else MR.best(s)[1]; w=min(g[i],key=lambda k:k['t']); i=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb'))[0]['i0'] if 'TODAY' in os.environ else i; q=one(s,i,w); r=q['r']; O.append(r); print('== seed',s,json.dumps({k:v for k,v in r.items() if k not in('way','rays25','rays55')}),flush=True)
        pickle.dump({**{k:q[k] for k in('vis','bank','pl','trees','eye','r')},'d':{k:v for k,v in q['d'].items() if k in('N','cell','start','H','W','sl','X','Z','D','h0','up','home','land','pock','ice')},'mast':w['p']},open(f'{_y[2]}/sl_{s}.pkl','wb'))
    json.dump(O,open(f'{_y[2]}/sl_{_y[3]}.json','w'))
