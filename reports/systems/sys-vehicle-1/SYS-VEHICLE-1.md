# SYS-VEHICLE-1: vehicles

A proposal. Nothing is built or play-tested. Section 9 lists what the director has decided, and which rules are still only mine. **Every vehicle number is mine.**
Picture: `SYS-VEHICLE-1_sheet.png`. Sums: `sys_vehicle1_sim.py`. Code facts are from the crash-site branch (`778901e77`).

**How numbers are argued here** (the director, 12-23): only the world is realistic: cold, wind, snow, ice, fire. Vehicles, guns, turrets and weights are judged by play. So each vehicle number stands on what it does to a trip or a fight, never on what a real machine does.

**Changed by the director, 27 December: no hanging monorail.** The one shared rail, for the machines and for him, lies on the **ground**, with a toothed track where it is steep. This replaces his choice of 24 December.

- Section 3c is kept only to show what was compared. **Do not build from it.** The numbers for the fourth step are no longer valid.
- **What it costs:** no vehicle climbs steep ground now. The Level Designer's rail goes up to 25 %, which is 14 degrees. The faster way up that he asked for on 16 December has no answer again.
- **What may come back:** driving over the enemy, long trains and a fight at the wagon. All three were given up for the monorail. Nobody has asked him.
- The fourth step needs a new page before anyone plans it. It is built late, so nothing waits today.

## 1. Cons first

- **The first three vehicles do not solve the climb.** The goal is up, and a sled stops at about 16-21°. On foot he walks up to 42° and climbs to 60° with bare hands. Climbing gear takes him higher. The director's need for faster repeat climbs (12-16: a hanging line up the mountain) was answered only by the monorail, and that is gone since 27 December.
- **A ride can delete the walk.** If it comes early, he drives past everything we placed. So it comes after the second base, on ground he has already walked.
- **Weapon mods can make him "broken". Vehicle modules must not.** Too much damage is fun. Too much speed skips the cold, the machines and the map.
- **The base systems cannot carry this yet.** Today's sledge holds only logs, there can be only one, and I found no storage box in the code. Section 7 has the list.
- **Without a heater the open sled does not manage the road it is made for.** The road between two bases is about 2.2 km. In made clothes, without a stop, he freezes to death after about 1.3 km. So the heater is close to a must, and the choice between Raider and Hauler is weaker than it looks. See section 2.
- **It is a lot of feel work.** Each frame needs driving, sound, tracks in snow, a camera and co-op seats. That is why the ladder has four steps, not eight.
- **Driving in this snow has never been tried.** A grey test vehicle was ordered on 12-16 and then parked. I found none in the code.

## 2. What vehicles are for

| Job | Yes or no |
|---|---|
| **Hauling** | Yes, the first job. Small things stay easy in the pack; big things need a ride. |
| **Reach on low ground** | Yes. 2.2 km takes 22 min on foot and about 6.5 min on a sled burning coal (9.5 on logs), in 0.3 m of loose snow. |
| **Shelter and heat on the move** | Only the crawler, and it burns fuel for it. |
| **Mobile base** | Half. The crawler is a place to wait out a night. It has no bench, so home stays home. |
| **Fighting from it** | Yes, for a passenger or with a gun mount. It is a way out of a fight, not a tank. |

**What they must not remove**

1. **The cold.** Riding makes its own wind. The day is -6°. At 8 m/s it feels like -14°, before clothes. In made clothes he walks that day for free. On an open sled at 5.6 m/s, its speed in loose snow, he shivers after about 430 m and freezes to death after about 1.3 km if he does not stop. In the flight suit (+9, a proposal) he shivers after about 770 m, and ends the 2.2 km alive but badly hurt. (Counted again on 24 Dec from -6°, with clothes that keep out light wind. The page said 700 m before.)
2. **The climb.** Sleds and crawlers stop at the foot of steep ground. The ground rail (27 December) stops at 25 % on the Level Designer's page.
3. **Walking exploration.** Finds lie off the drivable ground: in forest, gullies and high places. The vehicle is the camp he walks out from.

## 3. The ladder

Each frame needs a **base part** found by exploring. That part is too heavy to carry, so **each vehicle brings home the part for the next one** (decided, 24 Dec).

| | 1. Sledge | 2. Motor sled | 3. Crawler | 4. ~~Hanging monorail~~ Ground rail since 27 Dec; this column is the old one |
|---|---|---|---|---|
| **Need it answers** | Logs, one at a time | The long road between two bases | A load and a night away from home | Outposts that never stop |
| **Base part** | None: 4 logs + 6 reeds, as built today | **Track drive**, from a buried army sled. Comes home on the sledge | **Heavy engine**, from a wreck on higher ground. Comes home behind the motor sled | **Rail wheels**, from a dead train. Come home on the crawler (which part is mine) |
| **Also costs** | - | Metal + a core of its tier | Metal + a core of its tier | Not set yet |
| **When** | First hours (exists) | After the second base | Middle of the game | Late |
| **Speed** | His walk, slower when loaded | Up to 10 m/s; 4-7 in loose snow on coal, 3-5 on logs | 4 m/s, nearly the same in any snow | Not set yet |
| **Carries** | 4 logs | 4 logs with a rack, and can tow the sledge | 12 logs | Not set yet |
| **Seats** | 0 | 2 | 4 | Not set yet |
| **Fuel, one load** | None | Logs 2 km, coal 4 km | Logs 500 m, coal 1 km | Not set yet |
| **Steepest** | He pulls it | 21° packed, 16° in 0.3 m loose; less with a load on logs, or towing | About 25° | About 40° (my number) |
| **Deep snow** | Rides on top | Slows a lot | Its strength | Hangs above it |
| **Forest** | Yes | Only through gaps | No, unless he cuts a lane | No |

- **The sledge breaks the "found base part" rule on purpose.** It already works, and its search is finding the big tree.
- **The last step is a rail on the ground** (decided, 27 Dec). It replaces the hanging monorail of 24 Dec.

## 3a. One rule for every tier: the early material falls short on purpose

**Decided by the director, 12-23,** about a turret fed with wood: it "should be not enough, and it should push the player to use coal instead. Always create demand, so it pushes the player to progress."

**The rule:** the early material works, but falls short on purpose. Each tier creates demand for the next.

**Cons first**
- **It can feel like a broken thing, not a weak one.** He paid for a turret and it fights badly. The game must show the reason on the turret: a weak flame, slow turning, and the words "Weak fuel".
- **If the answer is not in the game, the rule only punishes.** Coal mining is not designed. A turret that can only burn logs must not ship as the normal case.
- **If everything falls short at once, nothing feels good.** So one shortage at a time.

**How I would keep it fair** (mine, to approve)
1. The early thing is enough for its own step. It falls short at the next one.
2. He can see what falls short, and why.
3. The answer is within reach when he feels the need.
4. The early thing keeps a small job. Logs still light every fire.
5. Never for the basics: matches, the first night and small loot in the pack. The director already ruled that those must not frustrate.

**Where it applies**

| | Early, and where it falls short | Next | Where it stands |
|---|---|---|---|
| **Turret fuel** | Logs: half the fight, 5 of the 10 night minutes | Coal | Decided. Numbers are mine (4b) |
| **Engine fuel** | Logs: half the distance, and the swarm catches him uphill | Coal | Decided. Numbers are mine (3b) |
| **Walls** | Wood: should hold small machines but not a wall breaker | Stone, then steel | The three tiers are decided. Where wood fails is my proposal |
| **Heat at home** | Wood fire: fed at dusk and once more in the night. A log burns 7 minutes (decided). **In the code it still burns about 50** | Coal in the same fire. One crate lasts three nights and is 1.2 times as hot. Wood only lights it | Decided, 24 Dec: SYS-COAL-2 |
| **Hauling** | Arms: 1 log a trip. Sledge: 4 loads, at his walk | Sledge, then motor sled, then crawler | Fits already (SYS-CARRY-1) |
| **Pack** | Holds 24 metal or 24 stone blocks | Sledge and crates | Fits already, for metal and stone only |
| **Clothes** | A dead man's coat: +3 | Made clothes, then layers for height | Fits already |
| **Guns** | An early gun falls behind as machines gain health each tier | Higher level and mods | Fits already (the x1.3 rule, to be tried) |

**The wood fire at home is not made hungrier.**
- Approved to try on 12-11: a steady fire of big rounds is fed about every 7 real minutes, on a day of 30 minutes.
- **The code does not do this today.** A log flames about 50 minutes in shelter, so one load at dusk is enough. The director decided on 24 Dec: 7 minutes a log.
- The plan: the night is 10 minutes, so he feeds it at dusk and about once more before morning: two feedings. An earlier version of this page said "several times", which was hungrier than approved. That was wrong.
- The crash night stays as decided on 12-20 and 12-22: hull and a fed fire together, 5 to 6 trips for thin wreck wood. That is the crash site only.
- **The bad side:** with only two feedings, coal at home is a comfort and not a need. With coal, a calm night asks nothing of him (decided: that is progress). The need for coal must come from the turret and the engines.

**The two that need work first are walls and heat.** Both wait for the same thing: mining stone and coal.

## 3b. Fuel: logs, coal, oil

**Decided by the director, 12-23:** an engine may burn logs, but logs are the poor fuel. It is meant to run on coal or better. The numbers and the third fuel are my proposal.

**Cons first**
- **Coal needs mining, and mining is not designed.** Neither is hauling loose things. Until both exist, every engine runs on logs.
- **Coal can end the choice between heat and distance.** If coal is plenty, trips cost nothing he cares about. So his fires at home should want coal as well.
- **Better fuel makes a loaded sled faster.** The 10 m/s limit stays, but coal gets him closer to it. That is what more pull means. Modules still never add speed.

**One load** is one log, one crate of coal or one can of oil. Each takes one place on the rack and weighs 200 on the pack's scale (SYS-CARRY-1), so he only has to count loads.

**Logs are not enough on purpose** (decided, section 3a). An engine on logs goes half as far, pulls 30% less, and gets caught uphill. I kept my numbers, because they already do this.

| One load | **Logs** (poor) | **Coal** (what engines are made for) | **Oil** (better, later) |
|---|---|---|---|
| **Pull** | 70% | Full | Full |
| **Motor sled goes** | 2 km | 4 km | 6 km |
| **Crawler goes** | 500 m | 1 km | 1.5 km |
| **2.2 km out and back, sled** | 2.2 loads | 1.1 | 0.7 |
| **The same, crawler** | 8.8 loads | 4.4 | 2.9 |
| **One night in the crawler** | 8 loads | 4 | 2.7 |
| **Loaded sled, flat, 0.3 m loose snow** | 2.9 m/s | 4.1 m/s | 4.1 m/s |
| **Loaded sled, steepest in that snow** | 11.5° | 16.5° | 16.5° |
| **Cold start** | 25 s | 25 s | 5 s |
| **Its price** | Weak on hills | He must mine it and haul it home | It burns if the tank is bitten or shot |

- **Why coal goes twice as far:** the 2.2 km trip out and back costs a sled 2.2 logs, so fuel eats half of its 4-load rack. On coal it eats about a quarter. He feels that as more cargo home.
- **What coal changes most is the hill.** Up 10° in loose snow, a loaded sled on logs does 1.6 m/s and the swarm 1.9. They catch him. On coal it does 2.3 and gets away.
- **The crawler is a coal machine.** It holds 12 loads. A 2.2 km trip with one night out costs 16.8 logs, so it does not fit. On coal it costs 8.4.
- **Oil does not pull harder than coal.** It goes farther and starts at once, but it is dangerous. A third step in pull would turn fuel into a speed upgrade.

**Where each comes from**

| | Where | How it gets home |
|---|---|---|
| **Logs** | Trees, from the first day | The sledge, as today |
| **Coal** | Mined with a pickaxe from dark bands in rock faces. It opens together with stone, one step farther out and higher than wood | In crates, on the sledge or the sled. A few loose lumps fit in the pack, for a fire only |
| **Oil** | Found first, in cans in wrecks and dead machines. A steady source can come with automation | In cans, on a rack |

- **Stone and coal are one job:** same tool, same rock face, same crate. The walls go wood, stone, steel; the fuel goes logs, coal, oil. Each step at home and on the road opens at about the same time.
- **The very first coal comes home on foot, with the sledge** (SYS-DEMAND-1). The motor sled comes after the second base, and the first turret needs coal before that. The sledge must first learn to take crates.
- **Coal from farther out first comes home on logs.** A sled with a rack brings 4 crates from 2.2 km away and burns 2.2 logs doing it. After that, coal can fetch coal: 4 crates home for 1.1 burned.
- **Only whole loads go in the tank:** no sticks and no loose lumps. Both have weight in the pack (SYS-CARRY-1: stick 2, coal lump 10, limit 500), but too little to stop him. A free pack holds 245 sticks, the wood of 30 logs. The rack and the sledge would lose their job. Coal cannot do this: the pack takes only 5 lumps (basket rule).
- **He can mix loads.** The engine burns them in the order he put them in.

## 3c. The hanging monorail: REPLACED on 27 December, kept for the comparison

**Decided 24 Dec, undone 27 Dec: the monorail, not the ground train.** The comparison stays here so the price of the choice is not forgotten. The director, 12-23: "The train for vehicle. It can be a hanging monorail." The ground train was approved on 12-05. This section sets the two side by side. All numbers are mine unless a source is named.

**Cons of the monorail first**
- **It can be too safe.** Machines cannot reach a car hanging 5 m up. The approved train had a fight in it: they attack the wagon he rides. That fight is lost unless the pylons are in danger.
- **Two things he approved are lost.** A train runs over the enemy, and rides out to mow them down. A hung car does neither at ground level.
- **Every span costs a pylon.** At one pylon each 30 m, 2.2 km needs about 74. At one load of stone and one of steel each, that is 148 loads, or 13 crawler trips.
- **Heavy things must be lifted.** A ground wagon is loaded from the snow. A hung car needs a platform or a hoist.
- **It slows on steep ground:** 5 m/s, against 8 on the flat.
- **One broken pylon stops the whole line.**
- **It removes repeat climbs.** That is its purpose, but if it comes early it also removes the mountain.

**What it gains**
- **It climbs.** This is the biggest gain. The director asked for a faster way up on 12-16 and named a hanging monorail then. No other vehicle on this page can do it.
- **The ride up is short.** 600 m of height takes about 3 min at 40°, against at least 17 on foot. That is long enough to look out over the land, and too short to get bored.
- **It ignores the ground.** Deep snow, drifts, rivers and boulders pass below. Nothing has to be cleared.
- **It needs no flat corridors.** The ground train did, and this map is mostly slopes.
- **It looks right.** A lamp moving through fog, high above the snow, on a line he built himself.

| | **Ground train** | **Hanging monorail** |
|---|---|---|
| **Steepest** | Nearly flat | 40° |
| **Speed** | Fast on the flat | About 8 m/s on the flat, 5 m/s on steep ground |
| **600 m of height** | Cannot | About 3 min at 40°. On foot at least 17 min, on an even 20° path |
| **Deep snow** | Track must be kept clear | Hangs above it |
| **River** | Needs a bridge | One long span |
| **Building cost** | Track on every metre, plus flat ground | One pylon each 30 m, plus rail. On a cliff, a bracket in the rock and no stone |
| **Load** | Large; many wagons | Small: 12 loads a car, two or three cars |
| **Enemies** | Hit the wagon he rides | Cannot reach the car; can break a pylon |
| **Best at** | Moving a lot across low ground | Moving some things up a mountain |

### How the hard parts would work

- **Loading:** the car has a hoist. It can lower its hook anywhere on the line and lift one load at a time, slowly. At a station he builds a platform at car height from the floor and stair blocks, and loads at walking level.
- **Slopes:** one kind of rail, up to 40°. Steeper than that, the line must zigzag or go round. The limit is there so that he has to find a route. (I dropped the second, toothed rail: it only copied real mines and added a part to make.)
- **He must climb it first.** Each pylon is placed by hand, on the spot. So the first climb is always on foot, and the line is his reward. The car carries the parts for the next span to the end of the line.
- **Signals:** unchanged. The game places them, one car per stretch between them.
- **Junctions:** a piece of rail swings from one line to the other, on a pylon with a frame. It is slower and dearer than a ground switch, so there should be few. Two lines can cross without a junction, one above the other.
- **Fuel:** coal, as for the other engines.
- **A pylon breaks:** the two spans beside it fall, by the same rule as the floors he builds. The car stops at the last whole pylon by itself. If it hangs on that span, it falls with it. He takes normal fall damage, and the car lies there until he repairs it. It is never lost.
- **What breaks a pylon:** machines do not hunt an empty line. But when players ride, they go for the pylons near the car. A wood pylon is cheap and weak, stone and steel hold longer. This keeps a fight in it.

### What carries over from the approved train

| Unchanged | Changed | Lost |
|---|---|---|
| Built late | "Track anywhere" becomes pylons anywhere | Running over the enemy |
| The game places the signals; he may edit them | Enemies never target track: true until players ride | Very long trains |
| No car stops inside a junction | They attack the pylons, not the wagon | |
| Machines do not hunt it | The gun wagon becomes a gun car that shoots down | |
| Losing the gun car costs only that car | A wreck falls clear of the line, but the rail above must be repaired | |
| | The map needs pylon spots, not flat corridors | |

**Why the monorail, and not both.** Hauling across low ground already has the sled and the crawler. Nothing yet solves the climb. Two rail systems would be double the work for one late step.

**Start with the smallest one:** one line, two ends, one car, no junctions and no signals. If one line up a mountain is not worth building, a network will not be either.

## 4. Modules: the weapon system on a vehicle

A vehicle is a **frame with slots**, like a gun. It has a level (1-8) and a rarity (Worn, Normal, Rare, Special, Unique).

**Two kinds of slot**
- **Fixed places, always filled:** the engine, and what it runs on (skis or tracks). Without them it does not move. They can be upgraded, never left empty.
- **Free slots:** Worn 1, Normal 2, Rare 3, Special 4. Unique has 4 and one rule no other frame has. (Slot counts for guns are not decided yet; they should match.)

**A module can be upgraded too.** It has its own level, raised at home like a gun's. A higher level makes its gift stronger, never the vehicle faster.

**Free modules.** Each one gives something and takes something.

| Module | Gives | Takes |
|---|---|---|
| **Heater** | +6° for everyone aboard | Machines notice it from 60 m, not 40 m; more fuel |
| **Cargo rack** | 4 logs or crates | Weight; the load can fall off if it tips |
| **Gun mount** | Holds any gun, with its mods (section 4b). Costs a core. The driver fires only straight ahead; a passenger can turn it. | One of the few free slots; weight; three magazines at a time |
| **Plating** | +100 health | Weight, so slower |
| **Light** | Sees the ground at night | Machines see it too |
| **Winch** | Pulls it up one steep bank, or out of a hole | Slow, and he must stand still |
| **Snow blade** | Leaves a packed road behind it (crawler only) | Slow while down |

### One frame, two builds

Both are the same Rare motor sled with 3 free slots, in made clothes, on coal, in 0.3 m of loose snow. On logs the Raider does 3.9 m/s and the loaded Hauler 2.9.

| | **Raider** | **Hauler** |
|---|---|---|
| Modules | Gun mount, plating, light | Heater, cargo rack, winch |
| Speed | 5.6 m/s | 5.8 empty, 4.1 with 4 logs |
| Cold on a calm day | Shivers after about 430 m | Never with 4 logs. Empty, after about 3 km |
| Machines notice it from | 40 m | 60 m |
| Health | 300 | 200 |
| How it plays | Short, fast strikes. He must stop to warm up. | Slow and warm. He can go far, but he draws machines and cannot shoot back while driving. |

### Which weapon rules carry over

**Unchanged**
1. A whole frame with a level and one of five rarities.
2. Modules are items. Each kind fits only certain frames.
3. The order of modules is fixed, so the player never has to sort them.
4. Every module has a drawback.
5. A plain frame is made at home. Better ones are found, or raised at a high cost in rare drops.
6. No wear from use.
7. If he dies, it stays where it is and must be fetched.
8. Start with about three modules and add more only if he misses them.

**Changed**
1. **Level** raises pulling power, not damage. That means more load and steeper ground, not more speed.
2. **Drawbacks** are weight, heat and light, not less damage per shot.
3. **Modules are swapped only at home** (decided, 24 Dec), not in the field. The choice belongs to planning the trip.
4. **Unique frames** give a new use, not a bigger number.

**Cannot carry over**
1. **Stacking speed.** No module adds speed. (A gun on a mount keeps its own mods.) 10 m/s is the limit for the sled.
2. **Empty slots everywhere.** A gun fires with no mods; a vehicle without an engine is scenery.
3. **Drops from bodies.** Machines drop components, never a vehicle or a module.
4. **Carrying two.** He drives one. Others stay parked where he left them.
5. **The skill level that limits guns.** The base part is already the lock. A second lock on the same thing is a chore. (It still counts for the gun on the mount.)

## 4b. One weapon system, three places

**Decided by the director, 12-23:** the gun he carries, the turret at home and the gun on a vehicle are one system. Same guns, slots, mods, levels and rarities. A gun can move between all three. On 12-07 the director had already agreed that a turret is a weapon plus a mount.

**Also decided, 12-23:**
- By itself, a turret fires at a quarter of the gun's speed. Held by a player, it fires at full speed. The quarter is a number to tune in play.
- Guns fire by themselves only at home, never on a vehicle.
- A wrecked mount leaves the gun unhurt.
- Each mount costs a core.
- An automatic turret is loaded with fuel and stops when it runs out. Same fuels as the engines: logs poor, coal or better proper.

Every other rule and number below is my proposal.

### Cons first

- **A strong gun can play the siege for him.** The best mods reach about 4 times the damage in our simulator. In an automatic turret at a quarter of its speed, that gun still does more than a plain rifle in his hands (90 against 69 damage a second).
- **Every spare gun can become a turret.** That gives old guns a use, but ten old guns could become ten turrets. The limit is the mount: each one costs a core (decided).
- **Every mod must now work in three places.** That is more to test, and a mod can be fine in the hand and too strong in a turret.
- **Today's gun cannot be put down.** The code has one gun, tied to the player and aimed by the camera. "The gun" and "who aims it" must be split first.
- **The old turret does not help much.** Its code belongs to the old game: its own gun, its own clips, a warm zone we no longer have.

### What the mount adds

A mount has no mods and adds no damage. Otherwise mods would stack twice. A better mount turns faster, sees farther and fires more often.

| | **In his hands** | **Turret at home** | **On a vehicle** |
|---|---|---|---|
| **Who fires** | Him | Him or a friend, or by itself | Driver or passenger. Never by itself |
| **Aim** | Anywhere | All the way round, but it turns slowly (45° a second) | Driver: straight ahead. Passenger: all round, not down at the sled |
| **Reach** | The gun's own | Manned: the gun's own. By itself: 14 m at first | The gun's own |
| **Speed of fire** | Full | Manned: full. By itself: a quarter | Full |
| **Recoil** | As today | No kick; the aim spreads half as much | Parked: like the turret. Moving: like the hand |
| **Ammo** | His magazines | 3 of the same magazines, loaded by hand. Later from an ammo box beside it | 3 of the same magazines, loaded by hand |
| **Power** | None | Manned: none. By itself: the fuel loaded in it | None |
| **What it costs him** | One of two gun places | He stands still and cannot dodge | A free slot on the vehicle |

- **Moving a gun takes a few seconds, anywhere.** The mount itself is only fitted at home.
- **A gun in a mount does not count as one of his two.** It cannot follow him, so it is not a third gun in his hands.
- **No gun heat.** Guns have none today, and I do not add it here.
- **An automatic turret is loaded with fuel, and stops when it runs out.** Decided by the director, 12-23: "I meant fuel in the turret." Its fuels are the engines' (section 3b): logs are poor, coal or better is proper. A fire close by does not power it.
  - **Cons:** it is one more thing to feed, and it can go out in the middle of a raid. Each extra turret costs more fuel.
  - **First burn rates, my proposal, to tune in play.** A day is 30 real minutes, 20 of light and 10 of night (Lead, 12-23):

| | **Logs** | **Coal** (crates) | **Oil** (cans) |
|---|---|---|---|
| **One load lasts** | 2 min 30 s | 10 min | 15 min |
| **Full, with 2 loads** | 5 min | 20 min | 30 min |
| **A night, 10 min** | 4 loads, 1 refill | 1 load, no refill | 0.7 loads, no refill |
| **Turns** | Half speed | Full | Full |
| **Fires** | Half as fast | Full | Full |
| **Rifle turret, damage a second** | 11 | 22 | 22 |
| **Swarm bodies it kills before one reaches it** | 2 | 4 | 4 |

  - Also my proposal: it holds 2 loads, burns only while switched on, and needs no fuel when a player holds it.
  - **Logs are not enough on purpose.** The director, 12-23: a turret fed with wood "should be not enough, and it should push the player to use coal instead." So on logs it cannot last the night, and it cannot fight properly even when he keeps it fed.
  - **What he feels:** he leaves the fight once a night to feed it, and small groups still get through. Four logs a night is two thirds of a big tree (6 logs). One crate of coal runs it the whole night at full strength. If one refill is too easy, a load of logs should last less.
  - **The bad side:** the turret cost him a core, and on logs it disappoints. Until he has coal, his way out is to hold it himself: then it fires at full speed and needs no fuel.
  - **What this needs:** coal within reach when the first turret stands. If coal comes much later, start the log turret at 70% and lower it when coal is in the game.
  - **How I got 2 and 4:** a body walks the 14 m reach in about 7 s and has 40 health. Slow turning and missed shots are not counted, so both will be lower in play.
- **By itself, on coal, a rifle turret** does about 22 damage a second. It kills one swarm body (40 health) in about 2 s. Ten magazines last it a little over 3 minutes.

### What does not move freely, and why

| | Why |
|---|---|
| **The axe: hands only** | It needs his swing, his legs and his timing. |
| **The launcher, by itself** | Its blast hurts the player. It must hold fire while a player is inside the blast. Manned is fine. |
| **The sniper, by itself** | Allowed, but poor: the first mount sees only 14 m. A better mount fixes that. |
| **No gun fires by itself on a vehicle** | He would drive through the swarm and never shoot. Decided by the director. |

### Clashes with the turret ladder (12-09)

| The ladder says | The clash | Change to |
|---|---|---|
| The turret is one machine with its own gun | A gun is now a separate item | He builds the **mount**, and puts one of his guns in it |
| A better turret is an upgrade | There are now two things to improve | Better gun, or better mount. "Bigger gun" (stage 4) is a machine gun or launcher in the same mount |
| Loaded with pistol clips | Each gun has its own magazines | The magazines of the gun inside. Stage 1 stays loaded by hand |
| Belt-fed clips (stage 3) | There are no belts now; the ammo box came later (12-20) | An ammo box beside the mount. Belts can come with automation |
| Works only in the warm area; freezes outside | That warm area came from the Engine, which is gone | By itself it burns the fuel loaded in it. Fuel out, turret stops. It can stand anywhere at home |
| Slow to turn, slow to fire, "not that good" | Fixed 1 shot a second would make every gun the same | A quarter of the gun's own speed (decided; tune in play) |
| Price 24 iron bars + 12 scrap, after raid 2 (never confirmed) | No iron bars now; cores open machines | One core (decided), plus metal and components |
| Expensive, "we can only afford one" | A cheap mount and spare guns would break this | The core keeps it rare |
| A wreck is rebuilt at half price | It does not say what happens to the gun | The mount is the loss. The gun lies in the wreck, unhurt (decided) |
| Raiders turn on what shoots them | The swarm now hunts the player first, with a fixed number | Bodies not hunting him go for the turret when it hits them. It never takes hunters off him, or it becomes a decoy |
| Raids grow to three raiders once it stands | A raid is now 40-80 bodies and one breaker | A second breaker once an automatic turret stands. Your balance call |

**What stays from the ladder:** the pistol alone comes first. One precious turret comes next. It turns all the way round. The base is never fully safe, and going out stays dangerous.

### Clashes with the weapon decisions (12-19)

| Decision | Clash | My answer |
|---|---|---|
| Two guns + one melee tool | A mounted gun is a third one | Allowed, because it stays with the mount |
| Skill level per weapon type limits who may use a gun | A turret has no skill | Manned: the shooter's level counts. By itself: the level of whoever put the gun in. Turret kills train nobody |
| Guns stay on the body at death | A mounted gun is not on the body | It stays in the mount |
| Guns do not wear out | A turret can be wrecked | Only the mount breaks. Same rule as the broken vehicle |
| Drawbacks on every mod | Some drawbacks, like slower aim, cost a turret nothing | Prefer drawbacks that count everywhere: slower fire, more ammo, less damage |
| Free handing over in co-op | A friend can take a gun from his turret | Allowed; it is the same trust as a shared box |
| Co-op: each player brings a full siege | Turrets shoot but do not count as players | Leave it, and watch it in play |
| First guns become an ingredient, needed in count (12-07) | A gun is now a whole item with a level and mods | Drop the ingredient idea. The gun is put in, and can be taken out |

## 5. Machines, damage and breakdown

- **A running engine counts as a fire** (decided, 24 Dec). Machines already go for heat, so this needs no new sense. **The train was the exception:** machines did not hunt it, and whether the monorail keeps that is open. They attack the pylons near a car that players ride (mine). I would leave out noise at first. If parked sleds feel too safe, add it then.
- **Switched off, it goes cold and quiet.** But a cold engine takes 25 s to start, and a warm one 5 s. Parking beside a fire keeps it warm. So he must choose: stay hidden, or be ready to leave.
- **He outruns the swarm on the flat, but hardly on a hill.** The swarm runs at about 2.2 m/s, his walk on firm ground (in snow he does about 1.7). On coal, a loaded Hauler does 4.1 m/s on the flat; up 15° it does 1.9 and the swarm 1.7, too close to be safe. On logs they catch him already at 10°: 1.6 against 1.9.
- **A breaker can catch a sled in a straight line.** It charges at 12 m/s for 34 m but turns badly. The answer is to turn.
- **It does not win a fight by itself.** Three machines take about 20 health a second, so a 200-health sled that stops lasts about 10 s with three on it. In a swarm, with more waiting to bite, they take up to 42, and it lasts about 5 s. Running over a body slows it and hurts it. Only the crawler crushes small ones.
- **No random breakdowns.** It breaks only from a cause he can see: bites, a hard hit, a fall, thin ice, an empty tank.
- **A broken vehicle stops; it is never destroyed.** A few pieces of metal make it crawl home. Real repair is at home. This is the soft part: the hard part is that it lies where it broke, with the load on it.
- **The Watcher:** a light or a hot engine on its mountain should draw its gaze. This waits until its rules are decided.

**Co-op**
- **Motor sled:** one drives, one rides behind and fires their own gun.
- **Crawler:** four seats, one at the gun mount.
- **Raids:** the size already counts players near the fire. Seats change nothing there.

## 6. Where it cannot go

| Ground | Sledge | Motor sled | Crawler |
|---|---|---|---|
| Up to 15° | Yes | Yes | Yes |
| 16-25° | Hard pull; slides back from 12° if let go | Packed snow only, up to 21° | Yes |
| Over 25° | No | No (winch: one bank) | No (winch: one bank) |
| 0.6 m of loose snow | Heavy | About half speed | Yes |
| Dense forest | Yes | Gaps only | No |
| Frozen pond | Yes | Yes | Breaks through |
| The storm at the edge of the map | No | No: engine and rider freeze | No: the same |

## 7. What must exist first

| | What is there today | What vehicles need |
|---|---|---|
| **Inventory** | 30 places for one-hand things. No weight. | Items that keep their own level, rarity and slots (guns need the same). A storage box that can sit on a vehicle. Moving a whole stack at once. |
| **Crafting** | A bench with the sledge and clothes written in one by one. | A list of recipes as data. "Base part found" opens a recipe. A screen to fit parts into slots, shared with guns. A yard at home big enough for a vehicle. |
| **Hauling** | One sledge. It takes logs only, counted, not weighed. It passes through things. | Any heavy thing on it: crates, a track drive, an engine. A limit by weight. More than one. It must hit rocks and trees, and be towable. |
| **Saving** | The save file I found keeps the land, snow and removed things. | Where each vehicle stands, its parts, damage, fuel and load. |
| **World** | The land was tested for loading at 15 m/s. | A steady camera at 10 m/s in snow. Enough open, low ground between places. |

**Order I would build in**
1. **A grey sled to drive in the real world, no modules.** It answers the oldest question: does the map feel right at this speed? It needs nothing from the table above except the camera.
2. **Hauling pass:** any heavy thing on the sledge, by weight.
3. **Items with slots, and the slot screen,** made once for guns and vehicles. In the same job, split the gun from the player's hands, so a mount can hold it.
4. **Motor sled with 2 slots and 3 modules:** heater, cargo rack, gun mount. Three modules for two places is already a choice.
5. **Crawler**, only if he misses something the sled cannot do.

## 8. Not checked

- How much of the map a sled can reach. This matters most, and the land tool could measure ground under 16° and 21°.
- All monorail numbers are guesses, chosen for the length of the ride and the work of building it. Too fast a ride could make the mountain feel small.
- Three crawler numbers are guesses with no sum behind them: 4 m/s, about 25°, and 8 logs a night.
- The fuel steps (logs 1, coal 2, oil 3 times the distance) are picked so each step is easy to feel and to count. The 70% pull on logs is picked so the swarm catches him uphill.
- The speeds and slopes come out of one simple sum, so that load, snow and fuel all pull the same way. The sum is a tool, not a reason. If a number is not fun on the grey sled, change the number.
- What must hold is the play: he outruns the swarm on the flat, not uphill on logs, and the mountain is climbed on foot first.
- The -6° day is the game's own (19 Dec), with no day wind added to the wind of riding. Low ground: higher up it is colder.
- Turret numbers (a quarter of the speed, 14 m, 3 magazines) are starting values. How many turrets make a siege boring is not tested; the siege simulator could show it.
- The 40 m, 60 m, start times and health are guesses to try.

## 9. Decided, asked and never asked

### Decided by the director, 12-23

- The first engine vehicle waits until after the second base.
- Engines may burn logs, but coal or better is what they are meant for (section 3b).
- Modules never add speed.
- A broken vehicle stays where it stopped and is never lost.
- He can spend a night in the crawler, but not craft in it.
- Guns are one system in the hand, the turret and the vehicle (section 4b).
- A turret fires at a quarter speed by itself, and at full speed when held. The quarter is tuned in play.
- Guns fire by themselves only at home, never on a vehicle.
- A wrecked mount leaves the gun unhurt.
- Each mount costs a core.
- An automatic turret is loaded with fuel and stops when it runs out. Same fuels as the engines: logs poor, coal or better proper.
- Logs are not enough on purpose, in turrets and engines. The early material falls short, so each tier creates demand for the next (section 3a).

### Decided by the director, 24 Dec

1. ~~The last step is a hanging monorail, not the ground train.~~ **Replaced on 27 Dec: the rail lies on the ground, with a toothed track where it is steep.**
2. **Each vehicle brings home the part for the next.**
3. **Modules are changed only at home.**
4. **A running engine draws machines, as a fire does.**
5. **Coal is a better fuel for fires at home: one crate lasts three nights** (24 Dec, SYS-COAL-2). It ends the night feeding, and that is progress. It replaces "as a comfort only".
6. **The pickaxe needs one part that a machine drops** (24 Dec).

### Open: rules he was never asked

These are my rules. Those marked **decided** got his yes on 24 Dec. No other is approved, wherever it stands on this page.

**The 14 from the Checker**

| | Rule | Section |
|---|---|---|
| 1 | **Decided.** Each vehicle brings home the part for the next | 3 |
| 2 | Engine vehicles cost metal and a core of their tier | 3 |
| 3 | Only whole loads go in the tank, no sticks (was: only logs) | 3b |
| 4 | Free slots 1, 2, 3, 4 by rarity | 4 |
| 5 | The drawback of each module, such as the heater raising notice from 40 to 60 m | 4 |
| 6 | Level gives pulling power, not speed | 4 |
| 7 | **Decided.** Modules are swapped only at home | 4 |
| 8 | Machines never drop a vehicle or a module | 4 |
| 9 | No skill level limits vehicles, though one limits guns | 4 |
| 10 | **Decided.** A running engine draws machines like a fire. Whether the monorail's does too is open | 5 |
| 11 | A cold engine needs 25 s to start, a warm one 5 s | 5 |
| 12 | No random breakdowns | 5 |
| 13 | Two seats on the sled, four in the crawler | 3, 5 |
| 14 | The crawler breaks pond ice | 6 |

**Added since, or found by the Checker beside the 14**

| | Rule | Section |
|---|---|---|
| 15 | The monorail needs rail wheels, found on a dead train | 3 |
| 16 | Each module has its own level, raised like a gun's | 4 |
| 17 | Oil is the third fuel, with the numbers for all three | 3b |
| 18 | Coal opens together with stone. **Decided:** fires at home burn it, one crate for three nights | 3b |
| 19 | What a mount changes: aim, reach, recoil, magazines | 4b |
| 20 | The other changes to the turret ladder and the answers to the weapon clashes | 4b |
| 21 | The monorail's slopes, speed, pylon cost, hoist, and that machines go for the pylons when players ride | 3c |
| 22 | Turret fuel: burn time per load, 2 loads at most, half speed of turning and firing on logs, no fuel when held | 4b |
| 23 | How the demand rule is kept fair, and where wood walls and wood fires fall short | 3a |

**The rest** can wait until he has driven a grey sled.
