# Check: SYS-BRUTE-1, the big one in the swarm

**Update at `10a83f176`: PASS.** All five notes below are repaired, on the page and in the picture. It can go to the director.

- The new table (health 40, 60 and 80 at one hit in five and one in four) matches `sums_out.txt`.
- His run of 4.0 m/s is in the code: `sprintSpeed`, `Move/MoveSettings.cs` line 22, at `923aeb373`.
- Holding F is named in SYS-RAID-DAY-2 line 76 and SYS-SHEET-PLAN-1 line 27, as the director confirmed. Both stay PASS.
- Still open for the Lead: does the charger stay in the first zone?
- Not proved: nothing was run in Unity, and how often a person hits is a guess. The page says both.

## Older check, at `07eacc714`

**PASS WITH NOTES.** The count is right, but notes 1 to 3 should be repaired before the director reads it.

Checked at `07eacc714`. Game code read at `923aeb373`, the build he played. The newest decisions are of 25 Dec, park add 159 (`c9114d14b`), which came after this page.

1. **The pick-up rule is older than the newest decision.** Line 68: "he picks it up by hand", for every load. On 25 Dec the director agreed to this: materials and ammo are walked over, and only gear needs a hand (`raid-fog-brute-drops`). So the magazine and the part are walked over.
2. **"With 40 it is a little harder" is only true for a good shot** (line 88). At one hit in five, `sums_out.txt` gives 63 of 100 with health 40, and 93 without big ones. The page and the picture give health 40 only at one hit in four (96). He chooses between 60 and 40, so he needs both numbers: 25 or 63.
3. **"About one piece of gear" hides the raids with none** (line 71). If each big one has a chance of one in four, four kills give no gear in about 32 of 100 raids. The picture shows exactly one in four. The page must say which it is: a chance, or always one in every four.
4. **The rows of the table are not raids of one size** (lines 57 to 62). "My pick" keeps 53 machines. "One in every five waves" is 54, and "added to every five small" is 63. The page says only of the last one that it is added.
5. **"About 4 s after the ice is off" holds only if he has not taken the core** (line 14). SYS-RAID-DAY-2 says about 134 s, because the waves wait 10 s after he takes it. That is about 14 s.

**Holds up:**
- I ran `sums.py` again. All lines are the same as `sums_out.txt`. The rows without big ones match SYS-RAID-DAY-3: 93, 100, 100, 100.
- The numbers for the small one are in the code: health 20, bite 14, an eye hit always kills, a hunter that is hit backs off. Its back is 0.96 m high, and 1.7 times that is 1.63 m.
- The two readings of the director's words are both shown, and question 1 asks. That is the right form: he has not said which one he means.
- Drops: the load is seen on its back, small ones drop only ammo and scrap, and there is one named part. This fits 19, 20 and 23 Dec. The director confirmed the big one as the marked body on 25 Dec.
- It is not a small Knocker, as he agreed. The picture says that the bodies are sketches.

**For the Lead:**
- Does the charger stay in the first zone? In this raid it comes with wave 8 only, after the ice is off. My older note, "from 75% thaw or wave 8", was wrong for this raid: the 75% rule works only when the Watcher's clock is off.
- An older rule says "The first sieges send one breaker" (`balance-tiers-coop-decisions`). Taking the charger out changes that rule, so it is the director's to say.

**Not proved:** nothing was run in Unity. How often a person hits is a guess, and the result depends on it more than on anything else. I did not find the source of his run speed, 4.0 m/s.
