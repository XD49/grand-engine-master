# LD-CRASH-3: the crash site as a debris field (Level Designer, 22 Dec 2026)

**Update 2 (same day): the two lessons.** The director wants the field to teach, with no text: (1) leaving a fire is dangerous, (2) a fire goes out if nobody feeds it. The fires were re-spaced for this; see `LD-CRASH-3_lessons.png` and "The two lessons" below.

This is a proposal only. Nothing is built into the site or Unity.

**What the director asked for:**
- The night is a loop: move between the wreck and the fires, collect from the ship pieces, and come back to the hull nose to build one big fire that lasts the night.
- The pieces are scattered. To explore them he hops from fire to fire, warming up at each.

**Decided today and used here:**
- No fellable tree near the crash. Every stand-in tree within 45 m of a piece or fire is now a burnt stump.
- The axe lies near the wake spot, and it cuts wreck wood into sticks.
- The crash fires are the heat stops.

## Sheets
- `LD-CRASH-3_field_plan.png`: the whole field at 20:00, with:
  - every ship piece, numbered, with what it holds (marked TONIGHT or TOMORROW);
  - each crash fire's warmth ring and the hour it goes out;
  - the hop routes, with the cold metres written on each;
  - a badge on each piece saying how far it is in hops.
- `LD-CRASH-3_night_shrink.png`: the same field at 20:00, 21:00, 22:00 and 23:00. The fires go out from the edge inwards, so the field shrinks toward the nose.
- `LD-CRASH-3_lessons.png`: the two lessons marked on the core of the field, with what he would do if he misread each one.
- `LD-CRASH-3_stills.png`: two eye-level night stills, one from the wake spot and one from the tail looking back.
- `reach.json`: the hop counts, routes and sight-line results behind the badges.
- `_raw/`: the renders and `crash3.json` (positions).
- Scripts:
  - `tools/blender/make_ld_crash3.py` (Eevee for the stills, Workbench for the plan)
  - `tools/level/ld_crash3_sheet.py`

## The proposal in short
**Field size:** about 140 x 140 m, with the nose at the north end and the impact scar at the south end. The v02 core is kept (wake spot, hold, nose), with two changes:
- The tail now lies 22 m further south.
- The skid trail starts at y -100.

**Fires (F1, F3-F10; F2 at the hold's mouth is gone):** each warmth ring is a guess of 2.5 m + 3.5 m x fire size, so 4-6 m (F1 only 3.9 m).
- F1, his small wake fire, is already low and goes out at 20:20 unless he feeds it.
- Small far spills go out next: F8, F9 and F10 at 21:00.
- The south goes next: F3, F4 and F5 at 22:00.
- Then F6 at 23:00, and F7 at the nose break at 02:00.
- After that, his own fire is the only heat in the field.

**The loop:**
- **Tonight's things are close:** wood, and coats off the dead crew.
- **Tomorrow's things are far or behind hops:** scrap, the ammo locker, craft parts.
- **The wood:**
  - The pile at the nose is enough to light the fire, not to last the night.
  - The rest has to come from the hold crate, the pallet spill and the ramp crates.
  - The ramp crates are 1 hop away, and their fire goes out at 21:00: a first-hour dash.
- **The big fire opens up more of the field:**
  - Once it burns, its ring reaches the cabin floor (piece 10), which holds more wood.
  - Coats from the dead crew lead to more cloth: with better clothes (budget 40 m, a guess), the galley's blankets (11) come in reach, and so does the impact scar (14).

**Placeholder budget (until Coder 3's numbers):**
- **The budget:** 25 m of cold walking between heat stops. That means up to 12.5 m out from a ring and back, or 25 m one way into the next ring.
- **What counts as a hop:** a hop counts only if he can see the next fire from the ring. Nothing may be in the way (I checked with rays in Blender), and it must be under 45 m in the night fog.

**Reach at 20:00:**
- No hop: the hold (2), the seat row (3) and the pallet spill (4).
- 1 hop: the nose (1, via F6), the left wing (5), the torn engine (6) and the cargo ramp (8).
- 2 hops: the tail (7) and the right engine (9).
- After the big fire: the cabin floor (10).
- With coats: the galley (11, blankets) and the impact scar (14).
- Day only: the raft (12) and the container (13).

## The three LD-LEAD-1 findings, now solved in the field
1. **Wake facing:** he now wakes facing the nose (turned 54 degrees left). His wake still shows F7 at the nose's torn end ahead.
2. **Sight line:** the trees around the wreck are burnt flat, so the line from the wake spot to the nose is clear (ray check).
3. **The hold as a false shelter:** it is still open at both ends. It is marked "exposed" on the plan, and the shelter check must say so. Its mouth now has no fire at all, so it reads cold from the start.

## The two lessons (no text, no UI)
**Lesson 1: leaving a fire is dangerous.**
- He wakes by F1, a small low fire with nothing warm near it. Every first hop out is long: F6 17 m of cold (on the line to the nose), F4 18 m, F3 19 m, F9 21 m. The torn engine and F3 moved 8 m south and F6 moved onto the line to the nose for this.
- Shivering starts half-way through the budget (12.5 m out, a guess). On the first hop to F6 he shivers for the last 4-5 m and arrives with about 8 m to spare. He arrives, but he felt it.
- Later hops are longer or more open: F3 to F5 is 16 m down the bare skid trail. From F5 he can see F8 burning 41 m away with 32 m of cold: in sight, out of reach without a plan (coats, or a fire of his own).
- **If he misreads it** he walks on into the dark past the shiver. Proposal for the first evening: past the budget he shivers hard, the view greys, he slows and loses health; he dies only at about twice the budget (50 m) from any heat. So turning back only scares him and costs some health; walking on and on kills him.

**Lesson 2: a fire goes out if nobody feeds it.**
- F1, his wake fire, is low at 20:00 and goes out at 20:20 unless fed (guess: one armful of sticks = 20 more minutes). The pallet spill (4) and the seat row (3) are in out-and-back reach, the axe 2 m away: cut, carry, feed is possible before he leaves.
- He cannot miss it: from F6, the first hop, he can see F1 behind him (sight line clear). Unfed, it sinks and goes dark while he watches; back there he finds cold ash. Fed, it still burns: the fed fire against the dead ones. From 21:00 the crash fires go out one by one and say it again.
- **If he misreads it** he comes back to ash. On the first evening that only scares him: F6 is one hop away and burns until 23:00. But F1 is the only bridge between the north (F6, nose) and the south (F3, F4, F5): with F1 dead, the way north from F4 is 28 m of cold behind the hold, just over the budget, so a south trip can cost health. Death comes later: after 02:00 his big fire is the only heat, and unfed it kills. First-night proposal: the big fire burns at least an hour on the nose pile alone, so the first fail is a scare.

## Cons first
1. **The lessons are tight on the numbers.** The first hop is 17 m cold against a 25 m budget, so he arrives with 8 m to spare. If Coder 3's budget is under about 20 m, the first hop fails and the lesson turns into a death; if it is over 35 m, he never shivers and there is no lesson. Every fire must be re-spaced when the real number comes.
2. **The wake fire dies 20 minutes in.** If he spends those minutes looking round or looting the hold, F1 dies before he learns to feed it, and he is at a cold start with 17 m to the next heat. That is the lesson, but it may feel like a trap on minute one. A slower die (40 minutes) is the safer start.
3. **F1 is the only bridge between north and south.** Unfed, it splits the field at 20:20, so a player who misreads lesson 2 loses the south (tail, ammo locker) for the night. That is a strong price; I think it is right, but it is a design choice.
4. **The hops depend on fire reading through fog.** In the stills, flames read to about 50 m. If Unity's fog hides a fire before about 35 m, the long hops vanish (F1 → F9 29 m, F1 → F3 28 m).
4. **Fuel fires burning for 1-6 hours is a stretch.** Real fuel spills burn out much sooner. The long ones need something else burning: cargo, tyres, oil-soaked insulation.
5. **The hold blocks F4 → F6** (28 m, behind the hold), so the east side reaches the nose only through F1.
6. **This is a much bigger site than v02.** v02 was a 30 x 120 m strip; this is about 140 x 140 m. It means:
   - 13 named pieces, plus 7 bodies to loot.
   - 9 fire lights at once. Only the nearest 3-4 should cast shadows.
7. **The stumps may invite questions.** If they look like wood, he will ask why the axe cannot cut them. They must read plainly as charred and frozen.
8. **The shiver point and the death distance are mine,** not Coder 3's: shivering at half the budget, death at twice it. They decide whether a misread scares or kills.
9. **Some numbers are guesses, not tested:** every die time, every ring size, the 45 m sight distance, the 40 m budget with coats, and the size of his big fire's ring (10 m).

## What it needs
**Art (grey box first, then models):**
- Thrown seat row.
- 5 pallets and 6 burst cargo crates (the crash-only wood).
- Cargo ramp door.
- Right engine and wing root.
- Cabin floor section with seat stubs.
- Galley box with crew lockers.
- Life-raft canister.
- Cargo container.
- 3 burnt stump variants.
- A small low wake fire (F1) and its cold ash bed.
- Fire beds for 9 crash fires: fuel spill, burning cargo, burning engine.
- Coats on the 7 crew bodies.
- The v02 hulls, kept as they are.

**Coder:**
- **Fire timers:** each crash fire goes out on its own timer, fading over about 10 minutes rather than snapping off. F1 must be feedable (sticks add time) and must leave a visible cold ash bed.
- **Cold steps:** shiver at half the budget, hard shiver + grey view + slowing past it, death at about twice it (first-night proposal).
- **Warmth rings:** a ring per fire that refills his cold budget (real numbers from Coder 3).
- **Fire visibility:** the flames must read through fog up to about 45 m.
- **Lights:** only the nearest 3-4 fire lights cast shadows.
- **The axe:** it cuts pallets, crates and floor boards into sticks.
- **Loot:** searchable bodies (coats) and lockers.
- **The big fire:** built in the nose from carried sticks. It needs a wood count that the nose pile alone cannot meet.
- **Shelter check:** the hold counts as exposed.
- **Spawn facing:** turned 54 degrees, to face the nose.

**Level Designer (me), once approved:**
- Move the tail and extend the trail.
- Place the pieces and fires.
- Turn the trees within 45 m into stumps.
- Write the new points.json for the Coder.
