# Systems: engine layout options (engine brief, step 2a)

Systems Designer, 2026-12-01. Card `sys-engine-layout`. Pictures: `ArtSource/Board/Engine/layout_*.png`.

**The director's answers on the engine objectives** (Locked row eng-objectives):
- **A.** The output owns the centre. That changes how the game plays, so it's **decided by play first, before the shape**. Ore patches sit a bit further from the engine, so the map likely grows.
- **B.** A few fixed mouths per side. Where they go is open.
- **C.** The 2× footprint is only a fallback. The working size is the 1.5× pyramid: **47 × 47 tiles** (R = 23, edge at ±23.5).
- **D.** At 0% integrity every building stops until it's mended.
- **E.** Hand feeding uses the same mouths.

**This doc makes every option a setting**, so the Coder's test bed can switch between them and the director picks by playing.

## 1. Mouths and output per side (3 options)
**All three share these rules:**
- Every side has the same layout, rotated.
- The output is the centre tile of the side (A).
- An input mouth takes items from a hand, a belt end or an inserter (E).
- A **fuel** mouth takes coal; an **ore** mouth takes raw ore; an **any** mouth takes both.
- **Offsets** count tiles along the side from its centre (negative is to the left as you face the engine).

| | **M1: Centre bay** (Systems' pick to start) | **M2: Spread** | **M3: Corners in, centre out** |
|---|---|---|---|
| The mouths | fuel −2, **out 0**, ore +2 (3 tiles in a 5-tile bay) | fuel −8, **out 0**, ore +8; upgrades open any ±16 | any −20, **out 0**, any +20 |
| Why | One place per side: you feed and collect standing still. The clearest read. | Room between the mouths for inserters, chests and a splitter. Upgrades add mouths you can see. | The inputs sit where belts arrive round the engine; the centre stays clear for the output. |
| First 10 min and tutorial | Best. Lessons 2–5 happen on one spot; lesson 10 (the inserter) has one obvious tile. | Good. About 8 m between feeding and bars, a short walk. | Poor. 20 m between feed and bars, and the first belt must reach a corner. Lesson 9 is longer. |
| Belt layouts it invites | **A spine:** two input belts run beside the output belt, one gap tile apart. Compact but crowded; a jam blocks all three. | **A fork:** inputs come in from both flanks, the output goes straight out. Easy to read, a little long. | **A ring:** a belt round the engine feeds the corners of two sides at once. Factorio-like, and it lets you play with routing. |
| Throughput room (objective 6) | 2 input mouths per side; growth comes from a faster burn only | 2 → 4 input mouths per side as you upgrade | 2 per side, shared with the next side's ring |
| Risk | Crowded at 3 tiles: inserters and belts fight for space | A side needs 33 tiles of clear frontage | A ring belt is a big target for raiders, and a breakage stops 2 sides |

**The mouth table** (`Resources/Data/mouths.csv`: one row per mouth; the side layout rotates to all 4 sides):

```
layout,offset,role,opens_at
M1,-2,fuel,0
M1,0,out,0
M1,2,ore,0
M2,-8,fuel,0
M2,0,out,0
M2,8,ore,0
M2,-16,any,side_up_1
M2,16,any,side_up_2
M3,-20,any,0
M3,0,out,0
M3,20,any,0
```
- Knob `mouth_layout`: M1, M2 or M3.
- `opens_at`: 0, or the upgrade that opens the mouth.
- A mouth is one tile on the edge ring (the tile just outside the engine). Belts and inserters go on that tile or point into it.
- Mouth tiles light up while you hold a belt or an inserter (lesson 10's hint).

## 2. Ore patch distance and spawn (3 options)
**Distances are from the engine edge**, in tiles, at 1.5× (edge ±23.5).

**Today**, at 1×:
- the map is 120 × 120 m;
- starter veins are 5–15 tiles out, big veins about 21, far veins 30–35, all on the south side;
- the rich veins sit behind the sealed sides.

| | **O1: Close** (today's spacing) | **O2: A bit further** (Systems' pick, the director's direction) | **O3: One starter close, the rest far** |
|---|---|---|---|
| Ring 0 (starter, 2×2) | 8–14 | **14–20** | one coal + one iron pair at 10; the rest of ring 0 at 30 |
| Ring 1 (big, 3×3) | 20–26 | **30–38** | 40–48 |
| Ring 2 (far, 3×3) | 30–38 | **45–55** | 60–72 |
| Sealed-side rich veins | 6–20 past the edge | 10–30 | 15–40 |
| **Map size** (`map_half_m`) | 160 × 160 (±80) | **224 × 224 (±112)** | 256 × 256 (±128) |
| Why | Small and fast. Everything is in view from the engine. | Hand carrying hurts enough that the belt is a relief (Factorio's ladder), while the starter stays in sight. | The tutorial stays close, then the real game opens: long belts, a main bus, outposts. |
| First 10 min and tutorial | Fastest. First belt 8–14 tiles (start with 20 belts in the pile). Hand carrying barely hurts, so the belt lesson is weak. | Lesson 6 walk is 14–20 m (about 3 s). First belt 15–20 tiles: **raise the belt unlock to 30 belts**. The pain shows, and then the belt fixes it. | Lessons 1–12 are the same as O1. Then the second vein is 30 m away, a big jump around 10 min. |
| Belt layouts it invites | Short spokes straight from each vein to a mouth | Spokes from ring 0; by hour 1, **a trunk belt** from ring 1 that splits to the mouths | **A main bus** and outposts; long lines to guard in raids |
| Raids | Short lines: you can see most of your base and defend it | Medium: the break-in marker matters | Long: belts far from the engine get cut. Hardcore, and maybe too much early |

**The spawn rule (all options):**
- Ring 0 always has 1 coal, 2 iron and 1 copper within the ring's distance, on the side that opens first.
- Each vein jitters ±2 tiles.
- No vein is ever placed on a mouth's line out to 6 tiles (keep the belt corridors clear).

**Knobs:**
- `ore_ring0_min_m` / `ore_ring0_max_m`
- `ore_ring1_min_m` / `ore_ring1_max_m`
- `ore_ring2_min_m` / `ore_ring2_max_m`
- `ore_starter_pair_m` (O3 only, −1 = off)
- `map_half_m`
- `vein_corridor_clear_m` 6
- `start_belts` (20 for O1, 30 for O2 and O3)

**One preset knob** `ore_layout` (O1, O2 or O3) fills these.

## 3. What scales with the choice (for the Coder)
- **The power field** (`Power.BaseReach` 24, +8 per stage): it must reach the whole of ring 0. At 1.5× with O2, ring 0 ends about 44 m from the centre, so make it a knob, `field_base_m`, with these values:
  - O1: about 40;
  - O2: about 46;
  - O3: about 36, for the starter pair only.
- **The raid spawn distance:** raiders spawn just past ring 2, so walk-in times grow with the map. The surge pacing (Director) counts from the moment they spawn, so it doesn't change.
- **The bot** (`BotPlayer`): its vein and chest positions must read the knobs, not constants.
- `engine_scale` 1.5 (2.0 only as a fallback, C).

## 4. How to test (the director plays, decides by feel)
- **9 combinations is too many for a playtest.** Play **M1, M2 and M3 with O2**, then **O1, O2 and O3 with the winning mouths**. That's 5 sessions of 10 min each, from a fresh save.
- **For each session, note:**
  - first ship;
  - first belt;
  - the time you spent walking between feeding and bars;
  - whether belts crossed;
  - whether the first raid reached a belt.
- The bot also runs each of the 5 for 30 min. Pass bands are as First 10 minutes v1: first belt by about 5:00, first attack 8–12 min.

## Open (for after the pick)
- The mend action for D (a "jump start"): Systems + GM, later.
- If M2 wins: which upgrades open ±16.
