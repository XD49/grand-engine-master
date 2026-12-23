# MAT-WALL-2: the steel wall on the real parts, lighter by day, posts of their own

Look first: `MAT-WALL-2_phone.jpg`. All stills: `stills/`. Uses Art's ART-MM-2 pictures (main `cf195565e`).

## Gaps first
1. **By day the body now fades into the wall.** Both are mid grey. At 15 m he is hard to see in front of it. The old dark wall did not have this problem.
2. **The day lift is on this wall only.** Trees, props and the body do not have it. If it ships for walls alone, the wall is lit differently from what stands beside it.
3. **Snow on the wall's top cannot be seen from the ground.** The wall is 2 m high. No snow hangs over the edge, so from eye height only the snow on the level bar shows.
4. **The blizzard still looks almost like the white day.** The weather is held at Blizzard and flakes fall, but the fog stays at 180 to 850 m, the same as on a calm day. Not looked into.
5. **The plate still repeats every 1.6 m.** It is mild now. I can find it at 3 m by looking for the same stains.
6. **The night shine is still broken into bright spots** on the part nearest the fire.
7. **The plate's corner is set by hand to this wall's foot** (`_Origin`). In the game each slab would have to set it, or the plates start at a random height.
8. **Dusk and dawn were not looked at.** The lift follows the daylight and is zero at night; only noon and night were taken.

## 1. The shader
- `GE/Survival/WallPlate`, written in **HLSL**, not Shader Graph.
- **One projection per face**, not triplanar: the same look on flat parts for one set of samples, not three. It works at any turn of the wall. Round or bevelled parts would need triplanar.
- Plates run on across the pieces and do not stretch with the cubes.
- `_Snow` 0 to 1: Art's snow rule on faces that point up, and on the level bar. At 0.5 the snow draws back to patches.
- `_DayAir` 0 to 1: the day lift (see 4). Set to 0.7.

## 2. The real wall, two slots
- On the game's own stretched cubes: 24 panels wear the plate, 4 posts wear `IndustrialPost`. No swapped boxes.
- `GridBuild` has two new fields, `WallPanelMat` and `WallPostMat`. Nothing in the game sets them, so **the shipped wall keeps its wood look**.
- Each side of a post takes one of Art's three faces. Stacked posts take the same one, so the bolts run on.

## 3. Scale (`scale_dry`, `scale_frosted`)
| | Metres |
|---|---|
| Picture repeats every | 1.6 |
| Big plate | 1.6 wide, 1.0 high |
| Two lower plates | 0.9 and 0.7 wide, 0.6 high |
| Wall | 2.01 high |
| Body, as he stands | 1.79 high |

The plate sizes are Art's. The ruler in the still agrees with them by eye.

## 4. Why it was black by day: the light, mostly
Average brightness of the wall at 3 m, 0 to 255. The snow in front is 176.

| Wall | Brightness |
|---|---|
| Wood wall as shipped | 41 |
| Plain mid-grey | 42 |
| Art's first plate | 36 |
| Art's new plate, no lift | 41 |
| **Art's new plate, with the lift** | **79** |
| Plain mid-grey, twice the sky light | 82 |
| New plate, twice the sky light | 76 |
| Plain mid-grey, film curve off | 72 |

- **A plain mid-grey wall is as dark as the steel.** Changing the texture alone cannot fix it.
- Upright faces get little light: a weak sun (0.25), a flat sky light (0.4), and nothing thrown back from the snow.
- Snow gets an extra day lift toward the air colour. Nothing else gets it, so everything else looks black against the snow.
- The film curve (ACES) then pushes dark greys down further.
- The shader gives the wall 0.7 of the lift the snow gets. Art's estimate for steel in the mood picture is 80 to 105.

**Decision for the Lead:** keep the lift per material (safe, wall only), or raise the day's sky light for everything that stands. Twice the sky light gives about the same wall. It also turned the grey body almost white (`why_sky2_*`), so it needs its own pass.

## 5. Frame time (trial scene, 2048 x 960, middle of 480 frames, taken by turns)
| | Now | Dry | Frosted |
|---|---|---|---|
| GPU at 3 m, ms | 1.264 | 1.288 | 1.294 |
| GPU at 1 m, wall fills the view, ms | 1.407 | 1.454 | 1.454 |
| CPU frame at 3 m, ms | 12.67 | 12.53 | 12.59 |
| Material switches at 3 m | 94 | 99 | 99 |

- About 0.03 to 0.05 ms of GPU. No CPU change I can measure.
- One 7 x 2 wall only. A whole base was not measured.
- All trial textures together: 224 KB.

## 6. Pickup message
- **My last report was wrong.** The plain word "scrap" on screen was the machine scrap's message, not the cloth's.
- Now it is "machine scrap" when picked up and when the pack is full, and "cloth scrap" at the frozen dead and at the bench.

## 7. For Coder 2: life gate checks that fail (not touched)
- **Check 5, wall row:** 10 of 10 raiders get through, none gnaws. The same on the base commit `219e5ff20`. Probably older than wall climbing; not confirmed.
- **Check 2c:** flaky. Failed 2 of 6 on the branch and 2 of 7 on the base. About 1 shot in 30 passes through a far raider.
- **Check F:** failed once in 3 on the base, passed both times on the branch.
- These are from the MAT-WALL-1 round. The life gate was not run again for this one.

## Checks
- Batch compile clean, no shader errors.
- Siege gate, part R: all ok, 0 exceptions (scrap pickup and the pack's words). The wall-damage and raid gates were not run again.

## Files
- `Loop/Grid/MatTrial/`: shader, four materials, textures. `pack.py` makes the textures from Art's pictures.
- `LoopScene/Editor/MatWallTools.cs`: takes all the stills and timings. It saves nothing into the scene.
- Changed game code: `GridWall`, `GridBuild` (the slots), `SwarmLife`, `FrozenDead` (the words). The stills tool's assembly now also references URP.
