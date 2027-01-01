# DAY-LOOK-1: ground wind under the low hazy sun (Coder 7, 1 Jan 2027)

The director: "wind blow loose snow up from the ground". Judged on the final set (snow 3d + haze + rays + soft edge + colour step 2), wind held by the bench at 0, 7 and 14 m/s, three views on sunlit ground.

## Weak points first
- IT BARELY MOVES. In the clips the layer drifts, but frame to frame the picture changes very little (under 1 grey step in 255 on average). It reads as a steady pale layer with lanes of light in it, not as snow streaming past. The streamers are too soft and too slow to carry the motion. This is the main fault and it is not fixed.
- NOTHING IS BLOWN UP. The layer lies 12 to 40 cm over the ground. There are no plumes off drift crests, no snow smoking off the tree feet. His words ask for snow lifted up; this is only a running ground layer.
- A FRESH WIND (7 m/s) SHOWS ALMOST NOTHING. Only the gale reads.
- At a gale the ground itself goes flat and pale: the bumps, lines and long shadows are half hidden. True in nature (blown snow hides the surface), but it costs the look he just accepted.
- One thin bright upright line shows between two shadow lanes in the gale still toward the sun (a gap one pixel wide in the shadow map). Not fixed.
- Cost not measured (another editor ran beside mine).

## What is new
Under `look.day_haze` the blown snow (`look.snow_blown`) is now lit by the low sun: bright and warm when you look toward the sun through it, dark and blue where a trunk's shadow crosses it. So in a gale the trunks throw lanes of light and shade low over the ground, fanning from the sun. With the haze off nothing changes (bench PASS, 0 errors, switches off = today).
Real fact: blown snow is a thin cloud of ice grains. Grains throw light mostly onward, so the cloud glows when the sun is behind it and is dull when the sun is behind you.

## Pictures (on disk in reports/lead/day-look-1/haze/, not in git)
Phone: `phone4_wind_1_calm.png`, `phone4_wind_2_strong.png` (toward the sun). Spare, away from the sun: `phone4_wind_away_1_calm.png`, `phone4_wind_away_2_strong.png`.
Clips, 6 s, camera standing: `wind_strong_toward_sun.webp`, `wind_strong_away.webp`, `wind_fresh_toward_sun.webp`.

## What I would do next, if he wants more
1. Sharper, faster streamers so the motion reads (rows, small).
2. Plumes off crests and tree feet: snow lifted a metre and carried off. That is a new layer (more draws), not a row.
