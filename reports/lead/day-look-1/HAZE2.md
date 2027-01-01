# DAY-LOOK-1 hazy sun, second pass (Coder 7, 1 Jan 2027)

All at today's fog (his pick A). All behind look.day_haze and look.day_colour, off by default; switches off = picture equal (bench PASS, 0 errors).

## Weak points first
- RAYS still do not fan. The new method gives several thin streaks instead of one fat column, but they stand as near-vertical bars above and below the sun, like a curtain. A real fan needs the trunks' own shadows through the air at a slant; from this low camera, with the sun near the horizon, most rays point almost straight up the screen anyway. I would ship the new method over the old one (cheaper, no single column), but I would not call it solved. Rays off is the honest fallback: `SunPath.HazeShaftMode` 0.
- SOFT EDGE eats thin shadows. Looking away from the sun the long trunk shadows read well: sharp at the foot, feathered at the far end. Looking across the light, thin trunk shadows fade almost to nothing past about 10 m. That is what a wide sun does to a thin pole, but he asked for a strong shadow. Softness is a row (`SunPath.HazeSoft`, now 0.025 m of edge per metre from the caster, at most 0.5 m); halving it is the first thing to try.
- Only the ground gets the soft edge. Shadows on bark and on his body keep the hard edge.
- COLOUR step 2 is near the limit: the sunlit snow goes clearly cream-yellow. Step 1 is faint.
- WALKING CLIP proves little: the bench walk route lies in the south ridge's shadow at 12 degrees, so it shows no sun and no shadows. A route on sunlit ground is owed.
- The sun's disc near a screen corner stretches to an oval (wide lens). Not fixed.
- COST was not measured alone: another team's editor ran beside mine the whole time. Differences below are still usable, totals are not.

## What is in
1. Rays (`HazeShaftMode` 2, `HazeRay`, `HazeRayRound`): Unity's old Sun Shafts shape. A half-size mask of open far fog, smeared three times toward the sun's place on screen, fades as the sun leaves the screen. Real fact: rays are only the lit fog between shadows; you see them when something dark stands in front of the sun.
2. Soft shadow edge by distance (`HazeSoft`, `HazeSoftMaxM`): the ground reads how far the thing that casts the shadow is, and widens the edge with it. Real fact: in fog the sun is a wide patch of light, not a point, so a shadow is sharp at the foot of a trunk and feathered at its far end. URP's own soft shadows at their widest look almost like the hard edge (on the sheet).
3. Colour in two steps (`ColourStep` 1 or 2): warm cream where the sun strikes snow and in the glow, against the blue shade. Real fact: a low sun loses its blue on the long way through the air, so its light is warm; the shade is lit only by the sky, so it stays blue.
4. Beige body: fixed. The sun's light no longer carries the full warm tint onto things facing away.
5. Glow over a ridge: fixed. The glow and the disc fade when the land hides the sun (tested: sun seen 0.00 at the ridge spot, 1.00 on open ground).

## Cost (ms a draw, NOT alone, differences only)
today 4.55 | haze without rays and soft edge +0.28 | old march +0.25 | new rays +0.09 | soft edge by distance +0.35 | URP soft about 0 | haze all on +0.66 | colour +0.07, step 2 costs the same.

## Pictures (on disk in reports/lead/day-look-1/haze/, not in git)
Phone, one view each, 1920 wide:
- Rays: `phone2_rays_1_old.png`, `phone2_rays_2_new.png` (spare: `phone2_rays_0_off.png`)
- Shadow edge: `phone2_edge_1_hard.png`, `phone2_edge_2_soft.png`
- Colour: `phone2_colour_1.png`, `phone2_colour_2.png`; away from the sun: `phone2_away_colour_1.png`, `phone2_away_colour_2.png`
- Ridge: `phone2_ridge.png`
Sheets for the Lead: `sheet2_rays_colour.png`, `sheet2_edge_away.png`, `sheet2_ridge_bumps.png` (last row: 3c bumps, 3d, x3 under the low sun). Clip: `walk2.webp` (in shadow, see above).

## Third pass (same day, after the Lead's orders)
Weak points first:
- RAYS DO NOT FAN. Tried as ordered: source = the whole glow round the sun (not all the fog), reach 1.1 screen heights, centre checked at the sun's own screen point with the sun at the left third and near the edge. Result: a soft bloom round the sun and a general brightening that washes the picture, no streaks that lean away. Cause: the trunks are upright poles and the sun sits at the horizon, so every sideways line from the sun crosses many trunks and averages out; only near-upright lines stay clear. One leaning streak shows in the walking clip where a fallen trunk crosses the sun. Rays are now OFF by default (`HazeShaftMode` 0); the glow and the shadows carry the look. A true fan would need the shadow-map march along slanted light, which only pays when the sun is higher or the trees have crowns.
- The three last small edits (rays off as the default, a bench lever `rays`, the cost list) were made after the run and are not compiled yet.
- CLEAN COST STILL OWED: another team's editor ran back to back all afternoon; there was no moment alone.
- Soft edge halved (`HazeSoft` 0.0125): across the light the thin trunk shadows now survive, fainter than the hard edge but there. Old value is the bench lever `soft2`.
- Drift lines under the low sun are hard to find at all: the long trunk shadows dominate the ground.
Pictures: `phone3_rays_1_off.png`, `phone3_rays_2_on.png` (sun at the left third); `phone3_lines_1_on.png`, `phone3_lines_2_off.png` (same sunlit view); `phone3_edge_1_hard.png`, `phone3_edge_2_soft_half.png` (across the light). Clip on sunlit ground: `walk3_sunlit.webp`.

## The director's verdict, 1 Jan (late)
"Sun at left third ray on. I like this one": rays ON is the default again (`HazeShaftMode` 2, whole-glow source, reach 1.1, as in `phone3_rays_2_on.png`); the row stays, 0 turns them off. Colour step 2 is the default (`ColourStep`), step 1 kept. Snow stays at pass 3d. Compiled and re-checked: switches off = today, pixel for pixel (difference 0 on two views), bench PASS, 0 errors. Clip of the final set on sunlit ground: `walk4_final_set.webp`. Clean cost of the final set still owed (waits for the machine).
