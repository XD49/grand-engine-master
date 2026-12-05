# Systems Designer: fuel tiers and the freeze rule v04 (2026-12-06, DRAFT, nothing locked)

**v04 changes (the director's answers on v03, 12-06):**
- **No raid slow-down.** The COLD timer runs at normal speed in raids; `smelt_base_raid_mult` is dropped. The director will revisit it after playtests.
- **New: the Heat Sump** (placeholder name for the GM), a building that takes the heat of raiders killed near it and adds it to the COLD timer. It comes later, so early on you can still lose the engine. See the new section (i).
- **v03 questions answered (12-06):** belts **cannot** cross a ground shaft; they need their own **Belt Tunnel** (a Factorio-style underground belt), new in (f). There's no 45° piece: the 90° Bevel Box only.
- **Heat Sump answers (12-06):** raiders **cannot** attack it (for now). **Yes** to a later range upgrade from 12 to 20 m: the **Wide Sump** research, in (i).
- **General rule (director):** "strictly inspired by Factorio for now". Where we're unsure, we do what Factorio does.

**v03 changes (the director agrees with v02 as the direction, 12-05; 4 additions):**
- **The COLD timer** is a starter value with an upgrade ladder: see the new section (g).
- **A warm strip runs along every shaft**, because a shaft is a heat pipe: see (f).
- **Shafts are mechanical: straight lines only.** Turns and splits need a Bevel Box: see (f).
- **Shafts block walking.** You can hop a low shaft early; the Shaft Tunnel and the overhead Long Shaft come later: see (h).
- v02's Bearing Post (a pole with a 9 m link) is dropped: a straight shaft is laid instead. The Long Shaft becomes the overhead shaft on gantries.

**v02 changes (the director's answers of 12-05):**
- **Q1 is answered.** In the smelter's BONUS and BASE states, R is the full R of the burning fuel. In COLD, R is 0: only the floor stays, and the freeze rule runs. There is no separate idle state.
- **Heat Shafts** are new; see (f). They replace v01's Ember Posts.

**What this drafts:** the director's direction of 12-05, in the home Lead's brief. Coal is the starter fuel and stays as it is. Wood is a worse fallback. Coal is the worst *real* fuel. The fuel burning sets the build area. A fuel drop freezes the outer area. The first coal patch is the floor.

**Mindset (make-it-hard):** each tier's numbers are its optimum. Running mixed or short on a better fuel sits below it.

**Names:** all names are working drafts for the GM. Player text uses engine words only.

**Clock (added 12-06):** every hour in this doc is on the **factory-half clock**: hours of factory play, 8–12 h in all. The whole game is 16–24 h, with the fight half woven through it, so **whole-game hours ≈ 2 × the hours here** (the GM's Storyline v02 uses this; Systems confirms it).

| milestone | factory-half clock | whole-game clock | map side |
|---|---|---|---|
| Ground Shaft, Bevel Box, Belt Tunnel | ~0:45 | ~1:30 | 1 (0–5 h) |
| Flywheel (600 s) | ~1:30 | ~3:00 | 1 |
| Pressed coal | ~1:30–2:00 | ~3–4 h | 1 |
| Heat Sump, Shaft Tunnel | ~2:00 | ~4:00 | 1 |
| Long Shaft (overhead) | ~3:00 | ~6:00 | 2 (5–11 h) |
| Pitch | ~3:30–4:30 | ~7–9 h | 2 |
| Heavy Flywheel (900 s) | ~4:00 | ~8:00 | 2 |
| Wide Sump (20 m) | ~5:00 | ~10:00 | 2 |
| Spirit | ~5:15–5:45 | ~10:30–11:30 (Storyline v04: end of Side 2) | 2→3 |
| Great Flywheel (1200 s) | ~5:45 | ~11:30–12:00 (S3.2) | 3 |
| The Primer, sustained | ~9:00–11:00 | ~18–22 h | 4 (17–24 h) |

**Bot runs measure real play time,** which is the whole-game clock.

**Measure:** all distances are metres from the engine centre. The engine edge is 23.5. Ring 0 runs about 38–50, ring 1 starts at 55.5, the Gasket line is 73.5, and ring 2 is about 78–89.

## (a) The fuel tiers

Ore/min below is for 1 smelter slot at 100%. Today's `smelt_ore_s` of 4 s gives 15 ore/min, which is the coal baseline. Slots (1–4) still multiply this through research, on a separate axis.

| tier | fuel (draft name) | recipe / input | where the resource is | power ×, ore/min | ore per fuel unit | build radius R | reached at (factory half) |
|---|---|---|---|---|---|---|---|
| fallback | **Kindling** (wood) | felled frozen trees, by hand or a saw | the frozen forest round the yard | ×0.5, 7.5 | 4 | **50** (the old stage-0 R) | never chosen; for emergencies only |
| T0 | **Coal** | mined | ring 0 (the starter pair), more in rings 1–2 | ×1.0, 15 | 8 (today) | **65** | 0:00 |
| T1 | **Pressed coal** (super coal) | 6 coal → 1 in a Coal Press (powered, 6 s) | coal patches | ×1.5, 22.5 | 40 | **85** | ~1:30–2:00 |
| T2 | **Pitch** (the 2nd fuel resource) | tapped at Pitch Seeps with a Seep Tap (powered) | far: **250–500 m** out, past ring 2, in 3–4 seep fields | ×1.75, 26 | 15 | **105** | ~3:30–4:30 |
| T3 | **Spirit** (super Pitch) | 4 Pitch + 1 Pressed coal → 1 in a Still (powered, 12 s) | – | ×2.5, 37.5 | 90 | **130** | ~5:15–5:45 (moved 12-06 to match Storyline v04) |
| T4 | **The Primer** (the ancient flask) | 2 Spirit + 2 Pressed coal + 1 Flask (brass + glass) in a Priming Still, **300 s per flask** | – | ×4, 60 | burns for **180 s** (time, not ore) | **170** | sustained ~9:00–11:00; the end of the factory half is running on Primer |

**Why this shape**
- Each step needs more input (6 coal per pressed, a 2nd far resource, a 3-input Still) or distance (Pitch at 250–500 m), as the director asked.
- Coal stays the cheapest fuel per ore.
- Burn per slot at 100%:
  - Coal: 1.9 coal/min.
  - Pressed coal: 0.56 pressed/min, which is **3.4 coal/min** (1.8× more coal for 1.5× more ore).
  - Spirit: 0.42/min, which is **1.7 Pitch + 0.42 pressed/min**.
  - With 4 slots, these double up to 4×.
- **The Primer:**
  - Sustaining 1 slot needs 1 flask per 3 min, which is 2 Priming Stills, plus 0.67 Spirit/min and 0.67 pressed/min.
  - It stays a hard end-game state.
  - Its R of 170 reaches the court corners (104) and well beyond.
- **The opening:** an ancient Primer flask lights for 120 s at ×4. The melt line rolls out to 250 m, then pulls back at 2 m/s to the coal R of 65 (about 90 s of the line receding). Then the player starts on coal.
- **Outposts (needed for Pitch at 250–500 m):** handled by the **Heat Shaft** network in (f). v01's Ember Post is dropped, so there is one concept, not two.

## (b) The freeze rule

**The tier:** in BONUS and BASE, R follows the best fuel the engine is **burning**. In **COLD**, R drops to the floor and the shaft network carries nothing (director Q1). It does not follow what is merely stored.
- The engine burns the best fuel in its fuel feed and falls back automatically in tier order.
- A mixed feed burns its best fuel until it runs out, then the next.

**The steps when the tier drops or the fuel runs out**

| step | time | what happens |
|---|---|---|
| Grace | **45 s** | The frost edge pulses and the warning sound plays. If the better fuel comes back within the grace, nothing freezes. |
| Creep | **1 m/s** inward, to the new tier's R | Everything outside the new line freezes as the line passes it. Spirit → Pitch is 25 m, so 25 s. Coal → nothing is 15 m. |
| No fuel at all, or COLD | | R falls to the floor of 50. Below 50 it never freezes. |

**What frozen means**
- Buildings **stay**. They keep their contents, stop, show a snow version (Art: one frost-shell overlay, not new models), and draw no power.
- Belts stop with their items frozen in place. Inserters stop holding their item. Drills stop.
- The player **can** take items out of frozen chests by hand and can deconstruct, at **3×** the time ("chip the ice").
- The player **cannot** build, place, rotate or repair there.
- Hand mining works anywhere, frozen or not.
- Walls need no heat and stay buildable on the Gasket footing (lock of 12-02 kept).

**Thaw**
- Burn that tier's fuel again, and the line rolls out at `heat_warm_mps` 2 m/s (existing knob).
- Each building thaws **3 s** after the line passes it, then runs again with its contents intact.

**A tier drop mid-chain (the fairness rule):** each tier's **own production chain must fit inside the R of the tier below it.**
- The Coal Press (makes pressed coal) sits inside coal R 65.
- The Pitch intake and the Still (makes Spirit) sit inside Pitch R 105.
- The Priming Stills sit inside Spirit R 130.
- Only the fuel *source* (Pitch at 250–500 m) is outside, held by Heat Shafts. The nearest seep field (about 250 m) must sit inside the **pressed-coal network range of 300 m**, so a drop to pressed coal keeps the taps alive.
- So a drop freezes the outer factory but never the chain that recovers the tier. Build mode shows each tier's line as a faint ring so the player can plan for it.
- The hard part stays: the outer factory (assemblers, labs, ring-2 drills) freezes and the output stops.

**Raids**
- Siphons already carry stolen fuel (the TankBurst tank). Make the **fuel feed** their top target after the hopper.
- A raid that cuts the fuel line causes a drop, then a freeze. This is the main threat and the reason to defend the fuel route.
- Raiders ignore snow: they are of the cold.
- Frozen buildings take **1.5×** damage (they are brittle).
- Shafts are **not** raid targets (director). Raids hit the fuel feed and the buildings, never the network.
- A raid on a frozen area meets no turret fire, because turrets need heat (12-02 lock).

## (c) The coal floor guarantee
- Coal R is **65**. The ring-0 coal patch is at about 38–50, the outer edge that the old R of 46 missed, so the patch is always inside with ≥15 m to spare.
- The 15 m band (50–65) plus the forecourt holds the **Coal Press chain**: 2 drills → belt → 2 presses → the fuel feed. That is about 12 × 8 m, so it fits on the south side.
- So the climb back always starts at coal → pressed coal.
- **Below coal:** with no coal at all, R is 50, which still holds the ring-0 coal patch (the 12-02 placement check: ring 0 is always warm). Hand mining coal there always works, so the player can never be locked out.
- The tutorial and ring 0 stay as today.

## (d) What changes in today's numbers, and what stays

| | today | draft |
|---|---|---|
| `heat_base_m` 50 + `heat_per_stage_m` 15 (R by stage) | R grows by stage | **R by fuel tier**: new `fuel_r_kindling` 50, `_coal` 65, `_pressed` 85, `_pitch` 105, `_spirit` 130, `_primer` 170. Stage no longer moves R (or keeps a small +5/stage, an open question). |
| `smelt_ore_s` 4 | | stays as coal 100%. New `fuel_power_<fuel>` multiplies the rate. |
| `smelt_ore_per_coal` 8 | | becomes a per-fuel table `fuel_ore_per_unit_<fuel>` (4 / 8 / 40 / 15 / 90; Primer by time) |
| `smelt_rev_coal` 1 | | 1 **unit of the burning fuel** per shift, so revving on better fuel costs more |
| `heat_blackout_creep` | look only | becomes **real**: it is the freeze creep (`freeze_grace_s` 45, `freeze_creep_mps` 1, `thaw_delay_s` 3) |
| `heat_warm_mps` 2 | | stays (thaw roll-out) |
| `start_coal_pile` 20, ring-0 coal, tutorial ignite with coal, `ignite_min_load` | | **all stay** (director: no redo) |
| Gasket 73.5, walls always buildable on the footing | | stay. Coal R 65 is inside the wall, pressed 85 is past it. |
| Smelter BASE → COLD (`smelt_base_s` 300) | | **director Q1:** BONUS = BASE = full R. COLD = 0 (the floor of 50); the shafts go dead and the freeze rule runs. ⚠ This makes COLD much heavier than today: 300 s of BASE with no rev now freezes the whole outer factory. **v03:** start at **360 s**, then the Flywheel ladder raises it to 600 / 900 / 1200 s (see (g)). |
| "heat" | the smelter's 0–100 needle *and* the build field | the field needs its own word (draft: **Warmth / the melt line**), so the two don't get mixed up on screen |

## (e) Open questions for the director
1. ~~Idle engine R~~ answered. ~~`smelt_base_s`~~ answered: a starter value plus an upgrade ladder. New question: is 360 s right as the start? (The raid half-speed is dropped in v04; the Heat Sump in (i) takes its place.)
2. Should the stage still add a little R (+5/stage) or nothing? The fuel alone is cleaner.
3. ~~Ember Posts~~ replaced by Heat Shafts. New questions: is the shaft drag OK (see (f))? Should Kindling run the network?
8. ~~Belts across a ground shaft~~ answered: no. Belts use their own Belt Tunnel; shafts keep the Shaft Tunnel.
9. ~~45° Mitre Box~~ answered: no. 90° Bevel Box only.
4. Pitch as the 2nd fuel resource (tar seeps, far): or should it be larch resin, or another engine-lore resource? The GM names it.
5. Should the Primer be sustainable at the end of the factory half (my draft: yes, hard), or only ever found and crafted rarely?
6. Grace 45 s and creep 1 m/s: are these hard enough, or too punishing? The bot can measure it once the code is in.
7. Do trees regrow? It matters only if Kindling stays a real fallback.

## (f) Heat Shafts (new in v02)

**The role. Systems' pick: one network carries both drive and warmth.**
- This is like Factorio poles, which carry power. In our game **warmth and power are already one thing**: the 12-02 lock says the frost line = power line = build line.
- A shaft extends exactly that. It turns the engine's shaft out to a building, so the building runs (drive) and doesn't freeze (warmth).
- Keeping drive and heat separate would mean two pole networks to lay and two failure states to read for the same building, which is a chore with no new decision in it.
- One network also fits the lore (the GM): "the god's turning reaches out along the shaft", and the Line Shafts lore of old face sockets.
- The real decision it gives the player: **the fuel tier sets how far the network reaches and how much room each building gets.** Better fuel = a wider, roomier factory.

### Pieces (v03: mechanical, straight lines only)
A shaft is a turning steel rod. It runs **straight**, on the build grid's axes. It cannot bend; a turn or a split needs a box. Turns are **90° only** (director, 12-06): there is no 45° piece.

| piece (draft name) | what it does | cost | unlock |
|---|---|---|---|
| **Ground Shaft** | laid by the metre in a straight line, like a belt; low (0.6 m), **blocks walking**; 1 m wide | 1 IronBar per 2 m | tier-1 research, ~0:45 h, so the first outer drills can run |
| **Bevel Box** | a 1 × 1 m gearbox: a **90° turn**, or a **T split** (one in, two out) | 1 IronBar + 2 Gear | with the Ground Shaft, ~0:45 h |
| **Shaft Tunnel** (pair) | takes the shaft under the ground for up to **6 m**; you and belts pass over the gap | 4 IronBar + 2 Gear per pair | ~2:00 h, see (h) |
| **Belt Tunnel** (pair; new in v04) | a Factorio-style underground belt: the belt dives under for up to **4 tiles** of gap and comes back up; it passes under a ground shaft, a belt, or a row of buildings. Same speed as the belt it's made from; `fastbelts` speeds it up too | 4 IronBar + 2 Gear + 2 belts per pair | **with the Ground Shaft, ~0:45 h**, so the first shaft never cuts a belt line |
| **Long Shaft** (the parked tier-4 Line Shaft, folded in) | an **overhead** shaft on gantries, **3 m** clear; one span of up to **30 m** (45 after `longshafts`); you walk and build under it; only the gantry feet (1 × 1 m) block | 4 SteelBar + 2 Gear per gantry; a **Bevel Gantry** (turn or T) is 6 SteelBar + 4 Gear | ~3:00 h, when Pitch at 250–500 m is the next goal; see (h) |

- A network starts at a face socket. It must chain unbroken to the engine: shaft, box, tunnel, gantry.
- **Belts laid along a shaft are driven** (and faster with `shaftspeed`, up to ×2 when the engine is hot).

### The warm strip along a shaft (new in v03)
A shaft is a heat pipe, so the shaft line itself is warm, not only the buildings on it.
- The **warm strip** is the shaft's own tile plus this many tiles on **each** side. You can build in it, and nothing in it freezes.
- A building is **covered** (driven and warm) if any tile of its footprint is in the strip. It then gets its bubble (next table).
- **Overhead (Long Shaft):** the strip on the ground below is **half as wide**, rounded down. That is the trade for free walking.
- **Shaft Tunnel:** the strip carries on over the buried part (the ground is warm above it).

| burning fuel | ground strip each side | total strip width | overhead strip each side |
|---|---|---|---|
| Kindling | 0 (dead) | 0 | 0 |
| Coal | **1** | 3 m | 0 (only under the shaft line) |
| Pressed coal | **1** | 3 m | 0 |
| Pitch | **2** | 5 m | 1 |
| Spirit | **3** | 7 m | 1 |
| Primer | **4** | 9 m | 2 |

- Make-it-hard: coal and pressed coal share the thin strip; pressed coal's gain is its range (150 → 300 m) and the bubble. A coal strip fits one belt beside the shaft and nothing else.
- Only covered *buildings* cost shaft drag. The strip itself costs nothing.

### The bubble around a covered building
A covered building (drill, press, still, assembler, lab) gets a melt bubble: its footprint plus this many metres. You can build inside the bubble and nothing in it freezes. The warm strip and the bubbles add up; where they overlap, nothing extra happens.

| burning fuel | bubble past the footprint | network range (straight-line from the engine centre) | drive |
|---|---|---|---|
| Kindling | **0**: the network carries no warmth | **0** (dead) | ×0.5 inside R only |
| Coal | **0.5 m** ("about the building itself"; nothing else fits; its belt and inserters sit in the warm strip) | **150 m** | full |
| Pressed coal | **1.5 m** (one ring of tiles: its inserters and belt ends fit) | **300 m** (reaches the nearest Pitch seeps at ~250 m) | full |
| Pitch | **2.5 m** | **600 m** | full |
| Spirit | **4 m** | **1,200 m** (the first outposts, ~500 m, and the edge of the Wilds ring) | full |
| Primer | **6 m** | **2,500 m** | full |

- **Make-it-hard: shaft drag.** Every covered *building* outside the main R costs **0.25%** of the engine's smelt rate (`shaft_drag` 0.0025). 40 outer buildings cost 10%.
  - Reaching out is a real trade against ore/min, but it is not a chore: no repairs, and no raids on shafts.
  - Belts, chests, shafts and boxes cost no drag.

### Shafts and the freeze rule
- **On a fuel drop:** after the same **45 s** grace, the bubbles shrink to the new tier's size, and the network range shrinks to the new tier's range. Everything past the new range freezes, the far end first, the frost running back along the shafts at **10 m/s**. A building whose bubble shrinks keeps running; only the extra room around it freezes.
- **COLD or no fuel:** the whole network goes dead. Every covered building outside R 50 freezes after the grace.
- **Thaw:** a warm pulse runs out from the engine along the shafts at **10 m/s** (Art: a glow travelling along the shaft). Each building thaws **3 s** after the pulse reaches it.
- **The fairness rule holds with shafts:** each tier's recovery chain must sit inside the main R **or the network range of the tier below**. The Pitch taps at ~250 m sit inside pressed coal's 300 m, so a drop from Spirit to pressed coal keeps Pitch flowing.

### What happens to the parked tier-4 Line Shafts
They fold into this network as the **Long Shaft** (now the overhead shaft on gantries) and its research.
- `longshafts` (30 → 45 m spans) and `shaftspeed` stay: belts along a Long Shaft run faster when the engine is hot, up to ×2.
- The **shaft bearing as a raid target is removed** (director: enemies don't attack shafts).
- The **Clinker boiler** becomes optional: a buffer that keeps the network from going dead for 60 s of COLD. It is a good make-it-hard relief valve; it is not in v02's numbers.

### New knobs (draft)

| knob | value |
|---|---|
| ~~`shaft_post_link_m`, `shaft_post_cover_m`~~ | dropped in v03 (no Bearing Post) |
| `shaft_ground_h` | 0.6 (blocks walking; you hop it) |
| `shaft_strip_<fuel>` | 0 / 1 / 1 / 2 / 3 / 4 tiles each side |
| `shaft_strip_overhead_mult` | 0.5 (rounded down) |
| `shaft_tunnel_m` | 6 |
| `belt_tunnel_gap_max` | 4 tiles |
| `shaft_long_span_m` | 30 (45 after research) |
| `shaft_long_clear_m` | 3 |
| `hop_s` | 0.5 (no sprint during the hop) |
| `shaft_bubble_<fuel>` | 0 / 0.5 / 1.5 / 2.5 / 4 / 6 |
| `shaft_range_<fuel>` | 0 / 150 / 300 / 600 / 1200 / 2500 |
| `shaft_drag` | 0.0025 |
| `shaft_freeze_mps` and `shaft_thaw_mps` | 10 |

## (g) The COLD timer: starter value and upgrade ladder (new in v03)

**How long the player really has today.** The COLD clock is not 5 minutes from the last ship:
- A ship starts BONUS, which lasts `smelt_bonus_s` 150 × the charge k: about **75–150 s** for a safe ship, longer for a red one.
- Then BASE runs `smelt_base_s` (300 s today). Then COLD.
- Then the freeze grace of **45 s** runs before anything freezes.
- So today the gap from a ship to the first frost is about **7–8 min**. That is the number to test against, not 5.

**What has to fit in that gap**

| activity | how long the Driver is away from the lever | source |
|---|---|---|
| A raid | tell 5–8 s + run to the side (≤ 90 m at the 6.75 m/s sprint, ~15 s) + groups over 60–150 s (`raid_span_*`) + mop-up ~30 s + run back ~15 s = **about 2–3.5 min** | knobs.csv |
| Pitch trip (250–500 m) | 40–75 s each way at a sprint + 2–3 min of building = **about 4–5.5 min** | (a) |
| Spirit-era outpost (up to 1.2 km) | about 3 min each way + 3–5 min of work = **about 9–11 min** | (f) |
| Late outposts (1.2–2.5 km) | 3–6 min each way + work = **about 12–18 min** | (f) |

**The proposal**

| step | `smelt_base_s` | ship-to-frost gap (safe ship) | reached at | what it lets you do |
|---|---|---|---|---|
| Start | **360 s (6 min)** | ~8.5–9.5 min | 0:00 | one raid, or one short trip, between ships. Not both. |
| **Flywheel** (research) | **600 s (10 min)** | ~12.5–13.5 min | ~1:30 h, with pressed coal | a Pitch trip with a raid in it |
| **Heavy Flywheel** | **900 s (15 min)** | ~17.5–18.5 min | ~4:00 h, with Pitch | a Spirit-era outpost trip |
| **Great Flywheel** | **1200 s (20 min)** | ~22.5–23.5 min | ~5:45 h, with Spirit (whole game ~11:30–12) | a late outpost trip, tight |

- Draft costs, in that tier's research: Flywheel 20 IronBar + 10 Gear; Heavy Flywheel 20 SteelBar + 20 Gear; Great Flywheel 30 SteelBar + 30 Gear + 5 Spirit. The GM names them; flywheel is an engine word.
- **Why 360 to start:** the Lead's lean was a bit above 5 min. At 360 s a raid (2–3.5 min) fits once with room to spare, but a trip plus a raid does not. That is the pressure the first hour should have.
- The Primer burns by time anyway (180 s per flask), so no step past 1200 s is needed.

**Raids: the timer runs at normal speed** (director, 12-06). There is no pause or slow-down in a raid. From ~2:00 h, the **Heat Sump** in (i) gives time back for kills instead. Before that, a raid that runs long can cost you the engine, and that is meant.

**The bot measure: `ship_gap_s`.** PC1 logs the time of every ship (the hold-F that starts a BONUS). Each run reports:
- the median, p90 and longest `ship_gap_s`;
- COLD entries per hour, and minutes frozen per hour;
- the same gaps split into: gaps with a raid in them, and gaps where the Driver went more than 150 m from the engine.

Target for the start value: before the Flywheel (the first ~3 h of real play), a steady bot goes COLD **at most once an hour**, and its p90 gap is under **80%** of bonus + base. If the p90 is over, raise the start by 60 s; if COLD never happens, lower it by 60 s (make-it-hard).

**New knobs (draft):** `smelt_base_s` 360; `flywheel_base_s` 600 / 900 / 1200. (~~`smelt_base_raid_mult`~~ dropped in v04.)

**Bot measure, v04 addition:** `ship_gap_s` also logs the seconds each raid gave back through Heat Sumps, so we can see how much of the window comes from kills.

## (h) Crossing shafts (new in v03)

Ground shafts **block walking**, like Factorio's heat pipes. This is the cost of a ground network: the base fills with fences you have to plan around.

| stage | how you cross | cost | reached at | trade |
|---|---|---|---|---|
| 1 | **Hop** a low Ground Shaft (0.6 m): a jump, 0.5 s, no sprint during it | free | from the first shaft, ~0:45 h | every hop slows you a little; in a fight, a shaft at your back is a hazard |
| 2 | **Shaft Tunnel**: the shaft dives under for up to 6 m; walk and run belts over it | 4 IronBar + 2 Gear per pair | ~2:00 h, when the forecourt fills with pressed-coal chains | the strip stays, so it's a clean gate |
| 3 | **Long Shaft** overhead on gantries, 3 m clear, 30 m spans (45 after `longshafts`) | 4 SteelBar + 2 Gear per gantry | ~3:00 h | free walking and building under it, but the ground strip is only half as wide |

- **Raiders cross shafts freely** (they climb). Shafts never act as walls, so a shaft line is not a cheap defence. That keeps raid paths as they are.
- **Belts cannot cross a ground shaft** (director, 12-06). A belt uses a **Belt Tunnel** under it. Belts may also run over the gap of a Shaft Tunnel, as you can.
- **Fight feel:** a ground shaft is cover for nothing and blocks your retreat. It's a reason to lay shafts with gaps (tunnels) near the walls. The bot's R-runs need the hop in the bot's pathing.

## (i) The Heat Sump: kills feed the COLD timer (new in v04)

**The idea (director, 12-06).** The raiders hunt heat. A Heat Sump takes theirs back: when a raider dies near it, its heat runs down the shaft into the engine and adds time to the COLD timer. Raids stop being a sure way to lose the engine, and fighting well keeps you warm. It comes later, so in the first two factory hours (~4 h of real play) you **can** lose the engine.

**Unlock and cost**

| | value |
|---|---|
| research | **Heat Sump**, ~**2:00 h**, after the Flywheel (1:30 h), at about the time of the Shaft Tunnel |
| research cost | 30 IronBar + 20 Gear + 10 CopperBar |
| building | 2 × 2 m; 8 IronBar + 4 Gear + 4 CopperBar |
| hit points | **raiders can't attack it** (director, 12-06, for now); not a raid target |

So the first ~2 hours run on the bare timer (360 s, then 600 s from 1:30 h). A raid that drags on, or a raid during a trip, can still freeze the base then.

**Range and the network**
- It works on kills within **12 m** of it (`sump_range_m`); **20 m** after the Wide Sump research (below).
- It must be **covered**: inside the main R, or touching a shaft's warm strip. The heat travels down the shaft, so a sump on a frozen or dead network does nothing.
- **Placement:** it belongs at the walls and along the raid paths. That gives the player a reason to run a shaft out to the Gasket.

**Seconds per kill**
Time is given per raid point, so bigger enemies give more.

| raider | raid points | seconds added |
|---|---|---|
| Siphon | 1 | **5 s** |
| Glowplug hunter | 2 | **10 s** |
| Knocker | 6 | **30 s** |

- `sump_s_per_point` 5.
- **Turret kills count half** (`sump_turret_mult` 0.5). The player's own kills count in full, which keeps the player in the fight.
- **Examples:**
  - A first-raid-sized raid (10 Siphons + 3 hunters, 16 points) gives up to **80 s** if every kill is in range.
  - A raid at ~4 h of about 30 points gives up to **150 s**.

**Caps, and whether it stacks**
- The time goes into the **BASE** time left. It can never push BASE past the current timer maximum (360 / 600 / 900 / 1200 s). Heat above the maximum is lost.
- **During BONUS**, the BASE clock is still full, so a kill adds nothing then. Shipping before a raid still matters.
- **In COLD** it does nothing. Stolen heat can't relight a dead engine; that still needs a ship or the hand crank.
- **Per-raid cap:** one raid can give back at most **40% of the current timer maximum** (`sump_raid_cap` 0.4): 240 s at 600, 360 s at 900, 480 s at 1200.
- **No stacking:** each kill counts once, at the nearest covered sump, however many sumps are in range. More sumps cover **more ground**, not more seconds.

**Make-it-hard: no farming loop**
- **Only raid kills count.** These are raiders that came in a raid, from the tell until the raid ends. Strays, nest guards, and kills on a nest run give nothing.
- **Raids can't be baited for free.** Raids come from Noise, and Noise fills only from engine ships (`noise_per_ship`). To call a raid sooner you have to ship, and a ship already refills the timer. So there's nothing to bank.
- **The caps** (the timer maximum and 40% per raid) mean a raid can, at most, put back part of one window. It can never build a reserve beyond one full timer.
- **It never adds ore or power.** It only buys time.
- **The real risk stays:** a sump at the wall is where the raid is, and the player has to be there to get the full seconds. Raiders can't break the sump itself, but they can still cut its power: a frozen or dead shaft makes it do nothing.

**The range upgrade: Wide Sump** (director: yes, 12-06)

| | value |
|---|---|
| research | **Wide Sump**, ~**5:00 h**: after the Heavy Flywheel (4:00 h) and before the Great Flywheel (6:30 h) |
| needs | Heat Sump + Pitch reached |
| cost | 20 SteelBar + 20 Gear + 10 CopperBar + 10 Pitch |
| effect | range 12 → **20 m** for every sump |

- The range grows, but the seconds per kill and both caps stay the same.
- About 2.8× the area means fewer sumps for the same wall. It does not mean more time per raid: the 40% cap holds.

**With the Flywheel ladder**

| hour | timer max | Heat Sump | the most one raid gives back |
|---|---|---|---|
| 0:00–1:30 | 360 s | no | 0: a long raid can cost the engine |
| 1:30–2:00 | 600 s (Flywheel) | no | 0 |
| ~2:00 | 600 s | **yes** | 240 s |
| ~4:00 | 900 s (Heavy Flywheel) | yes | 360 s |
| ~6:30 | 1200 s (Great Flywheel) | yes | 480 s |

- The seconds per kill are flat and raids grow slowly (cube root of the haul). So in the late game a raid tops up a smaller share of a longer timer.
- The Flywheel stays the main way to get a longer window, and the Sump is the reward for fighting. Neither replaces the other.

**Lore and art notes (for the GM and Art; not briefed)**
- A dying raider's glow is pulled into the sump, then runs along the shaft to the engine, like the thaw pulse.
- The timer gauge ticks up by the seconds each kill adds. Player text uses engine words only.

**New knobs (draft)**

| knob | value |
|---|---|
| `sump_range_m` | 12 (20 after Wide Sump, `sump_range_wide_m`) |
| `sump_s_per_point` | 5 |
| `sump_turret_mult` | 0.5 |
| `sump_raid_cap` | 0.4 (of the current timer maximum) |
| `sump_unlock` | the Heat Sump research, ~2:00 h |

**Open questions (v04)**
10. ~~Raiders hit the sump?~~ answered: no, for now.
11. ~~Range upgrade?~~ answered: yes, the Wide Sump (12 → 20 m, ~5:00 h).

## (j) Belt Tunnel: check against today's belt plan (v04)
- **Today's code** has no underground belt. `BKind` holds Belt and Splitter only. A belt drawn straight across another belt becomes a **crossing** on the same tile (Builder.cs, Belts.cs); the `fastbelts` text already says "belts and crossings". A crossing only crosses another belt, never a shaft or a building.
- **Today's plan:** `explore/Systems - Belt levels v01.md` (office, 12-04, PROPOSED, not decided) offers an overhead **belt bridge** (a lift tile at each end, 1–5 tiles of span, 2.2 m clear).
- **The Belt Tunnel above is new.** Under "strictly Factorio", it should replace the belt bridge proposal: Factorio's answer is the underground belt, not a bridge. My suggestion is that the Lead marks the belt bridge proposal as replaced by the Belt Tunnel. The same-tile crossing can stay as it is.
- **Hour:** it must come with the first shafts (~0:45 h). Otherwise the first shaft line cuts the factory in two.
