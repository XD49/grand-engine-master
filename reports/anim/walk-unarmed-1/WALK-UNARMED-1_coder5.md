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
6. **Crouch speed is back at 1.95 m/s (Lead's ruling).** What moved it: the clip import wrote the crouch clips' own speed (the slowest of the 8 directions) over his crouch speed at every rebuild. ANIM-4 repaired two walk clips, so the next rebuild, mine, measured 1.89 and wrote it. The import no longer touches his crouch speed. The clips' own speed stays recorded as 1.89, so crouched the clips now play x1.03. The walk backward clip's own speed row (1.977 to 1.821 m/s) is a measure of the clip, not his speed, and stays.
7. **The plain idle clip itself stands 5.6 deg turned at the hips** (measured on the clip alone). I raised the idle limit in my gate from 5 to 8 for that. Idle now: shoulders +2.5, hips +5.2.
8. **Walking with wood in his arms was not tested.** He often walks that way without the rifle. I do not know which set his legs play then, or how the carry pose sits on the plain clips.
9. **The crash-world proof is forward only, and short.** One run, seed as the start line gives it. Standing, walking and running forward with the rifle on his back; 2 s each, the run 1.2 s, because the crash site is ringed with boulders (in the first try he ran into one and climbed it). Sideways, backward, wood in his arms, slopes and deep snow were not walked there. The walker gate was not run.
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

## In the crash world (the Lead's item 2)

Gate `LoopTools.WalkUnarmedWorldGate` (new file `Loop/Editor/WalkUnarmedWorldGate.cs`), by real keys on the start line's scene: passed, 0 errors, 0 exceptions. Lines: `crash_world_walk_gate_lines.txt`.

| in the crash world | speed | shoulders | hips |
|---|---|---|---|
| rifle in hands, standing | 0 | +66.3 | +55.0 |
| rifle in hands, walking | 1.81 m/s | +38.8 | +40.7 |
| rifle on back, standing | 0 | +3.5 | +5.8 |
| rifle on back, walking | 1.57 m/s | +4.7 (-8 to +19) | -1.2 |
| rifle on back, running | 2.93 m/s | +3.8 (-16 to +18) | +1.1 |

The same key again: the rifle comes back to his hands and the rifle set plays. Two rows say "open way NOT found": no 10 m clear line near the way asked, so he walked the way he faced; he was not blocked (3.1 m in 2 s).

Stills, from behind and from the side, in `reports/loop/`: `walk_unarmed_world_armed_walk_*`, `walk_unarmed_world_unarmed_idle_*`, `walk_unarmed_world_unarmed_walk_*`, `walk_unarmed_world_unarmed_run_*`.

## What the director would see

Walking or running forward with the rifle on his back, the character faces the way he goes, arms swinging, no turn to the right. Standing, he stands square. Rifle in hands looks as before. Side-stepping and backing off without the rifle still look turned.

## Stills (this folder)

- Behind and side, walking: `anim1_wu_armed_walk_*`, `anim1_wu_before_unarmed_walk_*` (as it was), `anim1_wu_unarmed_walk_*`.
- Also idle and run for each, and unarmed right, forward-right and back. Sideways and back as they were before have numbers only, no stills.

## Follow-ups, not done

- Plain backward, diagonal, sprint and crouch clips are needed to finish this; they must be downloaded from Mixamo.
- `climb stand to freehang.fbx` is untracked in the clip folder and the controller names it. Not mine; left alone.
