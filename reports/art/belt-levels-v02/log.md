# Belt levels v02 (GM round 1 fixes)

Base: Belt levels v01 (9769728b), Systems' proposal: one raised Gantry at 2.2 m clear, reached by a 1-tile bucket Hoist at each end. Blockout, Eevee. Master 1.8 m = placeholder.

## What GM asked for (round 1, NOT APPROVED) and what changed

1. **Fade = the WallFade dither on the Wall layer** (Systems 51149aa).
   - Every Gantry and Hoist object (300 objects, names in meta_v02.json `wall_layer`) is in the `Wall_layer` collection and has the custom property `layer = "Wall"`.
   - Their materials are fade copies (MF_*) with a 2 px screen-door checker that mixes Transparent with the original shader (factor WF_fac). That is a stand-in for the WallFade dither, not the shader itself.
   - The ore stays solid (it is not on the Wall layer).
   - The build view pair is re-rendered: solid (left), dither on (right). The label reads "Wall layer + WallFade dither".
2. **Names: Gantry (the raised span) and Hoist (the bucket lift tile).** The sheet and loop titles no longer say "deck", "lift" or "bridge". The code knobs belt_bridge_* keep their names (Systems' code); the sheet says so.
3. **Option C angle: 37.5 deg everywhere** (the angles now print to one decimal; option B reads 14.0 deg).

Optional, not done: pinch-point stripes on the Hoist mouths.

## Files

- belt_levels_v02.py: v01 plus the Wall layer and the dither (`fadeonly` arg re-renders only the build pair). Run time 32.5 s.
- compose_v02.py: the sheet and relabelled loops. The other stills and the loop frames are the v01 ones (unchanged geometry); only the build pair is new.
- build_solid_v02.png, build_fade_v02.png, meta_v02.json
- belt_levels_v02_sheet.png
- belt_levels_third_v02 / belt_levels_feed_v02 (.gif, .mp4): v01 frames, new titles.
- PH_Belt_levels_v02.blend stays local (not committed).
