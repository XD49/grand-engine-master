# OFFICE-FIRST-TEN-1: the first ten minutes, scripted

**Scripted input events, NOT a hand play. Nobody had the mouse.** Feel, timing and what catches the eye are not judged here.

- **Build:** 16c32a84f (survival/sleeper-1, the newest at the start), with office test cw55 @ 25624ab55 on branch office/first-ten-1. Run f55d, 12-25, 578 s.
- **Start:** the director's own start (the sleeper start line), seed 1, windowed. Nothing forced: the patrol was not held, the rifle was not put in his hand, and the maze was kept.
- **How he moves:** only keys and mouse moves a player has, sent through Unity's input system (GateInput). No Place, no teleport, no clock change, no calls into game code that change it. To steer, the test reads where things are; a player would get that from his eyes.
- **Walks into and out of the hull:** these follow the game's own way search (WayOnFoot, read only), point by point with W and the mouse. The first walk is straight, as the director would walk it.
- **Stills:** every still is the Game view with the HUD, in `stills/`. The white band under each one names the build. `stills.txt` lists them, and `cw55_seed1_run.txt` holds the test's lines.
- **Trial run:** f55b on the same build, with the test @ 31fc8f41b. Two of its stills are in `trial-stills/`.
- **Known items, left out:** the snow-drop climb at 14 m, the rifle stand-in too dark, the camera inside the hull walls, the rifle moving, the white snow eggs.

## Bugs

1. **The first frame after the restart by itself shows the wake fire out and the gauge at -32°.**
   - Stills: 18_restart_1_first_frame.png (-32°) and 22_8_restart_by_itself_first_frame.png (-26°). Both were taken at the wake spot at 20:00, with warmth 100.
   - What I see: the fire's sticks lie dark red with no flame, and the scene is dark blue.
   - Ten seconds later, the same place shows the fire burning and +19° (23_maze_after_restart.png).
   - For comparison:
     - The first frame of the start shows the fire burning at +28° (01_wake_frame.png).
     - The first frame after Alt+R also shows it burning at +28° (24_8_alt_r_first_frame.png).
   - W first moves him about 4.5 s after that first picture (19.6 s and 19.8 s after the death, against 15.1 s and 15.3 s for the picture). After Alt+R it is 0.7 s (15.3 s against 14.6 s).
   - Seen 2 times out of 2 restarts by itself.
2. **Debug text on screen after the restart by itself, and it says "no matches" while place 1 on the bar holds 3 matches.**
   - The words on screen: "(test caption) a dying fire and an axe: no matches, keep it alive; the dead wood stands upwind". In the pictures they show only in stills 18 and 22, the first frames after the restart by itself. In 01 (the start) and 24 (after Alt+R) no words are on screen; the line is only in my test's printed state.
   - A "(test caption)" on the player's screen is itself wrong text.
   - The bar: place 1 shows a count of 3 in every still.
   - Pressing 1 (with Alt held; the Alt does nothing) says "matches in the hand (3)" (35_key_Alt_Digit1.png).
   - On the kindling the crosshair offers "C match to the kindling, dry" (11_kindling_aimed.png).
3. **The death screen beside a dead crewman: did NOT repeat in this run, so it stays open.**
   - In the trial (f55b), he died next to a dead crewman at the hull nose. "F a dead crewman: hold to search" stayed on screen beside "the machines tore you down" (trial-stills/05_death_line.png).
   - In this run, neither death showed a prompt:
     - 17_death_1.png "you froze", in the open;
     - 21_death_line.png "the machines tore you down", at the end of the trail.
   - Neither death was near the crewman, so this run doesn't test it again.

Nothing else I saw in the stills counts as a bug. The orange egg shapes inside the hull (08 to 10) look like the known snow eggs lit by the fire.

## Step by step

Note: "nothing to strike in reach" in many stills comes from my test's own left click (it locks the cursor, and the game takes it as a strike). It is not a bug.

**1. The wake frame.**
- Still 01: he stands by the dying fire at the wake spot with the axe lying by it.
- The gauge reads +28°, and the HUD and the bar are there.
- In the test's numbers: 20:03, 1.3 m from the wake spot, the rifle lying (not in his hands), 3 sleepers, 14 maze boulders taken out.

**2. The walk to the hull.**
- His hull place is 41 m from where he wakes.
- Still 02: turned toward it from the wake spot.
- **Straight at it:** held at (-21.3, -159.3), 2.4 to 2.5 m from his place. He touched HULL_Nose, HULL_Nose_Bunk and COL_BERM_Wedge_Nose_Tip. Held 2 times in 42 s.
  - **What he sees there** (03_straight_walk_held.png, looking at his place): a dark wall filling the screen, with no opening in sight. The only words are "F a dead crewman: hold to search".
  - **S for 1.5 s frees him:** he moved 1.92 m back, to (-19.6, -160.0).
  - The trial was the same: it held 8 times at the same place (-21.3, -159.3), and the machines killed him there at 22:11, before the rifle.
  - This is written as a place, not a bug: the straight line runs into the nose, and the way in is elsewhere.
- **Along the game's way:** 55 points, 16 m, from where S left him. He got there in 10 s, 0.7 m off, held 0 times.
  - Still 04 is halfway; still 05 is at his place: the doorway, with the fire and the bunk inside.
  - Life 2 started at the wake spot and walked the whole way: 130 points, 43.7 m, there in 30 s, held 0 times.

**3. The rifle at the hull place, and the fire and the bunk.**
- The rifle lies 1.1 m from his place.
- Still 06 is aimed at it from 0.5 m; it's mostly black, the camera inside the walls (known).
- The first F took it: "took the rifle: 45 rounds in it, 1 magazine into the pack". 45 is on the HUD in still 07. The magazine shows in the bar as the word "magazine", not a picture (stills 07 to 10).
- He reached the hull fire (0.9 m off, still 08) and his bunk (0.4 m off, still 09).

**4. The fire words.**
- With the crosshair on the hull fire, the only words are "F take stick, burning" (stills 08 to 10).
- There are no words about the fire itself. This is written down, not called a bug.

**5. F on kindling, a stick, a thin tree, a felled piece.**
- Axe: taken from the wake spot (the walk follows the way, 139 points).
- Kindling, 26 m away: "C match to the kindling, dry" when aimed (still 11). F put it in the pack, "kindling into the inventory (1)", 5 to 6 (still 12).
- Stick: "F take stick, dry" when aimed (still 13). F put it in the pack, "stick into the inventory (1)", 6 to 7 (still 14).
- These stills are mostly black: it is 22:24 and the frost is on the screen's edges.
- A machine came within 9 m twice, and he used the rifle.
- **Thin tree: not done.** My test asks the axe's tree list (WoodAxe.Trees) for a standing tree within 80 m of the hull, and the list gave none. The dark poles in the stills may be the dead wood the words speak of; the test didn't try them. This could be my test's fault, not the game's.
- **Felled piece: not done,** for the same reason: there was no tree to fell.

**7. Carrying wood past the nose and the bank.**
- **Not done:** there was no felled piece to carry. The test does not carry anything else in its place.
- The nose gap from his eyes, from the pile side, 2 m off (still 15): a dark wall, frost at the edges, nothing that reads as a gap.
- The test found the colliders HULL_Nose and COL_BERM_Wedge_Nose_Open touching there (0.00 m apart) at (-23.6, -157.5).

**6. Footprints, and a trail over three passes.** On a 12 m line from the wake spot, away from the hull:
- **Life 1:** pass 1 left a 1.9 cm mean, trodden at 2 of 11 points. Then he froze in pass 2 (00:14, "you froze", still 17).
- **Life 2:**
  - pass 1: 2.0 cm mean, 2 of 11 trodden;
  - pass 2: 6.6 cm, 7 of 11;
  - pass 3: 12.0 cm, 10 of 11; the deepest point is 18 cm.
- Stills 19 (after pass 1) and 20 (after pass 3) show a dark trodden line from his feet toward the fire.

**8. Death, the restart by itself, and Alt+R.**
- **Death:** he stood still with no key until the machines killed him at 22:41: "the machines tore you down" (still 21). Earlier, in life 1, he had frozen.
- **The restart by itself, with no key** (times are real seconds after the death):

  | | life 1 | step 8 |
  |---|---|---|
  | the restart counter changed | 15.1 | 15.3 |
  | the first frame with his camera | 15.1 | 15.3 |
  | W first moved him | 19.6 | 19.8 |

  - The first frame is bug 1. The ~4.5 s from the first frame to the first W that moves him is measured by tapping W for 0.3 s every 0.5 s.
- **Alt+R once:** the counter, and the first frame (lit, +28°), came after 14.6 s; W moved him at 15.3 s.
- **The maze:** 14 boulders taken out, 10 s after each restart (stills 23 and 25). No old boulders are in sight at the wake spot.

**9. F12 off: do test keys other than Alt+R, Alt+F5 and Alt+F9 do anything?**
- **Tried:** with the test words off (F12, still 26), 77 keys:
  - F1 to F11;
  - ` I H K L P O N M B J U Y T Z X E Home End Insert Delete PageUp PageDown;
  - the same with Alt (not Alt+F4);
  - Alt with each digit.
- **Measured for each key:** the test words, the time scale, the cursor, where he stands, the pack, the restart count, health, and any log line.
- **Answered:**
  - **P** and **Alt+P**: "paused / P to go on" on screen, with game time stopped (stills 27, 28, 33, 34). This is the PlayLog pause, a player's key; P again goes on.
  - **U**: "the hand light: U on / off" (still 29), a player's key.
  - **Alt+F5** saved ("ONE saved (debug, world)"), and **Alt+F9** wrote its spike line. Both are on the allowed list.
  - **Alt+digit** picks that place on the bar, as the digit alone does. The Alt changes nothing.
- **Not the key:**
  - **Alt+L**: its log line was the patrol coming in, 75 s after the wake ("CW-17 patrol: 3 of 3 on route A"). It came at that moment, not from the key. Still 32 shows nothing new.
  - **Health dropping during the Alt+digits (100 to 57)**: the machines were on him at the wake fire (stills 41 to 44).
- **So, with F12 off, no test key other than the allowed ones did anything I can measure.**

## Not done, and why

- **3, opening the pack:** not tried.
- **4, feeding the fire and the words after it:** not tried; only the words with the crosshair on the fire.

- **5, the thin tree:** the axe's tree list gave no standing tree within 80 m of the hull; the test didn't try the dark poles.
- **5, the felled piece:** no tree was felled, for the same reason.
- **7, the carry:** no felled piece was in his hands.
- **The trial froze in step 9 after K:** game time stopped. P is the PlayLog pause, and PlayLog also pauses when the window loses focus. The cause in the trial is not shown; step 9 now says so instead of hanging.
