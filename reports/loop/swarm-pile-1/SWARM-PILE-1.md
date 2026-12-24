# SWARM-PILE-1: the swarm climbs by piling up (a try, OFF by default)

Branch `survival/swarm-pile-1`, cut from `survival/env-1` at a2bc0d1e3. Bench only. Nothing went to `survival/sleeper-1`, and no shipped scene changed.
The base is PILE-1 of 20 December, which piled quickly and only at walls. This makes it slow, and adds what he stands on.

## Short answer
- The top of the sleeper's block (2.2 m) is no longer safe when the switch is on.
- **It takes 7 machines** at the back of the block, where there is 2.06 m to climb. 5 and 6 never got up. 7, 8 and 12 did.
- By the code, 7 is enough up to about 2.18 m of climb. Above that it takes 10. The other sides of the block were not tested.
- The first one is up 28 to 29 s after they start pressing. The first bite comes 1.3 to 1.8 s later.
- With the switch off, no machine got up the block, and there were no bites.

## Weak points
1. **It is easy to stop with a gun.** One kill at the top every 2 s held the pile off for the whole 40 s tested. One kill at the foot at 1.45 m dropped 6 of 9 machines and the height went back to 0. These kills were made by the test, not by a player aiming.
2. **At his stick walls it adds little.** They gnaw the first piece down 7 to 9 s in. In 3 waves with the pile on, the first machine was inside after 17 to 30 s. With it off it was 16 to 17 s. So the pile can even slow them there, because machines in the pile do not all gnaw.
3. **Few get up at once on a small top.** On the rock only 2 fitted, on the ice block 5. The rest wait below.
4. **Tops over about 2.8 m stay safe.** Only 3 full steps of 0.64 m fit under the 2.4 m limit, and the top one reaches 0.9 m more: 2.82 m. Between 2.8 and 3.3 m a pile forms but nobody gets up. This is from the code, not from a run.
5. **One pile at a time for a high place**, on the side the nearest machine came from. It does not surround him.
6. **The path map has an edge.** It is 128 m wide round the leading sleeper. A pile whose foot is at that edge falls apart again and again. I saw it at the second sleeper's block. If he stands on something that far out, it can still be safe.
7. **Co-op is not done.** Only the host's player is looked at for high ground.
8. **How he gets up there is not tested.** The bench puts him on top.
9. **An earth ledge gave two answers with the switch off.** In a run with only the ledge they stayed down in 3 of 3 waves. In the full run, at another place, 9 ran up a 2.5 m bank without a pile. I do not know why. That is the ordinary running, not the pile.
10. **An old fault, not from this job:** a machine got through a standing wall without a pile in early runs: 3 waves with the switch off, 1 with it on. The code that moves it is the same as before this job. Lines: `early_lines.txt`. It did not come back in 4 waves made to look for it. Not solved.

## The bench: 40 machines, the number at 25 s for each 2 m
| Case | First one up or over, after the first press | First bite, after the wave starts | Most up or inside at once | Switch off |
|---|---|---|---|---|
| Wall, 2 m, 1 m thick, cannot break | 28.2 s | 31.6 s | 6 | none over |
| Wall, 2 m, 0.4 m thick, cannot break | 27.3 s | 34.6 s | 4 | none over |
| Rock, 2 m (a stand-in shape) | 24.5 s | 29.0 s | 2 | none up |
| Back of the sleeper's ice block, 2.2 m | 28.7 s | 33.8 s | 5 | none up |
| Stick wall, 2 m, gnawing paused | 26.3 s | 30.1 s | 6 | not run |
| Earth ledge, 2.5 m | 24.7 s | 28.2 s | 6 | see weak point 9 |

Each wave stopped 12 s after the first one was up, so "most" is within those 12 s. One wave for each case in this run.

### How many machines the 2.2 m block takes
| Machines | Up? | First one up, after the first press | Most up at once | Bites in the 12 s after |
|---|---|---|---|---|
| 5 | no, in 60 s | | 0 | 0 |
| 6 | no, in 60 s | | 0 | 0 |
| 7 | yes | 28.6 s | 1 | 4 |
| 8 | yes | 27.9 s | 2 | 10 |
| 12 | yes | 27.8 s | 5 | 16 |

One wave each. The reason is the shape: two full steps of three, and one on top of them. All from the back, with 2.06 m to climb.

### The live number
At 12 s for each 2 m, the first one was up the rock 12.8 s after the first press. It is the slider "pile: seconds for each 2 m up" on the swarm panel, 0 to 60. 0 gives the quick pile of 20 December, at walls only. The value is the director's to set.

### When he gets down
The 2 on the rock came down after him. 8 s later none was left up there.

## Frame time, 40 machines
| | Switch on | Switch off |
|---|---|---|
| Swarm code, average | 0.42 to 0.62 ms | 0.42 to 0.64 ms |
| Whole frame, average | 11.8 to 21.6 ms | 11.2 to 21.9 ms |

I see no cost from the pile. Other Unity editors were open on this PC, so the whole-frame numbers are only good for comparing.

## How it looks
Start, half, over the top. Grey-box machines. Each picture says what the test forced: he is placed there, and the test walls cannot break.

| | Start | Half | Over |
|---|---|---|---|
| Ice block, 40 | ![](ice_1_start.jpg) | ![](ice_2_half.jpg) | ![](ice_3_over.jpg) |
| Ice block, 7 | ![](ice_seven_1_start.jpg) | ![](ice_seven_2_half.jpg) | ![](ice_seven_3_over.jpg) |
| Rock | ![](rock_1_start.jpg) | ![](rock_2_half.jpg) | ![](rock_3_over.jpg) |
| Wall | ![](wall_1_start.jpg) | ![](wall_2_half.jpg) | ![](wall_3_over.jpg) |
| Stick wall, gnawing paused (the row in the table) | ![](stick_nognaw_1_start.jpg) | ![](stick_nognaw_2_half.jpg) | ![](stick_nognaw_3_over.jpg) |
| Stick wall, they gnaw as always | ![](stick_1_start.jpg) | ![](stick_2_half.jpg) | ![](stick_3_over.jpg) |
| Earth ledge | ![](ledge_1_start.jpg) | ![](ledge_2_half.jpg) | ![](ledge_3_over.jpg) |

What looks wrong:
- **It is too tidy.** Three side by side in neat steps, like a stair. A real heap would be uneven.
- **Bodies pass into each other.** Legs go through the backs below.
- **It stands still for long.** Each step waits about 8 s for the next, with only the legs moving.
- **Up on a small top they crowd him**, and stand partly inside each other's outline in the picture.
- **The earth bank's face looks torn** in the half and over pictures of the ledge. I did not look for the cause.
- I judged this from stills only. Nobody has watched it move.

## The switch off: is the old behaviour the same?
The older checks were run on this code: PileProbe (the quick pile of 20 December, also with it on), SiegeTwo part C, LifeGate, RaidDeathGate and LeaveGate.
- All green but one line, once. In the first LifeGate run the breaker went past the wall row and hit him (D3).
- Two more LifeGate runs were fully green, D3 too. It was green in all my earlier runs that I still have logs of.
- In the red run the PC froze for 175 to 468 ms at a time during that charge (`early_lines.txt`). I think a long frame carried the breaker through the wall. It looks only one point ahead each frame, which fits, but it is not proven. If it is right, it can happen to a player on a slow PC, with or without this job.
- I did not run the same waves on the old build side by side.

Raw lines: `bench.txt`, `old_checks_switch_off.txt`, `early_lines.txt`.

## What changed
- New: `Swarm/SwarmPile.cs` (the slow pile and the high places), `Swarm/Editor/SwarmGatePile.cs` (this bench, `SwarmGate.PileClimbGate`).
- `SwarmRig.cs`: two settings (`pileSPer2M` 25, `pileReachM` 0.9) and the calls into the new file. `pileOn` stays OFF.
- `SwarmLife.cs`: while he is up on something, the bite turns go to the ones up there.
- `SwarmPlay.cs`: the slider.
- `SwarmGateFirstRaid.cs`: the old pile check now sets the number to 0, so it still tests the old quick pile.
