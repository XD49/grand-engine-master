# Systems: bar pile on the P2 shelf (Coder spec)

office-Systems, 2026-12-02. **Director: yes** (through the Office Lead): bars stay where they land until picked; above 14 per zone, extras hide and only count. This fills the gap against lock rev-playtest-1 ("the shelf shows how many are there, a visible pile"). Builds on `BarDrop.cs` (grey box v08) and `Systems - Bar shoot-out landing options.md`.

## 1. The rule
- A bar that drops onto the shelf **stays there** as a pile bar until something takes it: the player (E at the shelf), an inserter, or a Siphon stealing from the shelf.
- **Each zone (iron / any / copper) shows at most 14 bars** (`shelf_pile_cap`). Bars past that are in the count but not drawn.
- The bars on the shelf are always the real `output` list. **The pile is only a picture of the counts.** It never holds items of its own.

## 2. Draw the pile from the counts, not from single bars
`ShelfZones()` works out each bar's zone from the order of `output`, so when a bar is taken, other bars can change zone (spill rules). So **don't tie a pile object to a bar.** Each frame (or when the counts change):
1. `n[z]` = bars per zone from `ShelfZones()` (the same count the Alt label uses).
2. `inFlight[z]` = drop animations still on their way to zone z.
3. Zone z shows `min(n[z] − inFlight[z], shelf_pile_cap)` pile bars, in slots 0, 1, 2… (below), tinted by each slot's ore. Use the ore of the bars in that zone in list order, so the "any" zone shows a mix.
- This one rule covers every way a bar leaves: the player takes the top slot, inserters take the first match, Siphons take the last two (`Gleaner.cs:248`). The pile just shrinks. It also rebuilds itself after a load or a restart.

## 3. The 14 slots per zone (in the zone's own frame)
Every zone is 3 columns × 2 rows (3 m along the face × 2 m out). x is measured from the zone centre; o is metres out from the face.

| Slots | Layer | x (m) | o (m) | y above the shelf top |
|---|---|---|---|---|
| 0–7 | bottom | −0.9, −0.3, +0.3, +0.9 | 0.6 and 1.4 | 0 |
| 8–13 | top | −0.6, 0, +0.6 | 0.6 and 1.4 | +0.3 (sits on two bars below) |

- Fill order: bottom layer front row (o 1.4) left to right, then the back row (o 0.6), then the top layer the same way. The pile grows toward the player first, so it reads from the stairs.
- Bars are 0.35 × 0.3 × 0.7 m as today, long side pointing out from the face, with a small random yaw of ±8° per slot. Use a fixed seed per slot, so bars don't jitter when the pile redraws.
- With the bar's half-width, every slot stays inside the zone's ±1.5 m edge.

## 4. Changes to the drop animation (`BarDrop.Dropper`)
- The rest spot is now **the next free slot** (slot `min(n[z] − 1, cap − 1)` when the bar is made), not the random spot. The push, fall and slide stay as they are. Phase 3 ends by handing over to the pile: destroy the dropper; the pile now counts that bar.
- If the zone already shows 14, the bar still drops and slides onto the top layer. It **fades out over 0.4 s** (`shelf_pile_hide_s`) instead of staying, so the player sees it arrive and join the hidden count.
- Glow: a pile bar starts at the drop glow and fades to a dull hot-metal tint over `bar_drop_life` (2.5 s, same knob, now a fade time and not a life). It never disappears on its own.

## 5. The Alt label (`HudAlt.cs:181`)
- It shows **the true count per zone, hidden bars included**, as it does today: "iron bars 17". No change in the logic.
- When a zone has hidden bars, add the cap as a second line in the small label size: "14 on the shelf". It's only shown while Alt is held. No new HUD element (per the UI audit).

## 6. Knobs

| knob | value | meaning |
|---|---|---|
| `shelf_pile_on` | 1 | 0 = old behaviour (bars fade after `bar_drop_life`) |
| `shelf_pile_cap` | 14 | bars drawn per zone; extras only count |
| `shelf_pile_hide_s` | 0.4 | a bar over the cap fades out this fast after it lands |
| `bar_drop_life` | 2.5 | (changed meaning) seconds a pile bar's glow takes to fade to dull |

- `shelf_pile_cap` is separate from `shelf_zone_cap` (also 14), which sets when bars spill to the next zone. With both at 14, a zone only goes over 14 when all three zones are full (more than 42 bars). That is the only time bars hide.

## 7. Limits and checks
- At most 42 pile objects on the south face. Use one shared material per ore type and a per-object glow value (MaterialPropertyBlock), not a new material for each bar.
- The 40-bar cap on flying bars stays as it is.
- **Check on the build:** ship a big burn and watch each zone fill to 14, then hide. Take bars by hand: the top slot goes first. An inserter on the shelf empties its zone. Siphons stealing from the shelf shrink the pile. The Alt counts always match `output`.
