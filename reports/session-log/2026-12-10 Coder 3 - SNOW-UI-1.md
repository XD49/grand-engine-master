# 2026-12-10 Coder 3: SNOW-UI-1, the Survival_Snow HUD (display only)

Branch `survival/snowui`, off the trunk e72a0ddb. Stills and numbers are in `reports/playtest/2026-12-10_snowui/`. No rule changed: what the player feels is computed exactly as before; only what the screen shows is different.

## Cons first
- **The director has not looked yet.** "Feels like" now runs about 1.5 s behind a change on average (3 s window), and it takes the full 3 s to arrive. If that feels laggy, lower `hud.averageSeconds`.
- **The wind readout sits in the same centred line as "feels like".** When its text changes length (calm vs "wind 15 → 3 m/s from the left"), the big number shifts sideways a little. A separate fixed label would stop that; I kept it in one line so it is easy to remove (`hud.showWind`).
- **The wind direction is said relative to the view** (from ahead, from the left, ...). Nothing in the scene shows north, so degrees or compass points meant nothing. The words turn as you turn the camera.
- **The trend arrow (↑/↓) now follows the averaged number.** It still shows for a few seconds after a weather change.
- **Shelter is hidden unless it cuts at least 1 m/s and 20% of the wind.** So a weak 15 → 13 shows as plain "wind 13". The shelter % is gone from the screen; it is still in the logs.
- The walk test is one path (8 s out of the wall's lee in a blizzard). On it the raw whole degree changed 39 times and the shown one 14 times; the real change was −30 → −38.

## What changed
1. **"Feels like" is less jumpy:** a time-weighted moving average of 3 s (`hud.averageSeconds`, 0 = raw). On top of that, a hold: the shown whole degree only moves once the average is 0.3° past the half-way point (`hud.holdBand`), so it no longer flickers between −12 and −13.
2. **Wind readout beside "feels like":** small text, e.g. "wind 15 m/s from the right". The wind numbers use the same 3 s average.
3. **Shelter:**
   - Near calm (open wind under 1.5 m/s, `hud.calmMs`), the readout says "calm" and shelter is not shown. This is the case that confused the director: 96% shelter at about 0 wind.
   - When shelter matters, it shows as wind before → after: "wind 15 → 3 m/s from the left".
4. **One meaning for °:** ° is now only a temperature.
   - The chill sign reads "wind chill −8°".
   - The direction is in words.
   - The "wind N m/s toward D°" part is gone from the top-right line, which now shows only the weather, the air temperature, time and snow.

## Files
- `Snow/SnowHud.cs` (new): `SnowHudSettings`, `TimeAverage`, `SnowHud.Hold/From/Wind`. Pure.
- `Snow/Felt.cs`: `Reading.OpenWindMs` (the wind at that height with no shelter; display only).
- `Snow/SnowTestSettings.cs`: `hud` settings.
- `Snow/SnowRig.cs`: the averages, the new HUD text, and read-only `ShownFeltC/ShownOpenMs/ShownHereMs` and `HudBig/HudSigns/HudInfo`.
- `Snow/Editor/SnowSceneTools.cs`: `CheckHud` (menu GE/Snow/Check HUD). The Check no longer quits an open editor (it only quits in batch mode).
- `Snow/Tests/SnowHudTests.cs`: 5 tests covering:
  - the average flattens a ±3° jitter to under 0.5°, with a delay of about half the window;
  - a 0 s window gives the raw number;
  - the hold;
  - calm, shelter shown and shelter hidden;
  - the from-words.

## Stills (`CheckHud`, 1280x720, the HUD as drawn)
1. Blizzard, open floor: "feels like −38° ... wind 15 m/s from the right", "wind chill −17°".
2. Blizzard, behind the wall: "feels like −30° ... wind 15 → 3 m/s from the left".
3. Blizzard, after the walk out of the lee.
4. Calm, behind the wall: "feels like −12° ... calm", with no shelter and no chill.
5. Snowfall, open floor: "wind 5 m/s from the right".

## Keys
No new keys. The settings are in `SnowTestSettings.hud` (Inspector, live).
