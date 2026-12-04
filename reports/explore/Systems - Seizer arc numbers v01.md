# The Seizer arc: Systems rulings and numbers (v01)
office-Systems, 2026-12-03. **PROPOSED.** This follows the director's new Seizer direction (via GM): side 1 no longer ends on the Seizer. The shape and names come from GM: `wt-gm/reports/explore/GM - The Seizer arc v01.md`. The structure is in `Systems - Game structure v02.md`.
**Replaces:** the D17 (DECIDED B) clause "a giant nest guard from the second nest on". The Seizer's size, look and name stay.

## (1) Nest 2 without the Seizer
- **Nest 2 (~42 min, build ~50) is guarded by a Knocker pair:** two heralds that stand until you come within 20 m, plus the nest's normal Glowplugs. Breaking it pays **20 gears and a heat refill** (the Seizer wreck's reward moves here), so the beat keeps its payoff.
- **The tease:** when nest 2 falls, **the missing beats are heard far off** (Sound only, nothing on screen). The Seizer exists, out in the Wilds. It costs no new art.
- **Check 2 (~45–50):** "2–3 kinds plus a Knocker pair" in place of "plus a boss". The overwhelm test now rests on numbers, not a boss.
- **Coder:**
  - `seizer_on_nest` 0 (the Seizer no longer spawns at nests);
  - `nest2_guard` = 2 Knockers;
  - move the wreck reward to nest 2;
  - the far-beats sting on nest 2 cleared.

## (2) Warmth drains near it: yes, a light new rule
- Within `seizer_chill_r` **25 m**, warmth drains **×2** (`seizer_chill_mult`). Warm spots aren't touched (it drinks your carried heat, not a crater's).
- It's also the tell. With the far beats and the shaking, the player feels it coming before seeing it.
- It's small to build: one multiplier on the existing warmth timer (Factory and raid numbers §3).

## (3) The grab: a one-hit down, and the haul is dropped, not deleted
- **The grab downs the Master at once** (the claws rising 8–10 m is the tell, `seizer_grab_tell_s` **1.2 s**: dodgeable when watched).
- **The whole unbanked haul is dropped as a pile where you fell** (it reuses `Spill`), not the usual half. The Seizer goes back to its rounds, so **you can come back for it**. The pile lasts `seizer_pile_s` **600 s**.
- **Why not delete it:** it's just as brutal in the moment, but it makes a story ("go back for it while it's turned away"), not a feel-bad wipe.
- **The Scale coat** (below) lets you survive the first grab; a second within 10 s still downs you.

## (4) Meeting 2: when, drops, gadgets
- **When:** **the tools unlock at T6 (late side 2, ~7 h). The intended hunt is side 3 (T7–T8).** Side 2 alone is too early as the norm, because the Boiler cannon needs Nickel (T6) and the Quench charge needs coolant (T5). A skilled player can try at the end of side 2. That's the Helldivers "early hard kill" feel, with no gate.
- **Getting drops before you can kill it (hit and run in the Wilds):**

| Drop | How it falls | Rate | Cap per meeting |
|---|---|---|---|
| **Boiler scale** | Flakes off any hit on its plates | 1 per ~150 damage | 6 |
| **Dead heads** | One per back hump broken (it has 3) | 1 per hump | 3 |
| **Claw pins** | One per claw joint shot out (it has 2) | 1 per joint | 2 |

- **Gadgets:**

| Gadget | Cost | Use |
|---|---|---|
| **Drag anchor** | 2 Claw pins + 4 steel plate + 1 drive chain | Reusable (you pick the anchor back up); slows it 50% for 20 s |
| **Dead-head shells** (Boiler cannon) | 1 Dead head → 4 shells | Breaks the firebox plates (3–4 shells) |
| **Quench charge** | 1 coolant cask + 1 steel plate → 1 | On the open firebox: the crack, a big damage window |
| **Scale coat** | 6 Boiler scale + a Lined coat | Survive one grab; frost timer as a Lined coat |
| Power Stroke | stock as today | The finish |
- **Health:** its plates take **×0.1 damage until opened**. With the full kit, a kill takes **~4–6 min**; with no kit it's not possible in practice. **The first Claw pin is the skill check:** shooting a joint while dodging grabs.
- **Kill reward:** **1–2 Relics** (this is where "Relics from the Seizer at Pressure 4" now applies), 3–5 Fittings, and **a Warm Crater** (a lasting warm spot, a free outpost site).

## (5) Meeting 3: the Seizer at the Vigil
- **In side 4,** about 1 in 4 base raids at Pressure 4 or above brings a Seizer, led by Siphon lanterns.
- **In the Vigil:** one Seizer comes **~120 s into the 300 s hold**. While it stands within **15 m** of a face, **that face counts as 0 load** (it seizes the trays). The count pauses (the v02 rule: pause, never reset). Kill it or drive it off with an anchor to restart the count.
- **The final turn's push:** at the second mark, the base raid surge has a **50%** chance of a second Seizer; at the third mark it's **100%**. Its walk-in takes ~40 s, so in a 30 s turn it lands at the end. A seized face counts 0, so the final rate is ×0.75 and **the bronze pour drops**. Greed and fear go together.
- **The rite can't be lost to a Seizer alone:** the "3 dark faces = retry" rule still governs it.

## (6) A Seizer that dies inside the base (director's pick A+B, 12-03)
**In the Wilds it still leaves the Warm Crater. Inside the base, both of these happen:**

**A. Stolen fire** (a one-time surge into the engine). It only happens in side 4 base raids, the Vigil and the post-game, so it can't be farmed:

| When it dies | The surge |
|---|---|
| A side 4 base raid (before the Turnover) | **Integrity +10** (capped) and **heat refilled to base**. The **next ship pays ×2** |
| **The Vigil** | The seized face comes back at once, and **+30 s on the Vigil count** (it can't pass 300). It helps the count, not the bronze |
| **The final turn** (a Seizer brought by the push) | **+20 bronze** on the pour, a flat amount, not a multiplier, so it never stacks with the ladder |
| Post-game base raids | **+10 bronze** per kill, at most one Stolen fire per `stolen_fire_cd_s` **1200 s**. Pushing brings more Seizers, so this feeds the greed loop at a capped rate |

**B. The hulk:**
- **Footprint 6 × 6 tiles**, centred where it fell. Buildings under it are wrecked (crushed). The tiles can't be built on until it's stripped.
- **Stripping:** **4 strip points** (plates, back heads, two claws), **hold E 6 s each** (24 s by hand, with the pry-bar hold animation). Side 3's Hands rebuild crews strip it on their own at half speed, so you can leave it to them.
- **Loot:** 10 Salvage, 3–5 Fittings, **1 Relic**, plus any Boiler scale, Dead heads or Claw pins it still had (up to the caps in §4). That's the same as a Wilds kill, minus the crater.
- **Knobs:** `hulk_tiles` 6 · `hulk_strip_points` 4 · `hulk_strip_s` 6 · `stolen_fire_integrity` 10 · `stolen_fire_vigil_s` 30 · `stolen_fire_bronze_turn` 20 · `stolen_fire_bronze_post` 10 · `stolen_fire_cd_s` 1200

## Knobs (new, PROPOSED)
`seizer_on_nest` 0 · `nest2_guard` 2 Knockers · `seizer_chill_r` 25 · `seizer_chill_mult` 2 · `seizer_grab_tell_s` 1.2 · `seizer_pile_s` 600 · `seizer_plate_mult` 0.1 · `seizer_vigil_at_s` 120 · `seizer_seize_r` 15 · `seizer_push_odds` 0.5 / 1.0

**Bot and playtest checks:**
- K1: nest 2 is cleared at ~42–50 with no Seizer spawn.
- K2: a meeting-1 fight downs the Master within 30 s in 9 of 10 runs.
- K3: a full-kit kill takes 4–6 min.
- K4: the Vigil with one Seizer still completes for a load-ready factory in ≤ 8 min.
