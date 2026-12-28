# SYS-WATER-1. Run: python -B build.py [rules]. Stops if a code line or a sum does not hold.
import os,subprocess,sys,csv
H0=os.path.dirname(os.path.abspath(__file__)); sys.path[:0]=[H0,os.path.join(H0,"..")]
from rows import *; import cold_rules as c
B="3c907c0f7"; P="GrandEngine/Assets/_Survival/"; BAD=[]
CODE=[("Core/Walker.cs",158,"SnowSlow(WaterHere"),("Core/Walker.cs",159,"WetStep"),("Move/MoveBody.cs",93,"out Refused"),("Move/MoveBody.cs",106,"SnowShare = g.Speed * WadeShare"),("Move/MoveBody.cs",115,"if (Refused)"),
("Swarm/SwarmBreaker.cs",26,"wadeX = 0.35f"),("Swarm/SwarmRig.cs",112,"open water"),("Loop/IcePlay/IceField.cs",311,"void Swim()"),("Loop/IcePlay/IceField.cs",326,"void Out("),("Loop/IcePlay/IceField.cs",336,"refused the climb (stamina)"),
("Loop/IcePlay/IceField.cs",329,"!pl.Grounded"),("Loop/IcePlay/IceField.cs",335,"rise > 1.3f"),("Core/ValleySettings.cs",59,"0.15f"),("Core/ValleySettings.cs",60,"0.8f"),("Core/ValleySettings.cs",61,"0.35f"),("Core/ValleySettings.cs",65,"15f"),("Terrain/ValleyMap.cs",963,"RiverSlopeAt"),("Terrain/ValleyMap.cs",952,"RiverHalfWidthAt"),
("Terrain/ValleyMapNet.cs",159,"Mathf.Sqrt"),("LoopScene/Settings/LoopTerrainSettings.asset",164,"riverDepth: 0.6"),("Terrain/TerrainSettings.cs",208,"riverOpenSlope = 0.02f"),("Core/GroundData.cs",140,"MinWalkIce")]
C={}
for f,n,t in CODE:
    L=C.setdefault(f,subprocess.run(["git","show",f"{B}:{P}{f}"],cwd=H0,capture_output=True,text=True,encoding="utf-8",errors="replace").stdout.split("\n"))
    if n>len(L) or t not in L[n-1]: BAD.append((f,n,t))
def swim(cloth,air,wind,stam=100.):    # still swimming: seconds to (warmth empty, under, dead)
    w=hp=100.;t=0.;e=u=None
    while hp>0:
        w,hp=c.step(w,hp,c.felt(air,wind,cloth=cloth)-CHILL,.1); stam-=DRAIN*.1; t+=.1
        if w<=0 and e is None:e=t
        if stam<=0:
            u=u or t; hp-=UNDER*.1
    return e,u,t
WHEN=[("Midday",c.DAY,c.DAYWIND),("Midnight",c.nair(5*c.HOUR),c.nwind(5*c.HOUR))]
WHO=[("The suit he starts in",0),("Dead man's coat",3),("Made clothes",6)]
f0=lambda x:"-" if x is None else f"{x:.0f}"
TIME=[(w,n)+swim(cl,a,v) for w,a,v in WHEN for n,cl in WHO]; HALF=[(w,n)+swim(cl,a,v,50.) for w,a,v in WHEN for n,cl in WHO]
NW=[f0(x) for x in swim(6,c.nair(5*c.HOUR),0)]
if NW[0]!="34" or NW[2]!="57": BAD.append(("no wind",NW))
if [3.5*x*x>=k for x,k in ((4.8,80),(7.2,180),(5,88),(6,127))]!=[True,True,False,False]: BAD.append("ice")
if BAD: print(*BAD,sep="\n"); sys.exit(1)
with open(H0+"/SYS-WATER-1_rows.csv","w",newline="",encoding="utf-8-sig") as f:
    w=csv.writer(f); w.writerow(["key","what","number","unit","status","note"]); w.writerows(r for r in R if r[1])
tab=[]
for r in R:
    if r[1] is None: tab.append(f"\n**{r[0]}**\n\n| Name | What it is | Number | Status | Note |\n|---|---|---|---|---|")
    else: tab.append(f"| `{r[0]}` | {r[1]} | **{r[2]:g}** {r[3]} | {r[4]} | {r[5]} |")
sub={"ROWS":"\n".join(tab),
"PUSH":"\n".join(f"| {d:.1f} m | {n} | "+" | ".join(f"{push(d)*flow(s):.1f} m/s" for s in (.002,.01,.02,.05))+f" | {WALK*wade(d) if d<m(CHEST) else SWIM:.1f} m/s |" for d,n in ((.5,"Knee"),(.6,"The river of today"),(.8,"Thigh"),(1.0,"Waist"),(1.2,"Ribs"),(1.3,"Chest, he swims"))),
"FLOWS":" | ".join(f"{flow(s):.1f} m/s" for s in (.002,.01,.02,.05)),
"REST":open(H0+"/rest.txt",encoding="utf-8").read() if os.path.exists(H0+"/rest.txt") else "\nThe ways out, what is seen and heard, the clashes and the picture follow in the next push.",
"TIME":"\n".join(f"| {a[0]} | {a[1]} | {f0(a[2])} s | {f0(a[4])} s | {a[4]*SWIM:.0f} m | {f0(h[4])} s |" for a,h in zip(TIME,HALF))}
def fill(name,out):
    t=open(f"{H0}/{name}",encoding="utf-8").read()
    for k,v in sub.items(): t=t.replace("{{"+k+"}}",v)
    assert "{{" not in t; open(f"{H0}/{out}","w",encoding="utf-8",newline="\n").write(t)
if __name__=="__main__":
    fill("page.txt","SYS-WATER-1.md")
    for a,h in zip(TIME,HALF): print(a[:2],[f0(x) for x in a[2:]],"half",[f0(x) for x in h[2:]])
    print("area for waist, chest deep river km2",8*(m(WAIST)/.6)**2,8*(m(CHEST)/.6)**2, "drift crossing .6m at slope .02:",push(.6)*flow(.02))
