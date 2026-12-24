# FOOT-PRINTS-1: his feet press prints again, and his own trail packs down

Coder 5, 25 December. Branch `survival/foot-prints-1`, cut from `survival/sleeper-1` at `5db476ec6`, with the office's ground fix `129d2f449` picked on top.

## Weak points first

1. **Pass 2 and pass 4 are slower than pass 1.** Middle 20 m: pass 1 at 1.85 m/s, pass 2 at 1.52, pass 3 at 1.96, pass 4 at 1.61. Each way gets faster on its second go (1.85 to 1.96 one way, 1.52 to 1.61 the other). I think one way is uphill, but I did not measure the slope, so that is not proved.
2. **The gain is small, and that is the old rule.** The walk reads the snow under the width of both feet. A print is only as wide as a sole, so most of what it reads beside the prints is still untouched snow. Read by the walk: 20.0 cm on pass 1, 17.1, 14.0 and 11.8 cm on the next three. The loose snow on the line's middle falls much faster (20.0, 9.3, 4.4, 2.3, 1.3 cm). I changed no number. If the director wants his trail to help sooner, that is a number for him, not a fault.
3. **A track's soft edge loses its mark when the ground comes back or a save is loaded.** Of 156 places read across the line, 25 were soft edge before and 0 after: they come back reading as trail. This is in `Core/SnowPrints.cs`, it is older than this job, and Coder 2's fix for it waits on this branch. The gate prints it as a named line and does not go red on it. That line can never go red, so it must become a real check in the same commit as Coder 2's fix (the Checker's note). I did not touch that file.
4. **After a load he stands where he woke, not where he saved** (12.1 m away in the gate). That is the crash world's own rule on a load, not mine. The gate prints it and does not check it.
5. **The gate runs at a forced 30 frames a second.** A landing is found from how far the toe moved in one frame, so slow or uneven frames are not tested.
6. **The cost per frame of the prints was not measured.** Snow within 12 m of him is redrawn in the frame it changes.
7. **I did not run the gate with the feet taken out**, so "red when no print is pressed" is proved only by reading the check, not by a red run.
8. **One seed, one line, daylight, rifle in his hands.** Not tried: running, crouching, carrying wood, deep snow, a slope.
9. **The two landing speeds are the new body's own settings** (45% of his speed, or 0.35 m/s; the same numbers the old body has). Every print size is read from the old body's own component in the scene.
10. **No other gate was re-run on this branch.** The change touches no file another gate reads, but it changes the snow those gates walk on, and so his speed in them. The other crash-world gates should run on it before the director plays; who runs them is the Lead's call.

## What the director sees

Behind him in the snow there are footprints again, joined by a shallow drag line. Walk the same way back and forth and the prints join into a trodden path that gets deeper on every pass. It gets wider up to the third pass (10, 16, 20 cm) and stays 20 cm on the fourth. Stills, same camera: `trail_world_after_pass_1.png` (he is the grey figure at the far end of the line) and `trail_world_after_pass_4.png` (he is behind the camera).

## What the old body did (the Lead's question)

It already packed step by step. One pass presses 55% of the loose snow that is left, down to 40% of its thickness. The same walker presses the same point again only after 4 s. So each pass packs further, and the floor is where no loose snow is left (20 cm of loose snow ends as 8 cm of packed snow). That code is in the mover and never stopped running. I added no packing rule and no new number.

What was lost was only the prints. The walk reads a trail only where a print was pressed, so with no prints his packed trail read as untouched snow.

## How it was lost

- My commit `87201f96e` (24 December, SLEEPER-1) put the new body into the crash world and switched the old body off. The old body was the only thing that pressed prints there.
- No gate caught it: the only gate that counts prints (`Night1HardGate`) runs the old night scene with the old body, and no crash-world gate counted a print.

## What changed

- New `Loop/WorldFeet.cs`: watches the new body's two feet; a foot that lands presses the old body's sole print and drag line, down to where he stands.
- `Loop/WorldPlayer.cs`: one line adds it to the one player.
- New `Loop/Editor/TrailWorldGate.cs`: the gate below.
- `Core/SnowPrints.cs` and the saved page: **not changed.**

## The gate (passes, 0 errors; lines in `trail_world_gate_lines.txt`)

He walks the same 30 m line four times by real keys, 12 m from where he woke.

| | pass 1 | pass 2 | pass 3 | pass 4 |
|---|---|---|---|---|
| prints pressed / feet landed | 32 / 32 | 31 / 31 | 32 / 33 | 17 / 32 (22 and 23 in the two runs before) |
| loose snow on the line after it, cm (20.0 before) | 9.3 | 4.4 | 2.3 | 1.3 |
| the snow top fell, cm | 6.4 | 9.3 | 10.6 | 11.2 |
| trodden width, cm | 10 | 16 | 20 | 20 |
| middle 20 m, m/s | 1.85 | 1.52 | 1.96 | 1.61 |

On pass 4 fewer prints are pressed because under some landings less than 1 cm of loose snow is left (the scene's own least).

Red if: a pass presses no print; the loose snow does not fall from one pass to the next (until under 1 cm is left); pass 3 is not faster than pass 1; the prints or the packed path read differently after the ground left and came back (he is put 910 m away and back); or after a save and a load. 181 readings each time, 0 differ. That is about the prints as they are kept. The walk reads a slightly wider path after the ground comes back or a save loads, because the soft edges come back as trail (weak point 3).

The first run was red on the last two checks (`trail_world_gate_lines_first_run_red.txt`). The cause was weak point 3: my readings counted a soft edge as "no print". The gate now reads the kept print itself and reports the soft edges on their own line.
