# INV-1: how to try the sack, the bench and the sledge

Branch `coder4/inv-1b` (Coder 4). Everything is off until you turn it on.

## Knobs (Resources/Data/knobs.csv)

- `ring1_inv_slots` = **10** (0 = today's sack, exactly).
- Leave the rest as they ship: `ring1_on` 1, `ring1_place_as_building` 1, `ring1_build_circle` 1.
- Wood is not in the game yet (GATHER-1), so the bench costs 6 scrap only for now.

## Five things to do, in order

1. **Make a bench by hand.**
   - Take 6 scrap at the scrap pile. That fills 3 slots, 2 scrap each.
   - TAB → the FIELD tab → Bench. It can be made anywhere.
   - It lands in the sack. Take it in hand from the build bar and left-click to set it down near home.
   - Recipes that need a bench are greyed "Needs a bench" until you stand within 4 m of one.
2. **Craft belts at it.**
   - Stand by the bench with 1 iron bar: Belt makes 2 belts.
   - Lay belt: each tile now uses 1 belt, never ore. With no belts left it says "No belts: make them at a bench".
3. **Fill the sack.**
   - Mine until "Sack full". That is 10 slots: raw 2 a slot, bars 5, belts 10, clips 5, a small machine 1.
   - The slot row is bottom-left, where "SACK 7/10" was.
   - Picking more up is refused, and a dropped heap stays on the ground.
4. **Craft a smelter onto the sledge.**
   - Make the sledge at the bench (10 iron) and leave it within 4 m of the bench.
   - Put iron in a chest within 4 m of the bench: the smelter needs 6 scrap + 10 iron, which is 8 slots.
   - Craft the smelter. It goes onto the sledge (4 of its 20 slots), never into the sack.
   - With no sledge, a bench at home sends it to the home stock. A bench out in the field refuses it: "Needs the sledge".
5. **Place it at home.**
   - Hook the sledge (L) and haul it home.
   - Stand within 4 m of it. The build bar's smelter count includes the one on the sledge.
   - Place the smelter inside the home circle. Out in the field it says "Home only: carry it back".

## Look for

- Does the slot row read at a glance?
- Is 10 slots hard enough?
- Does hauling one machine on the sledge feel like work?
