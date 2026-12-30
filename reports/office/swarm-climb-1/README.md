# SWARM-CLIMB-1, step 1: some machines climb high walls (30 December 2026)

**In short:** in the swarm playground about half of the machines climb a wall, go over it and come down inside. The other half gnaws at it. It is behind `enemy.climb_high`, OFF. The check passes, and with the switch left off it fails, as it should. That OFF equals today is only partly shown (see below). Steps 2 to 4 of the plan are not started, and piling is not in it.

## See it

Swarm playground, **Alt+T**, the panel on the left. It has the switch, a button for each of the four buildings, "send 12", "mend", the five numbers, and a line that says how many climb and how many gnaw right now.

## Measured (12 machines sent, he stands inside)

| Building | What happened |
|---|---|
| 3 m wall | 5 climbers, all 5 got in; the last climbed 3.00 m in 3.03 s |
| 6 m wall | 4 climbers, all 4 got in; 6.00 m in 6.03 s |
| 3 m wall with a lip of 1 m | none climbs, all gnaw |
| Hut with a flush roof, he is inside | none goes onto the roof, they gnaw |
| The same hut between them and him, FORCED (climbing at 8 m/s, so that over is shorter than round) | 2 crossed the roof |
| 3 m wall that can break | 3 got in over it, the gnawers broke 2 pieces |

- When the wall breaks, the switch goes off, or a climber is killed on the wall, nothing stays hanging in the air.
- Of 200 machines 110 climb at share 0.5 and 143 at 0.7. Each keeps what it is when the share goes up.
- 84 machines at the 6 m wall cost 0.74 ms a frame with it off and 0.75 ms with it on. Other programs ran, so this shows only that there is no large cost.
- **Feet:** in every frame that a machine is more than half a metre up on the 3 m wall, the 6 m wall and the hut, at least two feet touch it. Nobody falls.
- Red run (switch left off): 16 checks fail.

## The edge

First a machine rose bolt upright a body length above the wall, legs in the air. Now its body rolls round the edge, belly close, front feet on the top or the far side and back feet still on the near side. The way down inside starts with the same roll. Speed and who climbs are as before.

The foot count found two real faults on the way, both mended: machines dropped off the far edge instead of climbing down, and a 2 cm gap between two wall pieces was taken for the edge.

## OFF equals today: shown only for seconds 0 to 7

I ran the new and the old code twice each with the switch off: 40 machines, 40 seconds, the place of every machine written down each second.

- **First set** (climb code `b08d3aaee`): all four runs are the same to the last digit from second 0 to 7. After that they part, and the two runs of the old code part from each other too.
- **Second set** (the merged branch): one new and one old run are the same from second 0 to 10. The other two part from them at second 0 and second 1; one of those two is the old code.
- **Why no longer:** the game does not repeat itself exactly. In the second set the height of the ground under the first machine already differs by less than a millionth of a metre at second 0. I think something in the world goes by the real clock, but I did not find what. From there tiny differences grow, so this test cannot show more.
- The edge mend came after both sets, and the comparison was not run again. In `SwarmRig.cs` it changes only how a machine on a wall is drawn.
- I also read every changed line in `SwarmRig.cs` and `SwarmLife.cs`: what changes a machine's way asks for the switch, or for a machine that is climbing. That is reading, not a measurement.

## Not proven, not clean

- This page is about the playground's own test walls. His grid buildings: see `reports/office/climb-grid-1/README.md`. Not tried at the wreck or in the game's world.
- Not tried together with `enemy.steady_way`. Climbers on their climbing map do not use its rule.
- No machine crossed a roof at the normal climbing speed; at 1 m/s round was always shorter there.

## For the director

- Does half climbing and half gnawing feel right, and is 1 m/s up and 2 m/s down a good speed?
- Is a lip of half a metre a fair way to keep them out?

## Files

`Swarm/SwarmClimb.cs`, `SwarmFace.cs`, `SwarmClimbYard.cs` (new), `SwarmRig.cs`, `SwarmLife.cs`, `SwarmPlay.cs`, `SwarmSheetRows.cs`, five rows in `numbers.csv`, `Swarm/Editor/SwarmClimbGate.cs`, `SwarmTraceGate.cs`, `SwarmClimbStills.cs`. Results: `gate.txt`, `gate_red.txt`. This branch holds `office/swarm-flip-1` too. Pictures are on the office PC, not in git: `office-stills/swarm-climb-1-edge` (12, with the mended edge, taken one small correction before the last code) and `office-stills/swarm-climb-1` (9, before the mend).
