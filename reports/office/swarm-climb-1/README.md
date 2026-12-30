# SWARM-CLIMB-1, step 1: some machines climb high walls (30 December 2026)

**In short:** in the swarm playground about half of the machines climb a wall, go over it and come down inside. The other half gnaws at it. It is behind `enemy.climb_high`, OFF. The check passes, and with the switch left off it fails, as it should. That OFF equals today is only partly shown (see below). Steps 2 to 4 of the plan are not started, and piling is not in it.

## See it

Swarm playground, **Alt+T**, the panel on the left. It has the switch, a button for each of the four buildings, "send 12", "mend", the five numbers, and a line that says how many climb and how many gnaw right now.

## Measured (12 machines sent, he stands inside)

| Building | What happened |
|---|---|
| 3 m wall | 5 climbers, all 5 got in; the last climbed 3.00 m in 3.00 s |
| 6 m wall | 4 climbers, all 4 got in; 6.00 m in 6.00 s |
| 3 m wall with a lip of 1 m | none climbs, all gnaw |
| Hut with a flush roof, he is inside | none goes onto the roof, they gnaw |
| The same hut between them and him, FORCED (climbing at 8 m/s, so that over is shorter than round) | 2 crossed the roof |
| 3 m wall that can break | 3 got in over it, the gnawers broke 2 pieces |

- When the wall breaks, the switch goes off, or a climber is killed on the wall, nothing stays hanging in the air.
- Of 200 machines 110 climb at share 0.5 and 143 at 0.7. Each keeps what it is when the share goes up.
- 84 machines at the 6 m wall cost 0.75 ms a frame with it off and 0.74 ms with it on. Other programs ran, so this shows only that there is no large cost.
- Red run (switch left off): 12 checks fail.

## OFF equals today: shown only for seconds 0 to 7

I ran the new and the old code twice each with the switch off: 40 machines, 40 seconds, the place of every machine written down each second.

- **First set** (climb code `b08d3aaee`): all four runs are the same to the last digit from second 0 to 7. After that they part, and the two runs of the old code part from each other too.
- **Second set** (the merged branch): one new and one old run are the same from second 0 to 10. The other two part from them at second 0 and second 1; one of those two is the old code.
- **Why no longer:** the game does not repeat itself exactly. In the second set the height of the ground under the first machine already differs by less than a millionth of a metre at second 0. I think something in the world goes by the real clock, but I did not find what. From there tiny differences grow, so this test cannot show more.
- I also read every changed line in `SwarmRig.cs` and `SwarmLife.cs`: what changes a machine's way asks for the switch, or for a machine that is climbing. That is reading, not a measurement.

## Not proven, not clean

- **The top edge looks wrong.** A machine rises bolt upright a body length above the wall, legs in the air, before it tips over. Being mended as the next commit.
- Tried only in the playground with its own test walls: not on his grid buildings, not at the wreck, not in the game's world.
- Not tried together with `enemy.steady_way`. Climbers on their climbing map do not use its rule.
- No machine crossed a roof at the normal climbing speed; at 1 m/s round was always shorter there.

## For the director

- Does half climbing and half gnawing feel right, and is 1 m/s up and 2 m/s down a good speed?
- Is a lip of half a metre a fair way to keep them out?

## Files

`Swarm/SwarmClimb.cs`, `SwarmFace.cs`, `SwarmClimbYard.cs` (new), `SwarmRig.cs`, `SwarmLife.cs`, `SwarmPlay.cs`, `SwarmSheetRows.cs`, five rows in `numbers.csv`, `Swarm/Editor/SwarmClimbGate.cs`, `SwarmTraceGate.cs`, `SwarmClimbStills.cs`. Results: `gate.txt`, `gate_red.txt`. This branch holds `office/swarm-flip-1` too. Nine pictures are on the office PC in `office-stills/swarm-climb-1`, not in git.
