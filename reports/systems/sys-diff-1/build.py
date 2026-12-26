# SYS-DIFF-1. Run: python -B build.py. Stops if a line, a quote or a key does not hold.
import csv,os,subprocess,html,sys
B="3c907c0f7"; R="GrandEngine/Assets/_Survival/"; H=os.path.dirname(os.path.abspath(__file__)); BAD=[]
MEM=os.path.expanduser("~/.claude/projects/D--Game-Dev-Dopamine-Factory/memory/"); DEC=os.path.join(H,"../../qa/DECISIONS.md")
def git(f,b=B):
    return subprocess.run(["git","show",f"{b}:{R}{f}"],cwd=H,capture_output=True,text=True,encoding="utf-8",errors="replace").stdout.split("\n")
C={}
def src(s): return open(DEC if s=="DECISIONS" else MEM+s+".md",encoding="utf-8").read()
N,F,S="a number","a few lines","a system"
# name, keys, date, quote, whose words, source, the game today, [(file,line,token)], size, note
A=[
("Wind on high ground","height.wind_from_m height.wind_per_m height.wind_to_m","24 Dec","as today to 20 m, +0.05 m/s for each metre to 50 m, then flat","The card. He said yes","DECISIONS","The older rule. 3.3% more wind each 10 m, up to double",[("One/Settings/OneSnowSettings.asset",101,"windPer10m: 0.033"),("One/Settings/OneSnowSettings.asset",102,"windMaxGain: 2"),("Snow/Felt.cs",25,"static float Gain")],F,"Do it together with the next row. Alone, it only makes high ground colder"),
("Made clothes keep out light wind","gear.clothes_wind_ms","24 Dec","Yes to both.","He, on a card: made clothes stop wind up to 2 m/s","DECISIONS","Clothes only add degrees. They stop no wind",[("Snow/SnowRig.cs",303,"r.FeltC += ClothesC")],F,"Same change as the row above"),
("A log burns 7 minutes","fire.log_min","24 Dec","a log burning 7 minutes so he feeds the fire once a night: YES","The Lead's note of his yes","fire-easy-juggling-hard","About 57 minutes. Wood lasts 3 times as long as in the fire rule",[("Camp/CampSettings.cs",22,"fuelLastsMul = 3f"),("Camp/CampRig.cs",41,"fuelLastsMul = settings.fuelLastsMul")],F,"Set it for logs alone. The one number that exists shortens all wood, and then a thin piece lasts only about 13 seconds (SYS-FINDS-2)"),
("No healing for 5 s after a hurt","heal.hurt_wait_s","23 Dec","after any hurt, fire and food healing wait 5 s (injector does not)","The Lead's note of his yes","food-and-healing-system","Health comes back at once while he is warm. Only the food playground waits",[("Fire/Cold.cs",85,"return s.healthBackPerS"),("Food/FoodRules.cs",137,"HurtWait = S.hurtWaitS")],F,""),
]
NX=[
("Fog while he is watched, about 60 m","watch.sight_m","25 Dec","reduce the visibility only when we are being watched","He, as a question. Then \"Agree to all.\"","raid-fog-brute-drops","Nothing closes in, and the waves start 40 to 55 m out",[("Swarm/SwarmSleeper.cs",32,"spawnM = new Vector2(40f, 55f)")],F,"Already built on the branch `survival/raidlight-1`, switched off, with the waves at 70 to 90 m. It has to be joined"),
("The injector heals 50 in 2.5 s, one each 15 s","injector.health injector.over_s injector.wait_s","23 Dec","carry 2 injectors, 15 s apart (50 health in 2.5 s)","The Lead's note of his yes","food-and-healing-system","He finds injectors in the crash world and cannot use them. The healing is in the food playground only",[("CrashWatch/CrashWatchSearch.cs",156,'"injector"'),("Food/FoodSettings.cs",37,"injHealth = 50f")],S,"The system is built. It has to be joined"),
("Over 500 he is slow, 600 is the top, climbing costs double","pack.slow_from pack.top pack.climb_x","23 Dec","over 500 = slow walk, no run / jump / dodge, no stamina regain; hard top 600; climbing still allowed over 500 at double stamina cost","The Lead's note of his yes","inventory-direction-12-16","The sign \"too heavy\" comes on at 500, and nothing else happens. The rule is in the pack playground only",[("Hud/World/WorldHud.cs",195,"body.TooHeavy"),("CrashWatch/CrashWatchSearch.cs",62,"PackTakes;"),("Playground/Pack/PackLoad.cs",42,"slowTimes")],F,"The rule is built. It has to be joined"),
("Weight on ice adds up over 8 m","ice.patch_m","24 Dec","Weight on ice adds up over 8 m","The card. He said yes","DECISIONS","No ice rule in the crash world. The ice playground has the 8 m",[("Loop/IcePlay/IceSettings.cs",12,"patchM = 8f")],S,"The system is built. It has to be joined"),
]
NO=[
("A big one after every 5 small ones","big.every raid.ring1_big_after raid.ring2_big_after","25 Dec","One off that come in every 5 small swarm","He","raid-fog-brute-drops","The waves hold small machines and one charger. No big one, and nothing falls from a machine",[("Swarm/RaidClock.cs",13,"int[] machines"),("Swarm/RaidClock.cs",14,"breakerWave")],S,"One after every 5 is his. He approved the idea on card sys-brute-1. Its health, speed and bite are stand-ins, as the card says"),
("Flashbangs: 4 from a core, 2 carried, a 2 s stun","gear.flash_core gear.flash_makes gear.flash_carried flash.stun_s","20 Dec","so for 2 seconds everyone stuns and we can run away","He. The 2 carried came on 23 Dec","flashbang-escape-idea","Only a weight for it in the pack's list. The core's last blast can already blind the Watcher",[("Inventory/Resources/CarrySettings.asset",96,"id: flashbang"),("WatchGaze/GazeRig.cs",82,"public bool Blind")],S,"It is made at the bench, so it waits for crafting"),
("The lean-to costs 24 sticks","build.leanto_stick","24 Dec","The lean-to is made from 24 sticks, not long poles","The card. He said yes","DECISIONS","No lean-to in the crash world. The old fire scene builds it from posts, a ridge and poles",[("FireScene/Structures/LeanTo.cs",50,"LEAN-TO 1 as data")],S,"A new piece for the building tool. The Lead's note of 24 Dec gave Coder 5 this cost, but it is not in the game"),
("Oil on him wears off after 90 s","oil.wears_off_s","24 Dec","Oil on him wears off after 90 s","The card. He said yes","DECISIONS","Only the sign's name exists. Nothing puts oil on him",[("Hud/Top/HudTopLook.cs",10,'Oiled = "oiled"')],S,""),
("The oil can holds 10 litres","oil.can_l","23 Dec","oil can 10 l","The Lead's note of his yes","realistic-world-free-player","No oil can in the crash world. The old fire scene has one of 3 litres",[("FireScene/Settings/FireSceneSettings.asset",108,"canL: 3")],S,"In the old scene it is a number"),
("A crate of coal lasts three nights","coal.nights","24 Dec","yes yes yes to both","He, on the coal card","DECISIONS","No coal in the game that he can find or burn",[],S,""),
("A big falling stone takes 60 health","stone.big_health","23 Dec","big stone 60/100","The Lead's note of his yes","realistic-world-free-player","No stone falls on him",[],S,""),
("The flight suit keeps out wind up to 4 m/s","gear.suit_wind_ms","24 Dec","the flight suit up to 4","The card. He said yes","DECISIONS","No suit in the game",[],S,"Gear, so it waits for crafting"),
("Ten pieces of wood at the small wreck","wreck1.wood","24 Dec","Yes to both lead pick","He","DECISIONS","No small wreck in the crash world. Art has made one",[],S,"A place, not only a number"),
("Machine health grows 1.3 times a tier","tier.health_x","19 Dec","Yes, let's try this number first.","He","balance-tiers-coop-decisions","No tiers. Every small machine in the crash world has 20",[("CrashWatch/CrashWatchSettings.cs",137,"patrolHp = 20f"),("Swarm/FirstRaid.cs",20,"hp = 20f")],S,"Tier 2 and up"),
("Guns step up 1.7 times in tiers 2, 4 and 6","tier.gun_x","19 Dec","gun step x1.7 damage in tiers 2, 4, 6","The Lead's note of his yes","balance-tiers-coop-decisions","One rifle, 10 damage a shot",[("Loop/GunPlay/LoopGun.cs",59,"damage = 10f")],S,"Tier 2 and up"),
("Exploring starts at raid level 1","raise.explore_start","25 Dec","starts from level 1 and climbs the normal curve","The Lead's note of his words","raid-never-ends-escape-gym","No raid levels. Attention counts only after he is found, and it starts at 60",[("WatchGaze/GazeRig.cs",203,"Wanted = S.wantedFound"),("WatchGaze/WatchGazeSettings.cs",26,"wantedFound = 60f")],S,"Its other numbers are still stand-ins"),
]
G=[("A plain mend after the first play",A),("Needs the combined world's next stage",NX),("Not ordered yet",NO)]
idx={r["key"]:r for r in csv.DictReader(open(H+"/../sheet-index-1/SHEET-INDEX-1.csv",encoding="utf-8-sig"))}
want={k for k,r in idx.items() if r["mark"]=="DECIDED" and r["in_game"]!="yes"}; got=[k for _,g in G for r in g for k in r[1].split()]
if len(got)!=len(set(got)): BAD.append("key twice")
if set(got)!=want: BAD.append(("keys",want^set(got)))
for _,g in G:
    for r in g:
        if " ".join(r[3].split()).lower() not in " ".join(src(r[5]).split()).lower(): BAD.append(("quote",r[0]))
        for f,n,t in r[7]:
            L=C.setdefault(f,git(f))
            if n>len(L) or t not in L[n-1]: BAD.append(("line",f,n,t))
if BAD: print("\n".join(map(str,BAD))); sys.exit(1)
rows=[r for _,g in G for r in g]; cnt=lambda s,g=rows:sum(1 for r in g if r[8]==s); n=[len(g) for _,g in G]
OUT=[("Thaw of the first sleeper","120 s in the crash world, 180 s in an older scene. He has not fixed it"),("Rifle magazines","The game follows him. Only the sheet is behind"),("Magazines at the sleeper","He asked for the box, not for its number"),("Small machine: bite","See weak point 2"),("Small machine: health","20 in the game. No decision names a number for tier 1"),("Machine bite each tier","Not his. The Lead's stand-in"),("Number of tiers","Only the sheet has 8"),("Set free from the light","The game follows him: 30 and 60 s. Only the raid level table differs"),("Attention when found","60 in the game. Not his number"),("Waves of a raid","No decision fixes them"),("Price of the bench","He is already asked"),("How far the bench reaches","Not his number"),("Making a thing takes","Not his number"),("Cloth at the crash","Two plans differ"),("A chute crate holds","Two pages differ"),("The dead soldier's camp holds","Two pages differ"),("Cold tin","A page and the food playground differ"),("Cold ration bar","The same"),("Hot ration bar","The same"),("Cold officer's ration","The same"),("Healing from cold food","The same"),("Pond ice at the shore","Two scenes differ"),("Matches in one place","The game has 50. The other number is a spare one"),("Sticks in one place","The game follows him: 50. The other number is a spare one")]
assert len(OUT)==24
fl=lambda r:"<br>".join(f"`{f}:{l}`" for f,l,_ in r[7]) or "Nothing found by word search"
def tab(g): return "| Decision | In words | What the game does today | Where | Size of the mend | Note |\n|---|---|---|---|---|---|\n"+"\n".join(f"| **{r[0]}** | {r[2]}: \"{r[3]}\"<br>{r[4]}. `{r[5]}` | {r[6]} | {fl(r)} | {r[8]} | {r[9]} |" for r in g)
md=f"""# SYS-DIFF-1: where the game differs from what the director decided

Paper only. No number was changed. The game is read at `{B}`. File paths start at `{R}`.

![The list](sys-diff-1.png)

## Weak points first

1. **It covers only decisions with a number.** It comes from my number index. A decision about a look, a sound or a rule without a number is not here.
2. **My index was wrong on one line, and I mended it.** It said that the small machine's bite must be one number in raid and patrol. He decided one health and one bite *time*. Those are the same in the game today. The bite's *hurt* is 14 in a raid and 8 on patrol, and no decision says that they must match.
3. **The fog try is built.** I had reported it as not in the code. It is not in the game, but it is on a branch.
4. **"Not found" rests on a word search.** Coal, the falling stone, the suit and the small wreck have no line to show.
5. **The sizes are guesses.** I read the code and built nothing.
6. **Some words are the card's or the Lead's note, not his own.** Each row says whose they are.
7. **Nothing was run in Unity.**

## The count

{len(rows)} decisions are not in the game as he decided them. They hold all {len(want)} rows that the index marks as decided and not in the crash world.

| Group | Decisions | A number | A few lines | A system |
|---|---|---|---|---|
"""+"\n".join(f"| {t} | {len(g)} | {cnt(N,g)} | {cnt(F,g)} | {cnt(S,g)} |" for t,g in G)+f"""

"A system" in the second group is already built in a playground. The work is to join it.

## 1. {G[0][0]} ({n[0]})

These parts of the game exist today, and they follow an older rule.

{tab(A)}

**Two warnings, not judgements:**

- **The wind and the clothes belong in one change.** SYS-WRECK-3 counted that a wind of 1.4 m/s kills him in made clothes today. On a day with 1.2 m/s, the new curve passes that at about 22 m up. Today's rule passes it at about 50 m.
- **The 7 minutes are for logs alone.** If all wood burns faster, ten thin pieces are gone in about two minutes. The first night needs a new check after the change, wherever it burns logs.

## 2. {G[1][0]} ({n[1]})

These are built, but outside the crash world.

{tab(NX)}

## 3. {G[2][0]} ({n[2]})

I found no order that is still open for these. The lean-to is the one doubtful row.

{tab(NO)}

## The other 24 numbers that differ between two places

The index has 28. Four are in the tables above: the wind, the log, the big one and the oil can. In the other 24 the game does not break a decision of his.

| Number | Why it is not above |
|---|---|
"""+"\n".join(f"| {a} | {b} |" for a,b in OUT)+f"""

## How this was checked

`python -B build.py` stops if a named line does not hold the named text at `{B}`, if a quoted line is not in its source, or if a decided row of the index is missing here or comes twice. It does not check that my description of the code is right.
"""
open(H+"/SYS-DIFF-1.md","w",encoding="utf-8",newline="\n").write(md)
col=["#6fb98a","#dcb356","#8a97a3"]; e=html.escape
h="<meta charset=utf-8><style>body{margin:0;background:#14191e;color:#e8edf0;font:17px Arial;padding:36px}h1{font-size:34px;margin:0 0 6px}.s{color:#9aa7b0;margin-bottom:24px}.c{display:grid;grid-template-columns:1fr 1fr 1fr;gap:20px}.h{font-weight:700;font-size:21px;padding:12px 0;border-top:5px solid}.r{background:#222a31;padding:11px 14px;margin-bottom:8px}.r b{display:block;margin-bottom:4px}.r span{color:#aeb9c1;font-size:15px}.z{float:right;font-size:14px;color:#14191e;background:#c5ced5;padding:2px 8px;margin-left:10px}</style>"
h+=f"<h1>{len(rows)} decisions the game does not follow yet</h1><div class=s>Only decisions with a number. Read from the code, not played. The tag is a guess at the size of the mend.</div><div class=c>"
for (t,g),c in zip(G,col):
    h+=f"<div><div class=h style='border-color:{c}'>{e(t)}: {len(g)}</div>"+"".join(f"<div class=r><i class=z style='font-style:normal'>{r[8]}</i><b>{e(r[0])}</b><span>Today: {e(r[6].split('. ')[0].rstrip('.'))}.</span></div>" for r in g)+"</div>"
open(H+"/sys-diff-1.html","w",encoding="utf-8").write(h+"</div>")
print("holds",len(rows),n,[cnt(x) for x in(N,F,S)],len(want))
