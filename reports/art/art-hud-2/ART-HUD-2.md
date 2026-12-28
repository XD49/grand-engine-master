# ART-HUD-2: one grid, glass bars

12-23, Art. Places and texts are from UI-GRID-1 (UI Designer). Metal, glass, liquid and frost are mine.

## Cons first
- The life bar is shorter: 243 px. It was 340.
- The rifle and the rounds number are smaller.
- The red rounds number is the weakest text: contrast 3.1. The floor is 3. In ART-HUD-1 it was 3.9.
- The cables and hoses that stuck out are gone. They broke the lines.
- The player must learn that red is life and amber is warmth.
- The liquid does not move in these pictures. Trembling and glowing under the mark are the UI Designer's idea, not made.
- Not seen in Unity or in play. 21:9 and small screens are not drawn.

## What changed
- Layout: 3 top edges while playing. It was 8.
- Module: one slot is 69 px, one gap is 6 px, so one step is 75 px.
- The bottom row is 75 px high everywhere. Left and right blocks are both 294 px wide.
- Life and cold: two glass tubes with brass ends, a liquid, cut marks, scratches and dirt.
- Frost grows from the empty end of the warmth tube up to the liquid.
- Injector count: same size, style and corner as an item count. The small screen is gone.
- The HUD covers 6.0 % of the screen. ART-HUD-1 covered 6.6 %.

## How low reads
- A red and white line stands at a quarter.
- Under it, life turns bright red.
- Under it, warmth turns pale and frost fills the rest.
- At zero warmth, frost reaches the life tube too.

## Added after the checker's notes on ART-HUD-1
- Level: a pale edge about 2 px wide shows where the liquid ends.
- Its brightness contrast against the empty tube is 7.8 or more in all four lights. In ART-HUD-1 the level had 1.0 to 1.1.
- Against the liquid it is 2.9 to 4.8.
- Pack: 30 places, six rows of five. The frame is 150 px taller, so it hides more of him.
- "By hand" now has six rows, because it shares the frame.
- Items: soot, rust, mud and rime on the item, gun and injector pictures. They are still stand-ins.
- The signs (food, fire, roof) are only lightly worn, so they stay easy to read.
- The injector picture is brighter, also while it waits.
- No gun in hand: the injector keeps its place, so it stands alone.

## To pick: stamina
- A: the decided line by his hands.
- B: the same place, in glass. My pick.
- C: glass on the item bar. It adds a fourth top edge.

## Checked
- The UI Designer's own check ran on this metal: lines, gaps, mirror, and contrast in four lights. All pass.
- Pack words, state list and prompt words are measured too: 9.6 or more.
- The smallest text, the key numbers, is 7.0 or more. The floor is 4.5.

## Sheets
1. `1_grid_before_after.png`
2. `2_four_lights.png`
3. `3_glass_bars.png`: full, half, low, empty at 100 %
4. `4_stamina_options.png`
5. `5_pack_map_pick.png`
6. `6_no_gun_and_item_dirt.png`
- `true_size_day.png`, `true_size_dark.png`

## For the coders
- Pictures: `ArtSource/UI/Hud3D/v03/png/`. The map ring and the selected slot are still in `../v02/png/`.
- Items with their dirt: `ArtSource/UI/Hud3D/v03/png/items/`.
- Places: `ArtSource/UI/Hud3D/v03/positions.csv`.
- A tube is four pictures: block, liquid, glass, frost.
- Cut the liquid to its level, and keep its last 9 px as the round end.
- Frost needs a soft edge that starts about 7 px after the level, so the pale edge stays clear.
- Hide `injector_feet` together with the gun block, or the injector stands on nothing.
