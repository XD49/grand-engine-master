# Check: ART-NOSE-2, the nose wall torn back so he can walk in (Art)

**PASS WITH NOTES.** Art's walk test repeats exactly and holds under my own harder walks, but it stops short of his place, and the new wall can change where the game puts his place and his fire.

Checked at `3c2c12ef0` (`main`), 25 Dec, park read to add 240: the page, all scripts, both pictures, the office's log and page on `office/walks-2`. I ran `check_walk.py` again and added walks of my own with the same body. I ran no Unity.

1. **The game picks his place and his fire from this wall, and the page does not say so.** `PickHullSpot` (`CrashWatchRig.cs:868` on `4596b995b`) reads the free, roofed and sheltered floor of `HULL_Nose` on every seed. The page lists only the look and the wind as open. After the swap, his place, the fire and the pile must be compared on each tested seed.
2. **The test ends about 3.6 m short of his place.** The last point is (-22.6, -154.3). His hull place on seed 1 is (-23.3, -157.8). So "from the pile into the hull" is shown, "to his place" is not. The page should say it.
3. **A rerun by Coder 3 may show nothing.** On `4596b995b`, Coder 3's cw44 walks on seed 1 were held 0 times with the old models. The office's cw43 walks stopped 12 of 14 on `db08a6aed`. The proof is the office's cw43, same way, with the old and the new models.
4. **Steep ground still stops him, and the page is a little too kind.** I ran 10 walks on each of 16 slopes. At 27 degrees one direction stops 10 of 10, one 4 and one 1. At 13.3 degrees two directions also stop 2 and 1. The page names only the 27 degree ones. In all v05 stops 18 of 160, v03 stops 106.
5. **Seed 2 is not answered.** It stands on 27 degree ground, and the page does not know which way its nose leans. So seed 2 may be the 10 of 10 case.
6. **Two results have no file.** The 18 slopes and the slope limit of 89 come from runs that are not in the commit. The first agrees with my own run. The second I did not test. Nobody has checked what 89 would let him climb.
7. **The nose lies 2 to 3 cm lower after the change.** The fitting rule reads the hull's shape, so the new shape settles differently. This is in Art's copy of the rule. It is small, but bunk, rack and console move with it.

Holds up:
- My run gives the same `check.json`, value for value: 8, 53 and 26 walks stop with the old models, 11, 55 and 38 with v04, and 0, 0 and 0 with v05.
- With v05, 0 walks stop also at 2.6 m/s (14), at 60 frames a second (14), and in 40 walks aimed close to the wall end. With the old models those 40 all stop.
- No v05 walk "slid" either, a result the script finds but the page does not count.
- The body uses the game's numbers: radius 0.35 m, skin 0.04 m, step 0.3 m, slope limit 55 degrees.
- The old models in the test are byte for byte the ones in the game.
- Only `HULL_Nose` and the one wedge differ. The free way is 1.83 m, over the 1.2 m ordered.
- **The wind, which Art left open:** I ran the game's shelter rule on the steel alone, over 24 wind directions on seed 1. At his place shelter does not fall (0.87 before, 0.88 after). In the opening it falls (0.73 to 0.69 on average, 0.77 to 0.58 in the worst wind). This holds only if his place stays where it is, see point 1.

Not proved: anything in Unity (the page says so); the second place at (-25.8, -156.5), where nothing was changed; seeds other than 1.

For the Lead:
- The torn wall end and the smaller drift change two looks the director approved. Does he see `2_the_wall_end.jpg` before it goes in?
- Is the swap held until the office has walked cw43 with it on seeds 1 and 2?
