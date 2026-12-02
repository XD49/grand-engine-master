# UI: PS2 pixel screens in the H2 worn-steel hand (explore, PROPOSED)
**UI Designer**, 2026-12-03. Tonight's sprint from the Office Lead. Nothing here is locked.
- Grid: 960 × 540 shown ×2, as the HUD card's P2.
- Same 16-colour palette, dithered wear, 1-px hard shadows and ≥2-px lines.
- Fonts: our OFL TTFs (no pixel cut yet). No downloads.
- Made by `tools/ui-mockups/wbscreens.py`, which reuses `wbps2.py`.

| # | Screen | Picture (1080p, ×2) |
|---|---|---|
| 1 | Log: raider entry, the Knocker (design A, giant hammer arm) | `reports/board/img/UI Designer - PS2 screens - Log raider entry 1080p.png` |
| 2 | World map | `… - World map 1080p.png` |
| 3 | Off-screen markers by raider type | `… - Off-screen markers 1080p.png` |
| 4 | Build menu | `… - Build menu 1080p.png` |

Card picture (all 4): `reports/board/img/UI Designer - PS2 screens card.png`. Card: `of-ui-ps2-screens` in `reports/board/ui-office.json`.

## 1. Log, raider entry
- **Tabs:** RAIDERS / PLACES / THE ENGINE / GLYPHS, in stencil.
- **Raider list:** each raider has its Art silhouette (hunch / arrow / block). Raiders you haven't seen show "? ? ?" with a grey shape (the Seizer here).
- **Portrait:** Art's design 3 codex art (the director's design A), kept in its own pixel colours, with the Master beside it for size.
- **Text:**
  - the name in Big Shoulders Display;
  - four plain rows (WANTS / TELL / BREAKS / COMES) taken from ch 5;
  - then the lore line.
  
  No hit points or numbers. The tell row matches the Helldivers study: the warning is on the creature and in sound.
- **PROPOSED name:** "The Master's Log". The GM owns the name; the codex heading "the Blow-by" stays for raid lore.

## 2. World map
- **Ground:** dithered bands for Home → Outskirts → Wilds → Deep. Places not seen yet are fog-dithered.
- **The engine:** a brass square, with the court outline and the corner towers.
- **The frost line (= the build line):** cold-white 2-px dashes on the opened south fan only (Locked heat rule). The world shows the frost too.
- **Nests:**
  - a rust camp mark with the locked red star while it's active;
  - a warm crater mark once cleared (the Warm Crater).
- **Places seen:** hollow squares.
- **The Master:** a yellow arrow. The Master's yellow is only ever on the Master.
- **Region names:** on the big map only, in stencil (PROPOSED; ch 4 said "not in M1, a card later", and this is that card's first look). They're never on the HUD.
- **Engine time:** the legend repeats it ("2:10 until cold"), so leaving to explore doesn't hide it.

## 3. Off-screen markers by type
**Checked against the lock:** HUD v1 §4 says "spiked: a 4-point star in danger red (Art fix 2)" over raiders or at the screen edge. It doesn't lock the size. All three options keep the shape and the colour.
- **M1, as locked:** one star for every raider.
- **M2, size ladder (pick):** the same star, sized by the creature, following the decided size ladder (Siphon < Glowplug < Knocker < Seizer). There's still one shape and one colour, and "bigger star = bigger trouble" reads at the screen edge with no new thing to learn.
- **M3, star + type mark:** a small bone silhouette next to the star. It's the clearest, but it adds a second mark at the edge and bone beside red in a fight.

## 4. Build menu
- **Panel:** a worn-steel plate over the dimmed world.
- **Categories:** MOVE / MAKE / DIG / STORE / GUARD (PROPOSED engine-plain words).
- **Tiles:** the 11 locked M1 icons (from the exported hotbar PNGs, snapped to the palette).
- **The selected building:**
  - a name and one plain line;
  - COST / SIZE / HEAT ("needs heat to place");
  - what you carry.
- **Key hints:** "1-9 Put on the hotbar".
- **The hotbar stays visible below** (Locked A flat steel).
- **The numbers in the mockup are placeholders.** The Smelter's 8 ore is not a Systems value.

## Open
1. Keep this direction for all four, or say which to change.
2. Markers: M2 (pick), M1 (as locked), or M3.
3. Names for the GM: the codex name ("The Master's Log"?) and the build category words.
