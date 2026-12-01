# Systems: engine layout options (engine brief, step 2a)

Systems Designer, 2026-12-01. Card `sys-engine-layout` (v2 after the round 8 revise). Pictures: `ArtSource/Board/Engine/layout_*.png`.

**The director's answers on the engine objectives** (Locked row eng-objectives):
- **A.** The output owns the centre. That changes how the game plays, so it's **decided by play first, before the shape**. Ore patches sit a bit further from the engine, so the map likely grows.
- **B.** A few fixed mouths per side. Where they go is open.
- **C.** The 2× footprint is only a fallback. The working size is the 1.5× pyramid: **47 × 47 tiles** (R = 23, edge at ±23.5).
- **D.** At 0% integrity every building stops until it's mended.
- **E.** Hand feeding uses the same mouths.

**This doc makes every option a setting**, so the Coder's test bed can switch between them and the director picks by playing.

## 1. Mouths and output per side (v2, round 8 revision)
**The director (round 8, "revise"):**
> "add setting where I can increase number of mouth per type. And where those range of mouths are. I think for game like factorio when the factory scale, we wouldn't want the player to feel the bottleneck came from the engine because we can only output 1 line only. What do you think? Or should it be like a bigger tray, like 2x3, 3 trays in front of the engine? And where is the lever if the output line is right in the center?"

The v1 presets (M1, M2, M3) are replaced by free settings. Every side still has the same layout, rotated. Hand, belt and inserter all use the same mouths (E).

### 1a. The numbers (from today's code)
| Thing | Rate |
|---|---|
| A belt (2.2 tiles/s, items 0.34 tiles apart) | **about 6.5 items/s** (fast belts about 13) |
| An inserter (0.9 s per item) | **about 1.1 items/s** |
| Ore + fuel in, per side (engine objective 6) | stage 1: 0.7/s → late: 3/s |
| Bars out, per side (ore in × the forge multiplier, ×0.5 to about ×2 with skill and heat) | stage 1: 0.35–0.7/s → **late: 3–6/s** |
| Bars out, whole engine late (4 sides) | **12–24/s**: 2–4 full belts |

### 1b. Input mouths: count and range as settings
| Knob | Default | Range | What it does |
|---|---|---|---|
| `mouth_fuel_count` | 1 | 1–4 | coal mouths per side |
| `mouth_ore_count` | 2 | 1–6 | ore mouths per side |
| `mouth_any_count` | 0 | 0–4 | mouths that take both |
| `mouth_range_min` / `mouth_range_max` | 5 / 15 (10 / 15 on the stair side, see 1d) | 0–23 | where the input mouths sit, in tiles from the side's centre. They spread evenly and mirror left and right |
| `mouth_order` | `fuel_inner` | `fuel_inner`, `ore_inner`, `alternate` | which type sits nearest the centre |
| `mouths_grow` | 1 | 0/1 | 1 = the side starts with 1 fuel + 1 ore mouth; the side upgrades open the rest, up to the counts |

- **What a side needs:** at 3 items/s late, a side is fed by 1 belt straight into a mouth (6.5/s) or by 3 inserters (3.3/s). So 2 ore + 1 fuel covers belt feeding. Inserter-heavy players want 4–6.
- `mouths.csv` stays as an optional override: hand-placed mouths for a test.
- Mouth tiles light up while you hold a belt or an inserter.

### 1c. Output: never the bottleneck
**Systems' view:**
- The director is right.
- In Factorio, smelting is many small furnaces, so the output is as wide as you build it.
- Our engine is one huge building. If each side gives out one tile, the whole factory funnels through 4 lines, and late game that's exactly the "the engine is holding me back" feeling.
- Early on, though, one clear spot is what the tutorial needs.
- **So the output should start small and grow faster than the input.**
- **The rule:** at every stage, a side's output capacity is **at least 2× its bars per second**.

| | **T1: One tile** | **T2: A 2×3 tray, faces open with upgrades** (Systems' pick) | **T3: 3 trays, sorted by bar type** | **T4: More output tiles open with upgrades** |
|---|---|---|---|---|
| What it is | today's single output tile at the centre | a 3-wide, 2-deep casting tray at the centre. Bars land anywhere on it. Any belt touching an **open face** gets bars pushed onto it; inserters can take from any edge | three 1×2 trays, left/centre/right: iron, copper, other. Each pushes onto its own belt | 1 tile at first, then 2 and 3 more output tiles along the side as upgrades |
| Capacity per side | 1 belt: **6.5/s**; with inserters: 3 around it, **3.3/s** | 7 edge tiles: **1 face (6.5/s) → 3 faces (19.5/s)**; inserters up to **7.7/s** | 3 belts: **19.5/s** | 1 → 3 belts: 6.5 → **19.5/s** |
| Versus late bars (3–6/s) | ✗ only just enough on a belt, short with inserters | ✓ always 2× ahead | ✓ | ✓ |
| First 10 min and tutorial | ✓ one spot | ✓ a big, clear target to collect from by hand. 1 face at the start = one spot | ~ three spots and the sorting explained early | ✓ one spot |
| What the factory does | everything leaves on one belt | split the bars your way: one face to the bus, one to an outpost | the engine sorts for you, so there's no sorting puzzle (easier) | outputs spread along the side and cross the inputs |
| Risk | the bottleneck the director named | the tray takes 3 tiles of frontage in front of the lever (see 1d) | gives away the sorting game | outputs and inputs mix along the side |

**Knobs for the output:**
- `out_layout`: T1, T2, T3 or T4;
- `tray_w` 3, `tray_d` 2;
- `out_faces_start` 1, `out_faces_max` 3. Faces open on the side upgrades, front centre first, then the two sides;
- `out_sort_by_type` (T3: 0/1);
- `tray_cap` 40 (today's bar tray). A full tray pauses intake, as today.

**Systems' pick: T2.**
- It starts as one spot (tutorial lesson 5: "Ship the burn, then pick up the bars"), and it grows to 3 belts per side, so late output is 19.5/s against 3–6/s of bars.
- The engine is never the bottleneck. T3's free sorting can stay a later upgrade ("sorting tray"), not the default.

### 1d. The lever: a walk-up station (locked) and the path to it
**Locked (director, round 8):** "I like the idea that we walk up into the engine just for the lever." The GM's placement is in `GM - Lever position.md`, v2: the Stroke Pulpit. **The Pulpit is the recommended lever** (it's close to L1, the bridge). L2 (beside the tray) and L3 (split tray) stay as test-bed alternates: `lever_pos` = `pulpit` (default) / `beside` / `split`.

**What the GM placed:**
- **Platform:** 3 × 3 m at the top of step 1, about 3.9 m up, set 2 m back into the face, right above the output.
- **Facing:** you face into the engine: the flywheel ahead, the Casting Wheel below you.
- **Underneath:** the platform's underside is open, with at least 3 m clear.
- **Stair:** one straight stair (1.5 m wide, 0.2 m rise, 0.3 m tread), cut into the step face along the side away from the fuel mouth. It's the same on all 4 sides and never scales.

**How the stair fits the ground grid (Systems):**
- **The stair runs along the face**, inside the engine's footprint. It takes no ground tiles except its foot.
- **20 steps × 0.3 m = 6 m of stair.** It rises from the platform's edge (offset −1.5) to the **foot at offset −7 to −8**, on the stair side.
- **The stair apron:** the 2 tiles in front of the foot, 3 tiles out, are a **no-build zone** (`stair_apron` 2×3, drawn as a hatched patch). That keeps one clear lane from the factory floor to the stair, so no belt or mouth ever cuts the walk.
- **Mouths on the stair side** start past the apron: `mouth_range_min` on that side is raised to **10**, automatically (`stair_clear_to` 10). The other side keeps 5.
- **The fuel mouth goes on the side without the stair.**
- **New defaults per side:**
  - fuel at +5, ore at +10 and −11;
  - upgrades open ore at ±15;
  - the stair foot at −7..−8;
  - the tray at −1..+1;
  - the T2 side faces at ±2.
- **The output belts** leave straight out from the tray, under the open platform edge. Nothing runs along the face.

**The walk, from the factory floor (walk 4.5 m/s, sprint 6.75, stairs at about 70% speed):**

| Leg | Distance | Walk | Sprint |
|---|---|---|---|
| Tray front → stair foot | about 8 m | 1.8 s | 1.2 s |
| Stair, 20 steps | 6 m along, 3.9 m up | 1.9 s | 1.3 s |
| Platform → the lever | 1.5 m | 0.3 s | 0.2 s |
| **Floor (tray) → lever** | **about 15 m** | **about 4 s** | **about 2.7 s** |

**What the walk does to the rhythm:**
- **Rev and shift happen only on the platform.** SPACE (rev) works within `lever_use_r` 1.5 m of the lever. The F glide starts when you step onto the platform and ends behind and above it, looking over the lever into the bay (GM). Today you can rev from anywhere near the engine; that ends.
- **A burn has a shape now:**
  1. load the mouths on the ground;
  2. walk up (4 s);
  3. ignite and shift;
  4. walk down (3 s) to collect the bars.

  At tier 0 a full chamber lasts about 30 s (`burn_eat_s` 2.5 × 12), so the 7 s round trip is a beat, not a chore.
- **Hand feeding during a burn means leaving the lever.** The ramp can't be paused, so you either stay and shift, or run down and feed. That's a real choice, and it's why belts and inserters (lessons 9–10) feel like relief. The combo arm (Q) is loaded on the ground before you climb.
- **In a raid:** the lever is about 2.7 s at a sprint from the tray. A strike costs you that run plus the climb, which fits the risk. The platform is a raised spot with one way up (GM): a place to fight from, and a trap.
- **Tutorial changes:**
  - Lesson 3: "Climb to the lever, crank the engine awake."
  - Lesson 5: "walk down and pick up the bars."
  - Both lessons get 5 s more.

**Knobs:**
- `pulpit_h` (= step 1), `pulpit_setback_m` 2, `stair_side` (away from fuel);
- `stair_apron` 2×3, `stair_clear_to` 10;
- `lever_use_r` 1.5;
- `lever_pos` pulpit / beside / split.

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
**The Coder builds the 1.5× outline and the ore and map knobs first.** The mouth and output part waits for the pick on this card.

**A test-bed panel** (F-key debug), so the director can change the settings live in one save:
- mouth counts per type, `mouth_range_min`/`max`, `mouth_order`;
- `out_layout`, `out_faces_start`;
- the pulpit knobs (`pulpit_setback_m`, `stair_side`, `lever_use_r`);
- `ore_layout` (needs a fresh map).

**Suggested sessions (10 min each, fresh save):**
1. the defaults: T2 tray, 1 fuel + 2 ore mouths at 5–15, O2;
2. the same with T1, to feel the one-line limit at a late-stage save (see below);
3. the same with T3;
4. and 5. the best output with O1, then with O3.

**A late save** (stage 3, 4 sides open, 3 drills per vein) lets the director feel the bottleneck in session 2 without playing 2 hours.

**Note each time:** first ship, first belt, walking between feeding and bars, whether belts crossed or jammed, and whether the output kept up.

The bot also runs each session for 30 min. Pass bands are as First 10 minutes v1.

## Open (for after the pick)
- The mend action for D (a "jump start"): Systems + GM, later.
- Which side upgrades open which mouths and tray faces (the tier list).
