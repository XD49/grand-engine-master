# UI Designer: M1 lean windows build sheet v01 (for Coder 1)
This builds on Windows after v01 (the same cuts) and the Lean HUD build sheet v01 (the HUD behind open windows). Everything is drawn on the real 6 Dec captures (ui_2_tab, ui_3_tech, ui_4_engine_window, ui_8_raid_later), in today's flat look. Script: `tools/ui-mockups/windows_build_v01.py`.

## Files (`reports/explore/ui/`, names start `UI - Windows build sheet v01`)
- **The annotated sheet:** `.png`. It has 4 frames: A engine window, B TAB, C research, D lamp proposal.
- **Row zooms:** `- engine window rows.png`, `- craft clip rows.png`.
- **Clean frames:** `- engine window`, `- TAB pack + craft`, `- research`, `- lamp lit`, `- lamp dark`.
- **Textures:** `ArtSource/UI/Windows/` (you import them; nothing was written into Assets).

## Behind every open window
- The lean HUD: a quiet objective, the ring, and the hotbar (the drag target).
- The trays plate, the hint and CARRY are hidden.
- One window at a time. ESC closes it; the key that opened it toggles it.

## A. Engine window (E at the Engine): 1404,298-2026,716 (x 68.6-98.9 %, y 31.0-74.6 %), right edge
| # | Row (px at 2048x960) | Driven by | Today on main |
|---|---|---|---|
| 1 | **Fuel:** coal icon + bar 330x14 at x 1458, y 392 + "6/12" | `e.Count / GameState.Capacity` | the "Coal n/cap" text line |
| 2 | **Trays:** ore icon + 3 tiles of 48 px (Fe / Cu / Au) from x 1458, y 422 + "9/50". Click takes the stack back; right-click takes 10 | `e.ForgeInOf(t)`, `e.ForgeIn / GameState.Hopper` | TrayRow (coal + 3 ores) and the "Ore hopper" text |
| 3 | **Integrity:** crack icon + bar 330x14 at y 500 + "82%". Bone #ECE4CE; under 25 % it turns red #DC3C2D (danger) | `GameState.Integrity` | not in the window today (only on the dark screen) |
| 4 | **Shelf:** bar icon + count 30 px at y 548. Click takes bars when the engine is not running | `e.output.Count` / `e.Dock.Bars` | "Bars waiting on the shelf" + the "Bars on the shelf" row |
| - | **Carry tiles:** 6 tiles of 52 px at y 596-648, showing only coal and ore you hold. Click loads the stack (no-tray-filter) | the pack, filtered to `Engineer.TrayItem` | the carry row |
| quiet | **Inserter coal limit:** coal icon + "12" + - / + (hold to repeat) at x 1760, y 680 | `e.CoalLimit` | -6 / -1 / +1 / +6 buttons |

**Cut:**
- "yield x… per ore";
- the queue text;
- "Engine tree (G) level…" (the G key stays; keep it only if M1 keeps the engine tree);
- "In the trays (not smelted yet)";
- "No bars waiting";
- every sentence.

## B. TAB (pack + craft), 404,218-1520,638, centred
**Pack** (left half, 404,218-1018,638; x 19.7-49.7 %, y 22.7-66.5 %):
- **Keep:** the title, the grid of 58 px slots, and the hover for each item.
- **Cut:** "0 carried", "embers 0" (it comes back once you hold any), and the footer (about 22 words).

**Craft** (right half, 1030,218-1520,638; x 50.3-74.2 %):
- **Keep:** the title, and the **4 live tabs** in a row at y 258-286: Logistics, Production, Parts and **Fight**. The active tab is #C47828 with bone text.
- **Keep:** the recipe tiles (54 px). "Need" becomes a dim tile; "locked" becomes a dark tile with a padlock.
- **Clip tile (Fight tab):**
  - **Lit** when you hold a bar.
  - **Count** = how many clips you can make now (iron bars held).
  - **Click** makes 1; **Shift-click** makes 5.
  - **Hover** shows "bar 1 → 10" (1 iron bar makes 1 clip of 10 rounds).
- **Cut:** the craft footer (about 45 words), "Only what I can make [C]" (the C key stays; it becomes a toggle icon), and "search (later)".

## C. Research (T), 300,128-1750,760 (x 14.6-85.4 %, y 13.3-79.2 %), centred
- **Keep:** the title, and the node grid. Each node is 198x56, every 233 px across and 87 px down, with the name at 18 px and its cost as icons + numbers (plug / cam / ember).
- **Keep:** "done / total" + X at top right.
- **Keep:** "BUILD A LAB" (amber, with the lab icon) at bottom left, but only while no lab is powered.
- **Node states:** done = bone tick; researching = an amber fill bar along the node bottom (`Tech.ActiveProgress`); queued = a small queue number; locked = dark.
- **Hover** shows the time and the description.
- **Cut:** "paid from labs, then what you carry", "speed x…", "embers…", the footer sentence, and the time on every node.
- M1 uses this window: turrets-in-m1 says the gun turret is unlocked by an early research.

## D. Proposal: going-dark lamp mark (one small icon)
- **Where:** a lamp 52x62 on a panel just right of the fight plate, at 330-382 x, 868-930 y (x 16.1-18.7 %). It is the same plate row, so it sits with health and ammo, in the fight and outside it.
- **Lit:** an amber #F2B226 cage lamp with a soft glow (the Master's own amber cage lamp, art-master-look-v01).
- **Dark (L):** a grey #6E747E outline, no glow.
- That's all: no word and no timer. The faster COLD drain already shows on the ring arc.
- **Why it helps:** "am I hidden?" is a yes/no question you need in a Kindler fight, and today only the world light tells you.

## Textures (`ArtSource/UI/Windows/`)
| File | Use |
|---|---|
| `win_panel_9slice_b4.png` | window body (#121418, alpha 225) |
| `win_slot_64.png` | slot and tile frame |
| `win_bar_9slice_b6.png` | fill bars (white; tint amber for fuel, bone for integrity, red for danger) |
| `win_icon_integrity_64.png` | integrity crack plate (white; tint) |
| `win_icon_bar_64.png` | a bar (shelf, clip hover) |
| `win_icon_clip_64.png` | the clip tile |
| `hud_lamp_lit_64.png`, `hud_lamp_dark_64.png` | the going-dark mark |

Coal and ore icons, the padlock, the lab and the X come from `ArtSource/UI/HUD/` and the v01 scripts. The plug, cam and ember icons are drawn in code from `windows_after_v01.py` for now; Art redraws them later.

## Locks followed (`reports/Studio - Locked.md`)
- **no-tray-filter (12-05):** no ore filter; load by clicking a carry tile, take back by clicking a tray tile.
- **lead-hud-less-info:** the lean HUD behind windows.
- **ui-hud-v1 A / -final:** corners; the hotbar stays low.
- **ui-carry-autohide.**
- **ui-hotbar-icons-m1 A:** Rack and Combo arm are out of M1, so they are not in the craft tiles.
- **coder-integrity-0** and **systems-warm-ring-v01:** integrity shown, and the dark path is shared with the full freeze.
- **turrets-in-m1:** the research window and clips are in M1.
- **cut-omens-gifts:** nothing of theirs here.
- **of-m1-no-smelter:** no smelter row.
- **Accent #F2B226.**
- **Red for danger only** (integrity under 25 %).
- **No casino words**, and engine/world words only.

**Office lock not applied:** of-art-ps2-pixel (the pixel-art UI pass).

**New for the director:**
- the integrity row in the engine window;
- the 4th craft tab shown with the Clip tile;
- the lamp mark (proposal D).

**Lead change 6 Dec:** the lamp mark shows ONLY while dark (grey lamp, bottom-left, at any time, not tied to the fight plate). Lit = nothing on screen.
