# WATER-1, step A: he swims, and he never walks under water

Branch `survival/water-1`, from 3c907c0f7. Game code as run: **4a13d73cd**. Later commits change only the gate, one test and this page.
Seed 1 only. Swim gate: PASS. The old gates are listed at the end with what is still missing.

## Weak points first

1. **The pose is a stand-in.** He stands upright in the water with head and shoulders out, legs walking, rifle in his hands at the water line. Coder 5's clips replace it.
2. **Swimming is slow and cold, and only partly judged.** On the straight line he swims about 20 m at 0.8 m/s. His warmth goes from 100 to 47 in 26 s, by the wet and cold rules that were already in the game. I did not change them.
3. **Getting in is not graceful.** At an ice edge he drops the 1.3 m to swim depth in one short fall. No splash, no sound.
4. **Getting out uses the old climb movement,** at any height up to 0.6 m over the water. It costs nothing and is never refused.
5. **Nothing else swims yet.** Machines still walk the bed. Logs still lie on it. A machine near the bank can still kill him in the water (it did in run 51d0ee901).
6. **All numbers are Systems' stand-ins,** except one of mine: `swimAccelS` 0.4 s, how fast he reaches swim speed. They are in `Core/Resources/Water.asset`. They have no row on the live panel yet.
7. **Only the lake on seed 1 was swum.** No river, no other seed, no night, no blizzard, no swim with a full pack, a log or a sledge.

## What he does now

- Deeper than 0.72 of his height (1.3 m) he floats and swims. He stands again at 0.67 (1.2 m).
- While he swims there is no fall, no slope rule, no jump, no dive, no crouch, no free climb and no footprints.
- The rifle and the core stay as they are, by the Lead's ruling for step A.
- Pushing toward a bank or an ice edge within 1.6 m for 0.35 s takes him out.
- The camera stays over the water.

## Two faults the gate found, both mended

1. **He climbed out and slid straight back in** (8 of 12 sides, run c342ea207). The slope rule read the lake bed 1 m away as a steep fall, so flat ice by a hole counted as a slide. Now deep open water counts as its surface.
2. **He hung in the lake and could not move** (run 51d0ee901). The climb-down read an ice edge over 5 m of water as a 5 m ledge and started a climb. In the water nothing released its hold on his speed. Now the drop is counted to the water, and swimming releases the climber.

## The swim gate, seed 1

Windowed, real keys. **Forced:** noon, every start place, warmth back to 100 at every start, rifle in his hands, no patrol.

| Check | Swimming on | Swimming off (as it was) |
|---|---|---|
| Straight line, crash to sleeper 1, 20 m of open water, 3.3 m deep | across in 26 s, stands on the far side | he froze to death after about 71 s, not across |
| Head under water on that line | 0 of 784 frames | not counted: the gate stopped at his death |
| 12 sides of the deepest place (4.9 m): in and out again | 12 of 12 (8 ice edges, 4 banks) | not run |
| Head or camera under on the 12 sides | 0 frames | not run |
| Health lost by dropping in | none on all 12 | not run |
| Put on the bed at 4.9 m | he comes up and swims | not run |
| Rifle | fires, as before | not run |

The camera was never lower than 0.47 m over the water. His head was never lower than 0.50 m over it.

## Files

- `stepA/swim_on_4a13d73cd.txt`, the passing run, and four stills from it.
- `stepA/swim_off_4a13d73cd.txt`, swimming off.
- `stepA/red_run_c342ea207.txt` and `stepA/red_run_51d0ee901.txt`, the two red runs.
- Command: `-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSwim -cwSeed 1 [-cwSwimOff]`

## The old gates

On 4a13d73cd ("after"). The same gates on 3c907c0f7 ("before") run next.

| Gate | After | Before |
|---|---|---|
| Ice pad (`IceGate`) | green, no errors: `stepA/ice_gate_after.txt` | not run yet |
| Core, Move, Rig, body tests | 145 of 146; red: `WorldDriftTests.APassIsSpreadOverFramesInsideTheBudget`, one 15.6 ms hiccup against a 3 ms limit, with other Unity runs on the PC. Not proved harmless until the before run | not run yet |
| Legs (`HudGate.Legs`) | not finished: stopped by my 900 s limit, runs again | not run yet |
| Free climb, trail, Loop | not finished | not run yet |

The new test of the water's level (`WindowShiftTests.WaterLevelIsTheOpenWaters`) compiles and is not run yet.
