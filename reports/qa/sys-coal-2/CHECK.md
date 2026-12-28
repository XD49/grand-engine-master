# Check: SYS-COAL-2, version 6, section 5a (the exact fire count)

**PASS.** All five notes are answered, and the wind rule is now that of the live fire. Coder 5 can build from it.

Checked at `3fbaea282`, line by line against `WoodFire.cs` on `survival/sleeper-1`. I ran nothing in Unity.

| Rule on the page | In the live fire |
|---|---|
| Speed of flame and of glow | Same, lines 318 and 321 |
| Eaten wood only makes wood go faster, never more heat | Same, line 363 |
| Heat a flame needs, after the walls | Same, line 362 |
| No wind for that inside a fire of 1 kW or more | Same, line 424 |
| A glow that turns back to a flame always feels the wind | Same |

- The three new tests catch the old fault: full walls, no extra heat, and a run in strong wind against the game.
- Weak point 2 names the second difference.

**Not proved:** the count itself. The three tests must run in the game first.

---

## Older check

### Check: SYS-COAL-2, version 5, section 5a (the exact fire count)

**SEND BACK, for one step of the count.** As written, it can call a sheltered fire dead too early on a windy night. The rest of the section holds.

Checked at `be6a69b62`, against `WoodFire.cs` and `WoodFireAway.cs` on `survival/sleeper-1`. I read the code and ran nothing in Unity.

1. **"`SegStep` as they are" brings in a wrong wind rule.** Wind also decides if a flame stays on its wood, not only how fast the wood burns.

| | Heat a flame needs to stay alive |
|---|---|
| Fire beside him (`WoodFire.cs:362` and `:424`) | Wind counts after the walls. Inside a fire of 1 kW or more it does not count at all |
| Far fire (`SegStep`) | The **open** wind always counts, walls or not: `1 + windKeep x WindNow` |

   At 6 m/s the far fire needs 1.9 times as much heat, at 1.2 m/s 1.18 times. So the count can turn flames to glow that still burn beside him. Then the words say "Will not last the night" when it does.
2. **The page says that only the burning speed is missing in `SegStep`.** Weak point 2 needs this second difference as well.
3. **The new speed must not raise the fire's heat.** In the live fire the last bracket eats wood only ("burn-away only"). `SegKw` multiplies the heat by `Rate`. If the coder puts the whole speed of step 4 into `Rate`, wind makes the fire hotter. The page does not say so.
4. **The test cases do not catch note 1.** They are sums by hand. The two tests against the game are not for a sheltered fire in strong wind.
5. **Glowing wood has its own speed** in the live fire: `1 + emberFan x wind`. Step 4 gives one speed for flame and glow.

**Your three readings:**
- `SegStep` has no `windEatPerMs`. Right.
- `LifeS` has no cap of 7 minutes. Right. The game's own line gives a log of 11 cm 57 minutes, so "about 50" is fair.
- For the third, see SYS-SMALL-FINDS-1. Right by search.

**Holds up:** all seven test rows, the 600, 350 and 1300 seconds, and 7% and 34% for the wind that feeds a fire. The third answer is marked as not to be built. The wind of now follows the director's decision. That the Lead settled it as an input I know only from this page.

**Not proved:** how often note 1 changes the words. That needs a run.

---

## Older check

### Check: SYS-COAL-2, version 4

**PASS.** All four notes on version 3 are answered at `31ebab2c2`.

- The fire counts the wind of now. Tonight's weather and "The wind will rise tonight" wait for the verdict.
- The ordinary night is on the page, with the hour the fire goes out. The minutes match my own count.
- The sheet shows the same words, and says that near the limit they can be wrong.
- The third answer is still a question, not a decision.

One small thing: the proposal line says "about 90 minutes in a good hut", the table 89 in the hull and 83 to 85 behind weaker walls. That agrees.

**For the Lead, still open:** the wind of the moment, or the ordinary night's known wind? Systems picks the first.

**Not proved:** nothing was run in Unity.

---

## Older check

### Check: SYS-COAL-2, version 3, coal and the fire's words

**PASS WITH NOTES.** The sums repeat. Section 5 and question 2 go against the newest decision.

Checked at `81f72395e`. I ran `line.py` again: every line came out the same. I opened both sheets and ran no Unity.

1. **"Tonight's wind, hour by hour" (line 105) must wait.** The newest line in `fire-status-and-forecast`, from the director: the forecast proposal comes "After the verdict", and "Until then the fire status counts the wind as it is now".
2. **Question 2, "The wind will rise tonight", is a forecast.** It should wait too.
3. **The page does not show what the decision does on an ordinary night.** I counted it. Minutes of fire needed at dusk:

| Walls closed | 85% | 76% | 59% | 25% |
|---|---|---|---|---|
| By the wind at dusk, 1.2 m/s | 10.5 | 10.7 | 11.2 | 12.2 |
| By the real night | 11.2 | 12.0 | 13.4 | 16.1 |

   Between the two rows the fire says "Lasts the night" and goes out before morning.
4. **That meets the page's own line 139:** "If it lies once, he stops believing it."

**Holds up:**
- All tables in section 5, and the example with 17 minutes at 59%.
- The blizzard is 15 m/s for 10 to 14 minutes (`WeatherSim.cs` line 103), and the fire's wind stops at 12 m/s (`WoodFire.cs` line 363).
- The third answer is marked as a proposal and asked.
- The approved words and the coal decisions are quoted right.

**For the Lead:** does "the wind as it is now" mean the wind of that moment, or the ordinary night's known curve? With the first, the words are wrong near the limit every night.

**Not proved:** nothing was run in Unity.

---

## Older check

### Check: SYS-COAL-2 version 2, a crate of 100 minutes

**PASS WITH NOTES.** All seven notes are answered. The 100 minutes come out the same in my own count. The page can go to the director.

Checked at `8ad8629b3`: the changes, the sheet, `sums.py` run again, and `wind_out.txt` against my own count with the same wind rule. I ran no Unity.

1. **In a leaky hut one wood feeding in the night is not enough.** The page now counts wind for wood as well ("about 6 minutes" in the hull). Two feedings, the first at dusk, then last:

   | Walls keep out | Two feedings of wood last | The night is 10 min |
   |---|---|---|
   | 75%, the hull | 11.9 min | Enough |
   | 59% | 10.6 min | Just enough |
   | 42% | 9.4 min | Goes out before dawn |

   The director said yes to "feeds the fire once a night". That holds behind good walls only, and the page does not say so. The sheet says "Burns 7 min" for wood in still air, beside "89 min in a good hut" for coal.
2. **The page shows one leaky hut, and a worse one is in its own file.** At 25% a crate lasts 72 to 76 minutes, and a feeding 5 to 14 minutes after dawn kills on the third night (`wind_out.txt`). The new line on the fire covers this, so it is a gap in the text only.

**Holds up:**
- In the hull a crate lasts 89 minutes, and no feeding hour by day costs him health.
- At 59% it lasts 83 to 85 minutes, and a feeding in the first four minutes kills.
- With 8 lumps of 20, one crate lasts about a week.
- "Every few nights" is now written as decided. The two questions left, three nights or two and the pickaxe part, are both open.
- The turret on wood comes before coal, as decided on 23 December. The two older pages with another pickaxe price are named.

**Not proved:** that the game can work out "Lasts the night" in advance, and how a coal fire burns in the game. The page says both.

---

## Older check: SYS-COAL-2, coal as a plain better fuel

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
