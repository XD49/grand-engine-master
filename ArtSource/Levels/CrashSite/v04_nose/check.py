# blender -b --factory-startup -P check.py -- <scratch folder>     lays the v03 and the v04 nose on 18 slopes as the game does and measures the way in; writes check.json here and two.json (for top_view.py) there
import sys, os; H=os.path.dirname(os.path.abspath(__file__)); A=[sys.argv[sys.argv.index("--")+1],H]; sys.dont_write_bytecode=True; sys.path.insert(0,H); from lay import *
K=("HULL_Nose","COL_BERM_Wedge_Nose","COL_BERM_E_08","COL_BERM_W_06","COL_BERM_NoseBank")
sets={"old":load([H+"/../v03_drifts/CrashSite_v03.fbx",H+"/../v03_drifts/CrashDrifts_col.fbx"]),"new":load([A[1]+"/CrashSite_v04.fbx",A[1]+"/CrashDrifts_col.fbx"])}; J={}
p,q=V((23.83,29.40,0)),V((24.83,35.08,0)); n=(q-p).normalized(); m=V((-n.y,n.x,0)); m=m if m.x<0 else -m
for nm,g in (("seed 1",(-.2,-.125)),("flat",(0,0)))+tuple(("%g deg to %d"%(t,k*45),(math.tan(math.radians(t))*math.cos(k*math.pi/4),math.tan(math.radians(t))*math.sin(k*math.pi/4))) for t in (13.3,27) for k in range(8)):
    out=[]
    for k,o in sets.items():
        o={a:v for a,v in o.items() if a.startswith(K)}; L,G,i=lay(o,g); F=Field(L,G); ws=[]; far=9
        for s in np.arange(-.4,2.5,.4):       # lines across the opening, from its lip 2.4 m in
            run=best=0
            for u in np.arange(-.3,4.4,.05):
                c=p+n*s+m*u; z=F.stand(c.x,c.y); h,b=F.clear(c.x,c.y,z,.12,None); ok=h>=.39 and b>=.39; run=run+1 if ok else 0; best=max(best,run)
            ws.append((best-1)*.05+.78 if best else 0)
        # nearest solid bank more than 5 cm over the snow to the hull's right wall, as laid, up to 1.8 m over the ground
        h=F.h["HULL_Nose"]; dm=9
        for s in np.arange(-.5,4,.15):
            for u in np.arange(.0,2.6,.05):
                c=p+n*s+m*u; hit=F.b["COL_BERM_Wedge_Nose_Open"].ray_cast(V((c.x,c.y,G(c.x,c.y)+6)),V((0,0,-1)))
                if hit[0] is not None and hit[0].z>G(c.x,c.y)+.05:
                    for t in (.2,.8,1.4,1.8):
                        x=h.ray_cast(V((c.x,c.y,hit[0].z+t)),-m,4)
                        if x[0] is not None: dm=min(dm,x[3])
        # steel floor over the snow, right half of the opening
        fl=[]
        for s in np.arange(.1,1.5,.2):
            for u in np.arange(.4,2.,.2):
                c=p+n*s+m*u; x=h.ray_cast(V((c.x,c.y,G(c.x,c.y)+1.2)),V((0,0,-1)))
                if x[0] is not None: fl.append(x[0].z-F.stand(c.x,c.y) if False else x[0].z-G(c.x,c.y))
        out.append((min(ws),dm,max(fl) if fl else None))
    print("%-14s narrowest walkable strip %.2f -> %.2f m | bank to right wall %.2f -> %.2f m | highest floor over snow, right half: %s"%(nm,out[0][0],out[1][0],out[0][1],out[1][1],None if out[1][2] is None else round(out[1][2],2)),flush=True); J[nm]=out
json.dump(J,open(A[1]+"/check.json","w"),indent=1)
json.dump({k:{a:[[list(x) for x in v[0]],v[1]] for a,v in o.items() if a.startswith(K)} for k,o in sets.items()},open(A[0]+"/two.json","w"))
