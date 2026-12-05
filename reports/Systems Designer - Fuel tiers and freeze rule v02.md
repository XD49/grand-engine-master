# Systems Designer: fuel tiers and the freeze rule v02 (2026-12-05, DRAFT, nothing locked)

**v02 changes (the director's answers of 12-05):**
- **Q1 is answered.** In the smelter's BONUS and BASE states, R is the full R of the burning fuel. In COLD, R is 0: only the floor stays, and the freeze rule runs. There is no separate idle state.
- **Heat Shafts** are new; see (f). They replace v01's Ember Posts.

**What this drafts:** the director's direction of 12-05, in the home Lead's brief. Coal is the starter fuel and stays as it is. Wood is a worse fallback. Coal is the worst *real* fuel. The fuel burning sets the build area. A fuel drop freezes the outer area. The first coal patch is the floor.

**Mindset (make-it-hard):** each tier's numbers are its optimum. Running mixed or short on a better fuel sits below it.

**Names:** all names are working drafts for the GM. Player text uses engine words only.

**Measure:** all distances are metres from the engine centre. The engine edge is 23.5. Ring 0 runs about 38–50, ring 1 starts at 55.5, the Gasket line is 73.5, and ring 2 is about 78–89.

## (a) The fuel tiers

Ore/min below is for 1 smelter slot at 100%. Today's `smelt_ore_s` of 4 s gives 15 ore/min, which is the coal baseline. Slots (1–4) still multiply this through research, on a separate axis.

| tier | fuel (draft name) | recipe / input | where the resource is | power ×, ore/min | ore per fuel unit | build radius R | reached at (factory half) |
|---|---|---|---|---|---|---|---|
| fallback | **Kindling** (wood) | felled frozen trees, by hand or a saw | the frozen forest round the yard | ×0.5, 7.5 | 4 | **50** (the old stage-0 R) | never chosen; for emergencies only |
| T0 | **Coal** | mined | ring 0 (the starter pair), more in rings 1–2 | ×1.0, 15 | 8 (today) | **65** | 0:00 |
| T1 | **Pressed coal** (super coal) | 6 coal → 1 in a Coal Press (powered, 6 s) | coal patches | ×1.5, 22.5 | 40 | **85** | ~1:30–2:00 |
| T2 | **Pitch** (the 2nd fuel resource) | tapped at Pitch Seeps with a Seep Tap (powered) | far: **250–500 m** out, past ring 2, in 3–4 seep fields | ×1.75, 26 | 15 | **105** | ~3:30–4:30 |
| T3 | **Spirit** (super Pitch) | 4 Pitch + 1 Pressed coal → 1 in a Still (powered, 12 s) | – | ×2.5, 37.5 | 90 | **130** | ~6:00–7:00 |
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
| Smelter BASE → COLD (`smelt_base_s` 300) | | **director Q1:** BONUS = BASE = full R. COLD = 0 (the floor of 50); the shafts go dead and the freeze rule runs. ⚠ This makes COLD much heavier than today: 300 s of BASE with no rev now freezes the whole outer factory. Systems' note: the bot must measure how often a real player goes COLD; `smelt_base_s` may need to go up. |
| "heat" | the smelter's 0–100 needle *and* the build field | the field needs its own word (draft: **Warmth / the melt line**), so the two don't get mixed up on screen |

## (e) Open questions for the director
1. ~~Idle engine R~~ answered (BONUS = BASE = full R, COLD = floor). New question: keep `smelt_base_s` at 300 s now that COLD freezes the outer factory, or raise it (e.g. 480)?
2. Should the stage still add a little R (+5/stage) or nothing? The fuel alone is cleaner.
3. ~~Ember Posts~~ replaced by Heat Shafts. New questions: is the shaft drag OK (see (f))? Should Kindling run the network?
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

### Pieces

| piece (draft name) | links to the next piece | covers | cost | unlock |
|---|---|---|---|---|
| **Bearing Post** | up to **9 m** | everything within **3 m** of the post (6 × 6 m, like Factorio's small pole) | 2 IronBar + 1 Gear | early research, tier 1 (~45 min), so the first outer drills can run |
| **Long Shaft** (the parked tier-4 Line Shaft, folded in) | one span of up to **30 m** (45 after `longshafts` research) | 1 m either side along its length. **Belts laid along it are covered and driven.** | 4 SteelBar + 2 Gear per span | ~3 h, when Pitch is the next goal |

- A network starts at a face socket or at any post inside the main R. It must chain unbroken to the engine.
- Belts, chests and inserters that are covered run on their own tile. They get no extra room.

### The bubble around a covered building
A covered building (drill, press, still, assembler, lab) gets a melt bubble: its footprint plus this many metres. You can build inside the bubble and nothing in it freezes.

| burning fuel | bubble past the footprint | network range (straight-line from the engine centre) | drive |
|---|---|---|---|
| Kindling | **0**: the network carries no warmth | **0** (dead) | ×0.5 inside R only |
| Coal | **0.5 m** ("about the building itself"; nothing else fits, so belts and inserters need posts) | **150 m** | full |
| Pressed coal | **1.5 m** (one ring of tiles: its inserters and belt ends fit) | **300 m** (reaches the nearest Pitch seeps at ~250 m) | full |
| Pitch | **2.5 m** | **600 m** | full |
| Spirit | **4 m** | **1,200 m** (the first outposts, ~500 m, and the edge of the Wilds ring) | full |
| Primer | **6 m** | **2,500 m** | full |

- **Make-it-hard: shaft drag.** Every covered *building* outside the main R costs **0.25%** of the engine's smelt rate (`shaft_drag` 0.0025). 40 outer buildings cost 10%.
  - Reaching out is a real trade against ore/min, but it is not a chore: no repairs, and no raids on shafts.
  - Belts, chests and posts cost no drag.

### Shafts and the freeze rule
- **On a fuel drop:** after the same **45 s** grace, the bubbles shrink to the new tier's size, and the network range shrinks to the new tier's range. Everything past the new range freezes, the far end first, the frost running back along the shafts at **10 m/s**. A building whose bubble shrinks keeps running; only the extra room around it freezes.
- **COLD or no fuel:** the whole network goes dead. Every covered building outside R 50 freezes after the grace.
- **Thaw:** a warm pulse runs out from the engine along the shafts at **10 m/s** (Art: a glow travelling along the shaft). Each building thaws **3 s** after the pulse reaches it.
- **The fairness rule holds with shafts:** each tier's recovery chain must sit inside the main R **or the network range of the tier below**. The Pitch taps at ~250 m sit inside pressed coal's 300 m, so a drop from Spirit to pressed coal keeps Pitch flowing.

### What happens to the parked tier-4 Line Shafts
They fold into this network as the **Long Shaft** and its research.
- `longshafts` (30 → 45 m spans) and `shaftspeed` stay: belts along a Long Shaft run faster when the engine is hot, up to ×2.
- The **shaft bearing as a raid target is removed** (director: enemies don't attack shafts).
- The **Clinker boiler** becomes optional: a buffer that keeps the network from going dead for 60 s of COLD. It is a good make-it-hard relief valve; it is not in v02's numbers.

### New knobs (draft)

| knob | value |
|---|---|
| `shaft_post_link_m` | 9 |
| `shaft_post_cover_m` | 3 |
| `shaft_long_span_m` | 30 (45 after research) |
| `shaft_bubble_<fuel>` | 0 / 0.5 / 1.5 / 2.5 / 4 / 6 |
| `shaft_range_<fuel>` | 0 / 150 / 300 / 600 / 1200 / 2500 |
| `shaft_drag` | 0.0025 |
| `shaft_freeze_mps` and `shaft_thaw_mps` | 10 |
