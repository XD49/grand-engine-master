# Check: SYS-FINDS-2 version 10, can he sleep in the small wreck?

**PASS WITH NOTES.** The answer holds: with the thin pieces he cannot sleep. A few times in the table fit seed 1 only.

Checked at `7f43e9e4d`: section 3b, the sheet, the new line in SYS-COAL-2, and `feed.py`. I ran it again: the same output. Then I counted the hours of death on all 40 seeds.

1. **"Dead by 02:00 / 01:47, on all 40 seeds" is not right for the hours.** All 40 die, but these are the hours of seed 1.

| Asleep from 20:00 | Page | All 40, usual side | All 40, worst side |
|---|---|---|---|
| Thin pieces | 02:00 / 01:47 | 01:47 to 02:26 | 01:31 to 01:55 |
| Two logs | 04:56 / 04:07 | 04:41 to 05:25 | 03:50 to 04:13 |

2. **"4.8 min" for logs on the worst side is only the first load.** The second lasts less, because the night wind grows. In the middle it is 4.2 minutes.
3. **With four logs on the worst side the fire is also out before morning,** between 05:58 and 06:11 on seeds 1 to 3. He lives, with 92 health or more. The page says this for the thin pieces, but not for the logs.

**Holds up:** a new thin piece every 78 or 65 s, on all 40 seeds 78 and 64 to 66 s. 7 or 8 and 9 pieces in the night. Eight pieces on the worst side go out from 06:07 to 06:20 on seeds 1 to 3, and nobody dies on any of the 40. I found no sleep in the code of the play branch either. The sheet and the page agree.

**For the Lead:** the page says itself that the approved thin pieces go against "keeping the fire up must not be the hard part". Eight thin pieces or four logs is a question for the director.

**Not proved:** that a log gives the heat of the thin pieces, and anything in the game. The page says the first.

---

## Older check

### Check: SYS-FINDS-2, version 9

**PASS.** All notes on version 7 are answered. I ran `now.py` again and every line came out the same.

Checked at `c0004593f`, with the sheet.

- Both ways to count the wind stand side by side. They match my count to within a few minutes.
- The new line is right: if he burns nothing until the words turn, he dies on seeds 30 and 32, worst side.
- The page and the sheet say that these numbers are for the 8 km land, not for the first sleeper play.
- The four logs are marked as not shown, and are still a question.
- The pistol has today's numbers. That fits the newest decision.

One small thing: the top of the page holds two approvals in one paragraph, and the older one still says "light gun".

**Not proved:** a heap of wood burning, and the gun in the crash world.

---

## Older check

### Check: SYS-FINDS-2, version 7, the ten pieces and the first night

**PASS WITH NOTES.** The sums repeat and all ten of my notes on version 5 are answered. One basis is overtaken by a newer decision.

Checked at `2f6be35ba`. I ran `trip.py`, `line.py` and `storm.py` again: every line came out the same. I ran no Unity.

1. **"The fire counts tonight's wind, as the director wants" (line 86) is out of date.** The newest line in `fire-status-and-forecast`: "Until then the fire status counts the wind as it is now." Until then means until the sleeper verdict.
2. **I counted the words again with the wind of the moment.** They change earlier than in the page's table:

| Pieces | Page, seed 1 usual / worst side | Wind of the moment |
|---|---|---|
| 10 | 16:50 / 18:11 | 16:02 / 16:56 |
| 9 | 17:44 / 19:00 | 16:56 / 17:44 |
| 8 | 18:38 / 20:41 | 17:50 / 18:33 |
| 7 | 20:05 / 22:25 | 18:44 / 19:29 |

3. **Then the words are wrong about the fire, but he lives.** The wind rises after midnight. The fire goes out at about 05:25 (usual) or 04:40 (worst side), not at 07:00. If he follows the words, he dies on 0 of 40 seeds, also with one, two or three pieces burned first.
4. **Four logs instead of eight thin pieces (section 3a) changes the decided 10 pieces.** The page asks, so it is a question and not a decision. That four logs fit under the bed and give the same heat is not shown.
5. **The counts are for the 8 km land.** The first sleeper play is on today's land. The page does not say this plainly at the top.
6. **Where the wood lies will change.** The director sent the small wreck back until the whole plane is designed.

**Holds up:** all tables; 106 s and 188 s are explained; the clash with "fire is easy" is named.

**Not proved:** the burning in a heap and the gun fight. The page says so. Nothing was run in Unity.

---

## Older check

### Check: SYS-FINDS-2 version 5, the wood and the gun in the small wreck

**SEND BACK.** The sums are right, but they stand on trip list version 1. The Level Designer replaced it five minutes later, and several answers change.

Checked at `f59c979df`. I ran `trip.py` and `line.py` again: on the old list `trip.py` gives your file exactly. The new numbers below are your own scripts on the list of `67c1f4512`.

1. **Every table is out of date.** He now arrives at 13:47, 16:43 and 14:44, at 81, 89 and 105 m. There are 40 seeds with a wreck, not 36.

| | Page, version 1 | On the new list |
|---|---|---|
| Ten from arrival on | Only seed 1 dies. 13 / 21 of 36 | **Seeds 1 and 3 die.** 16 / 30 of 40 |
| No fire until 20:00, then ten | Seeds 1 to 3 live | **Seed 3 is dead at 18:55** |
| 2 now, 8 at 20:00 | 0 / 0 | 0 / 0, still holds |
| 2 now, 8 at 21:00 | 2 / 4 | 1 / 3. Seed 3 has 18 and 9 health left |
| 4 now, 6 at 20:00 | 0 / 0 | 0 / 1. Seed 3, worst side: 1 health |
| Two pieces, then six | Lives on 1 to 3, 41 health at worst | **Seed 3, worst side, dead 06:58** |
| 14 from arrival on | Seeds 1 to 3 live. 0 / 3 | The same |

2. **"Two of the ten are spare" is no longer true** (section 3). One is.
3. **"Up to four pieces are safe" barely holds** (section 1). On the worst side 34 seeds end under 60 health and one dies.
4. **The missed wood is worse than written** (section 4). Two and then four, at 20:00 or 21:00, kills him on all 40 seeds, not on 33.
5. **Obeying the line is less safe.** With two pieces first he dies on seeds 30 and 32, worst side, and seed 3 has 11 health left. With one piece first he lives on all 40.
6. **The words are decided now, after this version:** "Lasts the night" / "Will not last the night" (memory `fire-status-and-forecast`). The page and its sheet show "Goes out tonight".
7. **The line must also count tonight's weather and change when the surroundings change** (the same decision). The page counts one calm-day wind curve and does not name bad weather.
8. **Question 1 is half answered.** The line is decided. What is left is only: ten pieces, or 14 until the line is built.
9. **A heap that always kills goes against a decision, if it is true.** On 12 December he asked for a fire that answers and is not the hard part (memory `fire-easy-juggling-hard`). A piece every 75 seconds all night does the same. The page names both as weak points, but not the clash. This one is for the director.
10. **The burning time of one piece needs a line.** `line.py` prints 106 s for a piece that is fed, and 188 s for a piece alone. The page does not explain why the two differ, and both the heap and the 75 seconds rest on them.

**Holds up:** the heap, on the new list too: all four ways kill him on all 40 seeds. The code gives each piece its own life (`WoodFire.cs`, line 423), so wood lit together does burn together. The world's setting of 3 for longer wood is in the code's tests.

**For the Lead:** card sys-finds-2 shows the old numbers. Seed 3 is now a second seed that dies.

**Not proved:** the heap in the running game, and the gun fight counts, which I did not run again.

---

### Check: SYS-FINDS-2 version 4, ten pieces with the new wind, and the light gun

**PASS WITH NOTES.** Every night and every gun number on the page repeats.

Checked at `248da8c67`: the page, the sheet, `tall.py` and `gun.py` run again in a copy. Nothing was played.

**Closed at `c3a860be5`: notes 1 and 2.** `tall.py` makes the day lines now and repeats fully. Page and sheet both say 80 m. Note 3 is marked open for the Lead.

**The new count, if he misses the four pieces outside:** it repeats. The page first gave only the second fire lit at 20:00. Since `aa0f31ff9` it has the milder 21:00 row too, and both rows match the output:

| 2 pieces, then 4, on the bed | Dies, usual wind side | Dies, worst wind side |
|---|---|---|
| Lit at 20:00 | 9 of 15 worlds | 15 of 15 |
| Lit at 21:00 | 0 of 15 | 12 of 15 |

1. **"By day the wreck needs no fire" has no script.** The three lines for 19:00 and 20:00 stand at the end of `tall_out.txt`, but `tall.py` does not make them, and no other file in the folder does. The page needs them for a claim.
2. **The page and the sheet give a different height for "tight".** The page says from about 80 m he needs a fire by day too. The sheet says ten get tight at 95 m or more.
3. **The wood places differ from the Lead's last order.** Here all ten lie inside, 2 loose and 8 tied. The park note (add 84) tells Art 2 loose, 4 under the bed and 4 outside. The Lead must settle it.

**Holds up:**
- 10 lit on arrival: dead on seeds 1 and 3, alive on seed 2. The new wind gives 8 to 97 minutes more.
- 2 and then 8 at 20:00 or 21:00: alive on seeds 1 to 3 and on all 15 worlds, with 100 health.
- At 95 and 110 m ten at 20:00 kill him.
- The gun table, and 46, 3 and 0 in a hundred at 7 of 10 hits.
- The page says plainly that the pistol is its own reading of "light gun", and that the split and the 20 damage are proposals.

**For the Lead:** the question to the director is one shot or two for a small machine.

**Not proved:** arrival at 80 to 110 m, shots a second, and the pistol in the crash world. The page says all three.

---

## Older check: version 3

### Check: SYS-FINDS-2 version 3, the wood in the small wreck

**PASS.** My three notes on the first version are answered.

Checked at `bf1869012`: the page, `all15.py` and `badday.py`, both run again with the same result. Nothing was played.

**Holds up:**
- The second match and kindling now lie in the bundle, so the first fire cannot use them up.
- The page says it replaces the wood places of SYS-FINDS-1, and that page says it too.
- 2 pieces and then 8, at 20:00 or 21:00: he lives on all 15 worlds with 100 health, on the bed and beside the fire.
- 2 and then 6 fails beside the fire on seeds 1, 5, 6 and 40.

**Not proved:** 15 loose pieces on the new worlds, and whether 8 pieces fit under the bed. The page says both.

---

## Older check: SYS-FINDS-2, the wood in the small wreck

**PASS WITH NOTES.** The wood count holds, and the rifle reading is right. The matches and kindling for two fires are not on the page.

Checked at `b583b4e83`: the page, the sheet, the sums and the gun code on `origin/survival/one-1`. I ran `wood2.py` and `more.py` again: all the same. Nothing was played.

1. **Two fires need two matches and two lots of kindling. The page does not name them.**
   - SYS-FINDS-1 puts 2 matches and "a handful of kindling" in the wreck.
   - If he uses all the kindling on the first fire, the second fire at 20:00 may not catch. Nobody counted that.
2. **The page does not say that it replaces the places in SYS-FINDS-1.** There 4 pieces lie inside and 4 outside at the broken end. Here all 10 are inside. Art and the Coder need one list.
3. **"15 loose pieces also works" fits the worst case exactly** (line 74). Seed 3 needs 15 in the worst wind. There is nothing left over.

**Holds up:**
- 10 pieces lit on arrival kill on seeds 1 and 3. Two on arrival and eight at 20:00 live all 12 nights.
- 6 at dark die beside the fire on seed 1 in the worst wind. My own sum says the same, with half an hour between us.
- The page uses Art's new door numbers.
- **Rifle only:** `LoopGun.cs` line 417 changes any other gun back every frame, and line 418 blocks the keys. `CrashWatchPatrol.cs` lines 147 and 151 switch it on. The pistol has 14 shots, and its own note says 2 hits for a plain dummy.

**For the Lead:** your position was "gun yes if it exists". It exists in the playground only. Systems now says later.

**Not proved:** whether 8 pieces fit under the bed, and whether a player reads "loose" and "tied" as "now" and "later". The page says both.
