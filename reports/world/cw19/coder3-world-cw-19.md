# WORLD-CW-19: the climbing line merged into the crash branch; fed wood lands on the fire

Coder 3, 12-23. Branch `claude/coder3-crash-watcher-460f05`. Master switch still OFF. The laptop was not touched.
Bot facts: `reports/world/crash-watcher/` (`facts12drops_*`, `facts12worked_patrol_*`, `facts19*`, `facts20_*`, `facts21_*`).

## Gaps first

1. **The words can still be wrong.** The game says "on the fire" when the crosshair is within 1.6 m of a fire. My rule lays the piece on the wood only within 0.8 m, or when he looks within 0.4 m of hot wood. Between the two, the piece falls beside the fire and the words are false. The words are in `FireScene/WoodFireHold.cs`, not mine.
2. **The fix is only in the crash world, only for wood set down one piece at a time, and the holding in place only for the hull fire and wood he laid.** A thin-wood fire on a slope elsewhere still creeps downhill.
3. **A piece is put on the fire by rule, not by physics.** It goes from the hand to the fire at once. Nobody has looked at it: bots measured where it lies, not how it looks.
4. **The lay does not check hull walls.** An end of a 1.1 m lath could poke into one.
5. **Space no longer dodges on a double tap.** It jumps. Only Left Ctrl dodges now. This comes with the climbing line.
6. **His feet still pass through flame on some trips.** Known, left as it is.
7. One bot night per seed (two on seed 2). Bots prove no bugs, not balance.

## 1. The merge

- Merged in turn: `6b90ad184`, `6bd59f1e1`, `52116f743`, then `c48cb579a` (Coder 6, with Coder 5's `85f9b7b0d` and the stamina line).
- **Conflicts: none, in any of the four.** Nothing in `CrashWatch/` was touched by them.
- **A later merge should be easy.** The newest one changed only `Anim/`, `Playground/` and two walk clips. `main` is different: a dry run gave 3 conflicts, all in documents.

## 2. Does the crash start still use the OLD body?

**Yes, on all three seeds.** No part of the new body is in the scene. The new body, the climber and the stamina line are only started in the Playground.

## 3. What the merge changed in the crash world

From shared code, not from `CrashWatch/`:
- Space with nothing to climb is now a jump: 0.51 m high.
- The double-tap dodge is gone (gap 5).
- He can climb with his hands from 42 degrees: slower over the map, and across or down costs half the stamina.
- The camera looks ahead in a fall, and sits above and behind the shoulder when a wall is nearer than 1.5 m.
- When he hangs on an edge, a fall is measured from there.

Nights, fights, fires and warmth did not get worse.

## 4. The old fault: fed wood did not land on the fire

There were two causes.

1. **The hand let the lath go 3 cm above the bare floor beside the fire.** The hull floor falls up to 43 cm per metre, so the round lath rolled 60 to 140 cm away.
   Now it is laid along the floor across the hot wood, with its ends away from his feet.
2. **The whole fire crept downhill.** Each time a thin lath burned thinner, the shared rest rule woke it and it slid a little. By 04:00 on seed 2 the fire was 1 m from where he feeds it.
   Now the hull fire's wood stays where it lies and only sinks as it burns.

One switch turns both off: `feedLays`. The numbers are live settings.

Results on the last merge (`778901e77`): compile 0 errors, 0 exceptions in every run.

| Check | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Set-downs that ended on the fire | 30 of 30, twice | 30 of 30 | 30 of 30 |
| Night with patrol, wood fed on the fire | 5 of 5 | 5 of 5, twice | 5 of 5 |
| Lowest warmth / health that night | 93 / 99 | 95 / 99 | 93 / 99 |
| Patrol fight, he shoots at once | pass, health 100 | pass, health 100 | pass, health 100 |
| Fires end on their hour (within 20 game minutes) | pass | pass | pass |
| Old body, jump, no double-tap dodge | pass | pass | pass |

Patrol when he waits (seed 1 only): first bite at 40.5 s, lowest health 43, all three killed.

## 5. The first step to the new body, on this branch (five lines)

1. **Small in code, medium with proof:** one new component, one assembly file and one asset, off by default, in `Anim/Mix/OneWorld/`. It is Coder 6's to write.
2. **Same edits as the audit says:** ledge finding and `WorldPen` must ignore the keep-out capsule. My rig already skips it.
3. **More than the audit says: the rifle cannot wait.** The crash start now gives him a rifle and a patrol. `LoopGun` holds the rifle by the old body's hand, so with the old body off it would float.
4. **Not handled yet:** a patrol bite while he climbs, F searches staying live on the wall, and fall damage on ordinary climb-downs of 1.5 to 3 m.
5. **Ask the director first:** on the new body, slopes from 42 degrees become real climbs. The switch exists.
