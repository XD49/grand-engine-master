# UI Designer: what is on each screen, and a proposal (6 Dec, lists only, no drawing)
**Source:** the real captures `reports/playtest/2026-12-06_03-01_ui_*.png` (2048x960) and the per-frame state in `2026-12-06_03-01_ui.txt`. **The Lead makes the keep/cut call per screen.**

**My proposal per item:**
- **KEEP:** read at a glance in this moment (3-4 at most).
- **QUIET:** stays, but small and dim.
- **ON DEMAND:** hold Alt, hover, or a window.
- **CUT:** gone from this screen.

Words are counted as visible on the capture.

## 1. Walking, engine cold (`ui_1_walk`): about 40 words
| On screen | Now | Proposal |
|---|---|---|
| Objective "Wake engine stage 2: smelt 2,000 bars", top left | 6 words | QUIET: "Stage 2" + a thin bar + "2,000" |
| Trays plate FUEL 0/12, ORE 0/50, BARS 0, STAGE 1 0, top right | 4 bars, 8 numbers | ON DEMAND (Alt / the engine window). Its STAGE bar merges into the objective |
| Engine ring "COLD" / "coal 0" + Noise dots, top right | 3 words | KEEP (the one thing: is it hot, and for how long). Cut the "coal 0" sub word |
| Hint, bottom centre: "Build a lab and feed it plugs to research: press T" | 11 words | QUIET: a once-hint, then gone. Today it is a standing line; it should fade after a few seconds |
| Hotbar, 10 slots with counts | 10 slots | KEEP (hotbar A lock) |

**After:** about 6 words; 3 things (ring, hotbar, a short objective).

## 2. TAB: inventory + crafting (`ui_2_tab`): about 110 words
| On screen | Now | Proposal |
|---|---|---|
| Header "INVENTORY 0 carried embers 0" | 5 words | KEEP the title; embers QUIET (only once you have any) |
| Inventory grid | | KEEP |
| Footer "Hover an item + 1-0: put it on the quickbar. Right-click: throw away. TAB close T tech tree ESC close all" | about 22 words | ON DEMAND: key icons on hover only; drop the sentence |
| CRAFTING with tabs Parts / Logistics / Production and recipe tiles with "need" / "locked" | | KEEP the tiles; "need"/"locked" become a dim tile + a lock icon, not words |
| Crafting footer (4 lines, about 45 words: "Click to craft ... The engine smelts bars much faster. Locked: tech tree (T).") | about 45 words | CUT (tutorial only) |
| Behind the window: objective, trays plate, COLD ring, hint, hotbar, CARRY 0 plate | | Hide the trays plate and the hint while a window is open; keep the hotbar (drag target) |

**After:** about 15 words. The MAKE locks (C4 v04) are still not built; this is today's window.

## 3. Tech tree (T) (`ui_3_tech`): about 170 words
| On screen | Now | Proposal |
|---|---|---|
| Header "TECH TREE paid from labs, then what you carry speed x0.0 embers 0 researched 0/21" | 14 words | KEEP "TECH TREE"; speed/embers/count QUIET on the right; CUT "paid from labs, then what you carry" |
| 21 nodes, each with a name + cost line ("75 plug + 50 cam + 4 ember 750s") | about 120 words | KEEP the names; costs as icons + numbers; time ON DEMAND (hover) |
| Footer "BUILD A LAB: research needs a powered Lab. Click nodes ... T / ESC close" | about 35 words | CUT; "BUILD A LAB" becomes one warning line only while there is no lab |
| Behind: objective, trays plate, COLD ring, hint, hotbar | | as in screen 2 |

## 4. Engine window (`ui_4_engine_window`): about 90 words
| On screen | Now | Proposal |
|---|---|---|
| Title "THE GRAND ENGINE" + X | | KEEP |
| "Coal 0/12 Ore hopper 0/50 yield x0.3 per ore" | 9 words | KEEP as two bars (coal, ore); yield ON DEMAND |
| "Bars waiting on the shelf: 0" / "No bars waiting." (said twice) | 9 words | one bar count, KEEP; CUT the duplicate |
| "Cold. Load coal + ore, ignite and ship: the ore smelts into bars over time." | 14 words | CUT (tutorial) |
| "Engine tree (G) level 0, 0 points" button | 6 words | QUIET |
| "You carry (click to load coal and ore)" / "Nothing you carry fits here." | 12 words | KEEP as the carried tiles; CUT the sentences |
| Inserter ore filter Fe / Cu / Au "(lit = yes)" | | KEEP the 3 toggles; CUT "(lit = yes)" |
| "Inserter coal limit 12 (full)" -6 -1 +1 +6 | | QUIET |
| Footer "Click: all of a kind Right-click: 10 ESC close" | 9 words | ON DEMAND (hover) |
| This is also where the Black Box "last ship" page would move to (audit flag 4). | | |

**After:** about 20 words.

## 5. Lit, seated at the lever (`ui_5_lit_seated`): the Lead's call is made
This is the same screen as the 4 Dec REV capture. It is decided: 4 keeps (rev gauge, heat, bars if shipped, fuel), and the placement card is on the board. Two new things on this capture:
- the gauge sits on the flywheel;
- all 10 shift lights are dark at gear 1.

## 6. Lit, walking away (`ui_6_lit_walk_away`): listed as it SHOULD be after the fix
On the capture today (the bug):
- the rev gauge panel stands in the middle of the screen;
- the SmeltLine "BASE 60% 4:53 ~9 bars/min 11 ore in the trays coal 11";
- the trays plate, plus a floating "+30";
- the LIT ring;
- no hotbar.

| After the fix | Proposal |
|---|---|
| Engine ring "LIT" + hot time | KEEP: the ring shows the hot time "4:53" as its arc and number (the SmeltLine's time moves here) |
| Hotbar | KEEP (comes back with the fix) |
| Objective | QUIET |
| SmeltLine "BASE 60% 4:53 ~9 bars/min 11 ore in the trays coal 11" | CUT from the middle of the screen. Time → the ring; rate / ore / coal → ON DEMAND (Alt) |
| Trays plate + "+30" | ON DEMAND; "+30" CUT (or a tiny tick on the ring) |
| Rev gauge | CUT while not seated (the fix) |

**After:** about 4 words.

## 7-8. Raid, no raider in view yet (`ui_7_raid`, `ui_8_raid_later`): about 30 words
| On screen | Now | Proposal |
|---|---|---|
| Crosshair | | KEEP |
| Health plate "HEALTH 100", 10 cells, "carry 0", ammo "45 / 225" | 5 words | KEEP: one plate with health cells + ammo; CUT the word "HEALTH" and "carry 0" in a fight |
| Hint top left "WASD move SHIFT run LEFT fire RIGHT aim H holster B build view" | 12 words | QUIET: first raid only, then gone. Today it is still up at 8_raid_later |
| SmeltLine "BASE 60% 4:45 ~9 bars/min 10 ore in the trays coal 11" in the middle | 11 words | CUT in a fight (it sits just under the crosshair) |
| Engine ring "LIT burning" | 2 words | QUIET; CUT "burning" |
| Objective line, trays plate, hotbar | hidden | fine. Hotbar: maybe the weapon slot only, for the GM/Systems |
| Missing on these frames, so a capture is still needed: the threat edge arrow, raider hits, break-in, Power Stroke | | |

**After:** about 3 words (ammo numbers).

## 9-10. Stall + crank (`ui_9_stall`, `ui_10_crank`): about 45 words
| On screen | Now | Proposal |
|---|---|---|
| Flash "THE ENGINE STALLS (capture)" (blue, centre) | 4 words | KEEP as a flash, 2-3 words, then gone. "(capture)" looks like a debug tag to remove |
| SmeltLine "COLD: crank it tap F at the lever (6 taps)" + blue spin bar | 10 words | KEEP the spin bar as the one thing (one pip per beat, push v02); CUT the sentence; the tap count becomes pips |
| Prompt "Tap F: crank the engine (tap with the chuff for more spin)" | 11 words | KEEP short: "F Crank" (key + verb, C4 style); the chuff tip becomes a once-hint |
| Engine ring "COLD" / "coal 11" | 3 words | KEEP "COLD"; cut the sub word |
| Trays plate FUEL 11/12 ORE 9/50 BARS 3 STAGE 1 90 | | ON DEMAND |
| CARRY 0 / POWER x0.5 plate (bottom left) | 4 words | QUIET; "POWER x0.5" matters here (half speed while cold), so keep it but small |
| Objective, hotbar | | QUIET / KEEP |

**After:** about 5 words.

## Totals (visible words now → proposed)
| Screen | Now | After |
|---|---|---|
| walk | 40 | 6 |
| TAB | 110 | 15 |
| tech | 170 | about 60 (node names) |
| engine window | 90 | 20 |
| lit walking | 25 | 4 |
| raid | 30 | 3 |
| stall/crank | 45 | 5 |

## Checked against locks
**Kept:**
- hotbar A (hotbar on screen when not revving / fighting);
- ui-hud-v1 A corners;
- carry autohide;
- C4 (key + verb prompts, MAKE in TAB);
- #41 no raid banner;
- rev-gauge-hud (gauge only while seated: matches the Coder's fix);
- red = danger only;
- no casino words: "BASE 60%" and "+30" go.

**Flags already raised in the audit:**
- the trays plate to on demand;
- the SmeltLine leaving the centre;
- the Black Box page moving to the engine window.

**New:**
- the "(capture)" text on the stall flash (looks like a debug tag; Coder);
- hints staying up past their moment (raid keys, lab hint).
