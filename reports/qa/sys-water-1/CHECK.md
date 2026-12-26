# Check: SYS-WATER-1, second reading after the mends (Systems)

**PASS.** All ten notes are mended, and the page now gives the coder the Lead's step A.

Checked at `5c5e25288`, 26 Dec, park read to add 359: every changed line, `build.py` run again in a copy (same page, all code lines hold at `3c907c0f7`), and the sheet tab (32 rows, same numbers as the page). I ran no Unity.

- **Build order:** step A is floating and swimming at the surface, with three rows from the table. The core and the rifle stay as they are. Everything else is step B. This matches adds 355 and 356.
- **The different night times are explained.** SYS-ICE-2 left the wind out. Without wind the same sum gives 34 s and 57 s, and `build.py` now tests that.
- **The ice edge goes by his weight.** 4.8 cm empty, 7.2 cm with a full pack, as on SYS-ENV-1.
- **The warning about `IceField.cs`** 329 and 335 is right.

**Still open, and the page says so:**
1. How many rivers are deep enough to sweep him away is not counted.
2. What raid machines do today when no way leads to him is not checked.
3. How he gets ashore in step A is not solved here. Today the steep bed refuses his step. The page warns the coder.

**For the Lead:** the page now has nine questions for the director, not seven. New are 8 (do metal, stone and guns sink) and 9 (what raid machines do when he swims away). It also tells the director that deep water can now kill.

---

## Older check

### Check: SYS-WATER-1, swimming and the current (Systems)

**PASS WITH NOTES.** The sums are right and the numbers are marked as stand-ins. But the build advice goes against the Lead's step A, two rules are marked as the director's that are not, and the clash list misses four things.

Checked at `fbdee6842`, 26 Dec, park read to add 358: the page, the picture, the sheet tab, `build.py` run again in a copy (same page, code lines hold at `3c907c0f7`), and the older pages it touches. The director's rules are read from the Lead's proposal text, which the director answered with "I agree with all". I ran no Unity.

1. **The page tells the coder to build the wrong first piece.** "Smallest thing worth playing" says wade, swim, go under, climb out, fully wet. The Lead's step A (add 355) is only: he floats and swims at the surface, never walks under water, the camera never goes under. Going under and stamina are step B. Core and rifle stay unchanged in step A (add 356), while the page puts the rifle on his back and drops the core.
2. **`water.wet_from` is marked DECIDED, and it is not.** The agreed rule is "in water he is fully wet at once". From the knee is Systems' own pick, and it is question 4.
3. **Metal, stone, guns and tins sink and stay.** The agreed rule is "the same rule moves logs, bodies, loot and machines". So this is a change to a decided rule. `water.loot_flow` is marked DECIDED, and there is no question about it.
4. **The way out over ice fails with a full pack.** The page says 5 cm can carry him. SYS-ENV-1 says 5 cm holds 88 kg, and he weighs 180 kg with a full pack, which needs 7.2 cm. After the 2 safe seconds he breaks through again. The planned pond edge of 6 cm holds 126 kg.
5. **The stamina line is the old one.** The page uses "the one beside him". The later decision is the glass by his hands (option B, "replaces the 1A line").
6. **Every river gets twice as cold, and the page does not say so.** At 0.6 m he is 7.5 degrees colder today (SYS-STATE-1). With full wet from the knee it is 15. SYS-STATE-1's lines for the river and the hole are then out of date. This belongs in question 4.
7. **Two of Systems' pages give different night times.** In made clothes at midnight, 1.2 m or deeper: warmth empty at 34 s and dead at 1.0 min in SYS-ICE-2, 26 s and 43 s here. The page does not say why.
8. **"Most rivers" is not counted.** Weak point 1 and question 7 say most rivers are too shallow to feel the current or be swept away. The page itself says the rivers were not counted. The director would be answering question 7 on a guess.
9. **The playground's climb out does not work for a swimmer as it stands.** `IceField.cs` `Out()` needs his feet on the ground (`pl.Grounded`). The page calls it the rule to take over, and does not warn the coder.
10. **A gap: the raid.** The Lead's text said a river becomes a way to escape a raid, and asked if that is too kind. The page does not say what machines do when he swims away: wait, shoot or lose him.

**The clash list, as you asked:** both 23 Dec rows are quoted fairly. "Falling in does not kill him": the director's words then were for waist-deep water, "the cold may kill him, the hole does not". Drowning was agreed on 26 Dec, but nobody told the director that it ends the older rule in deep water. One line in the batch would do. "Slides him only in rapids" is question 2, and that is right.

**Holds up:** the survival times (all twelve rows come out the same); 22 and 38 km2 for waist and chest depth; the push table; 0.6 m at 8 km2; the sheet's 31 rows, same numbers as the page.

**Not checked:** river depths on seed 1, and whether 14 times the root of the slope fits the drawn water.

**For the Lead:** Coder 4 should build step A from your order, not from the page's "smallest thing". Two questions are missing from the batch: metal loot that sinks (3), and that deep water can now kill.
