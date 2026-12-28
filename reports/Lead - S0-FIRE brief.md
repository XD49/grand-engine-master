# S0-FIRE: keeping a fire alive (APPROVED by the director, Thu 10 Dec late)

Written Thu 10 Dec late. Approved the same night: the eight rules; lighting = a few matches you can count; wood = bare hands for branches plus the axe for the dead tree. Not built yet; starts after step 1 of S0-SNOW-MERGE. Fire is the next foundation after the snow merge (director, 12-10: "fire next is the right choice").

## What the test must answer

Is keeping one fire alive in the cold a game on its own? The start of the game is waking beside a dying fire (agreed 12-09). If tending that fire is dull or unfair, the opening fails.

No sweeping wildfire. The drama is small: a flame that wants to die.

## Real-world facts the rules copy (the director has never seen snow)

- Wood only burns when it is dry enough. Wood lying in snow is wet on the outside; it hisses, smokes and gives little heat until it dries. People dry the next logs beside the fire.
- A fire built straight on snow melts a pit under itself and can drown in its own meltwater. People build it on bare ground, on stones or on a platform of green logs.
- Wind feeds a big fire and blows out a small one. A wall or a dug pit on the windward side is the difference between lighting it and not.
- Snow thrown on a fire puts it out. Heavy snowfall slowly kills an unsheltered small fire.
- A fire warms by radiation: the side of you facing it is warm, your back is cold. A wall behind you reflects heat back.
- Oil floats on meltwater and soaks into snow; it burns hot, fast and sooty, and spreads the fire along the spill.

## Rules (all react to what things give off, per the systemic rule)

1. **Fuel and wetness.** Every burnable thing has a fuel amount and a wetness. Wet things must dry before they burn; drying takes heat from the fire.
2. **One heat field.** The fire feeds the same heat field the cold uses. "Feels like" rises near it, more on the lee side, more with a wall behind.
3. **Size.** A fire has a size (ember, small, steady, big). It grows with dry fuel and air, shrinks without. Embers can be revived for a while; then it is dead and must be lit again.
4. **Wind.** Below a size, wind takes heat away faster than fuel makes it (blows it out). Above it, wind makes it burn faster and hotter, so it eats fuel. Shelter (wall, pit, lee of a drift) lowers the wind at the fire.
5. **Snow and water.** Fire melts the snow around and under it (the snow grid), leaving a pit and wet ground. Snowfall and thrown snow add wetness. A fire on deep snow sinks and weakens unless it has a base.
6. **Spread.** Heat lights dry neighbours only. In this world almost everything is wet or frozen, so fire rarely runs. Oil is the exception.
7. **Oil.** A liquid fuel on the ground: spills, soaks into snow, lights from flame or from a spark. A bullet does not light it; a shot that strikes metal or stone can make a spark that does (decided 12-10).
8. **It burns you.** Standing in a fire hurts and sets wet clothes steaming, dry ones alight later (first test: damage only).

## The test scene: Survival_Fire

The valley of Survival_One with the 30-minute day and night. Start: night coming, beside a fire in embers, a few damp branches around, a dead tree 40 m away, wind rising. No goals on screen.

Things to try: revive the embers; dry wood beside the fire; dig a pit or build a snow wall upwind; let it sink into deep snow and see it fail; throw snow on it; a can of oil to spill and light; shoot a metal plate above a spill.

State is shown by the fire itself (size, colour, smoke, hiss, steam), not by gauges. A debug readout exists on a key only.

## Not in this job

Cooking, crafting, torches carried in the hand, clothes burning, enemies reacting to fire, the cold hurting the player (still only a number), fire art (grey-box flame and smoke).

## Risks, frankly

- **Tedium.** Realistic fire-keeping can be a chore. The test may show it needs to be more forgiving than reality; that is what the test is for.
- **Readability without gauges.** Telling "too wet" from "too windy" from "out of fuel" by looking at a flame is hard. If he cannot tell why it died, the rule set fails however correct it is.
- **Depends on the snow merge.** Melt pits and sinking need the one grid. Build starts after step 1 of S0-SNOW-MERGE.
- Estimate 4-6 coder days.

## Decisions for the director

1. Approve the eight rules as the first fire test?
2. Lighting a dead fire: matches/lighter with a limited count from the start, or a spark tool that always works but needs dry tinder? (Lead's pick: a few matches. Scarcity you can count.)
3. Hand tools for wood in the test: bare hands for branches plus the axe for the dead tree? (Lead's pick: yes, both, as agreed for the opening.)
