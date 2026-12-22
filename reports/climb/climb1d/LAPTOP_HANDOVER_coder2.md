# Laptop hand-over for Coder 2: free climbing with the gear (CLIMB-1d)

From Coder 6, 2026-12-22. Send it only when the Lead says so.

## Before he plays

1. Branch: `claude/coder6-freeclimb-0f9443`. The commit is in the report message.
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
| S + Space | push off the wall |
| Left Ctrl | let go |
| W at an edge + Space | turns round and holds the face below |
| in the air, press toward a face | catches it, costs stamina |
| C | back to the yard's start |
| Tab | text on screen on / off (the gear line and the stamina number are in it) |

The mouse must be free (not locked) to see the tuning sliders.

## Ten minutes

1. **Gear off, one minute.** Walk at face 90. Nothing holds. This is the "before".
2. **N, then face 65.** Hold W all the way. He should take hold, climb and stand up on top without another key.
3. **Turn round at the top.** W to the edge, Space. Watch his hands stay on the edge. Keep W off for a second, then climb down with S.
4. **Face 75, the gap.** Climb to half height, go sideways to the gap, D + Space over it.
5. **Face 90, let go and catch.** Left Ctrl half way up, release every key, then press toward the wall. Watch the stamina.
6. **Run out.** Stay on face 65 going sideways until he slides.
7. **Ridge.** Hold W. He should go over the sharp top and hold the far side.
8. **Spire and overhang.** Hold W. He should stop, reach, and shake his head.
9. **A real cliff.** Free play on the big rocks in the yard.

## What to ask him

1. Is a full bar the right length? It is tuning A: move 6.5 a second, hold 2 a second, lunge 12. This is his to decide; the sliders change it live.
2. Is it clear why he refuses the spire and the overhang?
3. Does the camera feel calm when he catches a wall behind him? The turn now takes about 1 to 2 seconds. If it is too slow for him, raise `turnDegS` (140) in FreeClimbSettings.
4. Do his hands look right going over the ridge?

## Known reds

The bot gate is red on 5 lines:

1. to 3. Catching face 90 behind him (0.25 s and 0.40 s into the fall, and pressed too late): his hips are out of the picture for 0.05 to 0.08 s right after the catch. The limit is just under 0.05 s.
4. Small boulder, 1.6 m, from the front: one hand is off the rock for 0.52 s while he goes over. The limit is 0.35 s.
5. Generated land at 75,-60: one hand off for 0.35 s, on the limit.

Not red, but he may see it:

1. The camera now takes 1 to 2 seconds to come round behind him after a catch.
2. When he goes over a thin rock onto ground, his hands let go for the last part, while he stands up.
3. When he turns round at a top, the block goes see-through for a moment, so the camera looks through it.
4. The rifle jumps back to his hands in a fall and onto his back again at the catch.
5. On ice and loose snow he refuses. That is planned; the tool for it comes later.
