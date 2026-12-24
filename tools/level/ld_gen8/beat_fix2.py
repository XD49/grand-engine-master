# LD-BEAT-PLACE-2 repair: python beat_fix2.py   (S = scratch folder with bg/; writes S/l5e/beat.json)
# find the nearest valid spot for every thing that stands inside 70 m of a LIST-5 sleeper (or 80 m of a crash place)
import sys,os,json; sys.path.insert(0,'tools/level/ld_gen8'); sys.argv=['x']; from beat_place2 import *
S=os.environ['S']; F=S+'/bg'; J=json.load(open('reports/level/ld-beat-place-2/beat_places_game_seeds1-3.json')); T5={int(l.split()[0]):list(map(float,l.split())) for l in open('reports/level/ld-sleeper-list-5/crash_and_sleepers_game_40_v5.txt') if l[0].isdigit()}
for w in J['worlds']:
    s=w['seed']; t=T5[s]; old={q['seed']:q for q in json.load(open('reports/level/ld-crash-place-1/crash_places_game_40.json'))['worlds']}[s]; g=[list(map(float,l.split())) for l in open('reports/level/ld-sleeper-game-2/first_sleepers_game_40.txt') if l.startswith(f'{s} ')][0]
    crash=[(8,-130),(t[1],t[2])]; now=[(t[1]+t[3+6*i],t[2]+t[4+6*i]) for i in range(3)]; was=[(8+g[3+6*i],-130+g[4+6*i]) for i in range((len(g)-3)//6)]+[tuple(p['scene_xz']) for p in old['proof_places']]
    P=w['places']; D=lambda a,b:float(np.hypot(a[0]-b[0],a[1]-b[1])); bad=[p for p in P if any(D(p['scene_xz'],q)<70 for q in now) or any(D(p['scene_xz'],q)<80 for q in crash)]
    XY=np.array([p['scene_xz'] for p in P]); dd=np.hypot(*(XY[:,None]-XY[None]).transpose(2,0,1)); np.fill_diagonal(dd,9e9); print(s,'crash',crash,'sleepers',now,'nearest thing to a sleeper',round(min(D(p['scene_xz'],q) for p in P for q in now)),'to a crash',round(min(D(p['scene_xz'],q) for p in P for q in crash)),'nearest two things',round(dd.min(),1),'bad',[(p['place'],p['kind'],p['scene_xz'],round(min(D(p['scene_xz'],q) for q in now))) for p in bad])
    if not bad: continue
    L=Land(f'{F}/live{s}_0.bin',2*R); e=spawn(f'{F}/log{s}.txt'); west,south=60-e[0]-8,60-e[1]+130; print('drop check',w['deepest_drop_under_K09_K10_m'],'same kind',w['nearest_same_kind_m'])
    gap=min(40.,dd.min()); moved=[]
    for p in sorted(bad,key=lambda p:p['place']):
        o=p['from_crash_xz']; rest=[q for q in P if q is not p]; best=None
        for x in np.arange(o[0]-150,o[0]+151,2):
            for z in np.arange(o[1]-150,o[1]+151,2):
                sc=(x+8,z-130); i,j=int(round(z))+R,int(round(x))+R
                if np.hypot(x,z)>R-20 or x<=west or z<=south or L.rough[i,j]>25 or L.dw[i,j]<6: continue
                if any(D(sc,q)<72 for q in now+was) or any(D(sc,q)<82 for q in crash): continue
                if any(D(sc,q['scene_xz'])<(375 if q['kind']==p['kind'] else 60) for q in rest): continue
                if p['kind'] in('K09','K10') and drop(L,(x,z))>1.3: continue
                m=np.hypot(x-o[0],z-o[1])
                if best is None or m<best[0]: best=(m,float(x),float(z))
        assert best,p; _,x,z=best; moved.append((p['place'],p['kind'],p['scene_xz'],[round(x+8,1),round(z-130,1)],round(best[0]))); p['from_crash_xz']=[round(x,1),round(z,1)]; p['scene_xz']=[round(x+8,1),round(z-130,1)]; p['ground_m']=round(float(L.at(x,z)),1); p['slope8']=round(float(L.rough[int(round(z))+R,int(round(x))+R]))
    print('MOVED',moved); K=[p['kind'] for p in P]; Q=[p['from_crash_xz'] for p in P]; A=T_(Q,K); old_=json.load(open('reports/level/ld-beat-place-2/beat_places_game_seeds1-3.json')); O=[z for z in old_['worlds'] if z['seed']==s][0]; T0=T_([p['from_crash_xz'] for p in O['places']],K)
    for nm,W in(('crash_600m',crash_walks(L,s,2,200)),('anywhere_1km',far_walks(L,s,2,200))):
        for tag,TT in(('before',T0),('after',A)):
            a,f=meas(L,W,TT); a_,f_=total(a),total(f); one=[o['sec']/o['min'] for o in a]; r=dict(in_sight=round(a_['share'],3),in_sight_front_half=round(f_['share'],3),longest_empty_min=round(a_['empty_longest'],1),middle_empty_min=round(a_['empty_middle'],1),front_longest_empty_min=round(f_['empty_longest'],1),single_walks_10_to_90=[round(float(np.percentile(one,q)),2) for q in(10,90)],walks_with_a_repeat=round(float(np.mean([len({K[i] for i in o['seen']})<len(o['seen']) for o in a])),2),sets_of_20=[round(total(a[i:i+20])['share'],2) for i in range(0,len(a),20)]); print(nm,tag,r)
        gl=meas(L,W,T_(Q,K,1))[0]; r['in_sight_if_glow_shows_at_150m']=round(total(gl)['share'],3); print(nm,'glow',r['in_sight_if_glow_shows_at_150m'],'was',w[nm]['in_sight_if_glow_shows_at_150m']); w[nm].update(r)
    X=np.array(Q); m=np.array([[D(X[i],X[j]) if i!=j and K[i]==K[j] else 9e9 for j in range(len(K))] for i in range(len(K))]).min(1); w['nearest_same_kind_m']=[round(float(m.min())),round(float(np.median(m)))]; w['deepest_drop_under_K09_K10_m']=round(max(drop(L,q) for q,k in zip(Q,K) if k in('K09','K10')),2); print(w['nearest_same_kind_m'],w['deepest_drop_under_K09_K10_m'])
json.dump(J,open(S+'/l5e/beat.json','w'),separators=(',',':'))
