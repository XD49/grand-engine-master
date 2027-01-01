# DAY-LOOK-1: the hazy sun (look.day_haze) and more colour (look.day_colour)

Both rows are OFF by default. OFF = today in every pixel (bench check passes; stills differ only by falling flakes).
Bench run h3: PASS, 0 errors, alone on the home PC from start to end.
Pictures are in `reports/lead/day-look-1/haze/` (on disk, not in git).

## Weak points first

1. **The shafts are weak.** In today's fog they show as one bright column between the trunks next to the sun, and as streaks at sunset. From sight x2 up they almost vanish (`haze_shafts_on_off.png`: hard to tell on from off). In the walking clip they do not read as shafts. This is not yet the "God ray" he asked for.
2. **No sun disc at noon.** Only a wide pale glow. At sunset the glow is a warm column, which reads best of all the stills.
3. **The glow ignores the land.** It shows over a ridge that in truth hides the sun.
4. **The forest under the south ridge gets no sun at 12 degrees** (`haze_forest_under_ridge.png`): no shadows, only a brighter sky. Real fact: a sun 12 degrees up is hidden by any hill taller than about 1/5 of its distance. Sheet `haze_noon_12_or_22.png` shows 22 degrees beside it.
5. **At sight x4 and x12 the far hills show as flat grey shapes.** That land was never made to be seen. x2 is the most I would offer.
6. **Shadows on the snow are the strong part**, but their edges are the rig's own (not softened by me), and at x4 they stay hard far away. Real fact: in haze a far shadow fades because the air between is lit; here only the fog does that.
7. **His body turns beige with his back to the sun** (`haze_times_forest_edge.png`, row 3): the warm sun on a grey body.
8. **Clip:** I checked neighbouring frames for bands and saw none; I did not judge it in motion. Clip: `haze/haze_walk_toward_sun.webp` (untracked).
9. **Cost is from the home PC, not the laptop.**
10. Not mine, seen in the stills with everything off: a pale upright band at the left edge looking north, and a bright streak top left looking west.
11. The morning still is at 08:11, not at first light: earlier the ridge hides the sun at this spot.

## What was built

- `look.day_haze`: brings the sun path with it. Glow in the fog toward the sun (warm when low), fog cooler away from it, shafts, and the sun's shadows back at row `HazeShadow` 0.5 (white day = 0). Fog distance is not touched.
- Shafts method: **screen-space from the sun's place**, 20 depth samples per pixel in the air veil pass that already runs. Only things on screen cast. Fog slices with the shadow map were not built and not measured.
- Sight x2, x4, x12 is a bench row (`HazeVisibility`), stretched for one camera draw only. In the game it is 1.
- `look.day_colour` (the toned-down wash). Numbers moved: fog, ambient, background and air-on-snow colour times (0.93, 0.975, 1.05); sun colour times (1, 0.94, 0.82); saturation +22; contrast +8.

## Sheets

- `haze_how_much_noon.png`: THE ANSWER. Noon, 12 degrees, toward the sun: today, then hazy sun at today's fog, x2, x4, x12; second row with every snow switch.
- `haze_times_forest_edge.png`: morning, sunset, back to the sun, sun from the side; today / hazy sun / + snow / + colour.
- `haze_times_forest_under_ridge.png`, `haze_forest_under_ridge.png`, `haze_noon_12_or_22.png`, `haze_shafts_on_off.png`.
- `wash_pair_toward_sun.png`, `wash_pair_forest_north.png`: wash as today against toned down.

My view: today's fog or x2. Today's fog gives the strongest sun-in-fog; x2 gives longer shadows but loses the shafts.

## Cost (1080p, home PC, alone, ms a draw)

| set | ms | over today |
|---|---|---|
| today (twice) | 4.208 / 4.186 | |
| sun path | 4.286 | +0.09 |
| hazy sun | 4.633 | +0.43 |
| hazy sun, shafts off | 4.430 | +0.23 (shafts = 0.20) |
| more colour | 4.269 | +0.07 (inside the noise) |
| hazy sun x2 + every snow switch | 5.342 | +1.15 |
| + more colour | 5.377 | +1.18 |

## Hooks for the owners

- OneRig: day shadow strength and sun direction as its own rows (I overwrite them after it each frame).
- DayLook / weather: if the hazy sun becomes a weather, its strength and any sight change must come from the one shared weather state (co-op), not from my switch.
- Land: a "can the sun be seen from here" test, so the glow hides behind ridges.
- Ground mesh, player position: as in PASS3B.
