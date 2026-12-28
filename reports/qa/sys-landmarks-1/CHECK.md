# Check: SYS-LANDMARKS-1, version 5

**PASS WITH ONE NOTE. I counted all 49 lands with my own script. Every state number I counted is right.**

Checked at `a1a6ffaa2`, 27 Dec, park read to add 462: every changed line, the picture, the Level Designer's `dl7` data. Paper only.

1. **The page does not say where "two bases on each land" comes from.** The `dl7` files it names hold four bases over daughters on each land: 98 over struck ones and 98 over running ones. Two is the Level Designer's table after the spreading (`ld-density-1/README.md:98`). The last part of the page still says 196. Say which step each figure is from. None looks on a dead daughter either way.

**Holds up:**
- 12 running, 6 crippled, 6 dead on every land. My states equal the stored ones for all 1,176.
- Every cell of the table by tier and type, with least, middle and most.
- **Boss order:** both types counted, 18, 21 and 9 lands. No choice of running tier 2 daughters gives more than 9.
- Still Lake later than Great Step on 30 lands, Lone Hill later than Closed Bowl on 27.
- **If only the first boss of each tier counts, the order holds on all 49, for all four tiers.**
- 39 without rail on 25 lands: 25 starved on 19 lands, and 14 on 13 lands that run by their masts, 9 in tier 3 and 5 in tier 4. Each is the only one of her type. The nearest The Cut always has rail.
- Walks, 34 of 147 dead among the nearest three, 46 lands with a dead tier 2 daughter.

**For the Lead:** the decision only says "Bosses are met in order of distance from the start" (DECISIONS.md:86). It does not say whether the first of each tier is enough. That goes on the card you already owe the director.

**Not checked:** the counts of heights that see a daughter (`lookouts.py`), and the rows for "the second" and "the farthest" with my own script. Their own script prints 4, 8 and 1 for the second.

---

## Older check

### Check: SYS-LANDMARKS-1, version 4

**PASS WITH ONE NOTE.** All six notes on version 3 are taken in, and the new numbers are right. Every count must still be made again on the Level Designer's new places, and the page says so.

Checked at `7ab4607cd`, 26 Dec, park read to add 448. I read every changed line, ran the new `states.py`, and compared it with my own count. Paper only.

1. **One weak point fell out with the old pick, but it still holds.** Version 3 said that dead ones hand out recipes before he has beaten anyone. With the new pick, 45 of 49 lands still have a dead tier 2 daughter. Her recipe is still had without a fight. She now always lies farther out than the first running tier 2.

**Holds up:**
- The new table: 21, 22 and 10 lands for the nearest; 8, 5 and 0 for the second; 12, 0 and 0 for the farthest.
- "The states cannot mend that. The places must." I tried every choice of running tier 2 daughters with rail, with both tier 1 types at their nearest. Full order is possible on the same 10 lands at most.
- Walks 3.3, 5.7 and 5.9 km, 35 of 147 dead among the nearest three, and 74 of 196 stored bases over a dead one.
- The page says that the pick is Systems' own, what it costs, and that crippled ones hardly lean near home.

**For the Lead:** the ruling "dead and crippled lean near home" now holds for the dead ones, and hardly for the crippled ones.

**Not checked:** the same as on version 3, below.

---

## Older check

### Check: SYS-LANDMARKS-1, version 3 (the Lead's three rulings on daughter states)

**PASS WITH NOTES.** The three rulings are in as the Lead gave them, and every number I counted again is right. The table that argues for "the second" leaves out what that pick costs. Mend notes 1 and 2 before the page is used to choose.

Checked at `e669e6c16`, 26 Dec, park read to add 448. I ran `states.py` on the Level Designer's dl35 runs, wrote my own count of rule 5 beside it, and opened the picture. I did not run `lookouts.py` again. Paper only.

1. **The order test looks at one type of each tier only.** It takes the first running one of tier 2 and of tier 3, not both types. Counted with both types of tiers 1 and 2:

   | | The nearest | The second (the pick) |
   |---|---|---|
   | A running tier 3 is nearer than the first running one of the other tier 2 type | 27 of 49 lands | **44 of 49** |
   | Both types of tier 1 run nearer than any running tier 2 | 21 | **8** |
   | Both types of tier 1, then both of tier 2, then tier 3 | 10 | **0** |

   - The page's own middle numbers show it: tier 2 at 2.9 and 6.4 km. The script gives the first tier 3 type at 4.2.
   - Decided: bosses are met in order of distance from the start, tier 1 nearest (`stage-unlock-is-a-boss`, 25 Dec). By question 2 only a running one has a boss. So the pick works against that decision, and the page does not say so.
2. **"The numbers will move a little" has no proof.** These runs come from the tool that ignores two placing rules (park add 444). The Cut should lie 800 to 1,400 m from home, and on 34 of 49 lands it does not. The steps of 1.5 times are broken on 42. The walks, the 44 lands of weak point 8 and the table for "the second" all rest on that. Say so, and count again on the new places.
3. **"Living later" is often close by.** For the first tier 2 type the first running one is only 0.3 km farther than the nearest one on the middle land, and under 0.5 km on 32 of 49. For the other tier 2 type, the nearest one of all already runs on 17 lands.
4. **Crippled ones hardly lean near home.** Middle walk 5.5 km against 6.2 for the running ones. The dead ones do lean near (2.9). The Lead's ruling names both.
5. **Question 11 leaves out seed 14.** There a The Cut also runs by masts, by Systems' own pick, and she is not the only one of her type. The page says this higher up, but the question gives "12, each the only one of her type".
6. **"Two to four bases over daughters" is not what the stored runs hold.** They have 4 on all 49 lands. 86 of those 196 would now look on a dead one, so the Level Designer must place them again by turns. The page does not say this.

**Holds up:**
- 12 / 6 / 6 on all 49 lands. At least one of every type runs on each. Tiers 3 and 4 all run.
- 21 starved on 16 lands. The nearest of the first tier 2 type is dead on 44 lands, 2.5 km in the middle.
- The nearest daughter of all is a running The Cut on 40 lands. The other nine have a dead one there.
- Seed 14: 1.5 km without rail, 2.5 with.
- The dealing half and half works on all 49 lands. The height control is 196 of 196.
- Both notes on version 2 are mended: masts are no longer called his decision, and only four types can be dead.
- The page says that the rulings are the Lead's and that the director has not decided them.

**Not checked:** `lookouts.py` run again, distance between two bases, patrol ground, nests and empty walks with the new states.

---

## Older check

### Check: SYS-LANDMARKS-1, version 2

**PASS WITH NOTES.** All ten notes are taken in. The mend of the first one brings one new wrong "decided". Mend note 1 before the questions go to the director.

Checked at `36d3c0f89`, 26 Dec, park read to add 442. I read every changed line and opened the new picture. Paper only.

1. **"She gets her loads by the masts, as he decided" is not what he decided** (rule 2 under "Which daughter is in which state").
   - He said yes to "a daughter it cannot reach gets only masts" (park add 368). Nothing there says that masts carry loads.
   - SYS-DAUGHTER-2 says what they carry is open, and picks "no power and no goods".
   - His requirement of rail loading inside the compound came after that yes. A running daughter without rail does not meet it.
   - So this is a new rule. It needs its own question, on the 13 daughters it touches.
2. **One line still says eight types** (dead daughter, "What she made"). Only the four types of tiers 1 and 2 can be found dead. The picture is already right.

**Holds up:** 13 daughters on 11 lands and 19 starved ones are the same as my count. Questions 1 and 2 now name the decisions they change. The rail count says 40 degrees. The third rebel base is inside the decided rule. The outpost gets no nest. Question 10 asks what "asleep" means.

**Not checked:** how many daughters the rules make crippled or dead, and the rail at 35 degrees. The page says the same.

---

## Older check

### Check: SYS-LANDMARKS-1, crippled daughter, dead daughter, scavenger nest, old rebel base

**SEND BACK.** The raid numbers are right, but the rule that picks the running daughters breaks a decision on 11 of 50 study lands. Two questions also do not say that they change something decided. The mends are a few lines.

Checked at `3f1a0c18b`, 26 Dec, park read to add 442. I read the page and the picture against RAID-CURVE-2, SYS-DAUGHTER-1 and -2, the Level Designer's numbers and the decision list. Paper only.

1. **Rule 5.1 cannot always hold** (line 55). It says one of each type runs, always, and that one "must be one with a rail line".
   - With the decided split 14 / 6 / 2 / 2, tiers 3 and 4 hold only one daughter of each type.
   - In the Level Designer's rail list (`ld-daughter-biome-1/numbers.json`), that only one has no rail 13 times, on 11 of 50 lands: seeds 1, 3, 5, 7, 11, 21, 25, 26, 39, 42 and 47.
   - There, rule 1 and rule 2 ask for opposite things. Decided: at least one of every type runs (`landmark-variety`, park add 439).
2. **"There are three daughters of each type" is out of date** (line 14). It is about 7 each in tier 1, 3 each in tier 2, and one each in tiers 3 and 4.
   - So those four types can never be found crippled or dead. "Her recipe, without a fight" does not exist for them.
3. **Question 1 does not say that it changes a decision.** Decided: entering a running daughter starts "raid big raid right away" (`story-holy-foundry`).
   - By line 38 a running one that he starved starts at level 2. That is 55 machines in 3 minutes. RAID-CURVE-2 gives today's whole raid as 84.
   - SYS-DAUGHTER-2 kept the number up so that starving is not "the cheap way to take her". The page says the pick changed, but not that this reason is lost.
4. **Question 2 does not say what it replaces.** The rule beside "3 each" is that every daughter holds her boss, and the later ones are repeat raids (`stage-unlock-is-a-boss`). With 12 running, only 12 have a boss.
5. **"32 of 1,200 get no rail" was counted at 40 degrees** (line 63). The limit is now 35. The page must say so until there is a new count.
   - "So they need not move" also turns round question 3 on SYS-DAUGHTER-2, where the pick is that they must move or not stand. That is not named.
6. **The third kind of rebel base breaks the decided rule.** Line 158 has "a way up, away from both". Decided: bases overlook a daughter or a rail (park add 439). It is not marked as new, and no question asks it.
7. **A taken daughter can fill with a nest.** Line 49 makes a taken one a dead one, and line 100 puts a nest in a dead one after 3 nights with loot. SYS-DAUGHTER-1 says an empty outpost loses nothing. Say which holds.
8. **The nest does not follow the page's own first rule.** Line 21 says light and heat decide who comes. The nest has a fire that he sees from far, and "calls nobody" because of what it is (line 123).
9. **"The only fight he can win and be done with" is not so** (line 137). A night patrol of 3 can be killed (SYS-DAUGHTER-1), and so can a pair of scavengers.
10. **"40 metal is two trips from anywhere" is not so** (line 187). It weighs 800. Two trips need a nearly empty pack both times. SYS-CARRY-1 lets him take 21 straight from home, but 6 after a full day. SYS-DAUGHTER-1 says more than two.

**Holds up:** the wave numbers for levels 2, 3 and 4 by my own sum, and levels 3 and 4 match SYS-DAUGHTER-1. One curve, the raid that ends only by escape, a few machines in old wrecks, finds that add recipes, 500 and 20 are all quoted rightly. Three quarters of the land is right. The picture agrees with the page.

**Open, for the Lead:** rule 5.4 makes the works near the mother dead. The approved brief says that works "sleep near". Whether asleep means dead is not decided.

**Not checked:** how many daughters the five rules make crippled or dead. The page says the same.
