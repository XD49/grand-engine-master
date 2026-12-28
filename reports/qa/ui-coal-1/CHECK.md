# Check: UI-COAL-1, version 4, does the fire last the night?

**PASS.** The "F feed" key is gone, and the words are the approved ones.

Checked at `81d5d2282`: the page, the sheet and the screen with the third answer.

- "Lasts the night" and "Will not last the night" stand alone. He feeds by hand, as decided.
- It counts the wind of the last minute, as SYS-COAL-2 does. The page says that near the limit a yes can be wrong.
- The four steps of the evening agree with the test table of SYS-COAL-2.
- The third answer is marked as not approved, on the page and on the picture.
- The first con says what the game does not have.

**For the Lead:** the third answer for wood is one open question on two pages, UI-COAL-1 and SYS-COAL-2. The director should get it once.

**Not proved:** nothing is built. The count behind the words is SYS-COAL-2, version 6. It passed my check, but it has not run in the game.

---

## Older check

### Check: UI-COAL-1, how the fire shows its fuel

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

---

### Check: UI-COAL-1 version 3, does the fire last the night?

**PASS WITH NOTES.** There is one answer now, and it is counted right. The page leaves out two moments when the fire looks different from the words.

Checked at `00406ce53`: the page, the sheet, the "nearly out" screen and the script's table. I counted every answer again with my own program.

1. **The flame can sink while the words say "Lasts the night".** The flame sinks in the last 10 minutes, and the night is 10 minutes long. In the hull, 15 minutes of fuel at dusk last 12.8 minutes, so the answer is yes. But the flame starts to sink 2.8 minutes into the night, and the hut gets darker. Wood fed again at minute 6 does the same: yes, with a sinking flame. The page names only the other mixed case, red coal after he closes a gap.
2. **The answer changes at dawn, and nothing happened to the fire.** At dawn the count starts to ask about the next night. In the hull the crate has 21 minutes of fuel left on the last morning. Just before dawn the answer is yes, just after it is no. So by the page's rule the black coal turns all red at that moment. The page does not say this.
3. **The black and red coal is called "Systems' rule", but no page of Systems has it.** I found nothing about black coal in SYS-COAL-2. The page speaks of "a note from Systems". The rule must stand in SYS-COAL-2, or be named as the UI Designer's.
4. **SYS-COAL-2 still says "Goes out tonight"** (lines 35 and 93). The new words are right: wood laid at noon in the hull goes out in 6.5 minutes. The UI Designer has asked Systems to change it.

**Holds up:**
- All 25 answers in the table. My minutes agree within 0.3, and every yes and no is the same.
- The wood row: yes at 85, 75 and 59%, no at 42 and 25%.
- The five slots: 5, 4, 2, 1, 0.
- The six old notes are closed. The three moons, the time line and the fixed limit are gone, as the Lead ruled.
- The full screen I opened has "MOCK-UP, not a game screen" on it. The drawn lumps are named as 4 where the count gives 5.

**For the Lead:** one question is left for the director, words or one moon. The answer rests on SYS-COAL-2, which is not decided yet, so that card comes first.

**Not proved:** nothing was tried in the game. The page says so.
