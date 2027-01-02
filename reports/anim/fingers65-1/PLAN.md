# FINGERS65-1: does the Mixamo full-finger skeleton (65) fit our game? (Coder 5, 2 Jan 2027)

Preparation only. Nothing in the game is changed.

## 1. What was uploaded on 20 Dec, and how

Read back from the recorded browser steps and their screenshots.

- File: `ArtSource/Characters/BaseMesh/v03/Mannequin_v03.fbx` (870 tris, mitten hands, T-pose, 47,052 bytes, md5 `aaa5177456cb0bd20364eef4c58ae8bb`).
- Use Symmetry: on. Skeleton LOD: 2 Chain Fingers (41).
- Markers, in a 1568 x 753 page (picture: `D:/Game Dev/art-out/body-own-1/fingers65/markers_20dec.png`):

| Marker | Drag from | Drop at |
|---|---|---|
| Chin | 508, 305 | 688, 172 |
| Wrist | 508, 343 | 540, 211 |
| Elbow | 508, 381 | 598, 206 |
| Knee | 508, 420 | 665, 385 |
| Groin | 508, 458 | 688, 302 |

- One pixel is about 5 mm on the body. If the page has another size, place them by the picture.
- Download: FBX Binary, 30 fps, keyframe reduction none, character pose T-pose (picture: `download_settings_20dec.png`, same folder). Singles: With Skin. No clip slider was touched in the recorded steps.

## 2. The clips

`clips.csv` has every file: priority, our name, Mixamo source, length, tuned grip, and whether it plays. Matched by file content, not by name.

- 119 clip files in the project. 101 play, 18 never do.
- Two of the 101 are the same download, so the full set is 100 clips: **4 packs and 39 singles**, not 247.
- Packs: Pro Rifle Pack (49 used), Male Locomotion (9), Pro Melee Axe (2), Great Sword (1).
- Several singles share one name on Mixamo (Climbing, Falling, Getting Up, Picking Up, Braced Hang Shimmy). Pick those by length.
- The injector and the shovel have no clip of their own. Code places the hand, so they are tuned grips to check, not downloads.

## 3. The test

### What to fetch, into `D:/Game Dev/art-out/body-own-1/fingers65/mixamo65/`

Upload the same `Mannequin_v03.fbx`, same markers, symmetry on, **Skeleton LOD: Standard Skeleton (65)**. Same download settings as above.

| Save as | From |
|---|---|
| `rigged_tpose.fbx` | the character file (T-pose) |
| `idle aiming.fbx` | Pro Rifle Pack |
| `run forward.fbx` | Pro Rifle Pack |
| `Climbing Up Wall.fbx` | single, 2.00 s, With Skin |

Take the whole Pro Rifle Pack zip on the new body: it is one download, and it holds the first three files. Today's four files wait in `fingers65/today/` under the same names.

Look at the hand in Mixamo's preview before downloading. The v03 hand is a mitten, and Mixamo's 65 skeleton expects separate fingers. If it refuses the hand or the fingers lie in a heap, stop and send me a screenshot.

### Step A: in Blender, no Unity

`blender -b --factory-startup -P tools/anim/fingers65/compare_rigs.py -- <today> <mixamo65> rigged_tpose.fbx "idle aiming.fbx" "run forward.fbx" "Climbing Up Wall.fbx"`

It prints, for each of the 41 shared joints, the distance at rest and through each clip; the left hand seen from the right hand; the turn of each hand; how much each finger joint moves; and each finger joint's distance from the wrist.

### Step B: in Unity, on a test copy on this branch

1. The new body beside the old one, with its own avatar and a copy of the controller. Nothing old is replaced.
2. The same three clips on both, with the game's hand code on.
3. Measure: left hand to its rifle socket, barrel to aim line, hands to the wall, palm points.
4. Run the gates that hold the tuned grips: body gate, climb gate, free climb gate, axe gate, and the shovel and injector by stills.

The code that reads finger roots (`HandAim`, `MixBody`, `LoopGrip`, `MixImport`) takes its palm direction from the index and thumb today. It switches to the index and little finger by itself as soon as those bones exist. So a palm can turn even if no joint has moved. Step B measures that apart: once as it is, once held to index and thumb.

### What "same enough" means

My limits, not yet agreed. They come from a real case: the v02 and v03 rigs of 20 Dec, same settings, almost the same markers.

| v02 against v03 | At rest | idle aiming, max | run forward, max |
|---|---|---|---|
| Body, arms to the elbow, legs | 0 to 4 mm | 4 mm | 13 mm |
| Wrists | 16 to 17 mm | 18 mm | 28 mm |
| Left hand seen from the right | 32 mm | 27 mm | 25 mm |

The wrist marker stood 3 px (15 mm) apart in those two uploads. So the joints go where the markers go, and the wrist marker matters most.

| Measure | Swap the whole set | Redo the upload | Do not swap |
|---|---|---|---|
| Body, arms to the elbow, legs, at rest | 5 mm or less | 5 to 10 mm | over 10 mm twice |
| Wrists at rest | 5 mm or less | 5 to 20 mm | over 20 mm twice |
| The same joints through a clip | mean 7, max 15 mm | more | more, twice |
| Hand turn at rest and in clips | 3 deg or less | 3 to 10 deg | over 10 deg twice |
| Left hand seen from the right | 10 mm or less | 10 to 30 mm | over 30 mm twice |
| In the game: left hand to its socket | within 5 mm and 3 deg of today | | not reachable by refitting |
| In the game: barrel to aim line | within 0.5 deg of today | | |
| In the game: hands to the wall | within 10 mm of today | | |
| Gates | no red that is not red today | | |

- All in the first column: fetch the 4 packs and 39 singles.
- Body good, grips off: still a swap, but every tuned grip is fitted again.
- Any "do not swap": our own skeleton plus three finger chains, clips kept.

## The finger-length fix

What it needs from this test:

1. The wrist-to-joint distances of all five fingers on the 65 rig (the tool prints them). Today, right hand: index 52, 108, 154, 196 mm; thumb 38, 68, 112, 156 mm.
2. From Art: the same table measured on the bare hand, which has real fingers.
3. The fix slides finger joints along their own line and keeps every rest turn. Then the clips stay right.
4. It must be done before the full swap, because the rifle's place in the hand is worked out from the index joints. Otherwise the grips are fitted twice.
5. Art binds the gloves, the bare hands and the grey body to the new chains, and makes the five hand poses again.

## Weak points

- **The clips may add little finger motion.** In today's files the fingers hold one fixed bend in the rifle idle, the rifle run, the plain idle, eating and the overhead cut. They move in the climbs (30 to 85 deg at the index) and a little in the plain run. With the rifle in hand, Art's hand poses cover the clip's fingers anyway. The 65 set may be the same; the test shows it.
- **Mitten against fingers.** The proof uses the mitten body so that only one thing changes. For the final rig a body with separate fingers may be needed, and another mesh can move the joints again.
- **Another way, not proven.** Mixamo may take a body that already has its skeleton. Then we could upload our own 41 joints plus three finger chains, get full-finger clips, and no shared joint would move. Worth one try if the auto-rig misses the limits.

## Result of round 1 (2 Jan): no finger bones came back

- All 54 files (T-pose, three clips, the pack's 50) hold the same 41 joints as today. Not one has a middle, ring or little finger.
- The setting was right: the recorded screenshot shows Standard Skeleton (65) with the five markers in place.
- So Mixamo went down to 41 by itself and said nothing. The likely reason is the mitten hand. That is not proven.
- Step B was not run: there are no new bones in these files to test.

What round 1 does prove: the same body with the same markers gives the same skeleton again.

| Measure | Found | Limit |
|---|---|---|
| All 41 joints, at rest and in the three clips | 0.1 mm at most | 5 mm at rest, 15 mm in a clip |
| Left hand seen from the right | 2.9 mm at most | 10 mm |
| Hand turn | 0.7 deg left, 0.2 deg right | 3 deg |

It says nothing yet about a skeleton with 65 joints.

## Round 2: the same body with real fingers

File: `D:/Game Dev/art-out/body-own-1/fingers65/upload2/Mannequin_v03_fingers.fbx` (picture: `look.jpg` beside it). Made by `tools/anim/fingers65/make_upload_body.py`: the v03 body, its mittens cut off in the lower forearm, Art's bare hands sewn on. One closed mesh, 1.80 m, same T-pose. Only for Mixamo, never for the game.

1. Upload it with the same five marker drags and Standard Skeleton (65). The arms are 2 cm shorter on each side, so check first that the head top and the soles stand where they do in `markers_20dec.png`. If not, place the markers by the picture.
2. Download only the T-pose, into `fingers65/mixamo65_r2/rigged_tpose.fbx`.
3. Check it before any clip: `grep -ac HandMiddle1 rigged_tpose.fbx` must not be 0.
4. Then the Pro Rifle Pack and Climbing Up Wall, as in round 1.

If round 2 gives 41 joints too: I build our own skeleton with three finger chains added, and we try whether Mixamo takes a body that is already rigged.

## Result of round 2 (2 Jan): Mixamo refused the body

Twice, with no reason given. The mesh itself is clean: one closed piece, no open edges, no doubled points, no flipped faces, no faces through each other. So a repair would change nothing. Three things differ from the file Mixamo took:

- a sharp step from the thick sleeve to a 4 cm wrist, right where the wrist marker goes;
- fingers only 3 to 4 mm apart at their base, and curled down;
- a turn of -90 degrees left on the object.

Which one it was is not known.

## Round 3: a body made for the rigger

File: `D:/Game Dev/art-out/body-own-1/fingers65/upload3/Mannequin_v03_fingers2.fbx` (picture: `look.jpg` beside it). Made by `tools/anim/fingers65/make_upload_body2.py`. Only for Mixamo, never for the game.

- The v03 arm keeps its full thickness to the wrist. Plain straight fingers, 11 to 13 mm apart. One even skin of 16,000 triangles, one closed piece. No turn on the object.
- It is 1.80 m high and 1.89 m from finger tip to finger tip, as the body of 20 December. So the five marker drags of that day fit as they are.
- The fingers are not Art's bare hand. Their places come from it, but they are straight. The finger bones must be fitted to Art's hand afterwards.

Steps as in round 2, into the folder `mixamo65_r3`: T-pose first, look for `HandMiddle1` in it, then the clips.

If Mixamo refuses this one too: no third body. I build our own skeleton with three finger chains added.

## Result of round 3 (2 Jan): the rig has 65 joints, and it works in Unity

Game and `body.suit` unchanged. Test body: today's skeleton with the middle, ring and little finger added, fitted to Art's bare hand (`tools/anim/fingers65/fit_fingers.py`). Its 41 old joints moved 0.001 mm.
Pictures: `D:/Game Dev/art-out/body-own-1/fingers65/stepB/` (`hands.jpg` first; `sheet_ready.jpg`, `sheet_run.jpg`, `sheet_climb.jpg`).

Modes: old = today. grip = new hand, today's grip poses. clip = new hand, Mixamo's own fingers. hold = grip, with the left wrist held at today's place on the rifle.

| Measure | Found | Limit | |
|---|---|---|---|
| Old joints at rest | 3.9 mm at most | 5 | ok |
| Joints through the raw clips | max 15.0 mm; mean up to 9.6 (knee, toes) | max 15, mean 7 | mean over |
| Hand turn in Unity, after the rest is corrected | 1.2 deg at most | 3 | ok |
| Left hand seen from the right | 8.3 mm at most | 10 | ok |
| Left wrist on the fore-end, grip and clip | 57.5 mm and 25.6 deg from today | 5 mm, 3 deg | over |
| The same, hold | 0.0 mm | 5 mm, 3 deg | ok |
| Barrel against the view, aiming | 0.53 deg from today | 0.5 | just over |
| Hands on the wall, once he has left the rifle | 9.2 mm at most | 10 | ok |
| Left thumb inside the rifle | clip 20 mm, hold 22, grip 1, today 0 | none set | needs a fix |
| Finger tips inside the wall, deepest | clip 93 mm, grip 111, today 166 | none set | better than today |

Gates, each once with the old body and once with the new one:

| Gate | Old | New |
|---|---|---|
| Body | 21 reds | the same 21 |
| Climb with the rifle | passed | passed |
| Hands on the rifle | passed | passed |
| Free climb | 586 reds | 586: 3 gone, 3 new |
| Axe | stopped on an exception | the same exception |

- The 3 new free climb reds: a camera step of 12.9 cm (rock 55, jump 0.51 m from 1.6 m), feet out of the picture 0.10 s (face 75, gap to the right), a toe in the rock 0.07 s (face 90, caught after 0.10 s). The 3 that went are camera steps of 9.5 to 13.0 cm. One run each, so run-to-run chance is not ruled out.
- The axe gate proves nothing here: batch has no left mouse, so no blow landed with either body. The axe, the shovel and the injector are not checked on the new hand.
- Mixamo's rest pose holds the hands about 13.5 deg off today's. Each new clip file needs its avatar's hand rest corrected on import (`F65Rest`).
- Today's clips play on the new body exactly as now (0.0 mm), so old and new clips can be mixed.

My pick: fetch the 4 packs and 39 singles, use Mixamo's own fingers, and fit the left thumb and the left hand's place on the fore-end again.

## The hand on rifle, axe, shovel and injector (2 Jan)

Game and `body.suit` unchanged: nothing in the game makes a `HandGrips`. Measured in the crash world, seed 1, 196 recorded poses.
Pictures: `D:/Game Dev/art-out/body-own-1/fingers65/stepC/hands1_rifle_shovel.jpg` and `hands2_axe_injector.jpg` (columns: left today, left new, right today, right new).

Every grip is rows in `StreamingAssets/Tables/hand_grips.csv`: finger angles, the hand's place, where a shaft lies in the fist, and `roll`, how far the hand may go round the shaft to follow the forearm.
`ForeTwist` (half) and `EaseS` (0.15 s) are still fields in `HandGrips.cs`, not rows.

| Measure | Result |
|---|---|
| Skin in the thing, in the 9 pose sets measured | 5.0 mm at most (left middle finger, axe side hit) |
| Left thumb in the rifle | not sunk (was 20 to 23 mm) |
| Left hand on the rifle | 31 mm lower than today; today's place is about 28 mm inside the rifle that is shown |
| Shaft's distance from the fist, axe and shovel | 0 mm in all 191 poses |
| Wrist bend, overhead axe | 61 deg at most (today's pose: 158) |
| Wrist bend, side axe, right hand | 92 deg at most, over 75 in 16 of 90 poses (today: 94, in 21) |
| Twist left in the wrist | 89 deg at most (overhead axe, right) |

Open:
- The right wrist still folds to 92 deg in the side swing. The swing itself would have to change.
- At the side hit the axe handle goes through his thigh, today as well.
- The shovel's right hand goes 165 deg round the handle between two records of a scoop, 6 frames apart. Today's hand turns 167 deg there, so it is the game's own pose.
- Stills and records only. Nobody has watched it move; walking, reloading, climbing and stowing were not looked at with the rows.
- The boxes stand for the real tools: new tool models need new rows (`grip_fit.py`).
- For the game: `LoopGrip` (Coder 6's) puts the axe and shovel through the wrists. `HandGrips` corrects that after it; the clean way is for `LoopGrip` to use the fist rows.
- A first run passed with the table refused and no hand moved. The check now fails when the table gives no rows.
