# survival/sleeper-1, step 1: the merge and every red line

Coder 3, 24 Dec 2026. Branch `survival/sleeper-1`, the director's play branch.
Base: Coder 5's join `survival/one-1` (1e017d397). Merged into it: my crash world `claude/coder3-crash-watcher-460f05` (0761a0432: rocks by LD's rule, "found" after 10 s, the turn fix) and `survival/env-1` (743a63cc7 is the merge; it brought way A 0b4eb5815 and the gate bot that sees). Both merges had no conflict. No code was changed by hand in this step.

Names as Coder 5 used them: FIXED, STALE CHECK, REAL, KNOWN, NOT TRACED.

## Gaps first

1. **Three red lines, all NOT TRACED.** Two in the first-raid probe, one in siege two. Coder 5's page says both gates passed on the join, so they are new here or by chance. I ran each once.
2. **Only seed 1 of the crash world was run,** as ordered. Seeds 2 and 3 were green on my branch before the merge, not after.
3. **Not run on this branch:** the walker, climb, pack, food, anim bench, life, gun siege, floor and stair gates, and the 590 EditMode tests. Coder 5 ran them on the base. My merge touches CrashWatch, WatchGaze and one line of SwarmGate; env-1 touches the ground and the swarm.
4. **Way A (the cheaper ground redraw) is in this branch and is not measured in the game.** It must not go on to main from here.
5. **The windowed gates wrote into the siege scene file and reports/loop/stills.txt.** I put both back and did not commit them.
6. **Every windowed log has 2 exceptions (4 in Two Plays) from Unity's own UI drawing code,** none from game code. The gates' own count of exceptions while playing is 0.

## What ran

| Check | Result |
|---|---|
| Compile | 0 errors |
| Crash world probe, seed 1 (cw22 with -cw19) | PASS |
| Gaze step 1, seed 1 (cw24) | PASS |
| Gaze step 2, seed 1 (cw25) | PASS |
| Gaze and raid clock on the siege field (cw26) | PASS |
| Raid clock gate (windowed) | all ok |
| Siege gate (windowed), with the bot that sees | PASSED, the escape run too (one run) |
| Siege ending (windowed) | PASSED |
| Two Plays (windowed) | all ok |
| First raid probe (windowed) | **2 red: FR13** |
| Siege two (windowed) | **1 red: M5** |

## The red lines

| Line | Name | What it says | My guess |
|---|---|---|---|
| FR13, capped ring | NOT TRACED | "8 at a capped -Infinity m ring ... climbs over 0, gnaw frames 0, pieces broken 0, inside 0" | The ring's height reads as minus infinity, so the test did not build or find its ring of walls. A test setup fault rather than the game, but I did not prove it. Suspects: the join's wall code against env-1's swarm changes |
| FR13, the same ring uncapped | NOT TRACED | "climbs over 0, inside 0" | The same cause: no ring, nothing to climb |
| M5, five charges dodged by a late dive | NOT TRACED | Dodged 4 of 5. In charge 2 "Ctrl+A ... dove 0.0 m", he was hit | One dive of five did not happen. It reads like a key not taken, or chance. One run only |

The old red line "He dies on the way out" (siege gate line 5) is green in this run with the bot that sees. One run is not proof; the raider coder's page has 1 death in 10.
