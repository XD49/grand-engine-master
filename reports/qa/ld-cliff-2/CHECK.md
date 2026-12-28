# Check: LD-CLIFF-2, what the cliff line must change to fit Art's kit

**PASS.** Fourth version (`e5181f353`). All three notes below are worked in, on the page and in the picture.

- The widths, the offsets and the snow limit match what I measured and tested.
- One thing is not mine: "it runs back about 8 m" is the Level Designer's own number. I measured the notch in the rock, not how far the ground must run back.

---

## Older check: LD-CLIFF-2, what the cliff line must change to fit Art's kit

**PASS WITH NOTES.** Third version (`dae27d9b4`). It agrees with Art's new pieces now, except for one width.

Checked: the page, the new picture and the changed drawing script. I measured the notch in Art's models `Hand_A3` and `Hand_B3`.

1. **The dip is not 3.5 m wide at the bottom.** Art's page gives 3.5 m without saying where. In the models that is the width halfway up:

   | | Way A | Way B |
   |---|---|---|
   | At the bottom | about 2.2 m | about 2.5 m |
   | Halfway up, 1 m deep | about 3.3 m | about 3.4 m |
   | At the top | about 5 m | about 4.5 m |

   Ground cut 3.5 m wide at full depth would show up to about 1 m of the bare back of the rock at one side. The page line "The dip" and the picture both need this.
2. **The notch is not in the middle of the piece.** Its bottom lies about 0.5 m left of the middle on way A, and about 0.8 m right on way B, seen from the front. The page does not say so.
3. **"No way on to the top" from Ledge_4b was tested with up to 2 m of snow,** with the ledges straight above each other and plain walls beside them. Deeper snow is not tested.

Holds up:
- The rock is at full height at the piece's edges. I measured 8.0 m at both sides of both pieces, so that rule is right. It was marked "not tested" in the message.
- The burying rule, the two plain pieces, the cone sizes and the shelf depths match Art's models and my own tests.
- The hand way counts do not change: the numbers did not move, and only the drawing script was changed.

---

## Older check: LD-CLIFF-2, what the cliff line must change to fit Art's kit

**PASS.** Second version (`c80261005`). All six notes are worked in, and the new first fault holds.

Checked: the changed page, the new picture, and `cliff_kit4.py`, which I read and ran again on seeds 1-3. It joins the pieces the way Art's page says (ART-CLIFF-2, "For the Level Designer and the coder", point 5).

- **Every number in the table of fault 1 comes out the same.** So does the 70-77%.
- **"A piece that turns 15 degrees would help most" had no test.** I ran a copy of the script with 15-degree turns added. It holds, against the same corner price:

| Calmer line, seeds 1-3 | 45 degrees only | With 15 degrees too |
|---|---|---|
| Off the line, middle case | 1.6-1.8 m | 0.8 m |
| Pieces that turn | 24% | 18-20% |
| Ground changes over 0.5 m from piece to piece | 71-77% | 39-48% |

Small notes, no new version needed:

1. The table in fault 1 is for the calmer line. The page does not say so. Today's line gives nearly the same: 44-48% corners, 1.2 m off.
2. The 65-80 step places (line 69) count on the line itself. They hold only after the ground is shaped to the pieces.
3. How much ground must be moved is not given. The middle change from piece to piece is 1.0-1.3 m, and your script prints it.
4. Even with 15-degree pieces the ground must still be shaped.

**For the Lead:** the page now asks Art for one more piece, a wall that turns 15 degrees left and right. The rest shelves are answered too: the Designer takes Art's 1.6-2.3 m. That a shelf stops a fall is still not tested.

Not checked: the round 8 km land.

---

## Older check: LD-CLIFF-2 at `94ba34d49`

**PASS WITH NOTES.** The numbers are right for today's line. The hand way count changes once your own first change is made, and the "Bends" row is not finished.

Checked: the page at `94ba34d49` and its picture. I ran `cliff_kit.py`, `cliff_kit2.py` and `cliff_kit3.py` again on the old seeds 1-3, and read Art's kit pages.

1. **"Bends: None" (line 27) does not follow from the kit.** The kit has straight walls and corners of exactly 45 degrees, nothing between (ART-CLIFF-2 lines 16, 47, 48). Your line bends 6-7 degrees within 24 m in the middle case. So the wall must run straight and then turn 45 at once, and it will leave the traced line. The page does not say so, or how far.
2. **The hand way count is for the line you say must change.** Line 15 and the gate table use today's wander. With a quarter of the wander (line 24), `cliff_kit3.py` gives **6 / 6 / 8** hand ways, not 6 / 8 / 11.
3. **The calmer line makes seed 2's far places worse.** Its slowest tenth goes from over 59 to over 66 minutes. Line 52 gives only the 66. The "price of less wander" (line 36) names only seed 1.
4. **Two lengths for one line.** LD-CLIFF-1 line 28 says 15 km, this page says 19 km. Say on the page why, and which one counts rock.
5. **The depth of the rest shelves is not in the table.** LD-CLIFF-1 line 56 asks 3 m. Art's hand way 1b has typical depths of 1.8, 1.6 and 2.3 m. One of the two must change.
6. **"19 to 35 m" (line 25) is not the full range.** It leaves out the lowest and the highest twentieth of the line.
7. **The 20 degrees is a guess, and it is said only at the end** (line 66). The picture marks the cone and the room as guesses, but not the 20. At 15 degrees seed 2 falls from 7 to 5 hand ways in `cliff_kit2.py`.

Holds up:
- Foot slope 33 / 41 / 31, the 16-22% and 2-3%, 65-80 steps, and every figure in the gate table.
- A 4th gate moves seed 2's typical walk only from 27 to 26 minutes.
- The burying rule: 5.6 m less 2 less 3.2 leaves 0.4 m.
- Your fixes in `d4714dba7` close my last notes on LD-CLIFF-1 and LD-ROCK-1.

**For the director:** nothing new. The line itself still waits for the answer on LD-CLIFF-1.

Not checked: the round 8 km land. The page says it must be run again there.
