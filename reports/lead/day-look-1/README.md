# DAY-LOOK-1: the sun's path and the day's light (Coder 7, 1 Jan 2027)

The director: "If there is a way to make it look more realistic and beautiful. Please try and propose it too. The problem is i think we have to have consistent sun direction too. If we are going to have the sun going up and down. According to real world directions."

Four switches, all OFF by default. OFF = today in every pixel (checked: white noon forest 0, white noon open 0, midnight 0 pixels differing).
Stills: `stills/day_<weather>_<time>_<camera>.png` (on disk, not in git). Cameras: gs1 forest looking north, gs4 forest looking south, go open ground looking south. Every still carries a compass mark (up on the rose = where the camera looks, red = north, yellow dot = where the light comes from) and the clock.

## Weak points first

1. **The game has no clear day.** By day the night rule sets the mild weather (snowfall) every frame; without that rule the expedition turns Clear back to snowfall (the director's 12-17 rule: snow always falls). So "low winter sun on a clear day" can only be seen in the bench, which held a clear day in memory. It is the best-looking thing here (`stills/day_clear_noon_go.png`) and the game cannot show it today. Whether a clear day may exist is not mine to decide.
2. **On the white day the path alone changes almost nothing**, as expected: no cast shadow (dayShadow 0), flat snow takes the air colour. Only his body and the trunks are lit from another side.
3. **Bright overcast at noon greys the ground more than it draws shadows** in the forest: many soft trunk shadows add up to a darker floor. On open ground and at sunrise and sunset the long soft streaks read. The pale bright patch in the sky is built but NOT SEEN in any still: the play camera looks down and the sun is 12 degrees up. Unjudged.
4. **Twilight is a tint, not a sky.** Air, snow and ambient go blue and a faint warm band lies where the sun went. First try was far too blue; toned down once; still by eye. In the clock's last 90 s of day only; the morning one is built the same but not shot.
5. **Moon path: the night is dark, so the stills are near black**; the only visible change is which way the faint shadows fall. Phases are ignored (always a high full moon). The moon disc in the CLEAR night sky is the rig's own and is NOT moved by my lever: needs a hook (below).
6. **Not built:** the sky gradient and cloud layer, ice in the air (diamond dust, halo, sun dogs, light pillars; not verified either), real shafts in mist under the low sun. Sunrise and sunset on the clear day are shot but I judged only noon closely.
7. Cost numbers are from a run that was NOT alone. Laptop unmeasured.

## The one compass rule

`WorldCompass` in `Look/Forest/SunPath.cs`: 0 = north = +z, 90 = east = +x, 180 = south, 270 = west; height in degrees over the horizon. The sun, the moon, the sky glow, and the global `_GE_SunTo` (for shafts and snow shade) are made there.
How the others sit on it (not moved):
- Wind: `ClimateProfile.windTowardDeg` = 90 and the born snow's `bornWindTowardDeg` = 90 are on the SAME compass and say where the wind blows TOWARD: east. So the prevailing wind is a west wind (it comes from 270). Fronts veer it.
- The game's own fixed sun (`keptSun`): comes from 135 (south-east), 38 degrees up, all day, in every weather but CLEAR; the night's "moon" light comes from the same side.
- CLEAR look: sun rises 120, sets 240, noon 22 degrees; its moon light comes from 20 (north), 55 degrees up.
- Crash wind frame: not looked up yet. OPEN.

## The levers

| Switch | Real fact | What it does | What changes in approved looks when ON |
|---|---|---|---|
| `look.sun_path` | Far north in midwinter the sun rises in the south-east, stays low over the south and sets in the south-west; at noon it is only about 12 degrees up, so shadows are very long all day | One path every day in every weather: rise 135, noon 180 at 12 degrees (own row `NoonDeg`), set 225. Weaker near the horizon | White day: light side of bodies and trunks moves; no shadow, snow tone unchanged. CLEAR: sun 12 instead of 22, rise/set 135/225 instead of 120/240, shadows much longer. Night unchanged unless the moon switch is on |
| `look.twilight` | After the sun sets the sky alone lights the land for a while: everything turns blue, with a warm band where the sun went (the blue hour; long in the far north) | The sun is under the horizon for the first and last 90 real seconds of the clock's 20-minute day (54 clock minutes each end, taken from the look of the day only). The clock, cold and enemies are untouched | The white day's first and last 90 s turn blue with no direct light |
| `look.moon_path` | The winter full moon rides high where the winter sun rides low, and rises opposite the setting sun | Night light from a moon rising north-east (45), 50 degrees up in the south at midnight, setting north-west (315) | Night shadows fall the other way; darkness unchanged |
| `look.day_overcast` | Under thin cloud you can tell where the sun is: a pale bright patch, and soft faint shadows | Cast shadow at 0.4 strength by day, lit side slightly warm, blue-grey shade, a bright patch in the air at the sun's place | The white day gets soft shadows and a slightly greyer forest floor. This is the one that breaks "no shadow by day" |

12 against 22 degrees: `stills/day_clear_noon_go.png` (sets sunpath and sunpath22) and `stills/day_white_noon_*.png`.

## Cost (home PC, 1080p, white noon, forest; `day_cost.csv`; not alone)

today 7.448 / 6.347 ms (two readings, so the noise is about 1 ms); sun path 7.195; overcast 6.916; path + overcast 7.191; twilight 6.748; moon 7.112. No lever stands out of the noise. Overcast turns the sun's shadow pass on by day, which the white day does not pay today: that is the real cost and it needs a clean run to measure.

## Hooks needed (not mine to edit)

- `One/OneRig.cs` `ApplyLight`: read the path instead of my lever overwriting the sun's rotation a frame step later (order 7000 after 5000; works, but two writers).
- `One/ClearLook.cs`: the CLEAR sky's moon disc and night light direction should read `look.moon_path`.
- `FireScene/Night/NightScene.cs` and `Camp/Expedition.cs`: a clear day cannot exist; see weak point 1.

## Files

`Look/Forest/SunPath.cs` (compass + levers), `ForestLook.cs` (calls it), `ForestLookSheetRows.cs` (rows), `Resources/ForestAirVeil.shader` (sun patch, horizon band), `Editor/ForestLookBench.cs` (`-flMode day`, parts white, clear, cost), `reports/lead/day-look-1/make_day_sheets.py` (compass and clock stamp).
