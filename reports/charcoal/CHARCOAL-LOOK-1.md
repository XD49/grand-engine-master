# CHARCOAL-LOOK-1: the look run, and the plan for soot and charcoal

30 Dec 2026, Coder 6. Branch `survival/charcoal-look-1`, one gate and the look of the lumps (`FireScene/CharcoalLook.cs`) on top of the trunk 67f20c377.

**First run (laptop, 8ff0132be): failed at "the crosshair finds a lump".** The fault was the gate's: without a window the mouse cannot be locked, so the view never turned down to the lumps. Mended: it now logs what is aimed at and goes on after a fail.

**Not proven yet:** the mended gate and the new look of the lumps compile. They have not run in Unity.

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
9. **Charcoal burning** glows red with little flame, where wood flames. The heat stays 1.8 times wood's. This needs the fire's drawing, which is the office's file, so it is a request to them.
10. **Turning to charcoal** leaves the fire's black mark on the snow, with the lumps lying on it. The change itself adds no soot, and burning the lumps adds a little.

**My order:** 8 first, after the look run shows the rods. Then 7 if the soot run shows it is missing. 9 last, and only if the pictures ask for it.

## Note for the torch (`survival/torch-1` 7e015b2b5)

The small flame sign stays on while the torch burns well, in any wind. In a hard wind it can show while the torch really warms him very little. The Lead accepted this for now on 30 Dec.
