# Check: LD-CLIFF-TEST-2, the test stretch with 15 degree turns

**PASS WITH NOTES.** I found no opening in the wall. The ground file fits the pieces that are on main now. The coder can plan from this page instead of LD-CLIFF-TEST-1.

Checked at `be5558a7c`: the README, all four pictures, the ground, the piece list and Art's piece files. I built the ground again: `ground.bin`, `ground.json` and `pieces.csv` are the same byte for byte. I ran all five scripts again. I ran no Unity.

1. **The page does not mention the hits of its own scripts.** It says "no opening in the wall, and no pit behind its edge" (line 113). `holes.py` still lists 85 hits, and `above_gap.py` prints 19 lines as "PIT". Neither is a real fault:
   - **All 85 hits are snow bank or gentle snow.** None is the steep hidden jump. 84 lie at the wall ends, 1 at East column 7.
   - **The "pits" are joins of zero width.** They stand exactly on the line between two pieces. A line dropped 5 mm to either side finds none.
2. **This stretch cannot test fault 7.** That is the climb where a turn stands beside a ledge. The ledges are in East columns 2 and 16, and the turns in East 6 and 8 and West 2 and 4. So the open question stays open after the test, and the page does not say so.
3. **Which way the front looks is still not settled.** I noted this for LD-CLIFF-TEST-1 too. The page gives a test with one piece, and that is enough to build.
4. **22 m² of the shaped ground lies on the frozen lake.** `test2.py` prints it, the page does not say it.

Holds up:
- **The two repaired joins are closed.** I looked at the step and the four turns in steps of 10 cm, from 6 to 100 m away, with 1.86 million rays. Four rays touched the ground's edge, all at the very top under the snow cap. None went through the wall.
- **The notes on LD-CLIFF-TEST-1 are answered.** The dips are 4 m deep, 4.8 m wide at the floor, and 0.2 m left of the middle for both ways. No ledge stands beside the step.
- **Neither ledge can be reached from the banks.** The snow below them is 5.6 m or more under Ledge_6 and about 12 m under Ledge_4. He reaches 3.2 m.
- Art's letter rule holds beside and above all four turns.
- 122 pieces, 86 at 194 degrees and 36 at 179. 2.8 hectares, 204,000 m³ up and 4,000 down.
- The walks: 2.7 and 4.3 minutes from A, 2.9 both ways from B. With gate and ends shut there is no way up.
- The table of joins on seeds 1 to 12, every number. Seed 1 is the worst with 36%.

For the Lead:
- Building still waits for the director's yes on the cliff lines card.
- Coder 6 needs this ground file and list, not the ones of LD-CLIFF-TEST-1.

Not proved: nothing was tried in Unity, and nobody has climbed on this ground. The mast is not in the piece list.
