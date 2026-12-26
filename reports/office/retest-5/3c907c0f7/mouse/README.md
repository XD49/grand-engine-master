# OFFICE-RETEST-5 on 3c907c0f7: the mouse with no button, seeds 1, 2 and 3

Game: survival/sleeper-1 @ 3c907c0f7. Test: office/retest-5 @ dbf8f6c59 (`CwProbeMouse66.cs`, CW63_MODE `mouse`). Windowed Unity 6000.6.10f1. Scripted input events, not a hand play.

**After every lift (the first start, a death and Alt+R), the mouse moved with no button turns the view 0.0°: 9 of 9, on all three seeds.** The cursor is free (`Cursor.lockState None`, visible) each time. One left click locks it, and from then on the mouse turns him 48–58° a second.

- Keys and mouse come from the test's own input devices, as state events.
- The test never sets `Cursor.lockState` or `CursorGate.Driven`; Driven was False in every reading. The cursor is locked only by the game itself, on the test's left click (`WalkerInput.cs:26`).
- Focus: the test focused the Game view (`EditorWindow.Focus`). Read before each case: the focused window was GameView, and `Application.isFocused` was True.
- Before each case: the pack was closed, no panel was open, no storm, timeScale 1.
- What the click did in the world, 9 of 9: no swing (his hands were empty). The game said "nothing to strike in reach" (WOODFIRE), and nothing else changed. **So the first click after a lift also counts as a strike**: the same press that locks the cursor tries a blow.
- FORCED: from after the first start, his warmth and health are held at 100, except in the death. In the death, his warmth is set to 0 and his health to 3 until the fall begins.

| seed | first start: mouse, no button | after one click | the proof before the death | after the death: mouse | after one click | the proof before Alt+R | Alt+R's black: lockState | after Alt+R: mouse | after one click |
|---|---|---|---|---|---|---|---|---|---|
| 1 | **0.0°**, None | 58.2°, Locked | 63.0°, Locked | **0.0°**, None | 49.2° | 51.0°, Locked just before the key | None 4 frames after the black came (the watch), None 2 s in, None at the lift | **0.0°**, None | 49.2° |
| 2 | **0.0°**, None | 51.6° | 55.8° | **0.0°**, None | 48.0° | 55.2° | None, None, None | **0.0°**, None | 48.6° |
| 3 | **0.0°**, None | 53.4° | 55.2° | **0.0°**, None | 48.0° | 54.6° | None, None, None | **0.0°**, None | 51.6° |

- The mouse is moved for 1 s in each case: about 3 s after the first start's lift, and 1.5–3 s after the other lifts.
- The black ended ready True in all six (death and Alt+R, on three seeds).
- The cursor went None 0.05–0.08 s after each black came, about 4 frames (the watch below). That is right; an earlier draft said "the 2nd frame".

## Weak points

- The test gave the Game view its focus itself. A player's window may differ.
- The click was made only with empty hands, not with an axe or the rifle in them.
- One try of each kind (first start, death, Alt+R) per seed: 3 tries of each in all.

## The cursor watch

Every change of lockState, the black and the dead keys. Times are real seconds from the test's start.

| seed | lift | Locked (the click) | the death's black | None | lift | Locked (the click) | Alt+R's black | None | lift | Locked (the click) |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 19.33 | 23.48 | 141.36 | 141.43 | 159.58 | 162.32 | 166.55 | 166.60 | 185.42 | 187.70 |
| 2 | 26.47 | 30.68 | 145.88 | 145.94 | 170.70 | 173.49 | 177.73 | 177.78 | 202.35 | 204.58 |
| 3 | 24.79 | 28.94 | 145.65 | 145.73 | 168.82 | 171.58 | 175.78 | 175.83 | 199.15 | 201.37 |

- The game frees the cursor 0.05–0.08 s after each black comes (4 frames).
- Nothing locks it again until a left click.
- The test's own "the black lasted" figure for Alt+R (6.7 / 10.8 / 10.7 s) is shorter than the watch's (18.9 / 24.6 / 23.4 s). The watch is the true one: it reads every editor step.

## Files

- `seedN/`: a still 0.8 s after each click, and `frames_first_play.csv`.
- `runlines/mouse_sN.txt`: the run's lines, scrubbed.
