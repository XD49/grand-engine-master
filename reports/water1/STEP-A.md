# WATER-1, step A: he swims, and he never walks under water

**Step B is built on top of this:** see [STEP-B.md](STEP-B.md). There the core and wood leave him, the rifle goes on his back, and swimming costs strength.

Branch `survival/water-1`, from 3c907c0f7. Game code as run: **1e82b7274** (37435edc8 changes only the gate).
Swim gate on 37435edc8: seed 1 PASS, seed 2 PASS. The old gates are at the end. The Legs repeats are in: three runs on each commit.

## Weak points first

1. **The pose is a stand-in.** He is upright in the water with head and shoulders out, the rifle at the water line. Coder 5's clips replace it.
2. **Swimming is slow and cold.** The straight line is about 20 m at 0.8 m/s. His warmth goes from 100 to 47 in 26 s, by the old wet and cold rules. cw30's way home costs more: 100 to about 31 in 31 s.
3. **Getting in is not graceful.** At an ice edge he drops 1.3 m in one short fall. There is no splash.
4. **Getting out uses the old climb movement.** It costs nothing and is never refused.
5. **Nothing else swims yet.** Machines walk the bed. A machine near the bank can still kill him in the water (run 51d0ee901).
6. **Two banks on seed 2 cannot be climbed from outside,** by W or by 14 taps of Space. He stands in a hollow in front of a rim of 41 to 50 degrees. It is the same with swimming off, so it is the land, not the water.
7. **No bank near these lakes is 1 m over deep water.** The highest I found is 0.26 m. The fall was proved with a forced drop from 3 m instead.
8. **Not swum:** a river, night, a blizzard, a full pack, a log, a sledge, a third lake. Seed 2's place (-68, -116) has no open water within 40 m, so it was not used.
9. **He can stand too high in the water for about half a second.** It happens when he goes in along the steep side of an ice edge (up to 0.63 s) or an open bank (0.57 s on seed 2, 0.50 s on seed 1), before he slips to swimming depth. The gate goes red at 1 s. The still `swim_seed1_2_side0_in.png` shows it: he seems to stand on the water.
   If something held his feet less than 5 cm under the surface, or over it, above deep water, he would not slip off and the gate would not count it (Checker, by reading). No run shows it.
10. All numbers are Systems' stand-ins, except mine: `swimAccelS` 0.4 s, and in the code itself the slip (from 0.15 m too high, at half his swim speed). They have no row on the live panel yet.

## What he does now

- Deeper than 0.72 of his height (1.3 m) he floats and swims. He stands again at 0.67 (1.2 m).
- While he swims there is no fall, no slope rule, no jump, no dive, no crouch, no free climb and no footprints.
- The rifle and the core stay as they are, by the Lead's ruling for step A.
- Pushing toward a bank or an ice edge within 1.6 m for 0.35 s takes him out.
- The camera stays over the water.
- **Ice:** he climbs onto any ice the game lets him walk on (5 cm or more). Thinner ice is open water and no way out.
- **Falls:** water deeper than his waist (0.55 of his height) takes the fall, but only when his feet are under its surface. No hurt, no landing sound. The ice's top, and anything standing over water, is meant to stay hard ground. That half is read from the code, not tested.
- **cw30:** its way home walked 58 s on this bed. It becomes a swim, so its time and pass will change.

## Five faults found, all mended

1. **He climbed out and slid straight back in** (8 of 12 sides, run c342ea207). The slope rule read the lake bed 1 m away as a steep fall, so flat ice by a hole counted as a slide. Now deep open water counts as its surface.
2. **He hung in the lake and could not move** (run 51d0ee901). The climb-down read an ice edge over 5 m of water as a 5 m ledge and started a climb. In the water nothing released its hold on his speed. Now the drop is counted to the water, and swimming releases the climber.
3. **A fall into deep water hurt like hard ground** (found by the Checker in the code). Now it does not. With swimming off on seed 2 such falls cost 22 and 33 health, and a third took the last 27 he had.
4. **He stood caught on the steep side of the ice under the water** (seed 2, run 8228bc814). His feet were 0.33 m down and he did not swim. The first mend only counted him as swimming; he still hung there (Checker). Now he slips off toward deeper water. After the 3 m drop he is at swimming depth with no key pressed, on both seeds.
5. **That swim then flickered on and off** (run aa724dad1). Now it stays on.

I also changed the slope rule so the lake's top never counts as higher than his feet. I thought it caused weak point 6. It did not. I kept it, because the old reading was wrong from a hollow.

## Speeds over 0.8 m/s in the logs

The logs print up to 1.98 m/s in the water, on 6 sides of seed 1 and 4 of seed 2. By the code it is the walking speed he brings in. It fades at 2 m/s2 (0.8 m/s over `swimAccelS` 0.4 s), so about 2 m/s is down to 0.8 after 0.6 s. That carries him about 0.35 m further than swimming would. I have not logged it frame by frame. It was the same before the last mend.

## The old bank on seed 2

The bank at (-96, 0.8) was red in three runs because he did not end swimming. Between the runs my gate had moved to another bank, and this page did not say so. That was wrong of me.

The gate now prints the depths along his way. There is one hole about 1 m wide on his line. It is 2.30 m deep where he crossed it; the printed depths, every 0.5 m, show only 1.6 m. After it comes dry ground, then water 0.9 m deep that he can walk in. He slips through the hole and walks on. So the old demand was wrong there. **I changed it:** he must get 22 m on, and never be held too high for 1 s. He does: 0.37 s at the longest. This new demand catches little: in the red runs 8228bc814 and aa724dad1 he also got about 22 m on. The proof of the mend is the 3 m drop on seed 2, not this bank.

## The swim gate

Windowed, real keys. **Forced:** noon, every start place, warmth back to 100 at every start, the rifle in his hands, no patrol, a fixed 30 frames a game second. All seconds are game time. Health and warmth are never held.
On seed 2, sides 60 and 90, he is also put in the water. Any other bank that refuses him turns the gate red.

| Check | Seed 1 | Seed 2 | Swimming off |
|---|---|---|---|
| Straight line to sleeper 1 | 20 m of open water, across in 26 s | no open water on it | seed 1: he froze, not across |
| 12 sides of the deepest place, in and out | 12 of 12, 4.9 m deep | 12 of 12 (on 2 of them only out, weak point 6), 4.75 m deep | seed 2: out on 0 of the 7 sides he went in on, then dead |
| Head or camera under water, or he under the ice | 0 frames | 0 frames | his head under for most of the time |
| Held too high over deep water, the longest (red at 1 s) | 0.63 s | 0.63 s | not run |
| After the 3 m drop: no key, W away, W toward the edge | swimming depth, swimming depth, out | the same | not run |
| Health lost by going in | none | none | up to 33 a fall |
| Forced drop from 3 m over the lake | no hurt, he swims | no hurt, he swims | not run |
| Rifle | fires | fires | not run |

### The Office's places

| Rows | What | Result (seed 1) |
|---|---|---|
| 11 to 14 | the straight line and its ice edge at (18.4, 63.6) | crossed; from the water onto the ice; off the ice into the water; the same with Space |
| 7, 8 | through thin ice from the north and the south | ends swimming, no hurt |
| 9, 10 | in from the west bank | ends swimming |
| 1, 10, 15, 16, 17 | from (27, 52) out west, east, north, south | out in 16, 4, 9 and 12 s |
| 2 | from the west bank's foot to the east | out onto the ice in 16 s |
| 3 to 6 | the south channel | through in 20 s |
| 18, 19 | cw30's way home, without the core | through in 31 s |
| 20 | seed 2's straight line | on ice all the way by the map; not walked |
| 21 | seed 2 (-68, -116) | no open water within 40 m |
| 22 | seed 2 (-106, 12) | the 12 sides above |

Not walked: row 1's turn to the south and its turn round. The west bank was left and entered straight on.

## Files

All in `stepA/`. Passing: `swim_seed1_37435edc8.txt`, `swim_seed2_37435edc8.txt` (older: the files of 07ca85fa6, 80839018b and 1e82b7274). Swimming off: `swim_off_4a13d73cd.txt` (seed 1), `swim_off_seed2_07ca85fa6.txt` (I ended this run after his death). Red runs: `red_run_*.txt`. Stills: from the passing runs, with what was forced written on them.
Command: `-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSwim -cwSeed 1 [-cwSwimOff]`

## The old gates

Run on 26 December, new code **37435edc8** first, then the old code **3c907c0f7** (the play branch), seed 1, same PC, other coders' Unity runs going at the same time. All outputs are in `stepA/old/`, one file per gate and commit.

| Gate | New code | Old code | Said plainly |
|---|---|---|---|
| Core, Move, Rig, body tests | 147 of 147 pass | 146 of 146 pass | The one more is the water's level test, `WindowShiftTests.WaterLevelIsTheOpenWaters`: it ran and passed. `APassIsSpreadOverFramesInsideTheBudget`, red in two earlier runs, passed in both of these |
| Legs (`HudGate.Legs`), three runs each | ends by itself, 0 errors, three times | twice the same; **the third run timed out at 3000 s before p23** | Some slopes end differently from run to run on both. No low end stands in all three new runs; p03 "on" ends at 2.65 m in two of them, and in two old runs. See below |
| Ice pad (`IceGate`) | 42 lines ok, none red, 0 errors | the same | The swarm's numbers differ from run to run |
| Trail | 20 lines ok, 0 errors | the same | |
| Free climb | **did not finish**: my limit of 3300 s | **did not finish**: the same limit | The first 700 lines have the same outcomes on both; the measured numbers differ by a little, and so does which limb it names as worst off the rock. What comes after them is not compared |
| cw30, the walk from the crash and back | **red**: 5 (the carried tree lies 20.3 m from the fire), 6 (the world started over) | **red** at the same two (15.0 m) | It stops before the way home on both, so **the way home by swimming is not shown by cw30**. On the way out he crosses the same ice and wades 0.03 m at most; nothing changed there |
| cw39, the Watcher and the fog | ends by itself, exit 0 | the same | |
| Loop, three runs each | **red** | **red** | No red belongs to the new code: the old body stands in this scene, without the one-player switch. See below |

**The Legs gate.** Three runs on each commit, new 1, 2, 3 and old 1, 2, 3. Metres up; "off" = the fix that lets him pass the capsule is off, "on" = as in the game. The six slopes that differed in the first runs:

| Slope | New 1 | New 2 | New 3 | Old 1 | Old 2 | Old 3 |
|---|---|---|---|---|---|---|
| p13, 41 deg, on | **0.64, held on the wall** | 2.92 over the crest | 2.92 over the crest | 2.98 over the crest | 2.95 over the crest | 2.95 over the crest |
| p03, 46 deg, on | 2.65 too low | 2.65 too low | 2.82 over the crest | 2.81 over the crest | 2.65 too low | 2.64 too low |
| p22, 54 deg, off | **0.23 no hold** | 3.23 walks out | 3.23 walks out | 3.00 too low | 3.26 walks out | **0.21 no hold** |
| p24, 56 deg, off | **0.20 no hold** | 3.51 walks out | 3.52 walks out | 3.51 walks out | **0.23 no hold** | not reached |
| p19, 45 deg, off | **0.32 no hold** | 0.69 no hold | 0.69 no hold | 0.68 no hold | 0.68 no hold | 0.66 no hold |
| p16, 43 deg, off | **0.40 held** | 0.77 no hold | 0.76 no hold | 0.74 no hold | 0.72 no hold | 0.74 no hold |

The other lines (of all 70) whose height differs by more than 15 cm or whose end differs between any two runs:

| Line | New 1 | New 2 | New 3 | Old 1 | Old 2 | Old 3 |
|---|---|---|---|---|---|---|
| p01 on | 2.63 too low | **0.11 nothing to hold** | 2.64 too low | 2.64 too low | 2.64 too low | 2.63 too low |
| p06 on | 2.58 too low | 2.59 too low | 2.57 too low | 2.57 too low | **2.10 walks on** | 2.57 too low |
| p09 on | 2.48 too low | 2.75 over the crest | 2.75 over the crest | 2.47 too low | 2.48 too low | 2.74 over the crest |
| p09 off | 1.47 | 1.46 | 1.48 | 1.47 | 1.56, held | 1.49 |
| p14 off | 0.71 | 0.68 | 0.69 | 0.68 | **0.37** | 0.69 |
| p23 off | 0.73 | 0.78 | 0.78 | 0.77 | 0.89, held | not reached |
| 1.11 m wheel | **0.15** | -0.58 | -0.58 | -0.58 | -0.58 | -0.58 |

- **p13 "on" does not stop only on the new code:** it goes over the crest in new 2 and new 3. It stopped once in six runs, and that run was on the new code. Why it stopped that once is not known.
- The same code ends the same slope low in one run and high in the next, on both commits. p22 and p24 have low ends on the old code too. p13, p16, p19 and the wheel have theirs in new 1 only, and p01 "on" in new 2 only.
- Three runs each cannot show that the chance of a low end is the same on both. They show that no low end stands in every run of the new code.
- Five of the six low slopes and the wheel line all sit in new run 1: something about that run may have differed; what is not known.
- Old 3 ran slowly and hit the gate's own 3000 s limit, so its log ends "GATE FAILED" with the timeout as the only line, and four lines are missing: p23 and p24, off and on. It was not run again.
- "GATE PASSED" in these logs does not judge the slopes; the comparison above is made by hand from the "he went up" lines. The knee and toe lines were not compared.
- Read from the code only, not tested: on dry ground step A changes nothing in the walk or the climb.
- Full gate lines: `stepA/old/legs_37435edc8.txt`, `_run2`, `_run3` and `legs_3c907c0f7.txt`, `_run2`, `_run3`.

**The Loop gate.** Three runs on each commit. It is red on both, and **step A's swim, slope and fall code does not run in it**. Loop and Legs load the same scene file, `Survival_Loop.unity`, but in the Loop gate the old body stands in it, without the one-player switch: the line "ONE player: the PlayerRig is this world's player" is in none of the six Loop logs (it is in both Legs logs), and only `PlayerRig.Build` switches the swimming on (`Player.CanSwim`). The log lines are measured; that nothing else sets it is read from the code, by me and by the Checker. So this gate says nothing for or against the swim.

| | New 1 | New 2 | New 3 | Old 1 | Old 2 | Old 3 |
|---|---|---|---|---|---|---|
| Twig still in hand after Q | **yes, red** | no, ok | no, ok | no, ok | no, ok | no, ok |
| F takes the near end at 0 / 110 / -110 | no / no / no | yes / yes / no | yes / no / yes | no / no / yes | no / no / no | no / no / no |
| Groove | red, 0 presses | ok, 3.1 cm | not reached | ok | red, 0 presses | red, 0 presses |
| Fist check, frames without focus | 50 of 50 | 0 of 370 | 0 of 219 | 0 of 295 | 171 of 171 | 37 of 37 |
| Axe check, half a minute later, frames without focus | 33 of 33 | 0 of 236 | 29 of 29 | 59 of 59 | 108 of 108 | 20 of 20 |
| Ended by its own time limit | no | yes | yes | yes | no | no |

- The two reds of the first new run: the groove is red on the old code too (runs 2 and 3). The twig stayed in the hand once in six runs, on the new code; the cause of that one press is not shown.
- Why F takes the tree in some runs and not in others is not known. Focus does not explain it: new 3 and old 1 had none at the axe check, and both took a tree after it; new 3 took it at 0, missed at 110, took it at -110.
- New 2, bearing -110: the walk never came near (20.8 m from the tree's end on all seven tries), so F was never pressed there.
- **The tree that ends 3 m and 16 m off is the tester's fault, known and mended elsewhere, not a game fault and not step A.** It pressed F to let the tree go; in a world with the bag only Q does (Coder 2, `reports/watchbeam/pit-drop-1/PIT-DROP-1.md` at 5dfacad17). So it still held the tree when it went for the other end: the logs of new 2 and new 3 say "dragged thin tree" at each of those takes. Coder 2's `facts/older_reds.txt` has the same 3.05 m and 16.09 m in a run from before step A. The tester presses Q since GATES-3 (8f6e23c48), which is on neither commit compared here. At -110 it came to 0.73 m (new) and 0.14 m (old).
- Alt+J does not turn the flashlight on in old runs 2 and 3 either.
- The thin tree's axe contacts are red once on each commit (new 3, old 3).
- New 2 ended at 22:19 and old 2 ran from 22:19 to 22:46, so both lie partly in the 22:15 to 22:35 window whose reds are not to be believed. New 3 and old 3 are after it.
