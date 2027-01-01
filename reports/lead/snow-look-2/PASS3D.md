# SNOW-LOOK-2 pass 3d (Coder 7, 1 Jan 2027)

The director on 3c: "I want the bump higher, and can we combine the old squeaky line too? ... it's just that it repeat."

## Weak points first
- The lines read as thin curved pencil lines, like contour lines on a map. That is what 3b had; it is not a photo of wind-cut snow. They wander and loop in places; they do not yet look like straight-ish wind-cut edges all facing one way.
- A line sits on the upwind flank of the two big bump sizes, but under the flat white light you cannot see that it is an edge: it looks drawn on. Under a low sun it should read better (not shown yet; comes with the hazy sun stills).
- Near his feet the grain still looks hatched at a low angle (as in 3c, untouched).
- Cost is NOT measured clean. Another team's editor started during my timing run. Disturbed numbers: today 6.87 ms, every snow switch 7.89 ms a draw (+1.0), and that was before I added a third line cut. Clean number owed.
- Bumps at x2 make the blue wells darker too: the midfield is a little greyer on average than 3c.

## What changed
- `SnowLook.BumpAmt` (new row): the bumps' strength alone. 1 = pass 3c, now 2. Grain and the whiter step do not follow it.
- `SnowLook.LineAmt` (new row): the drift lines. 0 = none (3c), now 1.
- Lines: cut from the same bent, turned noise field as the bumps (3c's rule), at three heights that drift from place to place. Only on flanks that face the wind, fading where the flank turns away: soft ends, no closed rings by rule (a few near-rings still happen). No steps: the field is smooth.
- Real fact for the lever: wind-packed snow breaks off at the upwind side of a drift in a small sharp lip a few cm high, with a thin shadow under it. That lip is the line.
- Kept from 3c: whiter lit snow, grain faint in light and stronger in shade.
- Switches off = picture as before (bench check passes, 0 errors).

## Pictures (on disk, not in git)
For the director's phone, one view each, 1920 wide:
- `phone_3d_forest_1_pass3c.png` and `phone_3d_forest_2_pass3d.png`: forest midfield, 3c against 3d.
- `phone_3d_wide_no_repeat.png`: wide view from 6 m up, nothing repeats. (`phone_3d_wide_low.png`: the same ground from 4 m.)
Sheets for the Lead, six sets each (today, 3c, 3c bumps + lines, x2 without lines, 3d, x3 + lines):
- `pass3d_gs1.png` forest, `pass3d_gs3.png` at his feet, `pass3d_go.png` open, `pass3d_wide.png`, `pass3d_wide2.png`.

## Also in this commit, not yet reported
Hazy sun second pass in progress (smeared rays, soft shadow edge by distance, warm snow in two steps, the ridge test). All behind look.day_haze and look.day_colour, off by default.
