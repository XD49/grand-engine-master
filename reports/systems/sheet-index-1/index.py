# SHEET-INDEX-1: one index of every number the balance sheet must hold (tier 1). No number is changed here.
#   python -B index.py      writes SHEET-INDEX-1.csv and tables.json, and stops if a value, page or note does not hold
import sys,os,re,csv,json,subprocess; sys.dont_write_bytecode=True
HERE=os.path.dirname(os.path.abspath(__file__)); SYS=os.path.dirname(HERE); os.chdir(SYS+"/sys-sheet-1"); sys.path[:0]=[SYS+"/sys-sheet-1"]
import data as D, att_plan as A, gear_plan as G, craft_plan as C, raid_plan as P
B="3c907c0f7"; ROOT="GrandEngine/Assets/_Survival/"; MEM=os.path.expanduser("~/.claude/projects/D--Game-Dev-Dopamine-Factory/memory/")
BAD=[]; T=[]; seen={}
DEC,LEAD,SYST,CODE,MISS="DECIDED","STAND-IN, Lead's","STAND-IN, Systems'","STAND-IN, the game's code","MISSING"
cache={}
def code(f):
    if f not in cache: cache[f]=subprocess.run(["git","show",f"{B}:{ROOT}{f}"],capture_output=True).stdout.decode("utf-8","replace")
    return cache[f]
def page(p):
    if p not in cache:
        f=os.path.join(SYS,p); cache[p]=open(f,encoding="utf-8").read() if os.path.exists(f) else None
    return cache[p]
def add(table,key,what,value,unit,src,mark,why="",name="new",game="",tok=None,frm=None):
    """name: on = the loader's list has it today, tab = on the sheet but not in the list, new = my proposed name. game: yes, playground, no"""
    if key in seen: BAD.append(f"twice: {key}")
    seen[key]=1
    if mark==DEC and not re.search(r"memory/|DECISIONS",why): BAD.append(f"no source: {key}")
    for m in re.findall(r"memory/([\w-]+)",why):
        if not os.path.exists(MEM+m+".md"): BAD.append(f"no note {m}: {key}")
    f=src.split(" ")[0]
    if f.endswith(".md"):
        t=page(f)
        if t is None: BAD.append(f"no page {f}: {key}")
        elif tok is not False and value not in ("",None):
            v=str(tok or value); v2=re.sub(r"(?<=\d)(?=(\d{3})+$)",",",v) if v.isdigit() else v
            if not re.search(r"(?<![\d.,])("+re.escape(v)+"|"+re.escape(v2)+r")(?!\d|[.,]\d)",t): BAD.append(f"{v} not on {f}: {key}")
    if frm:
        fl,pat=frm; m=re.search(pat,code(fl))
        if not m or float(m[1])!=float(value): BAD.append(f"code {fl} has {m and m[1]} not {value}: {key}")
    if (value in ("",None))!=(mark==MISS): BAD.append(f"mark and value: {key}")
    T.append(dict(table=table,key=key,name=name,what=what,value="" if value is None else value,unit=unit,page=src,mark=mark,words=why,in_game=game))
S1="sys-sheet-1/SYS-SHEET-1.md"
# ---------- 1. the rows the loader reads today
W={ # key: (mark, words)
"world.day_min":(LEAD,"DECISIONS: 'Game day = 30 minutes, 20 + 10 (the Lead's ruling)'"),
"world.night_min":(DEC,"'10 minutes night is okay', memory/story-v5-rebel-crash"),
"world.start_hour":(DEC,"Wakes at 20:00, memory/story-v5-rebel-crash"),
"world.day_air_c":(CODE,"Only the sum with the shift is decided: a flat day feels -6, memory/loop-play-verdict-12-19"),
"world.cold_shift_c":(CODE,"Only the sum with the day air is decided: a flat day feels -6, memory/loop-play-verdict-12-19"),
"cold.rate":(LEAD,"The Lead's order COLD-ZERO-1, memory/cold-zero-rule. The rule is the director's, this number is not"),
"cold.coat_c":(DEC,"A dead man's coat gives +3, memory/wreck-finds-decisions"),
"cold.clothes_c":(DEC,"Made clothes give +6, memory/loop-play-verdict-12-19"),
"fire.wood_lasts_x":(CODE,"The director's yes is for the 7-minute log (fire.log_min). This number follows from it and is not changed yet"),
"rifle.start_spare":(DEC,"'about two magazines' with the one in the gun, memory/story-v5-rebel-crash"),
"rifle.most_spare":(DEC,"No cap: 'as many as the stack can take', memory/magazines-in-the-pack. This row goes away as a limit. The code's 6 is now the row crash.case_fills_to"),
"crash.ammo_cases":(DEC,"The five cases stay, DECISIONS (24 Dec, ammo box row)"),
"clothes.cloth":(DEC,"The coat and 3 cloth, as built, memory/radar-and-charger-answers-12-25"),
"clothes.cloth_no_coat":(DEC,"Without the coat 6 cloth, DECISIONS (25 Dec)"),
"pack.most_injectors":(DEC,"Carry 2, memory/food-and-healing-system"),
"patrol.machines":(CODE,"He gave a range, 3 to 5 on the first night, memory/story-v5-rebel-crash. The 3 is the code's"),
"swarm.health":(CODE,"Decided is only that patrol and raid share one number, memory/board-answers-12-25-night. Not the 20"),
"swarm.bite_every_s":(CODE,"Decided is only that patrol and raid share one number, memory/board-answers-12-25-night. Not the 1.1"),
"sleeper.box_magazines":(CODE,"The box is decided, 'Yes, ammo box at the sleeper', memory/first-raid-verdict-12-20. The 10 is not"),
"raid.charger_wave":(CODE,"One charger in the first sieges is agreed, memory/balance-tiers-coop-decisions. Which wave is not"),
"sleeper.chargers":(DEC,"The first sieges send one, not two, memory/balance-tiers-coop-decisions"),
}
used={}
for f,k,l,h in ((x["name"],x["tab"],x,x["homes"]) for x in D.R):
    if not f: continue
    mk,why=W.get(f,(CODE,"")); used[f]=1
    add(k,f,l["what"],"no cap" if f=="rifle.most_spare" else l["today"],l["unit"],S1,mk,why or "In the game today. No page and no decision fixes it",name="on",game="yes",tok=False)
for n,w,u,v,h in D.CONST: add("Fire" if n[:4]=="wood" else "World",n,w,v,u,S1,CODE,"Read by the check only, so the sheet's formulas hold",name="on",game="yes",tok=False)
for i,(a,n) in enumerate(D.WAVE):
    add("Raid",f"raid.wave{i+1}_at_s",f"Wave {i+1} comes at",a,"seconds",S1,CODE,"The table of 20 December, before the levels. The Raid curve takes its place",name="on",game="yes",tok=False)
    add("Raid",f"raid.wave{i+1}_machines",f"Wave {i+1}: machines",n,"machines",S1,CODE,"As above",name="on",game="yes",tok=False)
for k in W:
    if k not in used: BAD.append("no such key "+k)
# ---------- 2. on the sheet, not in the list the loader reads
BR="sys-brute-1/SYS-BRUTE-1.md"; ap="First numbers on the page he approved on the board, 24 Dec. No word of his about this number"
plan={x["what"]:x["new"] for x in D.R if not x["name"]}
def pl(start): v=[b for a,b in plan.items() if a.startswith(start)]; assert len(v)==1,start; return v[0]
add("Guns","pack.magazines_per_slot","Magazines in one pack slot",pl("Magazines in one"),"magazines",S1,DEC,"'Agree to all.', memory/magazines-in-the-pack",name="tab",game="yes",tok=False,frm=(D.CW,r"magStack = (\d+)"))
add("Finds","crash.case_fills_to","A case fills him up to",pl("A case"),"magazines",S1,DEC,"'Agree to all.' Holding F takes more, memory/magazines-in-the-pack",name="tab",game="yes",tok=False,frm=(D.CW,r"spareMagsMax = (\d+)"))
for k,w,s,u,t in [("big.health_x","Big one: small machines it is worth","Big one (approved)","times",60),("big.eye_x","Big one: an eye hit counts","Big one: an eye","times",3),("big.speed_ms","Big one: speed","Big one: speed","m/s",2.6),("big.bite","Big one: bite","Big one: bite","health",28),("big.rear_s","Big one: rears up before a bite","Big one: rears","seconds",0.8),("big.gear_every","Big one: one in every ... carries gear","Big one: one in every","big ones",4)]:
    add("Enemies",k,w,pl(s),u,BR,SYST,ap,name="tab",game="no",tok=t)
add("Enemies","big.every","Big one: one machine in every",pl("Big one: one machine"),"machines",BR,DEC,"'One off that come in every 5 small swarm', memory/raid-fog-brute-drops. So every 6th",name="tab",game="no",tok=6)
add("Patrol","patrol.night_x","Patrols at night, times day",pl("Patrols at night"),"times",S1,SYST,"Only that there are more is decided, memory/night-siege-rule",name="tab",game="no",tok=False)
BT="'Yes, let's try this number first', memory/balance-tiers-coop-decisions"
add("Tiers","tier.health_x","Machine health, each tier",1.3,"times",S1,DEC,BT+". Agreed for six tiers",name="tab",game="no",tok=False)
add("Tiers","tier.bite_x","Machine bite, each tier",1.2,"times",S1,LEAD,"In the draft he answered, but not in his six answers, memory/balance-tiers-coop-decisions. The sheet calls it agreed",name="tab",game="no",tok=False)
add("Tiers","tier.gun_x","Damage, each gun step",1.7,"times",S1,DEC,"Gun steps in tiers 2, 4 and 6, 'Yes', memory/balance-tiers-coop-decisions",name="tab",game="no",tok=False)
# the raid curve
RCP="raid-tables-1/RAID-CURVE-2.md"; STC="Systems' stand-in from the page"
for (n,c),v in P.STAND.items():
    if isinstance(v,str): continue
    if n.startswith("raid.level"): s,w,u={2:("from","from this much attention","of 100"),3:("wave","machines in one wave","machines"),4:("gap_s","seconds between waves","seconds"),5:("alive","most alive at once","machines")}[c]; add("Raid curve",f"{n}_{s}",f"Level {n[-1]}: {w}",v,u,RCP,SYST,STC,name="tab",game="no",tok=False)
    elif n.startswith("raid.ring"):
        s,w,u={2:("from_m","starts this far from the start","m"),3:("small","the small machine comes (1 yes)",""),4:("big_after","small machines for each big one","machines"),5:("charger_every","the charger comes with every ... wave","wave")}[c]; d=(n,c) in P.DECIDED
        add("Raid curve",f"{n}_{s}",f"Ring {n[-1]}: {w}",v,u,RCP,DEC if d else SYST,"'One off that come in every 5 small swarm', memory/raid-fog-brute-drops" if d else STC,name="tab",game="no",tok=False)
    else: add("Raid curve",f"{n}_start",{"raise.siege1":"Sleeper siege, tier 1: starts at level","raise.siege2":"Sleeper siege, tier 2: starts at level","raise.daughter":"Entering a running daughter foundry: starts at level"}[n],v,"level",RCP if n!="raise.daughter" else "sys-daughter-1/SYS-DAUGHTER-1.md",SYST,"A big raid at once is decided, memory/story-holy-foundry. That it is level 4 is Systems'" if n=="raise.daughter" else "His example was that a later siege can start at 3. Which tier is Systems'" if n=="raise.siege2" else STC,name="tab",game="no",tok=False)
add("Raid curve","raise.explore_start","Exploring: starts at level",1,"level",RCP,DEC,"It starts at 1 and climbs the normal curve, 25 Dec, memory/raid-never-ends-escape-gym",name="tab",game="no",tok=False)
for k,w in [("raise.siege3_start","Sleeper siege, tier 3: starts at level"),("raise.factory_start","A running factory at home: starts at level"),("raise.shoot_start","Shooting a lot: starts at level")]: add("Raid curve",k,w,"","level",RCP,MISS,"Empty on the sheet",name="tab",game="no")
for k,w in [("raid.siege3_pace","Tier 3 and up: how fast the waves speed up while the core thaws"),("raid.ring3_from_m","Ring 3 and farther: where each starts, and what comes there")]: add("Raid curve",k,w,"","",RCP,MISS,"Nobody has put a number on it",game="no")
# attention and the dead
for n,pg in ((0,"raid-tables-1/ATTENTION-1.md"),(1,"raid-tables-1/THE-DEAD-1.md")):
    tab=[A.ATT,A.DEAD][n]
    for title,rows in A.T[tab]:
        for key,w,v,u,st,note in rows:
            if not key or re.fullmatch(r"m\d+",key): continue
            val={"=0.4*60":24}.get(v,v); 
            if v=="={level1}": val=20
            mk={"stand-in":SYST,"decided":DEC,"in the game":CODE}[st]
            why={"att.rock":"Wanted falls 30 s behind hard cover from 60, so 2 a second, memory/game-concept-12-23","att.trees":"60 s in trees or a blizzard from 60, so 1 a second, memory/game-concept-12-23"}.get(key,"On the Watcher page he approved, in the code" if st=="in the game" else "Systems' stand-in from the page")
            if key=="dead.most": mk,why=CODE,"The drawing limit. CORPSE-COUNT-1 has not counted what the machine can carry"
            if key=="att.look": why="The same number as level 1. A formula on the sheet, not a second number"
            add(tab,key,w,val,u,pg,mk,why,name="tab",game="yes" if st=="in the game" or key in("att.rock","att.trees","dead.most") else "no",tok=False)
add("Attention","att.factory","A running factory at home raises it by","","each minute","raid-tables-1/ATTENTION-1.md",MISS,"Progress, but also home. A question for the director",name="tab",game="no")
# crafting
CR="craft-1/CRAFT-1.md"; keys={r[-1]:r for r in C.REC if r[-1]}
for k,r in keys.items():
    ing=k in("sledge_log","sledge_reeds")
    add("Crafting","craft."+k,f"{r[1]}: {r[6]}",r[7],r[6],CR,CODE if ing else SYST,"In the game today" if ing else "That it needs one is decided, memory/game-concept-12-23. How many is Systems'" if k=="pick_part" else "The recipe is agreed, memory/wreck-finds-decisions. The Lead proposed 1 and 1" if k.startswith("mag_") else "Systems' price from SYS-PRICE-1",name="on" if 0 else "tab",game="yes" if ing else "no",tok=False)
add("Crafting","craft.seconds","Any recipe takes",3,"seconds",CR,SYST,"The game makes it at once today",name="tab",game="no",tok=False)
add("Crafting","craft.reach_m","The bench takes materials from the ground within",5,"m",CR,SYST,"The code has 4.5 m, for logs only",game="no",tok=5)
for k,w,v,u in [("small_one_in","Small machines: one part in every ... bodies",20,"bodies"),("small_count","Small machine: parts in that body",1,"parts"),("charger_one_in","Chargers: one part in every ... bodies",1,"bodies"),("charger_count","Charger: parts in that body",1,"parts"),("crash_metal","Metal in the crashed plane",8,"metal")]: add("Crafting","craft."+k,w,v,u,CR,SYST,"Systems' stand-in from the page",name="tab",game="no",tok=False)
# gear
GP="sys-gear-1/SYS-GEAR-1.md"; MAT=dict(cl="cloth",me="metal",po="powder",sm="small part",ch="charger part",gu="gun part",co="core",st="stick")
for i in G.ITEMS:
    for m,v in i["cost"].items():
        if v in (0,"") or isinstance(v,str): continue
        add("Gear",f"gear.{i['key']}_{MAT[m].replace(' ','_')}",f"{i['name']}: {MAT[m]}",v,MAT[m],GP,SYST,"Only if the suit is found torn, which he has not decided" if i["key"]=="suit" else "One core makes about four, memory/flashbang-escape-idea" if i["key"]=="flash" else "Systems' price. No price of gear is decided",name="tab",game="no",tok=False)
    if i["key"]=="flash": T[-1]["mark"]=DEC
add("Gear","gear.flash_makes","Flashbangs from one core",4,"flashbangs",GP,DEC,"'1 core = about 4 flashbangs', a number to tune, memory/flashbang-escape-idea",name="tab",game="no",tok=False)
add("Gear","gear.flash_carried","Flashbangs he carries, at most",2,"flashbangs",GP,DEC,"'max 2 flashbangs carried', memory/the-watcher-idea",game="no",tok=False)
add("Gear","gear.suit_c","Flight suit: warmer by",9,"°C",GP,SYST,"From SYS-FINDS-1. Not decided",name="tab",game="no",tok=9)
add("Gear","gear.lining_c","One lining piece: warmer by",1,"°C",GP,SYST,"Systems' stand-in",name="tab",game="no",tok=1)
add("Gear","gear.clothes_wind_ms","Made clothes keep out wind up to",2,"m/s",GP,DEC,"'Yes to both.', DECISIONS (24 Dec, card sys-wreck-3)",name="tab",game="no",tok=False)
add("Gear","gear.suit_wind_ms","The flight suit keeps out wind up to",4,"m/s",GP,DEC,"'Yes to both.', DECISIONS (24 Dec, card sys-wreck-3)",name="tab",game="no",tok=False)
for k,w,v,n in G.IN:
    if isinstance(v,str) or k=="cores": continue
    add("Gear","trip."+k,w,v,{"fail":"sieges","shot":"magazines","me":"metal","po":"powder","gu":"parts","cl0":"cloth"}[k],GP,SYST,n,name="tab",game="no",tok=False)
add("Gear","gear.binoculars","Binoculars: price","","",GP,MISS,"He asked for them after the sleeper play, memory/sleeper-play-1-12-24",game="no")
for k,w in [("gear.boss_reward","What each boss gives"),("gear.grade_share","How often each grade drops: normal, rare, special, unique"),("gear.modifier_size","How big a modifier on a found thing is, by grade"),("gear.modifier_count","How many modifiers each grade carries"),("gear.part_effect","What each machine's part does in a gun, in numbers")]: add("Gear",k,w,"","",GP,MISS,"The kind is decided, no number exists",game="no")
# ---------- 3. on pages, not on the sheet
g=lambda f,n:(f,r"(?<![\w])"+n+r"\s*[=:]\s*(-?\d*\.?\d+)")
DP="sys-daughter-1/SYS-DAUGHTER-1.md"
for r,v in ((1500,4),(2500,2),(4000,1)): add("The dead",f"dead.d_sends_{r}m",f"A daughter within {r:,} m of home: night attacks in eight nights",v,"attacks",DP,SYST,"The director asked for an open threat, no number",game="no",tok=v)
for k,w,v,u in [("dead.d_attack","One night attack: machines",3,"machines"),("dead.d_metal","A daughter's stock of metal, once",40,"metal"),("dead.scav_metal","A roaming pair carries",2,"metal"),("dead.safe_min","Loot is safe after a fight for at least",5,"minutes")]: add("The dead",k,w,v,u,DP,SYST,"Systems' stand-in from the page",game="no")
add("The dead","dead.d_makes","What each of the eight daughters makes, and how much","","",DP,MISS,"Asked in SYS-DAUGHTER-1",game="no")
# the Watcher
WP="sys-watch-1/SYS-WATCH-1.md"; WG="WatchGaze/WatchGazeSettings.cs"; ok="On the Watcher page he approved, in the code. No word of his about this number"
for k,w,v,u,f in [("turn_deg_s","Its light turns",15,"° a second","turnDegS"),("settle_s","It holds a place before the raid starts",5,"seconds","settleS"),("found_s","It must see him this long to find him",10,"seconds","foundAfterS"),("search_wide_m","Searching: light this wide",160,"m","searchWidthM"),("follow_ms","The light follows him at",2.3,"m/s","followMs"),("lost_stay_s","It stays where it lost him",5,"seconds","lostStayS"),("search_reach_m","It looks this far round that place",80,"m","searchReachM"),("search_ms","... at",10,"m/s","searchMs"),("relock_s","In the light again: caught after",3,"seconds","relockS"),("found_at","Attention when it has found him",60,"of 100","wantedFound"),("blind_s","A flashbang blinds it",10,"seconds","blindS"),("blind_rest_s","It cannot be blinded again for",20,"seconds","blindRestS")]:
    d={"follow_ms":(DEC,"He keeps it: running uphill does not outrun it, memory/first-gun-rifle-and-restart"),"blind_s":(SYST,"Decided only: longer than 2 s, memory/flashbang-escape-idea")}.get(k,(SYST,ok))
    add("Watcher","watch."+k,w,v,u,WP,d[0],d[1],game="yes",tok=False,frm=g(WG,f))
add("Watcher","watch.lock_wide_m","Locked on him: light this wide",12,"m",WP,DEC,"A 6 m radius pool, memory/the-watcher-idea",game="yes",frm=g(WG,"lockedWidthM"))
for k,w,v,u in [("scout.health","Scout: health",40,"health"),("scout.call_s","Scout: its call takes",8,"seconds"),("scout.hears_shot_m","Scout: hears a shot from",200,"m"),("scout.sees_fire_m","Scout: sees an open fire from",150,"m"),("scout.sees_him_m","Scout: sees him from",40,"m"),("scout.again_s","Scout: calls again after",20,"seconds"),("scout.raid_machines","Raid a scout calls on his home: machines",14,"machines"),("watch.shot_holds_s","A shot stops attention falling for",5,"seconds")]: add("Watcher",k,w,v,u,WP,SYST,"First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS",game="no")
add("Watcher","raid.leave_s","Machines with nobody in reach leave after",90,"seconds",WP,SYST,ok,game="yes",frm=g("Swarm/RaidClock.cs","leaveAfterS"))
add("Watcher","flash.stun_s","A flashbang stuns machines for",2,"seconds",WP,DEC,"'The flash stuns everyone 2 s', memory/flashbang-escape-idea",game="no")
add("Sleeper","core.blast_stun_s","The core's last pulse stuns for",2,"seconds",WP,DEC,"The same flash, memory/flashbang-escape-idea",game="yes",frm=g("Swarm/SwarmSleeper.cs","blastDownS"))
add("Sleeper","core.quiet_s","No wave after it for",10,"seconds",WP,SYST,ok,game="yes",frm=g("Swarm/SwarmSleeper.cs","blastQuietS"))
add("Sleeper","sleeper.apart_m","Sleepers lie apart from each other",150,"m","(no page)",LEAD,"The Lead's rule for seeds",game="yes",frm=g(D.CW,"sleeperApartM")); T[-1]["page"]="code only"
add("Sleeper","sleeper.first_m","The first sleeper lies this far from the crash",400,"m","sys-raid-day-3/SYS-RAID-DAY-3.md",DEC,"About 400 m, DECISIONS (24 Dec, LD-CRASH-4)",game="yes",tok=False)
add("Sleeper","sleeper.back_days","A raided sleeper comes back, elsewhere, after","","days","sys-gear-1/SYS-GEAR-1.md",MISS,"That they come back is decided, memory/sleepers-many-and-respawn",game="no")
# food and healing
F2="sys-food-2/SYS-FOOD-2.md"; FS="Food/FoodSettings.cs"; yes="His yes to the card, memory/food-and-healing-system"
def ff(n): return (FS,r"public float "+n+r" = (\d*\.?\d+)")
for k,w,v,u,f,m,why in [("injector.health","Injector gives",50,"health","injHealth",DEC,yes),("injector.over_s","... over",2.5,"seconds","injOverS",DEC,yes),("injector.wait_s","Before the next one",15,"seconds","injWaitS",DEC,yes),("injector.use_s","Using it takes",1,"seconds","injUseS",SYST,"From the page"),("heal.hurt_wait_s","After a hurt, fire and food heal nothing for",5,"seconds","hurtWaitS",DEC,yes),("heal.per_degree","Warmth heals, for each degree above 0",0.04,"health a second","warmPerDeg",SYST,"Only the rule is decided: none at 0 or colder"),("heal.most","... at most",1,"health a second","warmMax",SYST,"From the page"),("food.heal","Fed, he heals",0.4,"health a second","fedHealth",SYST,"From the page"),("food.eat_s","Eating takes",3,"seconds","eatS",SYST,"From the page"),("food.heat_s","Heating a tin at a fire takes",20,"seconds","heatS",SYST,"From the page")]:
    add("Food",k,w,v,u,F2,m,why,game="playground",tok=False,frm=ff(f))
fk=lambda i,n:(FS,r'id = "'+i+r'".*?\b'+n+r" = (\d*\.?\d+)f")
FV=dict(tin=("Tin",4,2,90,1,45),bar=("Ration bar",2,1.5,90,1.5,75),officer=("Officer's ration",4,2,240,1,120)); PV=dict(tin=(4,2,90,1,90),bar=(2,2,90,1,90),officer=(4,2,240,1,240))
for i,(n,*v) in FV.items():
    for (s,w,u,cn),x,y in zip([("hot_c","hot, warmer by","°C","hotC"),("hot_stamina","hot, stamina","a second","hotStamina"),("hot_s","hot, lasts","seconds","hotS"),("cold_stamina","cold, stamina","a second","coldStamina"),("cold_s","cold, lasts","seconds","coldS")],v,PV[i]):
        add("Food",f"food.{i}_{s}",f"{n}: {w}",x,u,F2,SYST if x==y else CODE,"From the page" if x==y else f"The page says {y}",game="playground",tok=False,frm=fk(i,cn))
# coal
CP="sys-coal-2/SYS-COAL-2.md"
add("Fire","fire.log_min","A log burns, in still air",7,"minutes",CP,DEC,"'yes', memory/fire-easy-juggling-hard (24 Dec). Not in the game",game="no")
add("Fire","coal.nights","A crate of coal lasts",3,"nights",CP,DEC,"'yes yes yes to both', DECISIONS (24 Dec, card sys-coal-2)",game="no",tok=False)
for k,w,v,u,t in [("coal.lumps","Lumps in a crate",20,"lumps",20),("coal.crate_min","A crate burns, in still air",100,"minutes",100),("coal.heat_x","Coal's heat, times wood's",1.2,"times",1.2)]: add("Fire",k,w,v,u,CP,SYST,"Hotter and longer than wood is decided, not how much, memory/fire-easy-juggling-hard",game="no",tok=t)
# states: stamina, wet, burning
SP="sys-state-1/SYS-STATE-1.md"; LN=D.LN
for k,w,v,u,f in [("burn.hp_s","Standing in a big fire takes",10,"health a second","fireBurnHpPerS"),("burn.from_kw","... from a fire of",3,"kW","fireBurnMinKw"),("burn.full_kw","... and in full at",8,"kW","fireBurnFullKw"),("burn.ember_hp_s","Standing on embers takes",1,"health a second","emberBurnHpPerS")]: add("States",k,w,v,u,SP,CODE,"In the game today, read by the page",game="yes",tok=v,frm=g(LN,f))
add("States","oil.burn_hp_s","Oiled and burning takes",8,"health a second",SP,SYST,"From the page",game="no"); add("States","oil.burn_s","... for",5,"seconds",SP,SYST,"From the page",game="no")
add("States","oil.wears_off_s","Oil wears off after",90,"seconds",SP,DEC,"'oil 90 s, water never washes it', memory/game-concept-12-23",game="no")
add("States","frost.drain_x","Frostbite: cold takes health faster, times",1.5,"times",SP,SYST,"From the page",game="no")
add("States","wet.chill_c","Soaked: feels colder by",15,"°C",SP,CODE,"In the ice playground",game="playground",frm=g("Loop/IcePlay/Settings/IceSettings.asset","wetChillC"))
add("States","move.dive_stamina","A dive costs",18,"stamina",SP,CODE,"In the game today, read by the page",game="yes",frm=g("Move/MoveAct.cs","diveStamina"))
# pack: weights and stacks out of the asset
KP="sys-carry-1/SYS-CARRY-1.md"; CA=code("Inventory/Resources/CarrySettings.asset")
def cs(n): return ("Inventory/Resources/CarrySettings.asset",r"(?m)^  "+n+r": (-?\d*\.?\d+)")
inv="'Yes to 40', memory/inventory-direction-12-16"; ov="Over 500 he is slow, top 600, climbing double, memory/inventory-direction-12-16"
add("Pack","pack.places","Places in the pack, besides the bar",30,"places",KP,DEC,inv,game="yes",frm=cs("packPlaces")); add("Pack","pack.bar","Places on the bar",10,"places",KP,DEC,inv,game="yes",frm=g("Loop/LoopSettings.cs","barSlots"))
add("Pack","pack.slow_from","Slow over this weight",500,"weight",KP,DEC,ov,game="playground",frm=cs("limitKg")); add("Pack","pack.top","Nothing more goes in over",600,"weight",KP,DEC,ov,game="playground",frm=cs("topKg")); add("Pack","pack.climb_x","Over the limit, climbing costs",2,"times",KP,DEC,ov,game="playground",tok=False,frm=cs("climbTimes")); add("Pack","pack.slow_x","Over the limit, walks at",0.6,"times",KP,SYST,"That he is slow is decided, not how slow",game="playground",tok=False,frm=cs("slowTimes"))
IDN=dict(burnt="light burnt piece",cobble="loose stone",scrap="cloth (called scrap)",tin="tin of food",bar="ration bar",officer="officer's ration",rifle_mag="rifle magazine",mag="light gun magazine",shell="launcher shell",stone="stone block",component="machine part",mg="machine gun",mg_belt="machine gun belt",mount="gun mount",axe="stone axe",core="core")
for i,kg,st in re.findall(r"- id: (\w+)\n    kg: ([\d.]+)\n    stack: (\d+)",CA):
    n=IDN.get(i,i.replace("_"," ")); n=n[0].upper()+n[1:]; kg=float(kg); kg=int(kg) if kg==int(kg) else kg
    if i=="rifle_mag": add("Pack",f"pack.{i}_weight",f"{n}: weight",kg,"weight",KP,SYST,"His scale, about 500, is decided. Each weight is Systems'",game="yes",tok=False); continue
    add("Pack",f"pack.{i}_weight",f"{n}: weight",kg,"weight",KP,SYST,"Decided only: metal and stone are heavy on purpose. Not this number" if i in("metal","stone") else "His scale, about 500, is decided. Each weight is Systems'",game="yes",tok=False)
    add("Pack",f"pack.{i}_stack",f"{n}: in one place",int(st),"in a place",KP,DEC if i=="stick" else SYST,"The Lead's first number, his yes, memory/wood-and-building-rules-12-18" if i=="stick" else "Systems' stand-in from the page",game="yes",tok=False)
# building and wood
BP="sys-cost-1/SYS-COST-1.md"; LS="Loop/LoopSettings.cs"; bc="DECISIONS (24 Dec, card sys-cost-1)"
GB="Loop/Grid/GridBuild.cs"
add("Building","build.wall_stick","Wood wall piece",3,"sticks",BP,DEC,"His answer to the card, "+bc,game="yes",frm=g(GB,"wallSticks")); add("Building","build.floor_stick","Floor or roof piece",2,"sticks",BP,DEC,"His answer to the card, "+bc,game="yes",frm=g(GB,"boxSticks")); add("Building","build.leanto_stick","Lean-to",24,"sticks",BP,DEC,"His answer to the card, "+bc,game="no")
add("Building","build.stairs_stick","Stairs",3,"sticks",BP,CODE,"The code's price, never asked",game="yes"); add("Building","build.stone_wall_block","Stone wall piece",3,"stone blocks",BP,SYST,"Not built",game="no")
add("Building","build.bench_stick","Bench: sticks, where the stick rules are on",12,"sticks",BP,CODE,"The price of the bench is an open question to him",game="playground",frm=g(LS,"benchSticks")); add("Building","build.bench_wood","Bench: thin dead wood, in the crash world",4,"pieces",CR,CODE,"The price of the bench is an open question to him",game="yes",frm=g(LS,"benchPieces"))
for k,w,v,u in [("campfire_stone","Campfire: loose stones",3,"stones"),("campfire_stick","Campfire: sticks",2,"sticks"),("campfire_kindling","Campfire: kindling",3,"kindling")]: add("Building","build."+k,w,v,u,BP,SYST,"From the page. The Lead wanted the campfire priced",game="no")
fd="memory/floor-and-structure-decisions-12-20"
add("Building","build.reach_m","A floor may hang out",3,"m","(memory)",DEC,"3 m cantilever, "+fd,game="yes",tok=False); T[-1]["page"]="memory note only"
WR="His yes to the Lead's first numbers, memory/wood-and-building-rules-12-18"
for k,w,v,u,f,m,why,p in [("wood.stick_per_m","Sticks from 1 m of log",8,"sticks","sticksPerM",DEC,WR,BP),("wood.kindling_per_stick","Kindling from one stick",3,"kindling","shaveKindling",DEC,WR,BP),("axe.strikes","A stone axe lasts",120,"strikes","axeDurability",CODE,"In the game today, read by the page",BP),("wood.big_tree_strikes","A big tree falls after",50,"strikes","bigFellStrikes",CODE,"In the game today, read by the page",BP)]: add("Building",k,w,v,u,p,m,why,game="yes",frm=g(LS,f))
add("Building","axe.cost_stick","A stone axe: sticks",1,"sticks",BP,CODE,"In the game today",game="yes",frm=g(LS,"axeSticks")); add("Building","axe.cost_stone","A stone axe: stones",1,"stones",BP,CODE,"In the game today",game="yes",frm=g(LS,"axeStones"))
# cold with height
HP="sys-cold-gate-1/SYS-COLD-GATE-1.md"; wc="His answer to card sys-cold-gate-1, DECISIONS (24 Dec)"
OS="One/Settings/OneSnowSettings.asset"; add("World","height.c_per_m","Colder for each metre up",0.06,"°C","sys-climb-1/SYS-CLIMB-1.md",CODE,"In the game today, read by the page. The code says he agreed to this scale, but I found no note of it",game="yes")
add("World","height.wind_from_m","Wind grows from this high over the valley floor",20,"m",HP,DEC,wc+". The game still has another rule",game="no"); add("World","height.wind_per_m","... by, each metre",0.05,"m/s",HP,DEC,wc+". The game still has another rule",game="no"); add("World","height.wind_to_m","... up to",50,"m",HP,DEC,wc+". The game still has another rule",game="no")
add("World","height.wind_now_share","Today's rule: the wind grows, each 10 m up, by",0.033,"share","sys-climb-1/SYS-CLIMB-1.md",CODE,"The decided curve takes its place. Until then this is what he feels",game="yes",tok=False,frm=(OS,r"windPer10m: ([\d.]+)"))
add("World","height.wind_most_x","Today's rule: the wind grows to at most",2,"times","code only",CODE,"Goes away with today's rule",game="yes",frm=(OS,r"windMaxGain: ([\d.]+)"))
EV="sys-env-1/SYS-ENV-1.md"; RW="memory/realistic-world-free-player"
add("States","stone.big_health","A big falling stone takes",60,"health",EV,DEC,"60 of 100, "+RW,game="no"); add("States","oil.can_l","The oil can holds",10,"litres",EV,DEC,RW,game="no",tok=False)
add("Enemies","swarm.climb_m","Machines climb over a wall up to",1.5,"m","code only",DEC,"'Left loose for now', DECISIONS and memory/enemy-must-be-aggressive",game="yes",frm=g("Swarm/SwarmRig.cs","climbWallM"))
add("Watcher","watch.sight_m","While he is watched, he sees about",60,"m","code only",DEC,"A try behind a switch, his to tune, memory/raid-fog-brute-drops. Built on the branch survival/raidlight-1, not joined",game="no"); T[-1]["page"]="memory note only"
# falls, movement he has decided
add("Player","fall.at_2m","A fall of 2 m takes",10,"health","(memory)",DEC,fd,game="yes",tok=False,frm=g("Move/MoveSettings.cs","hurtAt2M")); T[-1]["page"]="memory note only"
add("Player","fall.per_m","Each metre more takes",10,"health","(memory)",LEAD,"DECISIONS names it the Lead's number",game="yes",tok=False,frm=g("Move/MoveSettings.cs","hurtPerM")); T[-1]["page"]="memory note only"
add("Player","jump.high_m","Jump: height",0.51,"m","(memory)",DEC,"'try add just more air time first', memory/climb-play-verdict-12-22",game="yes",tok=False,frm=g("Move/MoveAct.cs","jumpM")); T[-1]["page"]="memory note only"
add("Player","climb.bare_deg","Bare hands climb up to",60,"°","sys-climb-1/SYS-CLIMB-1.md",DEC,"memory/free-climb-by-gear",game="yes",frm=(("Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset"),r"(?m)^  bareTo: ([\d.]+)"))
# ice
IP="sys-env-1/SYS-ENV-1.md"; IA="Loop/IcePlay/Settings/IceSettings.asset"
for k,w,v,u,f in [("ice.edge_cm","Pond ice at the shore",6,"cm","edgeCm"),("ice.middle_cm","Pond ice in the middle",30,"cm","middleCm"),("ice.river_cm","River ice",15,"cm","riverCm"),("ice.man_empty","He weighs on the ice, pack empty",80,"kg","emptyKg"),("ice.man_full","... and more with a full pack",100,"kg","fullPackKg"),("ice.small_machine","A small machine weighs",60,"kg","machineKg"),("ice.charger","The charger weighs",2000,"kg","breakerKg")]: add("Ice",k,w,v,u,IP,SYST,"From the page",game="playground",frm=(IA,r"(?m)^  "+f+r": ([\d.]+)"))
add("Ice","ice.patch_m","Weight adds up over",8,"m",IP,DEC,"Replaces 2 m, DECISIONS (24 Dec, card sys-env-1-ice)",game="playground",frm=(IA,r"(?m)^  patchM: ([\d.]+)"))
# finds
FP="sys-finds-1/SYS-FINDS-1.md"; F3="sys-small-finds-1/SYS-SMALL-FINDS-1.md"
add("Finds","wreck1.wood","The small wreck: pieces of wood",10,"pieces",FP,DEC,"The small wreck with ten pieces of wood is approved, DECISIONS (24 Dec)",game="no",tok="10|ten" if 0 else False)
for k,w,v,u in [("wreck1.metal","The small wreck: metal",40,"metal"),("wreck1.matches","The small wreck: matches",2,"matches"),("wreck1.powder","The small wreck: powder",2,"powder"),("wreck1.injector","The small wreck: injectors",1,"injectors"),("wreck1.ration","The small wreck: officer's rations",1,"rations")]: add("Finds",k,w,v,u,FP,SYST,"From the page",game="no",tok=False)
for k,w,v,u in [("chute.powder","Chute crate: powder",1,"powder"),("chute.tin","Chute crate: tins",1,"tins"),("chute.cloth","Chute crate: cloth",3,"cloth"),("camp.powder","Dead soldier's camp: powder",1,"powder"),("camp.matches","Dead soldier's camp: matches",2,"matches"),("camp.cloth","Dead soldier's camp: cloth",1,"cloth"),("tree.burnt_stick","A burnt tree: sticks",12,"sticks"),("pond.reeds","A pond: reeds",6,"reeds"),("rock.stones","A rock: loose stones",3,"stones")]: add("Finds",k,w,v,u,F3,SYST,"From the later page of two",game="no",tok=False)
add("Finds","crash.cloth","Cloth at the crash, planned",4,"cloth",GP,SYST,"The Level Designer has asked for 1",game="no",tok=False) if "trip.cl0" not in seen else None
# ---------- list 2 of 2: in the code, on no page
CODEROWS=[ # key, what, value, unit, file, field, why it matters, reach
("rifle.weak_x","A hit on the weak spot counts",2,"times",D.GUN,"weakX","He fights with it today",""),
("rifle.spread_deg","Rifle: spread of the first shot",0.5,"°",D.GUN,"rifleSpreadDeg","",""),("rifle.bloom_deg","... each shot adds",0.25,"°",D.GUN,"rifleBloomPerShot","",""),("rifle.bloom_most_deg","... at most",4,"°",D.GUN,"rifleBloomMaxDeg","",""),
("gun.range_m","A round reaches",90,"m",D.GUN,"rangeM","",""),("axe.reach_m","Axe: reach",2.6,"m",D.GUN,"axeReachM","SYS-COST-1 names 2.6 for something else",""),("axe.swing_s","Axe: one swing",1.5,"seconds",D.GUN,"axeSwingS","",""),
("stamina.run_s","Running takes",1.667,"stamina a second","Move/Settings/MoveSettings.asset","runDrainPerS","60 s of running from full",""),
("stamina.rest_s","Standing gives back",5,"stamina a second","Move/Settings/MoveSettings.asset","refillRest","",""),("stamina.walk_s","Walking gives back",2,"stamina a second","Move/Settings/MoveSettings.asset","refillMoving","",""),("stamina.wait_s","... but first waits",2,"seconds","Move/Settings/MoveSettings.asset","refillDelayS","",""),
("stamina.again_at","Out of breath until",30,"stamina","Move/Settings/MoveSettings.asset","recoverAt","The white mark on the glass is approved at 30",""),("stamina.swing","A work swing takes",2.25,"stamina","Move/Settings/MoveSettings.asset","swingCost","",""),("stamina.strike","A strike on a tree takes",2,"stamina","Loop/Settings/LoopSettings.asset","staminaPerStrike","",""),("stamina.fire_x","Near a fire it comes back",2,"times","Move/Settings/MoveSettings.asset","fireRefillMul","",""),
("climb.hold_s","Hanging on a wall takes",2,"stamina a second","Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset","drainHold","SYS-CLIMB-1 has the changes, not this start number",""),("climb.move_s","Climbing takes",6.5,"stamina a second","Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset","drainMove","As above",""),("climb.leap","A leap on the wall takes",12,"stamina","Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset","lungeCost","",""),
("health.limp_at","Under this health he goes slower",60,"health",D.LN,"stumbleHealth","",""),("health.limp_x","... at",0.7,"times",D.LN,"freezeSpeed","",""),("health.crawl_at","Under this health he hardly moves",25,"health",D.LN,"crawlHealth","",""),("health.crawl_x","... at",0.3,"times",D.LN,"collapseSpeed","",""),("cold.shiver_at","He shivers, and aims worse, under",45,"warmth",D.LN,"shiverAt","",""),
("wall.health","A wood wall holds",60,"health",GB,"wallHp","With the next row: one machine is through in 10 s",""),("swarm.gnaw_s","One machine takes from a wall",6,"health a second",D.LIFE,"gnawDps","",""),
("swarm.reach_m","A machine bites from",1.35,"m",D.LIFE,"meleeM","",""),("swarm.next_s","A dead hunter's place is taken after",1.5,"seconds",D.LIFE,"refillS","How fast the pressure comes back",""),("swarm.to_fire","Machines that do not hunt: share that go for his fire",0.45,"share",D.LIFE,"fireW","",""),("swarm.to_wall","... for his walls",0.35,"share",D.LIFE,"wallW","",""),("swarm.to_guard","... that guard the core",0.2,"share",D.LIFE,"guardW","",""),
("charger.sees_from_m","Charger: charges from",20,"m",D.BR,"chargeFromM","",""),("charger.runs_m","Charger: runs at most",34,"m",D.BR,"chargeM","",""),("charger.rest_s","Charger: open after a miss for",2.2,"seconds",D.BR,"recoverS","His time to shoot the core",""),("charger.stun_s","Charger: open after hitting a wall or rock for",2.5,"seconds",D.BR,"stunS","As above",""),("charger.down_s","He lies on the ground after its hit for",1.8,"seconds",D.BR,"downS","",""),
("core.blast_kill_m","The last pulse kills within",8,"m",D.SL if hasattr(D,"SL") else "Swarm/SwarmSleeper.cs","blastKillM","",""),("core.blast_push_m","... and throws within",16,"m","Swarm/SwarmSleeper.cs","blastPushM","",""),
("patrol2.hour","Second patrol comes at",22.5,"clock hour",D.CW,"patrol2Hour","Switched off in the code, so he does not meet it today",""),("patrol2.machines","Second patrol: machines",7,"machines",D.CW,"patrol2N","Switched off. His word for the first night is 3 to 5",""),("patrol.last_hour","No patrol comes after",23.5,"clock hour",D.CW,"noSpawnAfterHour","Nothing attacks after midnight is decided",""),
("search.hold_s","Searching a body takes",1.5,"seconds",D.CW,"searchHoldS","",""),("wood.fist_x","Bare hands on a thin tree, times the axe's time",3,"times",LS,"fistAxeTimeX","",""),("sledge.logs","A sledge takes",4,"logs",LS,"sledgeCap","SYS-CARRY-1 says 4 loads",""),
]
def rep(ks,p,t): return {k:(p,t) for k in ks.split()}
NAMED={**rep("health.limp_at health.limp_x health.crawl_at health.crawl_x","sys-wreck-3/SYS-WRECK-3.md","Under 60 health he has 0.7 of his speed, under 25 only 0.3"),**rep("core.blast_kill_m core.blast_push_m","sys-raid-day-1/SYS-RAID-DAY-1.md","kills everything within 8 m and throws the rest within 16 m"),
**rep("climb.hold_s","sys-carry-1/FIRST-TABLE.md","Holding still, a second | 2 |"),**rep("climb.move_s","sys-carry-1/FIRST-TABLE.md","Moving, a second | 6.5 |"),**rep("climb.leap","sys-carry-1/FIRST-TABLE.md","or a push-off | 12 |"),
**rep("stamina.swing axe.swing_s","sys-cost-1/SYS-COST-1.md","A strike takes 1.5 s and 2.25 of 100 stamina"),**rep("search.hold_s","sys-wreck-1/SYS-WRECK-1.md","search 1.5 s"),**rep("charger.runs_m","sys-vehicle-1/SYS-VEHICLE-1.md","12 m/s for 34 m"),
**rep("stamina.rest_s stamina.wait_s","sys-climb-1/SYS-CLIMB-1.md","5 stamina a second, after 2 seconds"),**rep("stamina.fire_x","sys-state-1/SYS-STATE-1.md","Stamina comes back twice as fast"),**rep("stamina.again_at","sys-state-1/SYS-STATE-1.md","Empty until 30"),**rep("stamina.run_s","sys-food-1/SYS-FOOD-1.md","A run costs 1.7 stamina a second"),
**rep("rifle.weak_x","sys-finds-2/SYS-FINDS-2.md","Hit in the eye | x2"),**rep("sledge.logs","sys-carry-1/SYS-CARRY-1.md","Today it takes 4 logs only"),**rep("cold.shiver_at","sys-wreck-5/SYS-WRECK-5.md","First shiver** (warmth 45)"),**rep("patrol.last_hour","sys-sheet-1/START-HOUR.md","from 23:30 on")}
for k,(p_,t_) in NAMED.items():
    if t_ not in (page(p_) or ""): BAD.append(f"not on {p_}: {k}")
CODE2=[]
names="\n".join(open(os.path.join(r,f),encoding="utf-8").read() for r,_,fs in os.walk(SYS) for f in fs if f.endswith(".md") and "sheet-index-1" not in r)
for k,w,v,u,f,n,why,_ in CODEROWS:
    m=re.search(r"(?<![\w])"+n+r"\s*[=:]\s*(-?\d*\.?\d+)",code(f))
    if not m or float(m[1])!=float(v): BAD.append(f"code {f} {n}: {m and m[1]} not {v}")
    if re.search(r"\b"+n+r"\b",names): print("named on a page:",n)
    if k in seen: BAD.append("twice "+k)
    seen[k]=1; ln=code(f)[:m.start(1)].count("\n")+1 if m else 0; CODE2.append(dict(key=k,what=w,value=v,unit=u,where=f"{f}:{ln}",field=n,named_on=NAMED.get(k,("",))[0].split("/")[-1],note=why))
if __name__=="__main__":
    print("\n".join(BAD) or "all rows hold")
    order=["World","Cold","Fire","Food","States","Player","Pack","Guns","Finds","Building","Crafting","Gear","Enemies","Tiers","Patrol","Sleeper","Raid","Raid curve","Watcher","Attention","The dead","Ice"]
    assert not set(t["table"] for t in T)-set(order),set(t["table"] for t in T)-set(order)
    T.sort(key=lambda t:order.index(t["table"]))
    w=csv.DictWriter(open(HERE+"/SHEET-INDEX-1.csv","w",newline="",encoding="utf-8-sig"),list(T[0])); w.writeheader(); w.writerows(T)
    w=csv.DictWriter(open(HERE+"/CODE-ONLY.csv","w",newline="",encoding="utf-8-sig"),list(CODE2[0])); w.writeheader(); w.writerows(CODE2)
    from collections import Counter
    c=Counter((t["table"],t["mark"]) for t in T); ms=[DEC,LEAD,SYST,CODE,MISS]
    for o in order: print(o,[c[o,m] for m in ms])
    print("sum",[sum(c[o,m] for o in order) for m in ms],len(T),Counter(t["name"] for t in T),Counter(t["in_game"] for t in T),len(CODE2)); sys.exit(bool(BAD))
