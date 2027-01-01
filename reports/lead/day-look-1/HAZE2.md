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
