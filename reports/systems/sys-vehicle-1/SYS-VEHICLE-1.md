# SYS-VEHICLE-1: vehicles

A proposal. Nothing is built or play-tested. **Every vehicle number is mine.**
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
| **Gun mount** | Holds one of his own guns, with its mods. Alone he fires only straight ahead; a passenger can turn it. | He has one gun less on his body |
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
1. **Stacking multipliers.** No module adds speed. 10 m/s is the limit for the sled.
2. **Empty slots everywhere.** A gun fires with no mods; a vehicle without an engine is scenery.
3. **Drops from bodies.** Machines drop components, never a vehicle or a module.
4. **Carrying two.** He drives one. Others stay parked where he left them.
5. **The skill level that limits guns.** The base part is already the lock. A second lock on the same thing is a chore.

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
3. **Items with slots, and the slot screen,** made once for guns and vehicles.
4. **Motor sled with 2 slots and 3 modules:** heater, cargo rack, gun mount. Three modules for two places is already a choice.
5. **Crawler**, only if he misses something the sled cannot do.

## 8. Not checked

- How much of the map a sled can reach. This matters most, and the land tool could measure ground under 16° and 21°.
- The driving numbers are simple sums of weight, drag and engine power. They show which way things go, not how it feels.
- The -4° day is the director's first-clothes number, with no wind added.
- The 40 m, 60 m, start times and health are guesses to try.

## 9. Questions for the director

1. **Does the first engine vehicle wait until after the second base?** My answer: yes. He should first walk that road and hate it.
2. **Does it burn the same logs as the fires?** My answer: yes. One fuel makes every trip cost warmth at home.
3. **Can modules never add speed?** My answer: yes, never. They change what it does, not how fast the map goes by.
4. **Does a broken vehicle stay where it stopped, never lost for good?** My answer: yes. Fetching it is a trip of its own.
5. **Can he spend a night in the crawler, but not craft in it?** My answer: yes. One night costs 8 of its 12 logs.
