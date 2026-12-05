# Systems Designer: fuel tiers and the freeze rule v01 (2026-12-05, DRAFT, nothing locked)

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
- **Outposts (needed for Pitch at 250–500 m):** an **Ember Post** (draft) is a small heater fed with any fuel. It gives a local R = 12 m × its fuel's power (coal 12, Spirit 30) so the taps and belts can be built and run. It follows the same freeze rule. Without it, nothing far out can be built, because build area = heat.

## (b) The freeze rule

**The tier:** R follows the best fuel the engine is **burning**. It does not follow what is merely stored.
- The engine burns the best fuel in its fuel feed and falls back automatically in tier order.
- A mixed feed burns its best fuel until it runs out, then the next.

**The steps when the tier drops or the fuel runs out**

| step | time | what happens |
|---|---|---|
| Grace | **45 s** | The frost edge pulses and the warning sound plays. If the better fuel comes back within the grace, nothing freezes. |
| Creep | **1 m/s** inward, to the new tier's R | Everything outside the new line freezes as the line passes it. Spirit → Pitch is 25 m, so 25 s. Coal → nothing is 15 m. |
| No fuel at all | | R falls to the fallback 50 (embers). Below 50 it never freezes. |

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
- Only the fuel *source* (Pitch at 250–500 m) is outside, held by Ember Posts.
- So a drop freezes the outer factory but never the chain that recovers the tier. Build mode shows each tier's line as a faint ring so the player can plan for it.
- The hard part stays: the outer factory (assemblers, labs, ring-2 drills) freezes and the output stops.

**Raids**
- Siphons already carry stolen fuel (the TankBurst tank). Make the **fuel feed** their top target after the hopper.
- A raid that cuts the fuel line causes a drop, then a freeze. This is the main threat and the reason to defend the fuel route.
- Raiders ignore snow: they are of the cold.
- Frozen buildings take **1.5×** damage (they are brittle).
- An Ember Post that is wrecked freezes its outpost after the same grace.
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
| Smelter BASE → COLD (`smelt_base_s` 300) | | **open (Q1).** My pick: R depends on fuel being fed, not on the rev state, so a fuelled engine in BASE or COLD keeps its R. Otherwise the rev loop and the freeze stack into a double pressure. |
| "heat" | the smelter's 0–100 needle *and* the build field | the field needs its own word (draft: **Warmth / the melt line**), so the two don't get mixed up on screen |

## (e) Open questions for the director
1. Does an idle engine with fuel still in it (BASE or COLD on the smelter) keep its R? I recommend yes (see (d)).
2. Should the stage still add a little R (+5/stage) or nothing? The fuel alone is cleaner.
3. Ember Posts for far outposts: OK? Without some local heat, the far fuel can't be built, because build area = heat.
4. Pitch as the 2nd fuel resource (tar seeps, far): or should it be larch resin, or another engine-lore resource? The GM names it.
5. Should the Primer be sustainable at the end of the factory half (my draft: yes, hard), or only ever found and crafted rarely?
6. Grace 45 s and creep 1 m/s: are these hard enough, or too punishing? The bot can measure it once the code is in.
7. Do trees regrow? It matters only if Kindling stays a real fallback.
