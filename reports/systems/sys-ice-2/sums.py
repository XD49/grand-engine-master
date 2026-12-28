# SYS-ICE-2 sums: a man with a day-one pack on the lakes of seeds 1-3. Run: python sums.py <folder with w_1..3.pkl from ../sys-wreck-2/land.py>
# Ice holds 3.5 x cm2 kg; him 80 kg + pack/5. Ice today = the game's formula (ValleyMap.WaterLevelM). Plan = SYS-ENV-1: 6 cm for 4 m, then 7 m up to 30.
# Pick = the same with a 2 m edge and no water deeper than 1.2 m. Every one is open within 6 m of a river mouth and full from 31 m.
import sys,os,pickle,numpy as np
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')); import cold_rules as C   # the game's own air
from scipy.ndimage import distance_transform_edt as edt
K=.104; HX=1.5; V=1.75; CAP=1.2
sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def lake(D,s,k):
    m=D[s]['M'][k]; F=m['F']; AX,AZ=np.meshgrid(m['ax'],m['az']); sd=edt(F>.02); DM=np.min([np.hypot(AX-a,AZ-b) for a,b in m['mo']],0); mt=sm(6,31,DM); dep=m['dp']*F
    I=dict(today=30*(.25+.75*sm(0,1,F/.35))*mt,plan=(6+24*np.clip((sd-4)/7,0,1))*mt,pick=(6+24*np.clip((sd-2)/7,0,1))*mt)
    j=np.clip((m['px']-m['ax'][0]).round().astype(int),0,len(m['ax'])-1); i=np.clip((m['pz']-m['az'][0]).round().astype(int),0,len(m['az'])-1)
    w=(F[i,j]>.02)&(m['px']>=m['ax'][0])&(m['px']<=m['ax'][-1])&(m['pz']>=m['az'][0])&(m['pz']<=m['az'][-1]); return m,F,dep,I,i,j,w,DM
def wet(dep,cloth,night):
    wt=min(1,dep/1.2); w=hp=100.; t=0; e=None
    while t<900:
        a=C.DAY if not night else C.nair(t/60+5*C.HOUR); x=a+cloth-15*wt; wt=max(0,wt-.0015)
        if w<=0 and x<0: hp+=K*x*HX
        else: w=min(100,max(0,w+K*x))
        if w<=0 and e is None: e=t
        if hp<=0: return f"shivers empty after {e} s, dead after {t} s"
        t+=1
    return f"warmth empty: {e}; health {hp:.0f} after 15 min"
WAYS=(('1','Gate'),('3','Gate'),('3','Sleeper'),('2','Body'))
if __name__=="__main__":
    D={s:pickle.load(open(f"{sys.argv[1]}/w_{s}.pkl","rb")) for s in '123'}
    for s,k in WAYS:
        m,F,dep,I,i,j,w,DM=lake(D,s,k); st=m['r'][-1]/len(m['r']); r=m['r'][w]
        print(f"seed {s}, way to {k}: on the lake {w.sum()*st:.0f} m, {r.min():.0f} to {r.max():.0f} m from the crash = {r.min()/V:.0f} to {r.max()/V:.0f} s home; nearest mouth {DM[i,j][w].min():.0f} m; deepest {m['dp']:.1f} m")
        for n,ic in I.items():
            a=ic[i,j]; dd=np.minimum(dep,CAP) if n=='pick' else dep
            for kg in (80,143,203):
                op=w&(a<5); br=w&(a>=5)&(3.5*a*a<kg); q=op|br
                print(f"   {n:5} {kg} kg: open water {op.sum()*st:4.1f} m, breaks {br.sum()*st:4.1f} m, deepest there {dd[i,j][q].max() if q.any() else 0:.1f} m")
    for d in (.3,.7,1.0,1.2):
        for c in (3,6): print(f"in {d} m, clothes +{c}: day {wet(d,c,False)} | midnight {wet(d,c,True)}")
    lo=lambda cm:6+25*next(t for t in np.linspace(0,1,100001) if t*t*(3-2*t)*30>=cm)
    print("near a mouth, 143 kg: open to",round(lo(5),1),"m, breaks to",round(lo((143/3.5)**.5),1),"m, creaks to",round(lo((143/3.15)**.5),1),"m; dark ice today to",round(lo(10),1),"m, my pick to",round(lo(20),1),"m")
