# SNOW-LOOK-2 pass 3b: coarse grain, faint blue shade, broken lumps (Coder 7, 1 Jan 2027)

Answers two Lead messages: the addendum with the director's second reference ("The snow should have grainny noise and faint blue shadow around", the snowboard game under a flat sky) and the three corrections on pass 3 (hollows grey, lumps too even, ripple lines).
Same switch, `look.snow_relief` (OFF by default, OFF = today). No new switch, no new texture file. All stills from the play camera, opened and judged by me.

## Weak points first

1. **Our snow is far darker than his reference, and that is the approved look, not this pass.** Beside the reference (`pass3b_beside_game_ref.png`) today's white day ground is a light grey (about 166 of 255); the game's snow is near 240. The grain and the blue shade now read like his, the whiteness does not. Making the ground whiter is a change to the approved white day (DayLook's), so it was not touched. Say if he wants it proposed as a lever.
2. **Thin dark curved lines still show in the forest midfield and by the fire.** The first try of the blue shade drew closed loops round every lump (like contour lines); that is removed, the shade now sits on the upwind face only. But that face is narrow, so far off it reads as a thin dark stroke, and by firelight (`pass3b_night_fire.png`) the strokes look blocky. Softer wide shade needs the lump height kept in a texture and blurred, or real height.
3. **Churned clods are only at the lip of his own tracks**, as small light and dark cells. They are not seen in any still here (no trail in the shots) and are not real clods with shape. The reference's clods are geometry. UNVERIFIED in a picture.
4. **Blue shade under his body is not added.** The ground does not know where he stands unless a hook gives it; trunks have it already (the wells). Hook ask below.
5. **With every snow switch on the ground is about 5% darker in red and equal in blue** (measured on the stills: today 168/170/171, all on 159/164/172). Relief alone: 163/167/171 against 166/168/170. So not grey overall, a little blue overall. The guard says faint: one number (the shade tint) turns it down.
6. **It is still shading, not height** (as pass 3). Hook ask below.
7. Grain size and strengths are by eye against his picture, UNVERIFIED against measured snow. Laptop cost unmeasured.

## What changed, with the real fact beside each

- **Coarse grain in the colour and in the slope.** Two sizes of cell, 1.6 cm and 3.6 cm: one in five a little lighter, one in four a little darker and cooler. *Real fact: old settled snow is a bed of coarse grains and small clods; each small face turned to the sky is brighter than the pit beside it. Under a flat sky the slope shows nothing, so the speckle must be in the colour.* Each size fades out just before its cells get smaller than a pixel, so it cannot shimmer: on a 1080p picture the fine one holds to about 12 m, the coarse one past 25 m.
- **Blue, not grey.** All shade on snow with the switch on is tinted to lose red and keep blue (colour times 1 - shade x (1.2, 1.0, 0.6)), and an even lift of 3.5% brings the average back. *Real fact: light that went into snow and came out has lost red, so shade on snow is blue-grey.*
- **Broken lump field.** Three sizes of lump (about 5 m, 2.4 m, 0.85 m long), each in its own patches, with smooth bare stretches between; the upwind face cut 2.4 times steeper than the tail. *Real fact: wind-carved snow has a sharp undercut face to the wind and a long tail downwind, and lies in fields with smooth slab between.*
- **Pass 2's wind ripples are removed** from the shader (the curved lines at his feet).
- **Clods at the lip of tracks** (see weak point 3).

## Proof

- `pass3b_beside_game_ref.png`: his reference | today | every snow switch, same size.
- `pass3b_white_day_open.png`: white day, today | relief alone.
- `pass3b_white_day_forest_all.png`: white day forest, today | every snow switch.
- `pass3b_feet.png`: camera lower at his feet, today | every snow switch.
- `pass3b_relief_960.png`: today | all, the pair 960 px wide. Grain and blue shade still plain.
- `pass3b_night_fire.png`: night by the fire, today | all. The lumps now show in firelight; see weak point 2.
- `pass3b_clear_12_and_22_beside_ref.png`: his first reference | clear noon today | sun path 12 degrees + relief; below: sun at 22 degrees | 12 degrees + every snow switch. At 12 degrees the shadows run twice as long; the grain and crests catch the sun. No warm sky as in his photo: that is the sky work still open in DAY-LOOK-1.

## Cost (home PC, 1920x1080, median of 6 rounds of 30 draws)

| | today | every snow switch |
|---|---|---|
| white day, forest | 5.733 ms | 6.740 ms |
| night by the fire | 6.116 ms | 6.950 ms |

About 1 ms a draw for all of it, on the graphics card. One other team's editor was open at the start of the run and none at the end of the cost part, so NOT cleanly alone. Relief alone was not timed again in this run (pass 3: under 0.2 ms, inside the noise).

## Checks

Bench PASS, 0 errors: every switch off at the start, no look object; switches off again: no look object, 0 bench materials, 0 snow windows. The bench's today pictures differ between two runs only by falling flakes (about 1,200 px).

## Hook asks (for the Lead to pass on)

- **Ground's owner: real height near the camera.** The ground mesh is a 0.5 m grid; a 0.3 m lump needs about 0.1 m within 15 m of the camera (finer rings near him, or tessellation), and the snow height function must be one shared rule so feet, tracks and the mesh agree. Until then the lumps are light only and the outline against boots and trunks stays flat.
- **Player's owner: his feet on the ground.** One global each frame with his position (and each co-op player's, up to 4) so the snow can lay a soft blue shade under a body. World state, no per-player look.
