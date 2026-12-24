# ENV-1: sounds the ice needs

Coder (raider), 23 Dec 2026, for Sound. All played today are stand-ins. Lengths are requests, not measured needs.

**The one rule:** he must hear the difference between "careful" (creak) and "get off now" (crack) with his eyes shut, at night, in wind.

| # | Name (file) | When it plays | How often | Length | What it should say | Stand-in now | Takes |
|---|---|---|---|---|---|---|---|
| 1 | `ice_creak` | A patch carries 90 to 100% of what it holds | Every 1.7 s at 90%, every 0.8 s near 100%. Louder as it nears 100% | 0.5 to 0.8 s | A low, slow groan from under him. A warning, no sharp edge | `wood_crack` at pitch 0.42 to 0.55 | 4 |
| 2 | `ice_crack` | A patch goes over 100% | Once. The hole comes 1.2 s later unless the weight leaves | Sharp start; all done within 1.0 s | A gunshot-sharp crack that runs away from him | `ice_crack_big` at pitch 1.2 | 3 |
| 3 | `ice_crack_run` | The cracked weight walks on: the cracks follow it | Every 1.3 m it moves | 0.3 to 0.5 s | A small, quick piece of number 2 | `ice_crack_big` at pitch 1.4, volume 0.7 | 3 |
| 4 | `ice_break` | The hole opens (weight, axe, blast or fire) | Once a hole, up to 36 m2 | 1.2 to 1.8 s | Heavy plates giving way, with water under them | `ice_crack_big` at pitch 0.78 | 3 |
| 5 | `splash_big` | With number 4, and when a sled or crawler goes in | Once | 0.8 to 1.5 s | A man-size body into deep cold water | `log_drop_snow` at pitch 0.6 to 0.7 | 3 |
| 6 | `splash_small` | A small machine falls in and dies | At most 3 in one frame, up to 19 in a few seconds | 0.4 to 0.8 s | A small metal body in water, then its power dying | `log_drop_snow` at pitch 1.1, volume 0.6 | 4 |
| 7 | `wade_step` | He walks in water over 0.3 m deep | Each step | 0.3 to 0.5 s | Legs pushing slow water | **Nothing plays** | 5 |
| 8 | `wade_step_heavy` | A breaker wades (35% of its walk) | Each step | 0.6 to 0.9 s | The same, with tons behind it | `breaker_step`, as on land | 3 |
| 9 | `climb_out` | He pulls himself onto the ice | Once, at the start of the climb | 0.8 to 1.2 s | Water pouring off him, wet cloth on ice | **Nothing of its own** | 2 |
| 10 | `ice_hiss` | A fire has thawed two thirds of the ice under it | Loop, about 4 minutes, until the hole | Loop of 4 to 6 s | Wet hiss and steam. A warning that the fire will drop in | Only the wet wood's own hiss | 1 |

## Notes
- **Format:** mono, dry (the game places it in 3D), no long tail. Numbers 1 to 6 start on the first sample: the picture changes in the same frame.
- **Most important:** 1 and 2. Then 4, 5 and 7. The rest can wait.
- **Many at once:** with 20 machines on the river, numbers 1, 2, 4 and 6 overlap within two seconds. Number 2 must stay on top.
- **Numbers 7 to 10 have no trigger in the code yet.** Number 7 belongs to the one character's rig (Coder 5). I wire 8, 9 and 10 when the files exist.
