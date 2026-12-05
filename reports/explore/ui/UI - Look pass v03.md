# UI Designer: look pass v03, two looks from the world (6 Dec)
Brief: the director says the UI "doesn't feel like it belongs in the universe". The layout and the information stay as in v02 (accepted); this pass changes only the look.
Script: `tools/ui-mockups/look_v03.py`. These are scripted mockups; no Codex was used.

**Start here:** `UI - Look v03 comparison sheet.png`
- Rows: v02, D1 and D2.
- Columns: lever, wall, stall, map and compass.
- Below them: the top centre at 1:1, at 1080p.

**Full frames:** `UI - Look v03 D1 Instruments <1 lever | 2 wall | 3 stall | 4 map | 5 compass>.png`, and the same five for `D2 Carved`.

## What both looks share (the rules from the brief)
- **Light has meaning:**
  - amber lamp = alive and running;
  - dark glass = dead or stalled;
  - deep red = danger only (shift steps 5-8, the hold under 10 s, the knock line on strain);
  - cold white is kept for the Hands and is not used on the push HUD.
- **No flat yellow fills.** Hazard yellow appears only on the Master's own things: the player arrow on the compass, and a coat-stripe chip on BODY.
- **Lettering** is Big Shoulders Display (the non-stencil cut, OFL, already in /fonts). It is drawn stamped into the metal (D1) or cut into the picture (D2). The stencil spray look is gone.
- **Map:** Home is drawn as the Engine's amber lamp, not a yellow square. The map itself is still the cold survey sheet (v02 style C).
- **Key prompts:** the plain boxed keys are replaced by stamped brass tags (D1) or carved brackets (D2).

## D1 "Instruments" (my pick)
Every readout is a gauge from the lever-box family, set on forged steel plates. The plates have chamfered corners, a hammered surface, worn bright edges, domed rivets and a little rust bleed; no noise texture.
- **TURNOVER:** a sight-glass tube with brass end caps. It fills with amber, has a meniscus line, and has an engraved mark for each minute. The time left shows on a drum counter.
- **RATE:** a half-dial with the 100 cut deep and engraved, plus a drum counter (104).
- **SHIFT:** 8 lamps.
  - Steps 1-4 light amber and steps 5-8 light deep red.
  - Unlit lamps show their tint, so you can see where the red begins.
  - A cut line separates the safe lamps from the deep ones.
  - The multiplier shows on a drum (x 1.4).
- **STRAIN:** a small upright sight-glass with a red knock line at 30.
- **HOLD:** a clock-spring dial.
  - The wound sector is lit glass: amber, then red under 10 s.
  - The dial has 10 engraved ticks.
  - The time shows on a drum counter (0:50).
- **Stall:** every lamp on the HUD goes dark, the tube dims and the needle drops. The STALL plate holds 10 dark lamps, and one amber lamp comes back for each beat you land.
- **Hotbar / BODY / ROUNDS:**
  - The slots are recessed windows in a forged strip.
  - The selected slot is marked by a small amber lamp, not a yellow frame.
  - BODY is a small sight-glass tube.
  - ROUNDS shows a drum counter and 10 little lamps.

## D2 "Carved"
Almost no plates. Thin engraved bone lines are laid straight on the picture, glyphs replace words, lamps show state, and less is on screen.
- **TURNOVER:** a carved line with a notch for each minute. The filled part is lit amber, with a lamp at its head.
- **SHIFT:** 8 small bezel-less lamps.
- **RATE:** a short carved scale with a deep notch at 100.
- **STRAIN:** a short scale ending in a red notch.
- RATE and STRAIN show only at the lever; on the wall they are hidden.
- **HOLD:** a rosette of 20 carved notches round the lever glyph. The notches that are lit are the time left (amber, then red).
- **Stall:** a crank glyph and 10 lamps. The scar is a glyph of the 4 faces with a cut across the west face, plus "-5%". This picks up the GM's rule that each scar shows on the face like a new carving.
- **At rest (no push):** nothing shows at the top. Things appear only when they change.

## Pick: D1 Instruments, with one thing taken from D2
- **Why D1:**
  - It is the look the brief asked for: made by whoever made the lever box. On the lever moment the HUD and the box now read as one family.
  - It reads best from the wall. The lamp row and the hold dial carry state by light alone, even in a thumbnail.
  - Chunky and readable is the right PS2 feel.
- **Why not D2:**
  - It is the most lonely and on-tone, and the rosette hold is lovely.
  - But thin bone lines need dark ground. On bright snow or whiteout (storyboard P5) they will thin out or vanish.
  - It is also harder to teach in the first hour.
- **What to take from D2:** when a gauge isn't changing, D1 should dim it to dark glass, so the screen is quieter at rest. Also keep D2's 4-face scar glyph in D1's scar tag.

## Where I differ from the Lead's read
- I agree with all four points.
- One scope flag: the hotbar, BODY, ROUNDS and the held-item line were restyled here to show the whole screen in one look. They belong to the C4 locks (D1 cast plate, H2 worn steel, hotbar A). If the director picks a look, it should be a decision for the whole HUD, not only the push.

## Codex
Not needed for this decision. A painted pass of D1 would take about 4 runs: the forged plate kit, the dial and drum set, the lamp set (amber, red, cold, dead), and the sight-glass set.
