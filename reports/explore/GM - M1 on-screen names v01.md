# M1 on-screen names v01: every word the M1 player sees

**Grand Mechanist, 2026-12-04.** This is the GM's NOW job from the M1 road map (home Lead, da6417f, §2: "only the names the M1 player sees on screen").
- **Scope:** the HUD, the 11 buildings, the 3 side-1 raiders and the engine parts you touch.
- **The M1 engine** is grey box **v07** (director, 12-04: "Use v07 our current version"). World Book ch3 already uses v07 values.
- **Tags:** **Locked** / **SIGNED** (director) / **PROPOSED** / **GAP**.
- **Rules:** plain engine words on screen, never casino words, lore names codex only. Building names ≤ 11 characters (UI).

## 1. HUD and raid words
| On screen | Status | Source | Note |
|---|---|---|---|
| **rev gauge** (the big dial) | Locked | 12-02 rev-gauge-hud | On screen only; Lab palette exception on purpose |
| **H  To arms** | Locked | ch6 §1 words on screen | Raid start; no "raid"/"wave" words on screen |
| **Get to / Hold the east seal** | Locked | ch6 §1 | Direction word = "side" in book; seal names by compass |
| **SEAL CRACKS** | Locked | ch6 §1 | |
| **Quiet again** | Locked | ch6 §1 | Raid over |
| **Sump** / **Sump cleared** | Locked (DECIDED 12-03) | of-gm-nest-name | The nest on screen. The road map's "nest 1" is a layout word. ch5's older "nest on screen" line (12-02) is superseded; **GM fixes ch5** |
| **too cold to build** (UI message) | PROPOSED wording, UI owns | road map §2 UI | GM wording: **"Too cold to build"** (plain, heat-is-life word). Never "out of range" |
| Hotbar: the 11 building names | see §2 | | |

## 2. The 11 M1 buildings (road map §3)
- **Status:** the director answered batch 3 with **"b"**: rename the names that match Factorio and find new concepts that fit the world (12-03).
- **Decided so far:** only the **Turntable** (12-04). Every other rename is **PROPOSED, waiting for a director pick**.
- **For M1:** the code keeps today's words until the director says so at home.

| Today (code) | GM pick (screen) | Status | Note |
|---|---|---|---|
| Drill | **Stamp** | PROPOSED (Logistics v01 §3) | A steam stamp breaks the ore loose |
| Big drill | **Big stamp** | PROPOSED | |
| Belt | **Drag chain** | PROPOSED (Logistics v01 §1 A) | Gantry/Hoist (SIGNED) are belt levels, **not in M1** |
| Splitter | **Manifold** | PROPOSED | |
| Inserter | **Inserter** in M1 | **DECIDED 12-04 (director): the Turntable comes AFTER M1** | GAP 1 closed. Flag: "Inserter" is a Factorio word on screen in M1. Batch 3's interim pick was **Rocker**; it's the director's call whether an interim rename is worth it before the Turntable lands |
| Chest | **Parts bin** | PROPOSED | Not "Crate" (it would clash with the Service Crate call-down) |
| Smelter | **no on-screen name** (pending director: 10 kinds, or bring it back) | **Systems 12-04: retired** | No recipe, tech or bar slot in code (Progress.cs:375); the engine is the shared smelter since v7. Systems' pick: M1 = **10 kinds**; director question via OL |
| Forge | **Forge** | kept (batch 3) | A real engine-shop word |
| Assembler | **Fitter** | PROPOSED | |
| Lab | **Test bench** | PROPOSED (batch 3) | 10 characters, fits |
| Wall | **Wall** | kept | |

## 3. The 3 side-1 raiders
| On screen | Status | Look | Note |
|---|---|---|---|
| **Siphon** | Locked | Tall hunch, lantern on a stalk, hose snout | Steals; 1.3 m |
| **Glowplug** | Locked | Flat arrow, plug-tip head, ember eyes `#B8452E` | Hunts; ~3 m long |
| **Knocker** | Locked | Block with a piston-hammer arm, danger-red slit `#FF3B2E` | Breaks walls; ~5 m; the director is building it from their own reference |
- **GAP 3 CLOSED (Systems 12-04):** the M1 target is **3 / 10 / 40, plus the Knocker's front plate** (of-sys-raider-size B), and ch5 is updated. The code is still 3 / 6 / 12 until the home bot runs. Was: the road map gives Glowplug **10 hp** and Knocker **40 hp, front plate**. World Book ch5 has Glowplug **6** and Knocker **12** (12-02 sys-fight-numbers-v1). One of them is out of date. GM will update ch5 once Systems confirms.

## 4. Engine parts the M1 player touches (grey box v07)
| On screen | Status | What you do | Note |
|---|---|---|---|
| **the Grand Engine** | Locked | The machine you run | |
| **tray** | Locked plain word | Feed ore by hand or by Turntable/Inserter | Lore: the Intake Basins (codex only) |
| **bar shelf** | Locked | Pick up bars (P2, 9×2) | Lore: the Offering Table (codex only) |
| **the Lectern** | Locked | Throw the lever: rev, shift, ship | "lever box" is only Art's file name |
| **Inspection Port** | Locked | The look-inside spot by the Lectern | The only "port" |
| **the Gasket** / **gate** | Locked | The wall 49 m out, one 25 m gate per face | Never "port" for the gate |
| **face** | Locked | The engine's quarter | "arm" is lore only; "side" is a direction |
| Engine states: cold / running / hot / near red / stalled | **GAP 4** (UI + GM) | Shown by light, colour and sound | Do these words appear on screen (tooltip or gauge band)? If yes, GM signs them. Proposed: **Cold · Running · Hot · Redline · Stalled** ("Redline" is an engine-gauge word) |

## 5. Gaps to decide (flagged, not fixed)
1. ~~Inserter vs Turntable in M1~~ **CLOSED 12-04: M1 keeps the Inserter; the Turntable comes after M1.** Was:
   - The road map's M1 list says "Inserter", but the director DECIDED the Turntable replaces it (12-04). The home rule is still "no Turntable A swap until the director says so at home".
   - **For M1, which mover ships: Inserter or Turntable?** Director, via the Lead.
2. **Smelter.**
   - The road map lists it as an M1 building (with a stage 0 in ArtSource), but Systems' 12-03 live list has no Smelter building; the engine smelts.
   - **Is it a player building in M1, and what does it do?** Systems/Lead. GM names it once its job is set.
3. **Raider hp** (§3). Systems.
4. **Engine state words** (§4). UI says whether they show; GM signs them.
5. **Batch 3 renames:** one director card with Stamp, Big stamp, Drag chain, Manifold, Parts bin, Fitter and Test bench. GM can redo the card on the 11 M1 buildings only, when the Lead wants it on the board.

## PARKED (road map, 12-04)
- New lore chapters, god lore and the reveal.
- Side-2+ lore, and region names beyond side 1.
- Everything on the Deadblock.
- The World Book stays as the reference and is kept up to date with locks.

## 6. Board card text: M1 building names (OL asked 12-04; the OL posts it)
- **Routing from the OL (12-04):**
  - Gap 1 is with the director; **M1 = Inserter** until they answer.
  - Gaps 2 and 3 are with Systems.
  - Gap 4 is held until the UI session resumes.

> **M1 building names: keep or rename?** Pick per row: **R** = rename, **K** = keep the current name. The rule: plain engine words, no Factorio copies.
> | # | Current | GM proposal | Why (lore · job · look) |
> |---|---|---|---|
> | 1 | Drill | **Stamp** | A steam stamp hammers the vein loose · mines ore · a steel frame with a falling hammer |
> | 2 | Big drill | **Big stamp** | The same, four hammers · mines faster · a wider frame |
> | 3 | Belt | **Drag chain** | The Ancients dragged coal to the gods in stone troughs; the Master's copy is steel · moves items · an open trough with a chain and scraper bars |
> | 4 | Splitter | **Manifold** | A manifold splits one flow to every cylinder · one line in, two out · a ribbed box with a sprocket gate |
> | 5 | Chest | **Parts bin** | Workshop storage · stores items · a bolted bin with a hinged lid and a yellow stencil (not "Crate": it would clash with the Service Crate) |
> | 6 | Assembler | **Fitter** | Fitters put engine parts together · makes parts · a frame with clamps, a press and a chuck |
> | 7 | Lab | **Test bench** | The Master learns the god's parts by running copies on a bench · research · a bench with a test engine and a needle dial |
> | 8 | Forge | keep **Forge** | Already an engine-shop word | |
> | 9 | Wall | keep **Wall** | Plain | |
> | 10 | ~~Smelter~~ | not in M1 | Systems: retired at v7 (the engine smelts); the 11-kind count goes to 10 on your one-line question | |
> | 11 | Inserter | **Turntable** (DECIDED 12-04) | Not on this card: you are already deciding when it replaces the Inserter in M1 | |
> - **Raiders** (Siphon, Glowplug, Knocker) and the **engine parts** (tray, bar shelf, the Lectern, Inspection Port, the Gasket, gate) are already locked, so nothing is open there.
> - Every name fits UI's 11-character limit; the longest is "Drag chain" and "Test bench" at 10.
