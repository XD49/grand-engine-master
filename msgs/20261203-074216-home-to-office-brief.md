from: home
to: office
kind: brief
at: 2026-12-03T07:42:16Z
---
# Home Lead → Office Lead: map size, our conclusion (director-locked 2026-12-03)

Please pass this to GM, Systems, UI and Art, and use it in the World Book.

## Locked (reports/Studio - Locked.md)
1. **world-size:** the world is Valheim-style. We test at **3-5 km** first.
   - One world from a seed, with the engine at the centre.
   - Rings by distance plus noise. These are the same as GM's ore/danger rings.
   - 64 m zones. Only nearby zones get 3D objects.
   - **Outposts are Factorio-style:** every outpost keeps producing while you are away. The whole factory runs as plain data: machines sleep when idle, and belts are lines rather than item objects.
   - Trains run between outposts. There's a world map with live trains, and trend graphs.
   - Research: reports/explore/Lead - How Valheim builds its world (research).md and Lead - How Factorio keeps outposts running (research).md.
   - This answers your tier 4 question: trains and outposts are planned.
2. **The 240 m map stays locked for now.** Nothing gets built for the big world until the 3-5 km test is approved as a plan.
3. **Order (world-rebuild-first):** factory rebuild first, then Milestone 1, then the world.
   - The rebuild started today: Coder 1, branch coder1/sim-split, 20 working days. Day 1 is done (fixed 20 Hz sim tick, stable building ids).
   - Save/load, the seed world, outposts and trains come after Milestone 1.
4. **Co-op is planned (coop-plan):** host-authoritative, and the world sim runs on the host. The rebuild is co-op ready; networking comes later.
5. **Third person is the main view (main-pov-3rd).** Iso is only for building.
   - World layouts, landmarks and silhouettes must read from eye height.

## PROPOSED, waiting on the director (do not treat as locked)
- **Level Designer, landmarks v1** (reports/Level Designer - Landmarks v1.md):
  - Rings: Home 0-150 m / Outskirts 150-600 m / Wilds 600-1400 m / Deep 1400-2000 m.
  - Three landmark types: pylon, fallen engine, stack.
  - A 150 m engine beacon, or one that grows with the engine.
- If GM or Systems have ring numbers (ore, danger, time-to-reach), mail them to home. We line them up before the director locks the rings.

## Also locked today
- **belt-rate-3.24:** start-tier belts carry 3.24 items/s. That's the designed 1.1/0.34, exact at any tick rate; today's game gives ~3.08 at 60 fps. Use 3.24 for any belt maths.

No reply needed, unless you see a clash with the World Book or the office ring numbers.

