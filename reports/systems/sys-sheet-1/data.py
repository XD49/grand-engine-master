# SYS-SHEET-1: every number of the sheet, where it lives in the game, and how to find it there again. Used by build.py and check_drift.py.
COMMIT="1f88dd04e"; ROOT="GrandEngine/Assets/_Survival/"
LN="Loop/Settings/LoopNight.asset"; ND="FireScene/Settings/NightDaySettings.asset"; NS="FireScene/Night/NightSettings.cs"; CW="CrashWatch/CrashWatchSettings.cs"; SC="LoopScene/Scenes/Survival_Loop.unity"
WF="Fire/WoodFire.cs"; GUN="Loop/GunPlay/LoopGun.cs"; ICE="Loop/IcePlay/Scenes/Survival_IcePlay.unity"; FR="Swarm/FirstRaid.cs"; RIG="Swarm/SwarmRig.cs"; LIFE="Swarm/SwarmLife.cs"; BR="Swarm/SwarmBreaker.cs"; SL="Swarm/SwarmSleeper.cs"; RC="Swarm/RaidClock.cs"; PAT="CrashWatch/CrashWatchPatrol.cs"; FD="Camp/FrozenDead.cs"; WS="Camp/WindShelter.cs"; MV="Move/Settings/MoveSettings.asset"; OSN="One/Settings/OneSnowSettings.asset"; SIE="Loop/Siege/Scenes/Survival_SiegePlay.unity"; TIER="/tools/balance/tiersim/tiers_draft1.json"; COLD="Fire/Cold.cs"
N=r"(-?\d*\.?\d+)"
def cs(f): return r"\b%s\s*=\s*%s"%(f,N)                 # a C# start value
def ya(f): return r"(?m)^\s*%s:\s*%s"%(f,N)               # a value saved in an asset or a scene
def v2(f,i): return r"\b%s\s*=\s*new Vector2(?:Int)?\(%s"%(f,(r"[^,]*,\s*" if i else "")+N)
def arr(f,i): return r"\b%s\s*=\s*\{\s*"%f+r"(?:[-\d.]+f?,\s*){%d}"%i+N
NO="The play build does not use it"
# tab, name in the game, what it is, unit, today, approved or stand-in, lowest, highest, [(file, pattern, used, why)], note
R=[]
def r(tab,name,what,unit,today,lo,hi,home,note="",new=None,more=()):
    R.append(dict(tab=tab,name=name,what=what,unit=unit,today=today,new=new,lo=lo,hi=hi,note=note,homes=([(home[0],home[1],True,"This one counts")] if home else [])+list(more)))
OD="One/Settings/OneDaySettings.asset"
r("World","world.day_min","Length of the day","minutes",20,1,120,(ND,ya("dayMin")),more=[(OD,ya("dayMin"),False,"An unused copy"),("One/DayClock.cs",cs("dayMin"),False,"Start value, overwritten")])
r("World","world.night_min","Length of the night","minutes",10,1,60,(ND,ya("nightMin")),more=[(OD,ya("nightMin"),False,"An unused copy"),("One/DayClock.cs",cs("nightMin"),False,"Start value, overwritten")])
r("World","world.turn_min","Light turns at dusk and dawn over","minutes",2,0.1,10,(ND,ya("turnMin")),more=[(OD,ya("turnMin"),False,"An unused copy")])
r("World","world.start_hour","The sleeper play starts at","clock hour",20,19,21,("CrashWatch/Resources/CrashWatch/CrashWatchSettings.asset",ya("startHour")),"A safety limit, not a balance choice. Outside 19 to 21 the crash fires go out at the wrong hours. For a wider range the game must first count day hours and night hours right when it lays the fires, and move their hours with the start.",more=[(CW,cs("startHour"),False,"Start value, same")])
r("World","world.day_air_c","Air by day, before the cold shift","°C",0.5,-40,20,(LN,ya("dayAirC")),more=[(NS,cs("dayAirC"),False,"Start value, overwritten"),(ND,ya("dayC"),False,"The day clock's own air, moved away by the line above"),(OD,ya("dayC"),False,"An unused copy")])
r("World","world.dusk_air_c","Air at dusk, before the cold shift","°C",-4,-60,20,(LN,ya("nightDuskC")),more=[(NS,cs("nightDuskC"),False,"Start value, same")])
r("World","world.dawn_air_c","Air at the coldest hour, before the cold shift","°C",-14,-60,20,(LN,ya("nightDawnC")),more=[(NS,cs("nightDawnC"),False,"Start value, same"),(LN,ya("nightAirC"),False,"Off while the night gets colder hour by hour"),(ND,ya("nightC"),False,"The day clock's own air, moved away"),(OD,ya("nightC"),False,"An unused copy")])
r("World","world.cold_shift_c","The whole world is colder by","°C",-6.5,-30,10,(FD,cs("coldShiftC")))
r("World","world.wind_day_ms","Wind by day","m/s",1.2,0,12,(LN,ya("windMs")),more=[(NS,cs("windMs"),False,"Start value, overwritten")])
r("World","world.wind_dusk_ms","Wind at dusk","m/s",0.5,0,12,(NS,cs("duskWindMs")))
r("World","world.wind_night_ms","Wind at night","m/s",6,0,12,(NS,cs("nightWindMs")))
r("World","world.dusk_calm_min","The evening stays calm for","minutes",3,0,20,(NS,cs("duskCalmMin")),"Counted from the moment it is dark, not from 19:00.")
r("Cold","cold.rate","Warmth lost each second for each degree under 0","points",0.104,0.01,1,(LN,ya("zeroK")),"The same rate brings it back above 0.",more=[(SC,ya("zeroK"),False,"Same value, overwritten"),(COLD,cs("zeroK"),False,"Start value, same"),("FireScene/Settings/NightSettings.asset",ya("zeroK"),False,NO),("Loop/IcePlay/Settings/IceNight.asset",ya("zeroK"),False,NO),(ICE,ya("zeroK"),False,"An old test scene. Eight more test scenes save the same 0.104")])
r("Cold","cold.health_drain_x","At warmth 0, health falls this many times as fast","times",1.5,0.1,10,(LN,ya("healthDrainX")),more=[(SC,ya("healthDrainX"),False,"Same value, overwritten"),(NS,cs("healthDrainX"),False,"Start value, overwritten")])
r("Cold","cold.health_back","Health that comes back each second","points",0.67,0,20,(LN,ya("healthBackPerS")),more=[(SC,ya("healthBackPerS"),False,"Same value, overwritten")])
r("Cold","cold.health_back_from","... only when warmth is at least","points",50,0,100,(LN,ya("healthBackFromW")),more=[(SC,ya("healthBackFromW"),False,"Same value, overwritten")])
r("Cold","cold.coat_c","A dead man's coat","°C",3,0,30,(CW,cs("coatC")),"Not on top of the made clothes.")
r("Cold","cold.clothes_c","The clothes he makes","°C",6,0,30,(FD,cs("clothesC")))
r("Cold","cold.wall_stops","Full walls stop this share of the wind","share",0.85,0,1,(OSN,ya("shelterCut")),more=[("Snow/Settings/SnowTestSettings.asset",ya("shelterCut"),False,NO)])
r("Cold","cold.wake_warmth","After death he wakes with warmth","points",30,1,100,(LN,ya("wakeWarmth")),more=[(SC,ya("wakeWarmth"),False,"Same value, overwritten")])
r("Cold","cold.wake_health","After death he wakes with health","points",50,1,100,(LN,ya("wakeHealth")),more=[(SC,ya("wakeHealth"),False,"Same value, overwritten")])
r("Fire","fire.burn_speed","Wood burns this many times real speed","times",3,0.1,60,(SC,ya("burnSpeed")),more=[(WF,cs("burnSpeed"),False,"Start value, same")])
r("Fire","fire.wood_lasts_x","... and then lasts this many times longer","times",3,0.05,20,("Camp/CampSettings.cs",cs("fuelLastsMul")),"The approved 7 minutes for a log would need the blue number here. It shortens thin wood by the same share.",new="={fire.wood_lasts_x}*{log.approved}/{check.log_flame_still_min}",more=[(WF,cs("fuelLastsMul"),False,"Start value, overwritten"),(ICE,ya("fuelLastsMul"),False,"An old test scene. Three more save the same 1")])
r("Fire","fire.life_s","A piece 1 cm thick, in real life","seconds",120,1,2000,(SC,ya("lifeS")),more=[(WF,cs("lifeS"),False,"Start value, same")])
r("Fire","fire.life_pow","Thicker wood lasts longer by thickness to the power","",1.6,0.5,3,(SC,ya("lifePow")),more=[(WF,cs("lifePow"),False,"Start value, same")])
r("Fire","fire.ember_share","The flame ends when this share of the wood is left","share",0.15,0.03,0.9,(SC,ya("emberShare")),more=[(WF,cs("emberShare"),False,"Start value, same")])
r("Fire","fire.ember_life_share","Embers last this share of the piece's life","share",0.3,0.01,3,(SC,ya("emberLifeShare")),more=[(WF,cs("emberLifeShare"),False,"Start value, same")])
r("Fire","fire.wind_eats","Each m/s of wind burns wood faster by","share",0.25,0,2,(WS,cs("eatPerMs")),more=[(WF,cs("windEatPerMs"),False,"Start value, overwritten"),(ICE,ya("windEatPerMs"),False,"An old test scene. Three more save the same 0")])
r("Fire","fire.wind_heat_ms","Wind at which a fire's felt heat is down to 37%","m/s",6.2,0.5,50,(WS,cs("heatFallMs")))
r("Fire","fire.warm_edge_m","Warm circle of the smallest fire","m",2.4,0,20,(WF,v2("warmEdgeM",0)))
r("Fire","fire.warm_edge_per_kw","... and wider with the root of its strength (kW), times","m",0.74,0,10,(WF,v2("warmEdgeM",1)))
r("Guns","rifle.damage","Damage of one round","health",10,1,500,(GUN,cs("rifleDamage")),more=[(ICE,ya("rifleDamage"),False,"An old test scene")])
r("Guns","rifle.rounds_per_s","Rounds a second","rounds",10,0.5,30,(GUN,cs("rifleRps")))
r("Guns","rifle.magazine","Rounds in a magazine","rounds",45,1,200,(GUN,cs("rifleMag")),more=[(ICE,ya("rifleMag"),False,"An old test scene")])
r("Guns","rifle.reload_s","Reload","seconds",2,0.2,10,(GUN,cs("rifleReloadS")))
r("Guns","rifle.start_spare","Spare magazines that come with the rifle","magazines",1,0,50,(CW,cs("startSpareMags")),more=[(GUN,cs("rifleSpareStart"),False,"Start value, overwritten"),(ICE,ya("rifleSpareStart"),False,"An old test scene")])
r("Guns","rifle.most_spare","The most spare magazines he carries","magazines",6,1,99,(CW,cs("spareMagsMax")),"Approved: no cap. The slot size below takes its place, so this row goes away then.",more=[(GUN,cs("rifleSpareMax"),False,"Overwritten every frame"),(FR,cs("rifleSpare"),False,"The siege scene only"),(ICE,ya("rifleSpareMax"),False,"An old test scene")])
r("Guns",None,"Magazines in one pack slot","magazines",None,1,50,None,"Approved, not built.",new=6)
r("Guns","axe.damage","Axe, one hit","health",30,1,500,(GUN,cs("axeDmg")))
r("Finds","crash.ammo_cases","Ammo cases at the crash","cases",5,0,5,(CW,"@count:FindModel.AmmoCase, at"),"In the game this is a list of places. It has five places, so 5 is the most until a coder adds a place.")
r("Finds","crash.case_magazines","Magazines in one case","magazines",1,0,20,(CW,"@case"),"In the game it is a word in a list, not a number.")
r("Finds",None,"A case fills him up to","magazines",None,0,50,None,"Approved, not built. If he holds F he takes more.",new=6)
r("Finds","sleeper.box_magazines","Magazines in the box at a sleeper","magazines",10,0,99,(PAT,cs("BoxFullMags")),more=[("Loop/Grid/GridBuild.cs","@boxfull",False,"The ammo box he builds, not in this play")])
r("Finds","crash.injectors","Health injectors in the wreck","injectors",1,0,10,(CW,cs("wreckInjectors")))
r("Finds","pack.most_injectors","The most injectors he carries","injectors",2,0,20,(CW,cs("injectorsMost")))
r("Finds","soldier.injector_share","Frozen soldiers with an injector","share",0.125,0,1,(CW,cs("soldierInjector")))
r("Finds","soldier.food_share","Frozen soldiers with a food bar","share",0.25,0,1,(CW,cs("soldierBar")))
r("Finds","soldier.cloth_least","Cloth on one soldier, at least","cloth",1,0,10,(FD,v2("scrapsPerBody",0)))
r("Finds","soldier.cloth_most","Cloth on one soldier, at most","cloth",2,0,10,(FD,v2("scrapsPerBody",1)))
r("Finds","clothes.cloth","Cloth for the clothes he makes, with the dead man's coat on","cloth",3,1,50,(FD,cs("scrapsForClothes")))
r("Finds","clothes.cloth_no_coat","Cloth for the clothes he makes, without the coat","cloth",6,1,50,(FD,cs("scrapsNoCoat")),"Systems' price. The director has not seen it yet.")
r("Enemies","swarm.health","Small machine: health","health",20,1,500,(CW,cs("raidHp")),"The same on patrol.",more=[(CW,cs("patrolHp"),True,"The machine on patrol: the same number, so write it here too"),(RIG,cs("hp"),False,"Start value, overwritten"),(FR,cs("hp"),False,"The siege scene only"),(ICE,ya("hp"),False,"An old test scene"),(TIER,r'"swarm_hp":\s*'+N,False,"A paper: the tier draft of 19 December")])
r("Enemies","swarm.bite","Small machine: bite","health",14,0,100,(LIFE,cs("biteHurt")),"On patrol a bite takes another number, in the tab Patrol.",more=[(ICE,ya("biteHurt"),False,"An old test scene"),(SIE,ya("biteHurt"),False,"The siege scene, raised to 14 at the start")])
r("Patrol","patrol.bite","On patrol, one bite takes","health",8,0,100,(CW,cs("patrolBiteHurt")),"Its health and the time between its bites are the small machine's, in the tab Enemies.")
r("Enemies","swarm.bite_every_s","Small machine: seconds between bites, at least","seconds",1.1,0.2,20,(LIFE,cs("biteEveryS")),"The least time allowed. One machine alone was measured at about 3.3 s. The same on patrol.",more=[(CW,cs("patrolBiteEveryS"),True,"The machine on patrol: the same number, so write it here too")])
r("Enemies","swarm.bite_wind_s","Small machine: warning before a bite","seconds",0.4,0,5,(LIFE,cs("biteWindS")))
r("Enemies","swarm.speed_low","Small machine: slowest, as a share of his walk","share",0.92,0.1,3,(RIG,v2("walkShare",0)))
r("Enemies","swarm.speed_high","Small machine: fastest, as a share of his walk","share",1.08,0.1,3,(RIG,v2("walkShare",1)))
r("Enemies","player.walk","His walk, before the next line","m/s",1.5,0.2,10,(MV,ya("walkSpeed")),"Walking is not one of the first groups. It is here because the machines' speed hangs on it.")
r("Enemies","player.walk_x","His walk and run, times","times",1.45,0.2,5,(MV,ya("walkSpeedMul")),more=[("Move/MoveSettings.cs",cs("walkSpeedMul"),False,"Start value, overwritten")])
r("Enemies","player.run","His run, before the line above","m/s",2.4,0.2,10,(MV,ya("sprintSpeed")),more=[("Move/MoveSettings.cs",cs("sprintSpeed"),False,"Start value, overwritten")])
r("Enemies","swarm.hunters","Small machines that hunt him at the same time","machines",12,0,60,(CW,cs("raidHuntTickets")),more=[(LIFE,cs("huntTickets"),False,"Overwritten in the raid. On patrol it still counts, but 3 machines never reach it"),(FR,cs("huntTickets"),False,"The siege scene only"),(ICE,ya("huntTickets"),False,"An old test scene")])
r("Enemies","swarm.biters","... and bite him at the same time","machines",3,0,20,(CW,cs("raidBiteTickets")),more=[(LIFE,cs("biteTickets"),False,"Overwritten in the raid. On patrol it still counts, but 3 machines never reach it"),(FR,cs("biteTickets"),False,"The siege scene only")])
r("Enemies","charger.health","Charger: health","health",100,1,5000,(BR,cs("hp")))
r("Enemies","charger.shell_share","Charger: share of a shot that goes through the shell","share",0.08,0,1,(BR,cs("armourX")))
r("Enemies","charger.hit","Charger: its hit","health",45,0,200,(BR,cs("hurt")))
r("Enemies","charger.wind_s","Charger: warning, the weak spot is open","seconds",2.4,0.1,20,(BR,cs("windS")))
r("Enemies","charger.speed","Charger: speed in the charge","m/s",12,0.5,40,(BR,cs("chargeMs")))
for w,u,v,lo,hi,n in [("Big one (approved): small machines it is worth","times",3,1,20,"Three small ones, so it follows the small one's health."),("Big one: an eye hit counts","times",3,1,50,""),("Big one: speed","m/s",2.6,0.2,15,""),("Big one: bite","health",28,0,100,""),("Big one: rears up before a bite","seconds",0.8,0,5,""),("Big one: one machine in every","machines",6,2,100,"Counted through the whole raid."),("Big one: one in every ... carries gear","big ones",4,1,100,"Counted, never by chance.")]:
    r("Enemies",None,w,u,None,lo,hi,None,(n+" Stand-in, not in the game.").strip(),new=v)
AT=[0,22,42,60,75,86,96,103,108]; NM=[2,3,5,8,10,12,13,15,16]
r("Raid","raid.most_alive","Most small machines alive at once","machines",40,1,200,(RC,cs("maxAlive")))
r("Raid","raid.charger_wave","The charger comes with wave (0 = never)","wave",8,0,9,(RC,cs("breakerWave")))
r("Raid","raid.group","Machines in one group, at most","machines",6,1,50,(SL,cs("groupMax")))
r("Raid","raid.sides","They come from at most this many sides","sides",4,1,8,(SL,cs("sidesMax")))
r("Raid","raid.spawn_near_m","They appear this far out, at least","m",40,10,200,(SL,v2("spawnM",0)))
r("Raid","raid.spawn_far_m","... at most","m",55,10,300,(SL,v2("spawnM",1)))
r("Patrol","patrol.machines","Machines in the patrol","machines",3,0,40,(CW,cs("patrolN")),"Above 5, only 5 bite him at the same time. Above 20, only 20 hunt him. Those two limits are in the game, not in this sheet.")
r("Patrol","patrol.after_wake_s","It comes this long after he wakes","seconds",75,0,1800,(CW,cs("patrolAfterWakeS")))
r("Patrol","patrol.after_axe_s","... or this long after he takes the axe","seconds",45,0,1800,(CW,cs("patrolAfterAxeS")))
r("Patrol",None,"Patrols at night, times day","times",None,0,20,None,"Decided: more patrols at night. How many more is open: the 2 is only my stand-in. The game has one patrol, no count by day and night yet.",new=2)
r("Sleeper","sleeper.count","Sleepers in the world","sleepers",3,0,3,(CW,cs("sleeperN")))
r("Sleeper","sleeper.thaw_s","Thaw at full heat","seconds",120,5,1800,(CW,cs("sleeperThawS")),more=[(SL,cs("thawS"),False,"Start value, overwritten"),(FR,cs("thawS"),False,"The siege scene only"),(SIE,ya("thawS"),False,"The siege scene, overwritten there")])
r("Sleeper","sleeper.heat_none_c","No thaw under a heat of","°C",10,0,100,(SL,cs("stallC")))
r("Sleeper","sleeper.heat_full_c","Full thaw from a heat of","°C",40,1,150,(SL,cs("fullC")))
r("Sleeper","sleeper.take_s","Taking the core, hold F","seconds",1.2,0,20,(SL,cs("takeHoldS")))
r("Sleeper","sleeper.most_alive","If the thaw sends the waves: most machines alive","machines",40,1,200,(CW,cs("sleeperMaxAlive")),"Does nothing in this play: the raid clock sends the waves, tab Raid.",more=[(SL,cs("maxAlive"),False,"Start value, overwritten"),(FR,cs("maxAlive"),False,"The siege scene only")])
r("Sleeper","sleeper.charger_from","If the thaw sends the waves: the charger comes from this share of the thaw","share",0.75,0,1,(CW,cs("sleeperBreakerFrom")),"Does nothing in this play.",more=[(SL,cs("breakerFrom"),False,"Start value, overwritten"),(FR,cs("breakerFrom"),False,"The siege scene only")])
r("Sleeper","sleeper.chargers","Chargers alive at once, at most","chargers",1,0,10,(CW,cs("sleeperBreakersMax")),"The raid uses it too.",more=[(SL,cs("breakersMax"),False,"Start value, same"),(FR,cs("breakersMax"),False,"The siege scene only")])
WAVE=[]
for i in range(9): WAVE.append((AT[i],NM[i]))
# numbers the formulas need but he does not set here: shown grey on the tab Check, never exported, watched by check_drift.py
CONST=[("night.arc_pow","Shape of the night's cold: 1 is a straight line, 3 is cold soon","",3,[(NS,cs("nightArcPow"),True,"")]),("night.wind_rise_s","The night wind rises over","seconds",32,[(NS,cs("windRiseS"),True,"")]),
("wood.wind_feed","Wind makes a well-fed fire burn faster by up to this share, full at 8 m/s","share",0.6,[(SC,ya("windFeed"),True,"")]),("wood.kindling_cm","Kindling, thickness","cm",1,[(WF,r'"twig",\s*'+N,True,"")]),("wood.stick_cm","Stick, thickness","cm",2,[(WF,r'"stick",\s*'+N,True,"")]),("wood.log_cm","Split log, thickness","cm",11,[(WF,r'"log",\s*'+N,True,"")]),("wood.round_cm","Round, thickness","cm",25,[(WF,r'"round",\s*'+N,True,"")])]
# rule code whose change must be noticed: (what, tabs that copy it, file, first line contains, last line contains or number of lines)
RULES=[("Warmth from the felt cold","Cold",COLD,"public static float ZeroRate(",1),("Health at warmth 0","Cold",COLD,"public static float HealthRate(",6),
("Which cold rule runs","Cold","FireScene/ColdBody.cs","if (Cold.zeroRule)",2),("Wind chill","Cold","Snow/Felt.cs","public static float WindChill(",7),("Felt cold from air, wind, heat","Cold","Snow/Felt.cs","public static Reading At(",8),
("Walls stop the wind","Cold, Fire","Snow/Felt.cs","public static float Wind(",2),("Clothes add to the felt cold","Cold","Snow/SnowRig.cs","if (ClothesC != 0f && w == Host.Player)",1),("Coat or clothes, not both","Cold",FD,"SnowRig.ClothesC = !on ? 0f",1),
("Night air, hour by hour","World, Cold","FireScene/Night/NightScene.cs","float nightC = m.nightAirC;",5),("Wind by day, dusk and night","World, Cold","FireScene/Night/NightScene.cs","if (settings.freeDay && one.Clock != null)",8),
("The clock","World","One/DayClock.cs","public static float Hour(",6),("Life of a piece of wood","Fire",WF,"public float LifeS(",1),("Wind eats wood","Fire",WF,"float eat = 1f +",1),("Wind feeds a fire","Fire",WF,"float fed = Mathf.Clamp01(",2),("The wind that reaches the wood","Fire",WF,"for (int k = 0; k < Pieces.Count; k++) { var m = Pieces[k].Mid; pw[k]",1),
("How flames burn wood away","Fire",WF,"case SegState.Burning:",5),("How embers burn away","Fire",WF,"g.Kg = Mathf.Max(0f, g.Kg - Mathf.Min(g.Kg, s.emberShare",3),("Warm circle of a fire","Fire",WF,"public static float WarmEdgeM(",1),
("A hit takes health, an eye hit kills","Enemies, Guns",RIG,"if (!IsAlive(k)) return; float top",1),("A machine's speed from his walk","Enemies",RIG,"if (mb && mb.Spec != null) w =",4),("A shot on the charger","Enemies",BR,"Hp -= open ? dmg",1),
("Which health the raid uses","Enemies",PAT,"Asides++; Swarm.settings.hp",2),("The raid clock","Raid",RC,"if (t < settings.atS[Wave]) t +=",3),("Which health and bites a patrol uses","Enemies, Patrol",PAT,"Swarm.settings.hp = Mathf.Max(1f, S.patrolHp)",1),("From which sides a wave comes","Raid",RC,"float a0 =",5),("Size of a wave","Raid",RC,"int want = Mathf.RoundToInt(settings.machines",1),
("Magazines that come with the rifle, and the cap","Guns",PAT,"Armed = true; LoopGun.RifleOnly",2),("Speed of the thaw","Sleeper",SL,"float rate = !FireLit",1)]
# two numbers that belong together: the first may not be more than the second ("<": must be less)
ASIDE={"sleeper.most_alive","sleeper.charger_from"}      # exported, but this play does not use them: a block of their own under Sleeper
PAIRS=[("soldier.cloth_least","soldier.cloth_most",""),("raid.spawn_near_m","raid.spawn_far_m",""),("swarm.speed_low","swarm.speed_high",""),("rifle.start_spare","rifle.most_spare",""),("sleeper.heat_none_c","sleeper.heat_full_c","<")]
