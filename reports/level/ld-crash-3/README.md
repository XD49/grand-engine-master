# LD-CRASH-3: the crash site as a debris field (Level Designer, 22 Dec 2026)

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

**Fires (F1-F10):** each warmth ring is a guess of 2.5 m + 3.5 m x fire size, so 4-6 m.
- Small far spills go out first: F8, F9 and F10 at 21:00.
- The south goes next: F3, F4 and F5 at 22:00.
- Then F2 and F6 at 23:00, F1 at the hold at 00:30, and F7 at the nose break at 02:00.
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
- No hop: the hold (2), the seat row (3), the pallet spill (4) and the left wing (5).
- 1 hop: the torn engine (6) and the cargo ramp (8).
- 2 hops: the nose (1), via F6. Also the tail (7) and the right engine (9).
- After the big fire: the cabin floor (10).
- With coats: the galley (11, blankets) and the impact scar (14).
- Day only: the raft (12) and the container (13).

## The three LD-LEAD-1 findings, now solved in the field
1. **Wake facing:** he now wakes facing the nose (turned 54 degrees left). His wake still shows F7 at the nose's torn end ahead.
2. **Sight line:** the trees around the wreck are burnt flat, so the line from the wake spot to the nose is clear (ray check).
3. **The hold as a false shelter:** it is still open at both ends. It is marked "exposed" on the plan, and the shelter check must say so. F1 at its mouth goes out at 00:30, so it is no place to spend the night.

## Cons first
1. **The nose is 2 hops away, not 1.** The straight line from the wake spot is 37 m, and 31 m of it is cold, which is over the 25 m budget. The warm way runs F1 → F6 → F7: 13 m of cold, then 8 m. But F6 goes out at 23:00. After that, the hold and the nose are separate islands, and the walk between them is 31 m cold. That is the drama I want, but it may feel unfair on the very first night. If it does, a small fire or LD-LEAD-1's ember trail on the straight line would fix it.
2. **Everything rests on the numbers.** With a 25 m budget the core is generous: four pieces need no hop. If Coder 3's real budget is shorter, the gaps must be re-spaced. The tail hop (F3 → F5, 24 m cold) and the ramp hop (F1 → F9, 23 m) break first.
3. **The hops depend on fire reading through fog.** In the stills, flames read to about 50 m. If Unity's fog hides a fire before about 35 m, two hops vanish: F3 → F5 (34.5 m) and F1 → F9 (33.7 m).
4. **Fuel fires burning for 1-6 hours is a stretch.** Real fuel spills burn out much sooner. The long ones need something else burning: cargo, tyres, oil-soaked insulation.
5. **The hull blocks some sight lines.**
   - F1 → F7 and F2 → F7 are blocked by the hold.
   - From the big fire in the nose, F1 and F2 cannot be seen. The way back from the nose relies on F6.
   - A fire at the hold's north end would fix this. I left it out to keep the nose an island late at night.
6. **This is a much bigger site than v02.** v02 was a 30 x 120 m strip; this is about 140 x 140 m. It means:
   - 13 named pieces, plus 7 bodies to loot.
   - 10 fire lights at once. Only the nearest 3-4 should cast shadows.
7. **The stumps may invite questions.** If they look like wood, he will ask why the axe cannot cut them. They must read plainly as charred and frozen.
8. **Some numbers are guesses, not tested:** every die time, every ring size, the 45 m sight distance, the 40 m budget with coats, and the size of his big fire's ring (10 m).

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
- Fire beds for 10 crash fires: fuel spill, burning cargo, burning engine.
- Coats on the 7 crew bodies.
- The v02 hulls, kept as they are.

**Coder:**
- **Fire timers:** each crash fire goes out on its own timer, fading over about 10 minutes rather than snapping off.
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
