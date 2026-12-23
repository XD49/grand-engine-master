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

**12-23 later, DECIDED (director, on SYS-FOOD-2 `reports/systems/sys-food-2/` and UI-STATE-1 `reports/ui/ui-state-1/`):** 1 yes: after any hurt, fire and food healing wait 5 s (injector does not). 2 yes: carry 2 injectors, 15 s apart (50 health in 2.5 s). 3 yes: no natural healing at feels-like 0 or colder. 4 display: a plain buff row like Valheim first ([[practical-ui-first]]): Fed / Heated / Sheltered / Injector squares, bottom left; "remove the text and only have the countdown"; names + detail go in the inventory, "a more detail version of the buff similar to Minecraft". Meal line on the hood dropped; heater ring + ammo stay on the body (ring = warmth, orange = heat only: proposed, he did not answer those two). Numbers are proposals until played. Not built yet.
