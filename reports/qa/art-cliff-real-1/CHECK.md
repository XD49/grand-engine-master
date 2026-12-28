# Check: ART-CLIFF-REAL-1, a cliff that breaks like rock

**PASS WITH NOTES.** The numbers repeat and the photo credits are right. The climbing is not proved, and the page leaves out that the last cliff passed the same kind of test and then mostly failed in the game.

Checked at `1b44a8e4b`: the page, both pictures, the scripts and the five FBX files. I ran `climb.py` again and counted the triangles in the files. I ran no Unity.

1. **"41 of 51 ledges with bare hands" is a guess from a test that was wrong last time.** ART-CLIFF-1c used the same rules and said that both ways reach the top. In the game's climbing playground, Coder 6's bot reached the notch in 1 of 22 tries on way A and 4 of 20 on way B (CLIFF-PG-1, `fe9a8e6b8`). Part of that was the walk code: it reads the height of the land, not of what he stands on. The page says that the game's code was not used. It does not say what happened last time.
2. **The test never looks at how steep a face is, and the game does.** The game climbs a ledge only on a face of 75 degrees or more (`MixSettings.cs`, `wallFromDeg`). Bare hands climb slopes up to 60. Between the two he is refused. On the way to the find, I measured faces inside that gap on four of the eight steps, on part of the face each time. The last and largest step also has one spot that leans out to 135 degrees.
3. **The find's ledge is shallow.** It is 1.6 m wide and 0.2 to 1.0 m deep, 0.5 m on average. The game wants 0.4 m of flat top behind the edge. The page gives only 0.8 square metres.
4. **The triangle table compares two different sizes.** The old wall is about three times as large. For each square metre of front (width x height) it is 26 triangles for the old wall and 20 for the new crag. So the saving is about a quarter, not three quarters.
5. **The second cliff also uses enlarged lumps.** `render_crag.py` makes one lump 1.1 times and another 1.15 times as large, and sinks one by 3.2 m. The page names only the turning.
6. **The old and new front pictures are taken from different distances:** 46 m and 27 m. The labels give the sizes, but not this.

**Holds up:**

- 51 ledges, 41 by hand, eight steps up to the find, the largest 2.3 m. The result file is the same as mine.
- With 2.2 m of reach instead of 2.9 m, the test still gives 38 ledges and the top.
- Height 14.4 m with snow, 14.25 m bare rock. Width 29 m.
- 5,559 + 2,999 = 8,558 triangles. The old wall has 35,046 in 53 pieces. The lumps have 1,149 to 4,300.
- All nine photographs: name and licence match Wikimedia Commons.
- The rock picture is not in the exported files, as the page says: they have no texture layout and no material.
- Against the decision "still too rigid, it looks like a straight plain": the plan is not a straight line and the top is not level. Whether it looks right is the director's call.
- No rule on the page makes the land serve a hand-made plan.

**For the Lead:**

- The page calls the crag easy. Cold is the main gate now, not the cliff (24 Dec), so this breaks no decision.
- The 14 m and "one 30 m cliff" in your park note (add 80) fit only if 30 m is the width. I did not see the order itself.

**Not proved:** any climb in the game, the look in Unity, what the rock costs as a collision shape, and the look of many cliffs from a few lumps.
