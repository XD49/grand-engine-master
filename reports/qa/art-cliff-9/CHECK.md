# Check: ART-CLIFF-9, the solid shapes of the 45 degree corner

**PASS.** The six files are right, and nothing else in `v08_game/fbx` changed.

Checked at `8f47598c0`. I took the old folder out of the commit before it and compared all 44 files with Art's `corner9.py`. I also ran `check8.py` and `check14.py`. I ran no Unity.

- Only the six solid shapes changed: `In_Row1` to `3` and `Out_Row1` to `3`. Drawn rock, picture maps, materials and every other piece are the same.
- The sides now meet at 0.000 m. Before, In was up to 0.187 m off and Out 0.015 m.
- The shapes are closed. The triangles are unchanged (In 646, Out 658).
- The drawn rock is at most 0.14 m from its solid shape, on `In_Row1`. The page says so.
- The 15 degree pieces still pass, with no holds.
- The four notes on ART-CLIFF-7 are worked in correctly.

One note: **`check8.py` can destroy itself.**
- Its last line saves a blend file to the last word of the command. Without an output name, that is the script itself.
- It happened to me. I put the file back from Blender's own backup, and it matches the committed one. Nothing else was touched.
- The page names the script as the check and does not warn.

Not proved, and the page says so: the game itself, and why a rebuild gives slightly different snow solids each time.
