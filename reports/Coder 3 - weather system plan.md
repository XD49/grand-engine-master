# Weather system plan (for the director's yes — no code yet)

Coder 3, Wed 9 Dec. Builds on WX-0 (sheet `reports/playtest/2026-12-10_wx0_sheet.png`, note `reports/session-log/2026-12-10 WX-0.md`). Every number below is a knob.

## 1. Day and night clock
- **One cycle = 20 min day + 10 min night** (Lead's start; knobs `wx_day_min` 20, `wx_night_min` 10). The game starts at morning.
- **Dusk as it is today is the night.** Night = today's look, unchanged (director: "for the night it can be the same").
- **Two turns a cycle, each 2 min** (`wx_turn_min`): day → night at evening, night → day at dawn. The turns sit inside the day and night times, so a cycle stays 30 min.
- **What blends during a turn** (one blend number 0..1, eased): fog colour and distance (90 m by day ↔ 77 m at night); sky (solid air colour ↔ the DuskSky dome); sun strength and colour; ambient; snow colour, size and streak; how strongly pale snow takes the air colour; strength of the light pools on the ground (weak by day, full at night); the raider's light floor (`ring1_enemy_min_lit`, only needed at night).
- The clock is sim data, like STORM-1: one number, saved with the game, ticked in Fight's fixed step. The view only reads it.
- **Not in this plan, a design call:** whether night *does* anything (colder, more raids). As written it is look only. Adding "night is colder" is one line on the warmth meter.

## 2. Blizzard = STORM-1's storm
STORM-1 (`Ring1Storm.cs`, off today) keeps its rules: every 12-20 min, 3-5 min long, a 90 s warning that eases the look in to half. What changes:
- **Replaced:** in `IsoCamera.Fog` the storm *darkens* the fog (colour × `ring1_storm_dark` 0.55) and pulls sight to 8 m. By day the storm instead goes *toward the white air* (× `bliz_bright`) with sight 15 m. At night it keeps today's darkening, so a night storm is a dark storm. One knob for sight (`ring1_storm_sight_m`, 8 → 15); the WX-0 `bliz_sight_m` goes.
- **Replaced:** in `Ring1Mood` the storm's flake settings (size 0.45, streak, sideways wind, ×3). WX-0's grey streaks take over (one owner for the snow). The edge haze stays, but off the bottom of the screen so it stops washing out the player.
- **Kept, nothing new:** the cold. STORM-1 already drains warmth ×2 (`ring1_storm_cold_mult`) and burns stove fuel ×1.5. The heat field itself does not change.
- **Sound:** the wind loop exists (`FeelSound.WindLevel`, driven by the cold today). It rises with the warning and is full in the storm. No new sound file.
- **Raiders:** STORM-1 does not touch raids today, so raiders can already arrive inside a storm. Proposal: a knob `ring1_storm_raid_chance` (start 0.5): a storm brings a raid that starts at the edge of sight. Whether that is scary or unfair only play can tell.

## 3. Lights by day
Rule: **smoke by day, fire by night.** Smoke is a dark particle plume made in code (no new model). It shows against white air from far off; at night it is hardly seen, and the glow does the work.
| Light | By day |
|---|---|
| Home fire | Tall dark smoke column + glow ×2 by day |
| Field burners | Shorter smoke column |
| Mast lamps | The mast is already a dark post. Lamp head brighter by day (×3) |
| Raider red eye | Eye glow ×3 by day (the raider body already reads as a silhouette) |
| Colossus eye | Eye glow ×3 by day, so the red point stays on the black figure |
| Explore world brazier route (the bowls) | Each lit bowl has a smoke column: by day the route is a line of dark plumes you walk toward; at night the fires |
| Shot flashes | No change (LOOK-1b already keeps them off the snow) |

## 4. Floor pattern and hill-top band
- **Snow floor:** the dark wavy lines of the FrostGround pattern stay strong by day. Fade them toward the air by day with one knob in the WX-0 shader line (`wx_floor_pattern`).
- **Hill-top band:** the explore bench thins fog with height (×3 on the hill top), so the far ridge comes through as a dark band. By day and in a storm, cap that height factor (`wx_high_cap`) so the ridge fades into the air.

## 5. What the HUD seat must do (list only)
- Dark 1 px edge or shadow on every white bar, number and icon (white on the white day is about 1.6 to 1 contrast; it needs about 4.5 to 1).
- The cold-warning edge (`FrostTint`, near-white) needs a darker or blue-grey version by day.
- Check the red damage edge and any warning text on the white day and in the blizzard.
- A storm warning sign for the 90 s warning, if the look and wind alone are not enough (judge in play first).

## 6. Files and order
**Mine:** `Look/WeatherLook.cs` (becomes the one owner of the weather look; it already runs last, on top of dusk); new `Ring1Clock.cs` (sim); the WX-0 lines in the `FrostGround` and `ExploreTall` shaders; WxTools; knobs; tests.
**Shared with Coder 1 (small edits, his review):**
- `IsoCamera.Fog`: the storm darkening line follows the clock.
- `Ring1Mood`: drop its storm flake lines; WeatherLook owns the snow.
- `Ring1Storm.cs`: the raid chance hook.
- The save code: save the clock.
- `Feel` / `FeelSound`: wind follows the storm.
- `LookV2`: pools fade by day.
- `Ring1.cs`, `Ring1Mast.cs`, `FieldBurner.cs`, `Ring1Enemy.cs`, `ExploreBench.cs`: smoke and glow by day.

The approach keeps Coder 1's files nearly untouched: they still compute today's dusk, and WeatherLook blends on top.

**Order — something playable after about 6 h:**
1. **h 0-6:** clock (sim, saved, knobs, tests) + WeatherLook blending day ↔ night from it in both scenes. *Playable: a full day and night cycle in the base; storms still look like today.*
2. **h 6-9:** blizzard on STORM-1 (white by day, dark at night), snow owner, wind sound, haze off the player.
3. **h 9-13:** lights by day (smoke, glow), brazier route plumes.
4. **h 13-14:** floor pattern, hill-top band.
5. **h 14-18:** tuning in both scenes, a motion check with the director, the suite.

## 7. Hours
| Item | Hours |
|---|---|
| Clock + day/night blend + save + tests | 6-8 |
| Blizzard on STORM-1 (+ wind, haze fix, raid hook) | 3-4 |
| Lights by day (smoke, glow, brazier route) | 3-4 |
| Floor pattern + hill-top band | 1 |
| Tuning, motion check, suite | 3-4 |
| **Total (coder)** | **16-21** |
| HUD seat (not mine) | about 1-2 |

## What only play can judge
- Whether 20 + 10 minutes feels right, and whether a 2 min turn is noticed or just "happens".
- Eye strain over a long white-day session.
- Whether a blizzard raid is frightening or unfair.
- Whether smoke columns read in motion at 100 m+.
- Whether the night needs to *do* something, or the look alone is enough.

Everything in WX-0 so far is frozen stills.
