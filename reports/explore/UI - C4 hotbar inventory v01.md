# UI Designer: C4 mockup v01: the held item is the action (explore)

UI Designer, 5 Dec. This is a mockup for the director's C4 pick (`reports/Lead - Playtest 2026-12-04 plan (for approval).md` §C4, C6 and D3).

It follows the locked look:
- Hotbar finish: A flat steel.
- The Rack and the Combo arm are out.
- Plates: D1 cast plate / H2 worn steel, with R1 steel rivets.
- Accent: #F2B226.
- Red appears nowhere.

Every picture is a true 1080p frame. The scenes are Art's grey-box bar-pile renders.

**Pictures** (in `reports/board/img/`, made by `tools/ui-mockups/c4_v01.py`):
1. `UI Designer - C4 hotbar inventory v01.png`: third person, pistol held, no window open.
2. `UI Designer - C4 inventory make list v01.png`: TAB open, the 40-slot pack plus the MAKE list (option K1).
3. `UI Designer - C4 inventory no make list v01.png`: the same window without the make list (option K2).
4. `UI Designer - C4 hotbar inventory iso v01.png`: iso view, belt held, the 2-row bottom (hotbar + building palette).

## 1. The hotbar (both views)
- **One row of 10 slots, as in HUD v1.** Slots are 68 px, 8 px from the bottom edge. Pick with 1-0 or the mouse wheel.
- **A slot is a shortcut, not storage** (as in Factorio). The count under it is the total of that item in the pack.
  - When the count hits 0, the slot stays in place, dimmed, showing "0". The layout never shuffles.
  - The gun is a slot like any other. It shows no count; the rounds have their own plate.
- **The held-item line replaces the plain item name** at y 967-993. It gives the item name in accent yellow, then key caps with verbs, for example:
  - Pistol: `[LMB] Shoot [RMB] Aim [R] Reload [V] Bash`
  - A building: `[LMB] Place [RMB hold] Remove [R] Rotate [MMB] Pick type`
  - Ore: `[LMB] Put in tray`, which is D3's fast way.
  - **Proposed:** the line shows for 3 s after each switch. For the first 15 minutes it shows always. After that it can also be held up with Alt, which is the locked Alt rule.
- **The prompt band** (918-958) stays for world prompts, such as "E  Open the tray". It never repeats the held-item verbs.
- **No Fight and Build modes.** The corners are the same in every view.
  - The rounds plate ("ROUNDS 7 / 93", with a pip per round in the mag) shows bottom right only while a gun is held. That is the corner the Power Stroke charges used.
  - The craft queue sits above it.
  - Health stays bottom left, shown when hurt (HUD v1).
- The crosshair shows in third person whatever is held. A building's ghost snaps to the tile under it.

## 2. The pack: one tab, 40 slots (TAB)
- A single 10 × 4 grid holds everything: ore, bars, parts, buildings, the gun and clips.
  - The header reads "PACK 17 / 40 slots". "Pack" is a working name; the GM names it.
  - Stack sizes come from Systems' table: ore 50, bars and parts 100, belts 100, other buildings 50, clips 100.
- **Mouse rules (Factorio's):**

  | Action | Result |
  |---|---|
  | Click | take the stack |
  | Right click | take half |
  | Shift + click | put it into the open tray or chest (D3's window way) |
  | Drag onto a hotbar slot | make a shortcut there; the stack stays in the pack |

- The hotbar stays visible under the window as the drop target. The world dims to 45%, and the corner HUD stays readable.
- **The window opens in the screen centre, not near the player.** In co-op each player has their own window, and it never moves when your camera does.

## 3. The MAKE list (the director's pick at 15:00; Systems' Q5)

| Option | Look | Feel |
|---|---|---|
| **K1 (pick, as Systems')** | A short list to the right of the pack in the same window: icon, name and output ("Clips x2"), cost ("1 iron bar") and how many you can make ("x18"). Click = make 1, Shift = make 5, 1 s each. The job goes into the craft queue (bottom right, with a ring), so you can close TAB and keep moving. Recipes you haven't researched show dim with their research name ("Gun turret: research Gun turrets") | The tutorial's "make 10 clips" (Systems §5.2) is one window and 5 clicks. Running low in raid 1 can be fixed mid-fight with TAB and a click |
| K2 | No make list. You start with 20 clips; clips come from an Assembler only (window picture 3) | A simpler window, but the first raid depends on an Assembler you may not have yet |

- **Why I pick K1:** it is ~420 px in a window that already exists. It keeps the "run close in raid 1, craft mid-fight" tension Systems wants. And the craft queue already exists in code (`HudWindows.cs:261`).
- **Proposed:** the list shows only recipes you can use by hand in M1: clips, belt, inserter, chest, plus the turret once researched. That makes it ≤ 6 rows with no scrolling.

## 4. Iso: two rows at the bottom
- **Row 1 (top):** the same hotbar as in third person, at y 930-998.
- **Row 2:** the **BUILD palette** on one D1 plate at y 1022-1072, 8 px from the edge.
  - Every M1 building has a 50 px slot, grouped by family with small gaps: move | store | mine | heat | make, learn | guard.
  - Locked buildings (e.g. the Gun turret) show "?".
  - The count is the number in the pack; 0 shows dim.
- **Clicking a palette slot puts that building in your hand straight away. It does not change the hotbar.** That makes iso the easy view for building, as the director asked.
- The held-item line moves up to y 886. There is no prompt band unless the world asks for one.
- **The ghost** is a bone outline under the cursor, with a cursor label ("Belt x48  [R] rotate", HUD v1). "Too cold to build" stays the grey hatched ghost of spec §10A.
- **Remove:** hold RMB over a building. A ring fills around the cursor (~0.4 s), Factorio-style.

## 5. Questions for the director (max 3)
1. **Hand crafting:** **K1 MAKE list in the pack window (pick)** / K2 no hand craft, start with 20 clips.
2. **The held-item line:** **show it 3 s after a switch, always in the first 15 min, Alt holds it up (pick)** / always on / never (keys on the help page only).
3. **Iso palette:** **click puts the building in your hand and leaves the hotbar alone (pick)** / click also writes it into the selected hotbar slot.

## 6. Notes for the Coder (after the director's yes)
- `HudV1.cs`:
  - the hotbar becomes a shortcut view of the pack (`Quick.Slot` → item id + pack count);
  - the held-item line replaces the item name;
  - the rounds plate shows when the held item is a gun.
- The Build mode lock in `Builder.cs:57` and the Fight/Build split are removed by C4 itself (Lead plan). The HUD should read "what is held", never "which mode".
- The iso palette is one new row that is drawn only in the iso view.
- The make list reuses the craft queue.
- No new art is needed: the 11 building icons are in `tools/ui-mockups/export/hotbar-m1-64px/`.
- **New 64 px icons are needed** for the pistol, clips, the ores, the bars, gears and the turret. The ones in the mockup are my drafts. Art or I can export them as PNGs when the director says yes.

## 7. v02 (5 Dec, after the director's yes): the MAKE part is an icon grid
The director confirmed C4 and D3, with picks 2 and 3 as starred. He changed the make list: a packed icon grid like the in-game craft window, because the recipe count will grow.
- Picture: `reports/board/img/UI Designer - C4 inventory make grid v02.png`, made by `tools/ui-mockups/c4_v02.py`. The pack, hotbar and iso pictures from v01 stay as they are.
- **The grid:**
  - 50 px tiles, 7 across, one row per family (PARTS, FIGHT, MOVE, STORE, MINE, HEAT, MAKE), with a stencil label on the left.
  - A new family adds a row. A full row wraps to the next. The empty cells show the room to grow.
- **The count on a tile** is how many you can make now. "0" means not enough. A dim tile with "?" means research it first. There is no red.
- **Hover** shows a plate next to the window: the name, the time by hand, NEEDS (icon, amount, how many you carry), MAKES (icon, amount) and "you can make N".
- **Click** makes 1 and **Shift** makes 5. The job goes into the craft queue at the bottom right.
- **Numbers** are Factorio's, as the director picked: Clips = 4 iron bars → 1 clip (10 rounds); Gear = 2 iron bars. Systems re-prices the rest. The counts in the picture are examples.
- **Coder:** this is the current `HudWindows.cs` crafting grid with the category tabs replaced by family rows. The hover text and Click/Shift already exist there.

## 8. v03 (5 Dec): MAKE = category tabs first, then the grid
The director wants a category page first, as in Factorio and Minecraft.
- **Pictures** (made by `tools/ui-mockups/c4_v03.py`):
  - `UI Designer - C4 make tabs fight v03.png`: the FIGHT tab, clips hovered.
  - `UI Designer - C4 make tabs logistics v03.png`: the LOGISTICS tab, belt hovered.
- **The PACK stays one tab** (4 Dec lock). Only the MAKE side has tabs.
- **4 big tabs** (working names; the GM names them):
  - LOGISTICS: STORE, BELTS, INSERTERS.
  - PRODUCTION: MINING, HEAT, MAKING, RESEARCH.
  - PARTS.
  - FIGHT: AMMO, TURRETS, WALLS.
  - Each tab is a 44 px icon with a stencil label. The open tab is lit with a yellow rim.
- **Under the tab:** one row per subgroup, 7 tiles across. The tile rules are the same as v02 (count, dim "?", hover plate, Click 1 / Shift 5). The new 64 px item icons are used.
- **Taken from Factorio:**
  - big group tabs on top;
  - one row per subgroup;
  - the hover plate with needs and makes;
  - Click 1 / Shift 5 into the craft queue.
- **Taken from Minecraft:** the "Only what I can make [C]" toggle at the top right. It hides "0" and locked tiles.
- **Left out:**
  - Minecraft's side tabs: with only 4 tabs, a row on top fits the window better.
  - Minecraft's pages: rows scroll instead.
  - Minecraft's red "can't make": we use a dim tile and "0".
  - Search: it can come later, when recipes outgrow 4 tabs.
- **Tab memory:** the last-used tab stays open the next time TAB opens. During the tutorial's "make 10 clips", FIGHT opens first.

## 9. v04 (5 Dec, the director's pick): MAKE done Factorio's way
- **Pictures** (made by `tools/ui-mockups/c4_v04.py`):
  - `UI Designer - C4 make full v04.png`: late game, the LOGISTICS tab full, with 6 tabs, and it scrolls.
  - `UI Designer - C4 make early v04.png`: early game, the FIGHT tab nearly empty, clips hovered.
- **Big category tabs on top**: LOGISTICS, PRODUCTION, PARTS and FIGHT (working names). More items later means more tabs, up to 6 like Factorio. Diamonds mark future tabs.
- **Under a tab: a packed grid**, 10 tiles of 50 px across, with no row labels.
  - Each subgroup starts a new line and wraps at 10. There are no empty filler cells.
  - 6 lines show at once. Past that the tab scrolls with the mouse wheel, with a thin bar on the right.
- **Tiles** follow the v02 rules: the count you can make, dim + "?" for locked, "0" for not enough, the hover plate, Click 1 / Shift 5.
  - Tier marks (II, III) sit at the top left.
  - In the full picture, the diamond tiles and tiers are future placeholders that show the scale.
- **The top bar** has room left for a search box ("search (later)", dashed) and keeps "Only what I can make [C]".
- **Clips:** 1 iron bar → 1 clip (10 rounds), the director's yes. The hover plate shows "You can make 36".
- **The PACK stays one tab.**

## 10. v05 (5 Dec, director 15:14): iso row 2 is a second shortcut row the player fills
**DECIDED 5 Dec 15:20 (director):** both picks below. Row 2 starts pre-filled ("try pre-fill first"; this may change after play) and shows only in iso (top-down).
This replaces §4's auto building palette. The MAKE tabs (v04) and the held-item line (pick 2) stay as they are.
- **Pictures** (made by `tools/ui-mockups/c4_v05.py`):
  - `UI Designer - C4 iso row2 drag v05.png`: iso with TAB open, dragging a Splitter onto row-2 slot 6.
  - `UI Designer - C4 iso row2 in hand v05.png`: iso with TAB closed. Row-2 slot 4 is clicked, and the Smelter ghost is in hand.
- **Row 2** has 10 slots of 68 px, the same as row 1, on one D1 plate 8 px from the bottom. Row 1 moves up to y 928, and the held-item line sits at y 886.
  - It is labelled "ROW 2 · Shift + 1-0" on the left. Shift + 1-0 picks a slot from the keyboard (proposed).
- **TAB open:** drag any pack item onto a row-2 slot: a building, the gun or a consumable.
  - The slot becomes a shortcut, and the item stays in the pack.
  - The count is the pack total; 0 shows dim and the slot keeps its place.
  - Dragging onto a filled slot replaces the shortcut. Dragging a slot out of the row clears it.
- **TAB closed:** clicking a row-2 slot puts that item in your hand. Row 1 is not touched; its highlight just goes off while a row-2 item is held.
  - The held-item line and the cursor label follow what is in hand ("Smelter x2  [R] rotate").
  - Esc empties the hand.
- **Picks (both decided 5 Dec 15:20):**
  1. **Row 2 starts pre-filled** with the starter buildings (Belt, Inserter, Drill, Smelter, Chest), and the player rearranges it. An empty row teaches nothing the first time you enter iso to build.
  2. **Row 2 shows only in iso.** Third person keeps the one low hotbar (the HUD v1 lock, and a clean screen in fights). The row and its contents are kept, and come back next time you switch to iso.
