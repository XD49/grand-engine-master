# Check: ART-CLIFF-7, walls that turn 15 degrees

**PASS WITH NOTES.** The pieces fit, hold no bare hand, and swap unseen in the day fog. The numbers that disagreed are explained.

Checked at `000334a32`: the page, the sheet and the 16 files. I ran `check14.py`, `ends14.py`, `angles14.py` and the far part of `render14.py` again. I added a climb test and a test of the caps' sides. I ran no Unity.

1. **Why our angle numbers differ: the land, not the script.** Mine came from the old 4 km land. Art's come from the 8 km worlds.
   - With my script's look-ahead on the 8 km worlds I get Art's numbers, to within 1% or 0.1 m.
   - With Art's setting on the 4 km land I get my old ones.
   - The game's world is 8 km, so Art's numbers are the ones to use.
   - The change in `mark1.py` that is not committed plays no part. The line's script does not load it.
2. **"Far pieces, 0.000 m" is not right for the far caps.** They are up to 0.04 m off, depending on the neighbour. The older far caps differ from each other in the same way. `ends14.py` does not test caps.
3. **The caps' solid shapes were not tested either.** I tested them: 0.000 m.
4. **"15 alone runs away in all three worlds" is milder on seed 1** (con 3). There the middle is 1.2 m off, and the worst twentieth 23 m. On seeds 2 and 3 the wall is lost by kilometres.

Holds up:
- Every other number on the page came out the same: the sides, the triangles, the angle table and the six swap numbers.
- **The climb beside a hand way, which the page lists as not tested, now is.** I stood the new pieces on both sides of ways A and B, in all four mixes, at 3.2 m reach. The top is reached, and no floor outside the hand column.
- The fault in the 45 degree In corner is real: 0.186 to 0.187 m on the turned side of its solid shape, in all three rows. I passed those files in ART-CLIFF-4 and did not see it.

For the Lead:
- May Art fix the solid shape of the 45 degree In corner? It is part of an approved piece. The rock he sees does not change.
- `reports/level/ld-cliff-2/README.md` line 73 still has my 4 km numbers. The Level Designer should take the 8 km ones.

Not proved: Unity, the swap with no fog, a climb beside the ledge pieces, the frame cost.
