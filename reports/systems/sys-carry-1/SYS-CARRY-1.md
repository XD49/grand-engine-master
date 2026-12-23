# SYS-CARRY-1: what he can carry

The direction is decided. Every number and detailed rule here is my proposal, and nothing is play-tested.
**Decided by the director, 12-23:** stacks and a weight limit, close to Valheim. The pack is small on purpose, and our sledge, vehicles and hauling solve it.
Picture: `SYS-CARRY-1_sheet.png`. Sums: `sys_carry1_sim.py`. Item list for the code: `weights.csv`. Code facts are from Coder 6's branch (`ebde0a087`).

## 1. Cons first

- **Today the pack would beat the sledge for building wood.** Today's sledge takes only logs. Four logs split into 32 sticks. His pack has room for 68. Until the sledge can carry a crate, the limit has no good answer for sticks.
- **The weight limit does nothing on the crash night.** That wood is longer than one hand can hold, so he carries one piece a trip. This was tuned on purpose, and the pack must not change it.
- **Players already call Valheim's limit too small.** If hauling is dull, ours will feel the same. The sledge must come early and feel good.
- **Two limits are more to read than one.** In practice weight stops him first: the wreck trip below fills 14 of his 24 free places.
- **It goes back on 12-16.** Then the pack was weightless, so that planning a trip was easy. I kept small trip things light for that reason.
- **Long hauls on foot are very slow.** A stone wall from 800 m away takes 53 minutes even with the sledge. The first stone should lie nearer, at about 300 m (21 minutes).
- **Sorting boxes is a chore.** Section 6 has two rules against it.

## 2. The limit

| | Valheim | Ours, today | Proposed |
|---|---|---|---|
| **Places** | 32 | 10 + 20 | 10 + 20, no change |
| **Weight limit** | 300 | None | **50** |
| **Wood in one stack** | 50 | 50 sticks | 50 sticks |
| **Full wood stacks to reach the limit** | 3 | No limit | 2 |

Valheim's numbers: [32 places and 300](https://timesaver.gg/blog/valheim-carry-weight-how-to-increase). I found wood at weight 2 and stack 50 only in search summaries, not on the official wiki.

- **One weight is about 1 kg.** The numbers stay small and easy to guess. Sticks count double, because they are awkward to carry.
- **Everything on him counts:** pack, bar, guns, ammo and worn clothes. One rule, no exceptions.
- **What he holds in his arms or pulls on a rope does not count.** The haul rules in the game already slow him for that.
- **Under 50 the pack costs nothing.** No slower walk, no stamina.

**His normal kit weighs 16:** rifle, axe, 6 magazines, 2 injectors, a tin, matches and made clothes. **34 is free.**
A long trip adds 23: 3 tins, 10 ration bars, 5 flares, 5 flashbangs, 20 kindling, 20 sticks and 10 matches. So he can prepare well and still bring back a little.

## 3. Over the limit

| | |
|---|---|
| **50 or less** | Normal |
| **Over 50** | Walks at 60% speed. No run, jump, dodge or climb. Stamina does not come back |
| **75** | Nothing more goes in |

- **In Valheim it is about the same, but walking also [drains stamina](https://mobalytics.gg/gamebase/guides/valheim-inventory-management-guide).** I leave that out. Losing the run is enough when machines are near.
- **Why a top at 75:** without it, one slow trip with everything takes 16 minutes and the sledge takes 13. Then the sledge would hardly matter.
- **Tap F can take him over 50.** Hold F, which takes everything near, stops at 50. So he goes over only by choice.
- **To escape he drops things.** Q already does this.

## 4. Weight and stack of every item

Items the game does not have yet are included, so the numbers fit together.

**Wood and stone**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Stick | 0.5 | 50 | 25 |
| Kindling | 0.1 | 20 | 2 |
| Burnt light piece | 1 | 5 | 5 |
| Loose stone (cobble) | 2 | 10 | 20 |
| Stone block | 5 | 10 | 50 |
| Reeds | 0.1 | 20 | 2 |
| Coal lump | 1 | 10 | 10 |

**From wrecks and machines**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Metal | 2 | 20 | 40 |
| Component | 0.5 | 20 | 10 |
| Core | 5 | 1 | 5 |
| Powder | 0.5 | 20 | 10 |
| Cloth from soldiers | 0.5 | 20 | 10 |

**Food, health, light**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Tin of food | 1 | 5 | 5 |
| Ration bar | 0.3 | 10 | 3 |
| Officer's ration | 1 | 5 | 5 |
| Injector | 0.5 | 2 | 1 |
| Matches | 0 | 20 | 0 |
| Flare | 0.5 | 5 | 2.5 |
| Flashbang | 0.5 | 5 | 2.5 |
| Blanket | 1 | 1 | 1 |

**Guns and tools**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Pistol | 1 | 1 | 1 |
| Rifle | 4 | 1 | 4 |
| Shotgun | 4 | 1 | 4 |
| Sniper rifle | 6 | 1 | 6 |
| Machine gun | 10 | 1 | 10 |
| Launcher | 8 | 1 | 8 |
| Stone axe | 2 | 1 | 2 |
| Pickaxe | 3 | 1 | 3 |
| Gun mod | 0.5 | 1 | 0.5 |
| Gun mount | 10 | 1 | 10 |

**Ammo**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Pistol magazine | 0.3 | 10 | 3 |
| Light gun magazine | 0.3 | 16 | 4.8 |
| Rifle magazine (45) | 0.5 | 6 | 3 |
| Shotgun shells (10) | 0.5 | 10 | 5 |
| Sniper clip (5) | 0.3 | 10 | 3 |
| Machine gun belt (100) | 3 | 4 | 12 |
| Launcher shell | 0.5 | 10 | 5 |

**Clothes**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Dead man's coat | 3 | 1 | 3 |
| Made clothes (set) | 5 | 1 | 5 |

- **Matches weigh nothing.** Nobody should count them.
- **A core weighs 5 and fills a place.** The prize of a raid should be felt.
- **The machine gun is a real choice.** With 4 belts it weighs 22.
- **Injectors stay at 2, rifle magazines at 6,** as already set.

**Never in the pack:** logs, rounds, crates, coal in real amounts, oil cans, and the heavy base parts of vehicles.

## 5. The chain

**One load weighs about 35.** It is a log, a crate or an oil can. This is the same load as in SYS-VEHICLE-1, so every vehicle is counted the same way.

**A crate** is a box he can lift. It holds 35 weight of anything small: 70 sticks, 17 metal or 7 stone blocks. It costs 6 sticks. This is the director's basket rule from 12-16.

| | Carries | Weight | Against his free 34 |
|---|---|---|---|
| **Pack** | Small things | 50, with 34 free | 1 |
| **Arms** | 1 load, slow, no run | +35 | 2 |
| **Sledge** | 4 loads | 140 | 4 |
| **Motor sled with a rack** | 4 loads | 140 | 4, and faster |
| **Motor sled towing the sledge** | 8 loads | 280 | 8 |
| **Crawler** | 12 loads | 420 | 12 |

- **Each step carries more, or carries it faster.** No step only repeats the one before.
- **Only the pack goes up steep ground.** That keeps the pack important late in the game.
- **A bigger bag can come later as gear.** I would add at most 15. More would take work away from the sledge.

## 6. The storage box at home

- **24 places and no weight limit.** The same stack sizes as the pack. It costs 10 sticks.
- **Logs and crates do not go in.** They stand on the floor, where he can see them.
- **The bench and building use what is in boxes near them,** within 5 m. The director raised this on 12-11. It means he never carries sticks from a box to a wall beside it.
- **One key puts away everything the box already holds.**

## 7. Three trips

He walks at 1.67 m/s in snow. The sums use 0.2 m of loose snow on flat ground and 5 s to lift or set down each load. One game day is 20 minutes. Times leave out cutting, mining and rests, so real trips on foot are worse.

### Wood

**The crash night:** 6 pieces, 7 m away.

| | Trips | Time |
|---|---|---|
| **On foot, one piece at a time** | 6 | 1.3 min |
| **If he had a sledge** | 1 | 0.6 min |

He cannot have one that night: it costs 4 logs, 6 reeds and a bench. It would also remove the walks that make the night tense.

**The first big tree:** 8 logs, 130 m away.

| | Trips | Time |
|---|---|---|
| **On foot, a log in his arms** | 8 | 27 min |
| **Sledge** | 2 | **7 min** |

This is where the sledge should win him over. A log in the arms also empties about 88 of his 100 stamina on each way home. The sledge costs none on the flat.

### A wreck, 600 m away

He finds 133 weight: 50 metal, 16 powder, 10 components, a shotgun with shells, 2 mods, a coat, cloth, food and flares.

| | Trips | Time |
|---|---|---|
| **Pack only** | 4 | 48 min |
| **Pack, over the limit each time** | 3 | 48 min |
| **Pack and a crate in his arms** | 2 | 30 min |
| **Sledge with 3 crates, and the pack** | 1 | **13 min** |

- **On foot he will not make 4 trips. He will choose.** The gun with its shells, the mods, coat, food and flares weigh about 16, so the best things always come home. The metal stays behind and gives him a reason to return with the sledge.
- **Going over the limit gains nothing on a long trip.** It is for the last few metres.

### Stone for a wall, 800 m away

A wall 10 m long and 2 m high is 20 pieces. At 4 blocks each (my price) that is 80 blocks, or 400 weight. He also carries a pickaxe.

| | Trips | Time |
|---|---|---|
| **Pack only** | 14 | 224 min |
| **Pack and a crate in his arms** | 7 | 138 min |
| **Sledge** | 3 | **53 min** |
| **Motor sled with a rack, on coal** | 3 | 16 min |
| **Motor sled towing the sledge** | 2 | 14 min |
| **Crawler** | 1 | 9 min |

- **Stone on foot is not a real option.** That is right for the second kind of wall.
- **The motor sled saves time, not trips.** Towing saves one trip.

## 8. What the code needs

1. **Weight on every item,** with the limit. Coder 6 is on it.
2. **The crate, and a sledge that takes any load.** Today it takes 4 logs only. This is the piece that makes the limit fair, so it should come next.
3. **A storage box.** I found none in the code.
4. **Guns and ammo as items.** Today ammo is a counter and guns are not in the pack.
5. **Two different ids for metal scrap and soldiers' cloth.** Both are called `scrap` today.
6. **Keep pack weight apart from the carried load.** The game's load curve slows him from 10 kg, so a normal pack would punish him all the time.

## 9. Not checked

- Nothing is play-tested. The first thing to watch: does he hit 50 before he has a sledge, and does he then want one?
- Where wrecks and stone will lie is not decided. 600 m and 800 m are examples, and so is what the wreck holds.
- The price of a stone wall is not decided.
- Uphill and in deep snow the sledge is slower than here.

## 10. Questions for the director

1. **Limit 50, with everything on him counted?** My answer: yes. It leaves 34 free with a normal kit.
2. **Over the limit: slow, no run, no climb, and a hard top at 75?** My answer: yes. Without the top, the sledge hardly matters.
3. **Is the crate the next hauling thing to build?** My answer: yes. It turns the sledge from a log carrier into the answer for everything.
4. **Do the bench and building use boxes within 5 m?** My answer: yes. It removes the dullest carrying.
