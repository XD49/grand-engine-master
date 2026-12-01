# UI Designer: engine instruments on the Stroke Pulpit

UI Designer, 2026-12-02.
- **What changed:** the director locked that **F works only on the Pulpit, at the lever** (`Studio - Locked.md`, C3). The instruments therefore live on the lever box.
- **Picture:** `reports/board/img/UI Designer - Pulpit instruments.png`.
- **Script:** `tools/ui-mockups/pulpit.py`.
- **Proposal 5** (a mini rev dial by the crosshair in fights) is folded in here as section 3.

## 1. One face, three sizes
The rev instrument is drawn the same way everywhere, so the player learns it once.

| Where | Size | Who makes it | Moving parts |
|---|---|---|---|
| **Lever box** on the Pulpit (world) | dial about 0.6 m across (Art's call) | Art models; Coder wires | needle, shift window, lamps, drums |
| **Burn HUD** (after the F glide) | dial 560 px wide at 1080p | Coder (`HudBurn`) | everything, with the chained-shift timing |
| **Mini dial**, fight mode, while Q is held | 150 px wide | Coder (`HudFight`) | needle, window, firing row |

- The lever box is the "real" instrument, and the burn HUD is its close-up.
- When F glides the camera in, the HUD instrument fades in over the world box in the same layout. The player sees the box *become* the HUD, rather than two different gauges.
- This follows the PS2-era diegetic pattern in my HUD research.

## 2. The lever box: what each part reads

| # | Part | Reads | World build note (for Art and the Coder) |
|---|---|---|---|
| 1 | **Shift lamps** (7: 3 green, 2 amber, 2 red) | live revs; blink in the shift window | emissive dots. They always follow the live revs and never hold after a shift (no-pause lock) |
| 2 | **Firing-order row** (4 lamps marked 1-3-4-2) | one lamp per shift in its grade colour; empties after the 4th lamp or on a miss | emissive dots. This is the Style Guide's core symbol (Art fix 3) |
| 3 | **Rev dial** | brass needle; orange window; gold perfect core; red melt zone | **The shift window moves every push**, so it can't be a painted face. It needs a ring mesh or a shader with window start, window end and perfect width as inputs. Only the red zone and the ticks are painted |
| 4 | **Ratio drum** (left) | ratio, e.g. "2.75", rolling up over 0.25 s each push | a number texture on wheels, or a scrolling UV. Rolling wheels are period-right and read as "ratio" without a word |
| 5 | **Bars-if-shipped drum** (right) | bars you get if you ship now | same as 4 |
| 6 | **Fuel sight glass** (left edge) | fuel left, 12 marks draining down | a vertical glass tube and an emissive fill. "Dry in 6 s" stays on the HUD only |
| 7 | **The lever** | hold F pulls it down to ship; the HUD shows a brass ring filling while you hold | the lever pivot. Art already has lever boxes on the relic (`relic-build-state`) |

- **Plates (GM, Lexicon "Ancient plates on the Pulpit lever box"):**
  - The Ancients wrote in timing marks, so each world plate carries a **glyph, not words**.
  - The Ancient name is a lore name, used only in the codex and tooltips.
  - The HUD keeps the plain words (RATIO, BARS IF SHIPPED, FUEL) in the 15 px caps style.
  - If the world box needs readable words, stamp the plain HUD words on bolted steel plates (the Master's own labels).

  | Part | Lore name | Plate glyph |
  |---|---|---|
  | the box | the Lectern | the plus |
  | 1 shift lamps | the Watch-lamps | a rising dot row |
  | 2 firing-order row | the Verse | the 1-3-4-2 dots |
  | 3 rev dial | the Turn-Eye | a tick ring |
  | 4 ratio drum | the Reckoner | two meshing circles |
  | 5 bars-if-shipped drum | the Offering Tally | the plus in a ring |
  | 6 fuel glass | the Thirst Glass | the open-valve mark |
  | 7 lever | the Throw | the four-stroke glyph, power panel filled |
- **Readability at the F camera:** the camera ends behind and above the platform, looking over the lever into the bay (GM, Lever position).
  - The box face tilts about 45° toward that camera.
  - Nothing tall stands between the camera and the box (Coder objective 5).
  - Even so, the HUD close-up is what the player reads in a burn. The world box only has to be recognisable from the iso camera and in the cut-away.
- **Art fix 1 applies:** the dial's inner disc is haze #3A3F46, not near-black.
- **The spec does not depend on where the Pulpit sits.** The director's intake tray redo may move the Pulpit. Only these things are fixed, all relative to the box itself:
  - the parts and their order on the face;
  - the face tilts toward wherever the F camera ends;
  - nothing tall stands between that camera and the box.
  - The HUD close-up is screen space, so it never moves with the box.
  - If the box moves, Art and the Coder only re-aim the tilt. The fade from box to HUD keeps working, because it starts from wherever the box is on screen.

## 3. Fight mode: the mini dial (proposal 5)

| Position and size (1080p) | Show / hide | Contents |
|---|---|---|
| Right of and below the crosshair: the dial's top-left at (crosshair + 48, crosshair + 34); 150 × 90 | **Q pressed:** it fades in over 0.1 s. **E released and the shift graded:** the grade tag shows for 0.45 s, then the dial fades over 0.2 s. **Q let go without a shift:** it fades over 0.2 s | the needle, the window, the perfect core, the red zone, and the firing row above it at 12 px. No numbers, no ratio |

- It never covers the crosshair, and it sits inside the 25% to 75% band where the player already looks.
- **A MISS keeps the big kick and the red burst** (Systems' condition). In fight mode the fight shake cap of 0.25 still applies.
- **The Power Stroke bars stay bottom right**, as in HUD v1. The bar being charged fills left to right.

## 4. For the Coder: what to read
- Revs and window: `e.Heat`, `e.WinHalf`, `EngineTree.PerfectFrac`, the red start (as `HudBurn` draws today).
- Shifts: `e.shifts`, `e.LastShift`, `e.ShiftPop`.
- Ratio: `e.Multiplier`.
- Fuel: the burn's fuel count, as today's fuel strip.
- Ship hold: `en.ShipHold`.
- Fight: `StrikeCall.Stored`, `StrikeCall.Cap`, `StrikeCall.Charge`.

These are the same fields `HudBurn` already uses. The world box needs the same values pushed to its lamp, drum and ring materials.

## 5. Open, for the Lead to route
- **Art:** model the lever box to this layout at stage 0, including the ring mesh or shader for the moving window. Art's call on the size, as long as the order stays the same.
- **GM:** done. The plate glyphs and lore names are in section 2.

## Deck D-in check (2026-12-02)
The director picked deck D-in: the deck moves into the engine face, with the bronze Inspection Port grate at x ±1.2, and the lever moves to (0, o −0.75).
- **Still works:**
  - the face layout;
  - the burn HUD and the mini dial (both screen space);
  - the fade from the box to the HUD.
- **Clash 1:** at x 0 the 1.3 m box stands on the grate and blocks the iso view through it to the Casting Wheel's gate.
- **Clash 2:** with the F eye at o −1.15 (on the engine side of the lever), the face points inward, so iso sees the box's back.
- **Asked via the Lead:**
  - the LD places the box and lever out of the grate's view line, with the low edge pointing at the F eye, and shows one iso and one F-eye picture;
  - optional: lamps on the back for iso.
- **Solved (LD v06b, `reports/board/img/Level Designer - Lever box placement v01.png`):**
  - The box moves to the deck's back with its face out (south). `LeverBox_root` is at a 0, o −1.45, z 3.9, turned 180°. The lever boss is at a +0.74, o −1.55, z 4.06. The player stands at o −0.4.
  - The grate stays open from both south-facing camera turns.
  - Iso and the F eye both see the dial, and the lever is on the player's right as in the layout.
  - UI OK. No lamps are needed on the back.
