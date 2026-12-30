# CHARCOAL-LOOK-1: the look run, and the plan for soot and charcoal

30 Dec 2026, Coder 6. Branch `survival/charcoal-look-1`, one gate and the look of the lumps (`FireScene/CharcoalLook.cs`) on top of the trunk 67f20c377.

**First run (laptop, 8ff0132be): failed at "the crosshair finds a lump".** The fault was the gate's: without a window the mouse cannot be locked, so the view never turned down to the lumps. Mended: it now logs what is aimed at and goes on after a fail.

**Second run (laptop, a1c85015a): passed.** The pictures showed lumps nearly black, no shadow, a wordy sign, no picture in the pack, and flat orange lumps with tall flames.

**Third run (laptop, 2cd2fbf78): one line failed, the gate's own.** It read the sign after the HUD had cleared it; it now reads the words as drawn. The pictures: the plates under the lumps were wrong, the lumps glossy, the pack picture like stones, the night cracks washed out. By day the burning lumps are good.

**Fourth run (laptop, 31b1e4095): passed,** 16 pictures, no errors. It showed one real fault: eight lumps without the logs lost their flame within 20 s.

**This version mends that and is not proven in Unity yet.** The looks are unchanged.

## The polish pass

All numbers are stand-ins.

1. **Greys:** the dull grey 0.17 to 0.28, the ash 0.42 to 0.66, the ash share 0.25 to 0.4. Each lump is also a little lighter or darker than the next.
2. **Contact dark:** taken out. A soft one needs a see-through material in the instanced drawing, which a build may strip, so it is not cheap.
3. **Sign:** "F take charcoal" for a cold lump, no other word.
4. **Pack:** a picture of three near-black lumps with a little ash grey, drawn in code. A square shows its number from two up, as it does for wood.
5. **Burning:** bright cracks in a dark crust (`fire.charcoal_glow` 3). At night a glowing lump's crust takes a fifth of the light (`fire.charcoal_crust` 0.2), so the cracks are what shows; by day nothing changed. Flames a quarter as high as wood's (`fire.charcoal_flame` 0.25). In a fire with wood the lumps show no flame of their own. The gloss went from 0.22 to 0.04.
6. **Mended:** with the instanced drawing off a lump keeps its shape, and its pictures and material go when the rig goes.

## The heat of charcoal, a question

Ten lumps, 1.38 kg, gave 12.9 kW: 9.3 kW a kilo. The wood gave 2.0. That is 4.7 times.

- 1.8 times is meant: `fire.charcoal_heat_x`.
- 2.6 times is a side effect of `fire.charcoal_lump_cm` 6. The fire burns a thin piece faster: its life goes with thickness to the power 1.6, and (11 / 6)^1.6 = 2.64.
- So a lump gives 1.8 times the heat of its weight in wood in all, but over in 0.38 of a log's time.

**The Lead's stand-in ruling, 30 Dec:** about twice a log's power a kilo, and it burns longer.

**In this version (stand-ins):** `fire.charcoal_heat_x` 2.3 and a new row `fire.charcoal_burn_cm` 12, the thickness the fire counts for burning only. Size and weight stay. The burn thickness is `WoodPiece.LifeCm` in `Fire/WoodFire.cs`, right below `FireCm`, read only where wood burns away: twice there and in `FireScene/WoodFireAway.cs`. Both are the office's files, changed by the Lead's leave. With nothing set, every wood kind burns as before to the last bit (`FuelHeatLineTests`).

**Why the heap went out:** at first the 12 cm counted for everything. A lump then needed 1.08 kW to keep its flame, not 0.59, and took twice as long to catch.

**Gap, older than this:** a fire he walks away from (`WoodFireAway.cs`) does not read the charcoal heat row. It counts the lumps' heat as plain wood's.

| the plain tests | before (6 cm, 1.8) | this version (12 cm, 2.3) |
|---|---|---|
| power a kilo against a log | 4.7 times | 2.0 times |
| life against a log | 0.38 | 1.15 |

Alone, all alight at once, no wind, in real minutes (`fire.wood_lasts_x` 3, as in the game):

| what burns | weight | flames for | mean warmth while it flames |
|---|---|---|---|
| 7 lumps | 0.99 kg | 85 min (all seven for 50) | 1.8 kW |
| 15 lumps | 2.12 kg | 69 min | 5.0 kW |
| 2 split logs | 4.28 kg | 58 min | 4.3 kW |
| 1 split log | 2.14 kg | goes out at once | |
| the wreck's 2 branches | 0.83 kg | 7.5 min | 7.9 kW |

A small heap burns weaker and so longer: the fire slows wood that little else heats.

## The run

`HudGate.Charcoal`, for the laptop. It needs `fire.charcoal,1` in a switch file. Pictures go to the folder in `GE_CHARCOAL_OUT`.

1. Three logs burn for a minute and a half. The gate then puts them out, with wood left (forced).
2. 55 s after the last glow there must be no lump. Just after 60 s the lumps must lie there and the logs be gone.
3. He looks at a lump and presses F. It must be in the pack. One picture of the whole screen, one of the open pack.
4. Two new logs burn on the heap. The lumps must catch and lose weight. Pictures by day and by night.
5. The logs are taken away (forced). The log and one picture show what the lumps do alone. There is no pass or fail on that.

## The plan, no code yet: what the director will see

All numbers are stand-ins. Points 1 to 5 are built on `survival/soot-fire-1` and wait for their Unity run. Points 6 to 10 are not built, but for 8.

1. **A camp fire** darkens the snow round its melted hole, slowly: a little each minute, clearly black after ten.
2. **Wood burnt right through** adds its own soot where it lay, so a big fire leaves a bigger mark.
3. **A torch put down alight** leaves one small smudge, 35 cm round.
4. **A torch thrown in a fire** leaves no mark of its own. It counts as that fire's wood.
5. **New snow covers all of it** in days, as it covers the crash's soot.
6. **A torch in the hand** leaves nothing while he walks. My pick: keep it so. A black trail behind him would hide his footprints and lead back to camp by itself.
7. **A torch that burns down to the hand and is let go** leaves the same small smudge as one put down. The stub is nearly all burnt, so today's rule may give it no flame long enough. To be checked in the soot run.
8. **Charcoal lumps** were plain black rods, 12 cm thick and 20 cm long. Built now: the hauled stone's broken shape, uneven sizes, dull grey-black with a little ash grey. No new art file. Rows `fire.charcoal_grey`, `_ash_grey`, `_ash_share`, `_uneven`.
9. **Charcoal burning** glows red with little flame, where wood flames. The heat stays 1.8 times wood's. Built in the polish pass, in charcoal's own lines.
10. **Turning to charcoal** leaves the fire's black mark on the snow, with the lumps lying on it. The change itself adds no soot, and burning the lumps adds a little.

**My order:** 8 first, after the look run shows the rods. Then 7 if the soot run shows it is missing. 9 last, and only if the pictures ask for it.

## Note for the torch (`survival/torch-1` 7e015b2b5)

The small flame sign stays on while the torch burns well, in any wind. In a hard wind it can show while the torch really warms him very little. The Lead accepted this for now on 30 Dec.
