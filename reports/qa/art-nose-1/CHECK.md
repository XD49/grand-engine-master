# Check: ART-NOSE-1, the gap between the nose and its snow wedge (Art)

**PASS WITH NOTES.** On the slopes of seeds 1 and 13 the gap is open and wider than 1.2 m, in Blender. On 27 degree ground it is not, and the page does not ask for a walk there.

Checked at `c069f4313` (`main`), 25 Dec, park read to add 240: the page, the scripts, both pictures. I ran `check.py` again and compared the old and new files part by part. I ran no Unity. I know the Lead's order only as Art quotes it.

1. **On 27 degree ground the change can make a new narrow gap.** The order is wider than 1.2 m, or closed. In two of the eight directions the snow now stops 0.68 and 0.77 m from the leaning wall, where it touched the wall before (`check.json`, "27 deg to 0" and "to 315"). His body is 0.78 m wide, so that is the same size as the fault. In a third direction it is 0 m, as before. The page gives these numbers, but not that two of them were closed before. A strip of 1.58 m or more stays walkable, so his way in is not shut.
2. **Seed 2 is missing from the walks asked for.** The page says seed 2 stands on 27 degree ground. It asks Coder 3 for cw44 on seeds 1 and 13 only.
3. **The mend itself is not proved, and the page says so.** In Art's test the old snow does not touch him at the seed 1 spot. So the test shows the shape is open, not that the hold is gone. Coder 3's 13 walks on the old shape also held him 0 times (`gaps_cw44_seed1.txt`, `4596b995b`). A new run with 0 holds will therefore not show a difference by itself. The room at his feet at (-23.2, -151.6), before and after, would.
4. **The bare steel edge is higher on steep ground.** The page gives up to 5 cm on seed 1. `check.json` gives 1.11 and 1.09 m over the snow in two directions at 27 degrees, in the right half of the opening. The hull did not move, but the snow sill that lay there is gone. The page should say it.
5. **The 1.40 m has no line in `check.json`.** `check.py` prints 1.61 m for level ground, because it counts snow only from 5 cm up. My own reading that way is 1.59 m. A thin edge that ends at 1.40 m fits that, but the page should say how it was measured.
6. **Small:** the first comment in `build.py` says 1.3 m, the page says 1.40 m.

Holds up:
- My run of `check.py` gives exactly the same `check.json`, all 18 slopes.
- Only the wedge changed: 1 of 138 parts in the drawn file, 1 of 23 in the solid file. Triangles 258 to 196 and 248 to 184. No rock risk on the new wedge.
- The old files Art started from are byte for byte the ones in the game on `survival/sleeper-1`, so the swap is safe to compare.
- On level ground and all eight 13.3 degree directions the gap is 1.30 m or more.
- The hull's shelter from the wind does not change by this. The wind rays meet the hull steel and the ground, not the snow banks (`CrashWatchRig.cs:379`, `SnowRig.cs:312-314`).
- The top view shows the colliders as ordered. Both pictures say what they are.

Not proved (the page says so): anything in Unity.

For the Lead:
- The wedge is a look the director approved, and Art changed it. "Only he changes what he approved": does he see `2_the_opening.jpg` first?
- If seed 2 shows the 0.7 m gap, is it closed there or left?
