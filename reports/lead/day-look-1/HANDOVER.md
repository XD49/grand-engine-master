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

## Cost
NOT measured clean for the final set. Disturbed readings (another editor beside): haze all on about +0.7 ms a draw, all snow about +1.0 to +1.5, colour about +0.1. A clean run alone is owed; do not quote totals until then.

## How to re-make the pictures
Bench: `-executeMethod GE.Survival.Look.Forest.EditorTools.ForestLookBench.RunAndQuit -flMode haze -flParts fu,clip,cost -flHazeVis 1 -flCams <cams.txt> -flClip <dir> -flOut <dir> -mySwitches <csv>`; snow: `-flMode snow -flParts c3,cost`. `bench.txt` ends in `PASS`. Unity changes `Assets/_Survival/Settings/SurvivalGround.mat` during a run: restore it, never commit it.

## Reports
`reports/lead/day-look-1/README.md`, `HAZE.md`, `HAZE2.md`; `reports/lead/snow-look-2/README.md`, `PASS3D.md`; `reports/lead/forest-look-1/README.md`, `NIGHT-SET.md`. Pictures and clips are on the home PC only (not in git).

## Still open
Clean cost; the rest of DAY-LOOK-1 (sky gradient and clouds, ice in the air, morning twilight still, ground wind under the low sun); the night set for joint-17 (`airglow`, `airshafts`, `fireshadow`) on the final joint-16 commit.
