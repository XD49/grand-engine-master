# 2026-12-11 Coder 3: PACKED-BASE, born snow on a packed base

Branch `survival/packedbase`, off the trunk 4cbf7a2e, then merged with the trunk tip 5a2b3624 (one grid, Survival_One). First code commit f5949151; the Survival_One commit is listed at the end. Stills are in `reports/playtest/2026-12-11_packedbase/`.

## Cons first
- **I changed a shared Core file, `GroundData.cs`** (after the trunk merge, so Survival_One gets the packed base).
  - It now has a generated packed layer (`packedGen`), next to the generated snow total. Born crust is firm snow, but NOT an edit, so saves stay small.
  - Clear edits goes back to the crust; an edit that changes the packed snow saves the absolute packed depth, as before.
  - Survival_World's pieces (`WorldGen`) and Survival_One's valley (`ValleyGen`) both fill it.
- **I changed one rule in Coder 4's `One/Editor/OneSceneTools.cs`:** "second Play starts clean" expected zero packed snow. It now expects the packed layer to equal the born crust (no pressed snow on top).
- **I changed `Core/SnowPrints.cs` (the footprint mesh):** it treated ANY packed snow as a print. With a born crust everywhere, every point the drift touched was moved to the fine print mesh: Survival_One frames went from ~12 ms to ~30 ms, and the drawn top was raised. Prints now count only packing over the born crust (`GroundData.PressedAt`). After the fix: frames p50 11-14 ms, drift p99 under 2 ms, ONE CHECK PASSED.
- **In the 3D views the crust still looks like loose snow.** Only the debug map tints it (amber). A crust look belongs to the snow look step.
- **"5-10% bare" holds inside the playable walls (7.9%), not over the whole drifted square (21.5%).**
  - About 16% of the 1 km square lies outside the edge walls. Its rising edge ground is steep and bare.
  - My first numbers (17% of the square over 45°) came from that edge ground. Inside the walls only 3.6% is over 45°.
- **There are no wind funnels.** The drift has only one prevailing wind and no sideways speed-up in gullies. Bare ground comes from exposed crests and windward tops that the drift scoured, plus steep rock.
- **Some bare ground is the old generator's rule, not the wind.**
  - Rock starts at 42° and gets only 3 cm of start cover, so the 42-45° rock band starts nearly bare.
  - About 2% of the walkable ground is that band. It is in the 7.9%.
- **The upper windward face can go bare within about 10 m of a crest.** The exposure counts windward slope as well as crest height, so a steep windward top strips too. On the test ground the lower face keeps its crust. Set `windward` to 0 for crests only.
- **The crust stripping is a rule at generation, not the live drift's.** The stripped crust joins the loose snow (the total is kept exactly), and the loose snow beside it slides down onto the stripped points.
- **Born drift now takes 6.4-10.6 s, against 7.2 s before** (the exposure pass, plus a slide pass after stripping). J to "all loose" makes a second map on the worker (about 7 s, once). Both maps are then kept, so J back is instant.
- **Cliff edges are still up to 10 cm over the repose angle in the world**, the same as BORN-DRIFT (2,048 points now, 4,035 before). On the test ground it is 0.

## What it does
1. **`Core/BornDrift.Make(..., out float[,] packed, out report)`**:
   - It splits the start cover into a packed base (`min(cover, depth)`) and loose snow on top.
   - The drift runs on the loose snow only, over ground + packed, so the wind cannot move the packed base. `DriftGrid` is unchanged.
   - Where the drift took all the loose snow AND the ground is exposed, the crust thins to nothing:
     - exposure = (height over the mean ground within 16 m) / 4 m + windward × the rise along the wind;
     - the crust thins from exposure 0.3 to 0.6.
   - The stripped crust is added back to the loose snow, then the loose snow is slid to the repose angle.
   - It returns the total depth, plus the packed base as an out array.
   - With `packedBase.depth = 0` (the Core default) the result is exactly BORN-DRIFT's (tested). The old overloads are unchanged.
2. **The report** now also gives:
   - the packed and loose m³;
   - the bare share, and the bare share before any wind;
   - the share scoured to the crust;
   - the crust stripped.
3. **Settings** (`BornDriftSettings.packedBase`, set in `WorldSettings.bornSnow.drift.packedBase`): `depth` 0.15 m, `crestRadius` 16 m, `crestRise` 4 m, `windward` 1, `thinFrom` 0.3, `thinTo` 0.6, `bareUnder` 0.02 m.
4. **Ground data:** `GroundData.SetGeneratedPacked` / `BasePackedAt` / `BasePackedLayer`. The born crust is walkable firm snow in both scenes.
5. **World:** `BornSnowMap.Packed` holds the base. J cycles: born with a packed base → born all loose (BORN-DRIFT) → flat. The HUD line says which is on.

## Numbers (Survival_World, the 1 km square)
| | inside the walls: bare | bare on the walkable ground (<45°) | packed crust showing | snow |
|---|---|---|---|---|
| packed base | **7.9%** | 5.3% | 27.4% | 296,575 m³ (packed 108,954) |
| all loose (as before) | 23.2% | 21.3% | 0% | 300,837 m³ |

- **Whole drifted grid** (square plus margin): snow 401,292.5 → 401,292.5 m³ (packed 148,092, loose 253,201); crust stripped 9,327 m³; depth 0-4.9 m (all loose: 0-5.5 m).
- **Layer map** (2 m pixels of the square, edge ground included): bare 21.5%, crust 23.7%, loose 54.8%.
- **Test ground** (160 × 60 m, ridge and bank):
  - bare: 8.5% of the walkable points with the packed base, 54% all loose;
  - the crest is bare, and the lower windward face keeps its crust;
  - fixed-point ratio 0.25 (BORN-DRIFT's was 0.21; the limit is 0.35).

## Survival_One (the valley)
- bare 7.9% (all loose 27.7%); walkable bare 6.2%; crust showing 34.9%; ground edits at start 0.
- `OneValleySettings.asset` has `bornDrift.packedBase.depth` 0.15.

## Tests (`Core/Tests/GeneratedPackedTests.cs`, 3 new: the crust is firm but not an edit; edits round-trip and clear goes back to the crust; the born valley starts on a packed base. `Snow/Tests/PackedBaseTests.cs`, 5 new; the 7 BORN-DRIFT tests unchanged and green)
- The bare share is inside the target: 2-10% of the walkable test ground, under half of the all-loose share, the crest bare, and the lower windward face crusted.
- The drift never moves the packed base:
  - with no stripping, the packed base out equals the base in at every point, and the total keeps the snow;
  - with stripping, the crust only thins, and only where the loose snow was scoured.
- The slope limit still holds (under 2 cm on the test ground).
- With no packed base, the result is exactly BORN-DRIFT's.
- The born loose snow is nearly a fixed point of the live drift over ground + packed.

## Stills (`Survival/Check born snow (stills)`, check save slot)
- `0_depth_map.png` (packed base), `0_depth_map_all_loose.png`, `0_loose_packed_bare.png`:
  - dark = bare ground;
  - amber = the packed crust showing (a debug tint);
  - white to blue = loose snow by its depth;
  - red dot = the ridge the cameras stand on.
- The four views, each in three states: `packed_*`, `loose_*` (BORN-DRIFT), `flat_*`.

## Files
- Changed:
  - `Core/BornDrift.cs`
  - `World/BornSnow.cs`
  - `World/WorldGen.cs` (`MakeBornSnow(..., allLoose)`)
  - `World/SurvivalWorld.cs` (3-state J, map cache)
  - `World/Editor/BornSnowTools.cs`
  - `Settings/WorldSettings.asset`
- New: `Snow/Tests/PackedBaseTests.cs`.
- After the merge: `Core/GroundData.cs`, `Core/ValleyGen.cs`, `Core/ValleySettings.cs`, `One/Settings/OneValleySettings.asset`, `One/Editor/OneSceneTools.cs` (one rule), `Core/SnowPrints.cs` (prints over the crust only), `World/BornSnow.cs` (`PackedAt`), `World/WorldGen.cs`; new `Core/Tests/GeneratedPackedTests.cs`.
- Not touched: `DriftSim.cs`, `SnowTestSettings.cs`, `DriftRules.cs`, Dig/Dig2, OneRig.
