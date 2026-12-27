# LEG-RIVER-2: the knee over his hips on a bank, and the body jump on steep slides

One file: `Anim/Mix/MixBody.cs`, on top of the bank mend (`survival/leg-climb-1`). For after the first play. No speed, slope limit or stamina number changes. All runs with `-batchmode -nographics`, bare hands, 60 frames a second.

## Red and open first
- The climb gate is red with and without this mend: 577 lines each. 573 are the same kind of line at the same place. Four went and four came, all in the gate's jump, tumble and let-go tests: see part 3. One run each, so I cannot prove that these four are chance.
- The edge gate is red on seed 1 (2 lines) and seed 3 (4 lines), the same lines as before this mend.
- On seed 1 he fell 6.6 m between two of my walks (health 94 to 38). It is not this mend: of four runs, one without the mend had it and one did not, and the same with the mend. It happens while my test moves him to the next bank. I have not traced why it comes and goes.
- Three body jumps on seed 2 are still 24 to 25 cm.
- Stills: not made.
- What it looks like is not judged by anyone. The numbers say the knee stays under his hips; they do not say the walk looks right.
- His hips now rise with the front foot on a steep bank, up to 12 cm. He may look bouncier walking up.
- Both toes are off the ground a little more often (over 6 cm): seed 3, 1896 frames before and 2217 after, of about 24,700; seed 2, 52 before and 93 after, of about 44,500. Over 12 cm: seed 3, 1488 and 1499; seed 2, none.
- The hips rise for ANY foot that stands 12 cm or more higher while he is walked: a stair, a log or a step too, not only a bank. Part 4 has a stair, a floor and logs.
- The 2 m/s drop also covers a plain walk off an edge, not only the slide. How that looks was not judged either.
- Open, for the director's eye (Lead, 27 Dec), numbers in part 4:
  - His hips rise about 12 cm over a lying log and come down again.
  - Walking off a floor's edge, a knee still goes over his hips for a few frames, 9 cm at most, with and without the mend.
  - At a plain walk he uses his hands once on each stair walk, with and without the mend.
- Playing speed and frame rate were not measured.

## 1. The knee
Walking up a bank the front foot stands up to 35 cm higher. The old code then lowered his hips, up to 12 cm, so the back foot could reach. Hips down and foot up put the knee over the hips.

Now, from 12 cm of step on, the hips go up with the front foot instead, 12 cm at most, and the back leg stretches down. Only while he is walked.

First try, dropped: a lower swing of the foot. It hardly changed the highest knee.

| Bank to bank | Highest knee against his hips, before | After | Frames over his hips, before | After |
|---|---|---|---|---|
| Seed 3, walk | 10 cm over | 3 cm under | 114 | 0 |
| Seed 3, Shift | 11 cm over | 8 cm under | 68 | 0 |
| Seed 2, walk | 5 cm over | 9 cm under | 29 | 0 |
| Seed 2, Shift | 9 cm over | 7 cm under | 30 | 0 |

Toes under the snow by more than 3 cm: about the same (seed 3, 495 before and 511 after; seed 2, 35 and 36).

## 2. The body jump
Sliding, he is drawn up to 30 cm over his place. When he left the ground for 0.1 s, that went away in one frame. Now it goes away at 2 m/s. A jump and a climb still take his true place at once, as before.

| Most his drawn hips move up or down in one frame | Before | After |
|---|---|---|
| Seed 2, walks over 20 cm (of the 16 on ways 2 to 9) | 9 | 5 |
| Seed 2, the most | 42 cm | 25 cm |
| Seed 1, walks over 20 cm | 2 (40, 39 cm) | 1 (21 cm) |

Before and after are the same test, both without a window. On seed 1 his path on way 8 was not the same in both runs, so only its other jump (40 to 21 cm) is like for like. The four walks on seed 2's way 1 are climbs, not slides; they move 4 to 5 cm in both.

What is left is mostly his own fall in that frame: at most 7 cm more than his place moves.

## 3. Gates
| Gate | Before this mend | With it |
|---|---|---|
| Legs, seeds 1 to 3 | green (run with a window) | green |
| Edge, seed 1 | 2 red: Space 9 of 12 bare, 3 of 6 with gear | the same 2 |
| Edge, seed 2 | green | green |
| Edge, seed 3 | 4 red, "0 places" (run with a window) | the same 4 |
| Climb | 577 red | 577 red |
| Crash bank and seed 3 river ledge | no climb hold | no climb hold |

Every run without a window adds one red line of Unity's own, "No graphic device is available"; it is left out of this table. The legs and climb gates' pictures were switched off in my copy of the tests, because taking one without a graphics card crashed Unity.

The four climb gate lines:
- Gone: 2.4 m block out of the picture; 50 degree rock, 0.51 m jump, camera step; 55 degree rock, 1.00 m jump, out of the picture; tumble B, phase never seen.
- New: 90 degree face, let go and W again; 55 degree rock, 0.51 m jump, camera step; 60 degree rock, 1.00 m jump, camera step; tumble C, phase never seen.
- An older run, on code 108674581, had both tumble lines, so those two do come and go.

## 4. A built stair, a floor and lying logs
Seed 1, crash world, on ground flat to 12 cm with the loose snow trodden to 5 cm. The game's own stair (1 m, four steps), wall and floor pieces, and wood pieces 11, 20 and 30 cm thick. The build grid is not in the crash world; my test adds it. Before is `5b6bbbddf`, after is `3fa10cf8a`.

"Knee" is the highest knee against his hips, minus is under. "Hips" is the highest his hips stand over his place; on flat snow 87 cm walking and 89 with Shift, the same in both. "Jump" is the most his hips move up or down in one frame.

| Walk | Knee, before | After | Hips, before | After | Jump, before | After |
|---|---|---|---|---|---|---|
| Stair up, floor, stair down | -5 cm | -15 | 92 cm | 93 | 5 cm | 5 |
| The same, back | -6 | -15 | 93 | 93 | 5 | 5 |
| Stair up, floor, off its bare edge | +9 | +9 | 87 | 93 | 35 | 13 |
| Over three logs | -11 | -18 | 88 | 100 | 1 | 3 |
| Logs, back | -11 | -19 | 89 | 101 | 1 | 2 |
| Stair, Shift | 0 | -17 | 98 | 99 | 7 | 7 |
| Stair back, Shift | 0 | -17 | 98 | 98 | 7 | 7 |
| Off the edge, Shift | +1 | -14 | 89 | 99 | 34 | 13 |
| Logs, Shift | -23 | -26 | 90 | 102 | 1 | 3 |
| Logs back, Shift | -18 | -22 | 90 | 99 | 1 | 3 |

- Off the edge at a walk, a knee is over his hips for a few frames in both (3 before, 5 after), at the 1 m drop. This mend does not cure that.
- He walks THROUGH the logs in both: he does not rise, only his feet see the log. So with the mend his hips go up about 12 cm over a log and down again. How that looks is not judged.
- At a walk he uses his hands once on each stair walk, in both. It is at the foot of the first stair, on the snow: he takes hold there, climbs the lower half with his hands and stands again 0.56 m up, 21 frames later. The game calls it a climb "on the wall: 33 deg". With Shift he does not. The place was logged with the mend only; the count is the same without it. Why he takes hold was not looked into. Log: `runs/mend_stair_s1_hands.txt`, a repeat of the walk with the mend.
- A first run on ground that sloped 2.9 m: he stuck at the foot of the stair in both. Pushed against the step with W held, his hips stand at 107 cm with the mend, 93 before.

Logs: `runs/`.
