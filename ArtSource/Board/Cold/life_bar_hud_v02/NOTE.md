# LIFE-BAR HUD mock v02 (pictures only)

The approved life bar v05 in the STAM-1 game stills, made tall enough to read at 1:1 720p.

## Cons first
- At 28 px the bar is 418 px wide, about a third of the screen width. That is the price of keeping v05's proportions (358 x 24, 14.9 : 1).
- It is bigger than v05's own spec. The handoff says 24 px tall at 1080p, which is 16 px at 720p; read that way, v05 would sit between v01 (10 px) and this mock, so it would not read either. If the director picks a size, the handoff numbers must change with it.
- At 22 px, crust, spikes and cap read, but the frost on the slot (fern sprigs) is down to 1 px speckle. That is why I picked 28 as the smallest size that reads.
- In s4 the old bars and the warmth figure are filled from their surroundings. Two small soft spots remain: where the figure was, and at the left end of the stamina line. The v01 rectangle is gone.
- The bar is still drawn over the game's frosted-screen effect, not under it.
- The key hints are redrawn in Arial 14, not the game's own text.

## Sizes (s2, life 100, cold 40, stamina 50)
v05 proportions are kept, scaled by height. The housing size is given; spikes add a third of the height above and below.
- size_328x22_s2_ice40: asked about 300x22.
- size_418x28_s2_ice40: asked about 360x28. **Picked.**
- size_477x32_s2_ice40: asked about 420x32.

## The four states at 418 x 28
- s1_life_full_no_ice, s2_ice40, s3_iced_cap_life_full (stamina exhausted), s4_iced_cap_life40 (stamina capped by cold at 65).
- Stamina is a 3 px plain line above the top spikes.
- life_bar_hud_v02_sheet.png: everything at 1:1, plus bottom-left crops at 2x nearest.

Source: tools/art/life_bar_hud_v02.py (pass the height as the argument: 22, 28 or 32).
