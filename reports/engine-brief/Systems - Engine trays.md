# Systems: every mouth a tray (engine layout, round 9)

Systems Designer, 2026-12-02. Card `sys-engine-trays`. Pictures: `ArtSource/Board/Engine/trays_*.png`.

**Locked on sys-engine-layout:** the T2 2×3 output tray. The Pulpit lever is above it (`Systems - Engine layout options.md` §1d).

**The director's new ask:** "Can we make it that all 3 mouths are tray? 2 intake trays and 1 output tray? Or maybe 5?? 2 input (1 fuel / 1 ore), 3 output tray?"

## What an intake tray is
- **A shallow pit on the ground**, at the foot of the engine face. The engine pulls items out of it into the burn.
- **Typed:** a fuel tray takes coal only, and an ore tray takes raw ore only.
- **Wrong items** don't go in. A belt carrying them stops at the edge, and a hand feed is refused ("This tray takes ore"), so the engine never eats a mistake (engine objective 5).
- **You see how full it is:** the items lie in it. That replaces today's hidden hopper counter.
- **Capacity:**
  - The fuel tray holds the chamber: `fuel_tray_cap` 12.
  - The ore tray is the hopper: `ore_tray_cap` 24 + 12 per level.
  - A full tray stops its belts and inserters, as today.

**Three ways to fill it, all on the same tray (E):**

| How | What you do | Rate |
|---|---|---|
| **By hand** | stand at any edge of the tray, hold E: everything you carry of the right type pours in | instant (the whole carry) |
| **Belt** | a belt that ends pointing into any edge tile of the tray tips its items in | 6.5/s per belt |
| **Inserter** | an inserter on any edge tile, dropping into the tray | 1.1/s per inserter |

- **Edge tiles:** every tile touching the tray, except the side against the engine.
- **Hand feeding gets easier:** today you have to aim at a mouth tile; now you walk up to a 2×2 pit. That helps tutorial lessons 2 and 6.

## Three layouts (one side shown; every side is the same, rotated)
**Fixed on all of them:**
- the stair foot and its no-build apron at −8..−7 (the stair side);
- the Pulpit above the centre;
- fuel on the side without the stair.

**Offsets** are tiles from the side's centre.

| | **Y1: 3 trays** (2 in, 1 out) | **Y2: 5 trays** (2 in, 3 out) | **Y3: Troughs** (2 long in, 1 out) |
|---|---|---|---|
| Ore intake | 2×2 at −12..−11 | 2×2 at −12..−11 | 1×6 trough at −15..−10 |
| Output | 2×3 at −1..+1 (under the Pulpit) | 2×2 at −4..−3, **2×3 at −1..+1**, 2×2 at +3..+4 | 2×3 at −1..+1 |
| Fuel intake | 2×2 at +5..+6 | 2×2 at +8..+9 | 1×6 trough at +5..+10 |
| Intake edge tiles (inserters) | 6 per tray → **6.6/s** | 6 per tray → **6.6/s** | 8 per trough → **8.8/s** |
| Intake by belt | up to 3 belts per tray → **19.5/s** | same | up to 6 belts → 39/s |
| Output faces | 1 → 3 by upgrade: **6.5 → 19.5/s** | 1 (centre) → 3 trays open by upgrade, each 1 face: **6.5 → 19.5/s**, and up to **3 belts + 13 inserter tiles** | 1 → 3: 6.5 → 19.5/s |
| Look | clear: in, out, in | busy front, and the bars come out in three places | a long line of inserters, the Factorio smelter-row look |
| First 10 min | ✓ one pit for each job | ✓ same at the start (the side output trays are shut) | ~ the troughs are long, so it's less clear where to stand |
| What it adds | the simplest version that does what you asked | **room to grow, and later each output tray can take one bar type** (a "sorting" upgrade: iron left, copper right, the rest in the centre) | inserter rows: lots to build, and more chores |

## Against the rule: never a bottleneck
**What a side needs late:** about 3 items/s in and 3–6 bars/s out.

| | In: needed / possible | Out: needed / possible | Verdict |
|---|---|---|---|
| Y1 | 3 / 6.6 by inserter, 19.5 by belt | 6 / 19.5 | ✓ at least 2× everywhere |
| Y2 | 3 / 6.6, 19.5 | 6 / 19.5, plus sorting | ✓ at least 2×, and the most room left |
| Y3 | 3 / 8.8, 39 | 6 / 19.5 | ✓, but the extra intake is wasted |

**Inputs are never the limit with trays:** one belt into a tray is already 2× a late side's need.

## Systems' pick: Y2, opened in steps
1. **At the start it looks like Y1:** one fuel tray, one ore tray and the centre output, with the side output trays shut (covered by a grate). The tutorial is unchanged.
2. **Side output upgrade 1** opens one side tray, and **upgrade 2** opens the other. That's the director's "5".
3. **Later, a sorting upgrade:** each output tray can be set to take one bar type, or "any".
- It meets the rule at every stage, and it gives the factory a reason to grow around the engine.

## The Pulpit (unchanged)
- **The lever stays on the Pulpit**, above the centre output.
- **With Y2,** the two side output trays sit just outside the platform's edges (±3..4), with the stair slot further out at −8..−7. Nothing is under the stair.
- **The walk:** floor → lever stays about 15 m (4 s).
- **GM shape** (`GM - Trays, forecourt and smoke fronts v0.md` §1):
  - **Intakes:** sunk stone basins with iron rims and a carved mouth behind ("the Intake Basin").
  - **Outputs:** raised brass plates on a short plinth ("the Offering Plate").
  - **In and out differ at a glance**, and each shows its state: an empty basin means starving, full plates mean backed up.
- **Y2 with the GM's fork:** the Casting Wheel ramp forks through a rocking gate and drops one bar per plate in turn.
  - **Systems' rule for the gate:** it **skips a plate that is full or still shut**, so one jammed plate never stalls the engine.
  - With the sorting upgrade, the gate sends each bar type to its plate.
- **Positions stay as above:** the centre plate is under the Pulpit, and the side plates at ±3..4 are just outside its edges. They're reached from the front and the sides, and there's at least 3 m clear above.

## Keep clear in front of the face (GM §1, as build rules)
- **The gutter:** the side plates at ±3..4 sit beyond the 3 m Pulpit. The fork is a visible **brass gutter along the face at about 1 m up**, and bars roll along it out to the side plates. It's part of the face, not a building, so nothing is placed on it.
- **Basin mouths:** no building over an intake tray or its carved mouth (the edge tiles stay buildable, because inserters and belts go there).
- **The centre bay is kept low:** from offset −5 to +5, out to 4 tiles from the face, only belts, inserters, splitters and walls lower than the plates (about 0.5 m) can be built. The factory camera must always see the Casting Wheel's flip. Knob `centre_bay_low` 1 (half-width 5, depth 4).
- **The stair-foot apron:** no-build, as before.
- **The Gasket wall:** its gaps line up with the tray lanes, so belts pass straight through. The Level Designer places the wall and its gaps on the forecourt foundation (S2).

## The mouth table becomes a tray table (`Resources/Data/trays.csv`)
```
layout,id,role,offset,width,depth,opens_at,sort
Y1,ore1,ore,-12,2,2,0,
Y1,out,out,-1,3,2,0,any
Y1,fuel1,fuel,5,2,2,0,
Y2,ore1,ore,-12,2,2,0,
Y2,outL,out,-4,2,2,side_out_1,any
Y2,out,out,-1,3,2,0,any
Y2,outR,out,3,2,2,side_out_2,any
Y2,fuel1,fuel,8,2,2,0,
Y3,ore1,ore,-15,6,1,0,
Y3,out,out,-1,3,2,0,any
Y3,fuel1,fuel,5,6,1,0,
```
- `offset` is the tray's left tile.
- `width` is along the face, and `depth` is out from it.
- `sort` is set by the sorting upgrade: any, iron, copper, …

**Knobs:**
- `tray_layout` Y1/Y2/Y3 (default Y2);
- `fuel_tray_cap` 12 and `ore_tray_cap` 24 (+12 per level);
- `out_faces_start` 1 and `out_faces_max` 3 (per output tray);
- `tray_sort_upgrade` 0/1.

**Kept:**
- `stair_side`, `stair_apron` 2×3, `lever_pos` pulpit;
- the mouth-count knobs (`mouth_fuel_count` etc.) still work: each count adds a tray of that role, spaced by `mouth_range_min`/`max`. The director can try "2 ore trays" live.

**Gone:**
- single mouth tiles;
- `mouths.csv` (replaced by `trays.csv`).

## Tutorial (Systems - Tutorial series v1)
- **Lesson 2:** "Feed the engine past the line" becomes **"Fill the fuel tray and the ore tray"**. The trays fill visibly, and there's no gauge line to explain.
- **Lesson 10 (the inserter):** "Put an inserter at the engine's mouth" becomes **"Put an inserter beside the ore tray"**. Any edge tile works, so it can't be misplaced.
- **Player words (GM):** "fuel tray", "ore tray" and "bar tray". The Ancient names are the Intake Basin and the Offering Plate.

---
# Revise (director, 2026-12-02): symmetric, with stairs up from both sides
**The director's answer on sys-engine-trays:** Revise Y2. Five trays opened in steps is liked, but make it symmetric, and "the stairs can go up from both sides so it is also symmetric. Can we try?"

**Pictures:** `ArtSource/Board/Engine/sym_layouts.png`, `sym_stairs.png` and `sym_growth.png` (script `make_trays_sym.py`).

## Fixed in every option
- **Two stairs** climb inward inside the face, from feet at −8..−7 and +7..+8, to the one Pulpit (3.9 m) above the centre plate.
  - Each stair foot has its own 2×3 no-build apron.
  - The walk to the lever is about 15 m, 4 s walking or 2.7 s sprinting, from either foot.
- **The three bar plates** at −4..−3, −1..+1 and +3..+4, with the brass gutter at 1 m and the rocking gate. Unchanged.
- **Everything sits within tiles ±11** (the Level Designer's rule), inside the 24 m port at −12..+12 (locked with ld-court-r3, port B), so every belt runs straight out through the Gasket wall with 0.5 m spare.

## Three ways to make the intakes symmetric
| | Z1: mirrored shapes, typed | **Z2: twin basins (pick)** | Z3: both on both sides |
|---|---|---|---|
| Intakes | ore 2×2 at −11..−10, fuel 2×2 at +10..+11 | a **split 2×2 basin at each end**: fuel half inside (−10, +10), ore half outside (−11, +11), with an iron divider | fuel 1×2 at ±9 + ore 2×2 at −11..−10 / +10..+11 (the fuel basin touches the stair apron) |
| Trays | 5 | **5** | 7 |
| Symmetric? | the shape is, the colours aren't | **fully, including types** | fully |
| Feeding | coal always from the right, ore from the left | **coal and ore from either end** | from either end |
| Per type, per side, by inserter | 6.6/s | **3.3/s per half, at each end (6.6/s per type)** | 3.3/s fuel + 6.6/s ore at each end |
| By belt | 19.5/s | 13/s per half (2 belts) | similar |
| Need (late) | about 1.5/s per type | ✓ at least 4× | ✓ |
| Read at a glance | clear | clear: each half's pile shows its type | busy: 7 pits to tell apart |

## Systems' pick: Z2, twin basins, opened in steps
- **Capacity per side is unchanged:** each fuel half holds 6 (two halves make the chamber's 12), and each ore half holds 12 + 6 per level (two make the hopper's 24 + 12).
- **Wrong items stop at the half's edge,** as before. A belt carrying coal and ore on its two lanes can feed a basin from the front tile: the left lane tips into one half and the right lane into the other. One belt then feeds both types.
- **Steps:**
  1. **Start:** both basins and the centre plate open, and both stairs too.
  2. **Upgrade:** both side plates open together, to keep the symmetry.
  3. **The sorting upgrade.**
- **Tutorial:** lesson 2 reads "Fill the fuel and ore basins". Words stay "fuel tray / ore tray" (the halves); the GM may name the twin basin.

## trays.csv rows (added)
```
Z1,ore1,ore,-11,2,2,0,
Z1,outL,out,-4,2,2,side_out,any
Z1,out,out,-1,3,2,0,any
Z1,outR,out,3,2,2,side_out,any
Z1,fuel1,fuel,10,2,2,0,
Z2,inL,split,-11,2,2,0,
Z2,outL,out,-4,2,2,side_out,any
Z2,out,out,-1,3,2,0,any
Z2,outR,out,3,2,2,side_out,any
Z2,inR,split,10,2,2,0,
```
- **A new role, `split`:** the column nearer the centre is fuel, the outer column is ore.
- **New knobs:**
  - `stair_count` 2 (1 = the old single stair, `stair_side`);
  - `tray_layout` default Z2;
  - `split_fuel_cap` 6;
  - `split_ore_cap` 12 (+6 per level).

## Ring 0 with Z2 (for the Level Designer)
- **Inner pair on each basin's line at about 16 m:** with Z2, each end takes both types, so make each inner pair **coal + iron**, one of each.
  - One two-lane belt then carries coal on the inner lane and iron on the outer lane straight in. Each lane tips into its own half of the twin basin.
- **Outer pair at ±24, about 19 m (copper | iron):** unchanged.
- **If the director picks Z1,** the Level Designer's own version stands: coal on the fuel side and iron on the ore side.

---
# LOCKED: Z2 twin basins (director, 2026-12-02, sys-engine-trays-sym). Coder build sheet
**When:** build after the tutorial is tested. Until then the tutorial runs on today's mouths, with the fallback text.

## Positions, per face (tiles from the face centre; every face the same, rotated)
| id | role | tiles (along the face) | size (along × out) | opens | notes |
|---|---|---|---|---|---|
| inL | split | −11..−10 | 2×2 | start | fuel half = the inner column (−10), ore half = the outer column (−11) |
| outL | out | −4..−3 | 2×2 | `side_out` upgrade | raised brass plate |
| out | out | −1..+1 | 3×2 | start | under the Pulpit |
| outR | out | +3..+4 | 2×2 | `side_out` upgrade | opens with outL (one upgrade, so it stays symmetric) |
| inR | split | +10..+11 | 2×2 | start | fuel half = inner (+10), ore half = outer (+11) |
| stairL | stair foot | −8..−7 | 2×3 apron, no-build | start | climbs inward inside the face to the Pulpit |
| stairR | stair foot | +7..+8 | 2×3 apron, no-build | start | mirror |
| bay | low zone | −5..+5, 4 tiles out | — | always | only belts, inserters, splitters and walls (≤ 0.5 m) |

**Everything sits within ±11.5 m,** inside the 24 m port (±12 m).

## trays.csv (Z2)
```
layout,id,role,offset,width,depth,opens_at,sort
Z2,inL,split,-11,2,2,0,
Z2,outL,out,-4,2,2,side_out,any
Z2,out,out,-1,3,2,0,any
Z2,outR,out,3,2,2,side_out,any
Z2,inR,split,10,2,2,0,
```
**`split`:** the column nearer the face centre is fuel, the other column is ore.

**Each half:**
- takes only its type; wrong items stop at the edge;
- belt or inserter on any edge tile of that half (front, outer side), or hand E;
- **a two-lane belt into the front edge:** each lane tips into the half it faces.

## Opening order
1. **Start:** inL, inR, the centre plate, and both stairs.
2. **Upgrade `side_out`:** outL + outR together. The output goes from 6.5 to 19.5 bars/s per face.
3. **Upgrade `tray_sort`:** each plate can be set to one bar type or "any". The gate routes to it, and skips a plate that is full or shut.

## Knobs
| Knob | Value | Notes |
|---|---|---|
| `tray_layout` | Z2 | Y1/Y2/Z1/Z3 stay as test settings |
| `split_fuel_cap` | 6 per half | two halves = the 12 chamber |
| `split_ore_cap` | 12 per half, +6 per level | two halves = the 24 + 12 hopper |
| `out_faces_start` | 1 | |
| `out_faces_max` | 3 | |
| `tray_sort_upgrade` | 1 | |
| `stair_count` | 2 | 1 = the old single stair |
| `stair_apron` | 2×3 | |
| `pulpit_h` | 3.9 m | |
| `lever_use_r` | 1.5 | |
| `centre_bay_low` | 1 | half-width 5, depth 4, max height 0.5 m |

- **The gate** drops one bar per open plate in turn, and skips a plate that is full or shut.
- **The brass gutter** at 1 m is part of the face, not a building.

## Pass check
- **The walk:** from either stair foot to the lever in about 4 s at walk speed.
- **No bottleneck:** a bot with 1 belt per half and 3 plates open is never limited by the trays (per type per face, at least 2× the late need).
- **Tutorial lesson 2** reads "Fill the fuel and ore basins". Any half can be fed by hand.
