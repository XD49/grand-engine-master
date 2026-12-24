# Check: ART-PILOT-1, the dead pilot and his flight suit

**PASS WITH NOTES.** The models and numbers are as stated. Three things in the pictures do not match the page, and the page does not name the texture density.

Checked at `c07460627`: the page, all five pictures, the scripts, and all eight FBX files opened in Blender. I ran no Unity.

1. **The close pictures are in clear air, and nothing says so.** `render_pilot.py` draws `look_sit.jpg` and `look_seat.jpg` with `air("clear")`. The game's day fog is only in `fog_20m.jpg`. The captions say "Blender, not the game", which does not cover it.
2. **"Pale long underwear and socks" is not what the pictures show.** After the suit is taken he is still dark grey-brown in both looks. The middle brightness of the texture is 71 (A) and 77 (B) out of 255, against 48 and 56 with the suit. The socks look like dark shoes.
3. **"Feet in the snow" is not true for B.** In `look_seat.jpg` both boots stand on top of the snow, and the edge of the sole shows.
4. **The texture density is not on the page.** `stats.json` gives 34 pixels per metre for the seat, 58 for B without the suit, 65 for the boots and 67 for A without the suit. The decision is 64 for large areas and 128 for small props. It leaves characters open, so only the seat is clearly under it.
5. **B is two models, and their sum is not given.** Pilot and seat together are 1424 triangles. A is 1219.
6. **There are now two dead pilots.** `SYS-WRECK-1.md` line 74 puts a pilot in the nose at the crash site, with a tin and a cloth. This one lies above the cliff. No page says who the second one is.

Holds up:
- Triangles and sizes in the FBX files match the table for all seven models.
- The skinned suit has at most 4 bones per point, and no point is without a bone.
- The suit replaces coat and clothes in one step, as in `SYS-WRECK-2.md` line 70.
- The place at the mast fits `LD-ABOVE-1`: the suit lies at the top of the marked way.
- The too bright mast lamp is written on the picture.
- The page itself names the missing pack and gun test, the clips seen only in single moments, and the triangles over the limit.

For the Lead: the suit (+9) and the mast are still open with the director, so this card depends on both answers. Note 6 needs one word from Systems.
