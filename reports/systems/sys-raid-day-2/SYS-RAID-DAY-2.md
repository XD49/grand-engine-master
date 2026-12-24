# SYS-RAID-DAY-2: my raid count beside the ten bot runs

Systems, 24 Dec 2026. Tier 1 only. Sheet: `SYS-RAID-DAY-2_sheet.png`. Sums: `sums2.py`, `sums2_out.txt`.
The runs: `survival/sleeper-1` at `8ca10b18a`, `reports/sleeper1/STEP-3_walk_gate.md` and `walk/facts30walk_seed1_run1..10.txt`. Seed 1, sleeper 1, noon.
**I ran nothing in Unity.** I read the ten files and the code, and counted again.

**Short answer**
- **SYS-RAID-DAY-1 was wrong for the crash world.** I counted 585 rounds. The bot had 71 to 129 when the fire was lit.
- With the bot's rounds, my count also says he dies: at 98 to 118 s if 15% to 30% of his shots hit. The bot died at 95 to 123 s.
- **To hold until the ice is off, a careful person needs all five ammunition cases at the crash (about 313 rounds, less what the patrol costs him) and one hit in four shots.** I cannot count whether he then gets home.
- **The cold on the walk is the approved rule, not a fault.** The day is free in made clothes (+6). The bot wore the coat (+3).

## Weak points first

1. **Nobody has won this raid yet.** My "what he needs" is a count, not a run.
2. **The run home is not in my count.** Two bots here got the core, one of them in an earlier run at 08:00. Both died, 3 m and 61 m out, with an empty gun and 40 machines alive.
3. **The 9 of 10 good escapes I quoted in version 1 came from the siege test scene.** They say little about this place.
4. **The share of shots that hit is still a guess for a person.** The bot's kills fit about 15% to 33% in my count.
5. **My count has no eye hits (one shot kills), no patrol, no breaker and no wood pulled off the fire.** He also stands still in it.
6. **Only seed 1 and sleeper 1 have been tried.** The height of the ground along the walk is not in the files, so part of the cold is worked out backwards.
7. **There are no walls in my count.** The approved sleeper road says "walls yes" (DECISIONS.md, line 44). The bot built none either. So I cannot say how much a wall helps.
8. **I did not check that he can make the clothes in the crash world on this branch.** No bot has done it.

## My number, the bot's number, why

| | SYS-RAID-DAY-1 | The bot | Why they differ |
|---|---|---|---|
| **Rounds** | 585 carried, 450 more in a box | 128, 71, 123, 129, 129 and 117 when the fire is lit | **My wrong assumption.** I took the test scene's setup of 20 Dec. In the crash world he wakes with 1 spare magazine, and each of 5 cases holds 1. The bot opened one case |
| **Rounds he uses to the ice off** | about 310 at 25% hits | 71 to 129, then empty, in all six raids | The same: he had no more |
| **Rounds for one kill** | 8 at 25% hits | 6.1 to 14.2 | The bot's aim. It holds the trigger, and the rifle spreads from 0.5° to 4° |
| **Kills** | about 38 | 5 to 21 | Rounds, then aim |
| **First wave after the fire is lit** | 10 s | about 21 s | **A rule I missed.** The waves start when the Watcher finds him, not at the first beat |
| **Machines sent before the ice is off** | 68 or more | 53 (7 waves) | The same rule: waves 8 and 9 are now later |
| **Alive when the ice is off** | about 39 | 33, in the one run of the ten that got there. The five that died first left 23 to 36 | Close, but for other reasons: I had more waves and more kills |
| **Killed by the last blast** | all within 8 m, about 2 | 0 (8 in the earlier run) | **Where he stands.** See below |
| **New machines after he takes the core** | none | 33 became 40 | **My mistake.** The Watcher's waves wait 10 s and then go on. Waves 8 and 9 come at about 134 and 139 s, while he runs |
| **Held until the ice was off** | 95% at 25% hits | 1 of the 6 that fought | The rounds |
| **Health at the start of the fight** | 100 | 23 to 37 | He froze while he felled the tree. **It did not decide the fight:** by the fire he has it back in about 100 s. In my count 35 or 100 gives the same result |
| **Walk to the sleeper** | 184 s | 229 to 232 s | The bot goes round the water and gets tired: 1.7 m/s, not 2.2 |
| **Warmth lost on the walk, in the coat** | 57 | 86 | The slower walk 15, the height and the hill 14 |

**The check:** I gave my count the bot's rounds and nothing else new but the later first wave and its 26 m shooting distance. At 20% to 30% hits it gives 13 to 19 kills and death at 105 to 118 s. So the fight in my count is about right, and the ammo in it was wrong.

**A correction to the order's numbers:** the kills are 5 to 21 and not 12 to 21. Run 2 had one magazine less and killed 5.

## How the ten runs ended

| End | Runs |
|---|---|
| Torn down in the raid with an empty gun | 1, 2, 3, 8, 10 |
| Torn down on the run home, gun empty | 9 |
| Torn down by the patrol, with wood in his arms and the rifle on his back | 6, 7 |
| Froze | 4 at the fire spot, 5 on the walk |

**The four that never fought all died of the cold or with wood in their arms.**

## The cold on the walk

**The approved rule** (DECISIONS.md, lines 196 and 197): the flat day feels -6 without clothes, made clothes give +6, and there is no cold by day on low ground **once he is clothed**. A coat is half of that.

| | Feels on flat ground | Warmth lost in the bot's 231 s |
|---|---|---|
| No coat | -6 | 144: he cannot get there |
| **Coat +3 (the bot)** | **-3** | **72 on flat ground, 86 in the runs** |
| Made clothes +6 | 0 | 0 on flat ground, about 14 with this hill |

- **The other 14 are the height.** Each metre up is 0.06° colder, and the sleeper stands 24 m higher than the crash (measured: `reports/world/crash-watcher/facts29sleepers_seed1.txt` at `8ca10b18a`, line 3). There the coat feels -4.4. The last 20 s of the run show -4.6.
- **From 180 to 210 s he lost more, as if it felt -5.4.** The rule has a step: about 34 m over the crash the wind begins to count, and it feels 2.5° colder at once. I think the way goes over such a rise for some seconds. That is a guess. The files give no heights along the way.
- **That step may not fit an approved rule.** DECISIONS.md, line 38 says made clothes keep out wind up to 2 m/s, and the wind grows with no step at a cliff edge. The step here is in the cold rule in the code (`Felt.cs`). If made clothes keep that wind out, he loses less than the 14.
- **Then the tree and the wood cost 80 to 90 s more,** about 40 warmth. He has 11. So his health falls before he lights the fire.
- **In made clothes he would arrive with about 83 warmth** and light the fire with about 70.

## What a careful person needs to win it once

**1. Before he goes**
- **All five cases at the crash.** They lie up to 63 m from where he wakes. The round is about 225 m, or 2 minutes. Then he carries 6 spare magazines, all there are at the crash. (Decided 25 Dec, not built yet: no cap, magazines stack in the pack, 6 in a slot. An ammo case fills him up to 6. If he holds F, he takes more.) He wakes with 43 in the rifle, so that is 313 rounds.
- **In the coat that round costs 32 to 41 warmth, and the walk costs 86 more.** So with only the coat he must warm up before the walk, and again before the fight.
- **Made clothes, not only the coat.** In them the round costs nothing on low ground.
- **He shoots the patrol's three machines first, before he takes wood in his arms.** They killed two of the ten. In the six raids 4 to 62 rounds were gone before the fire was lit.

**2. Rounds and kills**

300 counted fights for each number. How often he lives until the ice is off:

| Shots that hit | 128 rounds (the bot, run 1) | 180 (3 spare) | 225 (4 spare) | 270 (5 spare) | 313 (6 spare) |
|---|---|---|---|---|---|
| 20% | 0% | 15% | 62% | 89% | 93% |
| **25%** | **3%** | 66% | 98% | 100% | **100%** |
| 30% | 24% | 95% | 100% | 100% | 100% |
| 40% | 92% | 100% | 100% | 100% | 100% |

- **About 29 kills of the 53 that come, with about 230 rounds.** That is 8 rounds a kill.
- **Four spare magazines are just enough at one hit in four.**
- **The patrol comes off the 313.** If it costs him 4 rounds, about 80 are left for the run. If it costs 62, he starts the fight with about 251. Then he still lives at one hit in four (100%), and 83% of the time at 20%. But only about 20 rounds are left for the run.
- With slower hands (1 s to the next machine) 25% gives 80%, and 30% gives 97%.
- **With 128 rounds, as in run 1, he needs four hits in ten.**
- Short bursts help. The spread grows with every shot and settles in about a third of a second. An eye hit kills with one round.

**3. Where he stands**
- **During the fight: about 3 to 4 m from the fire.** Flames within 1 m of his feet burn him. The bot stood right for that.
- **In the last seconds he must be nearer the block.** The blast kills within 8 m of the middle of the block. The bot stood 7 m from it. In run 9 the blast killed 0 and threw 5. So I think those five stood on his far side, outside the ring. The files do not give their places.
- **Beside the block, about 1 m from its side, is a good spot by the numbers:** 2.6 m from its middle and 4.3 m from the fire. Everything that bites him there dies in the blast. Nobody has tried it.

**4. The run**
- The ice is off at 120 s. **He has until about 134 s before wave 8, and the breaker comes with it.** The bot needed 4 s to take the core.
- If he goes at 122 s he is about 38 m out when wave 8 is born, 40 to 55 m from the sleeper. None is born within 25 m of him.
- About 24 machines are still alive then. **So he should keep one full magazine for this and not stop to fight.** That works only if the patrol costs him few rounds.

## Two things for the Lead

1. **"The ammo stays as it is for the first play" (DECISIONS.md, line 17) was approved with 12 spare magazines and a box. The crash world had 6 spare at most and no box.** (Closed: the box was decided on 24 Dec, and on 25 Dec that the cap goes away. That is not built yet.) My pick: leave it as the crash world has it. By my count six is enough, and the cases give him something to look for.
2. **The next bot run would prove more with two changes to the bot, not the game:** it opens all five cases, and it wears made clothes. Then a death means the fight and not the ammo or the cold.
