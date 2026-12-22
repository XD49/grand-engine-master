# LD-CRASH-3: the crash site as a debris field (Level Designer, 22 Dec 2026)

**Update 2 (same day): the two lessons.** The director wants the field to teach, with no text: (1) leaving a fire is dangerous, (2) fires do not last the night: he finds a stop gone cold when he comes back (director's correction, same day: no staged death in front of him). The fires were re-spaced and re-timed for this; see `LD-CRASH-3_lessons.png` and "The two lessons" below.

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
- `LD-CRASH-3_night_shrink.png`: the same field at 20:00, 22:00, 23:00 and 00:30. The fires go out from the edge inwards, so the field shrinks toward the nose.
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

**Fires (F1, F3-F10; F2 at the hold's mouth is gone):** each warmth ring is a guess of 2.5 m + 3.5 m x fire size, so 4-6 m (F1 only 3.9 m). Each burns 1.5-4.5 hours (guesses), none the whole night. Out by:
- F8 (impact scar) 21:30, F3 (torn engine) 21:45, F9 (ramp) 22:00, F10 (right engine) 22:15, F5 (tail) 22:30.
- F4 (wing fuel) 23:00, F1 (his wake fire) 23:30, F6 (on the way to the nose) 00:30, F7 (nose break) 02:00.
- After that, his own fire is the only heat in the field.

**The loop:**
- **Tonight's things are close:** wood, and coats off the dead crew.
- **Tomorrow's things are far or behind hops:** scrap, the ammo locker, craft parts.
- **The wood:**
  - The pile at the nose is enough to light the fire, not to last the night.
  - The rest has to come from the hold crate, the pallet spill and the ramp crates.
  - The ramp crates are 1 hop away, and their fire goes out at 22:00.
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

**Lesson 2: fires do not last the night.**
- Every crash fire burns long enough to trust it and go exploring, and none lasts the night. Nothing dies in front of him on purpose: he learns it by coming back.
- **The return route (on both plans, orange):** about 21:00 he goes south for the tail: F1 to F3 (19 m cold), F3 to F5 (16 m). He loots the tail and the torn engine. Heading home about 22:00 he looks for F3, his stop on the way down: it went out at 21:45. Cold ash, and F5 to F1 is 54 m.
- **What he does then:** he sees F4 still burning off to the side (38 m, clear line) and goes for it: 27 m of cold, 2 m over the budget. He arrives shivering hard with some health gone, warms up, then F4 to F1 (18 m) home. The lesson costs him on the way back; it is not a show.
- **If he misreads it** he waits at F5: it goes out at 22:30 and F4 at 23:00, so waiting only makes it worse. Past 23:00 the south has no way home and the cold kills him. On the first evening the fires leave him about an hour of slack, so a first misread costs health, not his life.

## Cons first
1. **The lessons are tight on the numbers.** The first hop is 17 m cold against a 25 m budget, so he arrives with 8 m to spare. If Coder 3's budget is under about 20 m, the first hop fails and the lesson turns into a death; if it is over 35 m, he never shivers and there is no lesson. Every fire must be re-spaced when the real number comes.
2. **Lesson 2 only lands if he goes south about 21:00.** If he goes earlier, F3 still burns on his way home and he learns nothing yet; if he goes later, he finds F3 out on the way down, which is a warning, not a cost. Other stops teach the same later (F9 at the ramp, F4 at 23:00), but the timing is not under our control.
3. **The way home is 2 m over the budget.** That is the price I want: hurt, not dead. If Coder 3's numbers make the cold harsher past the budget, F4 must move 2-3 m closer to the tail.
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
- Fire beds for 9 crash fires, each with a cold ash version: fuel spill, burning cargo, burning engine.
- Coats on the 7 crew bodies.
- The v02 hulls, kept as they are.

**Coder:**
- **Fire timers:** each crash fire goes out on its own timer (out-by times above), fading over about 10 minutes rather than snapping off, and leaves a visible cold ash bed with no warmth.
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
