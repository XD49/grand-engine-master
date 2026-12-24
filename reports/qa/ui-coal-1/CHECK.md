# Check: UI-COAL-1, how the fire shows its fuel

**SEND BACK.** The first pick, "black coal at dusk = the fire lasts the night", is not always true. The numbers are also from the older coal page.

Checked at `1df0079ea`: the page, the sheet, two full screens and the drawing script, against SYS-COAL-2 version 2 (`8ad8629b3`) and the game's wind rule. I ran no Unity.

1. **Black coal can go out before dawn.** The last black lump goes red at 10 minutes of fuel. But wind burns fuel faster, and one night uses more than 10. I counted a fire with 10.2 minutes of fuel at dusk, so one lump is still black, and he does not feed it again (made clothes, +6):

   | Walls keep out | One night uses | It goes out after | He |
   |---|---|---|---|
   | 75%, the hull | 12.0 min | 8.5 min | Lives, warmth 48 |
   | 59% | 13.3 min | 7.7 min | Loses 20 health |
   | 42% | 14.7 min | 7.2 min | Is left with 7 health |
   | 25% | 16.1 min | 6.8 min | Dies |

   The page gives the wind as a con for the moons only. In these cases the coal says safe while the moon is grey.
2. **The 90 minutes are out of date.** SYS-COAL-2 has 100 minutes in still air and 89 in the hull since `ea2133886`, ten minutes before this page. In the hull the table still fits. The slot of 18 minutes (90 / 5) and "the 90 minutes for a crate" do not.
3. **Two pages now propose two signs for the same thing.** SYS-COAL-2 asks for one line on the fire: "Lasts the night" or "Goes out tonight". This page asks for three moons, and does not name that line. The director should get one question, not two.
4. **The time line on the fire sign breaks the approved line's rule.** UI-TOP-BUILD-1: "Its length is time left divided by the full time it began with." So wood just fed would show a full line. The mock-up shows it at 7 of 10. Its table also says "no" time line for this sign. The page asks about the line, but not about the new measure.
5. **"In the last 10 minutes" (question 3) hides the wood case.** Wood lasts 7 minutes, so with wood the line is there all the time.
6. **Wood at "7 of 10" is still air.** In the hull two logs fed at dusk last 6.1 minutes.

**Holds up:**
- The heater slots are lit from the bottom, five of them, with chimney smoke, as approved on 9 December (`no-comic-gauges`).
- The sign row keeps its place, order and plates. The only change is the line, and it is asked as a question.
- "A gap in the wall turns two bright moons into one" is right by my count.
- The full screens I opened say "MOCK-UP, not a game screen".
- That coal has no model and that the heater is from the older plan are both said.

**Not proved:** anything in the game. The page says so.

**Second read, `f42525cee` (version 2): the six notes are answered. Wait for version 3 before it goes to the director.**

1. **A newer version is already in the working folder, not pushed.** Its sheet drops the black coal rule, the three moons and the time line, and picks the words "Lasts the night" / "Will not last the night". So the three questions of version 2 are out of date. I checked the page and the sums of version 2, not its pictures.
2. **The sums of version 2 are right.** By my own count 17 minutes of fuel at dusk last 15.5, 14.7, 13.3, 11.9 and 10.7 minutes behind walls that stop 85, 75, 59, 42 and 25%. The page has the same within 0.1. With no walls it is 9.1, so the page's limit of "a quarter of the wind" is right.
3. **Two slots at dusk hold too:** 13.2 minutes at 25%, as the page says.
4. **SYS-COAL-2 still says "Goes out tonight".** Version 3 changes those words, so both pages must say the same when it is pushed.
