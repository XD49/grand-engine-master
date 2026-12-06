# UI Designer: Windows after v01 (6 Dec, Lead queue)
**What it shows:** before/after pairs on the real 6 Dec captures, in today's flat look (the painted look comes later): TAB (inventory + crafting), the tech tree (T) and the engine window. Each window keeps only what is needed in that moment, 3-4 things, and has no sentences. Script: `tools/ui-mockups/windows_after_v01.py`.

**How the AFTER frames were made:**
- Old window text is blended out column by column, so the window keeps its own see-through tone.
- The HUD behind the window follows Normal HUD after v01: the trays plate, the hint and CARRY 0 are hidden while a window is open; the objective is short and quiet; the ring shows one word; the hotbar stays as the drag target.
- The soft smears (bottom left where CARRY was, and the hint line) are the fill, not the game.
- Each frame shows one "(hover)" tooltip as an example of what moves to hover.

## Files (`reports/explore/ui/`)
- **Sheet:** `UI - Windows after v01 - sheet.png`
- **Pairs:** `- 1 TAB pair.png`, `- 2 tech pair.png`, `- 3 engine window pair.png`
- **After frames alone:** `- 1 TAB after.png`, `- 2 tech after.png`, `- 3 engine window after.png`

## What each AFTER frame shows
| Window | Keep (the 3-4 things) | Quiet / on hover | Cut |
|---|---|---|---|
| 1 TAB (ui_2_tab) | "INVENTORY" + grid; the crafting tabs; the recipe tiles; the hotbar | What a tile needs shows on hover (example on Gear: bar icon "0/2"). "embers" comes back once you have any | "0 carried", "embers 0", the inventory footer (22 words), the crafting footer (45 words). "need" becomes the dim tile; "locked" becomes a dark tile + padlock |
| 2 Tech tree (ui_3_tech) | "TECH TREE"; the 21 node names; costs as icons + numbers (plug / cam / ember) | "0/21" next to a new close X; the research time on hover (example on Better belts: "50 s"); "BUILD A LAB" (amber, lab icon) only while there is no powered lab | "paid from labs, then what you carry", "speed x0.0", "embers 0", the footer sentence, the time on every node |
| 3 Engine window (ui_4_engine_window) | Title + X; coal and ore as two bars; bars on the shelf as one count; what you carry as tiles (click to load; empty and dim when nothing fits) | G (engine tree) + points; the inserter coal limit as a small coal icon "12" with - / + | "Cold. Load coal + ore..." sentence, "yield x0.3 per ore", the duplicate "No bars waiting", "You carry (click...)" and "Nothing you carry fits here", the footer, the -6 / +6 steps |

**Words on screen, before → after** (window text only):
- TAB: about 110 → 6
- tech: about 170 → about 55 (node names + "BUILD A LAB")
- engine window: about 90 → 4

**Not drawn:**
- The Black Box "last ship" page, which may move into the engine window (audit flag 4). It isn't built and there is no capture of it.
- The MAKE locks for TAB (C4 v04). They are still not built; this is today's window with less text.

## Checked against locks (`reports/Studio - Locked.md`)
**Kept:**
- **ui-hud-v1 A / -final:** corners kept; the hotbar stays low and unchanged behind every window (ui-hotbar-icons-m1 A).
- **ui-carry-autohide:** CARRY is hidden.
- **ui-alt-labels a:** untouched; on-demand detail is hover inside windows, and Alt stays for the world.
- **no-tray-filter (12-05):** the Fe / Cu / Au ore filter is **gone** from the engine window, as that lock says. This follows a lock; it doesn't bend one.
- **of-m1-no-smelter:** no smelter shown.
- **Accent #F2B226:** "BUILD A LAB" and the bars.
- **Red = danger only:** no red used. Locked recipes are dark + padlock, not red.
- **No casino words.**

**Locks and live features this bends (for the same director card as Normal HUD after v01):**
1. **Tech node cost lines** (live text "75 plug + 50 cam + 4 ember 750s") → icons + numbers; the time moves to hover. The **icons for plug, cam and ember are new** and drawn flat here. Art redraws them later.
2. **Tech header** "paid from labs, then what you carry" (a payment rule, not a lock) → cut from the screen. The rule should live in the first-lab hint or the World Book.
3. **"BUILD A LAB" warning** shows only while there is no powered lab (today a standing footer).
4. **Engine window yield x0.3 per ore** → off the window; it can come back as a hover on the ore bar if Systems wants it seen.
5. **Inserter coal limit steps** -6 / -1 / +1 / +6 → just - / + (hold to repeat). This is a small control change for Coder 1.
6. **TAB "need" / "locked" words** → dim tile / padlock; what is missing shows on hover.

No row in the lock table covers the window contents themselves, so items 1-6 are live features, not locked rows. I list them so the director sees them on one card.
