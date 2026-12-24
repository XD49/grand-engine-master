# Check: ART-CLIFF-1f, the double notch

**PASS WITH NOTES.** The climb works in both ways and nowhere else. The new limit for "top reached" is right.

Checked at `4d86a48c5`: the page, the sheet, the scripts. I ran the shape test and the climb test again, four times with different limits. I ran no Unity.

**The limit (TOP).** 19.4 m is a fair limit:
- He reaches 20.3 m in way A and 20.4 m in way B. The notch floor is at about 20 m.
- The two control walls stop at 2.8 m and 6.2 m. So the lower limit does not let a bad wall pass.
- With the old 21.4 m both good ways count as failed, as Art said.

1. **The script still has 21.4 as its own limit** (`check5.py`, line 40). Whoever runs it without `TOP` gets "FAULT" on good pieces. The page does not name the setting.
2. **The 3.0 m step is not rounding** (page, line 30). The test allows a ledge edge up to 2.9 m high. The spot where he then stands may be up to 0.3 m higher (`check5.py`, lines 36 and 37). The printed step is measured to that spot. The result does not change.
3. **The Level Designer's test stretch still has the 2 m dip.** LD-CLIFF-TEST-1 was made for the old pieces. I told the Level Designer.
4. **The swap at 120 m was measured with the cliff's foot at the crash's height.** In the plan the cliff's foot stands 14 to 41 m higher, in thinner fog. So the swap will show more than 0.39 and 2.7 steps there. It is the same open point as in ART-CLIFF-5.

Holds up:
- No fault in 44 near files. Sides meet at 0.000 m. Rock through the snow: 0.3% on A3, 0% on B3.
- 0 floors reached outside the hand column, with every wall around it.
- The stills are labelled Blender, not the game. The weak case, 7 m from the wall, is shown.

For the Lead: the bare strip seen from behind is in the page's faults. You have already given it to Art as ART-CLIFF-8.

Not proved: whether a player finds the notch. The page says so.
