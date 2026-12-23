---
name: wreck-finds-decisions
description: 12-23 director's answers on what crash-wreck finds do (coat worn at once, flare lure, no hunger bar, food = warmth + stamina but must differ from Valheim)
metadata:
  type: project
---

12-23, director's answers to Systems' SYS-WRECK-1 (`reports/systems/sys-wreck-1/`), numbers are proposals to tune in play:
1. "yes agree": he may wear a dead man's coat at once, half strength (+3 degrees); the bench makes it full clothes (+6). This amends [[frozen-soldiers-first-clothes]] (clothes were to be made only).
2. "Yes": fine that the coat removes the greedy player's cold damage on the first evening (fits "first night need not be that hard").
3. "Yes increase warmth and Stamina. However how can we make it different than Valheim": no hunger bar; food gives warmth AND stamina; it must be our own system, not Valheim's. OPEN: how. Systems runs SYS-FOOD-1 (three options; Lead's starting idea = food is carried heat, only works hot, cools in the pack).
4. "Yes": a thrown flare pulls machines to its light and heat (systemic rule, see [[systemic-game]]); drop it if it feels the same as the [[flashbang-escape-idea]].
5. "Yes": cut scarf, gloves, goggles for now (gloves return with climbing gear, goggles with storms).

Kept items: coat, tin of food, matches, flare, blanket, ammo case, first craft = ammo at the bench (1 powder + 1 metal = 45 rounds).

**How to apply:** nothing is built yet; searchable crash bodies and the items go to the crash-site coder after food is decided. Known bug to route: machine scrap and soldiers' cloth share the item id "scrap" (SwarmLife.cs:525, FrozenDead.cs:105).

**12-23, minutes later, food DECIDED simpler:** director rejected the Lead's "carried heat" idea: "I think it is too complicate. I think we just need to eat at the fire only. Dont need to carry hot food." Rule: tins are eaten only at a burning fire; eating gives one fed-and-warm state (warmth + faster stamina return) for a set time; no item heat, no slots, no hunger bar. Systems specs the numbers (SYS-FOOD-1). Lesson for the Lead: he wants the simplest rule that ties to the fire; do not add tracking systems (see [[fire-easy-juggling-hard]], [[one-point-per-sentence]]). A flask for one hot drink = possible later gear, not now.

**12-23 food concept AGREED (director):** "I agree with the food as in general concept. Food heated give heat and stamina + health regen. Food cold give only stamina + health regen and it is less effective. Later we can have heat containing flask. Can you propose a full food system for me." So: hot (heated at a fire) = warmth + stamina return + health return; cold = stamina + health return only, weaker; flask = later gear. Health return from food is new. Lead gave an outline (one fed state, 3-4 foods, found in wrecks); Systems numbers it as SYS-FOOD-2 (`reports/systems/sys-food-2/`). Open questions put to him: is food the only way to heal; found-only or one renewable source later; time counting only away from a fire.
