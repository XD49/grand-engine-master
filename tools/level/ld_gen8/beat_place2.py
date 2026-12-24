# LD-BEAT-PLACE-2: the placeholders again, for 65 % in sight all round with the game's 70 degree camera, Art's real sizes, and no help from the glow.
# python beat_place2.py place <folder with liveN_0.bin and logN.txt> <out.json> <seed>    then    draw <folder> <beat_places.json> <outdir>
# Chosen on one set of walks, reported on another set that was not used to choose.
import sys,json,numpy as np
import beat4 as B
from beat4 import *
B.art(); GLOW={k for k in IDS if KIND[k][3]}; R=B.R
def crash_walks(L,s,key,n):   # n walks of 600 m from the crash
    O=[]
    for b in np.random.default_rng([s,key]).uniform(0,360,n*8):
        w=path(L,0,0,b,600); O+=[w] if w else []
        if len(O)==n: break
    return O
def far_walks(L,s,key,n): return long_lines(L,s+1000*key,n)   # 1 km, anywhere
def T_(P,K,glow=0): return [(p[0],p[1],KIND[k][2],int(glow and k in GLOW)) for p,k in zip(P,K)]
def meas(L,W,T):
    X=np.concatenate([w['x'] for w in W]); Z=np.concatenate([w['z'] for w in W]); V=sight(L,X,Z,T); return look(L,W,T,180.,V),look(L,W,T,90.,V)
def drop(L,p,r=3.6): a=np.radians(np.arange(0,360,15)); return float(L.at(*p)-min(L.at(p[0]+np.sin(a)*q,p[1]+np.cos(a)*q).min() for q in(r/2,r)))   # how far the ground falls under a thing 7 m wide
if __name__=='__main__' and sys.argv[1]=='place':
    F,out,s=sys.argv[2],sys.argv[3],int(sys.argv[4]); old={w['seed']:w for w in json.load(open('reports/level/ld-crash-place-1/crash_places_game_40.json'))['worlds']}[s]; t=[list(map(float,l.split())) for l in open('reports/level/ld-sleeper-game-2/first_sleepers_game_40.txt') if l.startswith(f'{s} ')][0]
    L=Land(f'{F}/live{s}_0.bin',2*R); c=old['crash_scene_xz']; keep=[(0,0,80.)]+[(t[3+6*i],t[4+6*i],70.) for i in range((len(t)-3)//6)]+[(c[0]-8,c[1]+130,80.)]+[(p['scene_xz'][0]-8,p['scene_xz'][1]+130,70.) for p in old['proof_places']]
    e_=[60-spawn(f'{F}/log{s}.txt')[0]-8,60-spawn(f'{F}/log{s}.txt')[1]+130]; W=crash_walks(L,s,1,60); M=far_walks(L,s,1,60); C=[]
    def lay(cell,v,q):   # q: the share kept within 650 m of the crash. Land farther out can be steep and hold few things, so the near part must not be as full
        P=scatter(L,(s,45,v),cell,.8,keep,west=e_[0],south=e_[1]); u=np.random.default_rng([s,46,v,cell]).random(len(P)); P=[p for p,x in zip(P,u) if np.hypot(*p)>650 or x<q]; return P,deal(P,(s,45,v))
    for cell in range(65,121,5):
        for v in range(6):
            for q in(1.,.8,.6,.45):
                T=T_(*lay(cell,v,q)); a,b=[total(look(L,w,T))['share'] for w in(W,M)]; C.append(dict(cell=cell,v=v,q=q,n=len(T),crash=a,far=b))
    err=lambda x:max(abs(x['crash']-.65),abs(x['far']-.65)); C=sorted(C,key=err)[:24]; W=crash_walks(L,s,3,240); M=far_walks(L,s,3,240)   # the best 24 again, on many other walks
    for x in C: T=T_(*lay(x['cell'],x['v'],x['q'])); a,b=[total(look(L,w,T)) for w in(W,M)]; x.update(crash=a['share'],far=b['share'],empty=max(a['empty_longest'],b['empty_longest']))
    m=min(map(err,C)); G=[x for x in C if err(x)<=max(m,.035)]; n_,e0=min(x['n'] for x in G),min(x['empty'] for x in G); b=min(G,key=lambda x:x['n']/n_+x['empty']/e0)   # near 65 %: few things and short empty stretches
    print(len(G),'near enough'); print('best',m,b); [print(x) for x in sorted(C,key=err)[:5]]
    P,K=lay(b['cell'],b['v'],b['q']); T=T_(P,K); W=crash_walks(L,s,2,200); M=far_walks(L,s,2,200); r={}
    for nm,w in(('crash_600m',W),('anywhere_1km',M)):
        a,f=meas(L,w,T); g=meas(L,w,T_(P,K,1))[0]; a_,f_=total(a),total(f); one=[o['sec']/o['min'] for o in a]
        r[nm]=dict(walks=len(w),in_sight=round(a_['share'],3),in_sight_front_half=round(f_['share'],3),in_sight_if_glow_shows_at_150m=round(total(g)['share'],3),longest_empty_min=round(a_['empty_longest'],1),middle_empty_min=round(a_['empty_middle'],1),front_longest_empty_min=round(f_['empty_longest'],1),single_walks_10_to_90=[round(float(np.percentile(one,q)),2) for q in(10,90)],walk_min=round(float(np.mean([o['min'] for o in a])),1),walks_with_a_repeat=round(float(np.mean([len({K[i] for i in o['seen']})<len(o['seen']) for o in a])),2),sets_of_20=[round(total(a[i:i+20])['share'],2) for i in range(0,len(a),20)])
    d=np.array([[np.hypot(p[0]-q[0],p[1]-q[1]) if i!=j and K[i]==K[j] else 9e9 for j,q in enumerate(P)] for i,p in enumerate(P)]).min(1)
    w=dict(seed=s,square_m=b['cell'],try_no=b['v'],kept_within_650m=b['q'],crash_scene_xz=[8,-130],count=len(P),per_km2_dry_land=round(len(P)/L.km2,1),**r,nearest_same_kind_m=[round(float(d.min())),round(float(np.median(d)))],kinds_count={k:K.count(k) for k in IDS},
      places=[dict(place=i+1,kind=k,big=KIND[k][2]>=3,tall_or_lit=bool(KIND[k][3]),from_crash_xz=[float(p[0]),float(p[1])],scene_xz=[round(float(p[0])+8,1),round(float(p[1])-130,1)],ground_m=round(float(L.at(*p)),1),slope8=round(float(L.rough[int(round(p[1]))+R,int(round(p[0]))+R]))) for i,(p,k) in enumerate(zip(P,K))])
    w['deepest_drop_under_K09_K10_m']=round(max([drop(L,p) for p,k in zip(P,K) if k in('K09','K10')],default=0),2)
    old1=json.load(open('reports/level/ld-beat-place-1/beat_places_game_seeds1-3.json')); q=[z for z in old1['worlds'] if z['seed']==s][0]; T1=T_([p['from_crash_xz'] for p in q['places']],[p['kind'] for p in q['places']]); print('OLD file, same walks',[round(total(meas(L,x,T1)[0])['share'],3) for x in(W,M)])
    print({k:v for k,v in w.items() if k!='places'},flush=True)
    json.dump(dict(land=old1['land'],units=old1['units'],what='LD-BEAT-PLACE-2: placeholders, in place of LD-BEAT-PLACE-1. Counted with the game\'s 70 degree view and Art\'s sizes; the glow of K17 to K20 is not counted on',kinds={k:dict(art_shape=v[0],made_by='people' if v[1]=='man' else 'nature',height_m=v[2],big=v[2]>=3,tall_or_lit=bool(v[3])) for k,v in KIND.items()},worlds=[w]),open(out,'w'),separators=(',',':'))
if __name__=='__main__' and sys.argv[1]=='draw':
    for w in json.load(open(sys.argv[3]))['worlds']:
        s=w['seed']; L=Land(f'{sys.argv[2]}/live{s}_0.bin',2*R); P=[p['from_crash_xz'] for p in w['places']]; K=[p['kind'] for p in w['places']]; W=crash_walks(L,s,2,200)[:20]; V=meas(L,W,T_(P,K))[0]; t=[l.split() for l in open('reports/level/ld-sleeper-list-5/crash_and_sleepers_game_40_v5.txt') if l.startswith(f'{s} ')][0]; t=t[:3]+[float(v)+(float(t[1])-8 if i%6==0 else float(t[2])+130 if i%6==1 else 0) if i%6<2 else v for i,v in enumerate(t[3:])]; r=w['crash_600m']
        picture(L,W,V,P,K,f"Seed {s}: {w['count']} placeholders, {round(100*r['in_sight'])} % in sight",'The land the game has today, 2 km across. Counted, not played. Not the game.',["Each number is a kind: K01 to K20. The same number is the same colour and shape.",f"Lines: 20 of the 200 counted walks of 600 m. The longest empty stretch of all 200 is {r['longest_empty_min']:.0f} minutes.",f"Ordinary rocks and trees do not count. Stars glow in Art's files, but the count does not use it.",'"In sight" counts all round him, in day fog. In front of him only, it is less.'],f'{sys.argv[4]}/places_seed{s}.png',[((0,0),'Crash')]+[((float(t[3+6*i]),float(t[4+6*i])),'Sleeper') for i in range((len(t)-3)//6)])
