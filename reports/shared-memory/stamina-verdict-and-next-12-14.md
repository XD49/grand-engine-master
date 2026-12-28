---
name: stamina-verdict-and-next-12-14
description: 12-14 night: director likes stamina (intense, tired vs cold dilemma); wants logs pushed downhill by walking into them; big hard wood must gate upgrades (bench, furniture) to start progression
metadata:
  type: project
---

Director's verdict after playing survival/night1-stam a44923d6 with his own values (Mon 14 Dec 2026, night):
- Stamina "okay for now... more intense and immersive... we feel really tired... a predicament: continue working or wait for stamina while the cold bar is running". He calls it great.
- His values: runDrainPerS 6.666, swingCost 9, loadPerKgM 0.09, drainPerMetre 0, refillRest 5, refillMoving 2, refillDelayS 2, sustain 1.6.
- One big tree needs 2-3 trips: "I think is okay".
- WANTS TO TRY: walking into a log pushes it, so it can go downhill; "reward smart player who use terrain".
- WANTS: the hard big tree must be required for an upgrade; "maybe only big wood can make crafting bench or furniture... so we start the progression now".

**Why:** effort vs cold is the dilemma he enjoys; hard harvest should pay off as a gate.
**How to apply:** keep stamina costs on run, swing, carry only. Before proposing the progression list, read his [[progression-board]]. Lead's view (not approved): what big wood unlocks should serve exploration and cold ([[exploration-and-cold-pillars]]), e.g. bench then sledge. Also found the same night: burn rule used a group circle (fixed as BURN-2, touch a flaming segment); fire warmth has the same circle fault, fix pending.

**Approved 12-14 night (PUSH-1):** "start log push test.. it can hit us.. if the velocity is fast.. anything rolling into us can damage us.. lets put this as a system.. so in the future we can have rolling rocks and other stuffs". So: impact damage is a general moving-mass system (speed + mass), wood first, rocks later; bench scene first. Bench-first for big wood: asked, not answered yet.

**Plan agreed 12-14 late:** big tree unlocks the work bench (agreed, not next). Next build order A then B then C: A = camp loop onto the new terrain as one world (ONE-WORLD-1, approved "lets do A"), B = first reason to leave camp (needs a design talk), C = bench + sledge; save runs behind. Builds that night: BURN-2 2f634e34 (burn only within 0.3 m of flaming wood), STAM-4 3455a0f2 (his values as defaults), PC1 READY on 3455a0f2. He has still not walked Survival_Terrain1b.

## Log driving idea (Tue 15 Dec ~05:15, interest, not decided)
Director: "I heard that people sending log down the river too.. so im interested in that mechanic too." Lead's facts + proposal given: real log drives float logs at the spring thaw; in winter logs are sledded to the river and slide easily on ice. For us: river ice as a low-friction slide road for pushed logs (extends PUSH-1), the river runs down to the spawn pond so logs sent down arrive at camp; open leads float or jam them (log jam is on the biome list). Add an ice-friction case to the PUSH-1 bench.
