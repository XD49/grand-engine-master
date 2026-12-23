# Check: UI-TOP-BUILD-1, the build sheet for the top of the screen

**PASS WITH NOTES.** Fix notes 1 and 2 on the sheet before Coder 6 builds from it.

Checked: the page, its three pictures and all 32 sprite sizes at `3f9b7bad5`. I ran `ui_top_build.py check` again. I compared the page with the decisions, SYS-STATE-1, SYS-WATCH-1, the HUD code (Coder 6) and the Watcher's light code (`survival/watch-beam-1`).

1. **The darker world would be done twice.** Section 3 tells the HUD to darken the picture to 0.60 by day and 0.72 at night. The Watcher's light already does this (`WatchBeamRig.Dim`). By day it goes to 0.55. At night it does not darken at all. It leaves the light pool bright, and it does not darken under a roof. Built as written, the day would go to about 0.33, the pool would go dark too, and the night would darken as well. The sheet does not mention that code. Its fade times differ too: 0.8 s in and 2.5 s out, against 0.4 s here.
2. **The rail length is wrong in the text.** The page says the rail ends 3 px past the last sign. The script and `1_measures.png` end it 6 px past: the last sign starts at 654 and the rail at 648. A coder who follows the text misses the picture by 3 px on each side.
3. **"Wind blocks in shelter" needs one line more.** The sheet uses the open wind for the blocks and the sheltered sign for the grey tooth. In the pictures the other blocks turn grey too, not only the tooth.

Holds up:
- All four picks of 24 Dec are built in: layout C, 8 px, times as a line, the order of the signs.
- The page's halo formula is the same as the script's. The largest difference for ring and halo is 1.69 of 255, as claimed.
- All sprite sizes match the table. The on and off rules point to the right section of SYS-STATE-1. 10 s blind matches SYS-WATCH-1.
- `FeltC`, `OpenWindMs`, the wind values and the HUD part names exist in the code. The font is on Coder 6's branch.
- Faults come first. What is not decided is named: the shade, the list of eight signs, the darker amounts, the timings.
- UI-TOP-3 and UI-TOP-4 now say what the director decided. That fixes note 1 of my UI-TOP-4 check.

Not proved yet, and the page says so: nothing was tried in Unity, and the halo has not run as a shader.

For the director: nothing new. Shade or steel gutter is still open.
