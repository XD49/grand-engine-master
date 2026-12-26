# CLIMB-RIVER-1: the leg that shot up on the way to the river

Coder 6, 26 December. The director: "I was walking down the river", bare hands, no gear.
Builds: played `4a89f59e5`, sleeper-1 of the 25th `55bfdd8e6`, mine `d0b677cf0`.

## Weak points first

1. **On seed 1 the leg did not go up in the river itself.** On the played build it went up on the director's own logged way out, on the snow bank by the crash, 84 to 86 m from the river's middle. All six lines down the river on that seed were clean. I take the bank to be what the director saw; I cannot prove it.
2. **On the bank, the older sleeper-1 build still takes hold once.** No leg went up there (most in one frame on the whole walk: 20 cm). Only my branch does not take hold, and my branch is not merged.
3. **A leg still comes up at the seed 3 ledge on every build.** It goes back over the edge as he turns to climb down. That is part of the climb-down motion, and I left it.
4. **One high step is left on my branch:** seed 3, stepping up an 18 degree snow bank at (22.6, 14.25, -158.96), toe 0.16 m under his hips. The older sleeper-1 build had 0.20 there.
5. **He got stuck and the test put him on again,** 0 to 5 times on a walk. A fault right at such a spot could be missed.
6. **My first numbers were wrong.** I reported jumps of 116, 71, 69 and 67 cm in one frame. The climb turns him half round in one frame, and my test counted that as a leg moving. Logs named `playedline_*`, `mineline_*` and `played_s1` use the old count, so they can show a jump too many. The second count takes the smaller of his move in the world and his move against his own facing.

## The two causes, one sentence each

- **Snow bank, seed 1:** walking down a 47 degree bank, he took hold of it as if it were a climb, and his leg swung up as he took hold and let go.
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

## The ledge by the river, seed 3, at (1.04, 15.47, -179.45)

| Run | Leg up by his hips | Most in one frame |
|---|---|---|
| Mine, CLIMB-LEG-1 off, bare hands | 2 | 30 cm |
| Mine, CLIMB-LEG-1 off, rifle | 2 | 30 cm |
| Mine, CLIMB-LEG-1 on, rifle | 1, the climb-down's own | 24 cm |
| sleeper-1 `55bfdd8e6`, rifle | 1, the climb-down's own | 24 cm |

The rifle makes no difference. The switch does. The fix is `430eaab07`; the played build does not have it, the other two do.
Not run: my branch with the fix on and bare hands under the second count.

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
The test is `LegRiver.cs.txt`, kept here as text and not in the game. All logs are in `logs/`.
