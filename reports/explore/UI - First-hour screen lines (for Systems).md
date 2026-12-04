# UI: first-hour screen lines (for Systems' first-hour script)
**UI Designer**, 2026-12-03. Sent to Systems at their request, with the Office Lead copied.

**Status words used below:**
- **built** = in the build today.
- **spec'd** = in `reports/UI Designer - HUD v1 build spec (for the Coder).md`. It is locked, or decided where marked, but waiting on the Coder's HUD v1 build.
- **draft** = PROPOSED, waiting on a card.

I don't have the build in front of me (office). Anything marked spec'd may already be partly built; the Coder knows.

## (a) First-sight hints (U2) and "can't build here" (U1)
- **U2 first-sight hints (Glowplug and others):** **none in M1.** Hints wait for the first playtest (spec §10A, last line). Attack tells live on the creature and in sound. The marker flare is dropped. So the script should have **no first-sight hint lines.**
- **U1, the "can't build here" ghost:** spec'd, locked (director, of-ui-wb-hud-items).
  - **Trigger:** a building ghost past the frost line (= the build line).
  - The ghost is dim steel grey with hatching. It is never red and never blue.
  - Walls on the Gasket footing are always buildable and keep the normal ghost.
- **U1 words:** draft. **"Too cold to build"** in bone, at the cursor label, in place of the red "blocked" for a frost block (§10A).
  - Other `b.Status` errors keep today's rule: red, 1.5 s, at the cursor.

## (b) Tutorial and hint text changed from tutorial.csv / hints.csv
| Line | Where | Trigger | Status |
|---|---|---|---|
| Step 7: **"Feed it again. Keep the needle out of the red."** (replaces "Feed it again before it cools") | objective line | tutorial step 7 | draft (§11A) |
| **"Keep it fed. A cold engine runs your machines at half speed."** | hint slot 1c, ~5 s, once per save | first time the engine enters Cooling. Fallback: at step 11's hint if it never cooled. Waits while `Fight.On` or `RevGauge.Shown` | draft (§11B) |
| Step 2 "Fill the fuel and ore basins" | objective | step 2 | **unchanged on purpose**. Becomes "trays" (or the decided word) once the Intake Basins names card is answered (§11C) |
| Objective **"Wake the next stage"** ("loads" retired) | objective line | stage goal | spec'd, decided (§10B, GM G3) |
| `[Alt]  held: what is inside everything` | prompt band | Alt held and the band is free; first 3 times only | spec'd, locked (§8A) |
| Fight keys | prompt band | first 2 fights only | spec'd (§1) |
| **"Hold E  Take iron bars · 6 here"** (shorter than today's string) | prompt band | at the P2 shelf | spec'd (§9D) |
| "Hold E: feed what you carry" → key cap "Hold E" + "Feed what you carry" | prompt band | burn | spec'd (§9B) |
| **"Quiet again. Lost: …"** | objective slot, 3 s | raid ends | spec'd (§6) |
| **"H  To arms"** | prompt band | Blow-by near beat (`front_tell_near_s` 10) | spec'd (§6) |
| D1 fillers: Snatch / Cold Snap / Spilled Hauler (words in §12) | hint slot 1c, once each | see §12 | draft (of-sys-d1-fillers) |

Hint slot timing everywhere: 1.5 s + 0.3 s per word, at least 3 s, at most 2 lines.

## (c) Meltdown and cracked words (U4)
- **No drafts.** By agreement (ch11 U4) they come after C1: a card with 2–4 options, CAPS, at most 2 words, said by the world, never "GAME OVER". GM gives the wording; UI gives the mockup.
- **Until that card is answered, nothing goes on screen.** Please leave a placeholder in the script, e.g. `[L0 word, card pending]`.
- **Fixed rules for the cracked → stop-until-mended state:**
  - The engine is "cold" or "cracked". It is never "the Stall" on screen.
  - Red is only for real danger.
  - No timers or odds on the mend.

## (d) When the HUD pieces appear
| Piece | Shows when | Status |
|---|---|---|
| Engine gauge (top right; "0:42 until cold") | always | spec'd |
| Heat on the gauge: the arc reads heat; a thin red overheat arc only while a re-ignite could overheat; a time-left strip under the gauge | as described | draft (`UI - Heat carry-over.md`) |
| Noise ring (the gauge's outer dashed ring, no number) | always, faint; glows at the Blow-by far beat | spec'd. The Noise number is F12 only |
| Research line ("Researching X", bar, %) | only while research runs | spec'd |
| Objective line | always, while there is an objective | spec'd |
| Trays + stage goal plate | always | spec'd |
| Hotbar | build mode; hidden during the rev lock (`RevGauge.Shown`) and in fights | spec'd. Today the code hides it on `e.Running` |
| Prompt band | while you stand at something; hidden during the rev lock | spec'd |
| Carry plate | auto-hide; always shown in tutorial steps 1–3 | spec'd, locked (§8B) |
| Power row | only when `Power.Level < 1` or blackout | spec'd |
| Craft queue | only while crafting | spec'd |

**No piece is gated by the minute or by a tutorial step**, except carry in steps 1–3. If the script wants a piece to stay hidden until it is taught, that needs a card.
