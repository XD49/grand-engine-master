# Check: TRAIL-PACK-2, the notes mended (Coder 5)

**PASS.** All notes are on the page as given.

Checked at `bc7fe1315` (`survival/trail-pack-2`), 26 Dec, park read to add 318: the page's points 4c to 4e and the new file. No code changed. I ran no Unity.

- The page says that the red run broke and that its save and load part never ran.
- The print counts of the three runs, 13, 15 and 31 of 31 steps, are now in a file.
- The page says that the gate no longer guards against a deadly drop at a load.

**Not proved:** that only a gate can drop him 52 m. That is Coder 3's reading of the code. No test of a load far from where he stands is shown.

---

## Older check

### Check: TRAIL-PACK-2, the owed proof (Coder 5)

**PASS WITH NOTES.** The owed points are done and the logs back them: green on the tip, red with the feet taken out, the slope printed. No game rule changed.

Checked at `11a00edb4` (`survival/trail-pack-2`, on `fbb1c412a`), 26 Dec: the page, the gate's change, the three log files. No Unity run. No stills of this round are in git.

1. **The red run also broke, and the page does not say so.** `trail_world_gate_lines_no_feet_red.txt` ends in a NullReferenceException after point 4. Its save and load part never ran. The page says only "red on 6 lines". The six lines are true, and they are enough for what was owed.
2. **"13 of 31 and 15 of 31 in the two runs that broke" cannot be checked.** The saved death file starts after pass 4 and has no print count. The green run's 31 of 31 is in its file.
3. **The log already says something about the drop.** In the green run the whole count is 1 fall, though he was put far away twice, brought back once and loaded once. So at most one of those moves dropped him 52 m. In the death run it was the first trip. The save and load to a near place then very likely did not drop him. A load far from where he stands, and a restart, stay untested, as the page says.
4. **The gate removes the fall-hurt part for the rest of the run, not only "for the far trips".** It is destroyed, never put back, and the save and load come after it. So this gate can no longer see a deadly drop at a load. It does print the fall count, but as "not a check".

**Holds up:**
- All numbers of the page's table match the log (9.3, 4.4, 2.3, 1.3 cm; 1.85, 1.52, 1.96, 1.61 m/s).
- Feet off: 1.85 then 1.81 m/s, with the same packing. So the gain comes from the prints.
- The new pass 4 line did not come up in the run, as the page says.
- 28 soft edges before, 28 after the ground came back, 28 after the load.

**Not proved (the page says so):** level ground, other seeds, running, carrying, night, a second green run on the tip.

**For the Lead:** who answers whether a load or a restart far away can drop him 52 m. The page gives it to Coder 3.
