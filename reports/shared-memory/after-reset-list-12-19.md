---
name: after-reset-list-12-19
description: READ after the 12-19 token reset: the full list of work moved to after the reset, in order, kept at the director's request (12-18); tick items off here as they are done
metadata:
  type: project
---

Director, 18 Dec 2026: "Please keep the list of all the things we move to do after reset." Shown to him the same day. Update this file as items are done or change.

**A. First, to get him playing (home PC, branch coder4/pull1-wip @ d791650e)**
1. Coder 4: one windowed check of the build: near soldier in sight from the start, search, clothes at the bench, clothes lost on death, searched look still; then READY.
2. Director plays: cold start, find a soldier, make clothes, wind and the rock bank at night, 1 km view, cheaper stamina.
3. Put the same build on the laptop (Coder 2 merges) if he wants to play there.

**B. Next builds, in order**
4. Coder 2: GATHER-PLAY stage 1, thaw with a fire nearby, standard playground ([[gather-play-plan]]). Open ask: add "strike the wet seam"?
5. Coder 2: building day 2 (grid, B ghost, stick posts and walls, remove, walls block wind), then day 3 (log columns, beams, floor, roof), then switch building on in Survival_Loop.
6. Coder 2: FixPlay 4 failing checks at the new start site (30 min triage).
7. Coder 4: move the frozen soldiers out of the camp code into a per-biome list (what lies there, how much, by which cause), only if he likes them.
8. Fix WALK-PLAY to the playground standard (3 breaks); WALK-PLAY day 2 still on hold.

**C. Talks with the director (no building before)**
9. Stage 2: scrap as one unit, the thaw tool made from the first scrap, the exact mechanic (Lead's seeds: aim, rhythm, heat-then-strike).
10. Materials per place, starting from what a soldier carries; the fourth material from high or dangerous ground.
11. What pulls him UP the mountain.
12. Night: what to do during it (crafting by the fire, sleep skip when the camp is good).
13. Enemy talk, with gun hunting and zombies in it. Traps + heat bait stay PARKED until he raises them.
14. Human or machine soldiers (Lead assumed human-shaped, clothed).
15. Naked first night 4 degrees worse: keep or soften. Night balance after he plays.
16. Fire: flame look on stick bundles (FeetOf hook); wind no longer blows flame off wood in a fire over 1 kW; can stick walls burn; Coder 4's catch-rule change.
17. Rock bank lee is 3.3 m not 4 m: higher bank or kinder rule.
18. Items on death: lost (now) or dropped.
19. Radar map; stone + sledge (sledge = first thing that makes making easier); packed snow sealing walls; fog-variety days.

**D. Art / Sound / tools**
20. Art: frozen soldier with a few poses, upright marker, rock bank, clothes on the body (naked start look), reeds are NOT needed now.
21. Art: check the video-to-motion tool ([[video-mocap-reference]]) with one 10 s loaded walk; payment = ask first.
22. Sound: real shave/knife recording; cloth search sound; later engine/crank recordings. All CC0, unheard placeholders need a human ear (match strikes, wind rise, death).
23. Head-turn IK; the recorder app.

**E. Housekeeping (Lead)**
24. Merge coder4/pull1-wip into survival/oneworld only on his word.
25. Replace the WoodAxe reflection with a proper accessor at the merge; 2 old WarmNearest tests fail since FAST-1 (update the tests).
26. Shorten MEMORY.md (over its size limit).
27. BuildPlay scene never play-checked on the home PC (Unity hung twice at start-up).

**Added 12-19 (decided with the director):**
- B5 changes: building day 2 = stone slab grid block (first, from river rocks, ~4 m radius, 1 m cells, flat ground only, steps allowed, block sets grid direction), fire burns on the slab, then stick walls on cells; lean-to and bench redone to sit on the grid; numbers shown for fine-tuning. See [[build-grid-block-idea]].
- One named part per enemy type: decided ([[thaw-siege-design]]).
