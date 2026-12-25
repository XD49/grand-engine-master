# OFFICE-FIRST-TEN-3: restart, first start, rifle, keys, texts, nose pinch

**Build:** game survival/sleeper-1 @ **498873ce1**. Test code: office/first-ten-3 (498873ce1 + office test files only, `CwProbeFirst59.cs`, run flag `-cw59`, test commit 9da275574). No game code changed. Unity 6000.6.10f1, the editor in a window on the office PC.
**How:** a bot with scripted input events. This is not a hand play. The director's start line is used (SleeperStart, 20:04). **Nothing forced**: no teleport, no health, warmth or ammo added, no danger switched off.
Bugs only: there are no survival, fairness or time-to-death findings here.

| point | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| **1 RESTART** ("Starting again ..." on black before the stop? the death line? the stop) | **BUG** (editor shows "No cameras rendering" in the stop; the death line is faint): [last frame](seed1/frames/death1_restart_frame04_f9301.png), [outside, in the stop](seed1/outside_death1_restart/), [death line](seed1/23_death1_restart_04.0s.png) | **BUG** (same): [last frame](seed2/frames/death1_restart_frame04_f10599.png), [outside](seed2/outside_death1_restart/), [death line](seed2/23_death1_restart_04.0s.png) | **BUG** (same): [last frame](seed3/frames/death1_restart_frame04_f8988.png), [outside](seed3/outside_death1_restart/) |
| **2 FIRST START** (the first picture) | **BUG**: about 6 s wrong (daylight; then standing frozen away from his place; then seated with a rifle on him); first right picture 5.9 s: [0.0 s](seed1/01_first_start_0.0s.png), [outside 0–6 s](seed1/outside_first_start/) | **BUG** (same; first right picture 4.2 s): [0.0 s](seed2/01_first_start_0.0s.png), [outside](seed2/outside_first_start/) | **BUG** (same; first right picture 3.9 s): [0.0 s](seed3/01_first_start_0.0s.png), [outside](seed3/outside_first_start/) |
| **3 RIFLE** (beam and name; pick up; hands empty before) | **BUG**: from the wake spot and from halfway the name does not read. Close up it reads, and F took it on the first try. A rifle shows on his body at the first start (see point 2): [wake](seed1/06_rifle_from_wake.png), [halfway](seed1/07_rifle_halfway.png), [close](seed1/08_rifle_close.png), [taken](seed1/10_rifle_after_F.png), [0.9 s](seed1/02_first_start_0.9s.png) | **BUG** (same): [wake](seed2/07_rifle_from_wake.png), [halfway](seed2/08_rifle_halfway.png), [close](seed2/09_rifle_close.png), [taken](seed2/11_rifle_after_F.png), [0.8 s](seed2/02_first_start_0.8s.png) | **BUG** (same): [wake](seed3/07_rifle_from_wake.png), [halfway](seed3/08_rifle_halfway.png), [close](seed3/09_rifle_close.png), [taken](seed3/11_rifle_after_F.png), [0.9 s](seed3/02_first_start_0.9s.png) |
| **4 KEYS** (F12 off: I, F3, H, Insert, P dead; Alt+R/F5/F9 live; F12 on: back) | **OK**: [I off](seed1/12_f12_off_I.png), [P off](seed1/16_f12_off_P.png), [I on](seed1/56_life2_f12_on_I.png), [P on](seed1/60_life2_f12_on_P.png) | **OK**: stills `seed2/*f12*` | **OK**: stills `seed3/*f12*` |
| **5 TEXTS** (no "/ 500 kg"; no prompt while dead) | **OK**: [pack](seed1/05_pack_open_f12_off.png), [dead](seed1/23_death1_restart_04.0s.png) | **OK**, and he died 2.5 m from a dead crewman with no prompt: [pack](seed2/06_pack_open_f12_off.png), [dead](seed2/23_death1_restart_04.0s.png) | **OK**: [pack](seed3/06_pack_open_f12_off.png) |
| **6 NOSE PINCH** (only count the stops) | **BUG**: **2 stops in 2 laps at the pinch** (-23.0, -151.6), one on each leg back to his place. [runlog](seed1/runlog_seed1.txt), the STUCK lines. (Corrected: the first push said 0, because it counted around the wrong point.) | seed 1 only | seed 1 only |

NOT DONE in point 5: no death fell beside the lying rifle. On every seed the bot had already picked the rifle up before the machines came.

## 1. Restart

The run had 7 restarts in all (4 by death, 3 by Alt+R). (Corrected: the first push said 8 and 5.) Each one went the same way:

* **"Starting again ..." stands on black before the frames stop: yes, every time.** The game draws 5 frames while the restart is busy and before the stop. **After a death, frames 00-03 show the words dim (15-26 of 255) on all seeds; only frame 04 is clear (230).** (Corrected after the Checker.) [Frame 04](seed1/frames/death1_restart_frame04_f9301.png), the last frame before the stop, is plain black with "Starting again ..." in light grey in the middle. Per-frame times are in `seedN/frames_*.csv`.
* **No new frame for:**

| restart | stop with no new frame | the game: load / black held after | key or death → the first picture |
|---|---|---|---|
| s1 death 1 | 10.36 s | 10.5 s / 5.7 s | 21.5 s |
| s1 death 2 | 10.48 s | 10.6 s / 5.7 s | 21.5 s |
| s1 Alt+R | 10.47 s | 10.6 s / 5.6 s | 16.3 s |
| s2 death 1 | 12.72 s | 12.9 s / 8.3 s | 26.4 s |
| s2 Alt+R | 12.67 s | 12.8 s / 8.0 s | 20.9 s |
| s3 death 1 | 11.05 s | 11.2 s / 6.6 s | 25.1 s |
| s3 Alt+R | 11.20 s | 11.3 s / 6.2 s | 17.6 s |

After the long stop, more stops of 1.7–4.0 s come while the black holds. Each one's line is in the runlog. A death restart starts by itself 3.0 real s after the line.
* **BUG (editor): during the stop the Game view shows "Display 1 / No cameras rendering"** in large white letters. The "Starting again ..." words sit faint under it. I saw this from outside the window (CopyFromScreen pictures of the Unity window, no key or mouse sent, no permission asked). It shows in all 7 restarts I watched from outside: [s1 Alt+R](seed1/outside_alt_r_restart/), [s2 death](seed2/outside_death1_restart/), [s3 Alt+R](seed3/outside_alt_r_restart/). The sign is there from the first outside picture after the old scene goes, and Windows marks the window "not responding" for about 6–8 s of the stop (column 3 of each `index.csv`). A ScreenCapture inside the game cannot see this, because the editor draws it when no camera is left. A built player may not show it, but the director plays in the editor.
* **BUG: the death line is faint.** "You died (the machines tore you down)." is drawn at about **28 of 255** on a black of 1 of 255, from the time the screen goes black until the restart. That is about 11 % white, where the code asks for bold white. It can be read up close in a dark room ([zoom, seed 1, 4 s](seed1/23_death1_restart_04.0s.png)). The same value was measured on all three seeds, from the `seedN/black/` samples taken every 0.5 s from the death. The screen goes dark over the first 2.5 s, and the line sits under that dark.
* After every restart he wakes by the lit fire, with his hands empty and nothing on his back, and the switches are as at the start ([s1 after death 1](seed1/32_death1_restart_first_picture.png)). W held from the first picture moves him 0.17 s after it.

## 2. The very first start (not a restart)

**Corrected after the Checker.** The first push said it was right by 0.66-0.9 s. That is wrong: the in-game still names (`01_first_start_0.0s`, `02_first_start_0.9s` ...) are times since the probe's first step. They are **not** the times those pictures were on the screen, because the editor drew very few frames in those seconds. The outside pictures (every 0.33 s, `seedN/outside_first_start/`) give the screen times:

| seed | daylight, standing, old white slot bar, no fire, gauge −31 | standing away from his place, gauge −14, frozen | seated at the fire with a rifle on him | first right picture |
|---|---|---|---|---|
| 1 | 0.33 s | 0.66-2.3 s | 2.6-5.5 s | 5.9 s |
| 2 | first picture | to 3.5 s | 3.9 s | 4.2 s |
| 3 | first picture | to 2.9 s | 3.2-3.5 s | 3.9 s |

* **BUG: the start is wrong for about 4-6 s.** There is no black screen.
* Before all of this, the outside picture at 0.0 s shows a grey-white field with a figure holding a rifle and no HUD. That is the Game view as the editor last drew it before the first Play frame, so I count it as editor-only.
* The frames are few in the first seconds: 47-58 frames in the first 7-9 s, with gaps of 2.0-4.0 s (runlog line "2: frames drawn").

## 3. The rifle at 20:00

* **The name "RIFLE" does not read from the wake spot (19-35 m) or from halfway (8-18 m).** I judged this from the stills only. On seeds 1 and 3 nothing shows where the name should be. On seed 2 at halfway (9.5 m) it is a few pixels and cannot be read ([s2 halfway](seed2/08_rifle_halfway.png)). From the wake spot the name's place is at the middle of the view, behind his own body in this third-person camera ([s1 wake](seed1/06_rifle_from_wake.png)). **The beam shows at halfway on seed 1** as a thin pale line ([s1 halfway](seed1/07_rifle_halfway.png)). **Close up (1.5-1.8 m) both read**: a pale vertical beam and "RIFLE" in white ([s1](seed1/08_rifle_close.png), [s3](seed3/09_rifle_close.png)). The stills are 1101×506 (the Game view in the window); full screen would be larger.
* Test note: the log's "beam ... in his view" test checks a point about 130 m away, not the beam over the rifle, so it is wrong. Its claims are taken off this page, and the test will be mended before it is used again.
* On the walk to the rifle on seed 2, he stopped once at (29.5, -124.8), between COL_BERM_Wedge_Mid_Front and HULL_Mid. That was 0.6 m from the leg's start; the walk went on.
* **He can pick it up: yes, on the first F on all seeds.** The game's aimed thing was 'nothing' at that moment. At the F (seed 1) he stood at (-17.86, 17.59, -152.91), the middle ray hit COL_BERM_Wedge_Nose_Open at 2.63 m, and the line read "took the rifle: 45 rounds in it, 1 magazine into the pack" ([s1](seed1/10_rifle_after_F.png)). The game takes it by reach, not by aim.
* **Hands empty before: the settled checks say yes, but a rifle shows on his body in the first second.** The check runs once the world is up (about 3 s) and on every restart: rifle in his hands False, drawn on his body False (0 renderers), rifle lying True, axe False, dragged none. But at the very first start a long gun shows across his body while he sits at the fire, on screen until 5.5 / 3.9 / 3.5 s (seeds 1 / 2 / 3, see point 2): [s1](seed1/02_first_start_0.9s.png), [s2](seed2/02_first_start_0.8s.png), [s3](seed3/02_first_start_0.9s.png). The still names are probe times, not screen times. After a restart it does not show ([s1](seed1/32_death1_restart_first_picture.png)).
* Test note: after a restart my "look at the rifle from the wake spot" did not turn the view in time (the name is off screen in those stills). Those lines are not used.

## 4. Keys with F12 off

The switches were read directly: WoodFireRig.DebugShown, SnowRig.InfoRowsShown, WoodFireRig.FullHelp / OneRig.ShowHelp, TerrainOne.DebugHud, PlayLog.paused and time scale.

* **F12 off: I, F3, H, Insert and P changed no switch, on all seeds, in every life.** The stills show no test rows ([I](seed1/12_f12_off_I.png), [H](seed1/14_f12_off_H.png), [P](seed1/16_f12_off_P.png)). The frost edge on H/P is his cold, not the key.
* **Live with F12 off:** Alt+R restarts. Alt+F5 writes the debug save ("ONE saved (debug, world)"). Alt+F9 prints the swarm line.
* **The other 72 keys, F12 off:** nothing changed anything I measure, except these:
  * U (the hand light, a player key);
  * Alt+1…0 (the slot bar, so the digits work with Alt held);
  * some lines that were timed game lines and fell under a key: 'CW-17 patrol … 75 s after waking' under PageUp / Delete / Alt+M / Alt+N, and 'CW charred stand settled 15 s after the scene loaded' under F1.
  * I read the code for F1 and PageUp. The only ungated F-keys are in AnimRig, which returns early as a guest in this scene. TerrainOne's F1 is behind DebugOk.
* **F12 on: all five work again** (DebugShown True, InfoRowsShown True, FullHelp True, DebugHud changed, "paused" and game time stood still): [I](seed1/56_life2_f12_on_I.png), [H](seed1/58_life2_f12_on_H.png), [P](seed1/60_life2_f12_on_P.png). F12 off again afterwards: the test words are False.

## 5. Texts

* The pack with F12 off reads **'0.0 kg'**, with no "/ 500" ([s1](seed1/05_pack_open_f12_off.png)).
* While he lies dead the HUD held **no prompt** (key '', word '', message ''), only the top line 'the machines tore you down', on all 4 deaths. On seed 2 he died **2.5 m from a dead crewman**, with no prompt. No death fell beside the lying rifle (NOT DONE).

## 6. The nose pinch, seed 1

**Corrected after the first push.** The probe counted stops within 4 m of a gap it worked out itself at (-23.6, -157.5), and reported 0. The pinch the director sticks at is near **(-23.2, -151.6)**, as the Lead noted. Both of the stops were there, so the count is **2 stops in 2 laps** (his place to the pile and back, twice). Both stops came on the leg from the pile back to his place, at (-23.0, -151.6), touching COL_BERM_Wedge_Nose_Open, HULL_Nose and his body keep-out, with the ground falling 0.2-0.3 m ahead. Each stop was about 1 s and then the way went on (the leg took 10 s, against 7-32 s for the leg to the pile). I did not chase them.

## Files

* `seedN/NN_*.png`: the in-game stills; `seedN/stills.txt` says what each one is.
* `seedN/frames/`: every frame while a restart was busy, up to the stop; `frames_*.csv` gives the time of each frame.
* `seedN/black/`: a sample every 0.5 s from the death or key to the first picture.
* `seedN/outside_*/`: pictures of the Unity window taken from outside, cropped to the Game view. `index.csv` gives the seconds from the first picture and whether Windows called the window not responding.
* `seedN/runlog_seedN.txt`: the editor log of the run. User paths are scrubbed and the licensing lines removed.
