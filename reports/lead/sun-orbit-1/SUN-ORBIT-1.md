# SUN-ORBIT-1, step 1: what the sun, the shadow and the light do today

Coder 7, 2 Jan 2027. Run o2, home PC, batch, alone (23:19-23:34), his play set (`reports/lead/joint-17-play/my-switches.csv`: day_haze, day_colour, day_dim ON; sun_path, twilight, moon_path, day_overcast OFF). No game code changed: one bench mode (`-flMode orbit`) reads the light each frame and takes stills.

## Weak points first
- Batch run, pictures drawn by the bench's own camera call, not a window. Nobody played it by hand.
- The DAY rows (07:00-17:40) were read with the clock's hand moved in 20 s steps. Dusk, the night and dawn (17:40 to 07:40) ran at the game's own speed, because the weather rule changes the weather at dusk by itself and a moved hand gives false numbers there (my first run o1 did, it is thrown away).
- One place (the start forest, -501 / -532), one seed, he stands still. Shadows were not compared between two places.
- In the three DAY stills the trunk shadows are in view but faint: the day sun is weak (0.15) and its shadow is half strength. That is today's look, not a fault of the still. The strong shadows he watched turn are the dusk ones.
- Brightness numbers are the mean of the whole picture (0-255), a rough measure.
- Pictures and the table are under `reports/lead/sun-orbit-1/`, not in git.

## The day, hour by hour (day = 1,200 s, 100 s per clock hour)
| clock | sun from (compass) | sun height | light strength | shadow strength | light colour r/g/b |
|---|---|---|---|---|---|
| 07:00 | 140 (south-east) | 1.9 | 0.075 | 0.40 | 1.00 / 0.95 / 0.89 |
| 09:00 | 155 | 7.6 | 0.153 | 0.50 | 1.00 / 0.97 / 0.93 |
| 12:00 | 177 (south) | 11.9 | 0.153 | 0.50 | 1.00 / 0.99 / 0.95 |
| 15:00 | 200 | 9.3 | 0.153 | 0.50 | 1.00 / 0.98 / 0.95 |
| 17:00 | 215 | 4.3 | 0.147 | 0.50 | 1.00 / 0.95 / 0.89 |
| 17:46 | 220 (south-west) | 1.9 | 0.069 | 0.41 | 0.96 / 0.92 / 0.87 |

- The sun crosses only 90 degrees of compass in the whole day (south-east to south-west), 0.075 deg/s. It never stands in the east or the west.
- It never climbs above 12 degrees. Strength, sky light (0.32) and fog (0.55, sight 220 m) do not change at all from 08:00 to 17:00.
- The warm cream glow toward the sun and the cream tint on sunlit snow are on at full all day (they are tied to "it is day", not to how low the sun is). See the south stills 2, 3, 4: the same warm horizon at 09:23, 12:23 and 15:23.
- So the whole day is one low warm sun that hardly moves: his "stuck at golden hour". The clock itself runs right.

## Dusk, second by second (the turn starts 17:48 = 1,080 s; the sun sets on its path at 1,140 s)
| s into the turn | the light comes from | height | turns at | shadow | sky light | sight | picture brightness |
|---|---|---|---|---|---|---|---|
| 0 | 221 | 1.9 | 0.08 deg/s | 0.40 | 0.28 | 178 m | 123 |
| 20 | 217 | 4.0 | 0.4 | 0.28 | 0.20 | 105 m | 113 |
| 40 | 206 | 10.9 | 0.8 | 0.26 | 0.10 | 47 m | 79 |
| 50 | 198 | 15.5 | 0.9 | 0.38 | 0.06 | 35 m | 60 |
| 58 | 192 | 19.6 | 0.94 | 0.48 | 0.035 | 30 m | 43 |
| 62 | 185 then 177 | 27-31 | jump | 0.69 | 0.027 | 46 m | 32 |
| 66-70 | 243 | 1.1 | jump | 1.00 | 0.020-0.014 | 50-38 m | 15 |
| 74 on | 20 (north-north-east) | 55 | jump | 1.00 | 0.012 | far | 16 |
| 240 (blizzard comes) | 150 | 40 | jump | 1.00 | 0.012 | 15 m | 48 (fog) |

### Where the second rotation comes from: four lights take the shadow in turn
1. **The look's sun path** (mine). Right until the turn starts.
2. **A blend toward the game's fixed night direction** (from 150, 40 high). From the turn's first second my code mixes the path with that fixed direction by the clock's "daylight" number. So while the sun is setting the light swings 30 degrees back toward the south and CLIMBS from 2 to 20 degrees, 12 times faster than the orbit (0.94 against 0.075 deg/s), and the shadows get shorter at sunset. This blend is my own code in SunPath: my fault.
3. **The clear weather's own sun.** At the second the clock says "night" (60 s into the turn) the night weather rule (NightScene, FREE-DAY-1) switches the weather to Clear for 3 minutes. The clear look (One/ClearLook) has its OWN sun (rises 120, sets 240, noon 22 high) and takes the light: from 243, 1 degree high, shadow at full strength. Long black shadows appear across the snow in one step (still `today_dusk_d062.jpg`).
4. **The clear weather's moon**, 12 s later: a fixed light from north-north-east, 55 high, shadow full. Then, when the 3 clear minutes end and the blizzard comes, the game's fixed night light (150 / 40) again.

None of it is the haze stretch in SunPath lines 254-265: that does nothing in his set (its row is 1).

### Why dim goes to black so fast
- The curve: the clock's daylight number is one smooth S over the 120 s turn, and EVERY light row (sky light, sun strength, fog colour, sight) is a straight mix by it, all at once.
- Sky light falls 0.28 to 0.035 in 58 s, and is at its floor 0.012 at 74 s. Sight falls 178 m to 30 m in the same 58 s.
- In pictures: brightness 123 at the start, 60 at 50 s, 15 at 70 s. So "barely see" to "nothing" is about 20 s (8 clock minutes), and the whole dusk is about 70 s.
- The floor is near black (16 of 255) and stays there through the 3 clear minutes, 19:00 included.

## Dawn (the mirror)
- Night light (150 / 40) until sunrise on the path (05:48). Then one step to 141 / 19, and the light SINKS from 19 to 2 degrees over the next 60 s while the sun is rising (the same blend as 2 above, backwards). Sky light 0.012 to 0.32 in about 70 s.

## Pictures (1920 wide, big label, opened by me)
- The six by the clock, looking north (shadows toward the camera side): `today_north_1_dawn.jpg` ... `today_north_6_60s_after_sunset.jpg`; sheet `today_north_sheet.jpg`.
- The same six looking south (toward the sun, the all-day warm glow): `today_south_*.jpg`; sheet `today_south_sheet.jpg`.
- Dusk steps: `today_dusk_d000.jpg` ... `d300.jpg`; sheet `today_dusk_sheet.jpg`.
- Every frame's numbers: `today_orbit.csv`.

# Step 2: the plan, for the Lead's yes (nothing built yet)

Switch `look.sun_orbit`, OFF by default; OFF = today's picture, checked equal by pixel. ON only changes look values (light direction, strength, colour, sky light, fog colour). Cold, fire and night rules keep reading the clock as today. One world sun from the world clock: nothing per player (co-op: every player sees the same sun at the same world time).

1. **One orbit.** The sun moves on one tilted circle at one even speed: up in the east (90) at sunrise, highest in the south (180) at noon, down in the west (270) at sunset. 180 degrees in 1,200 s = 0.15 deg/s, the same at sunrise, noon and sunset. Real fact: the sun does move at one even speed across the sky (15 degrees an hour); a shadow is a clock hand.
2. **The shadow always comes from that sun.** No blend with any other direction, ever. The look writes the light last in the frame, so with the switch ON it also overrules the clear weather's own sun and moon (3 and 4 above). As the sun nears the horizon only the shadow's STRENGTH fades to nothing; its direction keeps turning at orbit speed.
3. **The moon.** Its own single circle (opposite the sun, same even speed). Its shadow fades in only after the sun's shadow has reached zero, and fades out to zero before the sun's returns. There is always a moment with no shadow between them: a live shadow never turns to another light.
4. **Dusk and dawn as rows (seconds, with ranges):**
   - `dusk starts before sunset`: 150 s (range 60-300). Today about 60.
   - `dusk goes on after sunset`: 150 s (range 60-300). Today about 14. Real fact: after the sun is down the sky stays light for a good while (twilight), longest in the far north in winter; snow keeps it bright.
   - `darkest night, sky light`: 0.03 (range 0.012-0.08). Today 0.012 = near black. Real fact: a snow field at night is never black; snow throws back what little sky light there is.
   - Sky light, fog colour and sun strength follow the SUN'S HEIGHT through those stretches, one eased curve, not the clock's 120 s S.
5. **Noon height as a row**: `sun height at noon`, 12 today (range 8-35). I make stills at 12, 20 and 28 (morning, noon, afternoon each) so he picks. Real facts: at 12 a 10 m trunk throws a 47 m shadow at noon, at 20 a 27 m one, at 28 a 19 m one. 12 is midwinter far north; 28 is a southern winter.
6. **Golden hour is an hour.** The warm sun tint, the cream on sunlit snow and the warm glow get tied to the sun's height (full under about 4 degrees, gone above about 10; two rows). With noon at 12 that is about the first and last 2 clock hours warm and the middle neutral white; with 20 or 28 the warm part is shorter. His white day, fog and blue snow shadow stay as they are.

### What I cannot do from the look alone (hooks in files not mine)
- **Sight (fog distance) at dusk** collapses 178 m to 30 m in 58 s in DayLook (Weather team). It is sight, so maybe a rule, not a look: I leave it unless the Lead says the look may ease it. If it stays, dusk will still close in fast even with eased light.
- **The 3 clear minutes at dusk** (NightScene) stay; I only overrule their light's direction. Their far sight and stars stay.
- **Night begins on the clock at the same second as today** (rules unchanged). The sun on the new orbit sets at that same second.

### Weak points of the plan
- East to west through south at a 12 degree noon means the sun spends long near the horizon at both ends; the warm part of the day stays long unless he picks a higher noon.
- The look overruling the clear weather's light is a second writer on the same light: it works because I write last, but the clean mend is for the game to have one sun. That is a later job for the owners of ClearLook and OneRig.
- Cost: nothing new is drawn; no cost run planned unless the Lead wants one.

---

# STEP 2 (3 Jan): look.sun_orbit + look.dusk_sight_ease, built, both OFF by default

Run p4, batch, his switches + the two new ones, seed 1, his start forest. Numbers: `orbit_on.csv` (per second), `orbit2_bench.txt`. Pictures (not in git): `orbit_strip_south.jpg`, `orbit_noon_height_12_20_28.jpg`, `orbit_half_arc_45_vs_90.jpg`, `orbit_dusk_north.jpg` (and `view_*` at 1920 wide).

## Weak points first

1. **At noon height 12 the shadows do not read as a clock hand.** On the strip (camera south) the trunk shadows at 09:00, noon and 15:00 are faint smears; the direction is right by the numbers (sun 128, 180, 220) but he will not read the time from them. At 20 they show, at 28 they are plain bars that clearly turn. The reason is not the orbit: his day is overcast (shadow strength 0.50, light 0.153) and a 12 degree sun makes shadows 4.7 times the trunk's height, thin and washed. My position: 20 is the lowest value where "tell the time from the shadow" works.
2. **The strip's first and fifth pictures are sunrise +60 s and sunset -60 s, not the exact seconds.** At the exact second the sun is on the horizon and by design gives no direct light and no shadow, so there is nothing to show.
3. **Dusk is gradual now but not even.** Picture brightness looking north (mean, 0 to 255): 130 (-150 s), 121 (-60), 110 (-30), 83 (sunset), 47 (+30), 33 (+60), 21 (+100), 16 (+150). Today it fell 123 to 15 in 70 s. The steepest part is still sunset to +30 s (83 to 47), because the game's weather rule turns the weather to Clear at the second of sunset (NightScene, 3 clear minutes): the white fog that carried the brightness goes away in a few seconds and the colour turns from white to blue. I did not touch that rule. Easing it needs the weather owner.
4. **Sight at dusk opens, it does not close.** Drawn fog end: 220 m by day, 280 m at -60 s, 332 m at -30 s, 111 m at sunset, 785 m at +30 s, 850 m after (Clear), then 15 m when the blizzard comes. The fall from 178 m to 30 m in 58 s is gone from the picture, but the 280 and 332 m are wrong (farther than day): the night sight the look held came from the bench's own night visit in Clear weather. In a real play the held value comes from the last dawn; I did not prove that case. The snap 850 m to 15 m when the blizzard starts (about +180 s) is the weather's own and stays.
5. **Ambient is not monotonic at the Clear change**: sky light 0.161 at sunset, 0.183 at +30 s, then down. Largest step 0.024 in one second (at +3 s). The picture still gets darker through it.
6. **The night row and the day row are read from what the game shows** (night at clock daylight 0, day at 1 in the day's weather). A start at hour 20 has seen no day when the first dawn comes: the look then uses the rig's plain day settings until a real day has stood for some seconds, so the first dawn after a crash start is a little off in colour. Not run.
7. My first three runs were wrong and are thrown away (night values taken from the rig's settings made the moon 15 times too strong; a compile error; a night row polluted by Clear weather). Only p4 counts.
8. Batch only, one place, one seed, no hand play. Cost not measured (Unity was not alone).

## The one line he asked for: does a RULE read the fog distance?

Yes: the patrol's sight (CrashWatchRig.FogShare, used by CrashWatchOwnJob, CrashWatchPatrol, CrashWatchPatrolPlayer) and the watch beam (WatchBeamRig.FogShare) read RenderSettings fog start and end. So look.dusk_sight_ease changes ONLY what the game camera draws (set at the camera's begin, put back at its end); the number the rules read is untouched. Side effect: the searcher's and the beam's own fog tables are built from the rule's number, so for some seconds at dusk their beams fade by the un-eased distance while the world is drawn with the eased one.

## What was built

- **One orbit.** Sun: a circle through east (or the half arc row), its noon height in the south, west; even angular speed 0.150 deg/s. Moon: its own circle, up exactly while the sun is down, 0.300 deg/s (the night is half as long as the day). One light: the sun while it is above the horizon, else the moon. No blend of directions ever.
- **Proof by numbers, at the game's own speed** (895 seconds read, dusk -240 to +280 s and dawn -180 to +200 s, 881 of them with light or shadow above zero): the sun's light never turned faster than 1.000 of its orbit's speed, the moon's never faster than 1.000 of its own; fastest lit turn 0.300 deg/s (the moon). The light changes body twice (sunset, sunrise); at those seconds light strength was 0.0000 and shadow 0.000. Today's game: up to 0.94 deg/s with a live shadow.
- **Dusk and dawn.** The look has its own daylight: it eases over DuskBeforeS + DuskAfterS around sunset (and mirrored at dawn); sky light and fog colour mix the game's night and day by it. Sun light fades under 3 degrees, its shadow under 2; moonlight comes in as the sky darkens, its shadow between 2 and 8 degrees.
- **Golden hour is an hour.** Warm light is full under 4 degrees of sun height, gone at 10, with a 0.35 share left at noon.
- **OFF = as before.** Day numbers with both switches off equal the step 1 run made before this code (53 clock steps, largest difference 0.1, the rounding). Off, on, off at noon with time held: 0 of 2,073,600 pixels differ between the two OFF pictures (ON differs in 458,000). This proves the toggle restores; all new code is behind the switch.
- **Co-op:** one world sun and moon from the world clock; nothing per player. The drawn fog ease is per camera but comes from the same world values.

## Rows (code statics in SunPath, the bench sets them; no sheet helper exists for static numbers)

| row | now | range | real fact |
|---|---|---|---|
| OrbitHalfArc | 90 | 30 to 90 | 90 = rises east, sets west (only true at the equinox). A real midwinter sun at 12 deg noon rises south-east and sets south-west: about 45 |
| NoonDeg | 12 | 8 to 35 | noon sun height. 12 = far-north midwinter (shadows 4.7 trunk heights); 20 = 2.7; 28 = 1.9 |
| DuskBeforeS / DuskAfterS | 150 / 150 | 60 to 300 | real twilight at high latitude lasts much longer than in the tropics, because the sun goes down at a shallow angle. 150 s = 1.5 face hours each side |
| NightFloor | 0.03 | 0.012 to 0.08 | the least sky light. Snow under stars is never black: it reflects what little there is. The game's night shows 0.025 |
| SunFadeDeg / SunShadowDeg | 3 / 0.3 to 2 | | a sun on the horizon shines through far more air: weak, and its shadows go soft then vanish |
| MoonShadowDeg / MoonFadeDeg | 2 to 8 / 6 | | same for the moon |
| WarmFullDeg / WarmGoneDeg / WarmNoon | 4 / 10 / 0.35 | | light is warm only when the sun is low |
| OrbitMoonPeak | 50 | 20 to 70 | a winter full moon rides high when the sun rides low |

## What the look writes AFTER other owners' files (for their owners)

- **OneRig.ApplyLight** (One): the sun's rotation, strength, colour, shadow strength; ambient; fog colour; camera background. With the orbit on, the rig's fixed 150/40 light and its night/day mix by the clock are overwritten every frame.
- **ClearLook** (One, through OneRig): the clear look's own sun (rise 120, set 240) and moon (yaw 20, 55 up) are overwritten; on the rig's runtime copy of the clear sky material (never the asset) the look sets zenith, horizon, sun direction, sun colour and stars.
- **DayLook** (Weather): its fog distance is changed for the game camera's draw only; its `_GE_Wx` colour is scaled with the fog colour.
- **NightScene** (FireScene): nothing written; its 3 clear minutes at sunset stay and cause weak points 3 to 5.
- **Hooks owed:** sections for `look.sun_orbit` and `look.dusk_sight_ease` in `reports/gate/SWITCHES.md` (the gate's file). A way to read the weather's own night sight instead of working it back from the drawn number (Weather).

## THE MASSIF (read only, nothing built)

Weak points first: the skyline is the land's height function sampled every 25 m out to 8 km, from one standing place; trees not counted; "what he saw" is my reading of his words, I have not seen his screenshot.

1. **Directions from the start forest** (he at -501, -532; crash start 94 m away): the peak is at compass **137 (south-east)**, 2653 m away, 1022 m higher, 21 degrees up. The searcher: compass 137, seat 1829 m away, eye 34 degrees up, figure 1000 m. Today's sun path: rises at about 140, noon 177, sets about 220 to 240. New orbit: rises 90, sets **270**; with the half arc at 45: rises **135**, sets 225.
   So the sun does not SET behind the massif in any version. What he saw is either the morning (today's sun rises at 140, exactly under the searcher) or today's dusk fault, where the light swings to the rig's fixed 150. With the new orbit at half arc 45 the sun RISES right behind the massif; at 90 it rises 47 degrees to its left.
2. **Is far land drawn there?** No. His world draws far land to 1000 m (TerrainSettings.farRadius) and the day fog closes at about 220 m; the peak is at 2653 m. Nothing of the massif is drawn, no silhouette. Owners: the far land and its radius are Terrain's (FarLand, TerrainSettings); the figure is CrashWatch's.
3. **At what sun height would it hide the sun?** The land's skyline from the start, degrees up: east 90: 7.7; 105: 11.1; 120: 13.5; **135: 19.9; 150: 19.7**; 165: 15.2; south 180: 10.7. To the west the near slopes already stand 9 to 14 degrees up (225: 13.8, 270: 11.3, from ground 75 to 175 m away: he starts in a hollow). With the noon height at 12 a true skyline would hide the sun for nearly the whole day at the start. At 20 the sun clears the massif's shoulder a little before noon; at 28 about mid-morning (at 09:00 it is 17 up at compass 126, the skyline there is about 15).
4. **My proposal:** east-to-west orbit, massif in the south-east: the sun comes up BEHIND the massif. Dawn is a black massif with the searcher on top against the bright sky, direct sun reaches the start late in the morning, and the sunset stays open to the west. This needs the noon height at 20 or more, or the start never gets sun. For the look: one occluder angle per 15 degrees of compass as a row (24 numbers, first filled from the table above, far land only so a nearby bump does not switch the sun off); the sun's light and shadow fade over about 2 degrees as it passes under that angle, the sky light stays. It also needs the silhouette DRAWN (Terrain, or a cheap far card), otherwise the light fades for no visible reason. Not built; no order.

---

# STEP 3 (3 Jan): the director's three decisions. Item 1 done, plans 2 and 3 (no code yet)

## Item 1: noon height 28

New row `SunPath.OrbitNoonDeg = 28` (range 8 to 35), used only by the orbit. The older `NoonDeg` (12) stays for look.sun_path so that switch is unchanged. Half arc stays 90. The two switches are NOT yet ON in the joint-17 play set: that waits for plan 2, as ordered.

## PLAN 2: an even dusk, systemic

Weak points first:
- I have not found WHO darkens the night after OneRig (the night shown has moon 0.023 and sky light 0.025; the rig's own night row gives moon 0.35). I must find that writer before building, read only. Until then the look reads the night from what is shown, which is why Clear weather at dusk disturbs it.
- My way A below does not ease the falling flakes or the searcher's beams: they still change in 6 s. Only way B fixes everything.
- Even brightness is a target I can only reach by running and shaping the curve: two or three runs, about 20 minutes each.

Facts:
- **Who owns what.** The rule "Clear for 3 minutes at the second the clock says night, then the night weather" is `NightScene` + `NightSettings` (FireScene/Night; `duskKind` Clear, `duskCalmMin` 3, its tooltip: "so the far light is seen"). The change itself is `WeatherState.Set` / `Update` in Snow/Felt.cs: every number blends over `blendSeconds` = **6 real seconds** (Snow/SnowTestSettings.cs).
- **What jumps in those 6 s.** Clear share 0 to 1 (OneRig swaps to the clear look's light and sky; DayLook's day share drops to 0), fog distance to the clear preset's (drawn 850 m), flakes to 0, wind to 0.5, air to -24, snowfall to 0.
- **Which of those are RULES.** Air and wind (cold), snowfall (depth), fog distance (patrol sight and watch beam). Clear share and flakes are look only.

The plan:
- **One blend weight for the drawn weather.** The look keeps its own slow copy of the weather's LOOK numbers (clear share, fog distance), eased over a row `LookWeatherEaseS` (start 90 s, range 20 to 180). The rule numbers change exactly as today, in 6 s.
- **Way A, my files only, behind look.sun_orbit:** the orbit already writes the light, sky light, fog colour, clear sky colours and drawn fog distance; it will use the slow clear share instead of the weather's. No other file touched.
- **Way B, the real systemic fix, other owners' files, NOT mine to do:** `WeatherState` carries a second, slow set for drawing (clear share, fog, flakes) beside the rule set; OneRig, DayLook, the snow particles and the searcher's beam tables read the slow set. Every weather change in every biome is then even with no look switch. My position: A now, B ordered from the Snow owner when the look is approved.
- **Dusk from the world clock and sun height only:** already so (the look's daylight comes from the world clock; nothing per place). The day row and night row are per weather; the slow share mixes them.
- **Fault 3, sight only closes toward night.** Drawn fog end before sunset = the smaller of the day sight and the mix toward the held night sight; the held night sight is capped at the day sight until the sun is down. After sunset the Clear minutes open it, eased by `LookWeatherEaseS`. Proof: a bench pass that goes night, dawn, day, dusk in one go at the game's own speed around both turns, so the held value really comes from the last dawn; PASS only if the drawn distance never rises between -150 s and sunset.
- **Fault 4, sky light never rises during dusk.** Comes from the clear look's day row mixing in at once; gone with the slow share, and the bench checks it per second.
- **Target check in the bench:** mean brightness looking north every 30 s from -150 to +150; PASS if no step is above 15 of 255. Today's new numbers: 130, 121, 110, 83, 47, 33, 21, 16 (steps 27 and 36 fail).
- The blizzard's own snap to 15 m stays.

## PLAN 3: the massif hides the sunrise, outline drawn

Weak points first:
- The outline is a flat shape with no shading. Through fog that is honest (a far mountain in haze IS a flat pale shape). On a clear day it is a hard-edged flat cut-out where real land should be; the proper clear-day answer is Terrain drawing far land past 2653 m (his world draws 1000 m; the class default is 3000). That is Terrain's cost and choice.
- Showing anything at 2653 m through a 220 m fog bends the lock "heavy fog limits view". So its strength is a row per weather: nothing in a blizzard, faint in snowfall, strong when clear.
- The searcher on top is CrashWatch's figure. I will not draw it. Hook: its owner decides how the figure shows against the band.
- The cost of reading the land's heights is not measured yet.

The plan:
- **One skyline, by rule from the land, from wherever the player stands.** From the camera's place: 144 compass directions (2.5 degrees), heights read along each out to 8 km, FAR LAND ONLY (from a row `SkylineFromM`, start 400 m, so a nearby bump never counts). The result is one row of 144 angles. Read a few directions a frame, again when he has walked 50 m. Seed and world give it; nothing made for the start.
- **The sun hider uses the same row.** No hand-typed occluder rows: the angle under the sun's compass direction comes from the skyline; sun light and shadow fade over `SkylineFadeDeg` (2) as the sun passes under it; sky light stays; the haze glow is cut the same way. The moon likewise.
- **The outline.** In the look's existing full-screen haze pass: a pixel that is fully in fog or sky, looking lower than the skyline in its direction, is tinted toward a silhouette colour by `SkylineStrength` (per weather). One small texture read more in a pass that already runs.
- **Cost.** GPU: about nothing (one read in an existing pass). CPU: about 144 x 64 height reads per re-read, spread over a second; to be measured alone.
- **Co-op:** per player view (each camera has its own skyline row); world state none.
- **Owners.** Mine: the skyline row, the sun hider, the band. Terrain: the land's height function (read only) and how far real land is drawn. CrashWatch: the figure.
- **Stills** at dawn, 09:00 and noon from the start, in the approved look, come with the build, not with this plan.
