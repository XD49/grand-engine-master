# Check: RAID-TABLES-1, the raid curve, attention and the dead, second pass

**PASS.** All seven notes are mended on the pages.

Checked at `7ac49ae88`, park read to add 317. I read the changed lines of the three pages and of the sheet and picture scripts. I did not open the remade pictures, the saved sheet or the live sheet again. I ran no Unity.

- The raid clock now starts at the find. I counted the new sums with Systems' script: 53 machines at 100 s in both today's raid and siege 1, and 141 in siege 2. All three match.
- The 100 m rule is its own question for the director. A core whose fire is out no longer holds him.
- Hiding lowers attention only after he is found, and the page says so.
- The scout rule of 24 December stands until the director answers.
- "Small" scavengers are marked as Systems' pick. Their looting by day is asked, with the Lead's reading beside it.

**Not proved:** nothing was played, and the pages say so.

**For the director, already on the pages:** may hiding near a thawing core fail to end the raid, and may scavengers carry loot off by day?

---

## Older check

### Check: RAID-TABLES-1, the raid curve, attention and the dead

**PASS WITH NOTES.** The numbers are right and marked as stand-ins. One count against the code is wrong, two rules have gaps, and one word marked "decided" is not.

Checked at `4bed7ff7e` (CRAFT-1 at `ef28fb558`), park read to add 317. I read the three pages, the three pictures and the saved sheet. I compared the numbers and marks of the three live tabs with it. I ran `sums.py`. Code read at `fbb1c412a`. I ran no Unity, and not `test.py`.

1. **"The thaw takes 120 s, so the last 10 seconds are new" is wrong** (RAID-CURVE-2, weak point 3).
   - The raid's clock starts when the Watcher finds him, not when the thaw starts.
   - The core's first beat comes at 8 % of the thaw (`SwarmSleeper.cs` 26), about 10 s in. "Found" comes about 10 s after the call (`WatchGazeSettings.cs`, `foundAfterS`).
   - So with a full fire the core is free about 100 s into the raid, before today's last wave at 108 s.
   - 120 s also holds only at full warmth. A weaker fire makes the thaw longer.
2. **Trees do two things on ATTENTION-1.** The picture's day says "in trees: stands still". Its table says trees take 1 a second, decided. The second is only true after he is found, and neither the picture nor the tab says so. The same goes for rock.
3. **The 100 m rule does not say when it stops.** A fire that goes out stalls the thaw, and the core does not freeze back. The page does not say if such a half-thawed core still counts as "thawing". If it does, hiding near it can never end the raid.
4. **The 100 m rule needs its own question.** It changes something the director approved on 24 December: 30 s behind hard cover, 60 s in trees. The page asks only for the number of metres, not whether he wants the rule.
5. **"An older rule must go" is too strong** (ATTENTION-1, weak point 4). The scout rule of 24 December was approved on a card. The rule of 25 December is about the Watcher's attention, and does not name scouts. Until he answers, the scout rule stands.
6. **"Small robots ... Decided" for the scavengers is not all decided.** His words were "some scavenger robot". That they come for loot, roam and must be fought is his. "Small" is not. It is on the page, in the picture and in the tab.
7. **Scavengers by day meet the Lead's reading.** The Lead read "loot stay until day" as: nothing is carried off by day. The picture lets scavengers strip 52 of 84 bodies before dark. The page should name that clash in question 1.

**Systems' three questions:**
- Marked "decided" but not: only "small" in note 6. I found no other.
- The home fire: it is marked as a reading and asked as a question. That is right, but for the title in note 5.
- The 100 m rule does not break "a raid ends only by escape". He can still escape farther out, or die. Notes 3 and 4 remain.

**Holds up:**
- Every machine count on RAID-CURVE-2 matches `sums.py`, and the live tabs match the saved sheet.
- Today's waves, the 40 alive, the charger with wave 8, the find at 60, the rise and the fall match the code.
- Bodies sink after 8 s, and 384 is the drawing limit.
- One curve, level sets how much, place sets what, bosses outside, big raid at a running daughter: all as decided.
- CRAFT-1: the bench price and the "night (open)" cells are mended.

**Not proved:** nothing was played, and the pages say so. "ALL PASS" is Systems' own run.

**For the Lead:**
- Does the 100 m rule go to the director as its own question?
- May scavengers take loot by day?
