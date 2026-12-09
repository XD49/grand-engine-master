# Coder 3 hand-over: IMPORT-1 (not started), Wed 9 Dec evening

Written at about 75% context, before starting IMPORT-1, as the Lead asked.
The next Coder 3 chat starts IMPORT-1 from here.

**State of the branches**
- START-1 is merged (trunk f7c771be).
- RAID-5b (`coder3/raid-5-rig`) has trunk f7c771be merged in and is compiled. Its suite and push sha are in the Lead report.
- My worktree is `D:/Game Dev/GE-raider`. It is checked out on `coder3/raid-5-rig`. Branch IMPORT-1 off the trunk: `git checkout -b coder3/import-1 origin/explore/frontier-ring1`.

## The job (Lead brief, 12-09)
Bring Art's 17 D0 models into the game, behind a knob that ships 0. Either:
- reuse `ring1_art_base`, which already swaps the home heat, hopper, bunk, scrap pile and pick; or
- add a new knob, `ring1_art_props`.

I'd add `ring1_art_props`, so the props can be judged apart from the base set.

**Sources**
- The list is `ArtSource/ART-2_import_list.md` on main 9ed67bd7. In the Dopamine Factory checkout (read-only for git) run:
  `git show 9ed67bd7:ArtSource/ART-2_import_list.md`
- The files are under `D:/Game Dev/Dopamine Factory/ArtSource/Props/Pickups/...` and `ArtSource/Buildings/...`. Copy them into `GrandEngine/Assets/_Game/Resources/...` in GE-raider.

**The models:** log pile, dead trees A/B/C, scrap chunks A/B/C, coal heap, supply crate, ration, ore rocks A/B, campfire, bench, sledge, field burner and drill.
- The campfire has lit, low and out states with flame and ember. `CAMP_Flame` is an empty node only: the flame and light are ours to make.
- The field burner's `BURN_Fire` is also an empty.

**Rules**
- Bilinear filtering with mipmaps, no recolour. FBX import scale 1 (the Raider4 settings).
- If the shading looks faceted, set normals to Calculate at 60°.
- Fit colliders to the models; don't stretch a model to its grey box. The sledge is 0.89 m wide against a 1.3 m box. The bench is 0.68 x 1.70 x 1.10 m against a 0.9 m block.
- The export json's texels_per_m values are wrong for the bench, drill and sledge. Use the table in the list.

**Where each model goes (gather nodes and the START-1 nodes)**
- **Gather props:** `Ring1Gather.cs`, the `GatherView` switch per `Gather.Kind`.
  - Logs → LogPileA. Logs is my START-1 kind; it is shown now by three boxes.
  - Snag → DeadTreeA and B; the brief says tree A/B are the axe trees.
  - The stump swap on felling stays as it is.
  - Scrap → ScrapChunk A/B/C. Coal → CoalHeapA. Crate → SupplyCrateA.
  - Pick one variant per spot from its index so the choice is stable.
- **Campfire:** `CampfireView` in `Campfire.cs`.
- **Bench:** `Inv1Bench.cs` (Block, AnvilFoot, AnvilTop, AnvilHorn).
- **Sledge:** `Sledge.cs` (Bed, RunnerL, RunnerR, and the Load sphere, which becomes `SLED_Load`).
- **Field burner:** `FieldBurner`.
- **Drill:** find its view with `grep -n "class .*Drill.*View"`.
- **Ore rocks:** the ore outcrop or pick node.
- **Ration:** the list found no grey box for it.

**The pattern to copy**
- ART-IN-1 / `BaseArt` (see `BaseArt.Refilter()` in Look3Tools) and `Raider5Look.cs` load a Resources FBX and hide the grey box parts.
- Look in `Scripts/Look/` for BaseArt and copy how it handles the knob and the filtering.

## Stills: the START-1 six again, with models, at noon
- The tool is `GrandEngine.EditorTools.Start1Tools.Run` (`Assets/_Game/Editor/Start1Tools.cs`). It writes `reports/playtest/2026-12-09_start1_*.png`. Change the date stem.
- **Why the START-1 stills were night-dark (not verified).**
  - `Weather.On` needs the knob `ring1_weather_on` to be 1. It is 0 in knobs.csv, so `Weather.Set(300f)` in my tool had no effect, and the scene kept the old lighting.
  - Look3Tools gets its readable grey noon in two steps: it sets `ring1_look_wash`, and its script puts `ring1_art_base` 1 into the knobs file for the run, because Bootstrap reloads knobs.csv at Play.
  - Check first: log `Weather.On` and `Weather.Light` in the tool.
  - Then do the same for `ring1_weather_on` and the new art knob. Edit the file for the run and copy it back afterwards (see `tools/coder/look3_stills.sh`). Clear the storm the way Look3Tools `Set()` does (`Storm.Left = 0`, `WeatherLook.I.Storm = 0`).
- The shots are camera-only, so the HUD prompts are not in them.

## Tools (batch Unity, hidden)
- The scripts are in the 12-10 Coder 3 hand-over: `hu.ps1`, `u.sh` and `t7.sh`.
- A copy is in my scratchpad, which may be wiped.
- A full suite takes about 1-2 minutes of tests plus the compile. Run it in the background.
- Before a commit, restore the three auto-changed Unity files:
  `git checkout -q -- GrandEngine/Assets/Settings/UniversalRenderPipelineGlobalSettings.asset GrandEngine/ProjectSettings/TimeManager.asset GrandEngine/ProjectSettings/DynamicsManager.asset`
- Check knobs.csv for duplicate keys: `cut -d, -f1 knobs.csv | sort | uniq -d`.
- Edit files with Python in binary mode and keep their line endings. Never `sed -i` the CRLF files.
- Never touch the GE-c5 editor. Check `isPlaying` and that no Unity holds GE-raider before a batch run.

## Gotchas from START-1
- `Start1Tests` clears `GameState.Stock` in SetUp, because other fixtures leave stock behind that fills the pocket slots. Do the same in new fixtures that count slots.
- `Craft.Parts` is cached. Call `Craft.Reload()` after changing anything that `Inv1.Patch` reads.
