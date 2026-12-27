# HULL-CAM-1 r9-3 (Coder 5): why he stands 8 mm lower in the full run

Branch `survival/look-through-h3`. Probe flag `-cwCamSink` (with `-cwCamSinkFar` for the control). Batch runs, seeds 4 and 1.

## Weak points first

1. Two seeds only. One place per seed in the hull, one control place per seed.
2. That it is the fire is shown by the control run. Which of the fire's two snow rules does it is not shown by a run.
3. Runs A and B ended at set-down 8 of 16 with exit 3: the machines killed him there in both runs (the game's line: "the machines tore you down") and the probe held the old body. The probe now stops with a line instead. The two old lines files end at set-down 8.
4. The control place on seed 4 has thin snow (35 mm, all loose). On seed 1 it has 350 mm.
5. This is not a fault of the camera. Nothing was mended.

## Answer

He is lower because the snow under his feet melts while he stands 1.3 m from the hull fire. The set-downs do not lower him. Standing away from the fire does not lower him either (beside the fire he goes down 5.7 mm on seed 4 while only standing).

## Numbers

Seed 4, at his hull place:

| when | his feet | snow under him | his feet over the firm layer |
|---|---|---|---|
| 1 s after set-down | -22.3446 | 30.1 mm | 42.0 mm |
| 61 s, standing still | -22.3503 | 24.0 mm | 42.4 mm |
| set-down 1 (67 s) | -22.3516 | 22.6 mm | 42.5 mm |
| set-down 8 (105 s) | -22.3528 | 21.2 mm | 42.6 mm |

He drops 8.2 mm in 105 s. The snow drops 8.9 mm. The loose layer stays 11.4 mm; the packed layer under it shrinks. On seed 4 his feet stay the same height over the firm layer, within 0.6 mm.
This matches the earlier runs: -22.345 set down alone, -22.353 after 87 s in the full run.

Seed 1, at his hull place: snow 283.5 mm -> 216.9 mm in 60 s standing, 176.8 mm by set-down 8. His feet 15.0274 -> 15.0230 (4.4 mm). On seed 1 his feet do not stay the same height over the firm layer: it grows from 53.9 to 65.5 mm.

Control, 30 m from the hull and its fire, standing still 60 s:

| seed | his feet at 1 s | at 61 s | snow at 1 s | at 61 s |
|---|---|---|---|---|
| 4 | -23.6742 | -23.6742 | 35.0 mm | 35.0 mm |
| 1 | 18.8150 | 18.8150 | 350.0 mm | 350.0 mm |

Nothing moves away from the fire.

## The code that does it

Two rules of the fire take snow away, and I have not shown which one does it here.
- The likely main cause (the Checker's reading, 7926dd33a): the fire's pit rule, `Fire/FirePits.cs` line 61 with `GridWoodSnow.FeatherRim`. It reaches 1.5 m from the fire from the first moment and does not go through `Snow.Melt`. He stands 1.25 m from the fire's middle. By the Checker's arithmetic its growth fits seed 1's snow closely.
- Probably not the main cause: `Fire/WoodFire.cs` line 567 (`Snow.Melt`, `Snow/SnowField.cs` line 489). Its disc is 0.5 to 0.75 m round each hot piece, short of where he stands.

## What it means for the camera numbers

Runs that set him down once and runs that keep him there for a minute differ by a few mm in his height. Compare camera heights only between runs of the same length, or relative to his feet.

## Files

`hull_cam_lines_sink_seed{4,1}.txt` (A and B), `hull_cam_lines_sinkfar_seed{4,1}.txt` (control). Gate exits: sink 3 and 3 (he died, see weak point 3); control 0 and 0; 0 exceptions of the game's in all four.
