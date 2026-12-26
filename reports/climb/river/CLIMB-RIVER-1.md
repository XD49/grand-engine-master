# CLIMB-RIVER-1: the leg that shot up on the way to the river

Coder 6, 26 December. The director: "I was walking down the river", no climbing gear.
Builds: played `4a89f59e5`, sleeper-1 of the 25th `55bfdd8e6`, mine `d0b677cf0`.

## Weak points first

1. **On seed 1 the leg did not go up in the river itself.** On the played build it went up on the director's own logged way out, on the snow bank by the crash, 84 to 86 m from the river's middle. All six lines down the river on that seed were clean. I take the bank to be what the director saw; I cannot prove it.
2. **On the bank, the older sleeper-1 build still takes hold once.** No leg went up there (most in one frame on the whole walk: 20 cm). The play branch `3c907c0f7` has the same climb folder (`Anim/Mix`) as that build, so by its code it still takes hold there; I did not run it. Only my branch does not take hold, and my branch is not merged.
3. **Why the leg stays down on `55bfdd8e6` is not known.** He takes hold at the same spot on both builds. The likeliest differences are two: `55bfdd8e6` has CLIMB-LEG-1, and there he has empty hands, while the played build always puts the rifle in his hands. The body code also changed a little between them. I have not separated these.
4. **A leg still comes up at the seed 3 ledge on every build.** It goes back over the edge as he turns to climb down. That is part of the climb-down motion, and I left it.
5. **One high step is left on my branch:** seed 3, stepping up an 18 degree snow bank at (22.6, 14.25, -158.96), toe 0.16 m under his hips. The older sleeper-1 build had 0.20 there.
6. **He got stuck and the test put him on again,** 0 to 5 times on a walk. A fault right at such a spot could be missed.
7. **My first numbers were wrong.** I reported jumps of 116, 71, 69 and 67 cm in one frame. The climb turns him half round in one frame, and my test counted that as a leg moving. Logs named `playedline_*`, `mineline_*` and `played_s1` use the old count, so they can show a jump too many. The second count takes the smaller of his move in the world and his move against his own facing.
8. **The first long run, `played_s1`, ended on its time limit** in the middle of the river lines. Its way out, both ways home and the middle line had finished. The river lines were then all walked in `playedline_s1`.
9. **The way home was walked on the played build only.** It was clean, walking and with Shift held: 0 legs up, 0 holds.

## The two causes, one sentence each

- **Snow bank, seed 1:** walking down a 47 degree bank, he took hold of it as if it were a climb, and his leg swung up as he took hold and let go. This says what happens; why a hold lifts the leg on one build and not on the other is weak point 3.
- **River ledge, seed 3:** the climb down took things he walks through for rock, and pushed his leg straight out in front to clear them.

**The river ground is not the cause.** There is nothing for Coder 3 to change in the world.

## The snow bank, seed 1, the director's way out by keys

| Build | Took hold | Leg up by his hips | Most in one frame, whole walk |
|---|---|---|---|
| Played | 1 | 4 times | 36 cm, left knee |
| sleeper-1 `55bfdd8e6` | 1 | 0 | 20 cm |
| Mine `d0b677cf0` | 0 | 0 | 13 cm |

The 36 cm is the only true frame over 30 cm on the played build, in the walks run with the second count: this one and the seed 3 lines.

![The bank](1_bank_played_build.jpg)

My branch was walked twice there, 0 holds and 0 legs up both times: `mineout2_s1` with the second count, `mineout_s1` with the old one.

**What the bank fix also changes.** Once he stands on a slope and goes down it, nothing takes hold, whether or not he has climbing gear and whatever the surface is. With gear on he still turns round and takes hold when he walks over the top edge of a slope (`../runs/leg2_edge_fin_s*.txt`: 4 of 6 on seed 1, 10 of 10 on seed 2). I have not walked down the hull's 42 to 60 degree skin, with or without gear.

## The ledge by the river, seed 3, at (1.04, 15.47, -179.45)

| Run | Leg up by his hips | Most in one frame |
|---|---|---|
| Mine, CLIMB-LEG-1 off, empty hands | 2 | 30 cm |
| Mine, CLIMB-LEG-1 off, rifle | 2 | 30 cm |
| Mine, CLIMB-LEG-1 on, rifle | 1, the climb-down's own | 24 cm |
| sleeper-1 `55bfdd8e6`, rifle | 1, the climb-down's own | 24 cm |

The rifle makes no difference. The switch does. The fix is `430eaab07`; the played build does not have it, the other two do.
Not run: my branch with the fix on and empty hands under the second count.

![The ledge](2_ledge_fix_off_and_on.jpg)

## The river lines

Six walks a seed: the middle, the foot of each bank, the top of each bank, and across from bank to bank.

| Seed | Played: leg up | Mine: leg up |
|---|---|---|
| 1 | 0 | 0 |
| 2 | 0 | 0 |
| 3 | 4, all at two ledges | 2: the climb-down at the ledge, and the high step above |

sleeper-1 `55bfdd8e6` was walked on seed 3 only: 1, the climb-down.

"Up by his hips" means a toe less than 0.20 m under his hips.
The test is `LegRiver.cs.txt`, kept here as text and not in the game. All logs are in `runs/`.
