# Axe case 2 on 3c907c0f7: a machine in the arc and far wood under the crosshair (seed 1)

- Game build: **3c907c0f7** (survival/sleeper-1).
- Test: CwProbe mode `axe2` (CwProbeStep76, case 2 only), test commit 59687a98b.
- Input: scripted keys and mouse through In64.

**FORCED:**
- Health and warmth are held at 100 every frame.
- He is placed 2 m from the axe's bundle to take it (F, then its digit).
- No standing tree stands near the camp: the nearest was 130 to 170 m from the machines. So he is placed 5 m from the tree nearest the machines, on its far side from them, facing it. The tree is 'dead tree 13 cm x 3.9 m' at (113.9, -135.9). The machines come to him.
- The press is made only in a frame where both hold:
  - a machine is IN the arc (2.6 m reach, 70° cone);
  - the crosshair's ray ends on that tree, and the game's own `WoodTooFar()` says True.

## Result: on 3c907c0f7 the swing is NOT made on the machine (3 valid tries of 3)

What was logged in the frame of the press:

| Try | Crosshair's ray | Machine in the arc | WoodTooFar() | AxeOtherTarget() | While LMB was held 1.5 s | After |
|---|---|---|---|---|---|---|
| 1 | dead tree, trunk 5.00 m flat (6.80 m from the camera) | 'swarm hit 2' 2.57 m, 15° | True | not set | no swing, no strike | AxeTooFarHolds 0 → 138; machine health unchanged (3 alive, 60) |
| 2 | the same | 'swarm hit 2' 1.01 m, 11° | True | not set | Swings +1 at 0.778 s, Strikes +1, AxeMachineHits +0 | The game said "the axe bites only wood: aim at a tree, a trunk or a round"; no machine hurt |
| 3 | the same | 'swarm hit 2' 2.58 m, 1° | True | not set | no swing, no strike | AxeTooFarHolds 230 → 376; no machine hurt |

In all three tries there were no sounds and no words, except try 2's line above. Try 2's late swing came 0.78 s into the hold, after the far-wood refusal had already held 92 frames. It was spent on wood, not on the machine. The machine was 1.01 m away at the press. Where it was in the frame of that swing is not known: the log records only the counters in that frame.

**Why `AxeOtherTarget` is "not set" here.** At 3c907c0f7 the mend's hook exists: LoopGun.Hook sets `AxeOtherTarget = FrameNow == GunFrame.Axe && InFront() != null`. But in this run the gun rig is off:
- `gun on False`
- frame Rifle
- HasRifle False
- the rifle lies where it was laid

So the hook is never set, and Dig2Rig's line 406 goes straight to the far-wood refusal. This is reported only; no code was changed. A player who has not picked up the rifle is in this state.

## Earlier attempts (test code only, not results)

1. **Run 1:** no tree within 25 m of any machine, so no try was made.
2. **Run 2:** he was placed beside the machine 18 to 25 m in front of a tree. With the axe in hand, the view's pitch sits at 12° down, so the crosshair's ray met the snow 8.65 m out. All three tries were NOT VALID (no tree under the crosshair). In each of them the swing hit and killed the machine; that is case 3, not case 2.

Its log is kept in the office runs folder, not pushed.

Files: `seed1/` holds three stills of the valid tries, stills.txt, frames_first_play.csv and runlines/probe.txt (the full probe lines).
