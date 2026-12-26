# Check: OFFICE-RETEST-5 part 1, on fbb1c412a (Office)

**Update, 26 Dec, page text at `0a18ab7dc`:** the notes are on the page, except one half of note 6. No new runs; the run lines are unchanged since `7424255a0`, and all results are still from `fbb1c412a`.

- Note 6: the script is now on the branch. I ran it on the seed 1 stills and most of the seed 2 stills, and it gives the page's wake figures (seed 1 x4.4 and x6.1, seed 2 x4.2 and x3.7). Seed 3 not run.
- Note 6, still open: the page still lists seed 3 at 15.9 m as "not seen as teal". I can see teal in that still. The page should say that this is the script's limit, not the eye's.
- Note 7: the hold is on for the walks in all five hull logs. I read its on and off lines in each.
- Still owed, on `3427b01ba`: a death with no input, Alt+R with no input, three walks at (35.6, -105.1).


**PASS WITH NOTES.** The numbers I compared match the run lines. One conclusion is wrong and is being corrected, one asked test is missing without a word, and one repeated stop is not named.

Checked at `7424255a0`, 26 Dec, park read to add 319: the page, the run lines for B, E, H, I, cw30 and cw39, and 12 pictures. I ran no Unity. All runs are on `fbb1c412a`, which is no longer the newest build.

1. **B: W did walk him in the black, after a death and after Alt+R.** The page leaves the first open and calls the second "the same size as the game's own settling". The places in `s1/s2/s3_full.txt` say otherwise:

   | seed | after a death: lift place against the first start's | after Alt+R: moved from where he began |
   |---|---|---|
   | 1 | 2.8 m | 0.61 m |
   | 2 | 2.8 m | 0.50 m |
   | 3 | 3.2 m | 0.62 m |

   After Alt+R the game did not set him down again, and he moved the same way (north) each time. The Office Lead saw this first and the Lead has accepted it. A run with no input after a death is still owed.
2. **The seed 3 nose spot (35.6, -105.1) was asked for and not walked, and the page does not say so.** Add 313's brief asks for three walks with keys in each direction. "Not tested" leaves it out. Only the Office Lead's message says it. The point stays open.
3. **cw30: all three runs stop at the same place on the way home, and the page gives only the counts.** The place is near (23, 37.6), about 168 m from the end, on a rise of 0.8 m within 1 m. He touches only the ground there. Run 1 also stopped at (24.6, 174.4) and (20.4, 43.3). He got past every time.
4. **I, seed 7: "stops where the picture shows nothing" is too strong.** The STUCK lines also name `HULL_Nose`, and line I lists drawn snow within 0.5 m. The Lead treats it as no bug unless the window shows otherwise on `3427b01ba`.
5. **After a death the view turned 1.0 degree more than at the first start, on all three seeds.** The page prints the numbers and does not point at it. It may be the mouse or the body lying down. The run with no input would tell.
6. **The beam brightness table cannot be checked.** Its script is not on the branch. On seed 2 the beam measures weaker at its brightest (x3.7) than at its weakest (x4.2), so the fire's glow is in the numbers. In the seed 3 still at 15.9 m, listed as "not seen as teal", I can see teal.
7. **The hull logs say two things about what was forced.** Most lines say "warmth and health held", the first and last lines say "NOT held". The page says held.

**Holds up:**
- First start: 0.50 m and the same turn with and without input, on all three seeds.
- E: F, Q, 1, 2 and 3 act while he falls. The lines match the page's table. This is the "before" for the mend in `3427b01ba`.
- cw30: HOME, 0 FAILED, three times. cw39: PASS, three times.
- Hull: 12 legs of 12 through on each of the five seeds. On seed 2 his place is now in `HULL_Nose`.
- RIFLE can be read at 5.5, 5.8 and 4.0 m in the stills.

**Not checked:** the outside pictures beyond one; the frame counts in G; "0 game errors", because the full Unity logs are not on the branch.
