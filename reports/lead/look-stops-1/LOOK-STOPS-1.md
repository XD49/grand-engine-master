# LOOK-STOPS-1: the walking freezes (Coder 7, 2 Jan 2027)

Branch `survival/look-stops-1`, from `office/joint-17-play` (d909fe9fc). Files changed: `Look/Forest/SnowLook.cs`, `ForestLook.cs`, `Editor/ForestLookBench.cs` only.

## Weak points first
- Measured in a BATCH bench (`-flMode stops`): he is slid in a straight line at 6 m/s and the bench draws the game camera itself. It is not his real walk in a window, and the office's `-lagStops` windowed run was not repeated (batch-only rule at home). The office should run its own 500 m on this branch.
- Home PC only (Ryzen 5 7600, RTX 5060 Ti). The laptop was not measured.
- One frame of 125 to 130 ms is left at 426 m in every run, old way and mended. It is not the look (draw 3 ms, look's hook 0.0 ms): something in the game's own update there. Not looked into.
- The mend uses a worker thread. If the worker is slow (a weak 2-core machine), the swap draw WAITS for it, so a short stop could come back there. Not seen here: the worker took 80 to 190 ms and the row copy before the swap takes longer than that.
- The still pair is near black: his play set starts in the dark. The sameness is proven by numbers (below), not by eye.
- The timers stay in the code (a few clock reads a draw).

## What it was
- NOT the material pass (the office's reading). In 500 m it changed 0 materials; it holds 1 ground material. It costs 3 to 6 ms every 2 s, and it runs in LateUpdate, not in the camera hook.
- It is the TREES' FEET map (`look.snow_wells`, on in his set). The snow look keeps a 128 m window round the camera and re-centres it every 24 m on an axis (33 m walked on a diagonal: the office's 30-35 m). In the one draw that swaps the new window in, the wells of every tree within 90 m (700 to 1,550 trees, a 34 x 34 point square each) were worked out at once.

## The mend
1. `SnowLook.FeetAside` (on): the same maths runs on a worker thread, begun with the window's first rows, taken at the swap. The trees are copied out on the main thread first; the worker touches no Unity object.
2. `ForestLook.ScanSpread` (on): the 2 s material pass reads 250 renderers a frame, not 5,000 in one. The first pass after a look is turned on is still at once.
No hook in terrain code was needed.

## Numbers: 500 m, seed 1, his switches, each run ALONE (no other Unity editor, checked every 10 s), back to back 22:07 to 22:17
| run | frames over 100 ms | over 50 ms | of them a window swap | look's hook in the 18 swap draws | slowest frame |
|---|---|---|---|---|---|
| before 1 | 17 | 30 | 16 | 54 / 160 / 200 ms (least / middle / most) | 257 ms |
| after 1 | 1 | 1 | 0 | 1.5 / 1.7 / 1.8 ms | 125 ms |
| before 2 | 17 | 19 | 16 | 55 / 156 / 171 ms | 207 ms |
| after 2 | 1 | 2 | 0 | 1.5 / 1.7 / 2.0 ms | 129 ms |

Material pass, most in one frame: 6.2 and 3.6 ms before, 1.8 and 1.9 ms after.

## Same picture
In every run: the feet map old way and mended is equal number for number (219,722 points, same sum, hash 0A7A92C0), and the still is equal in all 2,073,600 pixels (most difference 0 of 255). Pair: `stops_before.jpg`, `stops_after.jpg` (not in git).

## Co-op
Nothing per player. The windows are per camera and only drawn; no world state is touched.

## The day pair (added 2 Jan, 23:01)
Run d5 (`-flMode stops -flParts day`), alone. His switches untouched; for this run only the game's clock is held at noon (`O.Clock.Paused`, set to 600 s of the 1,200 s day; it stood at 1,275 s, night, when the bench came to it). He stands at -501.1, -531.8 with 8 trees 5 to 15 m ahead; the window is told to re-centre on the camera there (bench flag `SnowLook.BenchRecentreNow`: the same spread copy and swap as walking 24 m from its middle), old way then mended, game time held across both. Stills 2 and 30 draws after the swap: equal in all 2,073,600 pixels both times; feet map equal (243,343 points, hash ED90D1BE, 1,312 trees).
Weak point: the re-centre is forced while he stands, not reached by walking (walking to it left the two passes 15 m apart in my first tries: the bench's fault, not the mend's).
Files (not in git): `day_old_way_2_after.jpg`, `day_mended_2_after.jpg`, `day_old_way_30_after.jpg`, `day_mended_30_after.jpg`.
