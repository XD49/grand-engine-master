# LD-CRASH-PLACE-1: where the crash stands on the land the game has today, any seed. The crash field is laid as the game lays it (CrashWatchRig: turned in steps of 15 degrees to the turn with the least height between its fires and hulls)
# python crash_place.py <folder of dumps liveN_0.bin, box 1200 m round (8,-130)> old | new <out.json>
import numpy as np,json,sys
from scipy.ndimage import distance_transform_edt as edt
Q=json.load(open('ArtSource/Levels/CrashSite/v02/points.json'))['points']; p=lambda k:np.array([(q['x'],q['y']) for q in Q if q['kind'] in k])
FIRE,HULL=p(('fire',)),np.array([(14.76,4.03),(23.08,35.06),(15.83,-38.25)]); STAND=np.r_[FIRE,HULL]   # the hulls' own middles from the game's model CrashSite_v02.fbx (middle of the bounds, from PT_Spawn), read in Blender
FIND=np.array([(4.2,-5.9),(13.5,2),(16.5,3),(19.5,37.5),(22,36.5),(31,-8),(8.3,-32.5),(-7,-34.5),(17.5,6.5),(15.6,-43.2),(40,24),(-22,-37),(61,-12)])   # CrashWatchSettings.finds
ALL=np.r_[STAND,FIND,p(('log','crew','bench','axe')),[(0,0)]]
NEAR=np.array([(x,z) for x in range(-3,4) for z in range(-3,4) if x*x+z*z<=9.])   # the ground within 3 m of him, 1 m steps
def load(f): h,w,i=np.fromfile(f,'<f4').reshape(3,1200,1200); wet=w>h; return h,wet&(i<.05),wet&(i>=.05)
def turn(P,yaw): a=np.radians(yaw); return np.c_[P[:,0]*np.cos(a)+P[:,1]*np.sin(a),-P[:,0]*np.sin(a)+P[:,1]*np.cos(a)]
class Seed:
    def __init__(L,F,s): L.h,L.open,L.ice=load(f'{F}/live{s}_0.bin'); L.do,L.di=edt(~L.open),edt(~L.ice)
    def at(L,A,P,x,z): return A[np.round(P[:,1]+z).astype(int)+600,np.round(P[:,0]+x).astype(int)+600]
    def look(L,x,z):   # the worst of every turn the game may pick: a turn within TIE metres of the best one can win when the fine snow is on
        R=np.array([np.ptp(np.r_[L.at(L.h,turn(STAND,y),x,z)]) for y in range(0,360,15)]); b=int(R.argmin()); O=[L.field(x,z,int(k)*15,float(R[k])) for k in np.flatnonzero(R<=R.min()+TIE)]; w={k:(min if k in('water','hull_ice') else max)(o[k] for o in O) for k in O[0]}; return dict(w,yaw=b*15,range=float(R[b]),other_turns=[o['yaw'] for o in O if o['yaw']!=b*15])
    def field(L,x,z,y,rg):
        T=lambda P:turn(P,y); a=T(ALL); s=T(STAND); g=lambda P,d:np.degrees(np.arctan(np.hypot(L.at(L.h,P+[d,0],x,z)-L.at(L.h,P-[d,0],x,z),L.at(L.h,P+[0,d],x,z)-L.at(L.h,P-[0,d],x,z))/2/d))
        return dict(yaw=y,range=rg,slope_him=float(g(NEAR,1).max()),slope_hull=float(g(T(HULL),5).max()),slope_all=float(g(a,2).max()),water=float(L.at(L.do,a,x,z).min()),hull_ice=float(min(L.at(L.di,T(HULL),x,z).min(),L.at(L.do,T(HULL),x,z).min())),ice_stand=int((L.at(L.di,s,x,z)<2).sum()),ice_all=int((L.at(L.di,a,x,z)<2).sum()),ice_him=bool(L.di[int(z)+600,int(x)+600]<2),all_range=float(np.ptp(L.at(L.h,a,x,z))))
if __name__=='__main__' and sys.argv[2]=='old':
    for s in range(1,41): print(s,*(f'{k} {v}' if isinstance(v,list) else f'{k} {v:.0f}' for k,v in Seed(sys.argv[1],s).look(0,0).items()))
TIE=.3; LIM=dict(range=4,slope_him=12,slope_hull=15,slope_all=20)   # seed 1 has 3.3, 8, 14 and 24 at the old point: it breaks the last one and stays by the Lead's order
def good(r): return all(r[k]<=v for k,v in LIM.items()) and r['water']>=8 and r['ice_stand']==0 and r['ice_all']<=1 and not r['ice_him'] and r['hull_ice']>=7   # a hull part is up to about 14 m long: its ends stay off the ice
def why(r): return [k for k,v in LIM.items() if r[k]>v]+['water']*(r['water']<8)+['ice']*(r['ice_stand']>0 or r['ice_all']>1 or r['ice_him'] or r['hull_ice']<7)
def places(L,far=500,n=1,apart=60):   # the old point if it is good, else the nearest good one on a 5 m grid
    g=np.arange(-far,far+1,5); C=sorted((float(np.hypot(x,z)),int(x),int(z)) for x in g for z in g if np.hypot(x,z)<=far); O=[]
    for d,x,z in C:
        if not L.open[z+600,x+600] and not L.ice[z+600,x+600] and all(np.hypot(x-o[0],z-o[1])>=apart for o in O):
            r=L.look(x,z)
            if good(r): O.append((x,z,r)); 
            if len(O)>=n: break
    return O
if __name__=='__main__' and sys.argv[2]=='new':
    R=[]
    for s in range(1,41):
        L=Seed(sys.argv[1],s); o=L.look(0,0); P=places(L) if s!=1 else [(0,0,o)]; r=dict(seed=s,old=o,why=why(o),moved_m=round(float(np.hypot(*P[0][:2]))) if P else None,from_old=P[0][:2] if P else None,place=P[0][2] if P else None); R.append(r); print(s,r['why'],r['from_old'],r['moved_m'],{k:v if isinstance(v,list) else round(float(v),1) for k,v in P[0][2].items()} if P else '',flush=True)
    json.dump(R,open(sys.argv[3],'w'),default=float)
def draw(F,R,seeds,out):
    import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.lines import Line2D; from matplotlib.patches import Patch; plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; W=115
    fig=plt.figure(figsize=(10.8,23.6),dpi=100,facecolor='white'); f=lambda y,t,**k: fig.text(.03,1-y/2360,t,va='center',color=INK,**k); f(38,'The crash moves to dry, gentle ground',fontsize=29,weight='bold'); f(82,'Eight of the seeds that were wrong. The land the game has today, 230 m across. Not the game.',fontsize=17)
    for k,s in enumerate(seeds):
        r=R[s-1]; L=Seed(F,s); nx,nz=r['from_old']; cx,cz=nx/2,nz/2; j,i=int(cz)+600,int(cx)+600; w=slice(j-W,j+W+1),slice(i-W,i+W+1); h=L.h[w]; I=np.ones(h.shape+(3,))*to_rgb('#e9ebec'); I*=(LightSource(315,40).hillshade(h,vert_exag=1.3)*.6+.5)[...,None]; I[L.ice[w]]=to_rgb('#a9c9dc'); I[L.open[w]]=to_rgb('#3f6d8c')
        ax=fig.add_axes([.03+.48*(k%2),1-(150+(k//2)*515+470)/2360,.46,.46*1080/2360]); ax.imshow(np.clip(I,0,1),extent=(cx-W,cx+W,cz-W,cz+W),origin='lower'); ax.set(xlim=(cx-W,cx+W),ylim=(cz-W,cz+W),xticks=[],yticks=[])
        for (x,z),q,c in(((0,0),r['old'],'#b5483c'),((nx,nz),r['place'],INK)):
            P=turn(ALL,q['yaw'])+[x,z]; ax.plot(P[:,0],P[:,1],'o',ms=5,mfc=c,mec='white',mew=.8,alpha=1 if c==INK else .75); H=turn(HULL,q['yaw'])+[x,z]; ax.plot(H[:,0],H[:,1],'s',ms=13,mfc=c,mec='white',mew=1.5); ax.plot(x,z,'*',ms=26,mfc=c,mec='white',mew=1.5,zorder=9)
        ax.text(.03,.965,f"Seed {s}: {r['moved_m']} m away",transform=ax.transAxes,va='top',fontsize=20,weight='bold',color=INK,bbox=dict(fc='white',ec='none',pad=4),zorder=12)
    M=lambda mk,c,z,l: Line2D([],[],marker=mk,ls='',ms=z,mfc=c,mec='white',label=l)
    fig.legend(handles=[M('*','#b5483c',24,'Wakes here today'),M('*',INK,24,'Wakes here with the rule'),M('s','#8a8f94',14,'Hull part'),M('o','#8a8f94',7,'Fire, log, find or crewman'),Patch(fc='#a9c9dc',label='Ice'),Patch(fc='#3f6d8c',label='Open water')],loc='lower center',ncol=2,fontsize=18,frameon=False,bbox_to_anchor=(.5,.008)); fig.savefig(out,facecolor='white'); plt.close(fig)
def watcher(F,s,x,z):   # the Watcher's seat from the dump's own log, and the game's line from its eye to 1 m over the wake point (12 m samples, 1 m of grace, inside the dumped box)
    import re,math; from scipy.ndimage import map_coordinates as mc; a,b,c=map(float,re.search(r'SEAT (\S+) (\S+) (\S+)',open(f'{F}/log{s}.txt').read()).groups()); h,w,_=np.fromfile(f'{F}/live{s}_0.bin','<f4').reshape(3,1200,1200); h=np.maximum(h,w); ex,ez=a-x,c-z; D=math.hypot(ex,ez); k=1-65/D; e=(ex*k,b+925,ez*k); y=float(h[600,600])+1; n=int(math.dist(e,(0,y,0))/12); u=np.arange(1,n)/n; X,Z,Y=e[0]*(1-u),e[2]*(1-u),e[1]+(y-e[1])*u; m=(abs(X)<598)&(abs(Z)<598); return dict(seat=[a,c],away=round(D),sees=bool((mc(h,[Z[m]+600,X[m]+600],order=1)<=Y[m]+1).all()))
if __name__=='__main__' and sys.argv[2]=='out':   # crash_place.py <old dumps> out <rule's json> <folder with outN.json of crash_sleepers.py> <report folder>
    R=json.load(open(sys.argv[3])); D,O=sys.argv[4:6]; OLD={w['seed']:w for w in json.load(open('reports/level/ld-sleeper-game-2/sleepers_game_land_40.json'))['worlds']}; W=[]; T=[]; md=[]
    for r in R:
        s=r['seed']; dx,dz=r['from_old']; cx,cz=8+dx,-130+dz; q=json.load(open(f'{D}/out{s}.json')); same=[]; o0=[p['sleeper_from_crash_xz'] for p in OLD[s]['proof_places']]; PP=[]
        for o in q['places']:
            k=[i+1 for i,p in enumerate(o0) if abs(p[0]-dx-o['xz'][0])<.2 and abs(p[1]-dz-o['xz'][1])<.2]; same+=k
            e=o['easy'] if s not in(1,2,3) or not k else bool(OLD[s]['proof_places'][k[0]-1]['easy']); o['easy']=e
            PP.append(dict(place=o['place'],was_place=k[0] if k else None,sleeper_from_crash_xz=o['xz'],scene_xz=[o['xz'][0]+cx,o['xz'][1]+cz],faces=o['faces'],easy=e,walk_m=o['home_m'],walk_min=o['home_min'],steepest_way=o['way_steep'],ice_on_way_m=o['way_ice'],steepest25=o['steep25'],water_at_least_m=o['water_m'],trees60=o['trees60'],trees100=o['trees100'],watcher_sees=o['watcher_place'],open_water_on_way_m=o['way_water'],way=o['way']))
        PP.sort(key=lambda o:not o['easy']); q['places'].sort(key=lambda o:not o['easy'])   # easy ones first, so place 1 is easy wherever a seed has one
        for i,o in enumerate(PP): o['place']=i+1
        v0,v1=watcher(sys.argv[1],s,8,-130),watcher(D,s,cx,cz); n=r['place']; W.append(dict(watcher_seat_xz=v1['seat'],watcher_away_m=v1['away'],watcher_seat_moved_m=round(float(np.hypot(v1['seat'][0]-v0['seat'][0],v1['seat'][1]-v0['seat'][1]))),watcher_away_before_m=v0['away'],watcher_sees_wake_place=v1['sees'],watcher_saw_wake_place_before=v0['sees'],other_turns_within_03m=n['other_turns'],ice_from_hull_middles_m=round(n['hull_ice'],1),seed=s,crash_scene_xz=[cx,cz],moved_m=r['moved_m'],why_moved=r['why'],crash_turn_deg=int(n['yaw']),height_between_fires_and_hulls_m=round(n['range'],1),slope_at_him=round(n['slope_him'],1),steepest_under_a_part=round(n['slope_all'],1),water_at_least_m=round(n['water']),places_changed=[i for i in(1,2,3) if i not in same],proof_places=PP))
        T.append(f"{s} {cx} {cz}"+''.join(f" {o['xz'][0]:.1f} {o['xz'][1]:.1f} {o['faces']} {int(o['easy'])} {o['way_steep']} {o['way_ice']}" for o in q['places']))
        nm=dict(range='uneven',slope_him='steep',slope_hull='steep',slope_all='steep',water='water',ice='ice'); why=', '.join(dict.fromkeys(nm[a] for a in r['why'])) or 'good'
        md.append(f"| {s} | {why} | {cx}, {cz} | {r['moved_m']} m | {int(n['yaw'])}° | {', '.join(str(i) for i in(1,2,3) if i not in same) or 'none'} | {sum(o['easy'] for o in q['places'])} |")
    json.dump(dict(land="The land the game's crash world runs on 24 Dec 2026. NOT the 8 km land.",units='metres, degrees from +z towards +x',crash_turn_deg="the turn about the wake point that the game's own rule should pick by itself on this ground",worlds=W),open(O+'/crash_places_game_40.json','w'),separators=(',',':')); open(O+'/crash_and_sleepers_game_40.txt','w',newline='\n').write('\n'.join(T)+'\n'); open(O+'/table.md','w',encoding='utf8').write('\n'.join(md)); draw(sys.argv[1],R,[2,3,8,12,14,20,25,40],O+'/crash_moves.png')
    m=[r['moved_m'] for r in R]; E_=[o for w in W for o in w['proof_places'] if o['easy']]; print('watcher moves',[(w['seed'],w['watcher_seat_moved_m'],w['watcher_away_before_m'],w['watcher_away_m']) for w in W if w['watcher_seat_moved_m']>500],'sees wake',sum(w['watcher_sees_wake_place'] for w in W),'before',sum(w['watcher_saw_wake_place_before'] for w in W),'lost',[w['seed'] for w in W if w['watcher_saw_wake_place_before'] and not w['watcher_sees_wake_place']],'won',[w['seed'] for w in W if not w['watcher_saw_wake_place_before'] and w['watcher_sees_wake_place']],'easy',len(E_),'with ice',sum(o['ice_on_way_m']>0 for o in E_),'max',max(o['ice_on_way_m'] for o in E_)); print('stay',[r['seed'] for r in R if r['moved_m']==0],'median',np.median([a for a in m if a]),'max',max(m),'places changed',sum(len(w['places_changed']) for w in W),'on',[(w['seed'],w['places_changed']) for w in W if w['places_changed']],'none easy',[w['seed'] for w in W if not any(p['easy'] for p in w['proof_places'])],'place 1 hard',[w['seed'] for w in W if not w['proof_places'][0]['easy']])
