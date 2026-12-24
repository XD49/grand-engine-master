# UI-COAL-1: does the fire last the night?

**Version 3, after the Checker's six notes, the Lead's rulings and a note from Systems. There is now one answer, counted by the game. My own rule, the three moons and the time line are gone.**

**A proposal. Nothing is built. Mock-ups, not game screens.**
All pictures on one sheet: [1_the_fire_shows_it.png](1_the_fire_shows_it.png)

## Cons first

- The answer is a guess. The game counts with the wind that gets in now. A new gap or a blizzard makes it wrong.
- They are words to read, on a screen that has almost none.
- He gets the answer only when he looks at the fire from close by. If he never looks, only the sinking flame and the dark tell him, in the last 10 minutes.
- Red coal cannot turn black again. If he closes a gap, the words can say yes while the coal still looks like no. That is the safe way round.
- The flame can sink while the words say "Lasts the night". The flame says "10 minutes or less", the words say "until dawn or not". Example in the hull: 15 minutes of fuel at dusk last 12.8 minutes, so the words say yes, and the flame sinks from 2.8 minutes into the night. Wood fed again at minute 6 does the same.
- The answer jumps at dawn, because the count then asks about the next night. In the hull a crate has 21 minutes of fuel on its last morning: yes just before dawn, no just after.
- Coal on the fire has no model from Art yet. That is new work.

## The answer

It is the one in SYS-COAL-2: **does the fuel that is left reach the next dawn, with the wind that gets in?**
I ran Systems' own `wind.py` for it. The night is 10 minutes. Minutes until the fire goes out, and the answer:

| Walls keep out | 85% | 75%, the hull | 59% | 42% | 25% |
|---|---|---|---|---|---|
| Crate of coal, fed at dusk | 94, yes | 89, yes | 83, yes | 78, yes | 72, yes |
| Same crate, third dusk in the hull (33 left) | 31, yes | 30, yes | 28, yes | 26, yes | 24, yes |
| The Checker's case, 10.2 left at dusk | 9.0, no | 8.4, no | 7.7, no | 7.2, no | 6.8, no |
| Two logs at dusk | 6.4, no | 6.1, no | 5.7, no | 5.5, no | 5.3, no |
| Two more logs when the first are burnt | yes | yes | yes | **no** | **no** |

The last row is wood in a bad hut: he must feed it a third time, and the sign says so.

## How it is shown: two looks for the same answer

**A. Words under "F feed". My pick.** "Lasts the night" or "Will not last the night".
- Nothing to learn. A wrong guess here can kill him.
- It shows only while he looks at the fire from close by.

**B. One moon under "F feed".** Bright: yes. Grey: no.
- For it: no words, and smaller.
- Against: he must learn it. A grey moon can also mean "it is not night".

**I changed one of Systems' words, and asked Systems to do the same.** "Goes out tonight" is not true for wood by day: laid at noon, it goes out in 6 minutes. "Will not last the night" is true at any hour.

## What the fire itself does, from the same count

- **Coal:** black on top while the answer is yes, all red when it is no. It burns from below and the heap sinks. Systems sent me this rule in a message today; SYS-COAL-2 does not have it, so it is proposed here. The coal and the words come from one sum. The words are the sign; nobody has to learn the coal. When the answer turns to no at dawn, I would let the last black lumps go red one by one over the first minutes of the day, so that he does not see them all change at once.
- **The last 10 minutes:** the flame sinks, grey ash, the hut gets darker. Before that the flame and the heat stay the same.
- **Wood:** Art's fire already has full, half and embers. Two logs last less than 10 minutes, so wood sinks all the time. It gets no black or red mark. The words are its sign.
- **Smoke over the roof:** thin when the flame sinks, gone when it is out. It needs a hole in the roof or a chimney. He does not see it at night or in thick fog.

## What does not change

- The approved signs at the top stay as they are. No time line.
- The heater keeps the five slots and the smoke approved on 9 December. The slots show how much fuel is in it, a fifth of a crate each. The answer stands in the same words beside it.
- I found nothing that says this heater is in the game now.

## The Checker's six notes

1. Black coal went red at a fixed time: gone. The count decides, also behind bad walls.
2. Old numbers: now 100 minutes for a crate in still air and 89 in the hull. A slot is a fifth of a crate.
3. Two signs for one thing: now one answer, with two looks to choose from.
4. The time line measured against the night: dropped.
5. The line was always there with wood: dropped with it.
6. Two logs at dusk: 6 minutes in the hull, not 7.

## Question for the director

Words (my pick) or one moon?

## What is real

- Art's models: the fire of sticks, the heater, the body. Mine: the hut, the coal, the flames, the smoke.
- The lumps are drawn for 100, 66, 33 and 10 minutes of fuel, with 17, 11, 4 and 0 of 20 black. By the hull's own count the third would have 5.
- The game already makes flames and smoke follow the fire. It counts no answer yet.
- The crate of 100 minutes is Systems' proposal, not decided. The feels-like numbers are from SYS-COAL-2 or between its values.
- "Out" is shown by day. At night the hut would be black.
- Not checked: no player has seen these pictures, and nothing was tried in the game.

Full screens: [coal, second dusk](2_coal_second_dusk_1080p.png), [wood at dusk](3_wood_at_dusk_1080p.png), [nearly out](4_nearly_out_1080p.png), [heater](5_heater_1080p.png), [look B](6_look_b_moon_1080p.png).
Made by `tools/ui-mockups/ui_coal_1.py` (`numbers` prints the table), the scene by `ui_coal_1_render.py`.
