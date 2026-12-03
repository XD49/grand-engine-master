# Session log 2026-12-03: world plan, co-op, third person, rebuild approved (Lead)

## Done and decided (all in reports/Studio - Locked.md)
- **world-size** (6995cda): Valheim-style world, test at 3-5 km; Factorio-style outposts that keep producing. Research: reports/explore/Lead - How Valheim builds its world (research).md, Lead - How Factorio keeps outposts running (research).md.
- **world-rebuild-first** (c49cef3): factory rebuild → Milestone 1 → world.
- **coop-plan** (9d9af03): host-authoritative; the rebuild is co-op ready now (Cmd queue, stable IDs).
- **main-pov-3rd** (fe7dc78): third person is the main view, iso = build mode (B).
- **sim-view-split-plan** (2f86352): director "Approve" on reports/explore/Coder 1 - Sim-view split plan.md. 20 working days in worktree D:/Game Dev/GE-rebuild, branch coder1/sim-split. API freezes day 9, then Coder 2. Merge only when golden numbers match + director plays it. Third person right after.
- Shared memory for the office: reports/shared-memory/ + tools/studio/sync-memory.sh (07f0314). Run it after every memory change.
- Coder 2 restarted (branch coder2/fight).
- LD landmarks v1 committed (8e851e9), images sent to the director.

## Open / waiting
- **Coder 1** (local_34151e61-5289-4f54-851c-2bd3ada03a46): told to finish the golden-number report, then start day 1. When the report comes: commit it with the bench + tools/bot/run.sh, then merge origin/coder2/fight (29750f9 tier 2 pry bar, c32b28a fight feel) after tests. Ask PC1 for a long bot run reaching tier 2 and 10-run ranges of bot 20 and bot 60.
- **Coder 2**: on item 3 (Knocker A live). Check `git fetch origin coder2/fight`; review + test before merging.
- **Director, landmarks v1** (reports/Level Designer - Landmarks v1.md): ring distances (Home 0-150 / Outskirts 150-600 / Wilds 600-1400 / Deep 1400-2000 m), the three landmark types (pylon / fallen engine / stack), 150 m beacon or growing with the engine. Lock the answers and relay them to the LD.
- Director eye check of the fight feel; heat A1 playtest + luck 0.01 vs 0.003; AudioListener placement; board card lead-playtest-2.
- **Office sounds** (heat tone C→B at 70%, raider tells v2, shift A/B mix): NOT applied. Director: "not yet.. just ask for information".
- Not mine, leave uncommitted: reports/board/status.json, LD greybox v07c, FrostCrust r5, T19_Calib textures, ArtSource/Board htmls.
