# SYS-VEHICLE-1: vehicles

A proposal. Nothing is built or play-tested. One part is decided: guns are one system in the hand, the turret and the vehicle (section 4b). **Every vehicle number is mine.**
Picture: `SYS-VEHICLE-1_sheet.png`. Sums: `sys_vehicle1_sim.py`. Code facts are from the crash-site branch (`778901e77`).

## 1. Cons first

- **Vehicles do not solve the climb.** The goal is up, and a sled stops at about 16-21°. On foot he goes to 50°. The director's need for faster repeat climbs (12-16: a hanging line up the mountain) stays open and needs its own job.
- **A ride can delete the walk.** If it comes early, he drives past everything we placed. So it comes after the second base, on ground he has already walked.
- **Weapon mods can make him "broken". Vehicle modules must not.** Too much damage is fun. Too much speed skips the cold, the machines and the map.
- **The base systems cannot carry this yet.** Today's sledge holds only logs, there can be only one, and I found no storage box in the code. Section 7 has the list.
- **It is a lot of feel work.** Each frame needs driving, sound, tracks in snow, a camera and co-op seats. That is why the ladder has four steps, not eight.
- **Driving in this snow has never been tried.** A grey test vehicle was ordered on 12-16 and then parked. I found none in the code.

## 2. What vehicles are for

| Job | Yes or no |
|---|---|
| **Hauling** | Yes, the first job. Small things stay easy in the pack; big things need a ride. |
| **Reach on low ground** | Yes. 2.2 km takes 22 min on foot and about 6.5 min on a sled in 0.3 m of loose snow. |
| **Shelter and heat on the move** | Only the crawler, and it burns fuel for it. |
| **Mobile base** | Half. The crawler is a place to wait out a night. It has no bench, so home stays home. |
| **Fighting from it** | Yes, for a passenger or with a gun mount. It is a way out of a fight, not a tank. |

**What they must not remove**

1. **The cold.** Riding makes its own wind. On a calm day that feels -4° standing still, 8 m/s feels like -11.5°. In made clothes he walks that day for free, but on an open sled he shivers after about 700 m.
2. **The climb.** Every vehicle stops at the foot of steep ground. The last part is always on foot.
3. **Walking exploration.** Finds lie off the drivable ground: in forest, gullies and high places. The vehicle is the camp he walks out from.

## 3. The ladder

Each frame needs a **base part** found by exploring. That part is too heavy to carry, so **each vehicle brings home the part for the next one.**

| | 1. Sledge | 2. Motor sled | 3. Crawler | 4. Train |
|---|---|---|---|---|
| **Need it answers** | Logs, one at a time | The long road between two bases | A load and a night away from home | Outposts that never stop |
| **Base part** | None: 4 logs + 6 reeds, as built today | **Track drive**, from a buried army sled. Comes home on the sledge | **Heavy engine**, from a wreck on higher ground. Comes home behind the motor sled | **Rail wheels**, from a dead train. Come home on the crawler |
| **Also costs** | - | Metal + a core of its tier | Metal + a core of its tier | As approved 12-05 |
| **When** | First hours (exists) | After the second base | Middle of the game | Late |
| **Speed** | His walk, slower when loaded | Up to 10 m/s; 4-7 in loose snow | 4 m/s, nearly the same in any snow | As approved |
| **Carries** | 4 logs | 4 logs with a rack, and can tow the sledge | 12 logs | As approved |
| **Seats** | 0 | 2 | 4 | Gun wagon |
| **Fuel** | None | 1 log = 2 km | 1 log = 500 m | As approved |
| **Steepest** | He pulls it | 21° packed, 16° in 0.3 m loose, 12-16° towing | About 25° | Flat corridors |
| **Deep snow** | Rides on top | Slows a lot | Its strength | Needs track |
| **Forest** | Yes | Only through gaps | No, unless he cuts a lane | No |

- **The sledge breaks the "found base part" rule on purpose.** It already works, and its search is finding the big tree.
- **Fuel is the same logs his fires burn.** Every trip is a choice: heat at home, or distance. Home to a place 2.2 km away and back costs the sled 2.2 logs and the crawler 8.8.
- **Only logs go in the tank, not sticks.** Sticks weigh nothing in the pack, so they would give endless range. This is a game rule; a real engine would need far less wood.

## 4. Modules: the weapon system on a vehicle

A vehicle is a **frame with slots**, like a gun. It has a level (1-8) and a rarity (Worn, Normal, Rare, Special, Unique).

**Two kinds of slot**
- **Fixed places, always filled:** the engine, and what it runs on (skis or tracks). Without them it does not move. They can be upgraded, never left empty.
- **Free slots:** Worn 1, Normal 2, Rare 3, Special 4. Unique has 4 and one rule no other frame has. (Slot counts for guns are not decided yet; they should match.)

**Free modules.** Each one gives something and takes something.

| Module | Gives | Takes |
|---|---|---|
| **Heater** | +6° for everyone aboard | Machines notice it from 60 m, not 40 m; more fuel |
| **Cargo rack** | 4 logs or crates | Weight; the load can fall off if it tips |
| **Gun mount** | Holds any gun, with its mods (section 4b). The driver fires only straight ahead; a passenger can turn it. | One of the few free slots; weight; three magazines at a time |
| **Plating** | +100 health | 50 kg, so slower |
| **Light** | Sees the ground at night | Machines see it too |
| **Winch** | Pulls it up one steep bank, or out of a hole | Slow, and he must stand still |
| **Snow blade** | Leaves a packed road behind it (crawler only) | Slow while down |

### One frame, two builds

Both are the same Rare motor sled with 3 free slots, in made clothes, in 0.3 m of loose snow.

| | **Raider** | **Hauler** |
|---|---|---|
| Modules | Gun mount, plating, light | Heater, cargo rack, winch |
| Speed | 5.6 m/s | 5.8 empty, 4.1 with 4 logs |
| Cold on a calm day | Shivers after about 690 m | Never |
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
3. **Modules are swapped only at home**, not in the field. The choice belongs to planning the trip.
4. **Unique frames** give a new use, not a bigger number.

**Cannot carry over**
1. **Stacking multipliers.** No module adds speed. (A gun on a mount keeps its own mods.) 10 m/s is the limit for the sled.
2. **Empty slots everywhere.** A gun fires with no mods; a vehicle without an engine is scenery.
3. **Drops from bodies.** Machines drop components, never a vehicle or a module.
4. **Carrying two.** He drives one. Others stay parked where he left them.
5. **The skill level that limits guns.** The base part is already the lock. A second lock on the same thing is a chore. (It still counts for the gun on the mount.)

## 4b. One weapon system, three places

**Decided by the director, 12-23:** the gun he carries, the turret at home and the gun on a vehicle are one system. Same guns, slots, mods, levels and rarities. A gun can move between all three. On 12-07 the director had already agreed that a turret is a weapon plus a mount.

The numbers and the rules below are my proposal.

### Cons first

- **A strong gun can play the siege for him.** The best mods reach about 4 times the damage in our simulator. In an automatic turret at a quarter of its speed, that gun still does more than a plain rifle in his hands (90 against 69 damage a second).
- **Every spare gun can become a turret.** That gives old guns a use, but ten old guns could become ten turrets. The limit has to be the mount: each one costs a core.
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
| **Power** | None | Manned: none. By itself: a burning fire close by | None |
| **What it costs him** | One of two gun places | He stands still and cannot dodge | A free slot on the vehicle |

- **Moving a gun takes a few seconds, anywhere.** The mount itself is only fitted at home.
- **A gun in a mount does not count as one of his two.** It cannot follow him, so it is not a third gun in his hands.
- **No gun heat.** Guns have none today, and I do not add it here.
- **By itself, a rifle turret** does about 22 damage a second. It kills one swarm body (40 health) in about 2 s. Ten magazines last it a little over 3 minutes.

### What does not move freely, and why

| | Why |
|---|---|
| **The axe: hands only** | It needs his swing, his legs and his timing. |
| **The launcher, by itself** | Its blast hurts the player. It must hold fire while a player is inside the blast. Manned is fine. |
| **The sniper, by itself** | Allowed, but poor: the first mount sees only 14 m. A better mount fixes that. |
| **No gun fires by itself on a vehicle** | He would drive through the swarm and never shoot. It would also need heat and a machine eye on board. |

### Clashes with the turret ladder (12-09)

| The ladder says | The clash | Change to |
|---|---|---|
| The turret is one machine with its own gun | A gun is now a separate item | He builds the **mount**, and puts one of his guns in it |
| A better turret is an upgrade | There are now two things to improve | Better gun, or better mount. "Bigger gun" (stage 4) is a machine gun or launcher in the same mount |
| Loaded with pistol clips | Each gun has its own magazines | The magazines of the gun inside. Stage 1 stays loaded by hand |
| Belt-fed clips (stage 3) | There are no belts now; the ammo box came later (12-20) | An ammo box beside the mount. Belts can come with automation |
| Works only in the warm area; freezes outside | That warm area came from the Engine, which is gone | By itself it needs a burning fire close by. Fire out, turret stops |
| Slow to turn, slow to fire, "not that good" | Fixed 1 shot a second would make every gun the same | Keep the idea: a quarter of the gun's own speed |
| Price 24 iron bars + 12 scrap, after raid 2 (never confirmed) | No iron bars now; cores open machines | Metal, components and one core |
| Expensive, "we can only afford one" | A cheap mount and spare guns would break this | The core keeps it rare |
| A wreck is rebuilt at half price | It does not say what happens to the gun | The mount is the loss. The gun lies in the wreck, unhurt |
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

- **A running engine counts as a fire.** Machines already go for heat, so this needs no new sense. I would leave out noise at first. If parked sleds feel too safe, add it then.
- **Switched off, it goes cold and quiet.** But a cold engine takes 25 s to start, and a warm one 5 s. Parking beside a fire keeps it warm. So he must choose: stay hidden, or be ready to leave.
- **He outruns the swarm on the flat, but hardly on a hill.** The swarm runs at about his walking speed, about 2.2 m/s. A loaded Hauler does 4.1 m/s on the flat. Up a 15° slope it does 1.9 and the swarm 1.7. With the sledge in tow, they catch him on a 10° slope.
- **A breaker can catch a sled in a straight line.** It charges at 12 m/s for 34 m but turns badly. The answer is to turn.
- **It does not win a fight by itself.** Three machines biting take 42 health a second, so a 200-health sled that stops in the swarm lasts about 5 s. Running over a body slows it and hurts it. Only the crawler crushes small ones.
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
- The driving numbers are simple sums of weight, drag and engine power. They show which way things go, not how it feels.
- The -4° day is the director's first-clothes number, with no wind added.
- Turret numbers (a quarter of the speed, 14 m, 3 magazines) are starting values. How many turrets make a siege boring is not tested; the siege simulator could show it.
- The 40 m, 60 m, start times and health are guesses to try.

## 9. Questions for the director

All eight are open.

1. **Does the first engine vehicle wait until after the second base?** My answer: yes. He should first walk that road and hate it.
2. **Does it burn the same logs as the fires?** My answer: yes. One fuel makes every trip cost warmth at home.
3. **Can modules never add speed?** My answer: yes, never. They change what it does, not how fast the map goes by.
4. **Does a broken vehicle stay where it stopped, never lost for good?** My answer: yes. Fetching it is a trip of its own.
5. **Can he spend a night in the crawler, but not craft in it?** My answer: yes. One night costs 8 of its 12 logs.

**New, from the one weapon system**

6. **Does a turret fire at a quarter speed by itself, and at full speed when someone holds it?** My answer: yes. It helps him, but he is still the best gunner.
7. **Do guns fire by themselves only at home, never on a vehicle?** My answer: yes. Driving and shooting stay two jobs.
8. **When a mount is wrecked, does the gun lie there unhurt?** My answer: yes. Guns do not wear out, and a good gun is too much to lose to one bad raid.
