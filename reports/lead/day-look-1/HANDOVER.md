# Hand-over for the office: the accepted day look (Coder 7, 1 Jan 2027)

Branch `survival/forest-look-1` (not merged). All code in `GrandEngine/Assets/_Survival/Look/Forest/`. Nothing of another team's is edited.

## The accepted look = these sheet rows ON (all are OFF by default; off = today's picture, pixel for pixel)
- Hazy sun: `look.day_haze`
- More colour: `look.day_colour`
- Snow pass 3d, all eleven: `look.snow_form`, `look.snow_blue`, `look.snow_kinds`, `look.snow_contact`, `look.snow_tracks`, `look.snow_sparkle`, `look.snow_blown`, `look.snow_fire`, `look.snow_wells`, `look.snow_drifts`, `look.snow_relief`
Fog distance is not touched: today's fog (his pick A).

## The numbers he accepted (defaults in code; each is one static row)
| Row | Value | What he sees |
|---|---|---|
| `SunPath.NoonDeg` | 12 | a low midwinter sun at noon |
| `SunPath.HazeShaftMode` | 2 | soft bloom round the sun ("ray on. I like this one"); 0 = off, 1 = old march |
| `SunPath.HazeRayRound` / `HazeRaySource` | 1.1 / 0.4 | reach and source size of that bloom, in screen heights |
| `SunPath.HazeSoft` / `HazeSoftMaxM` | 0.0125 / 0.5 | shadow edge widens this many m per m from the caster (ground only) |
| `SunPath.ColourStep` | 2 | warm cream where the sun strikes; 1 = fainter |
| `SnowLook.BumpAmt` | 2 | bump strength (1 = pass 3c) |
| `SnowLook.LineAmt` | 1 | drift lines (0 = none) |

## Known weak points (do not be surprised)
- The rays do not fan; they are a bloom. Upright poles in front of a sun at the horizon cannot give leaning streaks with this method.
- The forest test spot (cams gs1, gs2, gs4) lies in the south ridge's shadow at 12 degrees: no sun, no shadows there. Use the `go` position for sunlit views.
- Soft edge is on the ground only; bark and the body keep the hard edge.
- The sun's disc stretches to an oval near a screen corner.
- Drift lines read as thin drawn lines under flat light.
- Loose logs and sticks get no snow (another team's material: needs a hook in the wood pieces' material). Tracks have no raised rim (needs a hook in SnowPrints).

## Cost (clean: run alone from start to end, 1 Jan 2027, home PC, ms a draw, noise about 0.1)
| Set | ms | Over today |
|---|---|---|
| today | 3.49 | |
| FINAL SET (snow 3d + haze + rays + soft edge + colour step 2) | 5.27 | +1.78 |
| all snow 3d alone | 5.06 | +1.57 |
| haze all on, alone | 4.09 | +0.60 |
| haze without rays and soft edge | 3.76 | +0.27 |
| rays (the bloom) | | +0.01 to +0.11 |
| soft edge by distance | | +0.22 |
| colour, either step | 3.44 | 0 (inside the noise) |
| for comparison: old march | | +0.23 |
On top of the snow the haze adds only +0.20. The snow is 88% of the cost. The laptop is the limit and is NOT measured: this is the home PC.

## How to re-make the pictures
Bench: `-executeMethod GE.Survival.Look.Forest.EditorTools.ForestLookBench.RunAndQuit -flMode haze -flParts fu,clip,cost -flHazeVis 1 -flCams <cams.txt> -flClip <dir> -flOut <dir> -mySwitches <csv>`; snow: `-flMode snow -flParts c3,cost`. `bench.txt` ends in `PASS`. Unity changes `Assets/_Survival/Settings/SurvivalGround.mat` during a run: restore it, never commit it.

## Reports
`reports/lead/day-look-1/README.md`, `HAZE.md`, `HAZE2.md`; `reports/lead/snow-look-2/README.md`, `PASS3D.md`; `reports/lead/forest-look-1/README.md`, `NIGHT-SET.md`. Pictures and clips are on the home PC only (not in git).

## Still open
Cost on the laptop; the rest of DAY-LOOK-1 (sky gradient and clouds, ice in the air, morning twilight still, ground wind under the low sun); the night set for joint-17 (`airglow`, `airshafts`, `fireshadow`) on the final joint-16 commit.

## Hooks the ground wind needs (named, NOT built; other teams' files)
| hook | where | what it gives |
|---|---|---|
| Hull edges for plumes | CrashWatch (the wreck) | Plumes lift off bump crests and tree feet only: the snow look does not know the wreck. Needed: the wreck's top edges as a short list of line pieces (two world points each), or the hull written into the snow map window (`_GES_Map`) as height. The plume shader then treats an edge as a lip. |
| Falling snow reacts to local winds | `Weather/Look/SnowIntensity.cs` | The flakes read the world wind only. Under the searcher they should be driven outward too. Needed: that file asks `SnowLook.WindAt(place)` (world wind plus every local wind, m/s, world xz) in place of the plain world wind near the camera. |
| The searcher's downwash | `survival/searcher-1`, Coder 4 | The call is in `WIND.md` ("Local winds: the call for Coder 4"): add a `SnowLook.LocalWind` to `SnowLook.LocalWinds`, move its `At` each frame, remove it when it stops. |
