# SYS-SHEET-1 tests: (1) the results counted again a second way, second by second; (2) changes in the sheet; (3) the drift check against changed code. No Unity.
import sys,os,csv,math,shutil,subprocess,io,contextlib; sys.dont_write_bytecode=True; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); sys.path[:0]=[HERE,os.environ.get("PYLIB","")]
import data as D, check_drift as K; from openpyxl import load_workbook
TMP=sys.argv[1]; bad=0
def ok(w,c,x=""): 
    global bad; bad+=not c; print("PASS" if c else "FAIL",w,x)
N={r[0]:float(r[1]) for r in csv.reader(open("numbers.csv",encoding="utf-8")) if r[0] not in("name","sheet.date")}
def chill(t,v): k=v*3.6; return t if k<4.8 or t>10 else 13.12+.6215*t-11.37*k**.16+.3965*t*k**.16
def live(felt,health=False,dt=.01):   # step by step, as the game does it
    w,h,t=100.,100.,0.
    while w>0 or (health and h>0):
        w+=N["cold.rate"]*felt*dt if w>0 else 0; h+=(N["cold.rate"]*felt*N["cold.health_drain_x"]*dt) if w<=0 else 0; t+=dt
        if w<=0 and not health: break
    return t
def burn(cm,wind,dt=.05):             # the flame line of WoodFire.cs, stepped
    life=N["fire.life_s"]*cm**N["fire.life_pow"]; kg=1.; t=0.; c=2/life; eat=(1+N["fire.wind_eats"]*min(wind,12))*(1+.6*min(wind/8,1))   # wood in a well-fed fire
    while kg>N["fire.ember_share"]: kg=max(0,kg-c*math.sqrt(kg)*dt*N["fire.burn_speed"]/N["fire.wood_lasts_x"]*eat); t+=dt
    return t/60
day=N["world.day_air_c"]+N["world.cold_shift_c"]; ngt=N["world.dawn_air_c"]+N["world.cold_shift_c"]; hull=N["world.wind_night_ms"]*(1-N["cold.wall_stops"])
near=lambda a,b,p=.005:abs(a-b)<=max(.02,abs(b)*p)
for n,v in [("check.day_felt_c",chill(day,1.2)),("check.day_empty_s",live(chill(day,1.2))),("check.night_felt_c",chill(ngt,6)),("check.night_empty_s",live(chill(ngt,6))),("check.night_death_s",live(chill(ngt,6),True)),("check.night_hull_felt_c",chill(ngt,hull)+6),("check.log_flame_still_min",burn(11,0)),("check.log_flame_hull_min",burn(11,N["world.wind_night_ms"]*(1-1.))),("check.hits_small",math.ceil(20/10)),("check.rounds_crash",45*7),("check.raid_total",sum(D.NM)),("check.run_ms",2.4*1.45),("check.thaw_25c_s",120/.5)]: ok(n,near(N[n],v),f"sheet {N[n]:g}, counted again {v:.4g}")
raw=list(csv.reader(open("numbers.csv",encoding="utf-8"))); names=[r[0] for r in raw[1:]]
ok("names are unique",len(set(names))==len(names)); ok("every row has a plain number inside its limits",all(float(r[3])<=float(r[1])<=float(r[4]) for r in raw[2:])); ok("no comma inside a cell",all(len(r)==5 and "," not in "".join(r) for r in raw))
today={n:t for n,t,h in K.allrows() if n and h and not n.startswith(("night.","wood."))}; ok("every number of the game is exported with today's value",all(near(N[n],t,1e-9) for n,t in today.items()) and len(today)==len(names)-1-sum(n.startswith("check.") for n in names),len(today))
wb0=load_workbook("sheet_v1.xlsx",data_only=True); MINE=["World","Cold","Fire","Guns","Finds","Enemies","Raid","Patrol","Sleeper"]; seen=[]; lab=[]
for t_ in MINE:
    for r in wb0[t_].iter_rows(min_row=5,max_col=2,values_only=True):
        if r[0] and "." in str(r[0]): seen.append(r[0])
        if r[1] and r[1] not in("Result","Wave","Clock"): lab.append(r[1])
nw=[n for n in names if n!="sheet.date" and not n.startswith("raid.wave")]; ok("each name stands once in the tabs he works in, and none is lost",len(set(seen))==len(seen) and set(nw)<=set(seen),len(seen)); d2={l for l in lab if lab.count(l)>1}; ok("no two rows there say the same words",not d2,d2 or len(lab))
fire=[r for r in wb0["Fire"].iter_rows(min_row=5,values_only=True) if r[1]=="Split log in the open, night wind"][0][2]; ok("a log in the open night wind, counted again",near(fire,burn(11,N["world.wind_night_ms"])),round(fire,2))
OLD=list(csv.reader(io.StringIO(subprocess.run(["git","show","a4d890c2c:./numbers.csv"],capture_output=True).stdout.decode()))); OLD=[r for r in OLD if r[0] not in("patrol.health","patrol.bite_every_s","check.hits_patrol")]; NEW=[r for r in raw if r[0]=="clothes.cloth_no_coat"]; raw=[r for r in raw if r not in NEW]; ok("the one new number, cloth without the coat, is 6 in both files",[r[1:] for r in NEW]==[["6","cloth","1","50"]] and [r[2:4]+[r[5].split("/")[-1].rsplit(":",1)[0]] for r in csv.reader(open("homes.csv",encoding="utf-8")) if r[0]=="clothes.cloth_no_coat"]==[["6.0","yes","FrozenDead.cs"]],NEW); chd=[r[0] for r,o_ in zip(raw,OLD) if r!=o_]; GONE={"patrol.health","patrol.bite_every_s","check.hits_patrol"}; ok("numbers.csv: as before without the patrol's second copies, same order and values, except the one log time and the start hour, 12 to 20",len(raw)==len(OLD) and [r[0] for r in raw]==[r[0] for r in OLD] and set(chd)<={"sheet.date","check.log_flame_hull_min","world.start_hour"} and [r[1] for r in OLD if r[0]=="world.start_hour"]==["12"] and [r[1:] for r in raw if r[0]=="world.start_hour"]==[["20","clock hour","19","21"]],chd)
JOIN={"patrol.health":"swarm.health","patrol.bite_every_s":"swarm.bite_every_s"}; hv=lambda T:sorted((JOIN.get(r[0],r[0]),r[1],r[2],r[3],r[5].rsplit(":",1)[0]) for r in csv.reader(io.StringIO(T)) if r[0] not in("world.start_hour","clothes.cloth_no_coat"))
ok("homes.csv: the same places, values and yes or no; the patrol's two now stand under the shared names; the start hour has its own new home, line numbers may move",[r[2:4]+[r[5].split("/")[-1]] for r in csv.reader(open("homes.csv",encoding="utf-8")) if r[0]=="world.start_hour"]==[["20.0","yes","CrashWatchSettings.asset:16"],["20.0","no","CrashWatchSettings.cs:13"]] and hv(subprocess.run(["git","show","a4d890c2c:./homes.csv"],capture_output=True).stdout.decode())==hv(open("homes.csv",encoding="utf-8",newline="").read()))
def variant(ch,tag):
    p=os.path.join(TMP,f"v_{tag}.xlsx"); wb=load_workbook("sheet_v1.xlsx")
    for t,name,v in ch:
        for r in wb[t].iter_rows(min_row=5,max_col=3):
            if r[0].value==name: r[2].value=v
    wb.save(p); subprocess.run(["powershell","-NoProfile","-ExecutionPolicy","Bypass","-File","recalc.ps1",p.replace("/","\\")],check=True); w=load_workbook(p,data_only=True)
    return {r[0]:(float(r[1]) if str(r[1]).replace(".","").replace("-","").isdigit() and r[0]!="sheet.date" else r[1]) for r in w["To game"].iter_rows(values_only=True)},w
def st(w,t,n): return [r[7] for r in w[t].iter_rows(min_row=5,values_only=True) if r[0]==n][0]
def out(w): return [r[1] for r in w["Start here"].iter_rows(values_only=True) if r[0]=="Out of range now"][0]
g,w=variant([("Enemies","swarm.health",30)],"30"); ok("health 20 -> 30: 3 hits, exported, nothing else red",g["swarm.health"]==30 and g["check.hits_small"]==3 and out(w)=="Nothing",(g["check.hits_small"],"tiers",[c.value for c in w["Tiers"][11]][2:10]))
g,w=variant([("Enemies","swarm.health",None),("Guns","rifle.damage",900),("Raid","raid.wave5",50)],"bad"); ok("empty cell, too high, waves out of order: all named",g["swarm.health"]=="MISSING" and g["rifle.damage"]==g["raid.wave5_at_s"]=="WRONG" and st(w,"Enemies","swarm.health")=="EMPTY" and st(w,"Guns","rifle.damage")=="OUT" and st(w,"Raid","raid.wave5")=="OUT",out(w))
g,w=variant([("Finds","crash.ammo_cases",8),("Finds","soldier.cloth_least",4),("Raid","raid.spawn_near_m",80),("Enemies","swarm.speed_low",1.2),("Guns","rifle.start_spare",7),("Sleeper","sleeper.heat_none_c",40),("Patrol","patrol.bite",9)],"pairs")
W=["crash.ammo_cases"]+[n for p in D.PAIRS for n in p[:2]]; ok("8 ammo cases, and every pair the wrong way round: refused by name, nothing else",sorted(k for k,v in g.items() if v=="WRONG")==sorted(W),out(w)); ok("the patrol keeps its own bite, and no second health or time",g["patrol.bite"]==9 and g["swarm.bite"]==14 and not GONE&set(g))
def drift(ov=None,csvres=None):
    K.OVER.clear(); K.OVER.update(ov or {}); b=io.StringIO()
    with contextlib.redirect_stdout(b): n=K.results(csvres) if csvres else K.main(D.COMMIT)
    K.OVER.clear(); return n,b.getvalue().strip().split("\n")
def chg(f,a,b): t=K.text(f,D.COMMIT); assert a in t,(f,a); return {D.ROOT+f:t.replace(a,b,1)}
n,o=drift(); ok("today's code: no drift",n==0,o[-1])
for w_,f,a,b,exp in [("the feed of the wind is changed",D.WF,"* windF * fed)","* windF * fed * 2f)","RULE CHANGED    Wind feeds a fire"),("the walls reach the wood another way",D.WF,"pw[k] = Snow != null && !Pieces[k].Held ? windMs * (1f -","pw[k] = Snow != null && !Pieces[k].Held ? windMs * (1f - 0.85f *","RULE CHANGED    The wind that reaches the wood"),("a rule is changed, all numbers the same",D.COLD,"=> s.zeroK * feltC;","=> s.zeroK * feltC * 0.8f;","RULE CHANGED    Warmth from the felt cold"),("wind chill changed","Snow/Felt.cs","- 11.37f * p","- 9f * p","RULE CHANGED    Wind chill"),("a number is changed in the code",D.CW,"raidHp = 20f","raidHp = 25f","NUMBER CHANGED  swarm.health"),("the patrol's health alone is changed in the code",D.CW,"patrolHp = 20f","patrolHp = 25f","NUMBER CHANGED  swarm.health"),("a number is renamed",D.CW,"raidHp = 20f","raidHealth = 20f","NUMBER LOST     swarm.health"),("only a comment is changed (must stay quiet)",D.WF,"// WIND-1 (director 12-18)","// other words",None)]:
    n,o=drift(chg(f,a,b)); ok(w_,(n==0) if exp is None else any(l.startswith(exp) for l in o),o[0])
b=io.StringIO()
with contextlib.redirect_stdout(b): K.main("b913298cf")
ok("RAID-LIGHT-1, not merged yet: its new rule for the sides is caught","RULE CHANGED    From which sides a wave comes" in b.getvalue(),b.getvalue().strip().split("\n")[-1])
p=os.path.join(TMP,"game.csv"); R=[(k,v) for k,v in N.items() if k.startswith("check.")]
csv.writer(open(p,"w",newline="")).writerows(R); ok("the game prints the same results",drift(csvres=p)[0]==0)
csv.writer(open(p,"w",newline="")).writerows([(k,v*.8 if k=="check.day_empty_s" else v) for k,v in R]); n,o=drift(csvres=p); ok("the game prints another result",n==1,o[0])
import raid_plan as RP
from unittest.mock import MagicMock
import att_plan as AP
WV=load_workbook("sheet_v1.xlsx",data_only=True); W=WV[RP.TAB]; RW={v[0]:y for y,k,v in RP.rows() if k=="row" and v[0]}; rc=lambda n,i:W.cell(RW[n],i+1).value
LV=[[rc(f"raid.level{i}",c) for c in(2,3,4,5)] for i in range(1,9)]; FL=[x for x in LV if x[0] is not None]
ok("Raid curve: filled level rows are whole and rise, level 1 is over 0",all(None not in x for x in FL) and FL==LV[:len(FL)] and FL[0][0]>0 and all(a[0]<b[0] and a[1]<=b[1] and a[2]>=b[2] and a[3]<=b[3] for a,b in zip(FL,FL[1:])),FL)
RG=[[rc(f"raid.ring{i}",c) for c in(2,3,4,5)] for i in range(1,7)]; ok("Raid curve: ring rows are whole or empty, ring 1 starts at 0",RG[0][0]==0 and all(x.count(None) in(0,4) for x in RG),RG)
ok("Raid curve: exploring starts at 1, a start level is a filled level",rc("raise.explore",2)==1 and all(rc(n,2) is None or rc(n,2)<=len(FL) for n in RW if n.startswith("raise.")))
sys.path.insert(0,"../raid-tables-1"); import sums as RS
ok("Raid curve: sums.py walks the same numbers",[RS.FROM,RS.SIZE,RS.WAIT]==[[x[c] for x in FL] for c in(0,1,2)])
av=lambda t,k:WV[t][AP.draw(t,MagicMock(),lambda *a,**k:None,MagicMock(),0,0,0,{})[k]].value
g=lambda k:av(AP.ATT,k); d=lambda k:av(AP.DEAD,k)
ok("Attention: what follows is counted right",[round(g(f"m{i}"),3) for i in range(1,7)]==[round(x,3) for x in(FL[0][0]/g("att.explore"),FL[0][0]/g("att.shoot"),g("att.home")*float(N["world.night_min"]),FL[0][0]/g("att.rock"),FL[2][0]/g("att.rock"),100/g("att.rock"))],[g(f"m{i}") for i in range(1,7)])
ok("Attention: the raid curve takes its amounts from this tab",[rc("raise."+n,3) for n in("explore","shoot","siege1","siege2")]==[g("att."+n) for n in("explore","shoot","siege1","siege2")])
ok("The dead: what follows is counted right",[round(d(f"m{i}"),3) for i in range(1,6)]==[84,4,round(84*d("dead.scav_s")/60/d("dead.scav_n"),3),round(84/d("dead.hauler_rate"),3),20*d("dead.scav_hp")],[d(f"m{i}") for i in range(1,6)])
ok("Attention and The dead: nothing goes to the game",not [n for n in names if n.startswith(("att.","dead."))])
ok("Raid curve: nothing of it goes to the game",not [n for n in names if n.startswith(("raid.level","raid.ring","raise."))])
import gear_plan as GP
from unittest.mock import MagicMock
AT=GP.draw(MagicMock(),lambda *a,**k:MagicMock(),MagicMock(),0,0,0,0,lambda a,v:"0"); GN=len(GP.ITEMS); G0=5; up=lambda a,b:math.ceil(a/b-1e-9)
def gear(p,ch):       # the tab with some cells changed, counted by Excel
    wb=load_workbook("sheet_v1.xlsx"); w=wb[GP.TAB]
    for c,v in ch.items():
        t,a=c.split("!") if "!" in c else (GP.TAB,c); wb[t][a]=v
    wb.save(p); subprocess.run(["powershell","-NoProfile","-ExecutionPolicy","Bypass","-File","recalc.ps1",p.replace("/","\\")],check=True); return load_workbook(p,data_only=True)[GP.TAB]
def again(w,q):       # the same counts by walking siege by siege and trip by trip
    v=lambda k:w[AT[k]].value; n=[(w.cell(G0+i,13 if q=="b" else 14).value or 0,[w.cell(G0+i,c).value or 0 for c in range(4,12)]) for i in range(GN-1)]
    need=[sum(a*x[j] for a,x in n) for j in range(8)]; cl,me,po,sm,ch,gu,co,_=need; s=0; have=[0,0,0]
    while have[0]<co-1e-9 or have[1]<sm or have[2]<ch: s+=1; have=[s*v("cores")*(1-v("fail")/10),s*v("sm"),s*v("ch")]
    hi=0
    while hi*v("gu")<gu: hi+=1
    mags=max(0,s*(v("shot")-v("box"))-v("had")); me+=mags*(w.cell(G0+GN-1,5).value or 0); po+=mags*(w.cell(G0+GN-1,6).value or 0); lo=0
    while (hi+lo)*v("me")<me-(w.parent["Crafting"]["D37"].value or 0) or (hi+lo)*v("po")<po: lo+=1
    b=0
    while v("cl0")+b*v("cl")<cl: b+=1
    pil=1 if n[2][0]>0 else 0; return dict(siege=s,high=hi,mag=mags,wreck=lo,bodies=b,pilot=pil,all=s+hi+lo+pil)
def same(w): return all(abs(w[AT[k+"_"+q]].value-x)<1e-9 for q in "bc" for k,x in again(w,q).items())
show=lambda w:[[w[AT[k+"_"+q]].value for k in("siege","high","wreck","all")] for q in "bc"]
W=load_workbook("sheet_v1.xlsx",data_only=True)[GP.TAB]; ok("Gear: sieges, wrecks and trips, counted again one by one",same(W),show(W))
def stand(w,i,h):     # minutes standing at a height, second by second
    r=int(AT[f"gear{i}"][1:]); d,k=w.cell(r,2).value,w.cell(r,3).value; wd=w[AT["wind"]].value*min(2,1+.0033*h)+min(1.5,.05*max(0,h-20)); a=day-.06*h; f=a+(chill(a,wd)-a)*min(1,max(0,wd-k))+d
    return "all day" if f>=0 or live(f,dt=.05)/60>=N["world.day_min"] else live(f,dt=.05)/60
def cold_same(w): return all((x==y) if isinstance(x,str) or isinstance(y,str) else abs(x-y)<.02 for i in range(6) for c,h in zip("DEFGHI",GP.HEIGHTS) for x,y in [(w[AT[f"cold{i}{c}"]].value,stand(w,i,h))])
ok("Gear: the 36 standing times, stepped second by second",cold_same(W))
lin=G0+3; w2=gear(TMP+"/g1.xlsx",{f"J{lin}":2,AT["fail"]:3,AT["box"]:6,AT["piece"]:2,AT["wind"]:2,"M9":0}); ok("Gear: six numbers changed together: all counts and the cold still agree",same(w2) and cold_same(w2) and show(w2)!=show(W),show(w2))
w3=gear(TMP+"/g2.xlsx",{f"J{lin}":2}); ok("Gear: a piece of lining for 2 cores: 7 sieges and 10, not 4 and 7",show(w3)[0][0]==7 and show(w3)[1][0]==10 and w3[AT["step7"]].value==7,show(w3))
w4=gear(TMP+"/g3.xlsx",{AT["fail"]:3}); w5=gear(TMP+"/g4.xlsx",{AT["box"]:6}); w6=gear(TMP+"/g5.xlsx",{"Finds!C%d"%[r[0].row for r in load_workbook("sheet_v1.xlsx")["Finds"].iter_rows(max_col=1) if r[0].value=="sleeper.box_magazines"][0]:6}); ok("Gear: 3 of 10 sieges fail / box of 6 / the same box changed on the tab Finds",same(w4) and same(w5) and show(w5)==show(w6),[show(w4),show(w5)])
ok("Gear: nothing of the tab goes to the game",not [r for r in raw if "gear" in r[0].lower()] and not [1 for r in load_workbook("sheet_v1.xlsx")["To game"].iter_rows(values_only=True) for c in r if c and GP.TAB in str(c)])
# CRAFT-1: the tab Crafting
import craft_plan as CP, craft_export as CE
QC=CE.tables("sheet_v1.xlsx",CE.rows_at()); rc,it,dr=[t[1:] for t in(QC["recipes"],QC["items"],QC["drops"])]
ids={r[0] for r in it}; ok("Crafting: every thing a recipe needs or makes is in the item list, and each item stands once",all(r[0] in ids and r[6] in ids for r in rc) and len(ids)==len(it),len(ids))
ok("Crafting: each machine has its own part, and no part comes from two",len({r[2] for r in dr})==len(dr) and all(r[2] in ids for r in dr))
ok("Crafting: the cloth is the number of the tab Finds",[r[7] for r in rc if r[6]=="cloth"]==[str(int(N["clothes.cloth"])),str(int(N["clothes.cloth_no_coat"]))])
ok("Crafting: one recipe has one place, one count and one time",all(len({tuple(r[3:6]) for r in rc if r[0]==k})==1 for k in {r[0] for r in rc}) and len({r[3] for r in rc})==len({r[0] for r in rc})==4)
sheetneed={r[0]:load_workbook("sheet_v1.xlsx",data_only=True)[CP.TAB][f"H{CE.rows_at()['item']+i}"].value for i,r in enumerate(it)} if 1 else 0
ok("Crafting: needed for all four, added again",all(abs(sheetneed[k]-sum(float(r[7]) for r in rc if r[6]==k and r[2]!="no_coat"))<1e-9 for k in ids),{k:v for k,v in sheetneed.items() if v})
ok("Crafting: the three files say what the sheet says, five plain signs only",all([r for r in csv.reader(open(f"../craft-1/{f}.csv",encoding="utf-8"))]==t and not [1 for r in t for c in r if "," in c or '"' in c] for f,t in QC.items()))
r5=CE.rows_at()["rec"]; w7=gear(TMP+"/g6.xlsx",{f"{CP.TAB}!H{r5+5}":8,f"{CP.TAB}!E{CE.rows_at()['drop']}":10}); pk=G0+[x["key"] for x in GP.ITEMS].index("pick")
ok("Crafting: a price or a drop changed there moves the tab Gear tier 1 too, and its counts still agree",w7[f"E{pk}"].value==8 and w7[AT["sm"]].value==math.floor(N["check.raid_total"]/10) and same(w7),[w7[f"E{pk}"].value,w7[AT["sm"]].value])
w8=gear(TMP+"/g7.xlsx",{CP.TAB+"!"+CP.AT["metal"] if hasattr(CP,"AT") else CP.TAB+"!D37":10}); ok("Crafting: 10 metal in the plane takes away the low wreck trip of the dearest way",same(w8) and show(w8)[1]==[7,2,0,10],show(w8))
ok("Crafting: nothing of the tab goes to the game",not [n for n in names if n.startswith("craft")] and not [1 for r in load_workbook("sheet_v1.xlsx")["To game"].iter_rows(values_only=True) for c in r if c and CP.TAB in str(c)])
print("ALL PASS" if not bad else f"{bad} FAIL"); sys.exit(bool(bad))
