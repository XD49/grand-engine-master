# Writes SHEET-INDEX-1.md, TABLES.md and sheet-index-1.html (the picture) from index.py
import subprocess,sys,os,html; sys.dont_write_bytecode=True
import index as I
from collections import Counter
T,C2=I.T,I.CODE2; assert not I.BAD,I.BAD; H=I.HERE
order=["World","Cold","Fire","Food","States","Player","Pack","Guns","Finds","Building","Crafting","Gear","Enemies","Tiers","Patrol","Sleeper","Raid","Raid curve","Watcher","Attention","The dead","Ice"]
ms=[I.DEC,I.LEAD,I.SYST,I.CODE,I.MISS]; c=Counter((t["table"],t["mark"]) for t in T); S=[sum(c[o,m] for o in order) for m in ms]
N=Counter(t["name"] for t in T); G=Counter(t["in_game"] for t in T); V={t["key"]:t["value"] for t in T}
nm2=sum(1 for d in C2 if d["named_on"]); X={d["key"]:d["value"] for d in C2}
# list 1: (what, one place, other place, which the index holds and why)
L1=[
("Wind on high ground","Decided: +0.05 m/s a metre from 20 to 50 m, then flat","The game: +3.3% each 10 m, up to double","Both rows, marked. The game waits for the decided one"),
("Thaw of the first sleeper","The crash world: 120 s","SwarmSleeper.cs and the siege scene: 180 s","120"),
("A log burns for","Decided: 7 minutes","The sheet's own rule today: about 57 minutes","7"),
("Rifle magazines he can carry","Decided: no cap, 6 in a place","The sheet: 6 in all, and 'not built'. It is built","No cap. The row `rifle.most_spare` goes"),
("Magazines at the sleeper","The sheet and the game: box of 10","A case stops filling him at 6","Both. They are two rules, but he can meet them as one"),
("When the big one comes","Tab Enemies: every 6th machine","Tab Raid curve: one after every 5 small","Both say the same. Keep one row, the Raid curve's"),
("Small machine: bite","A raid: 14","A patrol: 8","Both. Decided is one health and one bite time, and the game has that. The hurt is not decided"),
("Small machine: health","The sheet and the game: 20","The tier draft and SYS-VEHICLE-1: 40","20"),
("Machine bite, each tier","The sheet: x1.2, 'agreed'","The note of his six answers: not named","1.2 as the Lead's stand-in"),
("Number of tiers","Tab Tiers: 8","Decided 25 Dec: 4 biome tiers","No row. Tier 2 and up is left out here"),
("Set free from the light","Decided 23 Dec: 30 s behind rock, 60 s in trees","Raid levels: from level 1 he is free in 10 and 20 s","The falling rate, 2 and 1 a second. The times then hold from 60"),
("Attention when it has found him","SYS-WATCH-1 and the game: 60","Raid curve: level 1 starts at 20","Both. The curve's needs a yes first"),
("Waves of a raid","The game: 9 set waves","SYS-WATCH-1: 5 waves. Raid curve: by level","The game's and the curve's. SYS-WATCH-1's are out"),
("Price of the bench","SYS-GEAR-1 and SYS-COST-1: 12 sticks","CRAFT-1 and the crash world: 4 pieces of thin dead wood","Both rows. He is already asked"),
("How far the bench reaches","CRAFT-1: 5 m","The game: 4.5 m for logs, 2.8 m to use it","5"),
("Making a thing takes","CRAFT-1: 3 seconds","The game: at once","3"),
("Cloth at the crash","The plan: 4","The Level Designer's ask: 1","4"),
("A chute crate holds","SYS-FINDS-1: 1 magazine, 1 tin","SYS-SMALL-FINDS-1: 1 powder, 1 tin, 3 cloth","The later page"),
("The dead soldier's camp holds","SYS-FINDS-1: 1 rifle magazine, 2 matches, 1 cloth","SYS-SMALL-FINDS-1: 1 powder in its place","The later page"),
("Cold tin works for","SYS-FOOD-2: 90 s","The code: 45 s","45, what the code does"),
("Cold ration bar","SYS-FOOD-2: +1 a second for 90 s","The code: +1.5 for 75 s","The code's"),
("Hot ration bar","SYS-FOOD-2: +2 a second","The code: +1.5","1.5, the code's"),
("Cold officer's ration works for","SYS-FOOD-2: 240 s","The code: 120 s","120, what the code does"),
("Healing from cold food","SYS-STATE-1: 0.2 health a second","The code: 0.4, hot or cold","0.4"),
("Pond ice at the shore","SYS-ENV-1 and the ice playground: 6 cm","SYS-ENV-1 on the game's own scene: 7.5 cm","6"),
("Matches in one place","SYS-CARRY-1: 50","The loop's code: 20","50, the pack's own list"),
("The oil can holds","Decided: 10 litres","The older fire scene: 3 litres","10"),
("Sticks in one place","Decided: 50","The loop's code: 10","50"),
]
def tb(h,rows): return "| "+" | ".join(h)+" |\n|"+"---|"*len(h)+"\n"+"\n".join("| "+" | ".join(str(x) for x in r)+" |" for r in rows)
notgame=sum(1 for t in T if t["mark"]==I.DEC and t["in_game"]!="yes"); miss=[t for t in T if t["mark"]==I.MISS]
md=f"""# SHEET-INDEX-1: every number the balance sheet must hold

Paper only. No number was changed and the Google sheet was not touched. Tier 1 only. The code is read at `{I.B}`.

![Overview](sheet-index-1.png)

## Weak points first

1. **Only {S[0]} of {len(T)} numbers are the director's.** That counts rows, not decisions: the one-in-five rule fills three rows and the flashbang's price two. {S[1]+S[2]+S[3]} are stand-ins and {S[4]} do not exist at all.
2. **{S[3]} numbers were never anyone's decision.** They stand in the game's code and nobody has said yes to them. I count them as stand-ins and mark them apart.
3. **{notgame} of the director's {S[0]} are not in the crash world.** Some run in a playground only. The rest are not built.
4. **The game does not have the wind curve he decided.** It still uses an older rule. Before this job I had not seen that.
5. **{N['new']} names are my proposals.** The loader's list does not have them. The loader coder may rename them, but once.
6. **The list from the code is not complete.** It holds {len(C2)} numbers that I judge he can feel. The code has hundreds more, for pictures, sound and sizes of things.
7. **No page owns those {len(C2)}, but {nm2} are quoted on one.** I found those by reading and searching the Systems pages for words. Another page may still quote more of them.
8. **A test scene can hold its own value.** I give the value of the crash world's code. One scene has 2.5 for the weak spot, not 2.
9. **Nothing was run in Unity.** "In the game" means that the number is in the code or the settings of that version.

## How to read it

- [SHEET-INDEX-1.csv](SHEET-INDEX-1.csv) is the index. It has one row for each number, and the loader coder works from it.
- [TABLES.md](TABLES.md) shows the same rows as tables to read.
- [CODE-ONLY.csv](CODE-ONLY.csv) is the second short list, with file and line.

Each row has a table, key, value, unit, source page and mark. Four more columns help:

| Column | What it says |
|---|---|
| name | `on`: the loader's list has it today ({N['on']}). `tab`: on the sheet, but not in that list ({N['tab']}). `new`: on no tab, my name for it ({N['new']}) |
| mark | DECIDED, STAND-IN or MISSING. A stand-in says whose it is: the Lead's, Systems', or the game's code |
| words | His words, or the memory note or DECISIONS line. For a stand-in, what is decided about it and what is not |
| in_game | `yes`: in the code of the crash world. `playground`: runs only in a test scene. `no`: not built |

{tb(["Table","Decided","Lead's","Systems'","The code's","Missing","All"],[[o]+[c[o,m] or "" for m in ms]+[sum(c[o,m] for m in ms)] for o in order]+[["**All**"]+S+[len(T)]])}

## The {S[4]} numbers that are missing

{tb(["Key","What","What is known"],[[f"`{t['key']}`",t['what'],t['words']] for t in miss])}

## List 1: two places give it differently ({len(L1)})

{tb(["Number","One place","The other","What the index holds"],L1)}

**Names that clash:**

- "Hauler" is the name of two machines: the one that clears bodies, and the big one that carries gear.
- The rifle magazine is `rifle_mag` in the pack and `magazine` elsewhere.
- Cloth is called `scrap` in the code, and scrap metal is another thing.

## List 2: in the game's code, owned by no page ({len(C2)})

These stand in the game today. Nobody has chosen them. {nm2} are quoted on a page, which only repeats what the code does. The other {len(C2)-nm2} are on none that I found. The second patrol is there but switched off.

{tb(["Proposed key","What","Value","Unit","Where","Quoted on","Note"],[[f"`{d['key']}`",d['what'],d['value'],d['unit'],f"`{d['where'].split('/')[-1]}`",d['named_on'],d['note']] for d in C2])}

**Three that matter most, in my view:**

- **A wood wall holds {X['wall.health']} health and one machine takes {X['swarm.gnaw_s']} a second.** So one machine is through a wall in {X['wall.health']/X['swarm.gnaw_s']:g} seconds. Every building price stands on that.
- **A dead hunter's place is taken after {X['swarm.next_s']} seconds.** That sets how hard a siege presses, and the raid curve does not know it.
- **Under {X['health.limp_at']} health he walks at {X['health.limp_x']}, and under {X['health.crawl_at']} at {X['health.crawl_x']}.** The small machine bites {V['swarm.bite']}, so three bites already slow him down.

## Left out on purpose

- Vehicles, the rail and turrets, because they are outside tier 1.
- Tier 2 and up, except the three steps on the tab Tiers.
- Weapon modifiers' first shares of 19 December. CRAFT-1 and SYS-GEAR-1 do not use them.
- Costs that the sheet counts by itself. A counted number needs no row.
- Numbers of the land, which are the Level Designer's: size of the world, tiers and sub-biomes, bare fields up to 170 m, sleepers 30° apart, the small wreck at 80 to 110 m.
- Numbers for pictures, sound and the size of things.

## For the loader coder

- Take the rows with the name `on` first. They are what the loader reads today.
- An empty value means MISSING. Do not fill it with 0.
- `rifle.most_spare` has the value `no cap`. Do not load it as a number. The code still uses its own 6 to top him up at a case, and that is the row `crash.case_fills_to`.
- `att.look` is a formula, the same number as level 1. `big.every` repeats the Raid curve. Neither should become a second number to tune.

## Questions for the director

None that must be answered now. The {S[4]} missing ones come up with the pages that own them.

**For the Lead, one:** do the {len(C2)} numbers of list 2 go onto the sheet? My pick is yes, as a tab of their own, marked "nobody decided". The cost is {len(C2)} more rows for him to look past.

## How it was checked

`python -B index.py` stops if a key comes twice, a decided row has no source, a named note or page is missing, a quoted line is not on its page, or a value from the code differs from the code. For many page rows it also looks for the value on the page. It does not check that a memory note says the number. The Checker read all the decided rows against the notes. List 1 is written by hand. The rows that skip that search were copied by hand or come from the sheet's own scripts.
"""
open(H+"/SHEET-INDEX-1.md","w",encoding="utf-8",newline="\n").write(md)
t2="# SHEET-INDEX-1: the rows as tables\n\nMade by `build.py` from `index.py`. Do not edit by hand.\n"
for o in order:
    t2+=f"\n## {o}\n\n"+tb(["Key","Name","What","Value","Unit","Page","Mark","Words or note","In game"],[[f"`{t['key']}`",t["name"],t["what"],t["value"],t["unit"],t["page"].split("/")[-1],t["mark"],t["words"],t["in_game"]] for t in T if t["table"]==o])+"\n"
open(H+"/TABLES.md","w",encoding="utf-8",newline="\n").write(t2)
col=["#6fb98a","#d8b45a","#e0893a","#7d8b94","#e2665c"]; nm=["Decided by the director","The Lead's stand-in","Systems' stand-in","The game's code, nobody decided","Missing"]
mx=max(sum(c[o,m] for m in ms) for o in order); W=1130
bars="".join(f"<tr><td style='width:150px'>{o}<td style='width:50px;text-align:right'>{sum(c[o,m] for m in ms)}<td><div style='display:flex;gap:2px'>"+"".join(f"<div style='background:{col[i]};width:{c[o,m]/mx*W:.0f}px;height:26px;color:#10151a;font:bold 16px/26px Arial;text-align:center'>{c[o,m] if c[o,m]/mx*W>22 else ''}</div>" for i,m in enumerate(ms) if c[o,m])+"</div>" for o in order)
key="".join(f"<div class=c style='border-color:{col[i]}'><b style='font-size:40px'>{S[i]}</b><div class=t>{nm[i]}</div></div>" for i in range(5))
sys.path.insert(0,I.SYS+"/raid-tables-1")
src=open(I.SYS+"/raid-tables-1/pictures.py",encoding="utf-8").read(); css=src.split('CSS="""')[1].split('"""')[0]
open(H+"/sheet-index-1.html","w",encoding="utf-8").write(f"""{css}<h1>Who chose the {len(T)} numbers of the balance sheet</h1><div class=g style="margin:8px 0 22px">Tier 1. Counted from the pages and the code, not played. Another {len(C2)} numbers are in the code, and no page owns them.</div>
<div class=r>{key}</div><h2>Table by table</h2><table><tr><th>Table<th>All<th>Numbers by who chose them</tr>{bars}</table>""")
print(S,len(T),notgame,len(L1),len(C2),mx)
