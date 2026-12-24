# SLEEPER-FIX-1: the six faults of the director's first play

Branch survival/sleeper-1. Seed 1 only. Coder 3, 12-24.
Facts and stills: `reports/sleeper1/fix1/`. The new gate: `-cw31 -cw19 -cwSeed 1` (`CrashWatch/Editor/CwProbeFix1.cs`).

## Red lines first

1. **The black screen: the cause is found, its source is not.** His warmth became NaN (not a number) 100 s into Play 1, 17.7 m from the fire (CORRECTED 12-25: I wrote here "just as the fire went down to embers"; no log line says so and the Checker caught it; the source is now found, see ONE-WORLD-1.md) (his play log `2026-12-24_20-08-46`, editor log "FALL ... warmth NaN"). `ColdBody` turns warmth into the picture's colour, so NaN gives a black picture for good. I do not know which number went bad first. What I built is a guard, not a cure: it puts the last good warmth back the next frame and writes one red line to the log with every reading, so the next time names the source. The picture can still be black for one frame. The guard writes two of ColdBody's private values by reflection. The proper cure is one line in `FireScene/ColdBody.cs`, which is not my folder: **I ask for that grant.**
2. **Coder 5's SleeperWorldGate is now RED, 1 check, and the bank's removal is why.** "Walking and aiming, the rifle stays along the view": 18 degrees off, limit 12. With the bank standing the gate found no open way and walked straight (5 degrees). With the bank gone it finds a way at 315 degrees, he turns, and 0.07 s into the turn the rifle is 16 to 18 off; from 0.25 s on it is 0 to 4. It reads the same on two runs. The body and the gate are not mine. I changed neither.
3. **One EditMode test is red, a timing limit: 594 pass, 1 fails, 9 skipped (was 595 / 0 / 9).** `ForestStandTests.CostOfABurningStand`: 0.212 ms a tick, limit 0.200. Same on two runs. I did not touch `Fire/`. Other Unity editors were running on this PC at the time. I have not proved it is the load.
4. **The walk bot still dies: 1 run, dead to the patrol while lighting the sleeper's fire.** Same kind of death as 3 of the 11 earlier runs. 0 checks failed, stuck 0 times. One run only.
5. **The gate found two more faults than the six. Both fixed, both in my folder.**
   - A held patrol was made "0 of 3" the frame the map came back: the fine ground follows him and was not yet under the route's start. Now the patrol also waits for the fine ground. 3 of 3.
   - A new start (Alt+R) laid 5 cover rocks where the first lay had 73: the old rocks, going away that frame, counted as "something stands there". Now 69. **Not 73: two groups fewer, and the sleepers stand about 1.2 m from where the first lay put them. A new start is not the same world as the first start.** Not traced.
6. **The removed bank took its wind shelter with it.** The start fire has no rock bank upwind now. I did not measure the first night without it.
7. **The ammo box is small and grey.** 0.35 m of snow lies at sleeper 1; the box stands on it but it is easy to miss beside the block (still 4). No light, no sound until he steps to it.
8. **Forced in the new gate:** he is kept alive and warm, set down by teleport, the new start is the gate's Relay and not the Alt+R key, the NaN is written by the probe. The rock test is one rock group, 240 m from the crash, with 6 machines set by the probe, not a raid.
9. Seed 1 only. cw24 on seeds 2, 7, 13 is still red as before (the office PC is tracing it).

## What was done

| # | Fault | Fix | Where | Switch |
|---|---|---|---|---|
| 1 | Wind breaker at the crash "felt off" | It was the old camp's rock bank ("start rock bank (WIND-1)", 7 grey domes upwind of the start fire). Taken out in the crash world, its wind share with it. `Camp/` not edited. | `CrashWatchRig.BankOffTick` | `CrashWatchSettings.startBankOff`, ON |
| 2 | A machine came through the cover rock | Every cover rock is closed ground on the swarm's map (1 m cells; a cell is closed when the rock stands 0.5 m or more over the ground at its middle or 0.45 m to a side). The flow leads round. | `CrashWatchPatrol.RockAt`, `RocksTick` | `CrashWatchPatrol.RocksBlock`, ON |
| 3 | Black screen | NaN guard and trace, see red line 1. My first guess (camera in the hull or the snow) was wrong. | `CrashWatchRig.NanGuard` | none |
| 4 | Ammo box at the sleeper | One box 1 m off the right side of each ice block, 4.3 m from the fire spot. Values copied from the box of tag first-raid-fun-12-20: full 10 rifle magazines, within 1.4 m, one magazine every 0.4 s up to the 6 he carries. Empty: "the ammo box is empty" and a dry click. Not copied: that box was built by him from 2 sticks; this one stands there. | `CrashWatchPatrol.SleeperBoxTick` | `CrashWatchPatrol.SleeperBoxOn`, ON |
| 5 | First patrol lost when due near a sleeper | Held while the swarm's map is round a sleeper (or the fine ground is not under the route's start), made when he is back. Logged once. | `CrashWatchPatrol.PatrolTick` | none |
| 6 | Alt+R brought 20:00 back | The noon switch is applied again after every new lay. | `CrashWatchRig` | `DayStartHour` as before |

No balance number was changed. The box's three numbers are the tag's own.

## How fix 2 was tested

The gate picks the largest cover rock (CoverRock_A, 8.1 x 8.2 m, 5.4 m high), sets him 1.6 m behind it and 6 machines 22 m beyond it, on the straight line through the rock. Every frame for 30 s it asks of every body: is a rock over this point.

| | frames with a body inside the rock | bodies ever inside | reached him (within 4 m) |
|---|---|---|---|
| fix ON | 0 | 0 of 6 | 6 of 6 |
| fix OFF (the control) | 754 | 6 of 6 | 6 of 6 |

Stills from above: `fix1_seed1_2_round_the_rock.png`, `fix1_seed1_2_control_through_the_rock.png`.
Not tested: a raid's 40 machines at a rock; rocks during a raid at the sleeper (no cover rock stands within the sleeper's own rule distance).

## Gates on seed 1, after all the fixes

| Gate | Result |
|---|---|
| cw31 (new, the six faults) | PASS, 0 exceptions |
| cw22 | PASS, 0 exceptions |
| cw24 | PASS, 0 exceptions |
| cw25 | PASS, 0 exceptions |
| cw26 the siege field | PASS, 0 exceptions |
| cw28 | PASS, 0 exceptions |
| cw29 sleeper 1 | PASS, 0 exceptions |
| EditMode, 604 tests | 594 pass, **1 FAIL** (timing, red line 3), 9 skipped |
| SleeperWorldGate (Coder 5's) | **FAILED, 1 check** (red line 2) |
| cw30 the walk, 1 run | DEAD to the patrol at the sleeper's fire; 0 checks failed |

cw22 to cw29, the walk and EditMode ran before the last two small changes (the box seated on the snow, the stills' timing). cw31 and SleeperWorldGate ran after them.

## Stills

- `fix1_seed1_1_no_rock_bank.png`: the start fire by the hull, no domes.
- `fix1_seed1_4_ammo_box.png`: the box at the ice block's corner.
- `fix1_seed1_2_round_the_rock.png`, `fix1_seed1_2_control_through_the_rock.png`.
