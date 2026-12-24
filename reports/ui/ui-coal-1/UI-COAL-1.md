# UI-COAL-1: how the fire shows how long its fuel still lasts

**Version 2, after the Checker's notes: the black coal now also holds behind bad walls, the numbers follow the newer SYS-COAL-2, and Systems' words stand beside my moons.**

**A proposal. Nothing is built. Mock-ups, not game screens.**
All pictures on one sheet: [1_the_fire_shows_it.png](1_the_fire_shows_it.png)

## Cons first

- He must learn the rule of the black coal. Nothing on the screen explains it.
- The coal is careful. In a hut as tight as the hull it can be all red and still last this night. So he sometimes feeds it about 5 minutes early.
- The rule holds only at dusk, and not in a hut that stops less than a quarter of the wind, nor in a blizzard.
- From where he stands he sees black against red, but he cannot count the lumps.
- Far away the fire tells him nothing. Only the smoke does, and not at night or in thick fog.
- The moons are a guess. They count with the wind that gets in now. A new gap burns the fuel up to 2.5 times as fast, and on the second evening that turns two bright moons into one.
- Coal on the fire has no model from Art yet. That is new work.
- The crate of 100 minutes (89 in the hull) is Systems' proposal (SYS-COAL-2), not decided. If it becomes two nights, there are two moons and not three.

## My pick

**1. The fire itself. Black coal at dusk = the fire lasts the night.**
- Coal lies black on top and burns from below. The black goes red, the heap sinks.
- The last black lump goes red when 17 minutes of fuel are left, counted in still air. Wind burns it faster, so that is one night in every hut that stops a quarter of the wind or more:

  | Walls keep out | One night uses | Fed no more, the last black lump lasts |
  |---|---|---|
  | 85%, the best | 11.2 min of fuel | 15.6 min |
  | 75%, the hull | 12.0 | 14.7 |
  | 59% | 13.4 | 13.3 |
  | 42% | 14.8 | 12.0 |
  | 25% | 16.1 | 10.8 |

  The night is 10 minutes. The sums use Systems' own `wind.py`.

- In the last 10 minutes: grey ash, small flames, the hut gets darker. He sees this without looking at the fire.
- Until then flame and heat stay the same, as Systems asks.
- Wood uses the steps Art's fire already has: full, half, embers. Two logs last 6 of the night's 10 minutes in the hull, so wood never looks safe. That is true.

**2. The plain sign: three moons under "F feed".**
- It shows only while he looks at the fire from close by.
- Bright moon: the fire lasts through that night. Grey moon: it does not.
- A line under a grey moon says how much of that night is covered. Wood at dusk, in the hull: 6 of 10 minutes.
- Nothing is red. Feeding is easy, so it is no danger sign.

**Systems asks for words in the same place** (SYS-COAL-2): "Lasts the night" or "Goes out tonight". Both are drawn on the sheet. It is one question for the director.
- For the words: nothing to learn.
- Against: words to read on the screen. They do not say how much is missing, or how many nights are left.
- If a player does not understand the moons at once, take the words. Either way the game must do the same sum.

**3. The approved fire sign at the top gets a time line.** This changes something approved in two ways, so it is a question.
- UI-TOP-BUILD-1 gives this sign no line at all.
- The approved lines measure the time left against the full time it began with. This one measures against one night of 10 minutes. By the old measure new wood would show a full line, and he would think it is safe.
- It shows when the fire goes out in less than 10 minutes. With coal that is the end. **With wood it is always there.**
- It shows only while the fire warms him.

**4. Outside: the smoke over the roof.** Dark and thick, then a thin pale wisp, then none. It needs a hole in the roof or a chimney.

**5. On the home heater: the five glowing slots and the chimney smoke he approved on 9 December, unchanged.**
- One slot is a fifth of a crate, about 18 minutes in the hull. Two or more at dusk: the fire lasts the night, also behind walls that stop only a quarter of the wind (13 minutes).
- Con: wood lights only one slot.
- The heater comes from the older plan. I found nothing that says it is in the game now.

## The numbers behind the pictures

In a hut as tight as the crashed hull, fed at dusk:

| | fuel, still air | goes out in | black lumps | slots | moons |
|---|---|---|---|---|---|
| coal, just fed | 100 min | 89 min | 17 of 20 | 5 | 3 |
| second evening | 66 | 59 | 11 | 4 | 2 |
| third evening | 33 | 29 | 4 | 2 | 1 |
| fourth day | 10 | 9 | 0 | 1 | 0 |
| wood at dusk | 7 | 6 | none | 1 | 0, the line at 6/10 |

## What I looked at and did not pick

- **A dial** in the metal of the approved ring (drawn on the sheet). Only a heater can carry it, not an open fire. The slots already say the same.
- **A count, "14 of 20"**, as in Valheim. Familiar, but wood and coal burn 14 times differently, so the number does not say how long.
- **A clock, "59:00"**. Exact, but he must do the sum about the night himself.

## Questions for the director

1. Coal goes from black to red: yes, or another look?
2. Under "F feed": three moons (my pick), or Systems' words "Lasts the night" / "Goes out tonight"?
3. A time line on the approved fire sign when the fire goes out in less than 10 minutes, measured against one night, so with wood it is always there: yes (my pick) or leave the sign alone?

## What is real

- Art's models: the fire of sticks, the heater, the body. Mine: the hut, the coal, the flames, the smoke.
- The game already makes flames and smoke follow the fire. It shows no time left anywhere.
- The feels-like numbers are from SYS-COAL-2 or between its values.
- "Out" is shown by day. At night the hut would be black.
- Not checked: nobody but me has looked at these pictures, and nothing was tried in the game.

Full screens: [coal, second evening](2_coal_second_evening_1080p.png), [wood at dusk](3_wood_at_dusk_1080p.png), [nearly out](4_nearly_out_1080p.png), [heater](5_heater_1080p.png).
Made by `tools/ui-mockups/ui_coal_1.py`, the scene by `ui_coal_1_render.py`.
