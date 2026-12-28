# Check: SND-WATCH-1, what the Watcher sounds like

**PASS.** Versions 2 and 3 (`f03fcd805`, `ac5268c20`). All nine notes are answered. Nothing blocks the wiring once a family is picked.

Checked: all 33 files by meter, the page's table, and the wiring rows against `GazeRig.cs` at `58383656a`. I cannot listen.

- **The loops are clean.** Held loops are exactly 8.000 s, search loops 12.000 s. The largest gap at the join is 0.031.
- **The table is right** for length, peak, loudness and share of low sound.
- **The new "found behind cover" clips** exist in all three families, 3.6 s each. They are not in the demos, and the page says so.
- **The waiting and limit times are proposals,** not heard or tried. Sound told me so, but the page does not say it at the wiring table. Add that line.

For the director: which family, A, B or C. He has not heard them.

---

## Earlier check

**PASS WITH NOTES.** The three demos can go to the director. The loops must be cut again before a Coder wires them: most of them jump once in every round.

Checked: the page at `079280663`, all 30 files by meter, the gaze code at `58383656a`, SYS-WATCH-1, and the nine source pages. I cannot listen, so nothing here is about how it sounds.

1. **The loops have a stray end piece, and most jump where it starts** (`loop_clicks.png`, left side).
   - Every held loop runs 12 ms past 8.000 s. Every search loop runs 18 ms past 12.000 s.
   - The worst jumps are `watch_hold_c_4` (0.62 of full scale), `b_4` (0.61), `c_2` (0.39) and `a_2` (0.31). The steps next to them are about 0.01.
   - Such a jump is normally heard as a click. It would come every 8 s, in the picked family A too.
   - Cut at exactly 8.000 s and 12.000 s, the ends meet: the gap is 0.03 or less in all 15.
   - The demos do not show this jump, so listening to them will not find it. The page does not mention it.
2. **Found behind cover has no sound of its own.** The gaze then goes straight to searching and never calls `OnLocked`. The wiring table has no row for `OnFound`. He would only hear the search loop fade in.
3. **Stepping back into the small light has no rule.**
   - The code then locks again at once, with the light already small. The page's 0.8 s wait would come late.
   - At the edge of the light, lock and loss can follow each other fast. The page sets no shortest time between them.
4. **A flash can play "lost me" when it never had him.** `OnBlinded` also comes while the gaze turns, holds or searches. The page plays `watch_lose` every time.
5. **The laptop speaker warning is too narrow.** It covers the held tone only. These also have most of their sound below 200 Hz:
   - Search: A 62%, B 92%, C 67%.
   - Free: A 63%, B 80%, C 89%.
   - Lost me: B 73%, C 82%.
6. **The page disagrees with itself on when he is found.** It says the cut at the end of the scout's call "is the moment he is found". It also says the gaze then turns for up to 5 s and settles for 5 s. In the code he is found after that.
7. **Family A is not only a stair rail.** Its release, `watch_free_01`, is made with the temple bell. The demo table does not say so.
8. **The held tone is not low in A and B.** SYS-WATCH-1 asks for "a held low tone". The strongest note runs from 283 to 477 Hz in A, 216 to 374 in B and 114 to 192 in C. This is Systems' wording, not the director's decision.
9. **No measurement is saved.** The page says "by meter and spectrogram", with no table or picture.

Holds up: all nine source pages say Creative Commons 0. The steps are three semitones. A is the only family with much sound above 1000 Hz at 75 and up. The wind claim fits the volume the game gives the blizzard. The notes on `Sfx` are right (random pick, 45 m, 6% pitch).

Matches the decisions: sound tells him he is caught, and the light stays white. The page says openly that it replaces its own older advice to keep the Watcher silent.
