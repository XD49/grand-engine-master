# Walker gate: every red line named

Coder 5, 24 Dec 2026, branch `survival/one-1`.

The gate is `PlaygroundClimb.Gate` in the bare Playground. It runs twice: free climb off, free climb on.

## Gaps first

1. **The gate is still red.** 54 red lines with the free climb off, 66 with it on. None of them is a new fault from the join or from the new body.
2. **No red line was fixed by changing the body.** One was fixed (the rifle while he walks and aims, sha `87201f96e`). The rest are sorted here, not repaired.
3. **30 red lines wait for the director.** They are one fast toe swing in two approved clips. The Lead takes them to him. Until he rules they stay red.
4. **The 8 rock-hand lines stay red on purpose.** The Lead accepted them earlier. I did not move the limit, so the gate still shows them.
5. **One flip is not settled.** "10 injector: the toes are 93 cm off a plain walk's" was red in 1 run of 5 with the free climb on. That one run was the first after the rifle fix. A second pass was cut short to free the machine. It needs one more run before I call it a flip for certain.
6. **With the world's rigs in the Playground the gate has 429 red lines.** 377 of them are one line: "ends inside the shape". The likely cause is the hold's body capsule: it follows him and the check counts it as the world. The check now leaves it out (`MixClimberWorld.WorldPen`). **This is not yet proven by a run.**

## The count

Six runs with the free climb off, five with it on. A line is the same line when its name and words match with the numbers taken out.

| Class | Off | On | What it is | Owner |
|---|---|---|---|---|
| CLIP | 30 | 30 | A toe moves 16.8 to 32.2 cm in one frame inside 'climb drop to freehang' and 'climb braced drop turned'. One smooth swing, not a pop | The Lead takes it to the director |
| ROCK | 8 | 8 | A hand 13 to 16 cm off a rough rock (limit 10 to 12) | Accepted by the Lead earlier |
| STALE | 1 | 1 | "2d generated land: no hands ground found". The old crawl has nothing to test there | Goes when the crawl goes |
| REAL-5 | 15 | 13 | Small real faults of the body or the old crawl: a knee 10 cm in the 2.2 m block (limit 10), a knee or toe 16 to 19 cm in a frame at a clip change, a toe in a rough rock | Coder 5 |
| REAL-6 | 0 | 14 | Small real faults with the free climb on: a hand 15 to 17 cm in a frame on the 45 lane and the tall rock, the head 11.7 and 16.6 cm, toes 16 cm at the gap | Coder 6 |
| FLIP | 0 | 0 to 1 | Red in one run only | See gap 5 |
| **Sum** | **54** | **66 (67 with a flip)** | | |

The whole list, one line each, is `walker_known.txt` in this folder.

## How steady it is

| Run | Off | On |
|---|---|---|
| a (before the stale checks were fixed) | 55 | not compared |
| f | 55 | 67 |
| r | 55 | 68 |
| s2 | 55 | 67 |
| s3nb | 55 | 67 |
| w1 (after the rifle fix) | 54 | 67 |

- Off: the same 54 lines in all six runs. The 55th was the rifle line. It is green since `87201f96e`.
- On: the same 66 lines in all five runs. Run r had one more ("2d lane 45 put on it, standing still"). Run w1 had one more (the injector line).

## Real faults against tests out of date

- **Tests out of date, already corrected in sha 1:** 16 lines (slopes that are the free climb's, the hands switch, speed with the keys up, the rifle angle near a wall). They are green now.
- **Test out of date, still red:** 1 (STALE).
- **Real, small:** 15 mine, 14 Coder 6's. All are at most a few cm over a limit. None stops play.
- **Real, to be judged by eye:** the 30 CLIP lines. The clip is approved. The limit says 15 cm a frame. One of the two must give.

## The tool

`python -B reports/one1/walker/walker_reds.py <gate result or log> [more]`

It compares a run with the list. It prints the red lines that are new, and the listed lines that went green. It ends with 1 when a run has a new red line. So the next join can be checked in one line.

## What the director would see

Nothing new. The body moves as before. On a climb down from a block the toe swings fast for one frame. On a rough rock a hand floats a little off the stone.

## 12-24, later: Coder 6's walk-rule commit taken in and taken out again

Coder 6's commit 172cde3f3 (MoveBody: the walk rules read the surface he stands on) was cherry-picked and the bare gate run with it.

- Free climb off: 71 red, 19 new. Free climb on: 82 red, 17 new.
- 16 of the new lines are one fault: "slides N cm after the hand-back (limit 3)" on plain blocks. Worst 127.3 cm on the flat 1.2 m block. He slides off the top he has just climbed.
- Proof: only "block 1.2 m" picked, with the commit's own test switch for the hidden land: 0 red. With the new rule: 9 red.
- So the commit is reverted on `survival/one-1` (f2b3ae82a). Coder 6 has the lines and the logs.
- The other new lines (an elbow 6 cm under, a toe 17.6 cm, a knee 6 cm, a knee 27.4 cm in one frame) came in the same runs. They are not sorted yet: they need a run without the commit.
- The "10 injector" line was green in this run with the free climb on. It stays listed as a flip.
- Not done: the proof of the `WorldPen` change for the world-in run. That change is not committed.
