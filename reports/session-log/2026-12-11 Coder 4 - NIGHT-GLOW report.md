# NIGHT-GLOW: can a fire be seen at night from far? (Coder 4, 2026-12-11; measure only)

## How it was measured
- Tool: `FlameSheet -flameSet night`, on trunk fb03980b.
- Fires: Small 5 kW, Steady 14 kW, Big 30 kW.
- Views: night calm and night snowfall from 10, 20 and 40 m. Calm with a 1 m snow rise (10 m wide) placed 10 m from the fire, seen from 20 and 40 m.
- Each view was rendered at 960x540 five ways: with no fire, then all, flame only (tongues, coals, wood, sparks), firelight only, and smoke + steam only.
- `night.csv` gives, per part: the pixels brighter than the no-fire view by more than 6/255, and the peak lift.
- At 1080p, multiply the pixel counts by 4.
- Sheet: `reports/playtest/2026-12-11_flame/night_glow/night_glow_sheet.png`. Rows: size x (calm, snowfall, rise). Columns: 10 m, 20 m, 40 m, and a 3x crop of the 40 m view.

## What carries the visibility now
| | 10 m | 20 m | 40 m calm | 40 m snowfall |
|---|---|---|---|---|
| Small: flame / light / smoke px | 296 / 6756 / 12647 | 70 / 721 / 3184 | 19 / 357 / 739 | 80 / 132 / 193 |
| Steady | 3471 / 14576 / 16274 | 860 / 1533 / 4173 | 216 / 692 / 912 | 215 / 272 / 129 |
| Big | 11836 / 28264 / 22640 | 2933 / 2742 / 5953 | 736 / 1161 / 1371 | 747 / 424 / 146 |

- **The smoke is the biggest thing, in calm air, at every distance.** Its material is unlit, so its grey stands out on its own against the dark night: a pale column that glows with no light on it.
  - Real smoke at night shows only where the fire lights its underside; above that it is dark against the sky. So today's beacon is a fake one.
- **The ground light (the pool on the snow) is the brightest single spot** (peak lift about 145 of 255, at every distance). It is big at 10 m and shrinks to a small oval by 40 m.
- **The flame sprite is small**: at 40 m it is 19 px (Small) to 736 px (Big). It holds its strength best, though: a peak lift of about 100-130 even in snowfall.

## What gives out first
1. **In snowfall, the smoke goes first.**
   - At 40 m its peak lift is only 16-20 and it covers 130-190 px: lost in the fog.
   - The light pool drops by half.
   - Only the flame point is left: a small orange dot, about 2-6 px wide at 960x540.
   - Near the camera, the snowflakes (big round blobs) take more of the screen than the fire does.
2. **Behind a 1 m rise at 20 m, the ground light goes first.**
   - Light px fell from 721-2742 to 23-408, and its peak lift from about 142 to 8-37.
   - The flame tips and the smoke column still show over the rise.
3. **The rise did not hide anything at 40 m.**
   - The line of sight from 40 m passes over a rise 10 m from the fire, so the 40 m rise views match the calm ones.
   - Seen from 40 m, a rise would hide the fire only if it stood nearer the fire or the eye were lower.
4. **The "rise" pass did not stay calm.**
   - It was set to calm after the snowfall pass, but the weather showed "light wind, 2-4 m/s" with a few flakes still falling. Its numbers are near the calm ones.

## Proposal (one; FireView + Flame.shader only; not built, waits for your yes)
**Air glow:** a soft, camera-facing orange halo at flame mid-height.
- It stands for firelight scattering in the air, snow and fog: the real reason a fire reads from far on a snowy night.
- Its strength and size follow sqrt(kW).
- Its size grows and its peak falls as snowfall or fog thickens. In clear calm air it is small.
- It keeps a minimum on-screen size of about 6-8 px, so a Big fire stays a soft dot at 40 m in snowfall.
- It depth-tests against the ground, so a rise hides its lower half.
- Cost (estimated, not measured):
  - One quad and one additive draw per fire.
  - About 0.005 ms of CPU a fire in FireView.Show, 0 bytes allocated.
  - A small amount of overdraw near the fire at 10 m.

**Cons:**
- It is a stand-in effect. Made too strong it would make the fire a lighthouse, against the "night is scary" mood.
- It would need its own Lab-style tuning against the day and blizzard looks.
- It does not fix the self-lit smoke. Darkening the smoke's top at night (to make it real) would REMOVE today's main calm-night beacon. That is a separate call for you.
