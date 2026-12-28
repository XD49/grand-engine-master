# Check: SYS-DAUGHTER-1, second mend (Systems, `4e6f65ea2`)

**PASS.** All five notes are mended, and question 1 can go to the director. One claim in it should be softened.

Checked: the change since `3277319e1`, the picture, and the live sheet tab The dead.

1. **"Which breaks no rule" in question 1 is too strong.** It is said of the other way, where the raid keeps coming during the boss fight. The director decided "yes boss sit outside the curves", and the memory note reads this as "not driven by the raid curve". A curve raid running through the boss fight touches that. Better words: "keeps the raid rule, but touches your boss rule".

**Mended:**
- **Boss and raid:** the start, the end, the level and the machines already there are all given. The decided raid rule is quoted.
- **Night attacks:** one rule now, a place with his bed if he is there that night. The table, the outpost table, question 8 and the picture agree.
- **Skipping attacks:** named on the page and in question 8. The table is said to be for a man who is home every night.
- **Loot:** 80, 60, 40, 20 and none from minute 25 agree with my run of `taken_by()`.
- **Live sheet:** the row on roaming scavengers now agrees with the page.

**Not checked:** test.py ("ALL PASS" is Systems' word). Nothing was run in the game.

---

## Older check

### Check: SYS-DAUGHTER-1, the mended page (Systems, `3277319e1`)

**PASS WITH NOTES.** All ten notes are mended and every number holds. The new rules leave three gaps, and note 1 should be mended before the director answers question 1.

Checked: the page, the picture, `count.py` run again, the home distances against the LD-REBUILD-3 maps, and the live sheet tab The dead. Park read to add 336.

1. **The pause during the boss fight touches the decided raid rule, and question 1 does not say so.** Decided: "I think the raid should never end.. we can only end in escape" (memory `raid-never-ends-escape-gym`). Its note for builders says that waves must keep coming until he escapes. A raid that sends nobody is not ended, but he meets no pressure. The page also does not say:
   - what starts and ends "fighting the boss", so he could leave the boss alive and keep the raid quiet;
   - at which level the raid goes on after the boss falls;
   - whether the machines already there stay in the boss fight.
2. **Night attacks: "home" and "where he sleeps" are two different rules.** The new table and question 8 say his home, and nothing comes if he is away. The outpost table says "Night attacks go only to where he sleeps". So a night slept at an outpost, or outside, is either free or attacked, and the page says both.
3. **If "only at home" is the rule, he can skip every attack by sleeping elsewhere.** The page does not name this. It also means that 9 attacks in 8 nights is the count for a man who is home every night. The page should say that next to the table.
4. **The 5-minute repair helps late fights a little earlier than the page says.** The hauler gets fewer bodies from every fight that ends after minute 20.8, because day comes. By the page's own `taken_by()` it takes 60 of 84 at minute 22, 40 at minute 23 and 20 at minute 24. The page names only the last 5 minutes as the gap. This is one line to add, the pick itself is clear.
5. **The live sheet still says that a roaming pair strips old wrecks** (row `dead.scav_roam`). The page now says that they never empty a wreck on his land. The sheet note needs the same words.

## Your four points

1. **Boss and raid:** it keeps "boss sit outside the curves". It leans on the raid rule, see 1.
2. **Her halls:** the rule is clear both before and after she falls, and question 2 names the changed 30 and 60 seconds. No decided rule is broken. 38 seconds at level 4 and 45 at level 5 are right.
3. **Night attack:** what it does is now clear, and it is asked. Attention is not touched, so "camping at base shouldnt raise attention" holds. The place is not clear, see 2 and 3.
4. **Loot repair:** all twelve cells of the table are right.

## Holds up

- Notes 1 to 10 of the last check are all answered on the page.
- All 400 home distances agree with my own count within 1 m. The Cut is 548 to 1,373 m away, and home is inside 800 m on 6 lands.
- The attack table and the table for sleeping daughters are the same in my run.
- 157 machines and 7 parts for 7 magazines are right.
- The picture agrees with the page. The live sheet says 6 of 50 lands.

## Not checked

- test.py: I did not run it again. "ALL PASS" is Systems' word.
- Nothing was run in the game.

---

### Older check

### Check: SYS-DAUGHTER-1, taking a daughter, scavengers, night hauler (Systems, `973da3442`)

**PASS WITH NOTES.** No locked rule is broken and every "decided" mark holds. But one decided rule about bosses is not named, and the 10-minute loot repair does not do what the page says.

Checked: the page, its picture, RAID-CURVE-2 and THE-DEAD-1 with their pictures, the live Balance sheet (tabs The dead and Raid curve), count.py. Compared with WORLD-RULES-1, the director's words in memory, and the code on `survival/sleeper-1`.

## Findings, most serious first

1. **Question 1 runs into a decided rule, and the page does not say so.** The pick is "her boss falls". The director decided on 25 December: "yes boss sit outside the curves" (memory `stage-unlock-is-a-boss`, and the sheet says it too). But the page starts a level 4 raid on the curve when he enters, and only an escape ends it. So the boss fight would run inside a curve raid. The question must say this.
2. **The 10-minute repair hardly helps at minute 19, and it frees later fights completely** (lines 138, 160, number 8). I ran the page's own `hauler()`.
   - A fight that ends at minute 19 calls the hauler at minute 29. Night ends at minute 30. It takes 20 of the 84 bodies.
   - A fight that ends at minute 20 or later misses that night. Its loot then lies 23 to 32 minutes, which is option C.
   - A fight at midday still gets 10 minutes. So with the repair, a fight that ends after dark has the safest loot of all. The page shows none of this.
3. **"All eight running" leans against an approved idea** (weak point 6). The director approved the world brief with works that "sleep near and run at the rim" (DECISIONS.md, `story-holy-foundry`). Which ones sleep is open, so the count is allowed. But The Cut is the nearest on all 50 lands and sends 4 of the 9 attacks. The page gives no number for the other case. I counted it, before any daughter is taken:

   | Which sleep | Fewest | Middle | Most |
   |---|---|---|---|
   | None (the page) | 7 | 9 | 11 |
   | All within 1,500 m | 3 | 5 | 7 |
   | All within 2,500 m | 1 | 2 | 4 |

4. **Attacks that walk to his bed are never asked.** The director said "we might have less enemy attack us during the night". He did not say that they come to his home, on a rhythm, whatever he does. The page lists only how many and how far. It needs a question.
5. **What such an attack does is not said.** Do the three go for him, his fire or his walls? What happens when he is not at home or not asleep?
6. **"7 magazines are the most he carries today" is wrong** (line 68 and the picture). Seven is what a tap of F gives. Holding F takes more, as far as the pack has room (`CrashWatchMags.cs`, switch on). The director decided there is no cap (memory `magazines-in-the-pack`).
7. **Weak point 7 does not fit line 68.** Killing 228 bodies needs 456 rounds, about 10 magazines. With 7 magazines he kills about 157 at best, which is 7 parts, not 11.
8. **The hall rule changes an approved number, and says nothing about after her fall.**
   - The director approved 30 s behind rock and 60 s in trees. Question 2 should say that it changes this. ATTENTION-1 did say so for its 100 m rule.
   - The 100 m rule it leans on is itself still an open question.
   - If her walls still block an escape after she falls, no later raid at that outpost can be ended inside it. The page must say which.
9. **The picture says her raids stop, and question 3 says her raid goes on.** The table on line 26 means a new entry. The picture card says "Stops: her patrols, her night attacks, her raids", without that.
10. **Two small mends.**
    - The distances are from before LD-REBUILD-3 (`63436ce64`). Home is now inside 800 m on 6 of 50 lands, not 2, and The Cut stands 548 to 1,373 m away. Weak point 4, line 57 and the sheet note need it. The night attack table does not change.
    - Line 108 lets scavengers take the metal in a body. CRAFT-1 says "Metal comes from wrecks, parts come from machines. (Decided)". It must also say if a pair that strips old wrecks empties ones he has not reached.

## Your three questions

1. **"Decided" marks: all hold.** Nothing on the WORLD-RULES-1 list is reopened without a question. Two approved things are touched and not named: the boss rule (1) and the 30 and 60 seconds (8).
2. **Night attacks: no decided rule is broken.**
   - "Only that" is about a night siege: more patrols and the cold. Three walking machines are a patrol. How many is his number.
   - Attention is not raised, so "camping at base shouldnt raise attention" holds.
   - The rhythm comes from the seed, so "no chance" holds.
   - "Home stays safe" stands in that memory as the Lead's reason, not as the director's words. That is why it must be asked (4).
3. **Halls, and a raid that goes on.** A raid that goes on after she falls keeps the decided rule. Halls that do not hide him change an approved one. Both are asked, which is right.

## Holds up

- count.py gives every number I compared: the attack table, the raid table, 38 s, 52 of 84, 11 parts.
- I rebuilt all 400 home distances from the Level Designer's stored land and tool. They agree within 1 m.
- With the LD-REBUILD-3 places the attack table is the same in every row.
- The live sheet says 4, 800 m, 0 and 0. RAID-CURVE-2 and THE-DEAD-1 agree, and their pictures too.
- The three readings of "loot stay until day" are laid out fairly, with 18, 22 and 48 minutes.

## Not checked

- The claim about the distance to the gate (within 15 m on all 400). It is in the message, not on the page.
- test.py: 23 lines passed in my copy, then I stopped it at my time limit. No line failed.
- Nothing was run in the game.
