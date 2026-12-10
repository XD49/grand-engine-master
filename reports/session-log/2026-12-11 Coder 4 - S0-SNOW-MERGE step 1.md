# S0-SNOW-MERGE step 1: Survival_One (Coder 4, 11 Dec)

- **Branch:** survival/snowmerge. It is merged with explore/frontier-ring1 at 4cbf7a2e (BORN-DRIFT and S0-FIRE stage 1).
- **Scene:** `Assets/_Survival/Scenes/Survival_One.unity`
- **Stills and video:** `reports/playtest/2026-12-11_s0one/` (01-14, `s0one_day_night_clear.mp4`)
- **Checks:**
  - Full EditMode suite: 787 tests, 786 passed, 0 failed. The only test not run is `RuleTests.PlayerText_HasNoCasinoWords`, which was already marked skipped.
  - `OneSceneTools.Check`: ONE CHECK PASSED, 0 errors.

## Cons first

**Snow and drift**
- The drift fits in 1.5 ms a frame, but only because each step is spread over about 15 frames.
  - In total a step costs about 2x the old one-shot step: 19-25 ms of work against 8-17 ms.
  - About 17 frames in 16,000 still reach 2 ms or more; the worst is 3.7 ms.
- The window's open edges use a 60 m band of snow beyond the edge. Snow blown out of the window is spread thinly over that band, so a drift that should pile just past the edge is smeared instead.
- In a blizzard the ground chunks fall behind: 30-50 chunks wait to be redrawn. You can see far snow catch up.
- Snow debt (snow that should build up outside the window and be paid back later) is still not done.
- Drifts are blockier at 1 m. The shovel cuts at 0.5 m.

**Born-drifted snow (new default in Survival_One)**
- It costs about 190 ms on the main thread each time the valley is built, which includes R (start over). It is not threaded.
- It replaces the hand-made hollows and drift banks. With one prevailing wind (blowing toward +x, the live drift's starting wind), the valley's west side is scoured and the lee side is deep. Snow here reaches 3.26 m at most.
- Survival_One is a closed valley, so the born drift sees no snow coming in over its edges. Coder 3's re-scaling keeps the total exact: 15315.8 m3 before and after.

**Day and night**
- The sun only moves in CLEAR. In the other three weathers the light changes, but the shadows stay fixed.
- The ground material colours do not follow the light.
- Feels-like is smoothed (SNOW-UI-1), so after an N jump it trails the air by some seconds.

**CLEAR**
- **Map edge:**
  - With fog at 80-650 m, the whole 194 x 244 m valley shows.
  - Its rims end in flat plateau shapes at the horizon; they are visible in 12_clear_midday.
  - Nothing lies beyond them. CLEAR needs the big world (or a far backdrop) before it can be shown to players.
- **Distant terrain detail:** at a distance the 0.5 m ground mesh reads as smooth grey-white shapes. There are no props, rocks or trees.
- **Chunk redraw:** at midday 8 chunks were waiting after a jump. They redraw within a second, but in CLEAR you can see it happen.
- **Shadows:**
  - Cast shadows end at 50 m (the URP shadow distance).
  - The valley has no peaks to catch the first light, so "high ground lit first" is weak.
  - Most of the orange-against-blue comes from how slopes face the sun.
- **Cold:**
  - −46 °C before dawn is extreme. It is harmless for now, but it will need care once cold does harm.
  - CLEAR uses the night swing x1.5: −28 °C in the afternoon, −46 °C before dawn.
- The sky is a custom skybox, used only in CLEAR. The other presets keep their solid washed-out colour exactly as before.

**Saves**
- F5/F9 save the ground, snow, player, weather and clock, but not footprint marks.
- The save is a debug tool only: one slot, in `Application.persistentDataPath`.

## What was done

1. **The Survival_One check runs to the end and passes.**
2. **The window edge keeps its snow.**
   - Snow that leaves over an open downwind edge goes to the snow beyond.
   - Snow arriving over an upwind edge is taken from the snow beyond.
   - Through a storm, the whole grid's change equals the snow that fell to within 0.000 (tested).
3. **The drift is under 2 ms a frame.**
   - Each step is sliced row by row against a 1.5 ms budget.
   - Measured: drift p50 1.51 ms, p99 1.65 ms, max 3.69 ms.
4. **A 30-minute day and night clock** (20 min day, 10 min night, turns of 2 min).
   - The light goes from the white day to a dark night.
   - The air cools into the night and feeds feels-like, with no harm.
   - Settings are in `One/Settings/OneDaySettings.asset`.
5. **Debug save on F5 / F9.**
6. **CLEAR weather (key 8):**
   - a deep blue sky
   - a low sun that moves
   - about 105 s of orange light after sunrise and before sunset, with blue shadow
   - a dark night with stars
   - the coldest temperatures
7. **Trunk merge:**
   - There is one copy of the drift rules: Coder 3's `DriftGrid` in `Core/DriftRules.cs`, with my open edges and slicing on top. `Snow/DriftSim.cs` is a thin wrapper.
   - With no edge open, BornDrift's maths is unchanged; Coder 3's tests pass.
   - The cell layout is unchanged.
   - Survival_One now starts with born-drifted snow: `ValleySettings.snow.born`, which is off by default and on in OneValleySettings.

**Temperatures measured in the check**

| Weather | Afternoon | Before dawn |
|---|---|---|
| CLEAR | −28 | −46 |
| Blizzard | −26 | −38 |
| Snowfall | −19 | −31 |
| Calm | −16 | −28 |

## Keys (for the director)

| Key | What it does |
|---|---|
| WASD, Shift, mouse | walk, run, look |
| 1 / 2 / 3 / 4 | shovel / pick / raise / level (click = swing; T stake, E stake, B big brush, G sizes) |
| 5 / 6 / 7 / 8 | calm / snowfall / blizzard / **clear** |
| [ ] | turn the wind 45° |
| Y | time x1 / x10 / x60 |
| N | clock +3 min |
| Shift+N | jump to the next dusk or dawn |
| P | pause the clock |
| F | light a fire in front of you |
| F5 / F9 | debug save / load |
| R | start over (a fresh valley) |
| H | hide the help |

## Stills

- **Born-drifted ground:** 01-07, the tracks, dig, calm and blizzard set.
- **Washed-out day and night:** 08 noon, 09 dusk, 10 night.
- **CLEAR from the highest ridge:**
  - 11 first light (06:42)
  - 12 midday (12:23)
  - 13 last light (17:57)
  - 14 night (01:00)
- **Video** (`s0one_day_night_clear.mp4`):
  - part 1: a snowfall walk through dusk
  - part 2: CLEAR first light at x60

## Open, for later
- Thread the born drift, or cache it per seed, so that R does not hitch.
- Snow debt outside the window.
- Footprints in saves.
- Snowfall should fill the prints in Survival_One (SnowPrints.Fill is not wired in OneRig).
- When CLEAR is rare and when it is shown is still undecided (the director's call).
