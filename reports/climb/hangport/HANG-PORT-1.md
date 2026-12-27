# HANG-PORT-1: he hangs on a slope with W held

Branch `survival/hang-port-1`, code commit **7867422a0**, on 3c907c0f7. Two files: `FreeClimber.cs` and `FreeClimberSlope.cs` (`Assets/_Survival/Anim/Mix/FreeClimb/`). No collider, no other player, camera or world file.

There were two mends. The first (e3e52a707, pushed as 0c04e061f) did **not** end the hang in the hull's mouth on seed 1. The second (7867422a0) does. A result below that comes from the first mend says so.

## Finding: a tumble on a slope costs nothing in the world; only the playground listens for it

- When his stamina runs out on a slope he loses his hold and goes down it. The climb code works out the height and the hurt by the fall rule and says so: `FreeClimber.Tumbled`, `Assets/_Survival/Anim/Mix/FreeClimb/FreeClimberSlope.cs`.
- Only `Assets/_Survival/Playground/PlaygroundFreeClimb.cs` (line 46) takes that hurt off his health. It starts only where a `PlaygroundHost` is in the scene.
- In the world, `Assets/_Survival/Camp/FallHurt.cs` takes `MoveBody.Fell` only. **The link would go there**, beside `body.Fell += Landed`.
- Read in the code of the play commit 321f8f238 and of this branch: the same in both.
- **Not added, by the Lead's order.** What a tumble should cost is the director's to decide. With the link in, some of the hang places below would hurt or kill him.
- So each way off has two costs below: in this build, and by the fall rule if the link existed.

## What is not good, first

1. **Four steep places still hang him**, all on seed 1 (table below). At three of them left Ctrl drops him 6 to 12 m. The mend for this is owed after the first play.
2. **In this build no way off was seen to be free of cost at (20.1, -163.9).** Only left Ctrl was tried there, and it kills by the fall rule. More tries are queued.
3. **S is not a sure way down on long slopes.** On trodden snow he stood after 2 of 24 hangs within 20 s of S (5 of 24 with the first mend). Left Ctrl: 48 of 48 on his feet, no fall, at those places.
4. **He still takes hold for a moment in the seed 1 mouth** on most walks. In all runs he got through in 4.2 to 18.8 s; the longest stops were 2.6 s and one stand of 6.8 s. A walk that never takes hold would need a change to what he may take hold of.
5. **On seed 2 he can stand still on his feet at the start of the walk out**, at (39.5, -105.2) inside the hull: 2 of 70 walks earlier, then 13 of 20 with the mend in one load of the game. It has not come back in the 240 walks out since. **Cause unknown.** See "The stand".
6. **It is a small change of a climb rule**, with climbing gear on too (next section).
7. **It does nothing for the seed 1 bank.** He still takes hold there (20 of 20). That is BANK-PORT-1.
8. Nobody has played it by hand. All of this is by test keys.
9. **The full climb gate has not run on this.** It was red before my work (582 red lines). It runs after the slope places.
10. **On seed 1 he can stand still on his feet while sprinting in through the mouth**, at (-19.2, -153.9), with the mend and without. It can last longer than 15 s. S, or S and then D, freed him 4 times of 4. See "The stand".

11. **A gap between the two rules is still in the code.** With the view more than about 109 degrees off straight up, the side counts as open at first, so neither mend starts. With packed snow beside and below him he can still hang there. It came once in 180 trodden walks with the first mend, at (-7.9, -125.7), 113 degrees off (`runs/trace_last_hang.txt`), and not in the 180 with the second. That is too few to say it is gone.
12. **The full length of most seed 1 stands is not known.** Outside the in-turns run the test cut them at 3 s and went on to the key tries.

**The stand is now its own task, STAND-1,** by the Lead's order. Its test (every frame of a stand, and rises on open ground) runs next.

**Still running, to follow as an addendum:** the slope places on seeds 2, 3 and 1 with the second mend, Coder 4's four stuck places, and the last tries at the steep places. After that the full climb gate.

**The play branch has moved** (fe0738cc4). It changes one other file of the climb folder, `FreeClimberMore.cs` (5 lines, look-through). This branch still merges with it without a clash on paper. Not compiled or run together.

## What it does

- Looking along a slope, W is a way sideways. Where the side was refused he hung with W held.
- Now W takes him up past the place, and S down. Where up gets nowhere for 0.8 s, W takes him down past it.
- **New in the second mend:** where his way leads clearly down the slope (the view about 101 to 109 degrees off straight up when the side is refused), W takes him down at once, and keeps to it while the side is refused.
- Why it was needed: in the mouth his view was 109 to 111 degrees off straight up. At 109 W took him up, at 111 down. He swayed between the two and hung.

## What the second mend could let through that was stopped before

It acts only on slopes that bare hands can hold, only where the side is refused, and only with the view 30 degrees or more off the slope.

- **W may take him down** in some places where the first mend took him up or left him hanging.
- **Packed snow no longer stops him while he goes down that way.** To the side and upward it stops him as before. Ice, overhang and too steep still stop him everywhere.
- **What he may take hold of has not changed.**
- With climbing gear on the same applies on those slopes. On faces that need gear it does nothing (0 frames at work on 6 faces of 62 to 64 degrees).

## The hang in the hull's mouth

W held along the game's own way on foot, bare hands, noon. A hang is less than 0.3 m of way in 3 s while on the wall. "Old" is this build with the mend switched off.

| seed | way | old | first mend | second mend |
|---|---|---|---|---|
| 1 | out, (-20.4, -153.4), face 43 deg | 4 of 5 hang | 0 of 5 | 0 of 15 |
| 1 | in, (-21.3, -153.6), face 46 to 47 deg | 5 of 5 hang | **5 of 5 hang** | **0 of 15** |
| 2 | out and in | 0 of 30 | 0 of 20 | 0 of 70 |
| 3 | out and in | 0 of 30 | 0 of 20 | 0 of 70 |

- On seed 1 the second mend's 30 walks are 20 along the way and 10 straight at the end. The runs on seeds 2 and 3 also hold sprinting and starts 0.3 and 0.6 m to the side.
- It is seed 1 of the three seeds walked. Other seeds are not known.
- **It is the same hang the gate player met**: the snow bank `COL_BERM_Wedge_Nose_Open`, faces 46 and 48 degrees, "no hold that way", at (-21.2 to -21.4, -153.5 to -153.6). It stuck in 5 of 9 walks on play build 395e1f927.
- **With the first mend**, one try each: W held 1.0 s more took him off (a stop of about 4 s in all). W with the view turned back: 6.1 s. Ctrl: at once. S: 2.5 s. No key: still hanging after 20 s. No health lost.

**Seed 1 again with sprinting, starts 0.3 and 0.6 m to the side, and the rifle out:**

| in his hands | old, out | old, in | second mend, out | second mend, in |
|---|---|---|---|---|
| nothing | 9 of 15 hang | 10 of 15 hang | 0 of 35 | 0 of 35 |
| rifle, forced from the start | 8 of 15 hang | 8 of 15 hang | 0 of 35 | 0 of 35 |

- 40 of the 70 walks in each row start to the side, and 20 of those sprint. The longest stop in one place was 1.8 s.
- **One of these 140 walks stood still on his feet** at (-19.2, 17.8, -153.9), 4.1 m from the end: on the way in, sprinting, from 0.6 m to the side, bare hands. It is not a hang; he was off the wall. **Seen once in 140, cause unknown.** The same start got through the other six times. Then 40 walks from that start on the old way and 40 with the mend, half of them in: **he stood still in none of them, on either.** So the cause and what gets him moving again are still unknown. In the same walks the old way hung 7 of 20 going in, the mend 0 of 20.
- **From that start the mend is slow every other time:** 16.8 to 17.8 s in 10 of the 20 walks in, about 5 s in the other 10. The old way took 4.7 to 12.0 s in the 13 walks where it did not hang. No single stop with the mend was longer than 1.2 s.

## The stand: on his feet, W held, going nowhere

A stand is counted when he is on his feet with W held and moves less than 0.3 m in 3 s. All walks here start 0.6 m to the side and sprint.

**Seed 1, going in, at (-19.2, 17.8, -153.9), on the open nose wedge beside the hull**

| run | way | through | hangs | stands |
|---|---|---|---|---|
| old way first, then the mend, one load | old | 13 of 20 | 7 | 0 |
| | mend | 20 of 20 | 0 | 0 |
| each way from its own fresh load | old | 12 of 20 | 4 | 4 |
| | mend | 10 of 20 | 0 | 10 |
| fresh load, the start out moved | mend | 17 of 20 | 0 | 3 |
| the same again, with key tries | old | 14 of 20 | 3 | 3 |
| | mend | 17 of 20 | 0 | 3 |
| **in turns, the same stamina** | old | 14 of 20 | 6 | 1, then through |
| | mend | 19 of 20 | 0 | 2, one of them then through |

- Walks not straight through in the fresh loads: 10 with the mend, 8 on the old way. 10 stands against 4 is not proof of a difference between the ways.
- **All seed 1 runs of the table added up:** 18 stands in 100 walks with the mend, 8 in 80 on the old way. Order, load and start differ between the runs, so this proves nothing for or against the mend.
- **Walk times**, in turns with the same stamina, the walks that got through: middle 14.8 s with the mend (19 walks, 7.3 to 18.8), 11.9 s on the old way (14 walks, 8.0 to 17.0). The old way's 6 hangs are not in its number.
- **What the slower walks are made of: the walks the old way hangs in.** The two ways ran in pairs with the same stamina. In the 6 pairs where the old way hung, the mend got through, 5 times in 18.3 to 18.8 s and once in 11.8 s. In the 13 pairs where both got through, the mend was 0.4 s slower on average, nearly all of it from one pair (16.1 s against 11.6 s, the mend at work 77 frames). Where the mend was not at work the times are alike.
- So the slower walks are not the stand in small. On the wall he spends 7.8 to 8.2 s in those five.
- **What holds him:** he wants to go at 2.4 to 2.7 m/s and his body does not move. He touches the wedge `COL_BERM_Wedge_Nose_Open` and `HULL_Nose`. The next point of his way is 0.9 m ahead, with nothing in front of him on the rays.
- **How long:** in the in-turns run he moved again after 6.8 s (mend) and 7.1 s (old way), when his stamina reached 0. A third, with 100 stamina at the start, still stood after 20 s of sprinting, where the test stops.
- **Letting go of Shift with W held on frees him most times, not always:** 18 of 24. One of the 18 had a longer try (5 s, 7.0 m). **6 of 24 did not move at all in 12 s**, 5 with the mend and 1 on the old way. In those 12 s the mend's state was wiped, the climb was switched off and the enemies' boxes were off, 3 s each. So neither the mend nor the climb was holding him.
- **Pulling back frees him.** In 4 of those 6 every other key was tried, 3 s each. S alone took him 4.1 and 4.5 m away in two. In the other two S took him 0.8 m back, A nothing, and D then 3.2 m away. No health lost. A jump and Ctrl were not reached, so they are not tried.
- My first message to the Lead and the Checker said W held on frees him "every time". That was true of the first 14 only.
- **The mend does not run there.** 0 frames at work in all 29 stands where it was counted, its flags off, the climb's mode Off. In the code `FreeClimber.Update` returns when the mode is Off, before any line of the mend.
- So it comes from how his body meets the wedge and the hull. Why he sticks there is not found. A mend would be in the walker or in the shapes of the wedge and the hull, not in the climb.
- Why the first run gave no stand and the later ones did: not known. That run did not print his stamina or the snow at the start.

**Seed 2, going out**

| run | old way | mend |
|---|---|---|
| old way first, then the mend, one load | 0 of 20, and 1 slow creep | **13 of 20** |
| the same again | 0 of 20 | 0 of 20 |
| in turns | 0 of 20 | 0 of 20 |
| fresh loads, 40 walks each | 1 slow creep of 20 | 1 slow creep of 20 |
| fresh loads, 10 walks each, four of each way | 0 of 20 | 0 of 20 |
| fresh loads again | 0 of 20 | 1 slow creep of 20 |
| in turns, the same stamina | 0 of 20 | 0 of 20 |

- **The 13 are not explained.** They were at (39.5, -6.6, -105.2), every walk out from the 8th on, the same place as the two stands in the 70 walks. The mend's frames were not counted in that load. He took hold in none of its walks.
- After each of the 13 the test tried W for 5 s without Shift: held on, after a pause, or with the view 45 degrees off. In 11 of the 13 he moved 0.1 m at most.
- The test sets him down there with 3 cm of his body in the hull's skin. That may matter; it is not shown. "The start with room" found no better spot on seed 2 and used the same start.
- **The slow creep** is another thing, 4 walks in all: 3 in the fresh loads, 1 on the old way in the first load. At (39.4, -7.5, -103.4), stamina 0 where it was read (the fresh loads), creeping up the 26 degree hull floor at 0.28 to 0.29 m/s. He crept on at the same pace with the mend wiped and with the climb off, on both ways.
- Going in on seed 2: 0 stands on both ways in every run.

Logs: `runs/stand_*.txt`, the runs with 0 as well.

**What he reads to his sides at the hang** (the climb steps off to the side where the ground is under 37 degrees and there is room to stand):

| place | right, 0.35 / 0.55 / 0.75 m | left |
|---|---|---|
| out, (-20.4, -153.4) | 48 / 48 / 56 deg | 49 / 49 / 45 deg |
| in, (-21.3, -153.6) | 46 / 46 / 46 deg | 44 / 44 / 44 deg |

No room to stand at any of them. So there was nowhere to step off to, and my earlier reading of flat ground (19 degrees) beside him was wrong. The mend does not rest on it.

## The four steep places left, seed 1

He takes hold at 44 to 55 degrees, where bare hands may, and moves onto a face of 61 degrees, where they may not. There every way is refused. These figures are from the first mend; the rerun comes as an addendum.

All times count from the hang, not from taking hold.

"This build" is the health he loses in the game as it is. "With the link" is the cost by the fall rule if a tumble counted (see the finding).

| place | way off | drop | on his feet | this build | with the link |
|---|---|---|---|---|---|
| (19.9, -214.0) | left Ctrl | 11.5 to 11.9 m | dead | **105 to 109, kills** | the same |
| | W held, look back the way he came | | yes, after 3.1 and 16.1 s | 0 | 0 |
| | wait, or W for 60 s | | no, still hangs | 0 | 0 |
| (20.1, -163.9) | left Ctrl | 10.2 to 10.5 m | died once, at 95 health | **92 to 95** (92 in the log; 95 worked out from the fall rule for 10.5 m) | the same |
| | anything else | | not tried yet | | |
| (20.2, -229.0) | left Ctrl | 6.2 to 6.4 m | yes | **26 to 54** | the same |
| | W held, look back | about 6 m, not read | yes, after 14 s | 0 | not known |
| (134.8, -78.2) | left Ctrl | 0 to 0.7 m | yes | 0 | 0 |
| | W until stamina is empty | 0.7 m | yes, after 11.9 to 12.4 s | 0 | 0 |
| | no key until stamina is empty | 0.7 m | yes, after 38.5 to 40.2 s | 0 | 0 |

- Logs: `runs/steep_s1_died_first_mend.txt`, `steep_s1_ctrl_first_mend.txt`, `steep_s1_all_keys_first_mend.txt`.
- **He does not always let go when stamina runs out.** At (19.9, -214.0) he still hung after 60 s.
- Proposed line for the director, not final until the last tries are in: "Stuck on a steep face: keep W held and look back the way you came. It can take up to 20 seconds. Left Ctrl only when the ground is right under you."
- He died in my first run at (20.1, -163.9). The test pressed left Ctrl. The walk itself put him there with W only, so play can too.

## The slope places, seed 1, first mend

128 places on fresh snow, one walk each. Each ending is counted once.

| walk | build | took hold | hangs | hangs of those that took hold | ended on the wall, moving | ended off the wall |
|---|---|---|---|---|---|---|
| along the slope | old | 40 | 9 | 23% | 30 | 89 |
| | mend | 39 | 2 | 5% | 33 | 93 |
| half down | old | 44 | 6 | 14% | 4 | 118 |
| | mend | 43 | 5 | 12% | 4 | 119 |

- **Half down the slope the first mend did next to nothing** (6 hangs, then 5). These walks are 113 degrees off, past the 101 to 109 where the second mend's new rule starts. So I do not expect it to help much here, unless the slope bends. The rerun will say.
- **Running now on the second mend: seeds 2, 3 and 1. They come as an addendum.**

## The straight way from the crash site to the nearest sleeper, and back, second mend

W only, on the straight line and 10 m to each side of it, there and back.

| seed | walks | took hold | hangs | stood still on his feet | cost |
|---|---|---|---|---|---|
| 1 | 6 of 341 m | 6 | **0** | 7 times | line +10 m only: a fall of 3.9 m there and 4.7 m back, 29 and 37 health |
| 2 | 6 of 343 m | 2 | **0** | 0 | none |
| 3 | 6 of 380 m | 0 | **0** | 4 times | none |

- The falls on seed 1 come from walking straight on off a drop. The first mend gave the same (30 and 36).
- "Stood still" is W held 3 s with less than 0.3 m of way, on the ground, where the straight line meets something. The test then set him down 4 m further along the line. The counts are the same as with the first mend on seeds 1 and 3. They were not walked on the old way.

## Why "packed snow" depends on how often he walked there

The climb refuses snow with less than 3 cm loose as packed. His own feet press the snow. On fresh snow (-6.0, -132.4) never hangs, **with or without the mend**, so only trodden snow can prove the mend there.

## W alone, seed 2 (10 walks a heading; passes 24)

| place, heading | snow | without | with |
|---|---|---|---|
| (-4.5, -138.4) W 11 | put back before every walk | 8 of 10 | 0 of 10 |
| (-4.5, -138.4) W 11 | trodden | 8 of 10 | 0 of 10 |
| (-4.5, -138.4) W 11 | six passes in his own tracks | 18 of 24 | 0 of 24 (first version e3b0342b6; not run again) |
| (-6.0, -132.4) W 176 | put back | 0 of 10 | 0 of 10 |
| (-6.0, -132.4) W 176 | trodden | **10 of 10** | **0 of 10** |
| (-6.0, -132.4) W 6 | put back | 0 of 10 | 0 of 10 |
| (-6.0, -132.4) W 6 | trodden | **6 of 10** | **0 of 10** |

The first version (e3b0342b6) still hung 2 of 10 and 3 of 10 on the trodden snow: side, up and down were all refused there.

Of the 30 walks on trodden snow with the mend, he was still on the wall and climbing 20 of them, 0.9 to 2.7 m from the place. The other 10 ended on his feet.

## Each key at the hang, trodden snow, seed 2

Hung / on his feet (off the wall and so through 2 s with no key) / hangs again with W on. With the fix in, the hang is made the old way first.

| key | place | without | with |
|---|---|---|---|
| S, 20 s at most | (-4.5, -138.4) W 11 | 8 / 0 / 6 | 8 / 0 / 0 |
| | (-6.0, -132.4) W 176 | 10 / 0 / 10 | 10 / 2 / 0 |
| | (-6.0, -132.4) W 6 | 6 / 0 / 0 | 6 / 0 / 0 |
| left Ctrl, W let go | W 11 | 8 / 8 / 0 | 8 / 8 / 0 |
| | W 176 | 10 / 10 / 0 | 10 / 10 / 0 |
| | W 6 | 6 / 6 / **6** | 6 / 6 / 0 |
| left Ctrl, W kept down | W 11 | 8 / 8 / 0 | 8 / 8 / 0 |
| | W 176 | 10 / 10 / 0 | 10 / 10 / 0 |
| | W 6 | 6 / 6 / 0 | 6 / 6 / 0 |
| Space, W let go | W 11 | 8 / 0 / 8 | 8 / 0 / 0 |
| | W 176 | 10 / 0 / 10 | 10 / 0 / 0 |
| | W 6 | 6 / 0 / 6 | 6 / 0 / 0 |
| W let go for 2 s | W 11 | 8 / 0 / 8 | 8 / 0 / 0 |
| | W 176 | 10 / 0 / 10 | 10 / 0 / 0 |
| | W 6 | 6 / 0 / 6 | 6 / 0 / 0 |

"Held again within 3 m" is in the logs for every try.

**Seed 1 bank (19.7, -121.0), W 60 and 64:** the same with and without the fix. He takes hold 20 of 20. S: on his feet 20 of 20. Ctrl: 20 of 20, both ways. Space and letting go of W: 0 of 20. Never hung again.

**The earlier 22 hangs on 3c907c0f7, recounted by this measure:** S 0 of 22 on his feet, left Ctrl 17 of 17 tried.

## What it could break

Second mend against the code before it. Seed 2 for the first three, seed 1 for the rest.

- **W straight up, 20 slopes of 44 to 53 degrees:** as high on 19. On (36.0, -147.4) 4.33 m against 4.43 m. It never turned him down.
- **W 45 and 60 degrees off, the same slopes:** as high to 5 cm on 35 of 39 that he held. Higher on one (2.25 against 2.08 m), lower on three: 2.72 against 2.89 m, 2.43 against 2.51 m, and at (-4.5, -151.9) 2.49 against 3.33 m. There he goes over the top in both. I do not know what causes the three lower ones; the test is not exact to the cm.
- **In climbing gear, 6 real faces of 62 to 64 degrees:** W, A, D, S and a turned view: the same, and the mend was at work in 0 frames. The holds wanted there are unchanged.
- **In climbing gear on slopes bare hands can hold:** he hangs in 15 of 18 walks before, in 0 of 18 after.
- **Down the hull's steep skin, 20 walks:** 15 the same. Five end 0 to 0.2 m apart, all with gear on.
- **Ledges (legs gate):** passed, every line the same.
- **Edges: red with the same 3 lines before and after.** Space at the top of a slope jumps 2 of 6 and, in gear, 3 of 6; W alone takes the slope from its top 6 of 6. Not from this mend, not mended here.

- Not run: ledges and edges on seeds 2 and 3.

## Faults in my own work

- My first walks started outside the hull, so they never went through its mouth. Coder 5 found that hang, not I.
- I wrote the second mend before I printed what he reads to his sides at the hang. The order was the other way round.
- The first seed 2 run was void: his keys were still dead. The test now waits for them.
- "Freed" was first counted by distance. Now it is: on his feet, off the wall, for 2 s with no key.
- W was not read in 7 to 23 frames of each named run (60 walks a heading).

Logs are in `runs/`, the test's source in `test/`.
