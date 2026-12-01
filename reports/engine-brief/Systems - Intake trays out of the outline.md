# Systems: intake trays that stick out of the engine outline (redo)

Systems Designer, 2026-12-02. Led with the LD and the GM. For a card.

**The director, after outline v05 + trays v03:** "the fuel in and ore in only have 1 box per side?? I think it's too small. I thought it would be at least 2x2, and I think the concept of tray means it sticks out of the engine outline, because then we can use inserters from the side too."

**Pictures** (`ArtSource/Board/Engine/`, made by `make_trays_out.py`):
- `out_options.png`: the 3 ways;
- `out_detail.png`: A in full;
- `out_section.png`: heights.

**Frame:** the south face, tiles centred on whole metres, x along the face, o = metres out from the face (row r = o r..r+1).

## The three ways
| | **A: twin tray (pick)** | B: four separate trays | C: half out |
|---|---|---|---|
| Per side | one 4 × 2 tray: **fuel 2 × 2 inside, ore 2 × 2 outside**, a brass divider | a 2 × 2 fuel tray and a 2 × 2 ore tray, a 1 m feed lane between | the A twin tray, but at rows −1..0 (half inside the face) |
| Tiles | fuel x ±11..12, ore ±13..14; rows 0–1 (o 0..2) | fuel ±11..12, lane ±13, ore ±14..15; rows 0–1 | fuel ±11..12, ore ±13..14; rows −1..0 |
| Feed points per side | **8**: 4 front (row 2) + 2 inner side (column ±10, fuel) + 2 outer side (column ±15, ore) | **12 tiles**: 2 front + 2 per side each; the middle lane's 2 tiles feed either tray (an inserter faces one way) | **6**: 4 front (row 1) + 1 per side |
| Per face / whole engine | 16 / 64 | 24 / 96 | 12 / 48 |
| Footprint along the face | ±10..15 | ±10..16 | ±10..15 |
| Sticks out | 2 m | 2 m | 1 m |
| Read | one big "mouth" per side, two colours | the clearest: a fuel box and an ore box | looks like today's basin, a bit bigger |
| Keeps the Z2 lock | yes (a twin basin, just bigger and out) | it splits the twin into two | yes |

## Systems' read: A
- It's what the director asked for: each intake is 2 × 2, sticks out, and takes inserters from the front and the sides.
- It keeps the locked Z2 twin idea, so the tutorial ("Fill the fuel and ore basins"), the caps and the symmetry don't change.
- **8 feed points per side is plenty.** The engine eats one item every 2.5 s (`burn_eat_s`). Points are about **layout freedom** (belts from the front, or along the face into a side), not rate.
- B costs one more metre per side and makes the middle lane a puzzle (which way does the inserter face?).
- C only sticks out 1 m, and its side feeds are single tiles. It doesn't answer "from the side too".

## Heights (all three): the pit fix still works
- **Each tray is a sunk pit:** lip **+0.10** (lit brass), floor **−0.45**.
  - A ground belt (0.12 m) ending on a feed tile tips over the lip.
  - An inserter on any feed tile drops into the tray (it reaches ≤ 1.0 m, straight above its front tile).
- **Nothing over 1.0 m on any feed tile.**
- **What "sticks out" of the outline** (GM look, being read): a cast stone apron around the pit at +0.1, a **hopper hood** against the face behind it (up to about 1.8 m, look only, no collider on the tray tiles), and the GM's **mouth arch carved in the face** at the back of each tray, a chute down into it.
- **The hand:** feeds within `mouth_hand_reach_m` 3 of any tray tile. Height isn't checked.

## Bar plates: they stay in the centre recess
- The three plates (x −4..−3, −1..+1, +3..+4) stay at 0.5 m in the recess, o −2..0, under the Pulpit.
- Bars are only taken by inserters on the plate mouth tiles facing away, and that's enough: the low bay (±5, rows 0–3) is the output yard.
- **Why not out too:** the stairs run in front of the face at o 0.45..1.65 from ±3.18 to ±8.5. Plates out front would sit under the flight and crowd the low bay. "Food goes in at the ends, bars come out at the centre" reads clearly.

## The stairs, the Pulpit and the no-build zones
- **Stairs and the Pulpit:** unchanged. The foot is at ±8.5, climbing inward to ±3.18, and the Pulpit deck is x ±2, top 3.9.
- **The stair apron no-build is x ±6..8.5, rows 0–2** (the stair foot only). **Column ±9 stays buildable:** an inserter on the inner feed column ±10 picks from column ±9 (and the outer one on ±15 from ±16), so those tiles must take a belt or a chest.
- **Low bay:** ±5, rows 0–3, unchanged (belts, inserters, splitters, walls only).
- **New:** nothing can be built on the tray tiles themselves.

## Bot spots (A)
They stand off every belt lane the bot builds (its tray line uses the **front feeds only**: lanes on columns ±11..14 from row 3 out; output lanes on the plate columns ±1, 0, ±3, ±4; nothing on ±2) and within 3 m of what they feed. They sit on row 2, above the side pick tiles (rows 0–1), so a player's side belt coming down column ±9 or ±16 can cross a spot: the bot then goes around it (`HitsBlock`):

| Spot | Where | Reach |
|---|---|---|
| fuel | (±9, o 2.5) | in the apron, 2.2 m from the fuel tiles |
| ore | (±16, o 2.5) | 2.2 m from the ore tiles |
| bars | (±2, o 2.5) | unchanged, 2.2 m from the ±1 plate mouths |

## Art's outline
- **The intake recess goes away.** The face is solid behind the trays, with the arch and hood on it.
- **The recess shrinks to the plate bay:** x ±5, o −2..0, open top, plus the Casting Wheel slot x ±1.2 back to o −7.1 and the flywheel bay (unchanged).
- The ±12.5 widening from the clash check is **dropped**.
- With C, small pockets x ±10.5..14.5, o −1..0 stay instead.

## Code (Coder, after the pick)
- **`trays.csv`:** each tray gets x0, x1, rows out (o0, o1) and a kind (fuel / ore). A twin is two rows.
- **Tray tiles become engine input tiles:** `Layout.InputAt(tile)` is true for a tray tile of the right kind. An inserter whose drop tile is a tray tile feeds it. A belt whose end points into a tray tile feeds it.
- **Feed tiles** are any tiles edge-adjacent to a tray, outside it, and not in the engine.
- **Building on tray tiles is blocked.**
- **Caps:** unchanged. `split_fuel_cap` 6 per fuel tray and `split_ore_cap` 12 per ore tray (+6 per level); the two sides together equal today's `fuel_tray_cap` 12 / `ore_tray_cap` 24. The bigger tray is for room to feed, not more storage. Show the fill as a heap that rises in the pit.
- **The bot:** the new spots above. Inserters can feed from the sides now, so the bot's tray-line plan can use the front only.

## Reads
- **LD ✓ A** (2026-12-02). Two flags:
  1. The inner side column ±10 needs a pick-up tile at ±9. That's fixed: the apron ends at ±8.5 and column ±9 is buildable. The bot's fuel spot (±9, o 2.5) is on row 2, above the pick tiles (rows 0–1), so it stays.
  2. The front lanes at ±13..14 run into the Gasket piers (tiles ±13..14) at row 73. Belts from ring 2 jog in to |x| ≤ 12 inside the 47 m court to pass the port. This is a note for the bot's long lines and the tutorial; the court has room.
- **GM ✓ A** (`GM - Trays, forecourt and smoke fronts v0.md` §5): one shared stone **"Lip"** per side, two sunk 2×2 basins and an iron divider.
  - **Apron:** a cast stone apron 0.3 m wider than the basins all round, in lighter dressed stone with a carved edge band. **Systems:** keep its top at 0.0–0.05 (the brass lip alone at +0.1), so belt ends and inserter bases on the feed tiles don't clip it.
  - **Hood:** a projecting brow around the mouth arch (carved in the face, centred on each basin), up to about 1.8 m, **over the back 0.3 m strip only, never over the basin**.
  - **Rims:** fuel = soot-dark rim + power-stroke glyph; ore = ore-stained rim + open-valve mark. Both keep the lit brass lip.
  - No grated channel: the basin touches the face.
  - **For Art (GM):** one mouth arch per basin, 2 per Lip, centred on x ±11.5 and ±13.5; the hood is one brow over both. The apron is flush (0.0–0.05) and reads by its lighter stone and carved edge, so its 0.3 m border may run under the feed tiles.
  - **Lore:** "the Lips", the only part of the god that reaches past its wall line into the people's court. "The god leans out to take, and gives from within." On screen it's still "fuel tray" / "ore tray".
