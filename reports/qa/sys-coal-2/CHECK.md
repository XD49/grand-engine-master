# Check: SYS-COAL-2, coal as a plain better fuel

**SEND BACK, for one number.** "Fed by day, behind walls, it never goes out in the dark" is not true by the game's own wind rule. The rest is sound, and `sums.py` gives the same output in my run.

Checked at `7386f9637`: the page, the sheet, `sums.py`, the wind rule in the game's code, and the decisions. I ran no Unity.

1. **A 90-minute crate does not last 90 minutes in a closed hut** (section 1, "Why 90 minutes", and the sheet under "Three days and nights").
   - The game burns fuel faster by a quarter for each m/s of wind that reaches the fire (`WindShelter.cs`, line 23, `eatPerMs = 0.25`).
   - The page uses this rule for the open wind: 90 / 2.5 = 36. So its 90 means still air.
   - But walls stop at most 85% of the wind. The crashed hull stops 75%, by `cold_rules.py`. Some wind always gets in, by day too.

   | Walls keep out | The crate lasts, fed 2 to 18 min after dawn |
   |---|---|
   | 85%, the most possible | 84 min |
   | 75%, the hull | 80 to 82 min |
   | 59% | 75 to 77 min |
   | 25% | 67 min |

2. **So the fire can go out on the third night, and that kills.** In the hull, made clothes, nobody relights it:

   | He feeds it | It goes out | He |
   |---|---|---|
   | 0 to 6 min after dawn | 1.6 to 6.9 min into the third night | **Dies that night** |
   | 7 min after dawn | 7.7 min into it | Lives with 30 health |
   | 8 to 9 min after dawn | Near dawn | Loses no health |
   | 10 min after dawn or later | By day | Safe |

   No fixed time is safe for every wall and every hour. In the hull, 100 to 102 minutes comes nearest, by the same count. This touches "fire is dependable" (fire-easy-juggling-hard), and question 1 leans on it.
3. **The other choice in question 1 goes against his words.** With one day and night he "still feeds it every day". He said: "So player wont have to worry about tending the fire everynight - it might be upgrade to every few night the fire gone out instead" (fire-easy-juggling-hard, 24 Dec). "Every few nights" is decided. How many is open.
4. **Question 3 is mostly answered by the same words.** "End the feeding for good is progression", and "that is it". The other choice, a new small task every night, was not named by him, but it takes back what he gave.
5. **Question 2 is open, but your own two pages say otherwise.** SYS-PRICE-1 line 22 has the pickaxe at 4 metal and 2 sticks. SYS-DEMAND-1 line 67 proposes "wreck metal and sticks, made at the bench". The section "Not checked" names other old pages to correct, not these. The director should hear that it is a change.
6. **"Then the turret and the quiet fire together" skips the wood turret** (section 3 and the last box on the sheet). Decided on 23 Dec: "turret if fed with wood should be not enough... and it should push player to use coal instead" (game-concept-12-23). SYS-DEMAND-1 has the first turret run on logs first.
7. **Less than half a crate is enough.** Your own table: 8 lumps of 20 keep warmth at 91 in made clothes. So a crate can give more than two rounds of 90 minutes, about a week. Weak point 4 says "half" and "halves the price".

**Your four points:**
- 3.4 minutes and 28 health: right, same in my run. The 3.4 needs the fire to stop exactly at dusk.
- 90 minutes: see 1 and 2.
- Five lumps: 7.6 minutes, and 26 in the suit, are right if heat goes by the share of the crate. The page says nobody ran it. In the suit, five lumps also last about three nights, so one pocketful covers a whole trip.
- Already decided: question 1 half, question 3 mostly, question 2 not.

**Holds up:** 7 minutes a log and two feedings a night, +29 and +35, the table of walls, 150 and 225 m, 12 logs against 1 crate, 12 nights a sledge trip and 3 with the turret, twice as far in an engine.

**Not proved:** how a coal fire really burns in the game. My minutes are a sum with the game's wind rule, not a run.
