# office/plate-2: the print plate on Coder 2's fix

Office test, seed 1, both places, old build and snow-plate tip. Bots find bugs only; this page has measurements and pictures, no judgement of the look.

## The builds (named beside every result)

| name on this page | game code | test code | branch |
|---|---|---|---|
| **OLD** | 4596b995b (survival/sleeper-1) | 4804eec28 | office/plate-2 |
| **TIP** | 4ba53a4e1 (survival/snow-plate-1 tip) merged with the OLD line | the same test, 65ad7e966 | office/plate-2-merged |

- **Which commit:** Dopamine Factory named **779f7e210**. While the job was starting, survival/snow-plate-1 moved on. The Lead moved the job to its tip, **4ba53a4e1**, because 2b40d34a9 changed game code. In 779f7e210 the steepest ground that takes a print was a fixed 50°. From 2b40d34a9 it follows the move rules: Loop/WorldFeet.cs hands over max(walk cap, bare-hands top) each frame. The tip did not move again during the runs (checked with git fetch: still 4ba53a4e1).
- **The merge:** the test does not compile on 4ba53a4e1 alone. CwProbe needs sleeper-1 code that the snow-plate line does not have (CrashWatchPatrol.ProbeRifleInHand, CrashWatchRestart, CrashWatchRig.WayWhy and others). As allowed, TIP is 4ba53a4e1 merged with the OLD test line on an office branch, for the test only. The merge had no conflicts. Nothing was pushed to survival/snow-plate-1 or survival/sleeper-1.
- **What TIP has that OLD lacks:** every snow-plate-1 and snow-edge-1 commit since their common base 4d639d942. That includes 58704b80a ("the trodden snow's sheet carries the ground's own bend, so it no longer stands out as a pale straight-edged panel") and 76ae54a58/2b40d34a9 (the steep limit). This test cannot say which of those commits makes the difference in the pictures.

## SnowPrints.SteepDeg, printed once at each place

| | a, the foot of the face (22.5, -154.9) | b, the slope (20.0, -133.0) |
|---|---|---|
| OLD | the build has no SteepDeg | the build has no SteepDeg |
| TIP | **50°** | **50°** |

The 50° on TIP is the handed-over number: walk cap 50 and bare-hands top 50, so the larger is 50. It is not the field's default.

## The steps

- **Order of steps:** as walks-2.
  1. From the camera spot east of the place: a still ("before").
  2. He walks to the foot and back: a still ("walked"), then the heights.
  3. He pushes west into the face (W, W ±25°, Shift+W, Space+W, three tries), then comes back: a still ("pushed"), then the heights.
- **Forcing:** FORCED noon, with the machines cleared and held, as in the panel run. The test uses real keys only.
- **One place per Play:** at noon he still freezes in about 4.5 min. The first try of both places in one Play died just after b's walked heights, so each place was run in a Play of its own. Warmth at the start of measuring was 88 (OLD) and 89 (TIP).
- **The push stays near the place:** on the slope, the first b try walked over the top and away (it ended at x -88). The push now stops beyond 4 m west of the place, and he aims back at it. This was mended before every run on this page.
- **Push time:** at a, about 115 s (OLD) and 120 s (TIP). At b, about **71 s** on both builds, not 115: he is held at the slope sooner, and the 4 m limit cuts the walk parts short.
- **Camera spots:** a at (37.3, -154.9) and b at (36.7, -133.0), facing west. The run lines give where each still was taken; the frames line up with walks-2 panel_03 and push_03 (`side_by_side/a_walks2_old_tip.png`).

## Heights: each number by its own name

The sheet is the snow-prints piece the place lies in: 'Snow prints sheet 2,-20' at a and 'Snow prints sheet 2,-17' at b. All values are in metres.

- **(a) over the ground collider, straight down:** the highest sheet point over the "Chunk … ground" collider.
- **(b) over the DRAWN snow, square to the slope:** for every sheet point that the sheet draws (used by a triangle) and that lies over a drawn snow triangle (a chunk triangle not hidden under the fine layer), its gap to that triangle, square to it. The other sheet points lie over ground hidden under the fine layer, where the sheet is the snow.
- **(c) the bounding box:** the renderer's bounds, and nothing else.
- **(d) over the untouched snow top, straight down:** added by the office. SnowPrints.UntouchedTop is where the snow was before any tread. A print only presses down, so above 0 means a plate standing up. The deepest press is printed beside it.

| place, step | build | (a) collider | (b) drawn snow, highest (points over 6 / 9 cm) | (c) bounding box | (d) untouched top, highest (deepest press) |
|---|---|---|---|---|---|
| a walked | OLD | 0.47 | 0.005 (0 / 0) of 90 pts | 2.00 x 0.82 x 2.00 | 0.006 (0.23) |
| a walked | TIP | 0.47 | 0.005 (0 / 0) of 90 pts | 2.00 x 0.82 x 2.00 | 0.006 (0.20) |
| a pushed | OLD | 0.47 | 0.004 (0 / 0) of 104 pts | 2.50 x **2.22** x 3.00 | 0.000 (0.32) |
| a pushed | TIP | 0.47 | 0.004 (0 / 0) of 98 pts | 2.50 x **2.21** x 2.50 | 0.000 (0.33) |
| b walked | OLD | 0.24 | 0.005 (0 / 0) of 372 pts | 8.00 x 3.32 x 4.00 | 0.000 (0.21) |
| b walked | TIP | 0.24 | 0.005 (0 / 0) of 362 pts | 8.00 x 3.32 x 4.00 | 0.000 (0.21) |
| b pushed | OLD | 0.24 | 0.005 (0 / 0) of 402 pts | 8.00 x 3.32 x 5.50 | 0.000 (0.21) |
| b pushed | TIP | 0.24 | 0.005 (0 / 0) of 402 pts | 8.00 x 3.32 x 5.50 | 0.005 (0.21) |

- **The 6/9 cm allowance:** known and allowed per Coder 2's test, a point beside packed snow may stand up to 6 cm over the drawn snow, and 9 cm once. Here no point reaches 6 cm on either build. The highest is 0.5 cm.
- **The heights barely differ between the builds.** (a) and (c) are the same to the centimetre, and (b) and (d) stay under 1 cm. The old 0.47 m and 2.21 m come back on TIP. The sheet's points sit where they did; what differs is the look (see the pictures).
- **(a) is not a height over the snow.** It is the height over the collider under the snow, so the snow's own depth is in it.
- **(c) is not a height either.** The box takes in the sheet climbing the face, up to y 15.50 at a and 16.62 at b.
- **A rough (b) was tried first and dropped:** a plane fitted to 8 to 28 nearby drawn points. It gave 0.07 to 0.12 at a and 0.34 to 0.57 at b on both builds. Those are fit errors on a bent slope, not gaps. It is still in the run lines as "(b, rough …)". The table uses the exact (b).

## The pictures

All stills are 1101 x 506. Full frames are in `stills-old_a/`, `stills-old_b/`, `stills-tip_a/` and `stills-tip_b/`, as 01 before, 02 walked, 03 pushed.

| file | what |
|---|---|
| `side_by_side/a_old_over_tip.png` | a: OLD row over TIP row, before, walked, pushed |
| `side_by_side/a_face_area_2x.png` | a: the face area at 2x, OLD over TIP |
| `side_by_side/a_walks2_old_tip.png` | a: walks-2 (panel_03, push_03), then OLD, then TIP, walked and pushed |
| `side_by_side/b_old_over_tip.png` | b: OLD over TIP |
| `side_by_side/b_face_area_2x.png` | b: the face area at 2x, OLD over TIP |

What the stills show:

- **a, OLD:** after the walk there is a thin dark sliver at the foot. After the push a **dark straight-edged panel** stands at the foot of the face, about as tall as his body, the same as walks-2 push_03.
- **a, TIP:** after the walk and after the push there is no panel and no sliver. His trodden snow shows at the foot.
- **b, OLD:** a dark patch at the foot of the slope, already in "before", because his walk from the wake spot to the start point passes the slope place. It grows into a dark straight-edged block after the push.
- **b, TIP:** no dark patch or block at any of the three steps.

This held in both rounds run on each build: the round with the rough (b) and this one.

## The runs

- **Run lines:** `plate_old_a_seed1_run.txt`, `plate_old_b_seed1_run.txt`, `plate_tip_a_seed1_run.txt` and `plate_tip_b_seed1_run.txt` hold the CWPROBE lines, with the "held" rows left out.
- **Exceptions:** none from the test in these four runs. Every run ended with "RESULT cw57plate seed 1 <tag>: 3 stills" and exit 0.
- **Earlier tries, set aside and not on this page:**
  - tries 1 to 3: he never moved, because the test's GateInput was not ticked for cw57;
  - try 4: both places in one Play, died at b;
  - the first b alone: walked away over the top;
  - TIP alone: did not compile.
