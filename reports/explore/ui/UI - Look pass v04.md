# UI Designer: look pass v04, D1 Instruments as a painted kit (6 Dec)
**Brief.** The director liked the D1 concept but sent the card back. His words: "it looks like web flash game UI. Looks cheap... more realistic... like diablo... Real art. Real matterial. Real ornament."

**The Lead's read, which I followed:**
- Keep the D1 layout and instruments.
- Replace the flat vector drawing with painted, physical pieces.
- Ornament comes from our own culture; Diablo is only the quality bar.

## Pictures (in this folder)
- `UI - Look v04 comparison sheet.png`:
  - v03 D1 next to v04, on the same 5 moments (lever, wall, stall, map, compass);
  - plus the top centre at 1:1, at 1080p.
- `UI - Look v04 D1 painted 1 lever / 2 wall / 3 stall / 4 map / 5 compass.png`: full 1080p frames.
- `UI - Look v04 ornament close-up.png`: at 2x, the push panel, the hold dial and a corner of the map frame.
- `UI - Look v04 snow check.png`: the wall moment, hold at 0:07, on a bright snow field, v03 next to v04.
- All are labelled **"Codex base (painted kit)"**. They had no 16-colour PS2 pass, on purpose: that pass would bring back the flat, cheap look the director rejected. Art may want to grade the palette later.

## How it was made (4 Codex runs, as costed)
1. `tools/ui-mockups/look_v04_kit.py` draws four 1536x1024 input sheets of the D1 pieces. The pieces are in their dead state: no text, no digits, no needles, unlit lamps.
2. Codex paints each sheet over (`codex exec -i`, about 85-150 s each):
   - **A:** the push panel, the hold dial, the stall plate;
   - **B:** the light kit: lit lamps (amber, red, cold white), dead lamps, molten-amber sight-glasses, lit hold rings;
   - **C:** the hotbar strip, a blank plate, bronze key tags, BODY, ROUNDS, a toast plate, the pins plate;
   - **D:** the map frame and the compass strip.
3. `tools/ui-mockups/look_v04.py` cuts the painted pieces apart by the same boxes. Codex kept registration to within a couple of pixels. The script then adds only the live parts on top: the lit lamps from kit B, the liquid level, the needle, the drum digits, the stamped labels and the icons. The game can be built the same way: dead plate + light sprites + text.
4. Raw outputs and prompts are in `_codex/` (`ui_v04_*.png`, `prompt_ui_v04_*.txt`), which is not tracked.
   - The prompts asked for: forged steel with hammer marks, worn edges and rust bleed; dull aged bronze, never shiny gold; real glass.
   - The only ornament allowed was the Ancients' marks: four-bore rows, plus marks and timing ticks.
   - They banned gothic shapes, skulls, faces, filigree, gears and text.

## Checks
- **From the wall (1:1 crop):** the lamp row, the hold ring and the drums read as well as in v03. The lit glass and molten liquid read better, because the light now comes from inside real glass.
- **On bright snow:** both versions hold, because the dark forged plates carry everything. In v04, the red hold ring and the amber lamps stand out more against the steel.
- **Hazard stripe:** gone. BODY now uses a solid #F2B226 chip, following the GM's no-stripe motif note. Red is still used for danger only.

## Honest read and next step
- **Better:** the material is clearly better. It is real steel, glass and bronze, with depth and wear.
- **Not there yet:** the ornament is thin. The Ancients' marks are small engravings, and the silhouettes are still rectangles with chamfered corners. That is most of what still separates it from the "real ornament" bar.
- **What v05 would do, if wanted:** give the panels a shaped cast housing instead of a flat plate:
  - round bosses round the lamps;
  - the hold dial set in a cast four-bore boss under the panel;
  - a redline-arc crest over the RATE dial;
  - the timing-mark band as a raised cast rim.
- **Cost of v05:** 2 Codex runs, a free design pass of the top panel and then a kit pass. Everything else stays.

## Revving, at the lever (director's note: "reving UI need to be iconic. The gauge is the center point and fit with the camera angle.")
Script: `tools/ui-mockups/look_v04_rev.py` (no Codex run; it reuses the v04 kit). Pictures: `UI - Look v04 revving hero sheet.png` (A beside B, each with a 1:1 gauge crop), `UI - Look v04 revving A on the box.png`, `UI - Look v04 revving B push-in.png`, and a new last row on `UI - Look v04 comparison sheet.png`.
- **One dial, not two:** the lever box's own dial IS the hero gauge. While you rev, the live state is drawn on the box face, warped into the lever camera's perspective (fitted to the box's 4 rivets), so it sits on the metal at the camera angle.
- **On the face:** the rev dial with a big needle and a redline arc that lights red only past 78% (danger); a timing-mark band round the rim with one arrow at the redline; 8 shift lamps in an arc over the dial (1-4 amber, 5-8 red); the hold ring as the hub boss the needle turns on; the Turnover sight-glass upright on the left; drum counters for time to go (left) and the step multiplier (right).
- **The rest steps back:** the top plate shrinks to a slim RATE strip ("104 %", "4:08 to go"); the hold dial and the shift row leave the top centre (they are on the box now). Verbs and hotbar stay at the bottom and cover nothing of the dial.
- **A (pick): locked B framing, no camera change.** The dial is about 520 px wide at 1080p, the biggest thing on screen, and readable at 1:1.
- **B (option, not applied): push the lever camera in ~1.3x on the dial.** Bigger and more iconic, but less of the engine around it. The director decides; the locked layout is unchanged.
- **Owners:** the face paint here is a UI mock. The box model and its material belong to Art; in the game the Coder would render this face as a UI texture on the box (screen-space fallback if the camera moves).
