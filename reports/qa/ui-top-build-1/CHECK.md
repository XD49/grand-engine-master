# Check: UI-TOP-BUILD-1, the build sheet for the top of the screen

**PASS.** Second version (`274b2abfa`). All three notes are answered. Coder 6 can build from it.

Checked: the changed text against the script, `1_measures.png` and the Watcher's light code. I ran `ui_top_build.py check` again, and the numbers are the same.

- **The HUD no longer darkens the world.** The sheet names the code that already does it, with the right rules: 0.55 by day, the light pool stays bright, not under a roof, not at night.
- **The rail** now ends 6 px past the last sign, as in the script and the picture.
- **In shelter** all the wind blocks turn grey, as in the sprites.

Still not proved, and the page says so: nothing was tried in Unity, and the halo has not run as a shader. Wind steps and timings are first numbers.

For the director: shade or steel gutter is still open.
