# Brief: Coder 2 (PC1), Sat 5 Dec: Fight Gym + swarm test
Lead, 2026-12-05 ~10:15. Director approved ~10:00 (SAFE: fight only, not touched by the new engine idea).

**Where:** PC1 laptop. `git pull --rebase --autostash`, then branch `coder2/fight-gym` from `main` (9e4809d3 or newer).

## Goal
From `reports/Lead - Playtest 2026-12-04 plan (for approval).md` (Fight Gym section) and the week plan item 3:
1. A **Fight Gym** map: flat arena, spawn controls for each raider type, third-person player, a rate-this-fight panel for the director.
2. A **swarm tech spike**: 300 Swarmlings on screen at 60 fps on the director's PC, third person. Plain-data raider sim (not one GameObject brain per raider). Measure ms/frame at 100 / 300 / 500.

## Done when
- The Gym opens from the F1 bench menu, and the director can spawn and fight.
- Swarm numbers are in `reports/Coder 2 - Fight Gym and swarm test.md` (fps / ms at 100 / 300 / 500, GC per frame, what limits it).
- Commits on `coder2/fight-gym`, pushed; a message to the Lead (under 10 lines). The Lead checks before any merge.

## Stop when
Done, or blocked on a shared file (ask the Lead; Coder 1 owns them), and send a progress line at 13:00.

## Don't touch
Shared files (GameState, Knobs except new fight_* rows, In, IsoCamera, Hud, Bootstrap, Layout, EngineCore, Engineer). Note: Coder 1 makes a small E1/E2 change in the fight files today (raiders turn on you; 12 m aggro). Pull before editing those lines.

## Open questions
To the Lead.
