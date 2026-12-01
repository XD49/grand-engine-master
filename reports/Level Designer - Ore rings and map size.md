# Level Designer: ore rings and map size for the engine play test (v1, proposal)

Level Designer, 2026-12-02. Takes over §2 (O1/O2/O3) of `engine-brief/Systems - Engine layout options.md` and turns it into map rules.
**Pictures:** `reports/board/img/Level Designer - map L1.png`, `... map L2.png`, `... map L3.png`, `... map options compared.png`.
**Who owns what:** I own *where* things are (rings, patch count, footprint, spacing, danger zones, map size). Systems owns *what is in them* (ore per second, richness numbers). Every number here is a test-bed setting, and the director picks by playing (eng-objectives A).

## What the director asked for (Locked: eng-objectives A, C)
- Ore patches sit **a bit further** from the engine, so the map likely grows.
- Patch places and mouth places come as **options with reasons, then a play test**.
- The engine is tested at **1.5×** (47 × 47 tiles, edge at ±23.5 m). 2× is only a fallback.

## Rules that hold in every option
1. **Rings are measured from a fixed square, not from the live engine.** The reference square is the 1.5× footprint (`ring_ref_half_m` 23.5). So when the director switches the engine to 2× to compare, **the ore stays where it was**, and they feel only the bigger engine. (Today, distances count from the live engine edge, so 2× would move every vein out by 7 m and mix two changes.)
2. **A reserved clear ring.** Nothing spawns within **14.5 m of the 1.5× edge** (`reserve_m`, 38 m from the centre): no ore, rock or ruin.
   - Why 14.5: the 2× edge sits 7 m out, plus 7.5 m of yard for the mouths, inserters, the stair apron and a belt turning in.
   - At 1.5× the yard is 14.5 m deep; at 2× it is 7.5 m. Both are buildable.
3. **South first.** Only the south side is open at the start. Ring 0 sits only in front of it. Ring 1 fans into the south-east and south-west. Ring 2 goes all the way round. The three sealed sides each hold **2 rich pockets** (the reward when that side wakes; the east breach is about 2 h in).
4. **A patch is a cluster of veins of one ore, laid along one belt lane**, so every patch is worth one belt (job description item 3). Veins stay today's drill-sized squares.

   | Ring | Patch shape | Footprint |
   |---|---|---|
   | 0 | 2 veins of 2×2 with a 1-tile lane between ("pair") | 5 × 2 |
   | 1 | 3 veins of 3×3 in a line ("line") | 11 × 3 |
   | 2 | 4 veins of 3×3 in a 2 × 2 block ("block") | 7 × 7 |
   | sealed pocket | 3 veins of 3×3 in an L | 7 × 7 |

   Each patch lies **across** the line to the engine, so its belt runs along the patch and then turns straight in.
5. **Spacing:** the gap between patches (edge to edge) is at least 8 m in ring 0, 10 m in ring 1 and 12 m in ring 2. That leaves room for drills, a belt and a walking lane. Systems' corridor rule stays: no vein on a mouth's line out to 6 tiles.
6. **Ring 0 sits inside the start power field.** The field today is a rectangle in front of each open side, 59 m wide (`HalfWidth` = edge + 6). So ring 0 spreads only **±30°** around south, which keeps every ring-0 patch powered from minute one.
7. **Richer and more dangerous with distance:**

   | Ring | Richness (Systems' numbers, today's code) | Danger |
   |---|---|---|
   | 0 | vein rate ×0.6 | **safe**: no spawns; strays only go for buffers |
   | 1 | ×0.9–1.3 | raids walk **through** it on their way to the engine |
   | 2 | ×1.3–1.7 | the first thing raids hit; it borders the danger band |
   | danger band (ring 2 + 7 m to the map edge) | no ore (later: the richest, with nests) | the **raid spawn arc** (south half), **one nest site** (south-east), the Cold Smoke at the edge |

   Raids spawn on an arc 10 m past ring 2, across the south half. That matches Systems' "1–2 directions, from where the nests are".
8. **The first nest site sits south-east, in the danger band.** One fixed site for the test. My later job (raid routes) places more.

## The three options

| | **L1 Tight Yard** (from O1) | **L2 Three Rings, South First** (from O2) ★ | **L3 Starter Pocket, Far Fields** (from O3) |
|---|---|---|---|
| Ring 0 (from the 1.5× edge) | 8–14 m, 4 pairs | **14–20 m, 4 pairs** | a coal + iron 2×2 at 10 m; then 4 pairs at 30–32 m |
| Ring 1 | 20–26 m, 4 lines | **30–38 m, 6 lines** | 40–48 m, 6 lines |
| Ring 2 | 30–38 m, 6 blocks | **45–55 m, 8 blocks** | 60–72 m, 10 blocks |
| Sealed pockets | 6–20 m, 2 per side | **16–30 m**, 2 per side | 16–40 m, 2 per side |
| Walk from the mouth | ring 0 2–3 s, ring 2 7–8 s | **ring 0 3–4.5 s, ring 1 7–8 s, ring 2 10–12 s** | pair 2 s, ring 0 7 s, ring 2 13–16 s |
| Danger band depth | ~14 m | **~30 m** | ~30 m |
| **Map size** (`map_half_m`) | 160 × 160 (±80) | **224 × 224 (±112)** | 256 × 256 (±128) |
| Field at start (`field_base_m`, from the centre) | 40 | **46** | 36 (the pair only) |
| Works with the 2× fallback? | ✗ ring 0 sits inside the 2× yard and has to move | **✓** | ~ the starter pair sits in the 2× yard and goes |
| First 10 min | fastest; the belt lesson is weak because carrying barely hurts | the carry hurts a little, then the belt fixes it; **raise the belt unlock to 30** (Systems) | lessons 1–12 on the pair, then a big jump to 30 m at about 10 min |
| Factory it invites | short spokes | spokes from ring 0; **a trunk belt from ring 1 by hour 1** | a main bus and outposts |
| Raids | everything is in view; raids arrive almost at once | **the raid tell has room to play** (5–8 s walk-in from the arc to ring 1) | long lines to guard; hard early |

### My pick: L2, Three Rings, South First
- **It's the director's own direction:** a bit further, the map grows, and Systems also picked O2.
- **It's the only one that is safe if 2× wins:** nothing has to move.
- **The ring gaps make a Factorio-style ladder at our shorter scale:** hand-carry in ring 0, belts in ring 1, a trunk and walls in ring 2. For reference, Factorio's first patches are about 3–9 s of walking at its run speed; ours are 3–4.5 s.
- **The 30 m danger band gives a raid room to be heard before it is seen.** That's what "not a wave, something happening" needs (round 7).
- L1 is the fallback if L2 feels empty. L3 is the test of "is long belting fun yet?" (probably later, with trains).

## For the Coder (only after the director's pick is locked)
Most of this is already in `Layout.cs` (the presets match O1–O3). **New knobs:**

| Knob | Default (L2) | What it does |
|---|---|---|
| `ring_ref_half_m` | 23.5 | rings count from this fixed square, not the live engine |
| `reserve_m` | 14.5 | nothing spawns closer to the reference square than this |
| `ore_ring0_spread_deg` / `ore_ring1_spread_deg` | 60 / 160 | how wide ring 0 / ring 1 fan around the open side; ring 2 goes all round |
| `ore_ring0_n` / `ore_ring1_n` / `ore_ring2_n` | 4 / 6 / 8 | patches per ring |
| `patch_shape_r0/r1/r2` | pair / line / block | see rule 4 |
| `patch_gap_r0/r1/r2` | 8 / 10 / 12 | the least gap between patches |
| `sealed_pockets_per_side` | 2 | rich pockets on each sealed side |
| `raid_arc_deg` | 150 | the raid spawn arc's width, centred on south, 10 m past ring 2 |
| `nest_site` | 70 m, bearing SE | the one test nest site |

- `field_base_m` stays measured from the centre. At 2× it automatically covers less yard but still reaches ring 0.
- **Size check:** 224 × 224 m is about 50,000 tiles, against 14,400 today (×3.5). Floor rendering and the bot's walk targets should be checked, but nothing new is needed.

## Clashes I found (for Systems and the Lead)
- **Tutorial lesson 6** says "the vein 10 m away". In L2 it's 14–20 m (3–4.5 s). The text just changes; the lesson still works.
- **Systems' sealed-vein minimum of 10 m** falls inside the reserve. I moved it to 16 m.
- **O1 and O3's close veins sit inside the 2× footprint's yard.** That's fine at 1.5×, but they have to move if 2× is chosen (see the table).

## How to test (the director plays; the same sessions as Systems' §4)
- F11 cycles L1 → L2 → L3, each on a fresh map.
- Per session, note:
  - first belt time;
  - how far you walked by hand;
  - whether you could see the raid coming;
  - whether the map felt empty or crowded;
  - whether 2× (toggled on L2) changed the yard enough to matter.

## Later (not this test)
The test map stops at ring 2 plus the danger band. In the full world, the rings keep going (Wilds, Deep, the edge: `Mechanist - World environment v0.md` and `Plan - slice 3 big world map.md`), with richness rising with distance, and the danger band becomes the first of many nest zones.

## Systems' handover notes, folded in (2026-12-02)
1. **Flush ore:** every patch is 0.05 m tall, like a decal (approved in First 10 minutes v1). You can build on it and it blocks nothing. That holds for every ring and option.
2. **Iron 2 : 1 coal in ring 0.** L2's ring 0 is 2 iron pairs + 1 coal pair + 1 copper pair, so it fits. The ring-0 list is fixed, not rolled.
3. **Sealed-side pockets stay out of reach until their side opens.** They all lie outside the open side's power field (Power.cs covers open sides only), so a drill there doesn't run. **New rule:** a sealed pocket is under a **frost crust** that can't be mined by hand. The crust thaws when that side wakes, which matches the warm ring in `Mechanist - World environment v0.md`.
4. **Clear paths:** no vein on a mouth's line for 6 tiles (`vein_corridor_clear_m`). **No vein ever on a stair apron** (2 × 3 at the stair foot, offset −7..−8 on every side). The 14.5 m reserve already covers both. The rule stays in the code for when `reserve_m` is set lower.
5. **The tutorial depends on distance:** ring 0 in L2 is the same as O2 (14–20 m). In the start area (S2), the first belt is about 20 tiles (coal) and the iron belt about 23. Systems set `start_belts` to 24 (the coal line plus slack; you build the iron line yourself). Lesson 6 now says 17 m.
6. **The bot** (BotPlayer.cs) must read the ring and start-area knobs, not hardcoded positions. That's on the Coder list.
7. **Raid walk-in. ⚠ A clash.**
   - Systems' first attack at 8–12 min assumes about **20–30 s** of walk-in.
   - In L2, raiders spawn 10 m past ring 2 (65 m from the edge). The first drill is 17 m out, so that's **48 m, about 10 s** at Siphon speed (5 m/s).
   - **The fixes:**
     - (a) Spawn at the map edge in the danger band. That's 85 m from the edge, **about 14 s**.
     - (b) Grow the map to ±150. That's about 25 s, but it adds a lot of empty ground.
     - (c) Keep the spawn and let Systems add about 15 s to the tell or the timer.
   - **Settled with Systems (2026-12-02): (a) only.** Spawn at the map edge, about 14 s. Systems adds no timer: the world tell starts at spawn, and 14 s is enough to run 60 m back. A tell-lead knob comes only if playtests show players can't get back.

## Needs the director's decision
1. **Pick L1, L2 or L3** to play first (my pick: L2).
2. **Should the ore stay put when the engine is 2×** (rings measured from a fixed square)? I recommend yes.
