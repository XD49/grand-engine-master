---
name: direction-v4-survival-first
description: 12-10 director's new direction: start over; Valheim-scope survival ("Subnautica in the snow" + fighting), building/terraforming/biomes/3-5 km; no commitment to factory, automation or Engine (maybe late game)
metadata:
  type: project
---

Director, Thu 10 Dec 2026 (~06:30), after the health check ([[code-health-check-12-10]]) and the strip-down talk ([[need-loop-automation-late]]):

- "It's time we move on." The factory idea is proven not fun yet after 2-3 weeks of trying.
- Wants a game **similar to Valheim in scope**: building, terraforming, biomes, map ~3 to 5 km. Same concept: **Subnautica in the snow**, but this time we can **fight enemies** too.
- **No commitment to factory, automation or the Engine concept yet**; may explore them in the late game. Make the first concept work before going further.
- Rebuild: clean start inside the same project (walled-off area, rewrite system by system, carry rules/numbers/look); if finalised that the old game is not wanted, delete it (tag first).
- Asked: how do we plan it better this time?

**Lead's answer given (awaiting his yes):** agree to move on; "Valheim scope" is the destination, not the plan; plan = foundations decided up front (terrain with height + digging, world size/streaming, save, co-op-ready, no global state), then one proven loop at a time, each a fun check played by him; a written not-now list. Terraces were chosen for a factory grid: with terraforming and no factory, natural terrain with levelling fits better (flagged, not decided).

**How to apply:** this supersedes the factory-first memories (dream-game-vision "factory main", design-frame-factorio-helldivers, factorio-scale-tech, ring-1-slice-approved, engine-found-second-base as a commitment) once he confirms the plan; do not propose factory/automation/Engine work unless he raises it.

**CONFIRMED ~06:50:** "Stop the old plan." He agrees with everything in the Lead's answer: foundations first (terrain with real height the player can dig and level; world to 3-5 km loaded in pieces; saves record the player's changes; co-op can be added later; no hidden state between plays), then the stages, starting with an empty snow valley ("the valley we walked just now is already more interesting than what we have done so far"). **Pace: go slow.** Start from the first minute, the first feeling; he checks the feel of every small first step; it must feel good from the beginning. Foundation is being DISCUSSED with him before any plan is written. Coder 4 stopped (RAID-FIX-1 + OLD-1 closed). Lead's foundation picks offered: heightmap terrain (not voxel) + a separate snow-depth layer; first question to him: does he need player-dug caves/tunnels.

**Stage 0 tests APPROVED and briefed ~09:20 Thu 10 Dec:** old game tagged `old-game-ring1` (52f7c099); briefs `reports/Lead - Stage 0 tests (briefs).md` + foundation sheet on the trunk (d8563967). New code in `GrandEngine/Assets/_Survival/` behind asmdefs (no old code, no Knobs, no Play statics). Seats: Coder 4 S0-CORE (branch survival/core) then S0-WORLD; Coder 2 (laptop, needs the director's paste) S0-SNOW; Coder 3 S0-DIG after ZERO-1 in a fresh chat. Merge survival/core first, then tell the others.
