# LIFE-BAR HUD mock v01 (pictures only)

The approved life bar v05, composited into the STAM-1 game stills at the bottom left. The pale stamina bar is kept as a thin plain line just above it, and the key hints are moved to the right of the bar.

## Cons first
- At 160 px (the current size) the frost reads only as a white fuzz. The spikes and the ice cap are 2-4 px, so the 40 % ice front is hard to see from playing distance. At 260 px it reads.
- The paint-out is a clone fill. In s4, over the frosted screen, the cloned frost does not line up, and a soft rectangle shows behind the bar and hints.
- The bar is drawn on top of the game's frosted-screen effect. In the game that effect is drawn over the UI, so the real look in s4 may be frostier.
- I redrew the key hints in Arial 14 to look like the game's text. They are not the game's own text render.
- Stamina keeps the game's own states: pale fill, a red tint when exhausted (s3), and a dull blue for the part above the cold cap (s4). I added no ornament.
- The warmth figure in s4 is painted out.

## Frames
- s1_life_full_no_ice: life 100, cold 0, stamina 100.
- s2_ice40_160px / s2_ice40_260px: life 100, cold 40, stamina 50. These are the same frame at two bar widths.
- s3_iced_cap_life_full: life 100, cold 100 with the cap, stamina 4 (exhausted).
- s4_iced_cap_life40: life 40, cold 100 with the cap, stamina 65 with the cold cap at 65.
- life_bar_hud_v01_sheet.png: all frames at 1:1, plus bottom-left crops at 2x nearest.

Source: tools/art/life_bar_hud_v01.py (reads the v05 @2x textures and downscales with premultiplied alpha).
