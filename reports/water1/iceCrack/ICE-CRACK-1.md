# ICE-CRACK-1: thin ice warns, then breaks under him

Branch `survival/ice-crack-1`. Game code 88bbb87f0. Its own merge, after WATER-1 step A. All runs in batch mode, `error CS` 0.

## Limits first
- Nobody has played it, and nobody has listened to the sounds. No window run.
- Turning back at the crack is tight. The gate turns him in the same frame as the crack, once at one place on each seed, and he stays dry. On 0a32c4f33 the crack came one frame later and he got wet at the seed 2 place. A player needs longer than a frame, so there he would most likely get wet.
- At the view a game starts with, most of the cracks are behind his legs or below the picture: 19 and 20 of about 150 pieces are in it. Looking down shows them well.
- The creak is a stand-in: it is the wood crack played lower. The ice has no creak of its own.
- A round white glow lies on the water in three seed 1 stills (both crack stills and the hole). It is most likely the sun mirrored in the smooth water; not tested. This work did not add a light.
- The save keeps holes by design; saving and loading one in the game is not tested. The unit test `AHoleInTheIceComesBack` (a hole leaves the loaded land and comes back) passed on 2faa7f103, with the 14 others of its class: `tests_window_shift.xml`. The ground's code has only gained a measuring function since.
- The long walks were run on 729dfe0b8, before the mends below. They were not run again.
- The long walk gate's new last line ("run ended: ..., NOT A PASS") is written but not run.

## Decided, still owed
The approved ice rule (`SYS-ENV-1.md`) is wider than this. The order here was a warning and a crack only. Not built yet:
- Ice holds a weight. Now thickness alone decides.
- Any body counts: his pack, a log, a machine, a landing (double). Now only he does, and always the same.
- Axe, shovel and blast break it. Fire thins it.
- A hole freezes over in one night. Now it stays open for good.

## What he gets
- Under 7.5 cm the ice creaks every 0.8 s and thin lines open at his feet.
- Under 6 cm it cracks loudly and long lines run out. 1.2 s later a hole 2 m wide opens.
- If he turns back in the same frame as the crack he stays dry. If he walks on, he swims.
- He always hears a creak before the crack, also when he steps onto ice already under 6 cm.

## The numbers (all stand-ins, for the director)
| what | now | where |
|---|---|---|
| creaks under | 7.5 cm | `WaterSettings.iceWarnCm` |
| breaks under | 6 cm | `iceBreakCm` |
| crack to break | 1.2 s | `iceBreakS` |
| hole | 2 m | `iceHoleM` |
| creak every | 0.8 s | `iceCreakS` |
| on/off | on | `thinIce` |
| a creak comes this long before a crack, at least | 0.3 s | a constant in `ThinIce.cs`, not in the settings |

They have no live panel rows yet.

## Results
| gate | seed 1 | seed 2 | file |
|---|---|---|---|
| thin ice | PASS, 26 checks | PASS, 26 checks | `ice_seed1/2_88bbb87f0.txt` |
| swimming and climbing out, ice breaking | PASS, 91 | PASS, 42 | `swim_seed1/2_88bbb87f0.txt` |

FORCED in both: noon, every start place, warmth 100 at each start, no patrol, 30 frames a game second. Health is never held. Cases 5 and 6 also FORCE `thinIce` off for a time.

| at the crack | seed 1 | seed 2 |
|---|---|---|
| ice at the first creak | 7.4 cm | 6.8 cm |
| ice at the crack | 6.0 cm | 5.9 cm |
| creak to crack | 1.2 s | 0.3 s |
| crack to break | 1.2 s | 1.2 s |
| he stands inside the drawn edge | 58 cm | 46 cm |

## The mends
**1. The crack rule counted him as on ice where none was drawn.** It now ends the ice where the drawn mesh goes under the water sheet. It is a rule for every edge, nothing by hand. Only this rule changed: the collider and his walking are the same code as before. The collider ends at the drawn ice (0 to 2 cm short of it); it was not measured on 729dfe0b8. So the table is how far the rule counted, not how far he stood.

| | 729dfe0b8 | 88bbb87f0 |
|---|---|---|
| seed 1, six edges | 23 to 27 cm past | 0 cm |
| seed 2, five edges | 24 to 27 cm past | 0 cm |
| seed 2 at (-115.7, 38.2) | 173 cm past | 0 cm |

- The 173 cm was mostly my measure. The ice there is a narrow tongue that is drawn; I had measured a smoothed height, not the mesh. The old rule was really about 33 cm past at that place.
- Every 10 cm within 45 m of the start place: no ice is drawn at 1102 points (seed 1) and 1490 (seed 2) that the old rule still counted as ice. Now it counts 0 of them, and the collider holds at 0 of them.
- What is left: his body is wider than a point. With the breaking FORCED off he can stand (not measured before the mend) with his middle 17 to 36 cm past the edge before he falls. The same is true at any edge.

**2. Silent before the crack.** FORCED onto ice already under 6 cm: a creak after 0.03 s, the crack 0.3 s after it, the break 1.2 s after that, on both seeds. So the break comes 0.3 s later there than before. (The gate prints "-1.0 cm" on that line because it reads the ice after the break.)

**3. "0 failed" but DEAD.** The long walk gate prints the check count on its own line, and the last line says how the run ended.

**Red on the way, on 0a32c4f33** (`ice_seed2_0a32c4f33.txt`, `swim_seed1_0a32c4f33.txt`):
- Seed 2, turned back at the crack and got wet: my mend made the crack one frame late. Mended in the game code.
- Seed 1, two swims ended "wading": he stood on the bank's edge, but the gate had stopped walking while a crack was still running and the ice opened beside him. The gate now walks on until the crack is over. The check itself is the same.
- Also changed in the swim gate: when he climbs out over ice he walks on 8 m, not 2 m.

## The long walks (seed 1, FORCED noon, 729dfe0b8), facts only, no verdict
| | goes round ice that would break | walks straight onto it |
|---|---|---|
| ice | 7 creaks, 1 crack, 1 break | 0 creaks, 5 cracks, 5 breaks |
| wettest | 0.00 | 0.39 |
| deepest water | 0.00 m | 0.47 m |
| stuck | 4 times, on the slope after the river | 0 |
| end | froze after 390 s, 5 m from the sleeper | froze after 245 s, 11 m from it |

- One run each. Files `walk_known/blind_729dfe0b8.txt`; their last lines still read as before mend 3.
- The 0 creaks are what mend 2 is for.

## Stills (88bbb87f0, FORCED as above)
| still | when |
|---|---|
| `ice_seed1/2_4_creak_start_view` | standing on ice in the warning band |
| `ice_seed1/2_1_crack_start_view` | 0.67 s after the crack, before the break; he let go of W |
| `ice_seed1/2_1_crack_looking_down` | 1.10 s after the crack, before the break |
| `ice_seed1/2_1_hole` | 1.5 s after the break, he swims |
| `ice_seed1/2_2_got_off` | turned back at the crack, dry |

The line drawn on the pictures is cut after its first sentence. Not on the crack stills, and also FORCED: he lets go of W at the crack.
