# MAP-READ-1: the machines' map moves to a sleeper and back without a stop

State, 1 January 2027: run on seed 1, still RED with 4 lines (see "What the runs showed"). The mend for the cause is written and compiled outside Unity, NOT RUN. No switch: the map must come out cell for cell the same.

## What stopped the game

- The machines have one map, 128 x 128 m in cells of 1 m. Within 90 m of a sleeper it moves to that sleeper (so that a box built there is on it);
  past 110 m it goes back to the crash. There is only one, so both times it was thrown away and all 16384 cells were read in the next frame.
- Measured by home: about 250 ms in a built game, 310 to 350 in the editor. In the hull runs a read of the wreck's box, which covers
  most or all of the map, took 316 to 434 ms on the office PC.

## What it does now

- The new map is read beside the old one, 1 ms a frame: sheet row `enemy.map_read_ms` (1; 0.2 to 20). The machines walk on the old, whole map until the last cell
  is in; then the map changes in one frame. Both ways of reading ask the same one call for each cell (`CellRead`).
- **What changes meanwhile:** only the cells it touches are read again, after the rest. The land tells each changed point (his trail, digging, melting), each box, each
  slide of its window and each loaded page; the handed-over solids now tell their boxes; a hole in the ice gives its box. Built walls are laid on when the map changes, as before.
- **Started over** only for a change without a place: a ground rule, another land, a loaded save. Counted, and printed with its reason.
- **More cells changed than the map has:** then the rest is read in one frame, so the map always comes. Counted and printed.
- **A raid begins, or a sleeper claims the map, before it is whole:** the rest is read in that frame, never more than the whole reading of before, and the map is the new place's
  before any wave is sent. Counted and printed.
- He turns back before it is whole: the reading is dropped.

## Not built: the crash's map kept for the way back

It is more than a small addition. A felled trunk of the wreck, a drift bank and the bench close or open cells without telling anyone, so a kept map could not be brought up to date for them;
and the land's own window follows him, so part of the crash's ground can slide off it while he is away and has to be read again.

## What to know

1. **It takes time:** about 320 to 430 frames by estimate, so 5 to 7 s at 60 frames a second and at least 8 to 11 s at his laptop's 25 ms a frame; longer when much changes. Until then
   the machines keep the map round the old place, and a patrol that waits for the crash's map waits that much longer.
2. **The frame in which the maps change** makes new lists, marks the walls and floods the map once. The flood took at most 0.71 ms in the hull runs; the rest is not measured. The log prints it.
3. **Known stops, as before (one whole reading in one frame):** a sleeper that claims the map when its raid starts, also when the map is round it already; a raid called on him where
   no sleeper is; new wreck parts or rocks; a solid handed over while he plays (only checks do that today).
4. **No notice exists** for a wreck's felled trunk that becomes a real log, or for snow a system has moved and not yet told. A cell read before such a change keeps its old answer, for a few seconds more than in one whole reading.
   Trees he fells himself are not on the machines' map at all, before or now.
5. The log line "the wreck's steel closes N cells" no longer comes again after each return to the crash: these cells are not counted into it any more.

## The check

`GE.Survival.Hud.EditorTools.HudGate.MapRead`, `-hoSeed n`, `-mySwitches` his set; answer in `reports/hud1/map_read.txt`. In the very frame the map has moved it asks whether every cell
(open, height, snow price, built wall) is what one whole reading gives now:

- at 85 m from a sleeper and at 116 m, he standing still;
- he walks in on the new map's ground while it is read;
- a trunk, a block and a wall laid while it is read, one block taken away again, and a small change every half second;
- a raid that begins, and a sleeper that claims the map, with a third of it read.

It also asks that the old map stays until then, that no frame's reading passes 2 ms, that nothing is started over, and that turning back drops the reading.
The trunk and the block are the check's own, handed over as solids.

## What the runs showed (1 January, office PC, no graphics)

Seed 1 twice (4bf6f1b84 red with 8 lines, bcaf05b21 red with 4). No exceptions, no refused sheet.

| 1 ms a frame | frames | at 60 frames a second | change of maps |
|---|---|---|---|
| to the sleeper | 377, then 372 | 6.3 and 6.2 s | 1.04 and 0.91 ms |
| back to the crash | 246, then 236 | 4.1 and 3.9 s | 0.56 and 0.57 ms |

One whole reading in one frame takes 336 and 211 ms there. The test's clock steps 1/30 s a frame, so only the frames count, not its seconds.

- **Held, in every comparison:** 0 of 16384 cells differ in open or closed, snow price or built walls. Height differs by at most 0.006 cm; the check allows 1 cm, the step from which the game itself tells of drifted snow, and always prints the largest.
- They walked on the old map until the change. Turning back drops the reading. What was laid meanwhile is on the new map.
- **A raid in the middle of a reading still gives one long frame:** 228 and 225 ms.
- **Red, twice:** with him walking in and with things laid, more cells were read again than the map has, so the rest came in one frame (1 to 6 ms here) and the reading took long: 737 and 743 frames with things laid. Cause below.
- **Red, twice:** the most reading in one frame was 3.37 and 4.37 ms; the limit is 2.
- **Seed 4 shows nothing:** none of its three far sleepers has free ground at 85, 94 and 116 m in one line. Seed 7 takes its place.
- **Not shown:** a slower PC, graphics on, a storm.
- Whole frames of 258 to 398 ms were seen during a reading. The reading had at most a few ms of them; their cause is open and goes to the frame measurement.

## Touched land is looked at the cheap way first (1 January, compiled outside Unity, NOT RUN)
The snow drift tells of every spot a step touched. In the runs on seed 1 about 16500 cells were asked again for that and none had changed; the closed question is 98 % of the cost (332 of 338 ms), height and snow price 6 ms. Now a cell the land touched is first compared with its height **when it was last asked** (so slow snow adds up), in the middle and at its four corners, and with the water's answer. Only past 1 cm it gets the closed question. Solids, trunks, walls, another piece of land and the sliding window ask everything as before.

- **Known limit:** a change of more than 1 cm that lies between those five points and shows at none of them is missed until the next reading.
- Seed 1: one single cell's question took 3.59 ms in one frame. Cause not known; one cell can't be split.
- `enemy.map_read_ms` stays 1 (372 frames, 6.2 s at 60 frames a second). At 2: 179 frames, 3.0 s.

## The long frame near a sleeper (1 January, by reading; timers are in, NOT RUN)
On the joint without this branch (276ea3144) a profiler showed one frame of 372 to 465 ms, 200 to 400 m from the wreck, 348 ms of it in `SwarmRig.Update`.

- **By reading it is the whole map reading this branch takes apart.** There, coming within 90 m of a sleeper throws the map away, and the next `SwarmRig.Update` reads all 16384 cells. Nothing else in that method walks the whole map's ground. One whole reading took 336 to 349 ms near seed 1's sleeper.
- **The frames of 398 and 335 ms in this branch's check are likely the check's own, not the game's.** 398 ms: in that run each of 1.7 million snow marks looked up its caller. 335 ms (258 without that print): the check hands over solids while it reads, and then the map in use is read whole. No script of the game hands over solids while he plays.
- The map check now names the parts of its longest frame and looks up callers only in two of its cases. The parts carry names in Unity's profiler ("Swarm: ...").
- The log line `SWARM-SPIKE` never counted the map's set-up, so it says 0.04 ms for such a frame.

## Seeds 1 and 7 with the timers (1 January, a910dea9f): RED, 3 and 5 lines
Every map was the right one: 0 of 16384 cells differ in open or closed. No exceptions, no refused sheet.

| seed 1, seed 7 | one whole reading (today in one frame) | most reading in one frame now |
|---|---|---|
| coming near a sleeper | 413, 395 ms | 1.1, 4.0 ms |
| leaving it | 271, 242 ms | 3.7, 4.2 ms |

- **7 red lines:** 3.3 to 4.2 ms in one frame, the limit is 2 (3 with the row at 2). On seed 7 one single question took 3.15 of 4.04 ms, no C# clean-up in it; the old way has the same (3.17 ms, another cell). For the other 6 lines the slowest question was not written down. Cause not known.
- **1 red line, seed 7:** the check claimed the map for the sleeper's place as noted at its start; the game set that sleeper down on the snow after that. By reading, not proven.
- **The claim was CHANGED after these runs, with the Office Lead's yes.** It was: the most reading in one frame is under the limit. It is: (a) a frame WITHOUT its one slowest question is under the same limit, and every frame was timed; (b) the slowest question is under 6 ms, and at most 3 frames of a reading are over the limit. Each such frame is in the log with cell, place and ms.
- Every whole frame over 100 ms while the map is read now has its own line.
- A raid that begins in the middle takes the rest in one frame: 297 and 281 ms. Known, not mended.

## Seeds 1 and 7 with the changed claim (1 January, 70ec325cf): GREEN, both
Nothing else ran on the PC at the start. No exceptions, 58 switches taken, 0 refused, no refused sheet.

| seed 1, seed 7 | one whole reading (without this branch in one frame) | most reading in one frame now | longest whole frame now |
|---|---|---|---|
| coming near a sleeper | 383, 375 ms | 1.3, 1.1 ms | 39, 43 ms (row at 2; at 1 the check's own asking spoils it) |
| leaving it | 226, 206 ms | 4.1, 3.5 ms | 40, 66 ms |

- The new map is whole after 6.4 and 6.1 s near, 4.3 and 4.2 s leaving, at 60 frames a second.
- **The slow question:** 0 to 2 frames of a reading needed the new rule (3 allowed). It takes 3.10 to 3.19 ms each time, at other cells, open and closed, and the old way has it too (3.36 and 3.16 ms). So it is not the busy PC alone. Cause not known.
- The seven reds of the run before would have passed the changed claim only if each came from one question; that run did not write it down.
- A raid that begins in the middle: 244 and 226 ms in one frame. Known, not mended.
- The whole frames over 100 ms were the check's own (asking who marked, the solids it hands over), but for one: seed 1, near, 187 ms in the part that asks who marked: 81 ms were that asking, 1 ms the reading, 105 ms no timer knows. The 248 ms frame of the run before (seed 1, walking in) did not come again: 69 ms.
- **Not shown:** the home laptop, graphics on screen, a storm.

## How often a raid still reads the whole map in one frame (1 January, from the rules in the code; not measured in play)
One such read took 336 to 349 ms near seed 1's sleeper on the office PC. A world has 3 sleepers. Walking in and out costs none of them any more.

| what he does | the first sleeper | each later one, after he has taken a core |
|---|---|---|
| its fire starts to burn | 1 | 0 |
| its fire goes out, the raid is over, he lights it again | 1 each time | 0 |
| the Watcher finds him there | 0 | 1 each time |
| the Watcher loses him, or the core's blast blinds it | 0 | 1 each time |
| he takes the core | 1 | 2, in two frames one after the other |
| he dies after taking a core | 1 | 1 to 2 |
| he takes the dropped core again | 1 | 1 to 2 |

- **An evening with one sleeper, no death: 2** (the fire, the core). **With all three, each found and lost once: 2 + 4 + 4 = 10**, more for each time the Watcher finds him again.
- All of them are there without this branch too. They come at a raid's marked moments: the fire catches, the Watcher finds him, the core comes loose.
- **Most are needless:** he has been near the sleeper for longer than the 6 s its reading takes, so the map is round it already and is thrown away only to be read again (`SwarmSleeper.Claim`).
- A sleeper lit before the spread reading is whole costs only the rest: 225 ms with a third of it read.

**A fault beside it, by reading, not seen in a run:** a sleeper whose core is taken keeps its full thaw, and the one with the most thaw leads whenever no raid clock runs (`SwarmSleeper.Leader`). So at a later sleeper, each time the Watcher loses him, the map goes back to the FIRST sleeper although he stands at the other with its fire lit. Until the Watcher finds him again the machines there are off their map and go straight at their goal. That is also where the later ones' extra reads come from.

**If it is to be mended (after joint-17, not built):** keep the map when it is round that place already, and let a taken sleeper no longer lead. A few lines in `SwarmSleeper.cs`, and a check with two sleepers.
