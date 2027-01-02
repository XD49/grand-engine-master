# PH_ShepherdCrane_s0_v14b_play: v14 with the plant-hit jerk fixed, and the three neck MOOD poses (SHEPHERD-32)

Art 2, 2 Jan 2027. Everything in `PH_ShepherdCrane_s0_v14_play_NOTE.md` still holds (names, parents, axes, ranges, clip frames). This note only adds.

## 1. v14b, the file

Same model, same 45 objects, 12,435 triangles, same clips and frames as v14. One change in the baked neck: the lamp link now follows a jolt of its pivot.
- Plant hit (frames 705 to 722): biggest turn of `Neck_3` in one frame 8.3 degrees, now 3.0. Charged drop (950 to 966): 6.0, now 1.5.
- Not fixed: the late quick fold of the neck in the pull-out (frames 1112 to 1188). Folding earlier puts the lamp through `Plate_1_Hood`.
- No touch between neck and machine on any frame 402 to 1840. FBX read back: 45 objects, parents right, error 0.
- If the runtime neck drives the neck in the fight, the baked neck keys are not used and v14 and v14b are the same for the game.
Made with `reports/art/enemy-concept-1/tools/neck32.py` (`NOMOOD=1 FOL=0.7 NAME=PH_ShepherdCrane_s0_v14b_play`).

## 2. The three moods: held key poses, targets for the runtime neck

Director: "the movement should state character or the shepherd emotion.. curious ? Searching ? Angry (been attacked). The head can do that. But dont need to be fast. Can be slow". The runtime neck is the approved motion; these are its targets. No clips from Art.
Sheets: `reports/art/enemy-concept-1/SHEPHERD32_moods_a.jpg` (searching), `_b` (curious), `_c` (angry), `_d` (test without labels, numbers).

All numbers are for the STANDING body (frame 1200), player 11 m straight ahead at (0, -11, 1.6). Degrees.
- links (az, el): the world direction of `Neck_1`, `Neck_2`, `Neck_3`. az 0 = forward, + = the machine's left. el 90 = straight up.
- root turn: `Neck_Root` about the body's up, + = to the machine's left. bend root / 2 / 3: as in the v14 note. twist: the turn of each boom in its collar.
- pan: `Lamp_Yoke`, tilt: `Lamp_Head`. With a target to look at, pan and tilt come out by themselves: aim the eye at the "eye on" point.
- Stops: root bend -15 to 60, bend 2 20 to 80, bend 3 40 to 140, pan -85 to 85, tilt 0 to 86. Every pose is inside them.

| pose | links (az,el) 1 2 3 | eye on | root turn | bend root / 2 / 3 | twist 1 / 2 / 3 | pan | tilt | lamp height m |
|---|---|---|---|---|---|---|---|---|
| `search1` | (15,95) (30,62) (42,-50) | (17, -18, 1.0) | 39.6 | -6.1 / 32.9 / 112.4 | -0.3 / -11.5 / 10.7 | 9.7 | 50.9 | 5.29 |
| `search2` | (0,92) (0,70) (0,-28) | (-3, -30, 0.5) | 0.0 | -3.2 / 22.0 / 98.0 | 0.0 / 0.0 / 0.0 | -23.7 | 71.8 | 5.89 |
| `search3` | (-8,95) (-18,62) (-28,-52) | (-16, -16, 1.0) | -25.6 | -6.2 / 32.9 / 114.3 | 0.2 / 8.9 / -8.3 | -35.8 | 46.0 | 5.25 |
| `curious1` | (0,70) (0,40) (0,-45) | (0, -11, 1.6) | 0.0 | 18.8 / 30.0 / 85.0 | 0.0 / 0.0 / 0.0 | -10.0 | 69.4 | 5.01 |
| `curious2` | (0,55) (0,18) (38,-42) | (0, -11, 1.6) | 12.3 | 33.8 / 37.0 / 69.5 | -3.7 / -10.3 / 29.2 | -40.3 | 44.9 | 4.49 |
| `curious3` | (0,55) (0,18) (-38,-42) | (0, -11, 1.6) | -12.3 | 33.8 / 37.0 / 69.5 | 3.7 / 10.3 / -29.2 | 33.7 | 50.8 | 4.49 |
| `curious4` | (6,42) (10,-2) (24,-50) | (0, -11, 1.6) | 12.5 | 46.8 / 44.1 / 49.5 | -3.4 / 1.2 / 7.5 | -33.9 | 46.5 | 3.67 |
| `angry1` | (12,102) (22,74) (50,-42) | (5, -9, 2.5) | 51.3 | -13.2 / 27.9 / 117.5 | -1.5 / -32.7 / 27.6 | -43.7 | 60.5 | 5.54 |
| `angry2` | (0,103) (0,82) (0,-38) | (0, -11, 1.6) | 0.0 | -14.2 / 21.0 / 120.0 | 0.0 / 0.0 / 0.0 | -12.7 | 76.5 | 5.67 |
| `angry3` | (0,32) (0,-30) (0,-70) | (0, -11, 1.6) | 0.0 | 56.8 / 62.0 / 40.0 | 0.0 / 0.0 / 0.0 | -4.4 | 27.6 | 2.58 |
| `angry4` | (0,30) (0,-36) (10,-76) | (0, -11, 1.6) | 1.2 | 58.8 / 66.0 / 40.3 | -0.9 / -0.6 / 3.7 | -2.6 | 19.4 | 2.37 |
| `watch` | (0,95) (0,60) (0,-55) | (0, -11, 1.6) | 0.0 | -6.2 / 35.0 / 115.0 | 0.0 / 0.0 / 0.0 | -5.8 | 57.6 | 5.17 |

Order and hold, as a start (slow is right):
- SEARCHING: `search1` (hold 1.5 s) -> `search2` (stop and stare, hold 3 s) -> `search3` (hold 1.5 s) -> back, or loop. The eye looks far OVER him and to the sides, never at him.
- CURIOUS: `curious1` (short) -> `curious2` (hold 1.2 s) -> `curious3` (hold 1.2 s) -> `curious4` (hold 2 s). The eye stays ON him the whole time. The "cocked head" is the lamp link leaned 38 degrees to one side (the rig has no head roll).
- ANGRY (after a hit): `angry1` (the knock, fast, the only fast move) -> `angry2` (rears up and back, hold 1 s) -> `angry3` (drives low at him) -> `angry4` (hard stare, hold 2.5 s or until the next attack). Eye on him from `angry2` on.

Limits to know:
- Use the joint angles, not the world shape. In the fight the body leans on the staff; holding the same world shape then needs the root at 26 back (stop 15) for `angry2` and up to 91 forward (stop 60) for `angry3`, `angry4`.
- `angry4` sits at two stops (root 59 of 60, bend 3 40 of 40).
- `angry1` knocks to the machine's LEFT only; to the right the hammer arm blocks (45 to 135 degrees).
- All eleven poses were tested against every part on every frame of the fight (571 to 1170) and the walk: no touch. Moving between them can still pass a stop: when the tip moves first, clamp bend 3 at its stop until the boom below has caught up.

Exact local rotations (quaternion w x y z, parent space, standing body), if the Coder would rather copy than compute:

| pose | Neck_Root | Neck_1 | Neck_2 | Neck_3 | Lamp_Yoke | Lamp_Head |
|---|---|---|---|---|---|---|
| `search1` | 0.9409 -0.0000 0.0000 0.3386 | 0.9986 -0.0476 0.0246 -0.0012 | 0.9544 0.2814 -0.0283 -0.0960 | 0.8274 -0.5538 -0.0518 0.0774 | 0.9964 -0.0000 0.0000 0.0843 | 0.9029 0.4299 -0.0000 0.0000 |
| `search2` | 1.0000 0.0000 0.0000 0.0000 | 0.9996 -0.0278 0.0000 0.0000 | 0.9816 0.1908 0.0000 0.0000 | 0.7547 -0.6561 0.0000 0.0000 | 0.9787 -0.0000 0.0000 -0.2054 | 0.8100 0.5864 0.0000 0.0000 |
| `search3` | 0.9752 0.0000 0.0000 -0.2215 | 0.9985 -0.0509 -0.0176 0.0009 | 0.9561 0.2826 0.0219 0.0741 | 0.8378 -0.5412 0.0394 -0.0610 | 0.9517 -0.0000 0.0000 -0.3071 | 0.9204 0.3909 0.0000 0.0000 |
| `curious1` | 1.0000 0.0000 0.0000 0.0000 | 0.9865 0.1635 0.0000 0.0000 | 0.9659 0.2588 0.0000 0.0000 | 0.6756 -0.7373 -0.0000 -0.0000 | 0.9962 0.0000 0.0000 -0.0875 | 0.8220 0.5696 0.0000 0.0000 |
| `curious2` | 0.9943 -0.0000 -0.0000 0.1070 | 0.9566 0.2852 -0.0569 -0.0170 | 0.9445 0.3160 -0.0284 -0.0848 | 0.5516 -0.7950 -0.2074 0.1439 | 0.9387 -0.0000 0.0000 -0.3448 | 0.9242 0.3819 0.0000 0.0000 |
| `curious3` | 0.9943 -0.0000 0.0000 -0.1070 | 0.9566 0.2852 0.0569 0.0170 | 0.9445 0.3160 0.0284 0.0848 | 0.5516 -0.7950 0.2074 -0.1439 | 0.9569 -0.0000 -0.0000 0.2903 | 0.9032 0.4293 -0.0000 0.0000 |
| `curious4` | 0.9941 0.0000 -0.0000 0.1089 | 0.9175 0.3956 -0.0373 -0.0161 | 0.9266 0.3758 0.0039 0.0097 | 0.4174 -0.9063 -0.0597 0.0275 | 0.9565 -0.0000 0.0000 -0.2917 | 0.9188 0.3947 -0.0000 -0.0000 |
| `angry1` | 0.9013 0.0000 -0.0000 0.4331 | 0.9934 -0.0878 0.0737 -0.0065 | 0.9313 0.2313 -0.0678 -0.2731 | 0.8304 -0.5035 -0.1237 0.2039 | 0.9281 0.0000 0.0000 -0.3722 | 0.8640 0.5035 0.0000 0.0000 |
| `angry2` | 1.0000 0.0000 0.0000 0.0000 | 0.9924 -0.1234 0.0000 0.0000 | 0.9833 0.1822 0.0000 0.0000 | 0.8660 -0.5000 0.0000 0.0000 | 0.9939 -0.0000 -0.0000 -0.1107 | 0.7855 0.6189 -0.0000 0.0000 |
| `angry3` | 1.0000 0.0000 0.0000 0.0000 | 0.8796 0.4758 0.0000 0.0000 | 0.8572 0.5150 0.0000 0.0000 | 0.3420 -0.9397 -0.0000 -0.0000 | 0.9993 0.0000 0.0000 -0.0384 | 0.9712 0.2384 0.0000 0.0000 |
| `angry4` | 0.9999 0.0000 0.0000 0.0109 | 0.8711 0.4910 -0.0081 -0.0046 | 0.8387 0.5446 -0.0031 -0.0047 | 0.3440 -0.9384 -0.0305 0.0112 | 0.9997 0.0000 0.0000 -0.0230 | 0.9857 0.1683 -0.0000 0.0000 |
| `watch` | 1.0000 0.0000 0.0000 0.0000 | 0.9985 -0.0539 0.0000 0.0000 | 0.9537 0.3007 0.0000 0.0000 | 0.8434 -0.5373 0.0000 0.0000 | 0.9987 0.0000 0.0000 -0.0503 | 0.8765 0.4815 -0.0000 -0.0000 |
