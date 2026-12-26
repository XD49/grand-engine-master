# The slope hangs on seed 2, before HANG-PORT-1

- Game build: **3c907c0f7**.
- Test: Hang78, at office/retest-5 d0ae5fed9.
- Input: the GateInput keyboard and mouse in the editor window. Held keys are resent every update; seconds are game seconds.
- Bare hands (no rifle).

**FORCED:**
- Health and warmth held at 100.
- The clock set to midday.
- Each walk is placed back along its heading: 3, 4 or 5 m back, and from 0 to 1.5 m to the side in turn. Coder 6's walk starts are not pushed.
- The view is held on the heading by the mouse while W is held.

A hang is counted when Move.y is 1 (W reaches the walker) and he moves under 0.05 m in 3 s. Each fresh hang gets one way off, in the Lead's order: S, then left Ctrl, then Space with W, then W let go. After the way, W is held 3 s.

## Result: 6 hangs in 20 walks (A 4 in 10, B 2 in 10); only left Ctrl freed him, once in 2

The run's own FREE/NOT FREE column measured from the place, not from the hang. It is wrong for walk A1 and walk B2, so the verdicts below are read again from the logged positions. The test now measures from the hang point; this applies to the next run.

| Walk | The hang (from the place; the climber's note) | Way off | Moved by the key | After W 3 s | On his feet | Verdict |
|---|---|---|---|---|---|---|
| A1 | (-4.62, -140.19), 1.79 m short; on the wall, 'no hold that way' | S 5 s | 2.57 m back down | (-4.76, -141.03): W took him back up onto the face, 0.85 m below the hang | NO (on the wall) | **NOT FREE**: S backs him off, W puts him on the wall again |
| A2 | (-4.24, -139.83), 1.46 m short; sliding, 'no hold that way' | left Ctrl | 1.58 m | (-5.13, -134.05): 5.8 m past the hang, 4.4 m past the place | yes | **FREE** |
| A3 | (-4.88, -138.77), 0.53 m from the place; 'no hold that way' | Space with W | 0.33 m | the same spot (0.02 m) | NO | **NOT FREE** |
| A8 | (-3.94, -142.13), 3.77 m short; 'no hold that way' | W let go 2 s | 0.00 m | the same spot | NO | **NOT FREE** |
| B2 | (-6.47, -129.14), 3.3 m before the place; climber face 46.6°, **'packed snow'** | S 5 s | 1.48 m back | (-6.48, -129.14): back into the same hang | NO | **NOT FREE** |
| B3 | the same spot, 'packed snow' | left Ctrl | 1.80 m | (-6.13, -132.65): 3.5 m on, but now on the wall at the place itself, 0.28 m from it, 'on the wall: 46 deg' | NO | **NOT FREE**: on to Coder 6's place B, held on the wall there |

The other 14 walks:
- 12 walked through to 3 m past the place.
- 2 neither hung by the rule nor got through in 20 s: A9 ended 2.07 m from the place, and B4 ended 3.87 m short. Their frame files show where they ended.

S was tried twice and left Ctrl twice. Too few hangs came for the third S and left Ctrl tries. Space and W let go were tried once each.

At B the hang came 3.3 m before Coder 6's place, with the same 'packed snow' note. The only left Ctrl at B carried him on to Coder 6's spot and left him held on the wall there.

All hangs happened with grounded True and MoveAct None, and with the climber On (face 40° to 48°). His body's 'hands' flag was False. The walker's own moveNote never names the cause; only the climber's note does: 'packed snow' at B, 'no hold that way' at A.

## Files

- `hang.txt`: every walk, the state at each hang and after each way, and the game's own lines.
- `{A,B}_walkN_frames.csv`, one row per frame. Columns: Move, focus, keys, keys dead, grounded, slope, fall, refused, scramble, sliding, hands, kind, MoveAct, the climber's mode, face, note and last exit, moveNote, ledgeNote, the last game line, y, the distance from the place, yaw, the ground's top, and health.
- `{A,B}_walkN_hang.png`: one still per hang from his own camera.
