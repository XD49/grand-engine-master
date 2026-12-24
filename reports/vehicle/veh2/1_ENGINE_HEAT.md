# VEH-2, job 1: a running engine draws machines like a fire

Branch `coder4/veh-1`, code `98421ce5d`. Test: `heat_gate.txt`, two Plays, passed. Stills `1` to `4`.

## Not good, or not decided
- **A choice for the director: an engine draws far more machines than a fire.** In the same crowd of 24 raiders, a wood fire of 8 pieces 11 m away brought 4. A hot engine 25 m away brought all 24. With both burning, 22 (Play 1) and 23 (Play 2) ended at the engine. So a running engine beside a camp pulls them off the fire and onto the vehicle.
- **How far is not decided.** An engine is noticed from 40 m (60 m with the heater module), that small wood fire from 14 m. The 40 and the 60 come from the design page SYS-VEHICLE-1 (lines 211 and 228), not from me, and nobody has decided them. Both are sliders.
- **They cannot hurt a vehicle yet.** They run up to it and stand round it.
- **Only the raiders come.** With the game's own mix that is 8 of 24. The ones that go for walls, and the guards, do not care about heat.
- 24 machines pressed round the scout hide almost all of it (still 2). In the stills the build label covers the clock.
- They stand in a ring and do nothing. It looks unfinished.
- A vehicle shoves the machines aside when it drives through them. It does not hurt them and they do not slow it. That was not asked for; it comes from keeping them out of the hull.
- With something in the way, they follow the main way until they have a clear line to the engine.
- Tested with the light scout only, on open ground, and with nobody in the seat.
- The swarm gate is red, as it was before my work: see "The swarm gate" below.

## How it works
- There is one list of hot things (`Core/HeatSources.cs`). Burning wood and a running engine both add themselves. A machine reads the list and never asks what the thing is.
- The engine warms up in 5 s and cools in 20 s. How far it is noticed follows its heat.
- Machines are kept out of any big moving body by the same rule as a wall piece (`Core/SolidBodies.cs`, `SwarmRig.OutOfBodies`).

## Numbers (24 raiders; both Plays)
| | Play 1 | Play 2 |
|---|---|---|
| Engine off, 25 m away: came to it | 0 | 0 |
| Hot, 25 m away: came, the first after | 24, 8.1 s | 24, 7.9 s |
| Hot, 35 m away: came, the first after | 24, 13.5 s | 24, 12.6 s |
| Hot, 48 m away: came | 17 | 17 |
| The furthest one drawn | 40.0 m | 40.0 m |
| Inside the hull, all tests | 0 | 0 |
| The game's own mix, 25 m away: came | 8 | 8 |

- From 48 m, 17 still come: their own way passes 37 m from the vehicle, inside its 40 m.
- Switched off, the last one lets go after about 20 s.
- Burning wood still draws them and they still drag it off.

The first run was red: they stood inside the vehicle and hid it. That is what `SolidBodies` fixes. The same run had a wrong test for 48 m; it now checks how far each one was when it was drawn.

## The swarm gate
It is red, and it was red before my work. It ends without an error even then, so read its last line.
| Run | Wall row: nobody gnaws it, 10 of 10 get through | Rifle into the clump: 0 killed | Three breaker deaths: 2 of 3 rounds clean |
|---|---|---|---|
| `14ab78a70`, before VEH-1, run 1 | failed | | |
| `14ab78a70`, before VEH-1, run 2 | failed | failed | failed |
| `271794cc1` | failed | | failed |
| `1cedc228a` | failed | failed | |

The four runs, every check line: `swarm_runs.txt`.

The wall row fails every time. The other two come and go. I did not fix them: they are not part of this job.

Commit `3e588dec8` (on `survival/one-1`, test code only) corrects two of these checks: the wall row (climbing over a 1.4 m row is allowed now, so it tests the gnawing with climbing off) and the three breaker deaths (tested without swarm bites). It does not touch the rifle check. It is not on this branch and I have not run it.
