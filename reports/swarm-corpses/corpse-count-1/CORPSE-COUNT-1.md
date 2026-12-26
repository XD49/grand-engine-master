# CORPSE-COUNT-1: how many dead machines can we leave lying?

27 December. A measurement on an empty test field, branch `survival/corpse-count-1`. No raid code is changed and nothing is merged into the play build.

## Answer

- **Freeze a body when it comes to rest, turn its colliders off, and draw all bodies in batches.** Each body stays one entry in a list, so it is seen where it fell and is looted alone.
- With 3.5 ms a frame for bodies, my best timings hold **1,600 small swarm machines** or **about 700 chargers**. Only one run of four reached each of those. The number I would plan on today is **800 swarm machines or 400 chargers**: the two quieter runs held 800 swarm machines, spread and heaped, and 400 spread chargers. Heaped chargers held 400 in one run only.
- With final models about as heavy as my stand-ins, plan for **about 400 swarm machines or 200 chargers**. The best timings read about 750 and 250.
- Live ragdolls hold at best about 250 swarm machines or 100 chargers.
- **I cannot say if that is enough.** Nobody has given the number of bodies one raid leaves, or how many raids pass before the hauler comes.
- **Bug to name:** with colliders on, the real player can be trapped among dead chargers. Of the same 30 heaps, 1 trapped him with bare hands (heap 14) and 2 others trapped him with climbing gear (heaps 1 and 4). So 3 of the 30 held him in one state or the other.

## Weak points first

1. **The 3.5 ms is my assumption.** I found no locked frame budget. The crash world uses about 8 to 13 ms of the 16.7 ms a frame at 60 fps, so about 3.6 ms is left in the worst case and 8.7 ms in the best. That is a rough sum of two timings, a drawn frame and the game loop, from `reports/world/crash-watcher/facts_seed1.txt`, `2`, `3` and `7` (commit e2af01ec2, 20 December). They were taken at 1280 x 720, at night from the spawn, and their lines name no raid. **So the time left during a raid, at 1920 x 1080, in today's build is not known, and it is likely less.**
2. **The Knocker is not in the game code.** I used the big raid enemy that is there, the four-legged charger (2.0 x 1.3 x 3.0 m).
3. **No machine has a ragdoll today.** The live form is a test ragdoll of mine: one body and four legs on joints.
4. **Both machines are grey boxes** (60 and 852 triangles). The heavy rows use stand-ins of 2,940 and 9,168 triangles. Real models with several materials will cost more.
5. **The timings are noisy.** Other editors ran on the PC. Each number in the table is the lowest of four runs, because outside noise should only add time. The empty-field picture ranged from 2.35 to 8.36 ms. The second table shows how far the runs lie apart. A run on a quiet PC would settle it, and it is not done.
6. **It was the editor in batch mode on an empty field**, not a finished build and not the crash world. The main thread and the card are timed one after the other, which makes the cost look higher than in play.
7. **The key presses are a simple bot**: eight directions, first walking, then with Space. A person may get out where it did not.

PC: Ryzen 5 7600, RTX 5060 Ti, 31 GB, Direct3D 12, 1920 x 1080, quality level "PC".

## The table

Added milliseconds a frame over the empty field (2.35 ms). Physics is included for the live form. The last column is the largest count inside 3.5 ms, read between the tested steps. Where noise made a smaller count look dearer than a larger one, the dearer number is used.

| Machine | Form | Lying | 50 | 100 | 200 | 400 | 800 | 1600 | Fits in 3.5 ms |
|---|---|---|---|---|---|---|---|---|---|
| Small swarm machine | Live ragdoll | spread | 1.6 | 1.6 | 2.5 | 4.8 | 9.2 | 16.7 | 280 |
| Small swarm machine | Frozen, own objects | spread | 0.9 | 1.1 | 2.0 | 4.0 | 8.3 | 12.2 | 340 |
| Small swarm machine | **Frozen, drawn in batches** | spread | 0.5 | 1.1 | 1.1 | 1.1 | 2.5 | 3.0 | 1,600 or more |
| Small swarm machine | the same, heavy stand-in | spread | 0.4 | 0.9 | 1.0 | 1.8 | 3.7 | 5.1 | 760 |
| Small swarm machine | Frozen, one mesh a pile | spread | 0.1 | 0.3 | 0.4 | 0.7 | 2.0 | 2.2 | 1,600 or more |
| Small swarm machine | the same, heavy stand-in | spread | 0.3 | 0.3 | 0.7 | 1.3 | 3.0 | 3.3 | 1,600 or more |
| Small swarm machine | Live ragdoll | heaped | 0.8 | 1.8 | 2.8 | 5.5 | 12.4 | 23.8 | 250 |
| Small swarm machine | Frozen, own objects | heaped | 0.6 | 1.0 | 1.6 | 3.7 | 7.9 | 15.8 | 380 |
| Small swarm machine | **Frozen, drawn in batches** | heaped | 0.1 | 0.6 | 0.6 | 1.4 | 2.0 | 2.9 | 1,600 or more |
| Small swarm machine | the same, heavy stand-in | heaped | 0.3 | 0.5 | 0.9 | 2.5 | 3.4 | 5.6 | 830 |
| Small swarm machine | Frozen, one mesh a pile | heaped | 0.0 | 0.0 | 0.0 | 1.0 | 1.0 | 1.0 | 1,600 or more |
| Small swarm machine | the same, heavy stand-in | heaped | 0.0 | 0.0 | 0.3 | 1.5 | 1.8 | 3.7 | 1500 |
| Charger | Live ragdoll | spread | 1.6 | 2.9 | 4.7 | 8.9 | 15.8 | 24.2 | 130 |
| Charger | Frozen, own objects | spread | 1.1 | 1.8 | 3.4 | 6.3 | 9.9 | 19.9 | 200 |
| Charger | **Frozen, drawn in batches** | spread | 1.1 | 1.1 | 1.6 | 2.6 | 3.7 | 5.5 | 720 |
| Charger | the same, heavy stand-in | spread | 1.2 | 1.6 | 3.0 | 4.2 | 6.3 | 9.9 | 270 |
| Charger | Frozen, one mesh a pile | spread | 0.3 | 1.1 | 1.5 | 1.9 | 2.4 | 4.6 | 1190 |
| Charger | the same, heavy stand-in | spread | 0.7 | 1.4 | 2.4 | 3.2 | 5.3 | 8.8 | 440 |
| Charger | Live ragdoll | heaped | 1.4 | 3.4 | 4.8 | 8.3 | 14.5 | 28.5 | 100 |
| Charger | Frozen, own objects | heaped | 1.1 | 2.4 | 3.5 | 6.2 | 10.6 | 29.5 | 200 |
| Charger | **Frozen, drawn in batches** | heaped | 1.1 | 1.9 | 1.9 | 2.7 | 3.7 | 9.0 | 710 |
| Charger | the same, heavy stand-in | heaped | 1.5 | 2.2 | 2.9 | 4.6 | 7.1 | 13.9 | 260 |
| Charger | Frozen, one mesh a pile | heaped | 0.5 | 1.4 | 1.4 | 1.7 | 3.0 | 4.9 | 1000 |
| Charger | the same, heavy stand-in | heaped | 0.4 | 1.8 | 2.0 | 3.3 | 5.3 | 9.1 | 440 |

- **Frozen, own objects** saves the physics, but it draws as slowly as the live form.
- **Spread or heaped** changes the live form most: at 1,600 swarm machines 16.7 ms spread, 23.8 ms heaped. In heaps nearly all of them never came to rest in 15 seconds.
- **While 1,600 live bodies fall**, a physics step took 15 to 25 ms on average in the two quieter runs, with a single step of 418 ms. So hundreds of deaths in the same moment are a hitch in every form, because each body falls before it is frozen.
- **Memory** is small (under 100 MB at 1,600) in every form but merged heavy meshes. Those take about 230 MB for 1,600 swarm machines and 670 MB for 1,600 chargers, plus about 320 and 1,100 MB on the card. The card readings are rough.
- **A merged pile must be built again each time one body is taken.** In run 1 one pile took 0.1 to 1 ms on average in most rows, 3.4 ms in the worst row (1,600 heavy chargers in heaps), with single hitches up to 77 ms. The noisy runs were worse.

## How far the four runs lie apart (frozen, drawn in batches)

Added milliseconds in runs 1, 2, 3 and 4, over the same empty field (2.35 ms). Runs 1 and 4 were the quieter ones. Bold is inside 3.5 ms.

| Machine | Lying | 400 bodies | 800 bodies | 1,600 bodies |
|---|---|---|---|---|
| Small swarm machine | spread | **1.4** / **3.4** / 8.9 / **1.1** | **2.6** / 9.4 / 12.1 / **2.5** | **3.0** / 10.8 / 13.5 / 3.8 |
| Small swarm machine | heaped | **1.7** / 4.3 / 5.6 / **1.3** | **2.0** / 7.9 / 7.1 / **2.1** | **2.9** / 38.5 / 13.1 / 3.9 |
| Charger | spread | **2.7** / 21.2 / 10.6 / **2.7** | 4.2 / 32.0 / 13.8 / 3.7 | 5.5 / 34.1 / 10.3 / 12.3 |
| Charger | heaped | **2.7** / 13.7 / 6.3 / 9.8 | 3.7 / 9.1 / 5.9 / 7.9 | 10.5 / 13.2 / 9.1 / 18.6 |

## Walking, and getting trapped

Bodies were dropped close round him, then frozen. The real player is `PlayerRig` with the game's move rules, driven by keys. Its code is the same in this branch and in the play build 395e1f927. The heaps were rebuilt body for body for him, and their checksums match.

| 30 heaps each | Plain test body | Real player, bare hands |
|---|---|---|
| 4 chargers, frozen, colliders on | trapped 6 | **trapped 1** (heap 14) |
| 14 swarm machines, frozen, colliders on | trapped 0 | trapped 0 |
| 4 chargers, live ragdolls (not the same heaps) | trapped 0 | trapped 2 |
| 14 swarm machines, live ragdolls | not run with 30 | trapped 0 |

- **Climbing helps but does not cure it.** On the same charger heaps he got out of 5 of the 6 that held the plain body.
- With climbing gear he was trapped in 2 of the same 30 charger heaps, 1 and 4. He got out of those two with bare hands, and out of heap 14 with gear. Nothing in the play build gives him gear.
- **Crossing heaps** (14 m, colliders on): swarm heaps 16 of 16, about 10 s each. Charger heaps 9 of 16; in the other 7 he was not across after 60 s.
- **Colliders off:** the plain body was never held and was out 10 of 10. I did not run the real player there.
- The cost of walking among them is nothing to plan for: at most 0.06 ms a step.
- **Dead bodies stop living chargers.** With colliders on, a charger crashed into a dead one or a heap and was stunned in 6 of 6 charges. With colliders off it reached the player in 6 of 6.

## Bodies stay till the night hauler takes them

Tested with 1,600 bodies lying, colliders off:

- **He can loot them one by one.** All 25 swarm machines of one heap and all 5 chargers of another were picked by looking at them, and taken singly. No collider is needed: the pick reads a list, as the world does for things lying about.
- **It is cheap.** Finding the body took at most 1.1 ms on a first call and mostly far less; taking it out of the drawing took under 0.1 ms on average.
- **The rest still lie and are still drawn.** After the looting 1,575 swarm machines and 1,595 chargers were left in the list, and the same numbers were drawn.
- **It was tested from the top down only.** The test takes the highest body first and aims exactly at its middle, from up to 12 sides. Picking a body from under others was not tried.
- This is a test pick, not the game's own loot key, and there is no hauler yet.

What colliders off costs:

1. **He walks through the bodies.** It will look wrong on a charger the size of a car. Slowing him inside a body is a design choice, not tested.
2. **Bullets and the camera pass through them too** (read from the code, not tested).
3. **A frozen heap does not fall.** If the hauler or the player takes a body from below, the ones on it hang in the air: 31% of the heaped swarm machines (489 of 1,600) and 16% of the chargers (262) lie on others. Take the top one first, or let the ones above fall again and freeze again. Neither is built.

## Recommendation

1. Let a machine fall, then freeze it when it rests, or after a few seconds if it does not.
2. Turn its colliders off. With the plain body that removed the trap (out 10 of 10); the real player was not run with colliders off. It also ended the stunned chargers.
3. Draw it in batches from a list. Loot by what he looks at, else the nearest body in reach.
4. Do not merge piles. It draws somewhat faster, but every looted body means building the pile again, and it needs far more memory with real models.
5. Measure again with the final models and in a built game.

**What the play build does today:** a dead swarm machine sinks away after 8 seconds (at most 384 drawn), and a dead charger is removed after 12. Both must change for bodies to stay.

## Pictures

![Heap 0, four frozen chargers round the real player. He got out of this one; heap 14, which trapped him, has no picture.](trap_charger_real_player_bare_hands.png)
![1,600 swarm machines in heaps, frozen, colliders off, drawn in batches](loot_swarm_before.png)
![The same field after 12 bodies of the front heap were looted one by one](loot_swarm_half.png)

They are very dark because that is the game's own colour for a dead machine.

Data: `count.csv`, `count_r2.csv` to `count_r4.csv`; `facts_walk.txt`, `facts_charge.txt`, `facts_real.txt`, `facts_loot.txt`. Code: `Swarm/Editor/CorpseCount*.cs`; the test assembly gained two references (AnimMix, Rig).
