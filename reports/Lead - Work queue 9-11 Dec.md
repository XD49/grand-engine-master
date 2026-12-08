# Work queue, Wed 9 to Fri 11 Dec 2026

Written by the Lead, Wed 9 Dec. The director asked for a long queue ("you work really fast, we have to have a lot of work queued up"). One job at a time per coder, in this order. Each job: own branch cut from the newest `explore/frontier-ring1`, suite green, push, report the tip with `git rev-parse HEAD`, short finish note. Only the Lead merges. Main is never touched by game code. No deletes or force-pushes.

**Hardness rule for every job:** the game must be hard. A change may add danger or cost; it may not remove one. Every new number is a knob.

**Freeze for the director's Friday play:** Thu 10 Dec 20:00. After that only fixes. Anything not proven by then ships behind its knob, switched off.

## Coder 1 (home PC, the game itself)
1. **W1** (running): whole-slice walk check + review fixes F1 to F7.
2. **RAID-3:** the four-legged raider replaces the grey enemy (knob `ring1_enemy_raider4`). Briefed by message.
3. **SNOW-1:** falling snow. Brief in `Lead - Ring 1 briefs (pass 1).md`.
4. **HARD-1, five number changes** (cap about 200 lines):
   - Repair costs a share of the building's price (knob, start 50%, rounded up, at least 2 scrap) and takes 6 s, not 3.
   - Health comes back only at the bunk, at 0.2 a second (was 1 a second anywhere warm).
   - The raider is faster than the player in a straight line: 7 m/s against 6, but turns slowly (knob, start 90 degrees a second), so you escape by dodging round buildings, not by running.
   - Death costs more: what is in your pockets drops where you died along with the sack, and the home fire loses half of its remaining fuel.
   - The bunk warm spot only holds you just above freezing; it does not warm you up.
   - Tests for each. All five are knobs, so the director can soften any of them in play.
5. **SAVE-1, one save** (cap about 400 lines): the world saves when you sleep at the bunk and nowhere else; one slot; loading puts you back at the bunk. First find out what the ring 1 state needs (belts, ruins, fuel, sack, sledge, raid clock) and report anything that cannot be saved cheaply before building.
6. **STORM-1** (cap about 350 lines): a storm every so often (knob, start 12 to 20 minutes apart, lasting 3 to 5). A warning 90 s before: wind sound placeholder off, so the warning is visual (the fog darkens and the snow goes sideways). During it: sight drops to about 8 m, warmth drains twice as fast, burners use fuel 1.5 times as fast, raids still come. Uses the one heat field and the SNOW-1 particles.
7. **RAID-4** (cap about 300 lines): raiders pick targets that hurt: the burner keeping the field alive first, then a belt in the middle of its run, then the nearest building. Armour plates: the first hits knock plates off (they fall as pieces) before the body takes damage.
8. **HEAVY-1** (cap about 300 lines, grey box only): a slow heavy enemy (2 m/s, 10 times the raider's health) that ignores the player and walks through the base to the home fire, breaking what is in its way. Comes with every third raid (knob).
9. **SNOW-2:** snow floor with tracks and heat melt. After the director's Friday play.

## Coder 2 (PC1, bench scenes, new files only)
1. **EXP-1** (running): the 1 km exploration test world. Brief: `Lead - EXP-1 brief (exploration test world).md`.
2. **CHAR-1:** the player character on a bench. The Lead supplies a rigged model with walk, run and idle clips (made with Tripo, under `ArtSource/Creatures/Master/tripo_v02/`). The job: import as a Unity humanoid, a small animator (idle, walk, run blended by speed; aim as an upper-body layer), a bench scene with the game camera, stills and a clip. Brief follows when the model is ready.
3. **EXP-2:** the next exploration step, decided from the director's verdict on EXP-1 (likely: two biomes, the storm on the radar, world rules for 3 to 5 km).
4. **NIGHT-1 (bench first):** night on the exploration bench: darker and colder, a hand lamp that burns fuel, raiders drawn to the light.

## Parked by the director (9 Dec)
- Things wear out. Fuel is never enough (may return in ring 2 as "this source is too small, find another").

## What the Lead cannot promise
- The Lead checks every job by reading the code, not by playing. QA on PC1 is stopped while the director uses the laptop. More features before Friday means more that nobody has played.
