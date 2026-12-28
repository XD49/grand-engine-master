# Check: LD-MARK-2, the crash chosen by the mast

**PASS WITH NOTES.** Every count on the page is right. But the new 45 minute limit stops none of the places the page warns about, and the walk to the wreck from the new places is not measured.

Checked at `5df39cfa9`: the README, the map, `mark2.py`, `mark2_read.py` and the generator lines. I counted all tables again from the saved results. I ran four spots again (seeds 2, 3, 11, 12): same as saved. I also ran `mast_a.py` again. I ran no Unity.

1. **The 45 minute limit does nothing on these seeds.** Fault 1 (line 15) asks for a fixed limit because seed 2 passes "only on paper". The proposal then sets 45 minutes (line 90), and seed 2 passes it with 41 to 44.7.
   - It costs no seed because it rejects no place at all, on any of the 12 seeds, under the first two rules.
   - At 40 minutes seeds 2, 7 and 11 have no place, with the wider rules. The page's table shows the 3, but not which seeds.
2. **The walk to the wreck from the new crash is missing.** The page measures only the walk to the Watcher.
   - The Lead's plan for the first trip is the wreck, by the marked way. The Watcher comes later (card ld-first-8).
   - LD-ABOVE-1's cold numbers for seeds 2 and 3 belong to the old crash and the old marked way. There seed 2 arrives with 1 warmth. The page does not say that they must be done again.
3. **On seeds 1, 4, 9 and 11 today's rules offer only one spot to test.** The page says that seeds 1, 4, 5 and 9 "have exactly one spot each" that passes (line 16). It does not say that three of them had no second spot to try.
   - Spots offered by today's rules, seeds 1 to 12: 1, 8, 13, 1, 2, 2, 10, 6, 1, 3, 1, 3.
   - The row "Spots tested" (41, 29, 76 and so on) belongs to the third rule only.
   - The cause: the generator asks for 2000 m to the storm, then goes down in steps of 250 m. It stops at the first step that has any spot.
   - So step 1 of the proposal has nothing to choose from on those four seeds.
4. **"About 2000 m" from the storm is not what today's rule gives** (line 45). By the generator's own measure, today's crashes lie 1330 to 2353 m from it. Seed 11's crash, at 1330 m, is nearer than the "wider" limit of 1500 m.
5. **The strict 10 m rule is not met on the one way counted with real pieces.** There 0.9 to 1.3 m is hidden, on seed 1's test stretch. The page says so, and its own table shows that up to 3 m hidden changes no count. So the generator needs the looser limit, not "all 10 m".
6. **The committed counting script does not print the "today" column of the limits table, nor its last three rows.** My own count gives the same numbers for all of them.

Holds up:
- The three rows of places, the five seeds whose crash fails today, and all 13 rows of the limits table.
- 44 of 133 spots on seed 7 and 12 of 28 on seed 11 have no walk to the Watcher. On seed 11 he gets to 326 m.
- The land of all 12 seeds is byte for byte the same with the extra lines. The page claims only seeds 1 to 6.
- No seed has more than two separate places under the first two rules.
- Both columns of seeds 2 and 3, and the moves on seeds 10 and 12.
- The mast stands better on the right of the notch: 1.0 m hidden against 1.3.

For the Lead:
- Which limit to the Watcher is meant? 45 keeps seed 2, and 40 drops seeds 2 and 7 as well as 11.
- The crash moves closer to the storm on seed 2 (1.8 to 1.5 km). "Storm 2 km from home" is still an open question to the director.

Not proved: walking times come from a formula, as the page says. I did not run all 556 spots again, only the four. I did not check the 41 pixels, the 24% through the fog, or the hill behind the mast.
