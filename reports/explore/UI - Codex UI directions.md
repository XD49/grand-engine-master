# UI: art direction, Codex try (explore, PROPOSED)
**UI Designer**, 2026-12-03. This answers the director's REVISE on `of-ui-ps2-screens`: *"The art direction of the UI still doesnt work. Can you try codex too ?"* Nothing here is locked.

**Pictures:**
- `reports/board/img/UI Designer - Codex UI directions card v01.png` shows all three looks on three screens, with today's H2 worn on the top row.
- `reports/board/img/UI Designer - Codex UI gauges close-up v01.png` shows the gauge corner in each look.
- Each frame is also saved at 1080p: `UI Designer - Codex UI <cast|tag|glass> <hud|log|build> v01.png`.

**Card:** `of-ui-codex-directions` in `reports/board/ui-office.json`.

## How it was made
- **Codex base:** Codex image_gen repainted our own mockups of the in-game HUD, the Log raider entry and the Build menu.
  - It kept the layout and the words.
  - It got one style line per look.
  - The prompt barred hazard stripes, thin gold filigree and hexagon frames, and allowed red only on a redline arc.
- **UI pass:** each image went on the 960 × 540 grid shown ×2 (P2), with 32 colours per frame (HUD and scene together), no dither and danger red held.
- **Logged:** all prompts as sent are in `reports/UI Designer - source log.md`. Raw output is in `_codex/` (not tracked).

## The three looks
| | **D1 Cast plate (pick)** | D2 Field tags | D3 Gauge glass |
|---|---|---|---|
| Material | soot-black cast iron, brass rivets and inlays, bone letters | blue-grey sheet steel, rust strips, wire tags, chalk tallies | smoked black glass, thin steel bezels |
| Read in a fight | clear, heavy plates | busy at the edges | clearest, but plain |
| Engine feel | the furnace doors of the engine itself | a mechanic's workshop | an instrument panel |
| PS2 feel | strong | strong | weaker |
| Risk | heavy if the plates grow | tags could read as loot | generic |

**Pick: D1 Cast plate.** It carries the engine into the UI (iron, brass, heat), it stays chunky at the 2 × 2 pixel size, and the gauge reads as an engine dial with a redline.
- D3's needle could be borrowed for the RevGauge only if the director wants a mix.

## Rules checked
- **Red:** the redline arc is the only danger sign, as GM suggested.
  - In the game it shows only while a re-ignite could overheat (heat carry-over note). Codex drew it as always on.
  - D1's log frame has one red corner, which is decoration. It goes in the clean-up.
- **Stripes:** the prompt barred hazard stripes, so none of the three looks uses them. Since then the director has lifted the ban (relayed by the Office Lead, 2026-12-03), so black-and-yellow stripes may be used after a pick.
- **No Frostpunk look:** that rule still holds. The prompt barred ornate thin gold filigree and hexagon frames.
- **Words:** Codex copied our words. After a pick, every word is set again in our OFL fonts on the pixel grid, because Codex letters are not final.
- **Earlier decisions:**
  - the screen stays sharp, and only the pixel grid is PS2;
  - the blocked-build ghost stays dim grey with a hatch;
  - the tell stays on the creature (Helldivers-style), with no flare.
  - None of these changed.

## After a pick
1. Set the real text and clean up the picked look in `wbps2.py` / `wbscreens.py`, so it is drawn rather than painted, and can be built in Unity.
2. One more Codex job (≤ 10 images) for the world map and the off-screen markers in the picked look. The marker pick (M1/M2/M3) still stands.
3. Update the HUD card (`of-ui-hud-hand`) to the picked look.

## Open
1. D1, D2, D3, or a mix (pick D1).
