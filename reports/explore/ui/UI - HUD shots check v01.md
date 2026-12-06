# UI Designer: HUD shots check v01 (real build vs the build sheets)
**Shots:** 17 PNGs at 2048x960 from PC1 (Coder 1 `coder1/cold-tutorial` 6a04fa82), branch `pc1/qa-12-06`, `reports/playtest/2569-12-06_19-00_*.png`.

**Compared with:**
- Lean HUD build sheet v01 (LH);
- Windows build sheet v01 (WB);
- Tutorial lines build sheet v01 (TL).

**Sheet:** `UI - HUD shots check v01.png`. It marks 6 shots, and its numbers match the fix list below. Script: `tools/ui-mockups/hud_shots_check_v01.py` (boxes and labels only; nothing redrawn).

**Overall:** the layout is right.
- Every rect, anchor and slot sits where the sheets put it:
  - the ring (1930,102), the small ring (1966,76) and the starving badge spot;
  - the freeze steps 1760-2036;
  - the fight plate, the spin bar, the prompt and the flash/title slot (1024,282);
  - the objective tick;
  - the engine window, TAB, the research window and the lamp spot.
- The colours of the ring states are right.
- What is wrong: extras that were not cut, one wrong word, and icons drawn at about half size.

## Must fix before playtest A
| # | Shot(s) | Difference | Fix line for Coder 1 |
|---|---|---|---|
| 1 | hud_cold, hud_frozen, hud_frozen_flash, hud_raid | Key-hint row "WASD move · SHIFT run · LEFT fire · RIGHT aim · H holster · B build view" at 62,112 under the objective, also in a raid (LH: the key hint is hidden after the 1st raid; it is not part of the lean HUD) | Remove the row from the lean HUD. If it stays for first-play, show it once for 8 s at the start of a new save, then never; never in a raid. **Breaks "3-4 things"** |
| 2 | every walking/cold/frozen shot | "CARRY 0" panel at 22,906-288,954 | ui-carry-autohide: hide the panel when the number hasn't changed (for example 3 s after the last pickup or drop), and always at 0 (LH "Walking, lit": hidden) |
| 3 | hud_crank | The flash says **ENGINE FROZEN** while the ring is COLD and the crank is running | A stall or cold shows **ENGINE STALLED**. FROZEN only when the warm ring reaches zero (the frozen ring state) |
| 4 | hud_crank, hud_starving_low/out | The hint sentence "Tap with the chuff for more spin" at 62,112, still up after the crank (in starving_low the ring is lit again) | Move it to the TL hint pill (1024,772, 24 px, max 8 s, once per save). Hide it when the crank ends. **A sentence; the Lead's keep/cut call** |
| 5 | hud_frozen, tut_c4 | Freeze steps: coal icon about 12 px with no outline; crank and ship icons about 22 px (LH: coal 30 px in a white 1.5 px outline circle R 22; crank and ship about 44 px). Filled pips are ice blue; LH has white | Draw the step icons at LH size: coal 30 px + outline circle, crank 44 px, ship 44 px. Pips filled #F0F6FF, empty #6E747E. These are the main read of the frozen state |
| 7 | win_engine | Row icons (fuel, trays, integrity, shelf) at x 1430 are about 8 px and dim, so the 3 bars can't be told apart | Use the WB icons at 24 px (coal, ore, `win_icon_integrity_64`, `win_icon_bar_64`), centred at x 1432 on each row, tinted #ECE4CE |
| 11 | win_tab_fight_with_bar | The clip tile says 3 (3 bars held), but no iron bar shows in the pack: it only has "CLIP 5" | Check: held bars must show in the pack grid (bar icon + count). If they live elsewhere, the clip count has no visible source |

## Can wait (after playtest A)
| # | Shot(s) | Difference | Fix line |
|---|---|---|---|
| 6 | hud_lamp_dark | The lamp sits in the right place (334-386, 866-930) but the icon is about 14x30 px and faint | Lamp icon 40 px tall (`hud_lamp_dark_64` at 40 px), outline #6E747E 3 px, panel as now |
| 8 | win_engine | Tray tiles are 40 px colour swatches (grey / brown / **teal**), not 48 px ore icons; is the third one gold? | 48 px tiles with the ore icons from `ArtSource/UI/HUD`; Au gets a gold tint, not teal |
| 9 | win_research (both) | The "can start now" nodes have a full amber fill. WB states are done / researching (amber bar along the bottom) / queued / locked. A full fill reads as "done" or "running" | "Can start" = dark node with a 2 px amber outline; keep the fill bar for researching only |
| 10 | win_research (both) | The plug cost marker is a **red** square (red is for danger only) | Tint the cost markers neutral (bone #ECE4CE) or use the plug/cam/ember icons from `windows_after_v01.py` |
| 12 | win_research | The window shows the world through it clearly (alpha about 190) | Panel #121418 at alpha 225 (WB `win_panel_9slice_b4`) |
| 13 | win_tab (both) | The craft close button is an empty square; the pack item is the text "CLIP" instead of an icon | X glyph as on research; `win_icon_clip_64` in the pack slot |
| 14 | hud_starving_low/out | Badge about R 13 (LH R 20); pulse rings reach about R 45, thin (LH R 22-36) | Badge R 20, `hud_alert_badge_64`; pulse R 22-36, 3 px |
| 15 | tut_c1, tut_c2 | The ice title #78B4EB on the light grey wall is low contrast | Keep the 3 px shadow; add a 2 px #0E1218 outline on title text |
| 16 | tut_c4, frozen shots | The step objective is quiet (alpha about 150) during C4 | While a tutorial step owns the slot, full alpha; quiet only for the Stage line |
| 17 | hud_normal | All shots show the ring arc full (16:39) | No fault seen; just check the arc drains with hot time in the next shots |

## Per shot
| Shot | Result |
|---|---|
| hud_normal | Ring PASS (place, size, #F2B226, time #F0C878, noise dots). Hotbar PASS. Fails 2. Objective see the note below |
| hud_cold | Ring COLD PASS (frost rim, ice arc, word). Fails 1, 2 |
| hud_frozen | Frozen ring PASS, steps rect PASS, edge frost PASS. Fails 1, 2, 5 |
| hud_frozen_flash | Flash PASS (place, size, shadow, 2 words). Objective quiet PASS. Fails 1, 2, 5 |
| hud_lamp_dark | Place PASS; lit = nothing PASS (hud_normal). 6 |
| hud_raid | Fight plate PASS (10 cells, 45 /225), small ring PASS, objective hidden PASS, crosshair PASS. Fails 1. The hotbar is hidden; LH keeps it (not in the raid "hidden" list), so a can-wait check |
| hud_crank | Spin bar PASS (panel, 6 pips), prompt PASS (key + one verb). Fails 3, 4, 2 |
| hud_starving_low | Badge place PASS, amber PASS. Fails 4, 14, 2 |
| hud_starving_out | Badge red PASS (red = danger). Fails 4, 14, 2 |
| tut_c1 | Title slot PASS ("The fire is out", ice, 48 px, it replaces STALLED). Objective PASS. Fails 15, 2 |
| tut_c2_hint | **No hint pill in the shot.** The title is still up, which is the right wait (TL rule 1), so this shot can't prove the hint. Recapture 3.5 s later |
| tut_c4 | Title PASS ("Everything froze", white), objective with no count PASS, pips count PASS. Fails 5, 16, 2 |
| win_engine | Rect 1404,298-2026,716 PASS. Rows at y 392/446/500/548 PASS. Integrity bone PASS. Carry tiles PASS. Coal limit PASS. Ring + hotbar + dim objective behind it PASS; CARRY hidden PASS. Fails 7, 8. "Too far" (2 words) is fine |
| win_research_no_lab | Rect, 198x56 grid, done/total + X, BUILD A LAB PASS. Fails 9, 10, 12 |
| win_research_lab | BUILD A LAB hidden PASS. Same 9, 10, 12 |
| win_tab_fight_no_bar | Pack and craft rects PASS, 4 tabs PASS, Fight active #C47828 PASS, the clip tile dim with 0 PASS. Fails 13 |
| win_tab_fight_with_bar | The clip tile lit + count PASS. Fails 11, 13. Two locked tiles in Fight (fine, padlock) |

## For the Lead's keep/cut call ("3-4 things, no sentences")
- **#1, the key-hint row:** 6 key pairs, on all the time. My pick: cut it.
- **#4, "Tap with the chuff for more spin":** a sentence. My pick: a once-only hint pill.
- **The objective slot runs the first-10 lines** ("Gather the spilled coal and ore (0/30)", and later ones like "Ship the burn, then walk down and pick up the bars"). LH had "Stage N + bar". These are sentences with counts, about 500 px wide. The objective line for lessons 1-12 is locked (sys-tutorial, 12-01), so this is not a cut. My pick: keep them, and ask Systems to keep each under about 32 characters.
- Everything else on screen fits the 3-4 rule: objective, ring, hotbar, plus the state's one extra (steps / spin bar / fight plate).

## Checked against locks
I read `reports/Studio - Locked.md` first. The locks followed:
- lead-hud-less-info;
- systems-cold-shrink and systems-warm-ring-v01;
- ui-carry-autohide;
- ui-hud-v1 A;
- #41 (no raid banner: none seen, PASS);
- no-tray-filter (the carry tiles load);
- turrets-in-m1;
- red for danger only (#10 breaks it);
- no casino words (none seen).

The office lock of-art-ps2-pixel is not applied.
