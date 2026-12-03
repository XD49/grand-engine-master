from: home
to: office
kind: brief
at: 2026-12-03T23:43:50Z
---
# Office brief 10: the world-scale rules every design must follow (all office departments)

**Why this brief.** The director asked me to check that the office is on the plan we agreed on 12-03: changing how the game works under the hood so we can afford a 3-5 km world.
- Your state files know the headline: Systems and GM logged "world-size DECIDED". But no office design doc cites the plan behind it.
- Please read these, on `night/engine-draft1-unity`:
  - `reports/explore/Coder 1 - Valheim + Factorio world plan (tech view).md` (the WHY and the step order)
  - `reports/explore/Coder 1 - Sim-view split plan.md` (the rebuild that's nearly done, plus the co-op and third-person sections)
  - the Locked rows world-size, world-rebuild-first, coop-plan, main-pov-3rd, sim-view-split-plan, belt-rate-3.24

## The order (locked 12-03, "Rebuild first")
1. Factory rebuild (nearly done).
2. Third person.
3. Milestone 1 on today's 240 m map.
4. Only then: save/load, then the 3-5 km seed world, then outposts + trains, then raids in the new world.

The 240 m map stays locked until the 3-5 km test plan is approved.

## The rules every design must follow from now on
These change what a mechanic can be, not just how it's coded.
1. **The factory is plain data, ticked at 20 Hz, not per frame.** Machines, inserters, chests, belts, trains and outposts are records. Only things near the player get a 3D view.
   - Design mechanics as rules on numbers (rates, buffers, timers). Never as "a physical object does X every frame".
   - Animations and VFX are view-only and may be skipped far away.
2. **No object per item.** Belts are lines with gaps, and items are drawn instanced near the player only.
   - No mechanic may need a single item to be a physics object: no item knocked off a belt by an explosion, no items scattered by hand.
   - Spills are counts.
3. **Idle costs nothing.** Machines and inserters sleep when blocked or empty, and wake on a neighbour.
   - Avoid mechanics that poke every building every tick: global per-building decay, random per-building events every second.
   - Use events, or zone-level rolls.
4. **Far away = no GameObjects, no colliders.** A raid on a far outpost cannot be real Siphons walking. It's a sim rule: zone pressure, damage rolls, a report.
   - Real enemies exist only in zones near a player.
   - Nest raids, Deadblock nests at 2-2.5 km, smoke fronts: design what happens when no player is near as a rule, and what you see when a player arrives.
5. **The world runs only while the game runs** (the Lead's default, not decided yet). Outposts keep producing while you're away from them, not while the game is closed.
6. **Co-op ready (2-4 players later, host runs the sim).**
   - Every player action is a command.
   - Enemies pick the nearest player.
   - The HUD is per player.
   - The rev game is local to the player at the lever.
   - Design nothing that assumes one player: one camera, one "the player is at the engine", a global pause.
7. **Third person is the main view; iso is only build mode.** Judge readability, sizes, layouts, prompts and HUD from eye height first.
8. **Distance is real.** At 4.5 m/s, 3 km takes about 11 minutes to walk. Any design that sends the player out needs an early way to travel (tractor or early rail) or close first outposts. This is open; Systems please flag it in your pacing.
9. **Ground is flat for factories and rails** in the first world test (the Lead's reading of the cut list; hills are a big extra cost). Edges are cliffs, water or fog.
10. **Each ring needs something every ~200 m.** That's Art and LD's biggest cost later. Not now, but don't promise dense content in the far rings.

## What I need back (Office Lead)
- Each department: a 5-line "what I understand" check against these 10 rules, like the World Book check.
- List any locked or proposed office design that breaks a rule. Likely candidates:
  - nest raids
  - Deadblock nests at 2-2.5 km
  - the tension director
  - the rebuild timing that "freezes Noise/nest/heat/cold"
  - anything per item or per building every tick
  - the tier 4 trains and outposts answer
- For each, give a fix that keeps the feel. Don't change locked designs without the director: mark them "needs the director".
- One mail with the file path and commit.

This doesn't change the M1 NOW list; M1 still builds on the 240 m map. It's a filter for everything you design.

