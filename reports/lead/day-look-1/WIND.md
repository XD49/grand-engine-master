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

---

# Ground wind, second delivery (1 Jan): snakes, plumes, one live wind, local winds

Weak points first.

1. **A fresh wind (7 m/s) is still thin.** It shows in motion (change 0.9 toward the sun, 1.3 to 1.4 across it) but a still picture shows little. White snow over white snow has almost no contrast; it reads where the ground is in shadow or the eye looks toward the sun.
2. **The snakes are soft patches, not thin sharp lines.** In a gale they read as bright streaming patches with clear gaps. They are not yet the hand-wide running lines of real drifting snow.
3. **The local source does not draw a clear ring.** Under the stand-in the ground goes pale and a low mist rises at the tree feet, out to three radii. It reads as "snow thrown up here", not yet as spokes running outward.
4. **The motion comes and goes with the gusts.** Every clip has moments near zero change (least 0.06 to 0.24). That is the asked-for "gusts that come and go", but a 6 s clip can catch a lull.
5. **In the blizzard the fog closes over the layer.** At the end of the turning clip the blown snow is hard to see through the game's own blizzard fog.
6. **Cost is NOT clean.** Another editor ran beside every run. Numbers below are a first reading only.
7. **Falling snow is not seen in my clips.** The clips are drawn by the bench camera; I could not confirm the game's flakes in the shot. That they read the same wind is from the code (below).
8. **Hull edges: needs a hook.** Plumes lift off bump crests and tree feet. My code does not know the wreck; plumes off its edges need the wreck to be written into the snow map or a list of edges from CrashWatch.

## What is in

- **Snakes** (SnowWindSheet): meandering ridges with puffs racing along them, in gusts about 20 m across that travel with the wind. Between gusts the ground is clear, in a gale too.
- **Plumes** (SnowWindPlume, new): ONE extra draw of 256 ribbons. Each 3 m square of ground lifts a plume at its sharpest crest or tree foot, leaning downwind, lit like the layer. Adds 1 draw, 4096 triangles.
- **The bright upright line** between shadow lanes: gone (four shadow readings 24 cm apart).
- **The pale streak in the sky** seen in the second pass: was a plume ribbon right at the lens; plumes now fade within 2.5 m of the eye.
- Real fact for the director: drifting snow starts near 4 to 5 m/s on loose snow, runs in snakes under about 10 m/s, and lifts to knee and waist height as blowing snow above that.

## Is it dynamic? (the director's question) Yes, from the code

- Direction and strength come from the ONE world wind every frame: `ForestLook.cs:82` reads `rig.Snow.WindToward` and `rig.Snow.Weather.WindMs`. The falling snow reads the same two (`Weather/Look/SnowIntensity.cs:78, :91`), the fire too.
- **Fault found and fixed:** the run of the streamers was time x speed measured from the world's zero, so a rising wind made the pattern jump and a turning wind swung it sideways. The run is now summed frame by frame and the pattern pivots on the camera.
- **Second fault fixed:** the shaders ran at the weather's speed even when the bench held a gale. This is a large part of why the first clips barely moved.
- Proof clip `wind2_turns_and_rises.webp`: the bench asks the GAME for its own weather change (mild day 1.2 m/s to blizzard 15 m/s, the game's 6 s blend) and turns the world wind 90 degrees in 10 s. Nothing of the look is held. The layer appears, strengthens and turns with it. Bench line: "the world's wind from 260 to 350 deg and from 1.2 to 15.0 m/s; the look read 15.0 m/s".
- Not "fresh to gale" as ordered: the night scene rewrites the weather's wind every frame, so the bench cannot hold 7 m/s in the real weather. The game's own change was the honest proof.
- The carved bumps (sastrugi) keep the fixed prevailing wind on purpose: they are old, hard snow.

## Local winds: the call for Coder 4

World state, a plain static list, nothing knows a player:

```csharp
using GE.Survival.Look.Forest;
var w = new SnowLook.LocalWind { RadiusM = 6f, Ms = 16f, Shape = SnowLook.WindShape.Outward };
SnowLook.LocalWinds.Add(w);        // when the searcher starts to blow
w.At = searcher.transform.position; // every frame (only x and z are used; the snow under it is found from the ground)
w.Ms = ...;                         // the wind it makes AT THE GROUND at the rim; lower it with height. 13 = a full running layer
SnowLook.LocalWinds.Remove(w);     // when it stops or is disabled
```

- Shape: almost still right under the source, strongest at the rim (one radius), fading to nothing at three radii. Added to the world wind.
- Drives the two sheets, the plumes and the pale sweep on the ground. Drawn in calm air too. The four nearest each camera are drawn.
- Only does anything while the blown-snow switch (`look.snow` blown row) is on: off = picture equal.
- `SnowLook.WindAt(place)` now includes local winds, for any code that wants the wind at a place.
- Needs a hook: the game's FALLING snow does not react to a local wind (Weather/Look/SnowIntensity is not mine).
- A blast shape is not built; the enum has one value.

## Measures (mean grey-level change between frames 0.2 s apart, standing camera)

| clip | first delivery | now |
|---|---|---|
| fresh 7 m/s, toward the sun | 0.22 | 0.23 to 0.89 (two runs; gusts) |
| gale 14 m/s, toward the sun | 0.69 | 2.31 to 2.72 |
| fresh 7 m/s, across the sun | not measured | 1.31 to 1.40 |
| gale 14 m/s, across the sun | 0.58 | 0.65 to 0.92 |
| wind turns and rises | none | 2.88 |
| local source passes | none | 2.08 to 2.34 |

Checks: bench PASS, 0 errors in the log; switches off = today, max difference 0 on two views.

## Cost, first reading only (another editor ran beside; not to be quoted)

- final set 5.93 ms a draw; with the wind held at 7 m/s 6.41; at 14 m/s 7.92. The spread of the gale reading was 6.1 to 10.6, so the true figure is open.
- The gale is dear: two sheets plus plumes fill much of the screen. A clean run decides whether the upper sheet must go on the laptop.

## Cheaper snow (task 2), first result

- Where the snow's cost goes, from one run that began alone (one other editor had opened by its end): of the snow's ~1.0 ms, the **relief (bumps and carved lines) is about 0.87**; no other lever stood out of the noise (+-0.2 ms).
- The "light" row (`light` lever): the grain is read from a small stored texture instead of being computed. Saves about 0.7 ms (5.70 to 4.99; second run 5.93 to 5.22). At walking distance I cannot tell the two pictures apart (`lt_*_full/light`, five views; mean colour within 2 steps of 255).
- That is "about half the snow's cost" on these numbers. Needs one clean run to confirm.

## Files for the phone (on disk, not in git)

`reports/lead/day-look-1/haze/`: `phone5_wind_1_gale.png`, `phone5_wind_2_turning.png`, `phone5_wind_3_local.png`; clips `wind2_fresh_toward_sun.webp`, `wind2_gale_toward_sun.webp`, `wind2_turns_and_rises.webp`, `wind2_local_source_passes.webp`.
