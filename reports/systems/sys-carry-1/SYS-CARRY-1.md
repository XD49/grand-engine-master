# SYS-CARRY-1: what he can carry (version 3)

Version 3 moves everything to Valheim's scale, with a limit of 500.
**Decided by the director, 12-23:**
- Stacks and a weight limit, as in Valheim.
- "The pack then shouldn't be that small. I don't want the player to feel frustrated."
- "Valheim carry weight is 300. We can have a bit more too, maybe like 500. Doesn't need to be realistic."
- **40 places:** 10 on the bar and 30 in the pack.
- **Over 500:** a slow walk, no run, no jump, no dodge, and no stamina back. **At 600** nothing more goes in.
- **He can still climb over 500, at double the stamina** (the Lead's change, the director agreed).
- **Worn clothes, his two guns and his tool weigh nothing.**
- **Only metal and stone blocks are heavy on purpose.**
- **What he leaves in a wreck stays there until he comes back.** The save keeps it.

Every other number here is my proposal, and nothing is play-tested.
Picture: `SYS-CARRY-1_sheet.png`. Sums: `sys_carry1_sim.py`. Item list for the code: `weights.csv`. Code facts are from Coder 6's branch (`ebde0a087`).

**The target:** on a typical first-day run he fills the pack by choice, not by accident. He never has to drop loot to pick up loot.

## 1. Cons first

- **At 500 the limit is hardly felt on the first day.** That day fills 315. So the pack alone creates no wish for a sledge; logs, metal and stone must do it.
- **For sticks he never needs the sledge.** The free pack holds 245.
- **One wreck's metal still does not fit.** Its 40 metal weighs 800. He takes 21 if he comes straight from home, but only 6 at the end of a full first day. If he takes the metal first, he may have to put some down for better finds (section 3).
- **A stick weighs 2 and one metal weighs 20.** That is for play, not real. The numbers must be shown, or it looks like a bug.
- **40 places needs one more row of ten on the pack screen.** It replaces the 10 + 20 of 12-16.
- **An overloaded climb is short, and it cannot be repeated.** With full stamina he climbs about 8 seconds instead of 15. Over 500 the stamina does not come back, so after one wall he must drop something. That is the price. If it feels like a trap, warn him on the pack screen before changing the rule.
- **The limit does nothing on the crash night.** That wood is longer than one hand can hold, so he carries one piece a trip. This was tuned on purpose.
- **"First day" and "a wreck" are my example lists.** The real amounts of loot are not decided. If they change, the check in section 3 must be run again.

## 2. The proposal

| | Valheim | Today | **Ours** |
|---|---|---|---|
| **Places** | 32 | 10 + 20 | **10 + 30**, decided |
| **Weight limit** | 300 | None | **500** (decided, "maybe like 500") |
| **Free, after his kit** | - | - | **491** |

- **What he wears and holds ready has no weight:** clothes, his two guns and his tool. Better armour must never shrink the pack. A spare gun he found does count.
- **Kit that counts:** 6 magazines, 2 injectors, a tin and matches. Together 9.
- **Up to 500 the pack costs nothing.** No slower walk, no stamina.
- **What he holds in his arms or pulls on a rope does not count.** The haul rules in the game already slow him for that.

**Over the limit**

| | |
|---|---|
| **500 or less** | Normal |
| **Over 500** (decided) | Slow walk: 60% speed is my start value. No run, jump or dodge. Stamina does not come back |
| **Climbing over 500** (decided) | Allowed. Everything on the wall costs double stamina |
| **600** (decided) | Nothing more goes in |

- Tap F can take him over 500. Hold F, which takes everything near, stops at 500. So he goes over only by choice.
- The top at 600 lets him bring one thing too many. It does not let him walk a whole wreck home in one slow trip.

**The main weights on this scale**

| | Valheim | **Ours** |
|---|---|---|
| **Wood** | 2 | **Stick 2** |
| **Loose stone** | 2 | **2** |
| **Stone block** | - | **20** |
| **Metal** | Ore is about 10 (from memory, not checked) | **20** |
| **Tin of food** | - | **1** |
| **Log** | - | **Never in the pack. One load, 200** |

## 3. Does it meet the target?

| | Weight, of 500 | Places used |
|---|---|---|
| **A typical first day** | 315 | 19 |
| **The same day, and one wreck's small loot** | 370 | 24 |
| **A long trip and one wreck's small loot** | 132 | 20 |
| **The same trip, and a second wreck's small loot** | 240 | 29 |

**Yes, for small loot, with much to spare.** These four leave out the wrecks' metal.

- **First day:** 40 sticks, 20 kindling, 10 loose stones, 6 reeds, food, cloth, 10 components, powder, a flare, a blanket and 8 metal. The metal, sticks and stones are 260 of the 315. Those he chooses to take.
- **Is 10 + 20 places enough? For the first day, yes. For two wrecks, only just:** 29 of 30. Every new kind of item takes a place, and each mod takes its own. So it is 10 + 30 now (decided).

**A wreck with its metal: does he have to drop loot?** He has to leave some metal behind, on purpose.

1. **What he sees.** The pack screen shows the weight, such as 484 of 500, and the weight of each piece of metal. Hold F stops at 500, and the rest stays in the wreck.
2. **How much metal he takes depends on what is already in the pack.** Both cases take all the small loot first:

| | In the pack before the metal | Metal he takes, of 40 | Left behind | Later trips for it, pack only |
|---|---|---|---|---|
| **Best: straight from home, only his kit** | 64 | **21** | 19 | 1 |
| **Common: at the end of the first day above** | 370 | **6** | 34 | 2 |

3. **So a wreck met at the end of a day gives almost no metal.** That is the honest price of the limit. The metal stays there until he comes back, which is decided. With the sledge and crates, all that is left comes home in one trip in both cases.
4. **Why this is not the frustrating case.** He leaves one known, heavy thing and can come back for it. He does not have to choose between small finds.
5. **Where it can still frustrate him.** If he takes 24 metal first and then finds the small loot, he is at 544. He must put 3 metal down, or walk home slowly.
6. **My fix for that:** hold F takes the small things first, and metal and stone last. It does not help if he finds the metal in one room and the small loot in the next.

## 4. Too heavy to carry in number, on purpose

1. **Stone block: 20 each.** The free pack holds 24, enough for 8 wall pieces.
2. **Metal: 20 each.** The free pack holds 24.

- **Why 20 and not 15 for metal.** I tried 15. Then one crate in his arms brings the whole wreck home in one trip, almost as fast as the sledge.
- Logs, rounds, crates, oil cans and the heavy base parts of vehicles never go in the pack.

## 5. Weight and stack of every item

Items the game does not have yet are included, so the numbers fit together.

**Wood and stone** (stone blocks are heavy on purpose)

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Stick | 2 | 50 | 100 |
| Kindling | 0.5 | 50 | 25 |
| Burnt light piece | 5 | 10 | 50 |
| Loose stone (cobble) | 2 | 50 | 100 |
| Stone block | 20 | 20 | 400 |
| Reeds | 0.5 | 50 | 25 |
| Coal lump (one place in the pack at most) | 10 | 5 | 50 |

- **Coal follows the basket rule** (agreed 12-16): real amounts travel only in a crate, and "a few loose lumps" may sit in the pack.
- **So the pack takes 5 lumps and no more,** a quarter of a crate. That is enough for a fire on the road. Weight alone would let 49 in, more than 2 crates.
- The same will hold for ore and charcoal when the game has them.

**From wrecks and machines** (metal is heavy on purpose)

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Metal | 20 | 20 | 400 |
| Component | 1 | 50 | 50 |
| Core | 10 | 1 | 10 |
| Powder | 0.5 | 50 | 25 |
| Cloth from soldiers | 1 | 50 | 50 |

**Food, health, light**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Tin of food | 1 | 10 | 10 |
| Ration bar | 0.5 | 20 | 10 |
| Officer's ration | 1 | 10 | 10 |
| Injector | 1 | 2 | 2 |
| Matches | 0 | 50 | 0 |
| Flare | 1 | 10 | 10 |
| Flashbang | 1 | 10 | 10 |
| Blanket | 3 | 1 | 3 |

**Guns and tools**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Pistol | 4 | 1 | 4 |
| Rifle | 10 | 1 | 10 |
| Shotgun | 10 | 1 | 10 |
| Sniper rifle | 15 | 1 | 15 |
| Machine gun | 25 | 1 | 25 |
| Launcher | 20 | 1 | 20 |
| Stone axe | 5 | 1 | 5 |
| Pickaxe | 8 | 1 | 8 |
| Gun mod | 1 | 1 | 1 |
| Gun mount | 30 | 1 | 30 |

**Ammo**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Pistol magazine | 0.5 | 10 | 5 |
| Light gun magazine | 0.5 | 16 | 8 |
| Rifle magazine (45) | 1 | 6 | 6 |
| Shotgun shells (10) | 1 | 10 | 10 |
| Sniper clip (5) | 0.5 | 10 | 5 |
| Machine gun belt (100) | 5 | 4 | 20 |
| Launcher shell | 2 | 10 | 20 |

**Clothes**

| Item | Weight | Stack | Full stack weighs |
|---|---|---|---|
| Dead man's coat | 5 | 1 | 5 |
| Made clothes (set) | 10 | 1 | 10 |

- **Matches weigh nothing.** Nobody should count them.
- **Small loot is light, and its stacks are big.** Powder, components, cloth, food and flares should never make him think.
- **Injectors stay at 2, rifle magazines at 6,** as already set.

## 6. The chain

**One load is 200 on this scale.** It is a log, a crate or an oil can. SYS-VEHICLE-1 counts the same loads. Its script uses a number of its own for them, which the player never sees.

**A crate** is a box he can lift. It holds 200 weight of anything small: 10 metal, 10 stone blocks, 20 coal lumps or 100 sticks. It costs 6 sticks. This is the director's basket rule from 12-16. For coal it is the only way to carry a real amount.

| | Carries | Weight |
|---|---|---|
| **Pack** | Everyday things, some metal or stone | 491 free |
| **Arms** | 1 load, slow, no run | +200 |
| **Sledge** | 4 loads | +800 |
| **Motor sled with a rack** | 4 loads, faster | +800 |
| **Motor sled towing the sledge** | 8 loads | +1600 |
| **Crawler** | 12 loads | +2400 |

- **The pack always comes along.** So with the sledge he brings home 1291 in one trip, 2.6 times what he can without it.
- **No bigger bag as gear.** This pack is already big.

**The storage box at home** has 24 places and no weight limit. It costs 10 sticks. The bench uses what is in boxes within 5 m (decided 26 December, [CRAFT-1](../craft-1/CRAFT-1.md)). Building does too, which is my pick. One key puts away everything the box already holds. Logs and crates stand beside it.

## 7. The three trips at 500

He walks at 1.67 m/s in snow. The sums use 0.2 m of loose snow on flat ground and 5 s to lift or set down each load. A day is 30 real minutes: 20 of light and 10 of night (Lead, 12-23). Cutting, mining and rests are not counted. The sledge must be able to take crates, which it cannot today.

### Wood

**The crash night:** 6 pieces, 7 m away. On foot 6 trips, 1.3 minutes. With a sledge it would be 1 trip, but he cannot have one yet: it costs 4 logs, 6 reeds and a bench.

**The first big tree:** 6 logs, 130 m away. (Corrected 24 December: the test run gave 6, not 8.)

| | Trips | Time |
|---|---|---|
| **On foot, a log in his arms** | 6 | 20 min |
| **Sledge** | 2 | **7 min** |

The pack limit changes nothing here. **This is the trip that sells the sledge.**

### A wreck, 600 m away

Everything small in it weighs 55. It also holds 40 metal, so 855 in all.

| | Trips | Time |
|---|---|---|
| **Pack only** | 2 | 24 min |
| **Pack and a crate in his arms** | 2 | 30 min |
| **Sledge with 2 crates, and the pack** | 1 | **12 min** |

A crate in his arms does not help here. It saves no trip and slows him down.

### Stone for a wall

A wall 10 m long and 2 m high is 20 pieces. At 3 blocks each (my price) that is 60 blocks, or 1200 weight.

| | Trips | From 300 m | From 800 m |
|---|---|---|---|
| **Pack only** | 3 | 18 min | 48 min |
| **Pack and a crate in his arms** | 2 | 15 min | 40 min |
| **Sledge and pack** | 1 | **7 min** | **18 min** |
| **Motor sled on coal, and pack** | 1 | 2.5 min | 5 min |
| **Crawler and pack** | 1 | 5 min | 9 min |

- **On foot it is possible but slow.** That fits the wish not to frustrate him.
- **The first stone can lie at 300 to 800 m.** With the sledge the far one takes 18 minutes. That just fits in the 20 minutes of light. On foot it takes 48 minutes, more than a day and a half.
- **For one wall the crawler gains nothing over the motor sled.** It is for bigger jobs.

## 8. What the code needs

1. **Weight on every item,** the limit, 40 places, and climbing at double cost over 500. Coder 6 is on it. The final table is `FIRST-TABLE.md`.
2. **No weight for worn clothes, the two guns and the tool.** This needs places for them, or a rule that skips them.
3. **The crate, and a sledge that takes any load.** Today it takes 4 logs only, so metal and stone cannot go on it.
4. **A storage box.** I found none in the code.
5. **Guns and ammo as items.** Today ammo is a counter and guns are not in the pack.
6. **Each wreck's leftover loot in the save** (decided). I did not check if the save has a place for it.
7. **Two different ids for metal scrap and soldiers' cloth.** The Checker found this done on `survival/raid-fix-1` (`f5e2dfbbb`), not merged.
8. **A limit of one place of 5 for coal,** and later for ore and charcoal. `weights.csv` now says 5.
9. **Keep pack weight apart from the carried load.** The game's load curve slows him from 10 kg, so this scale would stop him at once.

## 9. Not checked

- Nothing is play-tested. Watch for one thing first: does he ever drop loot to pick up loot? If yes, make metal lighter before raising the limit.
- Where wrecks and stone will lie, what a wreck holds, and the price of a stone wall are not decided.
- Uphill and in deep snow the sledge is slower than here.
- Valheim's 300 and 32 places are from player guides. Wood at 2 and stone at 2 I did not check on its official wiki.

## 10. Questions for the director

**Answered, 12-23:** the limit of 500, 40 places, the rules over 500 with climbing at double stamina, the top at 600, no weight for what he wears and holds, only metal and stone heavy, and loot that stays in a wreck.

**Still open**
1. **Does building use what is in boxes within 5 m?** For the bench he said yes on 26 December. My answer for building: yes too. Else he carries the same things twice, from the box to the bench.
2. **Is the crate the next hauling thing to build?** My answer: yes. Without it, the sledge carries only logs, and coal cannot come home.
