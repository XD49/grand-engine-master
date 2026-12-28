# Check: ART-BEAT-PLACEHOLDERS-1, 20 test markers

**PASS WITH NOTES.** The claim holds: at 80 m in the day fog no two markers are close in both colour and outline. Coder 5 can use the files.

Checked at `ee099ac20`: the page, the picture, the scripts and all 20 model files. I drew the 81 stills again in Blender and compared all 190 pairs. I did not run Unity.

1. **The page does not say what "close" means.** It gives the outlines only for the pairs with the closest colours, 38% at most. The nearest pairs in both are the cone and the steps (colour 14, outline 71%), and the arch and the ball (12 and 64%). A colour difference of 2 to 3 is just visible, so they do differ. In both pairs one is also three to five times as tall.
2. **The claim is for 80 m only.** At 120 m all colours move closer. The mushroom and the ring are then at 8 and 55%, the reel and the steps at 8 and 56%. The small markers are 4 to 14 pixels tall there. The page gives no distance beyond which it stops holding.
3. **The four glowing ones were tested without their glow.** The note is only in the script, not on the page. I drew them with the glow on, at strength 1: the claim still holds, and they stand out more from the fog.
4. **The turns between 0 and 90 degrees are covered in steps of 30.** That is enough for these shapes, but "any turn is fine" was not tested beyond it.

**Holds up:**
- All 20 files: one mesh, one material with the right name, closed, foot at 0. Sizes, triangles and colours agree with the table and with `kinds.json`.
- The fog in the stills has the game's own numbers: half gone at 90 m, 90% at 135 m, 98% from 180 m. The view angle is the game's 70 degrees.
- 14 to 21 pixels for the small ones, 6 for the slab.
- Each kind has its own shape and colour, as the director asked on 24 December.
- The picture says that it is Blender.

**Not proved:** the colours in Unity, night, slopes, and whether he notices repeats on foot. The page says the first three.
