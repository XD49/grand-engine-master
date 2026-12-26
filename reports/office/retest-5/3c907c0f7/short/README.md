# OFFICE-RETEST-5 on 3c907c0f7: the short list, seed 1 (two runs)

Game: survival/sleeper-1 @ 3c907c0f7. Windowed Unity 6000.6.10f1. Scripted input events, not a hand play.

Tests (`CwProbeShort67.cs`, CW63_MODE `short`):
- **run 1**: cf07312a2.
- **run 2**: 685fd9fce. It fixes three faults in my test: a real tree for the axe, a nearer second F at the thin tree, and no warmth hold for the alive load.

Input: the test's own keyboard and mouse devices. The walker steers with W and the mouse.

FORCED:
- From after the first start, his warmth and health are held at 100. The deaths are excepted, and so is run 2's alive load (3a).
- In each death, his warmth is set to 0 and his health to 3 until the fall begins.
- An axe is put in his pack (he has none).
- A small machine is made 1.3 m in front of him, and all machines are held still (`SwarmRig.Frozen`).
- Run 1 only: a tree planted 6 m away on the crash ground (see 4).

No still, nor `stills.txt`, says what was forced: this list is the only place.

The prompt reader in the test reads "(no prompt)" always and is not trusted. **The stills decide.**

## 6. The rifle's three angles, and the thin tree

**The rifle** lies 0.92–0.93 m from him (flat). The same in both runs:

| aim | the crosshair off the rifle | yaw, pitch | the prompt in the still | still (run 2) |
|---|---|---|---|---|
| A, on it | 2.9° (run 1: 3.5°) | −180.9, 63.4 | **none**: only the "RIFLE" word in the world | `seed1_run2/01_6_rifle_A_on_the_rifle.png` |
| B, just above it (+0.45 m) | 8.6° (9.1°) | −193.3, 52.0 | **none** | `02_6_rifle_B_just_above.png` |
| C, turned about 100° away | 48.6° (48.5°) | −37.4, 4.5 | **none** | `03_6_rifle_C_100deg_away.png` |

- **F at C took the rifle**, both runs: "took the rifle: 45 rounds in it, 1 magazine into the pack". So F takes it with no prompt drawn.
- In still A the camera looks steeply down onto the hull's slope.

**The thin tree** (11 cm, 4.0 m, 18 kg). He stood still 1 s with the crosshair near its end: 5.3–8.7° off it, not on it. Both runs agree:

| | the end, flat | the crosshair off it | the still | F |
|---|---|---|---|---|
| runs 1 and 2 | 1.09 m | 5.9° / 5.3° | **"[F] take thin tree, dry" drawn** (`04_6_tree_end_before_F.png`) | **did NOT take it**: "the thin tree's end is out of reach (1.1 m): walk to its end" |
| run 2, nearer | 0.69 m | 8.7° | "[F] take thin tree, dry" drawn (`06_6_tree_end_before_F_nearer.png`) | took it: "took the thin tree by one end: drag it, ..." |

**At 1.09 m the prompt offers F, and F refuses.**
- The refusal is drawn on the screen, not only in the log. Still `seed1_run2/05_6_tree_after_F.png` shows "the thin tree's end is out of reach (1.1 m): walk to its end" at the bottom, and the "[F] take thin tree, dry" prompt is still drawn above it.
- The cause, read by the Lead on 3c907c0f7: the prompt asks `WoodFireRig.CanTake`, which knows no distance. `Take()` refuses the end beyond 0.95 m (WoodFireRig.cs:380). At 0.69 m F took it, as that predicts.

## 4. The axe (one real left-mouse press; the mouse turns him onto the target first)

- **A tree, run 2**: the nearest unburnt standing tree, 96.9 m away at (112.4, −122.0), 4 blows to fell. He walked there.
  - At 1.19 m, with the crosshair 5° off the trunk, one press: the tree's blows 0 → 1.
  - Still `seed1_run2/07_4_axe_tree.png`. In it the prompt "[F] take kindling, dry" is drawn for wood lying near.
- **A tree, run 1: not valid.** No tree stood within 60 m, so the test planted one on the crash ground. The axe answered "the axe bites only wood: aim at a tree, a trunk or a round", 0 blows. The crash ground has no trees he can fell, so this is my test's fault.
- **A small machine, both runs**: 1.3 m away, the crosshair 5° off it. One press: **its health 20 → −10, it died** (kills 0 → 1).
  - The game: "CW axe: the swing landed on 1 machine (30 each, reach 2.6 m, cone 70 degrees)".
  - Run 2's line: "machine scrap". Still `08_4_axe_machine.png`.

## 5. The trail: one 20 m line walked twice (A to B, then B back to A)

How far the snow is pressed down, on average over 3–17 m along the line:

| run | before | after pass 1 | after pass 2 | loose snow left |
|---|---|---|---|---|
| 1, from (13.0, −115.3) | 0.0 cm | 5.8 cm | **7.8 cm** | 20.0 → 10.4 → 7.1 cm |
| 2, from (111.2, −112.1) | 0.0 cm | 4.6 cm | **6.7 cm** | 14.1 → 6.3 → 2.9 cm |

**The trail is deeper after the second pass in both runs.** The depths carry this. The stills `5_trail_after_pass1/2` are at night and dark: only run 1 after pass 2 shows the prints, faintly. The other three stills show no clear trail.

## 7. Dead keys

**Death K** (both runs): W was held from 1 s before the fall (he walked 1.55 / 1.79 m in that second, alive). R, F5 and F9 were each tapped without Alt, at 0.6 / 1.2 / 1.8 s into the fall and at 1 / 2 / 3 s into the black.
- In the fall he moved 0.01 m.
- No save was written (the file is unchanged), and there was no load line.
- There was no restart beyond the death's own (restarts 1). Ready True.

With Alt, in a fall:
- **Alt+F5** wrote the save ("ONE saved (debug, world): 643 KB").
- **Alt+R** restarted, why 'Alt+R'; the black came 0.56 / 0.58 s after the fall began. Ready True.

**What this proves and what it does not** (from the Checker):
- F5 and F9 without Alt do nothing while he lives either (OneRig.cs 170/188/189). R without Alt is the rifle's reload key. So of the keys sent, **only W is a real dead-key test** here.
- No mouse buttons, mouse move or wheel were sent in any fall here. (The mouse in the deaths' black is in the 3427b01ba part 2 page.)

## 3. The fall save (made with Alt+F5 0.5 s into a fall), loaded with Alt+F9

- **Alive (3a)**: "ONE loaded (debug save)". No black, no restart.
  - In run 2 the warmth hold was let go before the key. 0.25 to 1.0 s after it: dying False, warmth 100, health 100.
  - **ALIVE**, and W works (walked 1.32 m).
  - His dying state did not come back, and that is not the load dropping it: the debug save writes no warmth, health or pack at all (OneRig.cs `SaveDebug`, `OneSave.Rest`). So there is no dying state in the save to bring back.
- **In a fall (3b)**: "ONE loaded (debug save)".
  - He was put at the save's place: (6.54, −127.61) at the fall's first frame, (6.78, −128.99) before the black.
  - The load cost one long frame, 1018 and 1032 ms, one in each run (the Checker's count).
  - The fall went on. The black came 5.92 / 5.93 s after it began, about 0.7 s later than in the other deaths (death S: 5.22 s), then the restart by itself.
  - Ready True. **ALIVE after the restart**, and W works. Not stuck.

In every proof after a death or a load, the mouse turned the view 0.0° while W walked about 1 m. No click had been made after the lift, so this is the mouse bug (see `../mouse/`).

## Files

- `seed1_run1/`, `seed1_run2/`: the stills, and `stills.txt` with each still's line.
- `runlines/short_s1_run1.txt`, `runlines/short_s1_run2.txt`: the run's lines and the game's save, load, restart, axe and wood lines, scrubbed.
