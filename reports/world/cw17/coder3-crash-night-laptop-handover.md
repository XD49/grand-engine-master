# Coder 3: the crash night on the laptop (CW-11, 12, 13a, 17), hand-over for Coder 2, 2026-12-23

Branch `claude/coder3-crash-watcher-460f05`. The sha to pull is in the Lead's message (the commit that adds this file).

## Does the branch run by itself

- Yes. It is based on `survival/siege-join` `f7366b7b6` plus 8 commits of mine. It compiles alone (0 errors) and all bot runs were made on it alone.
- It lacks the laptop's climbing build. The `65752bec9` line has 45 commits this branch does not have.
- Those 45 commits touch `Move/`, `Anim/` (Mix, FreeClimb), `Playground/`, two `Core/` files and mannequin clips. So on this branch there is no free climbing, no slope climbing and none of Coder 5's ANIM-2c to ANIM-3 clips. Space is the older ledge climb (0.35 to 1.10 m) and the double-tap dive.
- A trial merge of the two lines is textually clean (no conflicts). It was not compiled and not run. Do not merge for this pass unless the Lead says so; switch branches.
- My branch changed outside `CrashWatch/` only: `Fire/WoodFire.cs`, `Fire/Tests/WoodFireTests.cs`, `FireScene/ArmfulSettings.cs`, `FireScene/Tests/ArmfulAloneTests.cs`. No scene, prefab or shared settings asset.
- Two new model files come through large-file storage: `CrashWatch/Resources/CrashWatch/CF_AmmoCase_Closed.fbx` and `CF_AmmoCase_Open.fbx`. Run `git lfs pull` if they arrive as 130-byte text files.

## How to start it

- Unity menu: GE > CrashWatch > "Play the Watcher walk (this Play only)". It opens Survival_Loop and plays with the switch on for that Play only.
- No start arguments are needed for hand play. The master switch stays OFF on disk; do not turn it on on disk.
- Everything below is on by default inside that Play: `crashOn`, `hullNight`, the axe, the 90 m no-tree zone, `patrolOn`, `standOn`.
- Off by default: `patrol2On` (the second group, 22:30) and `patrolFireRole`.
- Numbers are live in `CrashWatchSettings` (the asset in `CrashWatch/Resources/CrashWatch/`). Change them in a Play, not on disk.

## What to check with real keys, in order

1. **Wake with the rifle.** He wakes at 20:00 by a log fire. The rifle is in his hands: 45 in the magazine, 1 spare. Left mouse fires, right mouse aims, R reloads.
2. **Hands.** Press 1 (or any bar key): the rifle goes away and the slot is picked. Press the same key again: hands empty, the rifle is back. Check this feels right; no person has tried it.
3. **Take the axe.** It lies 2.2 m from the wake spot, a little right of the first view. F takes it.
4. **The patrol comes.** 45 s after the axe, or 75 s after waking. Three units appear about 69 m off, to the north-east, toward the hull's nose.
   - Heard first: one cue sound (Sound's wave cue, the legs) from their side, then the legs loop.
   - They walk past the nose and the old F6 place, then come for him from 25 m.
5. **They bite.** Let them reach him once. Each bite takes 8 health, one per 1.1 s per unit. Three units took a still bot from 100 to 43 in about 10 s.
6. **They die to the rifle.** Health 20 each; about 2 body hits.
7. **An ammo case.** Five grey-box cases: in the hold (about 20 m from the wake spot), at the tail (45 m), and three thrown ones (34 to 62 m). Tap F within 2 m: 1 magazine, and the case shows open. A second tap gives nothing.
8. **Cut a wreck piece.** Pick the axe slot, aim at a thin wreck piece of the pile, 2 swings. It becomes two sticks that stack in the arms.
9. **Feed the hull fire.** The small fire in the hull's nose is about 40 m from the wake spot; the pile of 8 thin pieces lies 6.5 m from it. F takes one piece (one at a time), Q lays it on. The rifle goes away while he carries wood.
10. **No fellable tree near.** Within 90 m of the crash there are only charred stumps, snags and flattened trunks. The axe should fell none of them.
11. **The thin stand.** Six thin dead trees (15 cm, 4 m) stand about 115 m from the wake spot (100 to 130 m from every fire). Four axe strikes fell one.
12. **Midnight.** Any unit still alive loses him and walks off. Nothing appears after 23:30.

## What is most likely to feel wrong

- **The cold.** He loses 1.4 warmth a second from the first seconds away from a fire. From full he shivers after 39 s and freezes after 52 s. The fight itself is safe only by a fire.
- **The route's fires are gone.** The plan has them pass fires F7 and F6. Since the hull night, F6 and F7 are not log fires any more. Only the small hull fire burns at the nose. Whether their shapes show in its light has not been seen by eye.
- **The cue and the legs loudness.** Both are my start values (`patrolCueVol` 0.9, `patrolHeardFullAt` 4). Nobody has listened to them.
- **Rifle and axe in a fight.** Switching is one key each way. It may feel slow or unclear; there is one line of text at the bottom of the screen when the rifle is away.
- **Carrying wood when they come.** The rifle is hidden, not slung. He must set the wood down (Q) to shoot.
- **The roof.** The hold's roof is about 4 m up. He cannot climb onto it on this branch.
- **The tail.** The Level Designer's plan has the tail fire 22 m farther out than this model. The tail case lies at the model's tail marker.
- **Old notes still true:** a fed piece can roll off on a sloping hull floor (seed 2); embers take a new piece for about 3 game hours; the blizzard starts about 23:36.

## Not tested by anyone

- No windowed play of any of this. Every check was a bot in a batch run.
- The second group on its own clock time.
- The look of the ammo cases and of the units at night.
- The merge with the climbing line.
