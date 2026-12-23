# SYS-CARRY-1: what he can carry (version 2)

Version 2 follows the director's correction. Version 1, with a small pack, is in git at `4769081b9`.
**Decided by the director, 12-23:** stacks and a weight limit, as in Valheim. Then: "The pack then shouldn't be that small. I don't want the player to feel frustrated."
Every number here is my proposal, and nothing is play-tested.
Picture: `SYS-CARRY-1_sheet.png`. Sums: `sys_carry1_sim.py`. Item list for the code: `weights.csv`. Code facts are from Coder 6's branch (`ebde0a087`).

**The target:** on a typical first-day run he fills the pack by choice, not by accident. He never has to drop loot to pick up loot.

## 1. Cons first

- **The sledge now matters less for metal.** For the wreck trip below it halves the time (13 minutes against 24). With the small pack it saved nearly three quarters.
- **For sticks he never needs the sledge.** The free pack holds 316. So logs, stone and metal must be what makes him want one.
- **The target holds for small things only.** One wreck's metal alone weighs 160. If he takes the metal first, he may have to put some down for better finds (section 3).
- **40 places means a bigger pack screen.** It needs one more row of ten than today.
- **Metal and stone feel heavier than the rest.** The numbers must be shown, or this looks like a bug.
- **The limit does nothing on the crash night.** That wood is longer than one hand can hold, so he carries one piece a trip. This was tuned on purpose.
- **"First day" and "a wreck" are my example lists.** The real amounts of loot are not decided. If they change, the check in section 3 must be run again.

## 2. The proposal

| | Today | Version 1 | **Now** |
|---|---|---|---|
| **Places** | 10 + 20 | 10 + 20 | **10 + 30** |
| **Weight limit** | None | 50 | **100** |
| **His kit weighs** | - | 16 | **5** |
| **Free** | - | 34 | **95** |

- **What he wears and holds ready has no weight:** clothes, his two guns and his tool. Better armour must never shrink the pack. A spare gun he found does count.
- **Kit that counts:** 6 magazines, 2 injectors, a tin and matches.
- **Under 100 the pack costs nothing.** No slower walk, no stamina.
- **What he holds in his arms or pulls on a rope does not count.** The haul rules in the game already slow him for that.

**Over the limit**

| | |
|---|---|
| **100 or less** | Normal |
| **Over 100** | Walks at 60% speed. No run, jump, dodge or climb. Stamina does not come back |
| **150** | Nothing more goes in |

- Tap F can take him over 100. Hold F, which takes everything near, stops at 100. So he goes over only by choice.
- The top at 150 stops him from walking a whole wreck home in one slow trip.

## 3. Does it meet the target?

| | Weight, of 100 | Places used |
|---|---|---|
| **A typical first day** | 75 | 19 |
| **The same day, and one wreck's small loot** | 98 | 24 |
| **A long trip and one wreck's small loot** | 48 | 20 |
| **The same trip, and a second wreck's small loot** | 88 | 29 |

**These four leave out the wrecks' metal.** One wreck's 40 metal weighs 160, so it can never all fit. See "The metal" below.

- **First day:** 40 sticks, 20 kindling, 10 loose stones, 6 reeds, food, cloth, 10 components, powder, a flare, a blanket and 8 metal. The metal, sticks and stones are 54 of the 75. Those he chooses to take.
- **First day and a wreck is the tight one:** 2 to spare. With a stick at 0.5 it was 106, over the limit. So I made the stick 0.3.

**The metal: does he have to drop loot?** Small loot: no, in these four examples. Metal: he has to leave some behind, on purpose.

1. **What he sees.** The pack screen shows the weight, such as 97 of 100, and the weight of each piece of metal. Hold F stops at 100, and the rest stays in the wreck.
2. **What he does, coming from home with only his kit.** He takes all the small loot and 17 metal. With nothing else in the pack he could take 23.
3. **What is left:** 23 metal. It stays there until he comes back, which is a rule I propose. A second trip on foot takes it all. The sledge with 3 crates takes it too, and leaves his pack free.
4. **Why this is not the frustrating case.** He leaves one known, heavy thing and can come back for it. He does not have to choose between small finds.
5. **Where it can still frustrate him.** If he takes 23 metal first and then finds the small loot, he is at about 120. He must put 6 metal down, or walk home slowly. That is dropping loot for loot.
6. **My fix for that:** hold F takes the small things first, and metal and stone last. It does not help if he finds the metal in one room and the small loot in the next.

- **Is 10 + 20 enough? For the first day, yes. For two wrecks, only just:** 29 of 30. Every new kind of item takes a place, and each mod takes its own. So I propose 10 + 30.

**Why 100 and not another number** (wrecks without their metal)

| Limit | Long trip and one wreck | And a second wreck | Sledge load against the free pack |
|---|---|---|---|
| 50 | 95% | 175% | 3.1 times |
| 80 | 59% | 110% | 1.9 times |
| **100** | **48%** | **88%** | **1.5 times** |
| 120 | 40% | 73% | 1.2 times |

100 is the lowest of these that holds the small loot of two wrecks. Any higher, and the sledge starts to lose its job.

## 4. Too heavy to carry in number, on purpose

1. **Stone block: 7 each.** The free pack holds 13, enough for 4 wall pieces.
2. **Metal: 4 each.** The free pack holds 23.

He can always take a few home. He cannot take a wall or a whole wreck's metal.
Logs, rounds, crates, oil cans and the heavy base parts of vehicles never go in the pack.

## 5. Weight and stack of every item

Items the game does not have yet are included, so the numbers fit together.

**Wood and stone** (stone blocks are heavy on purpose)

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Stick | 0.3 | 50 | 15 |
| Kindling | 0.1 | 50 | 5 |
| Burnt light piece | 1 | 10 | 10 |
| Loose stone (cobble) | 1 | 20 | 20 |
| Stone block | 7 | 10 | 70 |
| Reeds | 0.1 | 50 | 5 |
| Coal lump | 3 | 10 | 30 |

**From wrecks and machines** (metal is heavy on purpose)

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Metal | 4 | 20 | 80 |
| Component | 0.3 | 50 | 15 |
| Core | 5 | 1 | 5 |
| Powder | 0.2 | 50 | 10 |
| Cloth from soldiers | 0.2 | 50 | 10 |

**Food, health, light**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Tin of food | 1 | 10 | 10 |
| Ration bar | 0.3 | 20 | 6 |
| Officer's ration | 1 | 10 | 10 |
| Injector | 0.5 | 2 | 1 |
| Matches | 0 | 50 | 0 |
| Flare | 0.5 | 10 | 5 |
| Flashbang | 0.5 | 10 | 5 |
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
- **Small loot is light, and its stacks are big.** Powder, components, cloth, food and flares should never make him think.
- **Injectors stay at 2, rifle magazines at 6,** as already set.

## 6. The chain

**One load weighs about 35.** It is a log, a crate or an oil can. SYS-VEHICLE-1 uses the same load.

**A crate** is a box he can lift. It holds 35 weight of anything small: 8 metal, 5 stone blocks or 116 sticks. It costs 6 sticks. This is the director's basket rule from 12-16.

| | Carries | Weight |
|---|---|---|
| **Pack** | Everyday things, some metal or stone | 95 free |
| **Arms** | 1 load, slow, no run | +35 |
| **Sledge** | 4 loads | +140 |
| **Motor sled with a rack** | 4 loads, faster | +140 |
| **Motor sled towing the sledge** | 8 loads | +280 |
| **Crawler** | 12 loads | +420 |

- **The pack always comes along.** So with the sledge he brings home 235 in one trip, 2.5 times what he can without it.
- **No bigger bag as gear.** Version 1 kept one for later. This pack is already big.

**The storage box at home** has 24 places and no weight limit. It costs 10 sticks. The bench and building use what is in boxes within 5 m. One key puts away everything the box already holds. Logs and crates stand beside it.

## 7. The three trips again

He walks at 1.67 m/s in snow. The sums use 0.2 m of loose snow on flat ground and 5 s to lift or set down each load. One game day is 20 minutes. Cutting, mining and rests are not counted.

### Wood

**The crash night:** 6 pieces, 7 m away. On foot 6 trips, 1.3 minutes. With a sledge it would be 1 trip, but he cannot have one yet: it costs 4 logs, 6 reeds and a bench.

**The first big tree:** 8 logs, 130 m away.

| | Trips | Time |
|---|---|---|
| **On foot, a log in his arms** | 8 | 27 min |
| **Sledge** | 2 | **7 min** |

The pack size changes nothing here. **This is the trip that sells the sledge.**

### A wreck, 600 m away

Everything small in it weighs 24. It also holds 40 metal, so 184 in all.

| | Trips | Time |
|---|---|---|
| **Pack only** | 2 | 24 min |
| **Pack and a crate in his arms** | 2 | 30 min |
| **Sledge with 3 crates, and the pack** | 1 | **13 min** |

- **On the first trip on foot he takes everything small and 17 metal.** The other 23 metal stays in the wreck for the second trip.
- A crate in his arms does not help here. It saves no trip and slows him down.

### Stone for a wall

A wall 10 m long and 2 m high is 20 pieces. At 3 blocks each (my price) that is 60 blocks, or 420 weight.

| | Trips | From 300 m | From 800 m |
|---|---|---|---|
| **Pack only** | 5 | 30 min | 80 min |
| **Pack and a crate in his arms** | 4 | 30 min | 79 min |
| **Sledge and pack** | 2 | **14 min** | **35 min** |
| **Motor sled on coal, and pack** | 2 | 5 min | 11 min |
| **Crawler and pack** | 1 | 5 min | 9 min |

- **On foot it is possible but slow.** That fits the wish not to frustrate him.
- **The first stone should lie at about 300 m.** From 800 m one wall takes almost two game days, even with the sledge.

## 8. What the code needs

1. **Weight on every item,** the limit, and 40 places. Coder 6 is on the weight.
2. **No weight for worn clothes, the two guns and the tool.** This needs places for them, or a rule that skips them.
3. **The crate, and a sledge that takes any load.** Today it takes 4 logs only, so metal and stone cannot go on it.
4. **A storage box.** I found none in the code.
5. **Guns and ammo as items.** Today ammo is a counter and guns are not in the pack.
6. **Two different ids for metal scrap and soldiers' cloth.** Both are called `scrap` today.
7. **Keep pack weight apart from the carried load.** The game's load curve slows him from 10 kg, so a normal pack would punish him all the time.

## 9. Not checked

- Nothing is play-tested. Watch for one thing first: does he ever drop loot to pick up loot? If yes, raise the limit.
- Where wrecks and stone will lie, what a wreck holds, and the price of a stone wall are not decided.
- Uphill and in deep snow the sledge is slower than here.

## 10. Questions for the director

1. **Limit 100 and 10 + 30 places?** My answer: yes. The small loot of two wrecks fits in one trip.
2. **No weight for worn clothes, his two guns and his tool?** My answer: yes. Better gear should never shrink the pack.
3. **Only metal and stone blocks are heavy on purpose?** My answer: yes. They are what the sledge is for.
4. **Is the crate the next hauling thing to build?** My answer: yes. Without it, the sledge carries only logs.
5. **Do the bench and building use boxes within 5 m?** My answer: yes. It removes the dullest carrying.
