# SYS-BODIES-1: how many bodies lie on the ground

27 December. It answers the open question of CORPSE-COUNT-1 (`816a302c1`): is 800 small machines or 400 chargers enough? Nothing here changes the raid.

![The bodies](SYS-BODIES-1_sheet.png)

## Answer

- **One person with a rifle fits under 800,** in every raid and every day I counted.
- **With final models the limit is about 400, and that is tight.** One raid fits. Three tier 2 sieges reach 403 to 419, if half his shots hit and all three fields are in one picture. That is the worst case.
- **Four players break 400 in one tier 2 siege,** and come near 800 inside a daughter foundry.
- **Turrets can break 800.** They need fuel and no rounds, so they can kill all that comes. Then the ground is full after 7 minutes, or after 4 with final models.
- **The rounds he carries are the real limit,** not the length of the raid. 800 costs him about 3,900 to 7,500 rounds, which is 87 to 167 magazines.
- **Over many days the hauler decides it.** With my numbers it takes 160 bodies a night from one place. If more fall there each day, the pile grows without end.

## Weak points first

1. **Nothing was run in the game.** The raid curve is my stand-in, and nobody has played it.
2. **In my count he cannot die.** So these are the most bodies. A real person dies or runs away earlier, above all at levels 4 and 5.
3. **How often a person hits is a guess.** I use 1 shot in 4, and 1 in 2 for a very good one. The bot's kills fit 15 to 33 %.
4. **800 and 400 are rough too.** They come from a noisy PC, an empty field and an assumed 3.5 ms a frame. Heaped chargers held 400 in only one run of four, and heavy ones held 200 in only one.
5. **I add different machines into one number.** A charger counts as 2 small machines, as in 800 against 400. That a big one also counts as 2 is my guess. Nobody has measured mixed bodies.
6. **The heaps are drawn too tight in my count.** My machines have no width, so too many die close to him. I give "within 10 m" and nothing finer.
7. **Turrets are not in the count.** I only show what happens if every machine that is sent dies.
8. **Nobody has said how far apart sleepers will lie.** So I cannot say how often three battlefields are seen at once.
9. **800 and 400 are bodies in the picture, not bodies loaded.** CORPSE-COUNT-1 had all of them in the camera's view. Bodies behind him should cost less, but nobody has measured it.
10. **Tier 2 is counted with tier 1 health and gun.** The rules to try are health x1.3 for each tier and a gun step of x1.7. With both, a tier 2 siege leaves 89 to 118 bodies, not 86 to 113. With the health alone it is 73 to 100. Three such sieges weigh 419 with both, not 403. `bodies.py` prints this as part 6.

## 1. Bodies a minute

| Level | Sent | Small | Big | Charger, ring 1 / ring 2 | Killed by one person, 1 in 4 / 1 in 2 |
|---|---|---|---|---|---|
| 1 | 9 | 7.5 | 1.5 | 0.4 / 0.8 | 9 / 9 |
| 2 | 18 | 15 | 3 | 0.4 / 0.9 | 18 / 18 |
| 3 | 42 | 35 | 7 | 0.6 / 1.2 | 30 / 41 |
| 4 | 72 | 60 | 12 | 0.8 / 1.5 | 30 / 50 |
| 5 | 112 | 94 | 19 | 0.9 / 1.9 | 30 / 50 |

- "Sent" is without the charger, as on the curve's page.
- **From level 3 or 4 on, a higher level leaves no more bodies.** He cannot shoot faster than 30 to 50 a minute.
- The Knocker and other machines of later rings are not on the curve, so they are not here.

## 2. What one raid leaves, and where

| Raid | Length | Bodies, 1 in 4 to 1 in 2 | If all die | Rounds he shoots | Within 10 m of him |
|---|---|---|---|---|---|
| Short, found while exploring | 1 min | 9 | 9 | 84 to 44 | Almost none |
| Siege, tier 1 | 2 min 10 s | 48 to 61 | 114 | 469 to 341 | 67 to 30 % |
| Siege, tier 2 | 2 min 10 s | 86 to 113 | 189 | 700 to 546 | 88 to 69 % |
| Running daughter, 7 magazines | 3 min | 27 to 57 | 323 | 315 | 83 to 70 % |
| Long stand, 17 magazines | 10 min | 70 to 140 | 1,006 | 765 | 78 to 69 % |

- **The better he shoots, the wider they lie.** But only in the tier 1 siege does a good shot drop most of them 10 to 26 m out. In tier 2, the daughter and the long stand about 70 % lie within 10 m, even for him.
- **In a siege he stands at the fire.** So the heap lies on the fire, the core and the ammo box. He must still find them under it. That is a question for whoever builds the bodies.
- **The core's last blast kills 0 to 6 at once in tier 1 and 22 to 29 in tier 2, on average.** The most in 60 fights was 13 and 34. The hitch in CORPSE-COUNT-1 needs hundreds in one moment.
- He has escaped 30 s after the core is free (my stand-in). Only an escape or his death ends the raid (decided). Then the waves stop, and leftover machines walk off and leave no body.

## 3. Between two visits of the hauler

It comes once each night, so there are 30 minutes between two visits. The numbers in this table are small machines, to compare with 800 and 400.

| What he does in that time | 1 in 4 | 1 in 2 | If all die | Under 800 | Under 400 |
|---|---|---|---|---|---|
| One tier 1 siege | 57 | 71 | 133 | Yes | Yes |
| Three tier 1 sieges | 170 | 213 | 399 | Yes | Yes, by 1 if all die |
| Three tier 2 sieges | 304 | 403 | 669 | Yes | **No, over by 3 at 1 in 2,** and by 19 with the tier rules |
| Four visits to one daughter, 7 magazines each | 130 | 266 | Not possible with those rounds | Yes | Yes |
| 10 minutes, rounds without end | 331 | 542 | 1,180 | **No, if all die** | **No, at 1 in 2** |
| Four players, one tier 1 siege | 226 | 285 | 532 | Yes | **No, if all die** |
| Four players, one tier 2 siege | 406 | 538 | 892 | **No, if all die** | **No** |
| Four players, one daughter, 17 magazines each | 327 | 660 | 1,524 | **No, if all die** | **No, at 1 in 2** |

- **Why three sieges:** the walk of 400 m, the fire, the raid, hiding and the walk home take about 10 minutes.
- **Three sieges lie at three places,** because a sleeper comes back at a new place (decided). They count together only if he sees all three in one picture. The game drops land more than 200 m away.
- **So the fullest single place is a third of each three-siege row.**
- **Four visits to a daughter** need him to camp beside her with 28 magazines. She is the place where bodies can pile up, because she does not move.
- **Co-op comes later.** That each player brings a full siege is decided. I count that for a daughter too, which is mine.

## 4. When one raid is too much

A tier 1 siege that he does not leave, in minutes:

| Limit | All that are sent die | 1 in 2 | 1 in 4 |
|---|---|---|---|
| 200, heavy chargers only | 2.7 | 4.5 | 6.3 |
| **400, final models** | **4.1** | **7.8** | **11.8** |
| **800, grey boxes** | **7.2** | **14.5** | **23** |

- From tier 2, or in a daughter, it is up to 1.3 minutes sooner.
- He shoots 270 to 330 rounds a minute here. So he cannot do it with what he carries.

## 5. Day after day

The hauler has 8 minutes of night and takes 20 a minute: **160 bodies, one place**. The limits here are bodies, not small machines: 686 mixed bodies weigh 800, and 343 weigh 400.

| Bodies a day at one place | Passes 343 on day | Passes 686 on day |
|---|---|---|
| 160 or fewer | Never | Never |
| 200 | 5 | 14 |
| 250 | 3 | 6 |
| 300 | 2 | 4 |

- **One person can pass 160 a day at one place in two ways,** if half his shots hit. He camps at a daughter (226), or he makes one long stand with 20 magazines (166). There is no cap on spare magazines (decided).
- **The whole land fills up.** Each siege is at a new place, and the hauler clears one place a night. With three good tier 1 sieges a day, two places stay each day. After 10 days about 1,200 bodies lie at 20 places, and after 30 days 3,600 at 60. They are too far apart to be a drawing problem, but the game must remember them all.
- **Small fights are never cleared.** It comes only for 20 or more, so a fight of 9 bodies lies forever. Near home that can add up slowly.
- **Nobody has said how big "one place" is.** My stand-in is 60 m round the middle of the bodies. In my count none lies farther than 26 m from him while he stands still.

## 6. If it is too many: least harm first

| | What | Rules it touches | What it costs |
|---|---|---|---|
| 1 | **Far bodies are kept as data.** They are drawn as one cheap shape or not at all. My stand-in: beyond 60 m in raid fog, beyond 150 m on a clear day | None | A simple far shape for each machine. Someone may see it change on a clear day |
| 2 | **The hauler takes more:** 40 a minute, or a second place each night. To keep the whole land from filling, it needs as many places a night as he makes in a day | None that is decided. These are my numbers | He has half the time to save loot while it works |
| 3 | **Bodies he has looted are merged** into one mesh | None. Nobody loots them again | The hauler can take them only as a whole piece. Not measured |
| 4 | **Whole heaps are merged** | None | Each looted body means building the pile again. Hitches up to 77 ms were measured, and much more memory. CORPSE-COUNT-1 advises against it |
| 5 | **The oldest looted bodies sink away** | It bends "bodies stay" | He sees a battlefield get smaller by day |

- **"The hauler takes the oldest first" takes away no body more.** It only saves the fresh loot. It is good for him, but it does not mend this problem.
- **My pick: 1 always, and 2 when co-op or turrets come.** Data for far bodies is needed anyway, because the land under them is dropped at 200 m.
- **Number 1 does not help with a heap at his feet.** That is the co-op case, and there number 3 is the next one to measure.
- On THE-DEAD-1 I picked that the oldest body goes first. That bends a decided rule, so it is now my last choice.

**To the Lead:** no question for the director yet. What should be measured next is a heap of 400 mixed bodies with final models, on a quiet PC, during a raid.

## My stand-ins

| Number | Value | From |
|---|---|---|
| Curve, waves, most alive | As on the page | [RAID-CURVE-2](../raid-tables-1/RAID-CURVE-2.md) |
| One big one in six, health 60 | Agreed that they come; health is a stand-in | [SYS-BRUTE-1](../sys-brute-1/SYS-BRUTE-1.md) |
| Charger | Every 8th wave in ring 1, every 4th in ring 2, one alive at most, 10 hits | RAID-CURVE-2 and today's game. In the count he can shoot it from any side, so it dies too easily |
| Ring of each raid | Tier 1 and exploring 1, tier 2 and the daughter 2 | Mine |
| Core free | 100 s after the raid starts | RAID-CURVE-2. For tier 2 it is mine |
| He shoots from | 26 m, 0.4 s to the next machine | [SYS-RAID-DAY-2](../sys-raid-day-2/SYS-RAID-DAY-2.md) |
| 7 and 17 magazines | What he carries, and that plus the box of 10 | [SYS-RAID-DAY-3](../sys-raid-day-3/SYS-RAID-DAY-3.md) |
| Hauler | 2 min after dark, 20 a minute, from 20 bodies, one place | [THE-DEAD-1](../raid-tables-1/THE-DEAD-1.md) |
| Loaded land | Dropped beyond 200 m | `WorldSettings.cs`, read at `95b65c103` |

## Not checked

- Scavengers. They take loot by day, but in my rules the empty body stays, so the count does not change.
- Night attacks on his home, and patrols of 3. They are too small to matter in one night.
- Fights that end late in the night. Their bodies wait for the next night, so one place can hold two days.
- Whether machines fall down slopes into one heap.

The count is [bodies.py](bodies.py). It takes about half a minute.
