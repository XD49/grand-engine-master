# UI Designer: handover

Updated 2026-12-02 (first session).

## Doing
First job (UI audit + HUD v1) is **done as a draft** and sent to the Lead with a draft board card. Waiting on the director's answer.

## Done
- `reports/UI Designer - UI audit and HUD v1.md`: audit of every on-screen element (build, burn, fight, debug), HUD v1 for build / burn at the Pulpit / fight, the Blow-by warning, text hierarchy v1, moments list v1, open questions, draft card.
- Pictures in `reports/board/img/`: `UI Designer - UI audit today.png`, `- HUD v1 build mode.png`, `- HUD v1 burn at the Pulpit.png`, `- HUD v1 fight mode.png`, `- Blow-by warning beats.png`, `- Text hierarchy v1.png`, `- Moments list v1.png`, `- HUD v1 layout options.png`.
- Mockup sources: `tools/ui-mockups/` (Python writes HTML, headless Edge renders the PNG; `python build.py` etc. from that folder; outputs go straight to `reports/board/img/`). `scene.py` = iso scene, `mock.py` = shared HUD pieces + render, `hud.css` = levels and palette.

## Waiting on
- Director: the card (A four corners recommended).
- GM: *ratio* / *rhythm* / the burn "cards" word / "Take up arms".
- Systems: ammo or not; Blow-by beat timings; which moments exist in M1.
- Art: style check (palette use, stand-in font Bahnschrift), FULL stamp and frost ring as world decals.
- Lead: add the UI Designer's tasks to `Studio - Work list.md` (audit + HUD v1; next: research write-up, icons, engine instruments).

## Next (in order, after the card)
1. Short Coder spec for HUD v1 once locked (layout, states, sizes, which fields it reads; the F12 debug flag first, it's cheap and cuts most clutter).
2. Research write-up (job item 1): Factorio, Helldivers, PS2 HUDs, copy / change / drop.
3. Engine instruments on the Pulpit (rev dial face, shift lights) with Art.
4. Icon set for hotbar items.
5. Clickable mockup (artifact) if the director wants to try the HUD on the phone.

## Lead update (2026-12-02)
- Card **ui-hud-v1** is on the board with all 8 pictures, option A recommended. The Lead commits my files + tools/ui-mockups/ and adds my tasks to the Work list.
- GM, Systems and Art reply to me directly on the routed questions.
- New locked facts for HUD v2: the Gasket has **one wide 24 m port per face**; the Blow-by looks like a **rolling dark bank (A)**, so v2's edge haze should go darker than the warm grey in v1; the tray layout is being redrawn **symmetric (Y2, stairs from both sides)**, so v2's tray rows become 2 intake + 3 output.
- **Wait for the director's answer before HUD v2.**
- GM words answered (Lexicon 21a6283): ratio ✓, rhythm ✓ (RHYTHM BROKEN), cards → **loads**, score → **bars**, no live Surge odds meter, fight prompt **"H  To arms"**. Use these in v2 and the Coder spec.
- Systems answered (`reports/Systems - Answers for the UI Designer (ammo, Blow-by beats, M1 moments).md`): **no ammo in M1** (drop the ammo number; bottom right = Power Stroke only); Blow-by beats **far 30 s (20 s from tier 2), near 10 s**; M1 moments: **drop** Deep Surge and "a side opens"; **add** hand twin/surge, "Quiet again", "building destroyed" (read that file for their sizes before v2).
- Art style check **passed** (`reports/Art - HUD v1 style check.md`). Fixes for v2:
  1. dial + hotbar slot fills lift from #2D2F35 to haze #3A3F46 or steel_lo #4C4F57;
  2. enemy markers get spikes, not diamonds (no ammo in M1, so Power Stroke charges become short bars, not diamonds);
  3. burn shift lights become a 1-3-4-2 firing-order dot row;
  4. no red numbered discs: annotation badges move to a non-danger colour (red = danger only);
  5. drop the FULL tag and blue ellipse from the HUD layer: they are Art's world decals now (`ArtSource/UI/Decals/DECAL_full_stamp_v01.png` 2×1 m, `DECAL_frost_ring_v01.png` 3×3 m; card `reports/board/img/Art - World decals FULL stamp and frost ring.png`). Show them as decals in the v2 scene.
- Fonts (Art's pick, OFL): **Barlow Condensed** (text + numbers), **Big Shoulders Display Black** (L0 words). Not downloaded; ask the Lead/director before downloading. Bahnschrift stays the stand-in in mockups until then.
- All routed answers are in. Nothing open but the director's card.
- Plan for v2 (only after the director answers ui-hud-v1): fold in all of the above + the Lead's locked facts, re-render with tools/ui-mockups/.

## HUD v1 locked: final A (2026-12-02)
- The director locked **A (four corners)** with one change: "please make the hot bar as close to the bottom as possible."
- Done (not committed; the Lead commits):
  - `reports/UI Designer - HUD v1 build spec (for the Coder).md`: the build spec. It covers the px boxes at 1080p (× s), what each element reads, the show rules, the code moves, the order of work, and the Work list #41 wave-text fix.
  - `reports/board/img/UI Designer - HUD v1 final A build mode.png`: the picture, made by the script `tools/ui-mockups/final.py`, which reads Art's decals straight from `ArtSource/UI/Decals/`.
- **The bottom stack at 1080p:**
  - Hotbar slots at y 1004–1072, which leaves an **8 px margin** at the bottom (never go below 6 px).
  - Item name at y 970–992.
  - **Prompt band at y 918–958**, fixed in every mode. "H  To arms" uses this band.
  - Carry and the craft queue have their bottoms at 1072.
- **The #41 fix:**
  - No breach banner.
  - The objective line says "Get to / Hold the east seal" with one seal bar.
  - The moment word is "SEAL CRACKS".
  - The prompt is "Hold E  Pry open the east seal" (the GM's change: "pry bar" is a locked name).
  - Wave text appears only in debug.
  - The GM confirmed these words. The spec was committed as b344981; the "Pry open" line changed after that commit.
- **Next:** the research write-up, the engine instruments on the Pulpit, the hotbar icon set, and the burn and fight final pictures if the Lead asks for them.

## Chained shifts (2026-12-02)
- Background: the director locked no pause after a shift, so shifts chain about once a second. The ui-hud-v1-final card is still with the director, and the Coder builds only after it's confirmed.
- Done, not committed: `reports/UI Designer - Chained shifts feedback.md`, `reports/board/img/UI Designer - Chained shifts feedback.png`, `tools/ui-mockups/chain.py`.
- The rules: each shift's feedback is 0.45 s at most, the newest shift wins, and nothing covers the needle. The shift log becomes the 1-3-4-2 dot row. Shake is 0.08 on a perfect only, capped at 0.15 per second.

## HUD research (2026-12-02)
- The director confirmed ui-hud-v1-final. The Coder builds HUD v1 with the chained-shift rules.
- Done, not committed: `reports/UI Designer - HUD research (Factorio, Helldivers, PS2).md`, `reports/board/img/UI Designer - HUD research sheet.png`, `tools/ui-mockups/research.py`.
- Proposals from the research:
  1. A faded icon in empty hotbar slots.
  2. Hold Alt for world labels on trays and buildings.
  3. Building state icons: inserter idle, drill buffer full (these are Art decals).
  4. Carry auto-hides.
  5. A Q-held mini rev dial in fights.
  6. Later: an alert row and a minimap.
- Next (unless the Lead says otherwise): the engine instruments on the Pulpit, then the hotbar icon set.

## Notes
- Locked rules that shape the UI: no wave text (sys-first-raid), hide casino words, Blow-by is sound and sight only (GM), the lever/Pulpit above the centre output, trays (2 intake + 1 output or 5).
- Today's breach banner shows "wave 1/3": flagged in the audit as breaking the no-wave-text rule.

## Pulpit instruments, icon set, two proposal pictures (2026-12-02)
- F works only on the Stroke Pulpit (director-locked), so the engine instruments live on the lever box there.
- Done, not committed:
  - `reports/UI Designer - Pulpit instruments.md` + `reports/board/img/UI Designer - Pulpit instruments.png` + `tools/ui-mockups/pulpit.py`. One dial face, three sizes: lever box ~0.6 m (Art), burn HUD 560 px, fight mini dial 150 px while Q is held (proposal 5).
  - `reports/UI Designer - Hotbar icon set v1.md` + png + `tools/ui-mockups/icons.py`. 13 BKind icons in 7 families; ran-out slots (proposal 1); 5 building state icons for Art (proposal 3).
  - `reports/UI Designer - Proposals Alt labels and carry auto-hide.md` + `reports/board/img/UI Designer - Proposal Alt labels.png` (`altlabels.py`) + `reports/board/img/UI Designer - Proposal Carry auto-hide.png` (`carry.py`). Both need the director; the Lead puts them on a card.
- Open, routed via the Lead: Art models the lever box (the moving shift window needs a ring mesh or shader) and draws the state icons; the GM names the Ancient plates.
- Proposal 6 (alert row, minimap) is parked until the big map.
- Next: whatever the Lead sends; burn and fight final pictures if asked.

## Alt labels + carry auto-hide locked (2026-12-02)
- The director said yes to both (ui-alt-labels A: hold, not toggle; ui-carry-autohide A). Section 8 was added to the HUD v1 build spec for the Coder; corner 5 now points to 8B. Not committed.
- The GM plate names are folded into the Pulpit spec (glyphs on world plates, lore names in the codex). The spec does not depend on where the Pulpit sits (tray redo).
- Art state icons v01: OK for HUD v1 (notes: a 32 px minimum on screen; NoInput #343A44 nit for v02). Art lever box v01: OK (notes: draw the red zone from e.RedStart in the ring shader; where the 4 glyph plates go). Deck D-in: two placement clashes sent to the Lead for the LD (the box blocks the Inspection Port; the face points inward). Waiting for the LD's placement to check again.
- Deck D-in: the LD placed the box at the deck's back, face out (v06b). Both clashes are solved; UI OK sent.
- Too cold to build: Coder spec written (cursor label in cold blue, two GM-checked lines, a nudge on a refused click, a one-time hint before the first fire). Not committed.
- Team rule 9 (director, 2026-12-02): no cross-department talk or reviews unless the director asks or it's a big gameplay design (like the engine). Report to the Lead only; don't message the GM, LD, Art or Coder directly.

## Restart: spec check + hotbar icons M1 card (2026-12-02, late)
- HUD v1 spec checked against the newer locks. Added **section 9**: the burn instrument is RevGauge (Lab look kept, Lab shift lights on screen, 1-3-4-2 on the lever box only); the hotbar hides only during the rev lock; the bars row = the shelf count with no cap and no FULL; short shelf prompt; carry shows at the shelf; Rack + Combo arm out of the M1 hotbar.
- Card picture `reports/board/img/UI Designer - Hotbar icons M1 card.png` (`tools/ui-mockups/icons2.py`): 11 icons; slot finish A flat (recommended) vs B bolted plates. Section 4 was added to the icon set md.
- Nothing is committed. Next: whatever the Lead sends.
