# Art: handover to the office PC (2026-12-02)

The office PC does **concept, 2D and ComfyUI work only**. Every Blender / 3D task stays on the home PC, parked until a home 3D artist runs.

**Read first:**
- `reports/Team - how we work.md` (rules; rule 9 = report to the Lead only)
- `reports/session-log/Art - handover.md` (the long history: PS2 method, ComfyUI setup, GM's environment brief). Its "Next" list is out of date: use the table below.
- `reports/Studio - Locked.md` and `reports/Studio - Work list.md`

**Rules:** don't commit, push or switch branches; the Lead commits. Edit only Art files; never write into `GrandEngine/Assets` (it belongs to the Coder). Never overwrite: bump the version. Update the `art` line in `reports/board/status.json` every turn. Cards about looks need 1000 px pictures in `reports/board/img/`. Ask the director before any download. AI pictures are references only. Player text uses engine and world words only. Renders: Eevee + ray tracing (Workbench for grey-box views); Cycles only for texture baking.

## 1. Open Art tasks

| # | Task | Where | Status | Files | Done when |
|---|---|---|---|---|---|
| 6 | Grey-box colour plan add-on: bar piles on the P2 shelf | **2D (office)** to finish the card; the bar colour swap is a material change for the Coder | **Dropped for now (director).** The main plan is LOCKED (art-colours, 2026-12-01). Add-on mockups were rendered at home; no card was posted (art.json is unchanged). | Script `tools/blender/make_colour_bars.py`; renders `ArtSource/Board/Colours/bars_{iso,third}_{A,B,C,compare}_v01.png`; card pictures copied to `reports/board/img/Art - bar piles colour *.png` | If it comes back: a card with A brass shelf / B dark steel shelf / C B + cool iron bars #AEC0D6 (recommend C: the brass shelf competes with "yours" yellow; pale iron bars match iron ore and steel machines). |
| 21/22 | Environment paintings for the GM (cold desert A/B/C, region strip, Home stalled at night) | **2D (office)**, ComfyUI SDXL + ControlNet depth | First look v02 + v03 are done (`reports/board/img/Art - first look v0*.png`). Paintings from the GM brief are the next 2D job. | `tools/comfy/comfy_sdxl_cn.py`; depth passes come from the home Blender scripts `make_firstlook_v03.py` / `make_regionstrip.py` (existing renders in `ArtSource/Concept/FirstLook/` can be reused) | The paintings are on the GM's card (gm-environment). |
| 32 | PS2 look round 4 tried on other models and places | **3D (home)**, parked | Next after #31 renders. | `tools/blender/make_ps2_tex*.py`, `ArtSource/Concept/T19_Calib/` | A card with pictures. |
| 23 / 27 | Palette v3 night state; land before/after | **2D (office)** | **Parked** (working plan). | `reports/Art - Grey-box colour plan v0.md` | Only if the director asks. |
| frost | Frost mask shader / frozen ground options | **3D (home)**, parked | In progress before the move (uncommitted edits to `make_frostcrust_s0.py`, `make_frost_ground_options.py`). | `reports/Art - Frost mask shader plan v01.md`, `reports/Art - Frozen ground options v01.md` | The Lead picks it up with a home 3D artist. |

## 2. Decisions not yet in a report
- **Lever box:** the current version is **v04** (`ArtSource/Props/LeverBox/PH_LeverBox_s0_v04.fbx`). v03 fixed the Lectern's inward faces; v04 also fixed the 5 dial slabs. The Coder's "fewer ticks" note: v04 has all 21 ticks, checked; it is a Unity-side issue.
- **Bar ingot s0 v01:** `ArtSource/Props/Bar/PH_Bar{Iron,Copper}_s0_v01.fbx`. 0.35 × 0.30 × 0.70 m, pivot at the bottom centre, iron #B4B9C2, copper #D9773A.
- **Engine outline v13** (committed c4c08b1): bar-mouth holes at x ±3 (0.6 wide, sill 1.1, top 1.5, 0.6 deep), visual only. From v13 the outline exports to `ArtSource/Environment/EngineOutline/`, not Assets.

## 3. What stays on the home PC
- **Every Blender / 3D task:** all `tools/blender/*.py` game models (lever box, bar, engine outline, Gasket, inspection port, ore patch, buildings, creatures), their versions (`_s0_vNN`, never overwritten), LODs, and texture bakes.
- **Model sources:** `ArtSource/Props/`, `ArtSource/Environment/`, `ArtSource/Buildings/`, `ArtSource/Creatures/`, and the relic reference (never touch `ArtSource/_RelicReference/`).
- **Depth/grey-box renders for ComfyUI** come from home Blender scripts. On the office PC, reuse the renders that are already there, or ask the Lead for new ones.
- **Board cards live in an Artifact database** that the Lead manages on the home PC. Art supplies the pictures and the card text.
