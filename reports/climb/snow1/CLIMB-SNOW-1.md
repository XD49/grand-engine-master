# CLIMB-SNOW-1: he climbed on plain snow

Coder 6, 25 December. Repaired. W down over the edge of a slope is a walk, a slide or a drop now, never a climb.

## Weak points first

1. **This takes back something the director asked for.** On 23 December he wished to climb down by walking straight at a ledge. I had made slopes do the same (42 to 60 degrees). For slopes that is off now. Ledges and walls are as before.
2. **To climb down a steep slope there is no way from its top any more.** He slides. On the slope he can still take hold with S, or sideways.
3. **A high slope can kill him.** Seed 1 has a drop of 12.8 m at (24.5, 13.3, -171.1). W over it: 12 m down in 1.5 s, dead. I saw that in a run whose log I did not keep. With the old rule I only have a run that broke off there with an exception, after which the world was loading again; I take that for the same death. It is about 45 m from where he wakes. The gate only names it now and does not walk him over it.
4. **Slides hurt sometimes.** Of 16 drops, two hurt him by a fall: 5.8 of his life where he went down 11.7 m (seed 1) and 26.9 where he went down 8.5 m (seed 2). The drops are chosen by their first 2.5 to 5 m, but the ground goes on falling: he went down 2.8 to 11.7 m on seed 1 and 7.3 to 9.5 m on seed 2. Two more read 8.0 with no fall; I take those for a machine's shot, not checked.
5. **He still climbs UP snow slopes of 42 to 60 degrees.** That is the rule of CLIMB-2 and I left it. Every climb in the gate goes up, on faces of 43 to 56 degrees.
6. **On seed 2 he stops in the climb while W is held,** at (41.9, -2.8, -111.9), on the snow bank east of the hull. S frees him within 0.6 s. The old rule does the same there. Repaired on 26 December, see `CLIMB-BUGS-2.md`.
7. **One red run of the climb gate is explained by likelihood, not proved.** The first full run had four red lines. Three are on faces this change does not touch. The fourth, lane 55 rock, is a slope of the kind it does touch, but he goes up there and the change only acts on the way down. He stood or hung still as if W was never pressed. The test now looks whether its keys are heard and sends them again. The next run passed, and the keys had gone missing three times in it.
8. **Three of five seeds have no drop to walk down** near the start (3, 7 and 13), so the drops are seeds 1 and 2 only.

## Why it happened

The snow was not read as a wall. The climb did what I had told it to: walking over the top of a slope of 42 to 61 degrees with 1.5 m or more below, he turned and took hold from the brink. A low snow bank fits that rule.

## What is changed

- Walking over the top of a slope never takes hold.
- On the slope, a key that points down it never takes hold. A key along it or up it does, as before.
- The old rule is behind a switch, `slopeFromTop` in the climb settings, off.

## What is measured

W alone from where he wakes, 8 directions and the reported one (63 degrees), 40 m each.

| | Old rule, seed 1 | New rule, seed 1 | New rule, seeds 2, 3, 7, 13 |
|---|---|---|---|
| Took hold on the way down | 4 of 9 ways | 0 of 9 | 0 of 36 |
| Took hold walking down a drop | 6 of 6 | 0 of 6 | 0 of 10 (seed 2) |
| Left hanging, W and S both dead | 0 | 0 | 0 |

- The reported place comes back with the old rule: he took hold 14.3 m out, at (19.7, 15.9, -123.6). In my run he came off by himself after 2.8 s.
- I never got the state where S does nothing. In my runs S always moved him within 0.6 s.
- On some ways he stops before 40 m. Each time it is the hull or a rock in front of him, and S moves him. Walked again with both rules in turn, he stops at the same place.

## His feet under the snow

**His feet are not 0.46 m under the snow.** That number is a marker inside his body, which the climb hangs straight below his hips. On a slope that point lies inside the ground. The feet that are drawn are elsewhere.

| The drawn toe, at the most | Under the snow top | Under the solid ground |
|---|---|---|
| Climbing down, old rule, seed 1 | 25 cm (27 cm of loose snow there) | 2 cm |
| Climbing up, new rule, seed 1 | 8 cm (9 cm of loose snow) | not under it |
| Climbing up, new rule, seed 2 | 32 cm (36 cm of loose snow) | not under it |

He sinks into loose snow and stands on what is under it. Nothing is changed for this.

## Checks

| Gate | Result | Log in `../runs/` |
|---|---|---|
| 8 ways, seeds 1, 2, 3, 7, 13 | PASSED, 0 errors | `snow_walk8_seed*_new_rule.txt` |
| Crash world, HUD from start to night, with Alt+R | PASSED, 0 errors | `sleeper_gate_snow_fix.txt` |
| Crash world, legs | PASSED, 0 errors | `legs_gate_snow_fix.txt` |
| Full climb gate, first run | FAILED, 4 red lines | `climb_gate_snow_fix_run1_red.txt` |
| Full climb gate, second run | PASSED, 0 errors | `climb_gate_snow_fix.txt` |
| Animation (ANIM-2) | FAILED, the same 66 red lines as before the change | `anim2_gate_snow_fix.txt` |

- The crash world gates ran on survival/sleeper-1 at 16c32a84f plus this fix.
- The climb gate and ANIM-2 ran on the climb branch (`claude/coder6-freeclimb-0f9443` at 04a49c3b9), not on the play branch. It has more climb code than the play branch: the catch at the top of a jump (`FreeClimberTopKey.cs` and lines in `FreeClimber.cs` and `FreeClimberKeys.cs`).
- The climb gate has new lines: W over the top of five slopes (45 to 60 degrees) takes hold 0 times. The old lanes from the brink still run, with the old rule on.

- The walk is a gate line now: `HudGate.Legs` with `LEGS_ONLY=walk8`, `LEGS_SEED` for the seed. `GE_FROMTOP=on` gives the old rule.
- The Alt check follows the new Alt+R. It asks for: one reload, the same seed, the first hour, the first place, empty hands, one HUD.
- The old rule's walk is `../runs/snow_walk8_seed1_old_rule.txt`. It ends with an exception, not with a finished gate (see weak point 3).
