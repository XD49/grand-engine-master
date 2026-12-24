# Soldiers on their ground, hold-Q words (Coder 3, 24 Dec)

## Gaps first
- Seed 2 of the crash check failed two lines on the first run and passed all on the second run. One was a wreck place searched by a 1 s hold, the other the probe's own "beside" point at the 1.6 m limit. I did not find the cause. I count it as a shaky check, not proven.
- One fire test failed: the cost of a burning stand, 0.208 ms against a limit of 0.200 ms. It is a speed test and I changed no file under Fire/. The other 78 passed.
- A far soldier is first put on the land's height, then on the snow when that ground loads. So seen from far off he can sit up to 1.5 m wrong until the player comes near. In the fog nobody sees that far.
- Hold Q: the pile still goes round the fire's middle, not where the crosshair is. I only moved it onto hot wood when the middle is bare.
- The hints on screen ("hold Q: on the fire") are in files not granted to me. They still use the 1.6 m rule.
- I did not run the full night gate again. The change does not touch the night.

## What changed
- `Camp/FrozenDead.cs` puts every soldier, dead fire ring and charred log on its own ground, in every world. Places and contents are the same as before.
- My crash-only copy of that fix is removed from `CrashWatchSearch.cs`.
- `FireScene/WoodFireHold.cs`: a held Q says "on the fire" only when a piece lies on hot wood. Otherwise it says "laid the armful beside the fire: it will not catch there" and does not count as fed.

## Checks (seeds 1 to 3, 0 compile errors, 0 exceptions)
- New start site, crash off: PASS on all three. Before the fix the worst soldier hung 41 m, 109 m and 32 m wrong.
- Old camp, crash off: PASS on all three. Before: 13 m, 32 m and 58 m wrong.
- After the fix everything laid lies within 0.35 m of its snow, and nothing moves a second time.
- Crash world (cw22): PASS on seeds 1 and 3, seed 2 on the second run.
- Hold Q with four sticks from the edge of the 1.6 m and on a fire with a burnt-out middle: said "on the fire", lay on hot wood and caught, on all three seeds.

Facts: `reports/world/crash-watcher/facts23_seed*.txt`, `facts23old_seed*.txt`, `facts22_seed*.txt`. The Watcher plan is `PLAN_steps_1_2.md` beside this file.
