# Laptop hand-over for Coder 2: free climbing with the gear (CLIMB-2 A, commit 6392898b3)

From Coder 6, 2026-12-22. Send it only when the Lead says so.

## Before he plays

1. Branch: `claude/coder6-freeclimb-0f9443`. Take commit **6392898b3** exactly. The newer commits on the branch are the slope climbing (B), which is not for him yet.
2. It contains Coder 5's ANIM-2c2 (a32813e84), merged and tested here. Newer commits on Coder 5's branch are not in it.
3. After merging, batch-compile first, then run the gate once:
   `-batchmode -projectPath <GrandEngine> -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Gate` (no `-quit`).
4. The gate rewrites `Survival_Playground.unity`. Put the file back with git after it.
5. **Do a hand pass yourself before he does.** Nobody has climbed with real hands on a real keyboard yet. The bot's keys were virtual.

## Scene

`GrandEngine/Assets/_Survival/Scenes/Survival_Playground.unity`, press Play. He starts in the climb yard.

The climbing lane is a row of dark shapes in the yard, 6 m high faces first. x is metres to the right on the map.

| x | Shape |
|---|---|
| 0 | sharp ridge, 3 m, both sides 60 deg |
| 7 | face 55 deg |
| 14 | face 65 deg |
| 22 | face 75 deg with a 1 m gap |
| 30.5 | face 85 deg |
| 37.5 | face 90 deg |
| 44.5 | spire, 4.6 m, ends in a point |
| 50.5 | wall that turns into an overhang at 3.4 m |

All stand at z = -38.5, and he walks at them facing +z.

## Keys

| Key | What |
|---|---|
| N | climbing gear on / off (off at the start) |
| W into a steep face | takes hold by himself |
| W A S D | climb up, left, down, right |
| Space | lunge up |
| A or D + Space | lunge sideways |
| S + Space | push off the wall: he crouches into the rock, then legs and arms stretch and he flies back |
| Left Ctrl | on the wall: lets go, he drops. On the ground with a direction held: the dive, as before |
| W at an edge + Space | turns round and holds the face below. Both keys at once works too |
| in the air, press toward a face | catches it, costs stamina |
| C | back to the yard's start. It works on the wall and in the air too (he lets go first). It does not work during a bare-hands climb (Space). It is not crouch here |
| Tab | text on screen on / off (the gear line and the stamina number are in it) |

The mouse must be free (not locked) to see the tuning sliders.

## Ten minutes

1. **Gear off, one minute.** Walk at face 90. Nothing holds. This is the "before".
2. **N, then face 65.** Hold W all the way. He should take hold, climb and stand up on top without another key.
3. **Turn round at the top.** W to the edge, Space. He is on the face after 1.5 to 1.9 s and the block stays solid. Watch his hands stay on the edge. Keep W off for a second, then climb down with S.
4. **Face 75, the gap.** Climb to half height, go sideways to the gap, D + Space over it.
5. **The jumps (new).** On face 65 and face 90: Space, A + Space, D + Space, S + Space. Every one should show a short crouch into the rock and then a stretch, from the key on. In the air after S + Space he should not hang in the wall pose.
6. **Face 90, let go and catch.** Left Ctrl half way up, release every key, then press toward the wall. Watch the stamina.
7. **Run out.** Stay on face 65 going sideways until he slides.
8. **Ridge.** Hold W. He should go over the sharp top and hold the far side.
9. **Spire and overhang.** Hold W. He should stop, reach, and shake his head.
10. **A real cliff.** Free play on the big rocks in the yard.

## What to ask him

1. Is a full bar the right length? It is tuning A: move 6.5 a second, hold 2 a second, lunge 12. This is his to decide; the sliders change it live.
2. Is it clear why he refuses the spire and the overhang?
3. Does the camera feel calm when he catches a wall behind him? The turn now takes about 1 to 2 seconds. If it is too slow for him, raise `turnDegS` (140) in FreeClimbSettings.
4. Do his hands look right going over the ridge?
5. Does he see the push now, and is it too slow? The crouch is `crouchS` (0.11 s), the stretch of S + Space is `pushS` (0.24 s), both in FreeClimbSettings.

## Known reds

The bot gate is red on 8 lines, at 6 places. They are the same 8 lines as in CLIMB-1e, and no new one. The gate is stricter than in CLIMB-1d: it now also measures hands off the rock and toes or knees in the rock.

1. Tall boulder, left side: both hands are off the rock for 0.37 s at the start of going over the top.
2. Generated land at 99,-72: a knee goes 11 cm into the edge for 0.07 s while he stands up on top.
3. Generated land at 83,-63: the left hand is off the rock for 0.75 s just after he takes hold, 13 cm out.
4. Face 65, dropped beside it, caught, then let go (2 lines): he lands hard on the slope at the foot, bends forward, and his head goes into it.
5. Sharp ridge, both ways (2 lines): one hand is off for 0.38 s. The limit is 0.35 s.
6. Face 90, run at it, then S to the ground: one hand is off for 0.60 s, on the limit.

Not red, but he may see it:

1. The camera takes 1 to 2 seconds to come round behind him after a catch.
2. When he goes over a thin rock onto ground, his hands let go for the last part, while he stands up.
3. With the mouse swung far off the face, the rock between him and the camera is not drawn, so his whole body stays in the picture.
4. The rifle jumps back to his hands in a fall and onto his back again at the catch.
5. Face 65: more than about 1 m down he slides along it instead of falling. Pressing W then takes hold as usual, with no catch in the air.
6. On ice and loose snow he refuses. That is planned; the tool for it comes later.
7. Walking off the top of face 65 and W held into the low rocks still look wrong. The Lead has passed those to Coder 5.
