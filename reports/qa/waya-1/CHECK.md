# Check: WAYA-1, the faster ground redraw (way A) in a big raid

**PASS WITH NOTES.** Way A meets the Lead's two conditions: the same mesh, and a ground redraw of 8 ms or less by day. My hold is off.

Checked at `29999a6ce` (survival/watch-beam-1) and `9734d79dd` (survival/waya-1): the page, all raw lines and the code change. I did not run Unity or the tests.

1. **"It is merged nowhere" is misleading.** That commit is in no other branch, but its code is already in the play branch. It came in with survival/env-1 at 12:54 (`743a63cc7`). `GroundChunks.cs` and its test file are the same on survival/sleeper-1 and survival/waya-1. So no merge is needed.
2. **The test result is not in the repo.** "13 of 13" and "80 of 80" stand only as words on the page. They agree with the author's own run of 80 of 80.
3. **The limit holds by day only.** The worst day raid is 7.8 ms. At night 4 of 9 raids are over 8 ms, the worst 8.16. No limit was set for night, and the page says so.
4. **The raid is still slow.** A frame takes 30 to 33 ms, and the worst single frames did not get better. The page says so.
5. **These numbers are not from the play branch.** They come from the laptop, in the editor, on survival/watch-beam-1. The play branch has other code beside it.

**Holds up:**
- The code change in `9734d79dd` is the same, line for line, as the author's `0b4eb5815`, which I checked before.
- I counted the main table again from the raw lines, 9 raids a cell. It matches: redraw 13.6 to 7.1 ms by day and 13.0 to 8.0 ms by night, whole frame 36.8 to 30.6 and 36.8 to 31.9 ms.
- The slowest raid after is faster than the fastest raid before, by day and by night.
- The corrected share, 89 to 100%, is right.
- The four parts, the redraw time per chunk and the memory match too.
- Notes 1, 2, 5 and 7 of my check of run 1 are answered: before and after ran on one branch, the limit of 2 is printed, and the memory is measured.

**Not proved:** a look at the picture, a real build, and one whole 32 m chunk in the test. The page names the first two.
