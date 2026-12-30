# The patrol reads the signals list (SIGNALS-1, patrol's side)

For Coder 3's review. Built on `survival/patrol-search-trunk` `a8dcfbfaa` with `office/signals-2` `5785714e8`. Switch `signals.list`, OFF. No new switch and no new number row.

## What changed in the patrol

| Where | Change |
|---|---|
| `CrashWatchOwnJob.cs`, `Burning()` | with the list on, the same two questions are asked of the list (over half a kW within 2 m of a crash fire; any other fire not in a hand); off, the wood itself is asked as before |
| `CrashWatchOwnJob.cs`, the shot read | the count comes from `ShotCount()`: the list's when on, the gun's own when off |
| `CrashWatchPatrolSearch.cs`, lines 37 and 105 | the same `ShotCount()`; line 37 still only looks, line 105 takes |
| `CwProbe.cs` | one start line for the check, `-cwSignals` |
| `CrashWatch/Editor/CwProbeSignals.cs` | the check, new |

When the switch is turned in play the shot count starts afresh, so old shots are not heard as a new one. The place of a shot stays his own place. The first patrol still comes to the crash, cold or not.

## Proven

In the game with `crash.patrol_search` and `signals.list` on, `-cw38 -cwPSearch steel -cwSignals`, on `366febb49`:

| | Seed 19 | Seed 1 |
|---|---|---|
| Frames in which the fires were compared with the old reading | 32,007 | 31,993 |
| Most fires at once | 9 | 9 |
| Fires that differed for longer than both beats (2 s) | 0 | 0 |
| Longest difference | 0.7 s | 1.0 s |
| Shots taken once each: list on without machines, on with them, turned off, on again | 4 of 4 | 4 of 4 |
| Turning the switch (off, on, off) heard as a shot | 0 of 3 | 0 of 3 |

No refused sheet and no exception. Two red runs on seed 1, neither pushed:

- The rifle writes no shot into the list (`8c8ead35a`, made from the check one commit earlier, `2d06139eb`): the three shots with the list on were not taken, and the check failed.
- The shot count does not start afresh when the switch is turned (`9d151da2d`): the second turning off was heard as a shot, and the check failed.

## Not proven

- The old patrol (`crash.patrol_search` off) with the list on was not run. It reads through the same two functions.
- OFF equals today is read from the code (off, each read goes down the old line), not measured by laying two runs side by side: one commit's run already differs from itself.
- A fire crossing half a kW may be noticed up to about a second later than before; the check allows 2 s.
- The rifle was put in his hand by the check, and he was held by the hull fire. A shot fired far from the crash was not tried.
- The full gate was not run.

## Seen in the same runs

The patrol run itself failed one row on both seeds, "none stands stuck on its way". It failed the same way on seed 19 on `a8dcfbfaa`, without this work.

## What the director should look at

Nothing. With the switch on, the patrol should do what it did before.
