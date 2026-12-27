# ICE-CRACK-1: thin ice warns, then breaks under him

DRAFT: the stills and their times come from the run on 0e66f5ebb (gate change only), still to be added.

Branch `survival/ice-crack-1`. Game code 729dfe0b8. All runs in batch mode, `error CS` 0. Its own merge, after WATER-1 step A.

## What he gets
- Under 7.5 cm the ice creaks every 0.8 s and thin lines open at his feet.
- Under 6 cm it cracks loudly and long lines run out. 1.2 s later a hole 2 m wide opens.
- If he turns back at the crack he stays dry. If he does not, he swims.
- The hole stays. The save keeps it by design (saving and loading a hole: not tested).

## The numbers (all stand-ins, for the director)
| what | now | where |
|---|---|---|
| creaks under | 7.5 cm | `WaterSettings.iceWarnCm` |
| breaks under | 6 cm | `iceBreakCm` |
| crack to break | 1.2 s | `iceBreakS` |
| hole | 2 m | `iceHoleM` |
| creak every | 0.8 s | `iceCreakS` |
| on/off | on | `thinIce` |

They are read from this one place. They have no live panel rows yet.

## Results
| gate | seed 1 | seed 2 | file |
|---|---|---|---|
| thin ice | PASS | PASS | `ice_seed1/2_729dfe0b8.txt` |
| swimming and climbing out, ice breaking | PASS | PASS | `swim_seed1/2_729dfe0b8.txt` |
| long walk to sleeper 1 | he froze (below) | not run | `walk_known/blind_729dfe0b8.txt` |

FORCED in the ice and swim gates: noon, every start place, warmth 100 at each start, no patrol, 30 frames a game second. Health is never held.

## How far the ice carries him past the drawn ice
Six places a seed, from the ground's heights in 1 cm steps.

| seed | cm past the drawn edge |
|---|---|
| 1 | 23, 24, 26, 24, 25, 27 |
| 2 | 27, 24, **173**, 24, 24, 27 |

- The usual gap is about 25 cm: less than one step.
- The 173 cm edge is on seed 2 at (-115.7, 38.2): it carries to 4.10 m along and is drawn to 2.37 m. There he would walk 1.7 m on what looks like water. Not mended; found on one of twelve places, so there are others.
- At the crack he stands 58 cm (seed 1) and 60 cm (seed 2) inside the drawn edge, his feet 5 cm over the water. These are the ground's heights, not a measure of the picture.

## The long walk (cw30, seed 1), FORCED noon
| | goes round ice that would break | walks straight onto it |
|---|---|---|
| ice | 7 creaks, 1 crack, 1 break | **0 creaks**, 5 cracks, 5 breaks |
| wettest | 0.00 | 0.39 |
| deepest water | 0.00 m | 0.47 m |
| stuck | 4 times, on the slope after the river | 0 |
| end | froze after 390 s, 5 m from the sleeper | froze after 245 s, 11 m from it |

- **Neither walk reaches the sleeper alive.** The gate prints this as DEAD with 0 failed checks, so do not read it as a pass.
- Before the thin ice it arrived after 230 s with warmth 11 (2faa7f103's page numbers, one run). Each case here is one run too.
- In the straight walk the ice never creaked first: these river strips are already under 6 cm where he steps on. There his only warning is the crack, 1.2 s before the break. The Lead's order asked for a crack and then a break, so this follows it; "creak first" is true only where the ice thins slowly.
- The dry walk still froze, and it also spent about 150 s on one slope and got stuck there. So this does not show what the thin ice alone costs a player.

## Limits
- Only he breaks ice. Machines, sledges and logs do not.
- Weight is not counted: a full pack, a landing or snow on the ice change nothing.
- Holes never freeze over.
- The sounds play, but nobody has listened to them.
- Batch only; no window run.
