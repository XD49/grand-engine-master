# BACK HEATER (28 cm) — hand-off for the Coder

The director approved the heater, and the Lead called 28 cm with the pack panel widened and the rotor dimmed.

- **Reference:** `back_heater_v04.png`.
- **Source:** `back_heater_v04.py` (Blender, Eevee, Standard view transform); every number below comes from there.
- **Not a game asset yet:** the .blend is a mock-up built from primitives on the body A test file. The game mesh has to be modelled from these numbers, which is an Art job per our "models, not code" rule.

Sizes are in metres or cm on the back of the pack. Colours are Blender linear RGB.

## Parts (front to back, as seen from behind the player)
- **Grille:** 5 horizontal steel bars, 5 × 5 mm, 2.67 cm apart. Each spans the rotor circle as a chord.
- **Hub:** steel disc, r 1.65 cm.
- **Rotor blades:** 5 dark blades, 2.55 × 12.7 cm, 4 mm thick, 36° apart, colour (0.02,0.02,0.02).
  - Alpha 0.35 while spinning (reads as a blur).
  - Alpha 0.9 when stopped.
- **Rotor glow disc:** r 7.13 cm.
- **Divider ring:** steel torus, R 8.0 cm, tube 5 mm, between the rotor and the coil ring.
- **12 coil segments:** 4.58 × 3.31 cm, 1.6 cm deep, on a 10.56 cm radius, turned tangent to the circle.
  - Centres at 15° + 30°·i, measured from the top.
  - Seen from behind, the index runs clockwise.
  - Thin steel dividers (0.6 × 4.3 cm) sit between the segments.
- **Dark face disc:** r 12.47 cm.
- **Housing:** steel disc, r 14 cm (28 cm across), 5 cm deep.
  - Rim torus with a 1.0 cm tube.
  - Two feet, 2.5 × 5 × 3 cm, at ±12.7 cm sideways and 12.7 cm down.
- **Pack panel:** 32 × 31 × 3 cm, widened to carry the 28 cm housing.

## Materials
- **Steel:** (0.16,0.17,0.18), metallic 0.9, roughness 0.45. Not near-black.
- **Dark face:** (0.03,0.03,0.035), roughness 0.3.
- **Segment off:** (0.03,0.03,0.03), with a faint grey emission (0.7,0.72,0.75) at strength 0.07, so an empty slot still reads.
- **Segment burning, fade f from 0 to 1:**
  - Emission colour lerps from ember (1,0.13,0.02) to amber (1,0.36,0.06).
  - Strength = 0.08 + 0.92·f^1.2.
  - Base colour (0.05,0.02,0.01).
- **Rotor glow:** amber, strength 0.10 + 0.16·min(1, W/0.45). It is kept dim because the ring carries the count. No glow at W = 0.
- **Alarm red:** (0.85,0.05,0.03). On a segment, strength 0.3 + 0.6·f; on the rotor, strength 0.30.
- **Retuning in Unity:** these are Eevee values. Bloom and exposure in URP will differ, so match the board by eye. Amber must not clip to yellow.

## Warmth W (0-1) maps to the segments
- `f = W·12`, `n = floor(f)`, `frac = f − n`.
- Segments 0 … n−1 burn at full.
- Segment n is at `frac`: it fades smoothly from amber down to ember to dark before the next one starts. This gives finer than 1/12 steps.
- The rest are off.
- Draining goes from the highest lit segment back toward the top (counter-clockwise).
- **Alarm:** 0 < W ≤ 1/12, the last segment.
  - The segment and the rotor turn dull red.
  - The rotor stops (blades at alpha 0.9).
- **Empty:** W = 0. All segments are off and the rotor is dark and still.

## What must animate
- **Segment fade:** continuous from W; never stepped.
- **Rotor spin:** while W > 1/12. A speed that follows W is my suggestion. It stops at the alarm.
- **Alarm pulse:** the last segment and the rotor pulse slowly, about 1 Hz.
- **Charging at a fire:**
  - Segments fill back clockwise, each fading UP from dark to amber.
  - The rotor spins up.
  - The direction was on the board and approved with the heater. The speed is not set.

## Geometry vs shader (my recommendation)
- **Mesh:** one rigid mesh, since iron never bends, with no textures needed beyond steel. The rotor blades are a separate child that rotates.
- **Segments:** all 12 segments in one emissive material, each carrying its index 0-11 in UV2 or vertex colour. One shader computes each segment's f from W and picks amber, ember or red. This avoids 12 materials.
- **Rotor glow and alarm:** material parameters set from the same W.
- **Light:** the heater is in the world and lit by the scene (unlike the life bar). It may also cast a small, weak amber point light on the back at high W. That is my suggestion, not designed.
