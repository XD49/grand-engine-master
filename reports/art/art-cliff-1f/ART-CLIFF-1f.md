# ART-CLIFF-1f: the double notch, real pieces

The two hand ways now end in a notch about 4 m deep, twice as deep as before. The far pieces match. The bare-hand climb still works in both ways, and nowhere else.

**Changed on approved pieces:** `Cliff_Hand_A3` and `B3` have a new shape. The way ends at about 20 m, not 22 m. `Hand_A1`, `A2`, `B1` and `B2` keep their shape but use new pictures, so all six must be swapped together. The cones did not change.

![sheet](ART-CLIFF-1f_sheet.png)

## Cons first

1. **Close to the wall the notch does not help.** From 7 m out, looking along the wall, the rock in front hides it.
2. **It reads at 40 and 60 m along the wall if he walks about 25 m out.** At 80 m almost nothing is left. That is my eye on stills, not a test with a player.
3. **The Level Designer must shape a bigger dip.** Without it the hill fills the gap and the sign is gone.
4. **Closed by ART-CLIFF-8:** seen from behind, a thin strip of bare rock showed between the snow and the notch's sides.
5. **The two snow caps cost more.** 486 and 504 triangles, up from 360. A longer edge than our 1.95 m limit made me split them.
6. **It is not a night sign.** Only a light can do that. That goes with the mast.
7. **Nothing was tried in the game.** The fog is the game's rule rebuilt in Blender. The climb is my own test program.

## Climb tests

Run on the solid shapes read back from the game files, with the snow cap on.

| | Reach 3.2 m | Reach 2.9 m |
|---|---|---|
| Way A, three walls around it | top reached, largest step 3.2 m | top reached, largest step 2.9 m |
| Way B, three walls around it | top reached, largest step 3.2 m | top reached, largest step 3.0 m |
| Floors reached outside the hand column | 0 | 0 |
| Two control walls with no hand way | top not reached | top not reached |

One step of way B prints as 3.0 at a reach of 2.9. The ledge's edge must be within 2.9 m, but the spot where he stands may be up to 0.3 m higher, and the step is printed to that spot. Way A's largest step uses the whole reach in both runs, because the test takes the longest step it can.

The test counts the top as reached above 19.4 m. That is now the limit inside `v05_way/check5.py`; before, it had to be set by hand with `TOP=19.4`.

## Other checks

- All 44 near files read back with no fault. Sides meet at 0.000 m.
- Rock through the snow: 0% on both, since ART-CLIFF-8.
- The near to far swap is now 210 m, not 120 m. See ART-CLIFF-5.
- 40 far files. A far hand way with its cap is about 280 triangles.
- 64 pixels a metre on all six pieces.

## Placing rules for the Level Designer

They replace rules 16 to 18 in ART-CLIFF-4.

1. Behind the notch the ground dips about 4 m. The notch floor is at 20 m where the top is at 24 m.
2. The dip is about 4.8 m wide at the bottom and about 7 m at the top.
3. Its middle is 0.2 m left of the piece's middle, seen from the front. It is the same for A and B.
4. The dip keeps its full depth for about 5 m behind the edge. Then it may rise. It may be back at full height about 19 m behind the edge.
5. **Nothing dark in the gap.** No rock, tree or wreck may stand behind the notch where he would see it through the gap from below. The gap must show sky or snow.
6. The mast stands beside the notch, never in it.
7. Do not mix old and new hand pieces in one way.

## Files

- Near: `ArtSource/Props/CliffKit/v08_game/fbx/`, the six `Cliff_Hand_` files and the two `Cliff_Snow_Cap_Hand_` files.
- Pictures: `v08_game/tex/CliffNotch_A_2048.png` and `CliffNotch_B_2048.png`. They replace `CliffRest_A` and `CliffRest_B`.
- Far: `v10_far/fbx/`, the eight matching `_Far` files, and a new `CliffFar_1024x512.png`.
- Full size stills: `foot40_wayA_before_now.png`, `foot40_wayB_before_now.png`.
- Scripts: `v13_notch/way13.py`, `foot13.py`, `sheet13.py`. The old pieces stay in `v09_rest/`.  The old shape test `v12_sign/sign.py` only runs with the kit of commit 04e8c1d3f.
