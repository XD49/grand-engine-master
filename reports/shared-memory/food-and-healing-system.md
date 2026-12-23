---
name: food-and-healing-system
description: 12-23 director's food + healing rules - hot/cold food, health injector, warmth = better regen, renewable food later, no Valheim-style timer
metadata:
  type: project
---

12-23, director, after [[wreck-finds-decisions]]. Agreed in concept, numbers not set, nothing built:
- No hunger bar. Eating gives one fed state. Hot (heated at a fire) = warmth + stamina return + health return. Cold (eaten anywhere) = stamina + health return only, weaker. "Later we can have heat containing flask."
- Healing: "I think we need health inject for instant health regen too. (Maybe like half the health bar in 2-3 seconds reference hell diver). Since we have swarm and overwhelming enemies so it balance out. Health also regen better at fire too. So warmth is equal better regen."
- Sources: "we can look at fishing or picking stuffs from the nature too. Or maybe even farming later." Found food first.
- The meal's time: "Count right when eaten" (not only away from a fire).
- Display: "How should we show this as timer the same as valheim? I think this is the part it will looks too familiar. Lets have some exploration here." So NO Valheim-style food icons with timers; he wants options explored.
- He rejected item heat tracking (carried hot food) as too complicated.

**Why:** food must tie to the fire and feel like our own game, not Valheim; the injector balances swarms.

**How to apply:** Systems numbers it in SYS-FOOD-2 (`reports/systems/sys-food-2/`); UI Designer explores the fed display and injectors on the body in UI-FED-1 (`reports/ui/ui-fed-1/`). Bring both to him with pictures before any coder builds. Keep rules simple; one rule "health return follows warmth" is the Lead's reading, to be confirmed.
