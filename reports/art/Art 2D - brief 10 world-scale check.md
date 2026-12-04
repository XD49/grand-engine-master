# Art 2D: brief 10 check (world-scale rules)

## What I understand
1. The factory is plain data ticked at 20 Hz. Art is a view only: animations and VFX may be skipped or simplified far away, and no art may carry game state (rule 1).
2. There is no object per item. Items are drawn instanced near the player, so there is no art for single physical items: no scattered loot, no knocked-off items. Spills are drawn as a count pile (rule 2).
3. Third person is the main view; iso is only build mode. I judge every size, read and prompt from eye height (about 1.7 m) first, then from iso (rule 7).
4. Far rings get something about every 200 m later. I promise no dense far content now: we reuse kits and landmarks (rule 10).
5. Far away there are no GameObjects and no colliders. Co-op is ready, so view tools like Look round, Plan cut and High view are per player, local and view only. The ground is flat. Distance is real.

## Art work that breaks a rule, with fixes
- **Sizes judged from iso or far views, not eye height (rule 7).** This covers the ruin v05 sheet, the turntables, the M1 grey-box x-ray renders and the creature sheets.
  - Fix: every sheet gets an eye-height row (a 3rd-person camera at 1.7 m, 4 m back) before any iso view. Nothing is locked, so this is Art's own change and starts with the next version of each item.
- **Engine VFX and the ruin restore animations (puffs, crown lights, wake frames, crane set-backs) (rule 1).** They are fine as view only.
  - Fix: tag them "view-only, skip when far" in the hand-over notes, so code can drop them past view range. No design change.
- **Ruin v05 debris fans and corner rubble (rule 2).** These are static art meshes with no colliders, not items. OK as they are.
- **Per-item art:** I found none in Art's own designs. If a design asks for items flying off a belt or a hit-spill, Art will draw it as a count pile with a puff, not as single items.
- **Dense far-ring content (rule 10):** Art has promised none.
  - Answered by home through the Lead: yes, the Deadblock nest and the outpost art become one reusable landmark kit. Not now: a concept sheet comes later, and there is no 3D until phase 3.

World rules check: rules 1, 2, 7 and 10 (all four are covered above).
