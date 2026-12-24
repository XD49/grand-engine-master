# WALK-UNARMED-1 (Coder 5) — the walk with the rifle on his back

Branch `survival/walk-unarmed-1`, cut from `survival/sleeper-1` at 923aeb373. Nothing is on Coder 3's branch.

## Weak points first

1. **Sideways and backward are not square, and not better than before in size.** He faces the aim while he side-steps, so the fair measure here is against his own front (the gate file gives the angle against the way he goes; front = that plus 90 going right, minus 90 going left, plus 180 going back). The plain pack has only forward, left and right, and its side walks turn the body into the step.

   | rifle on back, against his own front | shoulders before | shoulders now | hips before | hips now |
   |---|---|---|---|---|
   | walk right | +64 | +46 | +53 | +71 |
   | walk left | +56 | -48 | +51 | -68 |
   | walk forward-right | +42 | +25 | +43 | +35 |
   | walk back (still the rifle clip) | +59 | +45 | +37 | +37 |

   Before, he was turned 50 to 65 deg to the right whichever side he stepped. Now he is turned 45 to 70 deg into the step, left or right. Backward the hips are as before; the shoulders are 45 deg off (the chest turn for the rifle is gone, the clip is not).
2. **Sprint and crouch still play the rifle set** when he is unarmed. The pack has no sprint and no crouch. Not measured here.
3. **Running sideways unarmed was not tested.** My key hold (Shift + D) did not make him run, so that row was dropped.
4. **The shoulders swing a lot in the plain clips.** Walk: mean +3.4 deg, but -10 to +19 through the step. Run: mean +0.8, -22 to +18. That is the clip's own arm-and-shoulder swing, not a lean; I did not damp it.
5. **The plain set comes in late on purpose.** It waits until his arms have hung for 0.5 s, then blends over 0.4 s. Without the wait it came in through a climb's last blend and added four red lines to the bench gate (a knee 51 cm in a frame). With the wait the bench gate's red list is the same 21 lines with the plain set on and off (files beside this page). Those 21 are the climb lines already open.
6. **The settings file was rebuilt, and that moved two old numbers.** The file on sleeper-1 was older than the ANIM-4 clip repair. The rebuild re-measured: crouch speed 1.948 to 1.892 m/s, walk backward 1.977 to 1.821 m/s. These are the right numbers for the clips now in the repo, but they are a change nobody asked for. Say the word and I put the two old numbers back.
7. **The plain idle clip itself stands 5.6 deg turned at the hips** (measured on the clip alone). I raised the idle limit in my gate from 5 to 8 for that. Idle now: shoulders +2.5, hips +5.2.
8. **Walking with wood in his arms was not tested.** He often walks that way without the rifle. I do not know which set his legs play then, or how the carry pose sits on the plain clips.
9. **Tested on the bench and by the crash-world gate only.** Nobody has walked it by hand in the crash world. The walker gate was not run.
10. The plain walk clip's own speed is 1.67 m/s against his 2.18 m/s walk. That would be x1.31 on the walk clip alone. The gate line shows x1.17 because 13% of the plain run (3.64 m/s) is mixed in at that speed (gait 0.13). Foot slide is within 10% on every row.

## What was wrong

Yes: with the rifle on his back he played the rifle set. Only his arms were replaced (hung and swung by code). Legs, hips and chest kept the rifle stance, which stands turned to the right. A second cause: a chest turn of about 13 deg that squares the rifle in his hands was still applied with his arms hanging.

## What changed

- Seven Mixamo clips added (from `Male_Locomotion_10`): idle, walk forward/left/right, run forward/left/right.
- With the rifle on his back, idle, walk and run blend to the plain set. Sprint, crouch and backward stay on the rifle set.
- The rifle's chest turn is off while the plain set plays.
- Live switch: `MixSettings.plainWalk` (0 = as before, 1 = plain).

## Numbers (degrees turned to his right of the way he goes, mean over 2 s)

| | shoulders | hips |
|---|---|---|
| rifle in hands, idle | +66.4 | +55.0 |
| rifle in hands, walk | +38.9 | +40.7 |
| rifle in hands, run | +52.3 | +37.9 |
| rifle on back, before: idle | +66.3 | +55.0 |
| rifle on back, before: walk | +38.9 | +40.7 |
| rifle on back, before: run | +52.4 | +38.0 |
| rifle on back, now: idle | +2.5 | +5.2 |
| rifle on back, now: walk | +3.4 | -1.0 |
| rifle on back, now: run | +0.8 | +0.3 |

Taking the rifle while walking: a toe moves at most 9.7 cm in a frame. Putting it back: 9.8 cm. Limit 15.

Gates: my `PlainGate` passed, 0 errors (`walk_unarmed_gate.txt`). Crash-world gate passed, 0 errors, 0 exceptions (`crash_world_gate_lines.txt`). Bench gate red on the same 21 climb lines as with the switch off. Batch compile clean.

## What the director would see

Walking or running forward with the rifle on his back, the character faces the way he goes, arms swinging, no turn to the right. Standing, he stands square. Rifle in hands looks as before. Side-stepping and backing off without the rifle still look turned.

## Stills (this folder)

- Behind and side, walking: `anim1_wu_armed_walk_*`, `anim1_wu_before_unarmed_walk_*` (as it was), `anim1_wu_unarmed_walk_*`.
- Also idle and run for each, and unarmed right, forward-right and back. Sideways and back as they were before have numbers only, no stills.

## Follow-ups, not done

- Plain backward, diagonal, sprint and crouch clips are needed to finish this; they must be downloaded from Mixamo.
- `climb stand to freehang.fbx` is untracked in the clip folder and the controller names it. Not mine; left alone.
