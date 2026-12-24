# BEAT-PLACE-1: placeholder things over the crash world

Coder 5, 12-24. Branch `survival/beat-place-1` (off `survival/one-1`). Gate: `LoopTools.BeatPlaceGate` (crash world at the start line, real keys, windowed). Gate passed, 29 lines ok.

## Red lines and gaps first

1. **The raid ground is NOT checked.** This branch has no sleeper places in the crash world. They are on `survival/sleeper-1`. The Level Designer kept 70 m round each on paper only. The check must run again after the merge.
2. **The bot's walk met almost nothing.** In 956 s it had a thing within 100 m in front for 32 s, 3%. The longest stretch with nothing in front was 896 s. It met one thing. The gate picked the first heading with a dry way no steeper than 22 deg, and that was 120 deg, the emptiest side.
3. **By sum the picture is uneven.** A straight 600 m from the crash has a thing within 100 m in front for 15% to 74% of the way, by heading. The mean of 12 headings is 45%. The Level Designer counted 42 to 44%. East (90, 120 deg) is near empty: 18% and 15%.
4. **The bot walk is rough.** He was blocked 47 times in 600 m and the gate set him 4 m on each time (188 m in all). He walked 880 m by keys at 0.9 m/s. I do not know what blocks him so often. The seconds above include that time. The wind gate's walk will meet the same.
5. **"In sight" is not tested.** The count is distance and the front half of the camera. Land and fog may hide a thing at 100 m.
6. **At night the tall kinds are nearly unseen from 45 m.** The light and the glow are on, but the night fog takes them (still `beat_2_night_tall_light.png`). Light range 22 m, strength 6, glow x2.5. All are live numbers on the loader.
7. **Things on a slope are lowered.** Art's shapes reach 0.5 m under the ground. On a slope a side of the foot would hang, so the loader lowers the thing until it does not. Seed 1: 14 of 110 lowered more than 0.3 m, most 0.7 m. Seed 2: 5, most 0.9 m. Seed 3: 4, most 1.1 m.
8. **Frame cost is inside the noise.** Middle frame: none 12.1 ms, the 15 near him 14.8 ms, all 110 standing 13.4 ms. The editor's frames move more than that between runs. No cost I can measure.
9. **Seeds other than 1 to 3 have no places.** The loader then lays nothing and says so in the log.
10. They are not saved, carry no loot and no prompt, as told. The colliders are the shapes' own meshes.

## What the director would see

He starts the sleeper world by the start line as before. Flat-coloured shapes stand on the snow round the crash world: boxes, posts, drums, balls, and four tall kinds. Each kind has its own colour. They appear as he comes within about 300 m, piece by piece, as the trees do. He can walk into them and they stop him. At night the four tall kinds carry a small light of their own colour. Nothing stands within 80 m of the crash, in water or in the hull. Toward the east he will walk a long time and meet nothing.

Stills: `reports/loop/beat_1_day_nearest.png`, `beat_2_night_tall_light.png`, `beat_3_day_tall.png`.

## The switch

`BeatRig.PlayOn` is thrown by the start line (`SleeperStart`), so it is ON there by default. `BeatRig.Off = true`, or `-noBeatPlaces` on the command line, takes the whole set away. Outside the start line it is off unless `-beatPlaces` or `BeatRig.ForceOn`.

## The gate

| Check | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Every place has its thing | 110 of 110 | 51 of 51 | 71 of 71 |
| Air under a side of the foot | 0 | 0 | 0 |
| Not Art's size | 0 | 0 | 0 |
| Solid (a ray from above hits it) | 110 | 51 | 71 |
| In water or on ice | 0 | 0 | 0 |
| In the hull | 0 (nearest 52 m) | 0 (28 m) | 0 (36 m) |
| Within 80 m of the crash | 0 | 0 | 0 |
| Within the raid ground | not checked | not checked | not checked |

Also ok: the 20 kinds read with their 20 files; near ones stand (10 of 10 within 260 m), far ones do not (0 beyond 540 m); 15 stand at the start; switch off leaves 0, on again gives 15; the light is on at night and off by day; no light on the small kinds.

## Files

`Beat/BeatRig.cs`, `Beat/GE.Survival.Beat.asmdef`, `Beat/Resources/Beat/` (Art's 20 FBX and `kinds.json` copied from `ArtSource/Props/BeatKinds/v01`, the Level Designer's places as `beat_places.json`), `Loop/Editor/BeatPlaceGate.cs`, one row in `Loop/Editor/SleeperStart.cs`, one reference in the Loop editor assembly.

## 12-24, 19:17: the Level Designer's second places file (LD-BEAT-PLACE-2, main aa7b31f62)

Only the places file changed. Gate passed again on seeds 1 to 3. The numbers above are the first file's; these replace them.

- Things: 155, 137 and 121 on seeds 1, 2 and 3. Every place has its thing, none hangs, none in water, none in the hull, none within 80 m of the crash.
- Lowered more than 0.3 m for a slope: 14, 9 and 9 (most 1.1, 1.1 and 1.2 m).
- The same walk toward 120 deg: a thing within 100 m in front for 280 of 948 s, 30% (before 3%). The longest stretch with nothing in front: 504 s. Two things met.
- By sum over 12 headings: 34% to 76%, mean 57% (before 15% to 74%, mean 45%). The weakest sides are 120 deg (34%) and 300 deg (36%).
- Frame cost still inside the noise: none 14.9 ms, all 155 standing 16.6 ms.
- Still not checked: the raid ground; whether land or fog hides a thing; whether K17 to K20 show from 150 m in day fog, which the Level Designer's count assumes. At 45 m by day the tall one is washed but clear (`beat_3_day_tall.png`).

## The gate's own lines

`reports/beat/BEAT-PLACE-1_gate_lines.txt` (run b4, 12-24 19:17, the second places file). Seed 2 and 3 have no walk and no count by sum in the gate: both run on seed 1 only.

## After the Checker's second check (12-24, evening)

1. **The land in `beat_1_day_nearest.png` is torn: a step, grey streaks and a brown wall in front of the thing.** Cause not proven. My reading from the code: it is the joint between the fine ground near him and the coarse land beyond, with the hanging skirt that hides cracks (`Terrain/Skirts.cs`, `FarLand.cs`). The gate's still camera stands by the thing, away from him, and looks at that joint from the side his own camera never sees. Land still loading is not ruled out. Owed at the next run: the same still with him standing by the thing, and a count of ground pieces not yet made.
2. **A thing inside the screen's frame within 100 m: 16 s, 2% of the walk.** The 30% counts the whole front half round him, also what is off the screen to the sides. Within 100 m all round: 64%.
3. The gate printed the Level Designer's old "42 to 44%" in one line. The line is changed in the code; not compiled or run yet, the PC is held.
4. Seed 2 has four things within 70 m of sleeper 3 (LD-SLEEPER-LIST-4), by the Checker's count. The Level Designer repairs that in the places file.

## 12-24, late: the places file copied again (main 091ce7a7f)

The Level Designer moved four things on seed 2 out of the raid ground of sleeper 3. Seeds 1 and 3 are the same. **The gate has NOT run on this file**: the PC is held for the director's play. Owed at the next run.

## 12-24, night: the gate on the moved places (run b5, file from main 091ce7a7f)

Gate passed on seeds 1 to 3, 0 errors. Seed 2: 137 of 137 stand, none hangs, all solid, none in water, in the hull or within 80 m of the crash; 11 lowered more than 0.3 m for a slope (before 9). Seed 1 numbers as before (walk 29 29%, inside the screen 2%, by sum mean 57%). **Still not checked by the gate: the raid ground.** That the four moved things are clear of sleeper 3 rests on the Level Designer's and the Checker's counts. The gate lines file now holds this run. The changed gate line compiled.
