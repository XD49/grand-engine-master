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

---

# Ground wind, third pass (1 Jan, afternoon): WRITTEN, NOT YET COMPILED OR RUN

No Unity slot was free (the Lead's order). Everything below is code only. Nothing here is seen or measured. The first run may show shader errors.

## 1. The black bar and the flat grey sky in phone5_wind_3_local.png

- **Black bar:** a dead trunk standing about a metre from the bench camera at the view "gon". Not a fault of the wind; a bad view.
- **Flat grey sky:** "gon" looks AWAY from the sun (the sun is behind the camera), so the hazy sun and its glow are out of the picture. That is the accepted look seen from its dull side.
- **Fix:** the local-source proof, the turning-wind proof and the second set of wind stills now use the view "gothr": the sun at the left third, the one the director picked. The turning clip will still end grey: it ends in the game's own blizzard.

## 2. The downwash (local wind)

- **Hollow middle:** nothing blown inside 0.45 of the radius (was 0.2).
- **Spokes:** many thin lines pointing away from the middle (34 round the circle, long outward), with puffs racing out along them at 9 m/s. The pale even wash under them is cut to a third.
- **Rim wall (new, SnowWindRing):** a billowing band standing at the rim, 2 to 5 m high for a 6 m disc at full strength, curling outward at its top, climbing, lit like the layer. It hides 85% of what is behind it. One draw of 768 triangles for each local wind near the camera, four at most.
- Real fact: a rotor's air hits the ground and runs outward; where it meets still air it rolls up into a ring of snow. Low over loose snow this blinds the pilot (a white-out).
- Not done: the wall does not yet grow as the source comes lower. The caller sets that through `Ms` (the wind at the ground).

## 3. Fresh wind: thin sharp snakes

- At 7 m/s the snakes are now few, thin and sharp (ridge threshold 0.84 to 0.95; was 0.69 to 0.93) and brighter. They widen and join as the wind rises; the gale is as before.
- The puffs along a snake are stronger (0.1 to 1; was 0.3 to 1), so a standing eye sees them run.
- **Contrast white on white:** under the hazy sun each snake throws a thin shadow beside it, on the side away from the sun (22 cm off, lower sheet only, not inside a trunk's shadow). Risk: it may read as a drawn outline. To be judged in the first run.

## 4. Where the gale's cost goes, and the cheaper form

First reading (not clean): gale +2.0 ms a draw over the final set, fresh wind +0.5.

Where it goes, from the code:
- **Two sheets over most of the ground's pixels.** Each pixel of each sheet works out 7 noises (each about 40 sums), reads the shadow map four times and the depth once. In a gale the upper sheet is on, so the ground is paid for twice more.
- **The local-wind loop** costs almost nothing when no local wind is near.
- **The plumes** are small on screen: little.

The cheaper form, in two parts:
- **For everyone (same picture):** a sheet pixel between gusts now stops at once, before any noise. Gusts cover roughly half the ground, so roughly half the sheets' work goes.
- **On the "light" row (with the light snow):** the noise is read from the stored texture (one reading in place of 40 sums); two shadow readings in place of four; the upper sheet comes only above 9.5 m/s (was 8). Expect the gale near +0.8 to +1.0 in place of +2.0. That is my estimate, not a measure.
- Still dearer if needed: drop the upper sheet altogether on the laptop and let the plumes carry the height.

## 5. Hooks

Written in `HANDOVER.md` ("Hooks the ground wind needs"): hull edges for plumes, falling snow reacting to local winds, the searcher's call. Not built.

## Owed on the first free Unity slot

1. Compile and run (`-flParts vis,gw,lt`): errors, switches off = today, the stills and four clips, the motion measure.
2. `SnowWindRing.shader.meta` (Unity makes it on that run) into the commit.
3. The clean cost run, alone: final set, light, wind at 7 and 14, full and light.

## Third pass: FIRST RUN (g7, 1 Jan 13:55, beside Coder 3's editor, so no cost numbers)

Compiled with 0 errors, bench PASS, switches off = today's picture (max difference 0 on two views).
Motion (mean grey change over 0.2 s; second pass in brackets): fresh wind toward the sun 0.83 (0.23), fresh wind sun at the left third 2.42 (1.40),
gale toward the sun 3.30 (2.31), gale sun at left third 1.52 (0.65), turning 4.07 (2.88), local source 3.38 (2.34).

What the pictures show, weak points first:
- STILL FLAT. Everything lies on the ground; only the rim wall stands, and it is thin. This is the director's complaint and it is not answered by this pass.
- The rim wall reads as striped glass ribbons, not as a billowing wall of snow. It hides nothing. Needs body (more layers or a thicker noise) in the wind system work.
- The hollow middle does not read from the walking view: the spokes cover it.
- Fresh wind: the snakes read now, in stills too, but the thinnest ones are hairlines that look drawn (a wire lying on the snow). Toward the sun they are almost
  invisible in a still (0.83 in motion).
- The snake's shadow does not read as an outline; it is hardly seen at all.
- Spokes: read clearly as snow thrown outward. The best part of this pass.

Files (on disk, not in git): haze/phone6_wind_1_fresh.png, haze/phone6_wind_2_downwash.png, haze/wind3_fresh_30fps.webp, haze/wind3_downwash_30fps.webp,
haze/wind3_gale_toward_sun_30fps.webp, haze/wind3_turns_and_rises_30fps.webp. The clips are now 30 frames a second (every frame the bench filmed).

## WIND SYSTEM step 1: the wind field (1 Jan; the director: "too flat to the ground ... how it will react with uneven land or cliffs? ... The system should account all of that")

STATE: the C# compiled and ran (g8, 14:05, beside Coder 3's editor). The sheet shader had one broken line in that run (my edit; fixed after, NOT yet run again), so
no picture of the sheets reading the field exists yet.

What is built:
- WindField.cs: ONE world function. WindField.At(ground, windToward, x, z) gives the wind's speed factor (0.2 deep in a lee, 1 open, up to 1.5 on a crest), its
  direction bent along a steep face, a lift value (air climbing a face) and a spill value (ground dropping away downwind). From the ground's height alone. No
  camera, no player. About 14 height readings a call.
- SnowLook.WindAt(place) now answers with it (plus the local sources). SnowLook.Ground is the ground it asks.
- A drawn copy round each camera (64 x 64, 2 m, the same 128 m as the snow window), remade with the window and when the wind has turned about 10 degrees.
  Measured: 7.4 ms on the processor each time it is made; nothing per frame.
- The sheets read it: they die in a lee, thicken on a crest, their lines bend with the wind, and (step 2, first cut) they LIFT in gusts: 12 cm to knee, 40 cm to waist.
- Loose snow feeds them: read from the snow window already on the card (no new cost). Thin loose snow or a pressed trail gives less. At 1 m steps: a narrow trail is blurred.
- Plumes: none in a lee; a lip where the ground falls away always gets one, up to 4 times as high and 2.5 times as long (about 5 m up).
- LocalWind.HeightM: the rim wall is 1.5 times as high at one radius up or less, 0.4 times at three radii.

The bench spot's own land (128 m round the player): speed factor 0.20 to 1.45, 4% of the ground in a lee, the ground spans 9.5 m of height, loose snow 22.7 cm.

My lee against the cold's shelter (SnowRig.ShelterAt), five places:
| place | my lee | the cold's shelter |
| deepest lee (100, -1094) | 0.80 | 0.65 |
| fastest / most spill (128, -1070) | 0.00 | 0.28 |
| the player (70, -1108) | 0.00 | 0.00 |
| 20 m upwind (90, -1105) | 0.00 | 0.21 |
They agree where the LAND makes the shelter. They differ where TREES make it: the cold's rays hit trunks, my field knows no trunk (2 m cells). So he can stand in
a calm of the cold behind trunks and still see snow streaming past. To close it the field needs the trees (the feet map has them) or the cold asks WindAt (hook).

PROOF PLACES on the real land (seed 1, found by the bench's new part "places", within 2 km of the start; the world wind blows toward 260 deg):
- cliff: x 142 z -1032, drops 18.9 m within 10 m toward north; 40 m from the start. (Next: x 142 z -1232, 22.6 m.)
- ridge: x 62 z -1012, stands 9.5 m over the ground 20 m to each side; 100 m from the start.
- bumpy slope: x 162 z -1072, 14 degrees, lumps 1.2 m; 20 m from the start.
The world wind runs ALONG that cliff, not across it. For "wind across it" the bench turns the wind (toward north: off the top; toward south: at the face).

## WIND SYSTEM: runs g9 and g10 (1 Jan 14:18 and 14:24, each beside one other editor: NO cost numbers), and code written after them that has NOT run

Weak points first.

1. **Nothing here is a proof picture yet.** The scouting views of g9 were mostly useless: the game's own camera stands behind the player, so at the cliff it ended
   against the face. The proof views are now free side cameras (list: `wind_proof_views.txt`, twelve views, all looking between south-east and south-west so the
   accepted hazy-sun look holds). They have not been filmed: the Lead's HOLD (Coder 3's front-window check) came first.
2. **g9: the bent lines were fat curling worms.** Where the field's sideways shift changed fast across the wind, the drawn lines were pulled wide. Fixed in g10
   (the shift is smoothed over 6 m, halved, and a point's share capped at 0.6): the fresh-wind lines are thin again. Some still close into a loop; not chased yet.
3. **g10: the gale showed for about 1 second in 6.** Measured on the clips (mean grey of the lower half, every 10th frame): at 14 m/s the layer was there for
   frames 0..30 and gone for 40..170. Cause: the gust gate lets a patch through on a third of the ground, and a gale's patches pass in a second.
   The fact: a fresh wind comes in separate gusts with clear ground between; a gale hardly lets up. Written (NOT run): `GesGustK` in ForestAir.hlsl, the gate widens
   with the square of the wind's strength (a third of the ground at a fresh wind, about two thirds in a full gale). The ground, the sheets and the plumes all use it.
   `GesGust` (the old gate) is the same as before at strength 0, and every caller passes the wind's strength, so with the wind rows off nothing changes.
4. **The gale's height reads, but as one milky body.** Toward the sun the layer now rises round the figure's legs and veils them (the first time height reads),
   with light shafts through it. It is still a lifted sheet, not streamers you look between. That is the full step 2, not built.
5. **Under the downwash the lifted plumes show as round pale blobs** beside the spokes. Not fixed.

What ran clean: g9 and g10 both 0 errors, bench PASS; off = today max difference 0 on both views (g9; the 1 of g8 did not come back).

The land, read from a map the bench now draws (`land_map.png`, part `places`: 600 m, 1 m a point): the "cliff" is one escarpment, its lip along z -1030 from
x -118 to x 290, the plateau at 150 m, the foot at 95 m by z -1000: 55 m down in 30 m, about 60 degrees, steep snow and not a rock wall. What the place list
called a ridge at x 62 z -1012 is that same face. A true low ridge across the world wind lies at the start itself: x 130 z -1072, 3 m over 10 m on each side.

Written after g10, NOT compiled, NOT run (no Unity run allowed):

- **Far plumes (step 3, first part).** The same plume ribbons drawn once more over the whole 128 m window in 8 m squares, only at lips where the ground falls away
  downwind (the field's spill), from 14 m out to 55 m, each up to 8 m high and 30 m long at a full lip. One more draw of 2 560 triangles with few pixels.
  Without it nothing blew beyond 22 m, so a cliff top seen from its foot could show nothing. Rows `SnowLook.FarPlumes`, `FarLenM 12`, `FarHighM 2`.
- **Trees in the field** (`WindField.Trunks`, `TrunkShade`; switch `SnowLook.TreesIn`, OFF until seen). The fact: behind a standing trunk the wind is slack
  for some ten trunk widths and the snow it carried drops there; a stand of trunks takes the wind off the ground. Each standing trunk shades a strip 8 m
  downwind and 1.5 m to each side by its thickness over 40 cm; shades add; the wind keeps 1 - 0.35 x shade, never under a quarter. `WindAt` answers with it too.
  Weak: the strip is wider than one trunk's real wake (the field's points are 2 m apart), so this is the stand's shelter, not a single drift tail; fallen logs
  are not counted. A bench view whose name ends in `_t` turns it on.
- Bench: free side cameras for the `wp` part (`over fov` on a line), clips from a free camera, the land map.

Owed on the next slot, in this order: compile; the twelve proof views; judge the gust change and the far plumes; then the phone pictures and 30 fps clips.

## WIND SYSTEM: run g11 (1 Jan 15:09 to 15:15, beside Coder 3's editor: NO cost numbers). The proof views FAILED as proofs

Compiled first try, 0 errors, bench PASS, off = today max difference 0. Sheets (on disk, not in git): `haze/wind_g11_proofs_1.jpg`, `haze/wind_g11_proofs_2.jpg`.

What is better: **the gale no longer pulses.** Mean grey of the lower half every 10th frame at 14 m/s: 183 to 206 through the whole clip (clear ground is 163;
g10 had 1 second up, 5 seconds gone). The far plumes and the trees' shade compiled and ran; neither can be judged from these views.

What is wrong, worst first:
1. **Lifted sheets look like plastic film.** Seen from the side in a gale the raised layer is a glassy skin with hard fold lines; over a sharp bump it makes
   a pointed tent. From behind the player, looking down, that was hidden. Raising one continuous sheet is the wrong way to give height. Height needs many
   separate thin things with gaps between (the full step 2), and the first cut should be turned down (HighAmt) until then.
2. **Three of my places are the crash site.** The slope at x 162 z -1058 and the cliff-lip camera at x 108 z -1034 stand among hull pieces and fires;
   two cliff-top views are inside or against a hull wall. The map shows height only, not the wreck. Those views are useless.
3. **The cliff from its foot shows nothing.** The face is a pale wall in the haze 50 m off; no plume reads at the lip. Either the far plumes are too faint at
   that distance in today's fog or the lip is beyond their 55 m. Not known which.
4. **The radial source's rim is a set of glassy ribbon walls** (same fault as 1). The spokes on the ground read well; beside the cliff only thin white wires show.

Not sent to the director: there is no picture here that answers his question honestly in favour of the system. Next: step 2 proper before more filming.

## WIND SYSTEM step 2 proper: height from separate streamers (1 Jan, after g11). CODE ONLY, NOT compiled, NOT run

The Lead's order after g11: never one continuous raised surface. Built:

- **The sheet is flat again**: `SnowLook.HighAmt` 0 (was 1.8). The running sheet is the lowest centimetres only, as it was when it read well from behind.
- **Streamers** (`SnowLook.Streamers`, `StreamLenM 5`, `StreamTopM 1.1`): a third use of the plume ribbons. 32 x 32 ribbons, one to a 2 m square nailed to the
  world, 64 m across, gone by 32 m; one draw of 8 192 thin triangles. Each ribbon has its own height over the ground (squared chance: most low, few high),
  follows the ground under it along its length, is fainter the higher it runs, fades at both sides, both ends and against anything behind it within 35 cm,
  breathes on and off in a second or two, and stands only where the field's wind is strong and loose snow lies (packed snow, a trail, gives little).
  The fact: blowing snow is densest at the ground and thins fast with height; at a fresh wind it stays under the knee, in a gale it reaches the waist and more.
  A fresh wind's ribbons reach about 0.5 m, a full gale's 1.1 m, and a face or a lip throws them up to four times higher.
- **The cliff from its foot: OUT OF RANGE, worked out, not measured.** The far plumes faded between 55 and 64 m from the eye; a lip 55 m above the eye and
  40 m off is 68 m away. Now 95 to 115 m. Whether they are also too faint in today's fog at that range is the next thing to see.
- **Cameras off the wreck**: `wind_proof_views.txt` rewritten (13 views): slope at x 282 z -1040, cliff at x 20 to 40, a low side view of the flat forest floor.

Not touched: the radial source's rim wall (glassy ribbons, same fault) and the blobs under it. Cost: unknown; two more draws (streamers, far plumes).

## WIND SYSTEM step 2: run g12 (1 Jan 15:18 to 15:25, no other editor at the start; no cost part in it). The plastic is gone; height still does not read

Compiled first try, 0 errors, bench PASS, off = today max difference 0. Sheets on disk: `haze/wind_g12_proofs_1.jpg`, `_2.jpg`, `_3.jpg`.

1. **The plastic film is gone** in every view: no fold, no tent, no skin. That part of the order is met.
2. **But the streamers hardly show.** In the low side view of the flat floor in a gale there is a soft pale band a hand high and almost nothing above it.
   From behind the player the gale is a soft low wash; his legs are not veiled. The layer is now honest and too weak: it does not answer "too flat".
   Most likely cause (not proven): each ribbon is gated three times (its square's score, its breath, its wisp noise) and then drawn at 0.7.
3. **The slope place is in a lee** (the field reads 0.20 there): the picture shows a calm slope. Correct behaviour, useless as a proof of height. A slope that
   faces the wind is needed; I picked by height alone.
4. **The cliff still shows next to nothing.** Off the top: one small faint puff at the lip. From the foot: nothing, again, with the range now 115 m. So it is
   not only range: the plumes are too faint, or the field's spill at that lip is small (0.17 read at the camera on the lip). Not separated yet.
5. **The radial source's rim is still glassy ribbon walls** (untouched, as said). Its spokes read well.
6. One view is good: **the low ridge in a gale** (row 2, right of sheet 1): a white rush over the crest and a torn plume off it, soft, no film. A hull piece is
   in the left of that frame.

No phone pictures made: one good view of three questions is not an answer.
Next: make the streamers carry (fewer gates, more of them high in a gale), a wind-facing slope, find why the lip gives so little, then the rim wall.

## After g12, CODE ONLY, not compiled or run (the Lead's order: streamers carry, wind-facing slope, the lip by numbers, the rim wall)

Target set by the Lead: the low-ridge gale view of g12 is the strength to reach at a crest; the flat floor in a gale about half of it, knee high with wisps
to the waist, legs veiled from behind; a fresh wind clearly less; calm nothing.

- **Streamers carry**: about three times wider (0.1 to 0.6 m, wider the higher), 1.7 times brighter, 7 m long, more of them up high (chance to the power 1.3,
  was squared), each climbs as it runs, and they are denser (1.5 m squares, 48 m across, gone by 24 m).
- **The rim wall is made of streamers**: under a local wind they stand up to four times higher. The one-surface ring (`SnowLook.RingWall`) is OFF.
  Lost with it for now: `LocalWind.HeightM` no longer changes the rim (it only scaled the ring). To be put back on the streamers.
- **The lip by numbers**: every proof view prints the place of most spill within 60 m along the wind through the player, and 5 m either side of it:
  wind factor, spill, loose snow in cm. That separates "no spill in the field" from "spill, but drawn too faint".
- **A wind-facing slope**: x 204 z -1180, rising about 1 in 3 toward the west, nothing higher upwind within 48 m. Picked from the land map with the field's
  lee rule (the field itself cannot be asked 130 m from the player before a run); the run prints the field's value there.

## Run g13 (1 Jan 15:27 to 15:33, beside one other editor: NO cost numbers). The slope question has an honest picture; the cliff does not

Compiled first try, 0 errors, bench PASS, off = today max difference 0. Sheets on disk: `haze/wind_g13_proofs_1.jpg`, `_2.jpg`, `_3.jpg`.

Still wrong, worst first:
1. **The cliff fails again, and now by a number.** At the lip seen from the foot (x 20 z -1035) the field gives full spill: factor 1.50, spill 1.00,
   loose snow 28 cm. So the field is right and the drawing is too faint or absent 70 m off in today's fog. On the lip itself the thrown streamers are thin
   straight rays, like scratches. Wind at the face: nothing reads at the foot (the camera stood 15 m out from where the face starts; lift there is 0).
2. **A fresh wind from behind the player is thin white wires** on the ground (the old sheet's snakes). They look drawn.
3. **The radial source** has no glass any more; the rim is torn puffs among the trunks and spokes on the ground. The puffs read as small clouds, not yet as
   one ring, and beside the cliff it is a muddle.
4. **The slope views are grey-blue**, not the warm hazy look: there the sun is hidden by the land to the south.
5. The "wind-facing slope" is a hump: 11 m past the camera the ground falls into a lee (0.20). It works as a crest; it is not a long open face.

What works:
- **Gale over a slope and its crest** (game camera, x 204 z -1180): snow streams up the slope in separate torn bands, thickens over the crest and drifts
  round the figure's legs; the ground shows between the bands. No film, no fold.
- **The flat floor in a gale, from the side**: a torn band about knee high with wisps above, trunks and far ground seen through it. About half the ridge view,
  as asked.
- **From behind the player in a gale toward the sun**: his legs are veiled, the layer has depth.
- **The low ridge**: as g12, a little whiter. Close to washing out; not to be pushed further.

Made for the phone, the slope question only: `haze/phone7_wind_1_slope.png`, `haze/phone7_wind_2_ridge.png`, clip `haze/wind4_slope_gale_30fps.webp`
(180 frames, every frame). Nothing for the cliff or the radial source: they do not answer yet.

## After g13, CODE ONLY, not compiled or run

The Lead's order: cliff first, then the fresh wind's wires, then the rim as one ring; and the slope's bands were "a little too regular, like combed hair".
- **Cliff, far plumes** (real fact: spindrift off a lip is lit snow thrown clear of the ground, so it is brighter than the hazy air in front of it).
  At 70 m the plume had the fog's own colour. Now it keeps half its own light through the fog, is 2.4 times denser, much wider (metres, not a ribbon), and
  each square tries 8 places for a lip instead of 6.
- **Cliff, at the lip**: the near streamers stood four times higher there and drew thin straight rays. Now only twice; the lip's height is the plumes' work.
- **Combed bands**: each streamer runs up to 14 degrees off the wind and their lengths differ by four times, so neighbours cross and part.
- **Fresh wind's wires** (real fact: in a fresh wind snow snakes are soft-edged smoke a hand to a forearm wide, and each lives a second or two):
  the sheet's snakes are wider, soft at the edge, dimmer at the core, and broken into short puffs with nothing between them. A gale is unchanged.
- **Rim**: `LocalWind.HeightM` is back: it now drives the height of the rim's streamers (`_GES_LWWall`), up to 1.5 times for a low source, 0.4 for a high
  one. The wall stands only where the outflow is strongest and its streamers do not thin with height, to read as one ring.
- Views: the cliff-foot camera moved onto the start of the face (z -1003); a new view half way up the face looking at the lip (`cliffmid_off`).
Risk: the far plumes may now be too white against the fog (a glowing cloud). To be judged in the run.

## Run g14 (1 Jan 15:38 to 15:44, no other editor, but no cost part). Fresh wind fixed; the cliff fails a third time

Compiled first try, 0 errors, PASS, off = today 0. Sheets on disk: `haze/wind_g14_proofs_1.jpg`, `_2.jpg`, `_3.jpg`. No phone pictures.

Still wrong, worst first:
1. **The cliff: still no answer.** From the foot the lip sits in the top tenth of the frame, white plume on a pale sky: one faint wisp. Along the lip from the
   top: one small puff, though the field says full spill 20 m away. I do not yet know whether the plumes are not drawn or only not seen; the next run must
   count them (a number per view: how many far plumes passed, and the spill every 10 m along the lip), and look from a free camera out in the air, side on.
2. **On the steep face the streamers are long straight rays** (they follow the ground, and on a 60 degree face that stretches them). Ugly. They must stop
   on steep ground; a face needs its own thing (snow pouring down or swirling at the foot), which does not exist yet.
3. **My new half-way view is inside the ground.** Wasted.
4. **The rim** now stands as a wall of torn white cloud with straight spokes under it. Stronger and one thing, but it is smoke, too white and too high, and
   over the slope and the cliff it is loose scraps in the sky.
5. The slope's bands are a little less regular; still fairly combed.

Fixed: **the fresh wind's wires are gone**: soft pale patches a hand to a metre wide that come and go. Gale on slope, flat and ridge as approved (unchanged).

## Buildings block the wind (the director, 1 Jan): PLAN, nothing built

His words: "The wind need to show that it being block by the wall too. No snow or wind go through our building".

What blocks the field today: the land only. Trees are behind a switch, not yet judged. The hull: no. Buildings: no. And the drawing does not know a room:
the sheet lies on all ground, streamers and plumes are only hidden by what stands in front of them.

Plan:
1. **One blocker map in the field.** The field's 2 m cells are too coarse for a 0.375 m wall. A second map over the same 128 m window at 0.5 m cells:
   wall top height, and roof overhead. Kept on the processor too (so game code reads it) and sent to the shaders.
2. **One source of blockers, the cold's own:** `SnowRig.ExtraWalls` (Coder 4) already holds the grid walls, the walk-in hull and the lean-tos, and is what the
   cold's shelter rays use. Reading the same list makes cold and wind agree. Missing in it: floors/roofs (`GridFloor`) and the hull's debris pieces.
3. **What a blocker does:** a lee behind it by the land's own rule (8 times its height, by its share); faster round its ends with the streamers bent round;
   lift on the windward face so streamers rise and pile there; no loose snow feed under a roof.
4. **A room:** ground that is roofed and walled off from the wind gets factor 0: the sheet discards there, no streamer or plume is born there, and a streamer
   is cut where it would cross a wall cell. Seen through a doorway the gale outside is drawn, as it should be.
5. **A gap or door:** yes, a jet, because the lee is found by marching upwind through the 0.5 m map: a 1 m gap leaves a 1 m jet. Real fact: through a gap in a
   lone wall the jet runs far (about 8 gap widths); into a room with no second opening the air cannot pass, so only a short jet and swirl at the door
   (about 3 gap widths) and calm beyond. There is no door piece in the building system: a gap is a missing piece.
6. **Falling snow is not mine:** `Weather/Look/SnowIntensity` + `SnowStreaks` and `SnowRig`'s flakes (Coder 4). They have no roof test: they fall indoors
   today. They must read the same map (`_GES_Cover` in a shader, one call on the processor).
7. **Proof:** the bench is the one world, where no building stands. First proof with stand-in boxes of the real pieces' sizes (1 m cells, 0.375 m thick,
   1 m a level) entered through the same list; real pieces when the building's owner can place them in the bench.

## The field as a GAME input (bodies pushed by wind): what it takes

- **Cost per query:** `WindField.At` = about 14 height readings and a few lines of arithmetic; my estimate 1 to 2 millionths of a second, NOT measured
  (to be timed in the cost run). With trees in: a near-tree search on top, dearer. Fifty bodies ten times a second is nothing.
- **Range:** no limit from the player. The query reads the land's heights directly, wherever the land is loaded. Only the DRAWN field is a 128 m window.
- **Two players far apart:** the same answer for the same place: it depends on the land, the weather's wind and the world's list of local winds only.
- **What is missing:** (a) GUSTS exist only in the shaders. A body would feel a steady wind while the snow pulses. The gust needs a processor twin on a
  shared clock. (b) The wind's direction and speed, the land and the local winds are statics the LOOK sets each frame; with no camera (a server) nobody sets
  them. (c) The blocker map above must exist on the processor.
- **To leave the look branch:** `WindField.cs` is pure and can move to Core or Weather as it is; the weather owns wind direction, speed and the gust clock;
  the game owns the list of local winds (world state, with ids) and the blockers; the look only reads. Who owns it is the Lead's call.

## Buildings block the wind, first build: CODE ONLY, not compiled or run (after g14)

The Lead's yes to the plan above; walls first. What is written:
- **`WindBlock` (in WindField.cs), the one rule.** `WindBlock.At(ground, wind, x, z)` gives the share of the wind the blockers leave at any place, for any
  code, no camera. A blocker is an upright box (`WindBox`). Facts and levers: a solid wall's calm lee is 8 times its height (the land's own `LeeLongs`);
  within 2 m of a windward face the air piles and climbs (lift, and 35% slower); beside a wall's end it runs up to 25% faster (`EndGain`); under a roof
  (underside 1.2 m or more over the ground, `RoofFromM`) a wall stops the wind whatever its height and no snow lies loose.
- **A gap is a jet.** Five lines are looked along upwind, fanned out. Behind a gap the middle ones pass and the outer ones meet the wall, so the jet thins
  and is gone about 8 gap widths behind a lone wall; under a roof the fan is wider and it is gone in about 3.
- **The source:** the cold's own wall list (`SnowRig.ExtraWalls`, read only, looked at twice a second) plus `WindBlock.Own` (the bench's stand-ins).
- **The drawn map** (`_GES_Cover`): `WindBlock.At` at every point of the snow window (0.5 m). The sheet, the ground's blown snow, streamers and plumes read
  it: nothing in a lee or a room, nothing born under a roof, streamers rise at a windward face, and every streamer is cut where it meets a wall.
  No blocker near = no map = the shaders do not ask: the picture is unchanged.
- **`SnowLook.WindAt`** now multiplies by the same rule (the world wind, and each local wind along its own direction).
- **Bench stand-ins:** plain dark boxes at the real pieces' sizes (0.375 m thick, 3 m high): a 12 m wall across the wind, the same with a 1 m gap, and a
  closed 6 x 6 m room with a roof and a 1 x 2 m doorway. Four views: `wall_side`, `gap_lee`, `room_in`, `room_out`.

Weak points known before any run:
1. A hull piece enters as the upright box round its mesh: a hollow hull counts as solid. Calm inside is right; the lee round it is too big.
2. The flow does not yet BEND round a wall's ends (the streamers' sideways shift is not fed); only the speed-up is in.
3. A local wind (the searcher) is blocked in `WindAt`, but the DRAWN map is made for the world wind only.
4. The map costs a processor pass when a wall is built or broken or the wind turns 2 degrees: every point near a blocker asks every box in reach. With a
   few hundred pieces that may be a long frame. It is timed in the run; spreading it over frames is the cure.
5. Falling snow is Coder 4's and still falls indoors.

Also in this pass: streamers stop on ground steeper than about 45 degrees; the rim's streamers are lower and dimmer, and one view hangs the source three
radii up (`radial_flat_hi`) to show `HeightM`; the cliff gets THE COUNT (each cliff view is shot twice, the second with every standing far plume painted
flat pink) and a camera out in the air, side on to the lip (`cliffair_off`).

### Hand-over list: the wind as a game input (waits for the director's yes)

**RULE FIRST (agreed with the Lead, 1 Jan): anything in the game that is pushed, chilled or sheltered by the wind asks `WindBlock.At` / `SnowLook.WindAt`, NEVER the drawn map.** The drawn map is a picture for the shaders; it is made a little each frame and may be up to a second behind a wall just placed (longer in a big base after a wind turn).

**GAME-READY CONDITION, not met:** the first blocker map of a big base (load, teleport) and a 5 degree wind turn still cost about half a second of work with 300 pieces, spread over some 13 s. Needs a cheaper point (fewer rays or a coarser map far from the camera) before the wind is called game-ready.
1. A processor twin of the gust on a shared clock (gusts are in the shaders only).
2. The weather owns wind direction and speed (today the look sets them each frame; a server with no camera has none).
3. The blockers on the processor: DONE in code as `WindBlock.At` (this pass), to be proven by a run.
Lean for owners (the Lead): Weather for the field and the gust clock; the game for local winds and blockers.

## The wind's cost, run wc1 (1 Jan, 15:57:42 to 16:00:07, ALONE)

EDITOR in batch mode, not a built game. Home PC only (RTX 5060 Ti, Ryzen 5 7600). 1920 x 1080. ms a draw, each draw finished before the next,
200 draws a row, rows taken in turn. PASS, 0 errors. Two "off" rows differ by 0.01 to 0.11 ms: that is the noise; differences under about 0.1 ms mean nothing.

| Row (median / slowest twentieth, ms) | Flat floor x70 z-1094 | Approved slope x204 z-1180 |
|---|---|---|
| off = today | 4.36 / 5.15 | 3.84 / 4.59 |
| the look, calm (1 m/s) | 5.88 / 6.83 | 5.79 / 6.97 |
| fresh wind (7 m/s) | 6.21 / 7.30 | 6.01 / 7.16 |
| gale (14 m/s) | 6.76 / 7.58 | 6.53 / 7.76 |
| calm + one local wind | 6.41 / 7.28 | 6.31 / 7.09 |
| fresh + one local wind | 6.65 / 7.94 | 6.63 / 7.49 |
| gale + one local wind | 7.09 / 7.98 | 6.87 / 7.83 |
| gale, nothing of the wind drawn | 5.92 / 6.65 | 5.88 / 7.31 |
| gale with a 100-piece blocker map | 6.52 / 7.41 | 6.63 / 7.84 |

- **The wind alone, over the look in calm:** fresh +0.33 / +0.22 ms; gale +0.88 / +0.74 ms; gale with a local wind +1.21 / +1.08 ms.
- **Each part in a gale, by its absence, flat floor:** sheet 0.30, streamers 0.39, far plumes 0.05, near plumes 0.02 (all four 0.83). On the slope the four
  together are 0.65 but the single parts are inside the noise: not resolved. Fresh wind, flat: sheet 0.21, streamers 0.11.
- **Draw calls:** the editor's counter reads 0 in batch mode. By construction: fresh 1 draw, gale 5 draws, about 21 500 triangles; a local wind at most 1 more.
- **The field made again for one window:** 7.5 / 7.3 ms, when the window moves 4 m or the wind turns. To be spread over frames before the game.
- **One `WindField.At` query:** 1.4 to 1.5 microseconds. **One `SnowLook.WindAt`:** 1.6 microseconds.
- **Blockers, the map's pass:** 10 pieces 33 / 14 ms; 100 pieces 188 / 127 ms; 300 pieces 494 / 362 ms. A freeze each time a wall is placed or the wind turns
  2 degrees: NOT acceptable as written. Cure: spread over frames, remake only near the changed piece, a grid of pieces.
  **One `WindBlock.At` query:** 2 / 13 / 26 microseconds for 10 / 100 / 300 pieces.
- **A map present costs nothing measurable per frame.**
- Seen by the way: the bench world has 3 real blockers in the cold's wall list near the wreck. The snow's own tracks pass printed 114 to 138 ms the last
  time a window was made: the approved snow's, not the wind's; not looked into.
- **Laptop:** no number. Its graphics card is not on record. Estimate by rule only: drawn parts scale with the card, processor parts with one core.

The list of every wind in the game and its owner: `WINDS_IN_GAME.md`.

## Run g15: buildings block the wind, first pictures (1 Jan, 16:01:36 to 16:07:44, beside one other editor)

Compiled, 0 errors, PASS, off = today max difference 0. Stand-in boxes at the real pieces' sizes; the bench world also has 3 real blockers of the cold's near the wreck.

By numbers, along the wind through each stand-in (share of the wind left):
- **Wall (12 m long, 3 m high):** 8 m upwind 1.00; 1 m before the face 0.79 with lift 0.6; behind it 0.00 at 1.5, 3, 8 and 16 m; 1.00 again at 30 m.
- **Gap (1 m):** 1.00 through the gap and to 3 m behind; 0.00 at 8 m. The jet dies at about 5 gap widths, not the 8 planned: to tune.
- **Room:** 0.00 everywhere inside, roofed.

By eye, judged hard:
- **(b) inside the closed room, looking out: ANSWERS.** Still air and a plain floor inside, the gale bright and streaming in the doorway, a small tongue of
  snow at the sill. Weak: the floor inside is the land's snow (a stand-in has no floor); the falling snow would still fall inside (Coder 4's).
- **(a) the wall from the side: DOES NOT ANSWER. My camera's fault:** it looks along the wall, so the wall is a thin post and the two sides cannot be told
  apart. No phone picture. Needs a raised three-quarter view showing the windward face and the lee at once.
- **Behind the wall with the gap:** the lee is plainly calm and bare, with only a wisp at the gap; but the gale beyond is hidden by the wall, so it is half a proof.
- **The room from outside:** veiled; streamers run in front of it; proves little.

**The cliff COUNT: the plumes ARE drawn.** Painted pink they cover 24% of the picture from the cliff top, 7% from the air camera, 0.8% from the foot (three
slivers at the top edge), and 0 when the wind blows AT the cliff (right). In the true picture the same plumes are nearly invisible. So three failures by eye
were not a placing fault: they are drawn but not SEEN. Each is one huge faint sheet, white on white fog. The cure is contrast and shape (smaller, denser,
a shaded side), not the field. From the foot they also stand almost out of frame: the lip is 60 m up.

Also: streamers no longer stretch into rays on the cliff face. The rim with the source three radii up is lower and less white than at its own radius
(`radial_flat_hi` against `radial_flat`): HeightM works; the low rim is still streaky white.

## The two processor passes, remade (CODE ONLY: not compiled, not run)

Run wc1 found two passes that would freeze a frame: the blocker map (33 to 494 ms whole) and the field (7.5 ms whole). Both now work a little each draw,
at most `SnowLook.StepMs` (0.6 ms) a draw of a camera, the field first and the map after it.

**The blocker map**
- It keeps a list of squares still to make and makes them row by row inside the draw's allowance.
- **A piece placed or removed** puts only what it can reach on the list (2 m upwind of it to the end of its 26 m lee, widening downwind), at the front.
  For one wall that is some 3 000 to 6 000 points; at the measured 2 to 8 microseconds a point, 10 to 40 ms of work in all, so about 20 to 70 draws
  (about a second at most) before the lee is wholly right, and never more than the allowance in one frame. The target (under 1 ms in a frame, 300 pieces) is met
  by construction, not yet by measurement.
- **The window moved** (every 24 m walked): the map is slid along with the window and only the new strips are listed. They lie 40 m and more from the camera.
- **The wind turned 5 degrees** (was 2): the whole window is listed and made over in place; old answers stand until their row is reached.
- **The pieces lie in a grid of 8 m squares** (`WindBlock.Gather`), so one query asks only the pieces upwind of it, not all in reach. Game code calling
  `WindBlock.At` gets this without a change. With 12 pieces or fewer the grid is skipped.
- `WindBlock.Touch` now keeps a short record of what was placed and removed, so a map knows which squares to make. More than 64 pieces changed at once
  (a base loaded): the whole window.

**The field:** made into a second buffer some rows each draw, swapped in when whole: about 13 draws at 0.6 ms. A new window waits for its field before it
is swapped in (13 draws later than before).

**Weak points, frank**
- Not compiled. The map's code was rewritten whole; a fault here shows as wrong lees, so g16 must repeat the wall views and give the same numbers as g15.
- In a 300 piece base the FIRST map (loading, or after a teleport) is still about half a second of work: some 800 draws, 13 s at 60 a second, during which
  far parts of the base have no lee drawn. The same on a 5 degree wind turn, where old and new answers stand side by side for that time. The true cure is a
  cheaper point (most of the cost is five rays against every piece upwind), not more spreading. Not done.
- If the wind turns faster than 5 degrees in the time a whole map takes, the map starts over and never ends. Only in a big base in a turning wind.
- While a placed wall's square is being made, its lee is part old, part new for up to a second: a line that moves across the snow. To judge by eye.
- The slide itself costs one copy of the map plus every square's piece list in the frame the window swaps: my guess 1 ms with 300 pieces, not measured.
- Two cameras each keep their own map (as before); each takes its own allowance.
- The game's push on bodies (if it comes) must ask `WindBlock.At`, never the drawn map: the map may be up to a second behind.

**New rows for the next alone run** (part `wcost`): for 10, 100 and 300 pieces, spread as in the game: one wall placed, it removed, the whole map again,
the field again; each with the list's own cost, the number of draws that did work, and the heaviest draw.

**For the cheaper-snow list (not chased, by order):** the snow's tracks pass printed 114 to 138 ms in run wc1. It is the snow's own, not the wind's.

**New wall views for proof (a):** `wall_q` (from 8 m up, off the wall's end on the windward side) and `wall_leeq` (the same from the lee side).

## Run g16 (1 Jan, 16:21:28 to 16:28:30, beside one other editor): the remade passes compile and give g15's answers

0 errors, PASS, off = today max difference 0. The rewritten blocker map gives the same numbers as g15 for the wall and the room (wall: 0.79 with lift
0.6 at 1 m before the face, 0 behind to 16 m, 1.00 at 30 m; room 0, roofed). So the rewrite did not change the answers. Its cost is NOT measured here.

- **Gap jet:** whole to 3 m, 0.74 at 5 and 8 m, gone at 11 m: about 8 to 10 gap widths. Done by numbers; by eye it is still only a wisp at the gap.
- **Wall, one frame (`wall_one`): FAILS, my camera again.** From 14 m up and 25 m off, the wall is not in the picture at all (haze and trunks; I did not
  find it). `wall_q` (8 m up, 20 m off the end) does show it: streaming snow on the windward side, the wall, bare calm snow in the lee, in one frame. It
  does NOT show the gale returning beyond the lee, and there is no windward pile: no pile exists, the snow's heights are not mine; only the air's lift is drawn.
- **The lee filling in as a moving line: NOT JUDGED.** The clip was filmed from `wall_one`, where the wall cannot be seen.
- **Cliff plumes: FAIL, a fourth time.** Smaller, doubled and shaded, they still cannot be seen: from the air five ribbons stand (pink 4.5%) and show as
  faint grey smudges; from the top one ribbon fills 18% of the frame and shows as a few thin lines. Size was not the fault. What is left is strength: the
  plume's own opacity is far too low at these distances, and white snow on white fog has no contrast except its shaded side. Next try should raise opacity
  alone, with nothing else changed, and stop if that fails too.

## Run g17 (1 Jan, 16:56:48 to 16:58:59, one other editor): DEFLECTION at blockers, first batch

The director on the wall seen from above: "the moment the wind hit the wall, it shouldn't get cut off like that. The wind kind of spread around the wall or move up, like wind tunnel behavior."

0 compile or shader errors (a first start stopped on one duplicate name in the bench), 5 PASS 0 FAIL.

**Verdict, frank: the FIELD does it, the PICTURE does not show it yet.** `wind6_wall_deflect_30fps.webp` looks much as before: gale side, wall, calm lee. A few small puffs stand at the wall's top edge. The turn along the face and the stream round the ends cannot be read.

What `WindBlock.At` now answers at the 12 m stand-in wall (wind straight at it):
- 1 m before the face: speed 0.51 at the middle; turned 61 to 73 degrees toward the nearer end at 3 to 5 m from the middle; 0.88 and 12 degrees at 2 m past the end.
- 3 m behind: 0.15, turned right round (the return curl) at 3 and 5 m from the middle, but 0.00 on the middle line: the curl has a hole in its middle. A fault.
- 10 m behind: calm only within 3 m of the middle line; 0.80 turned 14 degrees inward at 5 m. The wedge works. At 6.5 m (outside the wall's end) it reads 0.74, less than inside: the order is wrong there. A fault.
- No faster stream showed at the samples beside the ends (1.00). Not proven.
- The closed room: 0.00, roofed, as before. The gap jet: as g16.

Why the picture does not show it:
1. The flat ground-wind layer carries most of what is seen and it does not turn; only its strength follows the wall.
2. Streamers do turn, but each is a straight ribbon 7 m long: it cannot bend along a face and round a corner.
3. The spill over the top is a few dots, not a sheet.

Second batch, planned: the ground-wind layer's lines turned by the turn map; streamers born at a face shortened and bent; the spill drawn as one thin sheet along the top edge; the two faults above; samples right beside the ends.

Cost: not measured (waits for the alone run). The drawn map took 42 to 76 ms for a whole window in this run, against about the same before; no number to trust until alone.

## Run g18 (1 Jan, 17:05:15 to 17:07:29, one other editor): deflection, second batch

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today at both day views (0 difference).

**Verdict, frank: better, still NOT readable at a glance.** `wind7_wall_deflect2_30fps.webp`. In a gust the ground lines now curve round the wall's near end instead of stopping at it; that part is his "spread around". Between gusts there is nothing to see, and the gale side still ends at the wall as a flat white field. The spill shows as pale smears that read as marks ON the wall's face, not as snow going over its top. Not sent as an answer; no phone still made.

The field's numbers are now right in every place I sampled (12 m stand-in wall):
- Beside the ends, level with the wall: 1.37 at 0.2 m out, 1.27 at 1 m, 1.14 at 2 m. The faster corner stream is proven in the field.
- 3 m behind: the 0.15 return curl right across, no hole.
- 10 m behind: 0.00 on the middle, 0.80 turned 14 degrees inward at 5 m, 0.92 just outside the end, 1.00 beyond. The order is right.
- The lines' sideways shift: 5 m at the wall's ends, 3.5 m three metres behind, 1.8 m ten metres behind.

The closed room: still 0.00 and roofed inside; the picture from inside is calm as before. The parting round it is NOT too wide: the lines shift 1.0 to 1.7 m at its corners and 0 from 1.2 m outside. If anything it is too small to see.

Why it still does not read:
1. The lines are only there in a gust, and are faint white on white.
2. The faster corner stream is in the field but the drawn layer is not brighter there.
3. Spill ribbons start at the top edge but are seen against the wall's own face from this view.

Third batch, proposed: the ground layer brighter and denser where the field is faster than 1 (the two corner streams become two bright bands leaving the ends); a thin bright band before the face where the lines part; spill ribbons start 0.3 m behind the lee edge and run level for a metre before sinking.

## Run g19 (1 Jan, 17:12:25 to 17:15:01, one other editor): deflection, third batch, commit 4017e1cc5

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today at both day views (0 difference). New switch `look.snow_gale_floor`, OFF by default (needs a row in SWITCHES.md: a hook for the Lead).

In it: a steady floor under the gusts in a gale (the new switch); the ground layer denser where the air is faster or its lines crowd; thicker before a face; spill ribbons keep the open wind's way, start at the top edge, run level a metre; two views at 1.7 m.

**Does the turn read at a glance at player height? YES for "spreads around", with faults. NO, not cleanly, for "goes over".**
- `wind8_wall_end_eye_30fps.webp` (5 m off the wall's end, looking along the face): the ground lines swing round the end and a denser stream leaves it downwind. It reads at once. Faults: the swing is a sharp V-shaped kink at the wall's foot, not a curve; in some frames a hard straight line runs along the wall's foot (the crowding measure at the wall's own edge: the line I warned of, and it IS visible here, not at the lee's edge).
- `wind8_wall_lee_top_eye_30fps.webp` (6 m behind, looking up at the top edge): wisps do stand over the top edge against the sky. But the ribbons that sink into the lee are seen against the dark wall as a few big pale rags. Too few, too big, too opaque.
- `wind8_wall_raised_30fps.webp` (the raised view): the curve round the near end is now in every frame, still faint. Not at a glance. By the Lead's rule this is an acceptable result if the player-height views read.

The closed room: calm inside as before.

**The slope gale pair** (`phone11_gale_1_as_approved.png`, `phone11_gale_2_steady_ground_drift.png`): the floor changes the approved look MUCH more than "a little". With it the whole foreground is under a white haze and the snow's grain is gone; without it the foreground between gusts is clear ground. The two are not the same instant (the gusts moved between them), so part of the difference is the gust. My view: 0.3 is too much; 0.1 to 0.15 would keep the grain. It stays OFF.

Fourth batch, proposed: round the kink (blur the shift across 1 m); no crowding boost within 0.5 m of a wall; spill ribbons three times as many, a third as wide, half as opaque; the floor at 0.12.

## Run g20 (1 Jan, 17:23:46 to 17:25:57, one other editor): deflection, fourth batch, commit 6b02450c1

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today at both day views (0 difference).

Which switches each picture had. All wall pictures of g19 and g20: the bench set `hazebest+snowbest+colour2` (hazy sun as accepted, snow pass 3d with `look.snow_blown` = the whole wind system, colour step 2), the wall a STAND-IN box (12 m long, 3 m high), wind 14 m/s, and `look.snow_gale_floor` ON (0.3 in g19, 0.12 in g20). g17 and g18: the same set, no floor (it did not exist).

- **Wall end at eye height: YES.** `wind9_wall_end_eye_30fps.webp`. The ground lines now curve round the wall's end, and a denser stream leaves it downwind. The V kink is gone but for a faint bend in a few frames; no hard line at the wall's foot. Fault left: a few thin white strand lines hang in the air by the wall's far end (spill strands seen end-on); they look drawn.
- **Top edge from the lee: NO.** `wind9_wall_lee_top_eye_30fps.webp`. The rags are gone but what replaced them is worse: each ribbon's three strands show against the dark wall as small striped arrow-head marks. It looks like a drawn sign, not snow. Not to be shown. The spill over a wall's top is not solved by ribbons seen from the lee at 6 m; it needs another way (fine falling grains, not ribbons) or to be left out.
- **The slope gale pair, same instant: YES, the floor at 0.12 is acceptable.** `phone12_gale_1_as_approved.png`, `phone12_gale_2_steady_ground_drift.png`. The two differ by 3 levels of 255 on average, 36 at most. The snow's grain stays in the foreground; the ground is a little paler and the far slope's drift a little fuller. No fade near the camera is needed at this strength. Honest doubt: at 0.12 the floor is so weak that it may not answer "between gusts there is nothing" either; the wall-end clip shows ground that still clears between gusts.

Cost: not measured. Added since g16 and all unmeasured: the turn map, 8 more map reads per ground-layer pixel near a blocker, the spill's step back (10 map reads per spill streamer), the floor (no skipped pixels in a gale when on).

## Run g21 (1 Jan, 17:38:58 to 17:40:45, one other editor): the wind meeting the wall at 45 degrees, commit c6e64f5dc

The director: "Can i see another angle of wind. 45 degree". The stand-in wall is turned so the wind meets its face at 45 degrees; nothing else changed. 0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference). Switches as wind9: `hazebest+snowbest+colour2`, 14 m/s, `look.snow_gale_floor` ON at 0.12. The end-on strand fix (474fba669) rode with it.

The field, in the wall's own frame:
- 1 m before the face: 0.67 of the wind everywhere, turned 15 degrees at the upwind end growing to 37 at the downwind end, all one way. So the air does slide along the face to the downwind end, not to both ends. RIGHT.
- It does not speed up as it slides (0.67 from end to end), and 0.5 m beyond the downwind end the wind is 1.00 and straight: NO strong stream leaves that end. WRONG. (Square on, the ends gave 1.37.)
- 0.5 m beyond the upwind end: 0.62, turned 39 degrees the other way. Doubtful; I would expect little there.
- The calm behind: 5 m downwind of the middle it lies from 4 m on the downwind end's side to 2 m on the other (the wall's shadow is 4.2 m each way); 10 m behind, from 2 m to 0 m. It closes in from both sides at nearly the same slope. So the wedge is only slightly skewed. MOSTLY WRONG: it should lean clearly to one side.

The pictures:
- **Eye height: NO.** `wind10_wall_45deg_eye_30fps.webp`. My camera is poor: the wall is small and a trunk stands before its near end. The ground drift passes; no stream leaving the downwind end can be seen, because there is none in the field.
- **Raised: NO.** `wind10_wall_45deg_raised_30fps.webp`. A calm patch lies behind the wall, but its lean to one side cannot be read, and the wall is too far off.

Plain answer: at 45 degrees the field is half right (one-way slide) and half wrong (no end stream, wedge nearly even). Not polished, as ordered.

## Run g22 (1 Jan, 17:42:24 to 17:44:11, one other editor): lift before the face and curl up it, batch 5, commit 0530d4410

The director on the wall-end clip: "I feel like the wind need to lift a bit before it hit the wall. And at the wall it curl up some how." 0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference). Switches as wind9 (`hazebest+snowbest+colour2`, 14 m/s, `look.snow_gale_floor` ON at 0.12); stand-in wall, square to the wind. The closed room is still calm inside.

- **From 6 m upwind, looking at the face: NO.** `wind11_wall_from_upwind_lift_curl_30fps.webp`. The lifted ground layer IS a film: a pale ramp against the wall with straight folds and hard corners (the layer's mesh is coarse, and raised it shows its flat pieces). The same fault as g11. The climbers do run up the wall, white on dark, but there are only five or six at a time, thin, some bent in sharp corners; they read as separate wisps of smoke, not as a curl of snow. None is seen going over the top.
- **Wall end at eye height: NO gain.** `wind11_wall_end_lift_curl_30fps.webp`. The curve round the end is as in wind9. The lift cannot be read from here; a few white strands show on the face near the end. Not worse than wind9, not better.
- Climbers cutting into the wall or hanging off it: not seen cutting in; they stand close to the face. Too few to judge well.

So neither of his two wishes is answered yet. What I take from it: the lift must not be a raised sheet; it has to be carried by many small streamers that leave the ground, and the climb by many more and softer ones that overlap into one rolling band.

## Run g23 (1 Jan, 17:46:28 to about 17:49, alone): the 45 degree case mended, first try, commit f39a4c956

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference). Switches as wind9; stand-in wall turned 45 degrees to the wind.

The field now:
- 1 m before the face: 0.67 at the upwind end rising to 1.03 at the downwind end, all turned 37 degrees the same way. The air slides one way and gathers speed. RIGHT.
- 0.5 m beyond the upwind end: 1.00, straight. The wrong turn is gone. RIGHT.
- The calm leans: 5 m behind the middle it lies from 4 m on the downwind end's side to the middle line; 10 m behind, around 4 m on that side. RIGHT in kind.
- The stream off the downwind end: NOT THERE. 0.5 m beyond that end the field reads 0.15 and turned back (the curl). My lean moved the calm over the very end it should leave, and the stream with it. WRONG, my fault.
- The square wall, asked again: its lee, its ends (1.37) and its shift are unchanged; but 1 m before the face beside the ends it now reads 1.19, 1.08, 0.81, 0.59 where g20 read 0.88, 0.72, 0.59, 0.52. CHANGED, my fault: at a wall's corner the new slide rule took the corner for a slanted face.

The pictures:
- **Eye height, first camera: NO.** `wind12_wall_45deg_eye_a_30fps.webp`. A broken trunk stands right before the wall's end again.
- **Eye height, second camera (taken in the same batch): the camera is good, the picture is NO.** `wind12_wall_45deg_eye_b_30fps.webp`. The wall is large and clear; the calm before it and the drift passing beyond it read. No stream leaves the near (downwind) end.
- **Raised: nearly.** `wind12_wall_45deg_raised_30fps.webp`. The wall is clear; behind it a bare calm patch with drift streaking past on one side only, so the lean can be read. Without the end stream it is still not the honest picture.

Mended in code after this run (not yet run): the lean starts at the downwind end, not at the wall's middle; the stream runs along the calm's leaned edge, just outside it; the slide rule counts only on a face, not at a corner.

## Run g24 (1 Jan, 17:51:16 to 17:53:40, one other editor running): the 45 degree case mended again + batch 6, commit 1ed111dfd

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference). Switches as wind9 (`hazebest+snowbest+colour2`, 14 m/s, gale floor ON 0.12, deflection on); stand-in boxes. No cost number from this run (it was not alone).

45 degrees, the field:
- The stream off the downwind end is THERE: 0.5 m beyond the end 1.30; 1 m on, 1.22 to 1.43 in a band 1 to 3 m outside the calm; 3 m on, 1.25 to 1.32; 6 m on, 1.09 to 1.13; gone by about 8 m. Inside it the calm (0.15, turned back).
- Before the face 0.67 rising to 1.03, upwind end 1.00 straight, the calm leaning to the downwind end's side: as g23.
- The square wall reads as g20 again in every row (1 m before the face 0.88, 0.72, 0.59, 0.52; ends 1.37; lee 0.15 turned back). The closed room: 0.00, and its picture is empty of drift.

The pictures:
- **45 degrees, eye height: YES, weakly.** `wind13_wall_45deg_eye_30fps.webp`. A pale stream now runs past the near end of the wall and the ground before the face stays bare. The stream is a soft smear, not a strong jet.
- **45 degrees, raised: YES.** `wind13_wall_45deg_raised_30fps.webp`. A bare calm patch behind the wall, drift streaking past on the downwind end's side, the patch leaning.
- **Batch 6 from upwind: NO.** `wind13_wall_from_upwind_climb_30fps.webp`. Plenty of ribbons now, and they do travel up the face, but they read as pale rags hanging on the wall, each one separate, and several show hard folded corners (a ribbon has four pieces; at the turn it creases and shows as a sharp triangle). Not one rolling band. No lift before the wall is seen from here.
- **Batch 6 along the face: NO, nearer.** `wind13_wall_along_face_climb_30fps.webp`. The curl shapes are right in kind (hooks rising and rolling back) but they look painted onto the wall: they lie flat against it, 0.45 m off, with nothing between them and the ground drift.
- **Batch 6 from 14 m (still): NO.** The far pass does show the wall "working" from a distance, but as the same rags with hard corners.

What is wrong with batch 6, plainly: the ribbon is the wrong brush for a curl. A flat strip of four pieces cannot bend through a turn without creasing, and separate strips do not merge into a cloud. Honest next tries, each small: (a) never draw a ribbon across the foot or top turn, only on the straight climb and the straight approach, and let them fade there; (b) replace the climb by soft round puffs (camera-facing quads) that travel the same path, which merge by nature; (c) a plain soft haze band on the lower face from the same lift number, no moving parts. I would try (b).

## Run g25 (1 Jan, 17:58:24 to 18:01:08, one other editor running): compile check of f44a6cd22 + the first puffs

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference). Switches as g24; the puff views had `look.snow_wall_puffs` on and `look.snow_wall_ribbons` off. The field's numbers (square wall, 45 degrees, room) are the same as g24.

Is the default picture equal to g24? It cannot be shown pixel by pixel: the drift moves with time and two runs never catch the same instant (the wall views differ by 1 to 3 in 255 on average, the room's by 0.008, the plain day by 0.005). By eye the wall views are the same kind of picture as g24, and in the code every change sits behind the puff switch.

**The puffs, along the face: NO.** `wind14_wall_along_face_puffs_30fps.webp`.
- "lift a bit before it hit the wall": NOT seen. The low small puffs in the drift are lost in the ground layer.
- "at the wall it curl up": NOT read. What shows is single pale round discs on the dark wall.
- Cotton balls: YES, they read as out-of-focus dots, each one separate.
- A finding: with the wall ribbons switched off, rags with hard corners are STILL on the wall. They are the ordinary streamers of the open pass: before a face they are raised up to three times higher and bent along it. So part of what g24 blamed on the batch 6 ribbons was these.

Next for the puffs (not written yet): longer along their travel than across (a smear, not a disc), torn harder inside, more and fainter; and the ordinary streamers kept low and thinned before a face while the wall pass is on.

## The alone cost run (1 Jan, 18:07:24 to 18:10:08), commit f44a6cd22

ALONE: 0 other editors at the start, in every 15 s sample and at the end. 0 errors. 1920 x 1080, NVIDIA GeForce RTX 5060 Ti, Ryzen 5 7600, in the editor's batch mode (dx12). Each number is the median of 200 timed draws of one camera; "off" measured twice differs by 0.07 to 0.12 ms, so anything under about 0.2 ms is noise.
Switches: `hazebest+snowbest+colour2` for "look"; gale floor OFF in every row (this commit has no cost row that turns it on: NOT MEASURED; it is one multiply in a pixel stage that runs anyway, no draw).

| row | flat ground, ms | against today | slope, ms | against today |
|---|---|---|---|---|
| today (off) | 4.86 | | 3.81 | |
| new look, calm 1 m/s | 6.32 | +1.45 | 5.70 | +1.89 |
| new look, fresh 7 m/s | 6.72 | +1.86 | 6.26 | +2.45 |
| new look, gale 14 m/s | 7.20 | +2.33 | 6.80 | +2.99 |
| gale + one local wind | 7.59 | +2.72 | 7.02 | +3.21 |
| gale, nothing of the wind drawn | 6.40 | +1.53 | 5.78 | +1.96 |
| gale + blocker map, 100 pieces | 7.31 | +2.45 | 6.68 | +2.87 |
| the same, without wall ribbons | 7.29 | +2.42 | 6.59 | +2.78 |
| the same, puffs instead of ribbons | 7.49 | +2.63 | 6.79 | +2.97 |
| the same, deflection off | 7.46 | +2.60 | 6.64 | +2.83 |

The wind's parts in a gale (gale minus the gale without that part): the ground sheets 0.36 / 0.68 ms, the streamers 0.44 / 0.24, the near plumes 0.08 / 0.28, the far plumes 0.10 / 0.14. All of the drawn wind together: 0.80 / 1.03 ms.

Not every frame, but when something changes:
- The wind field made again for one camera's window (when he has walked 4 m or the wind turns): 7 to 10 ms of work, spread over 11 draws, the heaviest 1.2 to 1.7 ms.
- The blocker map made again: 15 to 65 ms of work for 10 pieces, 107 to 292 ms for 100, 307 to 721 ms for 300. It is spread over 20 to 150 draws, but the heaviest single draw took 3 to 5 ms with 10 or 100 pieces and up to 12.5 ms with 300, against the 0.6 ms a draw it is allowed.
- One question to the blocker rule from code: 2 to 5 microseconds with 10 pieces, 10 to 13 with 100, 20 to 30 with 300. To the field: 1.5 microseconds.

My reading:
- CHEAP: every part of the drawn wind. The whole wind in a gale is about 1 ms on this card at this size. Blockers, deflection, the wall ribbons cost nothing that can be measured per frame (all inside the noise). A local wind: 0.2 to 0.4 ms.
- NOT SHOWN TO BE DEAR: the puffs, about 0.1 to 0.2 ms over no wall pass, at the edge of the noise. But the 100 test pieces are scattered boxes, not one long wall filling the view, so this row may flatter both ribbons and puffs.
- DEAR: the look itself in calm air (+1.5 to +1.9 ms: haze, rays, snow), more than all the wind. And the blocker map's remake: its heaviest draw is 5 to 20 times over its allowance. That is a hitch when a wall is placed or a door opens, and it grows with the number of pieces.
- CUT FIRST, if a cut is needed: nothing of the wind per frame. Mend the spreading of the blocker map first (smaller slices a draw). If frame time must come down, look at the haze and rays, not at the wind.
- Limits of this number: one strong card, batch mode, one camera, no game logic running beside it. On a weak card the sheets and puffs (area on screen) will weigh more than here.

## Written after the cost run, NOT COMPILED OR RUN: blown snow as high as the wind is strong

The director: "the stronger the wind the more it can lift up from the floor... wind this strong should see the gale like 2 m + high." Today the tallest drawn snow at 14 m/s is about 1.5 m and faint up there.

- **Step A, `look.snow_aloft` (OFF).** One curve gives the top of the blown snow from the wind's speed: 6 m/s 0.2 m, 10 m/s 0.5 m, 14 m/s 2.5 m, 20 m/s 5 m (`SnowLook.AloftMs`, `AloftTopM`). A local wind lifts by its own speed on the same curve. Most streamers still start low, few high, none at one level; a second set of the same 1 024 lives in the upper half. Snow aloft passes over a wall instead of being cut behind it.
- **Step B, `look.snow_aloft_haze` (OFF), on top of A.** Wide, very faint grainy patches drifting with the wind between the streamers: clear within 4 m of the eye, thickening to 20 m, gone by 45 m.
- **The puff mend (only while `look.snow_wall_puffs` is on).** Puffs are smears 2.7 times longer along their travel than across, torn harder, on 0.5 m squares. The ordinary streamers before a face still rise (that is his "lift a bit before it hit the wall"), but 1.5 times instead of 3, and run short and straight there so nothing creases.
- Bench: `_aloft` / `_ahaze` in a view's name; a name ending `_apair` takes approved, A, A + B at one instant; cost rows for A, for A + B and for the gale floor on.

Weak points known before any run:
- The curve's numbers are the director's to tune and sit in code fields, not in a sheet data row: my rows carry only on/off. NEEDS A HOOK for number rows.
- Over a wall: the map knows a wall's height only within about 3 m behind it. Farther into the lee the snow aloft is still cut at every height.
- At 2.5 m the streamers pass his camera. They fade over the last 3 m before the lens (as today); whether that flickers is not known until a clip.
- The haze is the part most likely to read as a wash or to cost: its price is its area on screen.
- A straight streamer before a face no longer follows the air sliding along the wall.

## Run g26 (1 Jan, 18:16:15 to 18:18:47, one other editor running): first compile of the height curve, haze, smears and the map slices (4e5c012b9)

Compiled at the first try: 0 errors, 5 PASS 0 FAIL, switches off = today (0 difference). No cost numbers (not alone). Switches: `hazebest+snowbest+colour2`, gale floor off in the open and slope views, on in the wall views; the wall views use stand-in boxes.

- **Step A at 14 m/s, open ground, player height: YES, it reads as 2 m and more.** Wisps cross the trunks at chest and head height. `wind15_open_14ms_height_A_30fps.webp`.
  - Weak: the whole ground goes nearly white. More of it is covered than in the approved gale, so the blue shadow and the snow's grain are lost under it. It leans toward the wash he rejected before.
  - Weak: in one of four frames I opened, a bright round blot sits low in the picture: a streamer passing close to the lens. So the lens doubt is real: it does flash.
- **The curve at 10 m/s:** nearly the same as today (0.5 m), so the step from 10 to 14 is large. That is the curve as ordered; he may want 10 m/s higher.
- **Step B, the haze on top: NOT PROVEN either way.** In stills it is hard to tell from A alone; it adds no clear grain and no clear wash. `wind15_open_14ms_height_A_haze_30fps.webp`.
- **The slope gale, same instant, approved / A / A + B:** the three differ little from this camera; A adds some height on the far left. This view does not show the change.
- **The smears on the wall: better, still NO.** `wind15_wall_along_face_smears_30fps.webp`. Not cotton balls any more: soft grey blots smeared along the face, joined. Most of the hard-cornered rags are gone (one is still there in one frame of four). "Lift a bit before it hit the wall": not clearly. "At the wall it curl up": no, it reads as smoke stains on the wall, not a roll.
- The map slices: compiled and the wall views still show the wall blocking; their timing waits for the alone run.

## Runs g27 to g31 (wind16): a higher curve, the four mends, falling snow in the view

Order wind16 (the director on the first height curve: "I think wind this strong can even be higher .. can we see it with snow too ?").
Code: `f15305b7d` plus the bench's falling-snow lines of this commit. Pictures only, no cost numbers.

| run | time | others | what | result |
|---|---|---|---|---|
| g27 | 19:16:11 to 19:19:00 | 1 | the whole picture set | compiled first try, 5 PASS 0 FAIL, off = today 0. NO FALLING SNOW in any frame |
| g28 | 19:20:49 to 19:22:02 | 0 | one view, counting particles | the old flakes: 8 000 alive, drawing switched OFF; the newer falling snow: 0 alive |
| g29 | 19:22:52 to 19:22:56 | 0 | a log line | DID NOT COMPILE (my line named another team's part; the bench may not) |
| g30 | 19:23 to 19:24:36 | 0 | the same, read by name | the falling snow's driver: "share given away 1", near flakes off |
| g31 | 19:25:16 to 19:27:38 | 0 | the whole picture set again | 0 errors, 5 PASS 0 FAIL, off = today 0 (both views). Falling snow alive and seen |

### What is weak, first

1. **The ground still goes nearly white** in about half the frames once the falling snow's fog is on. Without it (still 1 of the sheet) the blue shadow and the grain survive at his feet, so mend (a) works on my part; the whitening that is left is my low sheets farther out plus the weather's fog.
2. **20 m/s (8 m) is hard to tell from 14 m/s (4 m).** The veil above head height is too faint to read as height; what reads is the low layer, and that is the same in both.
3. **The far forest is still a pale wall in the snow views.** That is the fog of the weather row (6 to 45 m), not my veil. See "what the bench does" below: I had to pick a fog.
4. **Bars:** fewer and broken, but level bright bands still cross the left trunks in some frames.
5. **The falling snow is thin and reads as a few white dashes** on the dark trunks, almost unseen against the pale air. It is the game's, not mine.
6. The lens blot: none in the eight clip frames opened (two clips, frames 15, 65, 115, 165).

### The game's falling snow: what I found

- It is NOT the particle rain in `Snow/SnowRig.cs` ("Falling snow"). That one runs (8 000 alive) but `Weather/Look/SnowIntensity.cs` hides its drawing and draws the falling snow itself: "Wind streaks", "Near streaks", "Near soft flakes".
- **It reads the world's one wind** (`Weather.WindMs`, `SnowRig.WindToward`), not the wind field. In the open its direction and speed agree with my blown snow. At a wall or in a lee it will not bend or stop. Nothing was faked: no second wind.
- **The game has no gale row and no 20 m/s row.** Rows: snowfall (5 m/s, held at 2 m/s by the mild day), blizzard (15 m/s, 3 500 flakes a second, 8 cm an hour, fog 1 to 14 m).
- **In the bench's day nothing fell**, even with the blizzard held: the driver's `YieldShare` (the night look test's hand-over number) stood at 1, which multiplies the count to 0, and `NearOn` was off (the mild day's rule). NOT CHECKED whether the share also stays at 1 in the real game by day; if it does, that is a fault for the falling snow's owner.
- The game also has its own "Ground-blown snow (snow ladder)" particles (4 000 to 9 700 alive). Their object stood 1 100 m from the camera, so they are not in these pictures. Two ground-blown snows exist; one force should mean one.

### What the bench does in a `_snow` view (all in memory, put back after the view)

- holds the blizzard row, with its wind set to the view's m/s (14, 20), so the weather, the falling snow and my look have ONE speed;
- uses the snowfall row's fog (6 to 45 m) instead of the blizzard's own 1 to 14 m, or nothing of the height could be seen; `_wout` keeps the row's own fog (the true white-out, extra sheet, still 4);
- sets the driver's share back to 0 and its near flakes on, as the night rule does for hard weather.

### Switches of each picture (base set `hazebest+snowbest+colour2`, all else off)

| file (reports/lead/day-look-1/haze/) | m/s | switches / name flags |
|---|---|---|
| wind16_gale_14ms_higher_curve_falling_snow_30fps.webp | 14 | look.snow_aloft, look.snow_aloft_high, falling snow (`_c2_aloft_snow`) |
| wind16_blizzard_20ms_higher_curve_falling_snow_30fps.webp | 20 | the same |
| wind16_sheet_four_stills.jpg, still 1 | 14 | look.snow_aloft |
| still 2 | 14 | look.snow_aloft, falling snow |
| still 3 | 14 | look.snow_aloft, look.snow_aloft_high, falling snow |
| still 4 | 20 | look.snow_aloft, look.snow_aloft_high, falling snow |
| wind16_sheet_extra_stills.jpg (for the Lead) | 14 / 14 / 10 / 15 | none (the approved gale) / aloft + high / aloft + high / aloft + high with the blizzard row's own fog |

Camera: the wind15 one (x 70, z -1094, looking 185, pitch 3, eye 1.7 m, field of view 60).

### The levers, with the real fact beside each

- `look.snow_aloft_high` (off): heights 0.2 / 1 / 4 / 8 m at 6 / 10 / 14 / 20 m/s. In life blown snow stays under knee height in a fresh wind, passes head height in a gale, and in a blizzard fills the air tens of metres up, so that ground and sky cannot be told apart.
- Near the eye the low layer is 35 % at 2 m, full from 12 m: in life one sees one's own boots through drifting snow and loses the ground some metres out.
- Above head height the snow is greyer and thinner: in life high blown snow is a veil that dims what is behind it; it is not bright like the dense layer at the ground.
- Nothing of it is drawn within 1.5 m of the eye.

## Runs g32 and g33 (1 Jan, 21:05 to 21:11, one other editor running): the wall as a RAMP (`look.snow_wall_ramp`, OFF)

Both runs: 0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference in both views). No cost numbers (not alone).

**What it is.** No separate wall pass any more (no ribbons, no puffs, no smears). The ordinary streamers themselves take a height from where each of their points stands: nothing in the open, rising over the 3 m before a windward face, the wall's height plus a hand over its top and for 2 m behind, then down into the lee. Where the lift is strong (a face's middle) they keep the wind's way and go over; near the ends they turn and go round, and the stream off each end is stronger and longer. REAL: air cannot pass a wall; it slows, rises before the face, goes over the top as a sheet and drops into the still air behind, where its snow falls out (that is why a drift grows behind a wall); the air squeezed round the ends runs faster than the open wind.

**Weak points first (g33, the mended one).**
- The stains on the face are gone: the wall's face is nearly clean, a few thin pale wisps cross it. That part of the order is met.
- "Lift before the wall": weak. The ground snow brightens and piles toward the foot; a rise of separate streamers is not read at a glance.
- "Curl up at it, over the top": weak. A few small white marks stand over the top edge, some still with hard corners. It is not a sheet coming over.
- "Spread round the ends" (45 degrees): a soft pale stream passes the near end; no stronger than in g24.
- g32 (first try) drew long straight steep bars across the face: the rise sat in the last metre and a streamer has only four pieces. g33 spreads the rise over the 3 m and makes every streamer near a wall a short piece (1.3 to 1.8 m).
- The wall is a stand-in box.

**Switches per picture.** Bench set `hazebest+snowbest+colour2`, wind 14 m/s, `look.snow_aloft` on, `look.snow_wall_ramp` on (wall ribbons then not drawn), gale floor off. `wind17_wall_45deg_ramp_30fps.webp`, `wind17_wall_along_face_ramp_30fps.webp`, `wind17_B_wall_ramp.jpg`: as said. `wind17_A_wall_today.jpg`: the same without the ramp (ribbons on).

**Levers.** The rise's start (3 m, from the blocker rule's lift zone), its shape (`GesRamp` in the plume shader), the hand over the top (0.25 m), the short piece length near a wall, the end stream's gain (0.8 more, 0.5 longer).

## Run g34 (1 Jan, 23:25:39 to 23:27:47, one other editor running): contact shade (`look.ao_more`, `look.ao_strong`, both OFF)

0 compile or shader errors, 5 PASS 0 FAIL, switches off = today (0 difference in both views). New file `AoLook.cs`: it changes the renderer's ambient occlusion numbers in memory only while a switch is on and puts today's back when off; `PC_Renderer.asset` is not edited.

**The renderer.** The bench's play run found `PC_RPAsset: PC_Renderer` as the pipeline in use, with today's 0.4 / 0.3 / 0.25 (intensity / radius / direct light). The project's current quality level is "PC", which names `PC_RPAsset`, whose only renderer is `PC_Renderer`. Not checked in a built game; no script in `_Survival` picks another renderer.

**Settings.** MODEST 0.7 / 0.4 / 0.25. STRONG 1.0 / 0.6 / 0.5. Not tuned further than the order's numbers.

**Weak points first.**
- The change is small in both views. On the snow (trunk feet, the box's foot, the boots) MODEST and STRONG are hard to tell from today at phone size.
- STRONG puts dark grain on the body (arm and side mottled). The feature runs at its lowest sample setting (1) with the lowest blur; a stronger shade shows that noise. MODEST shows a little of it on the arm.
- No halo on the snow and no change in the fog in these stills. Flicker in motion is NOT checked (stills only).
- The hull is a stand-in box and the body is the grey-box body; neither has the small corners that contact shade shows best.

**Cost (not alone, so only a bound).** 150 draws at 1920 x 1080, today / modest / strong / today again. Box view: 6.76 / 6.47 / 6.58 / 6.49 ms. Forest view: 8.48 / 8.70 / 8.45 / 8.35 ms. No difference outside the noise (about 0.3 ms): the numbers change strength and reach, not the amount of work.

Pictures: `haze/ao_hull_three.jpg`, `haze/ao_forest_three.jpg` (bench set `hazebest+snowbest+colour2`, wind 2 m/s).
