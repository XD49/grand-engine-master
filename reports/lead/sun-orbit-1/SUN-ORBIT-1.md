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
