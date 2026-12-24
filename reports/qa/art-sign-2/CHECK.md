# Check: ART-SIGN-2, new wing and camp, far versions of three finds

**PASS WITH NOTES.** The triangle counts, the pixel counts and the switch distances all repeat.

Checked at `483f1ab41`: the page, the sheet, the fbx files, and Art's own test run again in Blender. I ran no Unity.

1. **The wing and the camp need the director's look again.** The first shapes were approved with card art-sign-1. The page says the Lead asked for the new ones. His note on that card, "make the fabric tear a bit more realistic", is not in this delivery. It is ordered as ART-SIGN-3.
2. **The snow heap behind the camp is not solid, and the page does not say so.** It is up to 1.49 m high in this version, and no `COL_` part covers it. In the game he would walk into it.
3. **"Up to about half its height" (line 6) is too low.** Over most of the width the snow covers 55 to 76% of the standing cloth. Only at the low end is it 39%.
4. **"One end about 2 m up" (line 5) is too low.** The highest point is 2.63 m above flat ground.
5. **The page says there is no count at 120 m, so I made one.** The wing changes 82 to 278 pixels and the camp 57 to 274, depending on the side. In ART-SIGN-1 the camp had 294 from the front and 106 from the side. So from its worst side the new camp is fainter at 120 m.
6. **The camp is tested only on a 5 degree slope.** Level Design's rule lets it stand on up to 12.

**Holds up:**
- Triangles of all near and far files.
- Counts at 40 and 80 m.
- Switch at 60, 100 and 120 m: the worst patch is 2.6, 1.7 and 2.6 grey steps, under the limit of 3 from all 16 directions. One distance nearer, the wing and the camp both fail at 3.8.
- The camp's cloth is solid: from all 28 spots I tried behind it, a ray against the wind hits cloth or snow within 1.3 m. That was a note on ART-SIGN-1.
- `PLACE_` points are in the near files. The campfire now has fog in the test pictures.

**For the Lead:**
- Nobody owns the rule that turns the camp to the wind (con 7).
- Still open from ART-SIGN-1: whether these signs hold something. LD-ABOVE-1 says "little or nothing".

**Not proved:** how much wind the cloth stops in the game, and a hill behind the finds. The page says both.
