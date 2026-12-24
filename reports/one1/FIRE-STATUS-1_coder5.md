# FIRE-STATUS-1: the fire says whether it lasts the night

Coder 5, 12-24. Branch `survival/one-1`. Gate: `LoopTools.FireStatusGate` (Playground, real keys, windowed).

## Red lines and gaps first

1. **RED, named "count short of the real flame".** With a gap open the count said the fire holds 13.8 min. Left alone, its last flame went out after 15.7 min. That is 14% off; Systems' limit is 10%. The run before gave 8% (14.3 against 15.5). The count is short both times, so the words err to "Will not last". Not fixed. Likely cause: the count gives every piece the one wind at the fire, the live fire gives each piece its own.
2. **The gate sets the clock for the gap check.** Two logs of 20 cm burn about 46 minutes behind walls in today's code. The night is 10 minutes. So four logs last the night whatever the wind, and a gap could not flip the words. The gate moves dawn to 24.9 min away to make the flip show. Systems' "a log burns 7 minutes" is not in the code.
3. **The far-away fire rule is not repaired.** Systems' section 5a asks for the wind eat in it and for no blow-out by open wind. I did not do it. A fire he walks away from may not end when the words said.
4. **Not in the gate from Systems' 5a list:** "no extra heat" from the wind eat, "still air lasts by 30 s", "far fire within 10%". In the gate: full walls, and strong wind against the game (line 1 above).
5. **The flip after a wall change takes 2.5 to 2.7 s.** Systems asked for one second. Shelter is cached two seconds per cell.
6. **The Playground has no wind rule and no running clock.** The gate switches both on. The walls are gate boxes, not built pieces.
7. **The words sit outside the one HUD**, as a plain label under the crosshair. UI's look is not applied.
8. **The count ignores** snow falling on the fire, melt, and wood that rolls off. It counts wood only, no coal.
9. **"Tonight's wind" equals the wind now.** In the world the wind rises through the night. Until a forecast feeds the input, a calm dusk may say "Lasts" and be wrong later.
11. **No fire that said "Lasts the night" was left to burn to dawn.** That is Systems' test in 5a. The gate left only the "Will not last" fire alone. Owed.
12. **The words are on none of the three stills.** The still camera does not draw the fire's screen layer. The gate reads the words from the label itself. Owed: stills with the words.
13. **Stills 2 and 3 are taken under the gate's forced clock** (dawn moved to 24.9 min away). The stills do not say so.
14. **The same logs give 0.9 min in one row and 46 min in another.** All logs are 20 cm thick and 1.0 m long. At dusk two logs had caught only 23 s before, in an open wind of 4.8 m/s at the fire. The count runs to the last flame, and there the flame goes out after 0.9 min with wood left (2.2 min behind walls). Later four logs, well alight behind walls, flame for 46 min. Corrected after the Checker: wind does not explain it. Behind walls at 0.1 m/s the same two logs still hold only 2.2 min in the count. So the short time comes from the logs being only just caught, or from the count itself. I do not know which. Owed: let one such fire burn to the end and compare.
10. The third answer ("Lasts the night if you feed it") is not built, as told.

## What the director would see

He walks to a fire, within 4.5 m, and looks at it. Under the crosshair it says "Lasts the night" or "Will not last the night". He looks away or steps back and the words go. No key. He lays two more logs on and the words change within a moment. He takes a wall away upwind and they turn back in about 3 seconds.

Stills: `reports/loop/firestatus_1_wood_at_dusk.png`, `firestatus_2_fed_again_walls.png`, `firestatus_3_gap_opened.png`.

## How it counts

It copies the fire's wood and runs the game's own fire rule forward on the copy, with the wind at the fire, to the last flame. Dawn later than the last flame means "Will not last". It spreads the work over frames, 3 ms a frame at most. A count for this fire took 192 ms in all at 1 s steps. The steps of 0.1 s, 0.5 s and 1 s agree within 3 s (2783, 2782, 2780 s).

It counts again when he first looks, when wood is put on or taken off, when the wind at the fire changes by 0.25 m/s, and once a second while the words show. "Will not last" turns to "Lasts" only when the flame reaches 15 s past dawn. It turns back as soon as it falls short. That is Systems' rule against flicker.

By heat instead of flame the count is 59% off (glowing embers hold heat long). So the flame is the measure.

## The gate (run m1, 24 lines, 23 ok, 1 red)

| Check | Result |
|---|---|
| Looking away, or from 8.4 m | no words |
| Two logs at dusk, open, wind 6 m/s | "Will not last the night" (holds 0.9 min, dawn in 10) |
| Two walls set upwind | wind at the fire 5.3 to 0.1 m/s; still "Will not last" (2.2 min) |
| Two more logs, behind the walls | counted again at once; "Lasts the night" (25.1 min counted, dawn in 24.9 by the gate's clock) |
| Upwind wall taken away | "Will not last the night" after 2.5 s (holds 14.0 min) |
| Wall set again | "Lasts the night" after 2.7 s |
| Full walls (Systems) | no wind at the fire gives 2916 s whatever the open wind |
| Tonight's wind given as 15 m/s | the count took 15 x the 2% the walls let in; given back, it is the wind now |
| Same fire, no walls | flames 13.3 min at 6 m/s, 7.5 min at 15 m/s |
| Count against the real flame | 13.8 said, 15.7 real: **14% off, RED** |
| Words against the truth at dawn | "Will not last"; the fire was out before dawn |

## Live settings (`FireLastSettings` on the fire rig)

Close 4.5 m, looking within 12 deg, out after 20 s with no flame, yes from 15 s past dawn, recount 1 s, 3 ms a frame, count step 1 s, wind step 0.25 m/s, the two lines of words. `TonightWindMs` is the one input for a forecast; empty means the wind now.

## Files

`FireScene/WoodFireLast.cs` (new), one line in `FireScene/WoodFireRig.cs`, `Loop/Editor/FireStatusGate.cs` (new).

## The gate's own lines

`reports/one1/FIRE-STATUS-1_gate_lines.txt` (run m1, 12-24).

## After the Checker's send-back (12-24)

Owed, all need a Unity run and wait for the Lead to release the PC: a "Lasts the night" fire left to dawn; stills with the words and the forced clock written on them; the far-fire repair; the count's 14%.

Two more owed, from the Checker's second check: one two-log fire behind walls left to its end, against the count's 2.2 min; and the 2.5 to 2.7 s after a wall change, where Systems asks for one second: a repair, or Systems' yes.
