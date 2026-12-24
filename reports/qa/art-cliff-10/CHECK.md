# Check: ART-CLIFF-10, a second look for the 15 degree walls

**PASS WITH NOTES.** Every test repeats. The notes are small.

Checked at `e43477705`: the page, the sheet, and my own runs of `check15.py`, `ends15.py` and `render15.py`. I ran no Unity.

1. **The last line on the 210 m swap is out of date.** The Lead has said yes to it, as the working number until Coder 6 tests it in the game.
2. **Rebuilds are not repeatable, now on two pages.** Here two solid shapes come out up to 0.36 m different. ART-CLIFF-9 says `game.py` gives slightly different snow solids each run. Nobody has looked for the cause. Until then a rebuild must not replace the files in the repo.
3. **One view stands exactly on the limit** (3.0 of 3). The page says so.

Holds up:
- All 24 near walls and their caps meet at 0.000 m, drawn and solid. The solids are closed. No rock shows through the snow caps.
- No way up with bare hands, alone or in any pair with the first look.
- Far walls 0.000 m. Far caps 0.005 m (`OutB`) and 0.040 m (`InB`), as written.
- The change at 210 m, foot 0 to 40 m up: at most 3.0 away from him and 2.8 towards him.

Not proved: mixed bends beside the 45 degree corner, the game itself, and the open back seen from 20 degrees (the page says so). I did not count the triangles in the table.
