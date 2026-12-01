# Coder: state of the build

Date: 2026-12-01. Branch `night/engine-draft1-unity` at f56a48c. Read-only survey; no code changed.
Last prerelease: `graybox-v8.2-draft1` (2026-11-30). `main` is still v7.4, the last version made with the director.

## The short version
- **Strong:** the engine hand loop (burn, rev, shift, ship), Draft 1 engine sound, the relic in the game with the x-ray cut and the director's camera, a working Factorio-style factory, and a bot that plays 20–40 minutes and writes logs.
- **Weak:** fight mode is a prototype that the bot never plays in third person, and no person has played v8.1 or newer.
- **Missing for "one long world":** no save, no procedural map, and no automated tests.
- **North star check:** we are closer to "Factorio from above, with an engine minigame" than to "Factorio in third person plus Helldivers". Third person is only a raid camera, and the swarms are small (2–12 Gleaners).

## How the branches stack up
`main` (v7.4) → `polish/v7.4.1` → `night/v7.5` → `night/v8-casino` (slices 1 and 2, v8.1) → **`night/engine-draft1-unity`** (Draft 1 sound, Q/E keys, v8.2 label, the relic).
`night/v8-slagborn` is a parked experiment and is **not** in this branch.

## What exists and works

### The project
- **Version and layout:** Unity 6000.6.10f1, URP. There are about 41 scripts (~9.3k lines) in `GrandEngine/Assets/_Game/Scripts/`.
- **One build scene:** `Graybox.unity`. It is almost empty; `Bootstrap.cs` builds the whole world in code.
- **Bench scene:** `RelicPreview.unity`, driven by `Editor/RelicBatch.cs` for batch renders.

### The engine, the heart of the game
- **`EngineCore.cs`** (849 lines) holds the burn:
  - ignite (hold F), then heat, rev and shift (Q for gas, E to shift);
  - shift grades: short, clean, perfect or over-rev;
  - a push multiplier, then ship (hold F) or meltdown;
  - bars forged, a smelting queue and a fire tier from perfect streaks.
- **The cold engine:** if the engine sits idle for 40 s, machines run at half speed. It never dies.
- **Engine Draft 1 sound** (`EngineVoice.cs`, `ShiftSounds.cs`): the lab synth ported 1:1 (I6 only). Recorded shift sounds climb with the combo.
- **Run tree** (`EngineTree.cs`, key G): XP and levels, 3 branches. Cores and relics persist in PlayerPrefs.
- **Stages** (`Shift.cs`): quotas start at 2,000 and grow 3x per stage. Clearing a stage gives a breach charge and a reward pick.

### The relic, in the game since commit f17f125
- **The model:** four straight-4 arms (`RelicBuild.cs`, `RelicRig.cs`) with the crank, pistons and flames driven by the revs.
- **Lever box** on each side, plus named mouths `Mouth_S_1..20`.
- **X-ray cut:** the `Section.shader` cut through the active side.
- **Camera glide** (1.1 s) to the director's Blender camera during a burn.
- **Rules unchanged:** the 31×31 footprint, and any open-side tile works as a mouth.

### The factory
- **Grid and buildings:** a 1 m grid with 13 building kinds: belt, splitter, smelter, forge, drill, big drill, assembler, rack, arm, inserter, chest, lab, wall.
- **Build mode** (B): keys 1–7, R rotates, drag lays belts, right-click picks up.
- **Crafting and research:**
  - hand crafting with a queue, and a quickbar;
  - 26 techs read from `Resources/Data/techs.csv`, plus `knobs.csv` and `tiers.csv` (synced from the Claude Sheet);
  - labs that speed up research.
- **Power field** in front of each open side; reach grows by stage.
- **Surges** (slice 1, in engine words): each drill output rolls for 1 ore, a twin, or a surge spill you scoop by hand.
- **Repair:** wrecked buildings mend for free when you walk past.

### Fight (slice 2 and v8.1)
- **Fight mode** (H): a 0.6 s swoop to an over-the-shoulder camera. WASD and mouse, Shift runs, right-click aims, left-click fires (5 shots/s).
- **Enemies:**
  - Gleaners steal ore and run home.
  - Brutes come from minute 10 and smash what is in their path.
  - Breach Gleaners go for the seal and for you.
  - All are made from primitives and walk in straight lines, with no pathfinding.
- **Raids:**
  - The first comes at 5–7 minutes, then every 2–4 minutes depending on Attention, ±35%.
  - There is no countdown; the game auto-swoops you into Fight mode.
- **Breach raids** open the sealed sides: south starts open, north, east and west start sealed.
- **Engine strike** (`StrikeCall.cs`):
  - A ship stores a strike, up to 3.
  - In Fight mode, hold Q, then release in the window. It lands after 2 s.
  - Damage by grade: 4 / 8 / 14 / 8.
- **Being hurt:** the player has HP, gets downed, and a drop pod brings them back. Walls cost 2 iron bars.

### Tools
- **`BotPlayer.cs`** (Editor only): plays through the real inputs.
  - It builds a fixed order and researches a fixed wishlist.
  - It shifts with a human-like timing error and defends from the hip in Build mode.
  - It logs FINISH, PACE, FIGHT and SURGES lines to `GrandEngine/PlaytestLogs/bot_*.txt`.
  - Run it with `BotPlayer.Run(8, 20)` in Play mode through the unity CLI.
- **`AgentScripts/BurnCheck.cs`:** a scripted burn check (Start, Rev, Shift, Status, Walk).
- **Telemetry:** a JSONL session log for every play (`Progress.cs`), plus an F9 "feeling" marker.

## Half done
| What | State |
|---|---|
| Per-side running | All four relic sides share one engine. The ignition plan (F at a side's lever, each side runs on its own) is waiting for approval. |
| Ignition sequence and hand crank | Approved as a design and prototyped in the lab. In Unity the start is still "hold F". There is no crank start, no stall, and no start from third person. |
| Lever box | Primitives only, and it does nothing but animate. |
| Strike in the hands | It works, but the bot called only 1 strike in 20 minutes while 3 sat stored. It has never been tried by a person. |
| Fight feel | IMGUI HUD ("throwaway until the fun gate passes"), primitive enemies, a procedural gun sound. |
| Combo burn (v6) | Switched off (`Tune.Combos = false`). Rack, ComboArm and `Combo.cs` sit dormant. |
| Engine presets | Only I6 is in Unity. The lab has 8 presets (thumper to V12) as the cylinder ladder, and 5 shift styles. |
| Map | Hand-laid: a 120 × 120 m ground, fixed vein lists nudged ±1 tile, with no seed. Slice 3 (a 2 km procedural world) is a plan waiting for approval. |
| Art | Steel textures are placeholders. There are stray thin lines in the director's Deck/Pipes meshes. |
| Lab | Belts & inserters is a "coming" page. The old Engine page is dead code. |

## Known bugs and risks
1. **The burn HUD covers the stack tops** in the director's camera framing.
2. **The bot gets stuck walking** 3 times in 20 minutes on the relic build and teleports. (Correction, same day: it isn't the relic. The slice 2 logs show it too: the bot walked straight into the 31 m engine block when crossing to the far side. Fixed; see `Coder - fix tier order and stuck walks.md`.)
3. **Tier order in the PACE line looks wrong:** tier 2 is reached at 0:09 and tier 3 at 0:15, before tier 1 at 0:19. The tier conditions (`sides:2` and `sides:3`) don't require the earlier tier, so winning breaches skips ahead. Pacing numbers can't be trusted until this is fixed.
4. **Research is slow on this branch:** 4 of 26 in 20 minutes, against 19–21 of 26 in 40 minutes before. That may only be the shorter run, plus the bot spending time on breaches. Needs a 40-minute re-run.
5. **Fights are too safe for the bot:**
   - 0 downs, 0 engine bites, and every breach won.
   - The bot aims perfectly from Build mode, so it never tests third person.
   - Real difficulty is unknown.
6. **Raids slow the factory:** stages 3–5 come 40–75% later than slice 1, with likely causes unproven. The director said not to tune this until the tier plan is in.
7. **No automated tests at all**, so a regression is caught only by a bot run or by eye.
8. **No build script:**
   - Builds are made by hand into `Builds/`.
   - The version label is hard-coded in `Progress.cs:421`.
   - `bundleVersion` is still 0.1.0.
   - `v8.0-fight` and `v8.1-loop` were never zipped or published.
9. **Small issues:**
   - The lab dashboard shows "—" for shift styles B and E.
   - Dead code: `Bootstrap.PlaceVein`, `K.Ship`, `FillBonus`.
   - Unity template leftovers: `SampleScene`, `TutorialInfo`.
10. **Not checked by a person:** no playtest of v8.0, v8.1 or v8.2 has come back yet. The last playtest notes on file are for v3, and v7.x was bot-only. The v8.1 playtest sheet is unused.

## Gap list against the core loop
| Step | Where we are | Gap |
|---|---|---|
| **Build** | Works from above: belts, inserters, drills, smelters, assemblers, labs, chests, walls. | It is still Factorio-length chores in places. The "4x shorter, more arcade" goal isn't designed yet (no fast-build tools, no blueprints or stamps). Building happens only from the top-down view. |
| **Tend** | The burn, the cold engine and Draft 1 sound work, and the relic is in. | No crank start, stalls or per-side ignition. The ignition sequence plan isn't approved. "Tend while you build" depends on the HUD and sound telling you when to rev, which no person has tested. |
| **Raid** | Surprise raids, auto-swoop, Gleaners and Brutes, breaches. | Swarms are 2–12 enemies (Helldivers fights are dozens to hundreds). Straight-line walking. No enemy variety beyond 2 types. Enemy art isn't chosen (Slagborn is parked). |
| **Strike** | Stored strikes, Q rev-and-release, damage by grade. | It's rarely used (1 per 20 minutes by the bot). It isn't tied to the new Q/E gas and shift feel, so it is a separate gesture from the burn. No air-strike look (the beam plus explosion idea is only in the ignition plan). |

## Gap list against the north star: "Factorio in third person plus Helldivers"
1. **Third person is half the game, but in the build it is a visit.** You build and tend only from above. The ignition plan moves the start into third person; building in third person isn't designed.
2. **Helldivers swarm shooting:** small packs, a single gun, no stratagem-style calls beyond the one strike. No weapons or loadout, no objectives outside the base. Missions are parked by the director's own order (first loop first), so this gap is expected for now.
3. **One long world:** no save and load, no procedural map, a 120 m playfield. This blocks any session longer than one sitting. **This is the biggest technical gap.**
4. **Performance:** untested for big swarms or big factories. Everything is primitives plus IMGUI.
5. **Data:** `techs.csv` has 26 techs, while the Claude Sheet plan has 67. The tiers aim at an 8–12 h plan.

## What I'd suggest next (for the Lead; nothing started)
1. A short playtest by the director of v8.2-draft1 with the v8.1 sheet. Real feel data matters more than more features.
2. Fix the tier-order bug and the bot's stuck walks around the relic, then do a 40-minute bot baseline on this branch.
3. A one-command build-and-release script (version label from one place, zip, `gh release` prerelease).
4. A small set of edit-mode tests for the engine rules (shift grades, cold engine, quota), so feel changes can't break the rules silently.
5. Save and load, before the big map, so long play becomes possible.
