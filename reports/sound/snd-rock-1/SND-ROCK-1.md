# SND-ROCK-1: walking on rock, and hands on rock

Sound Designer, 24 Dec 2026. For the Lead, the Checker and the coders. For the cover rocks (LD-ROCK-1) and the coming cliffs (LD-CLIFF-1).
31 clips and 1 demo in `ArtSource/Sound/snd_rock_1/` (mono, 44.1 kHz, 16-bit WAV). Nothing is wired.

**Hear this first:** `demo_rock.wav` (35 s, light wind).

| From | What |
|---|---|
| 0.8 s | Snow steps we already have, to compare |
| 3.6 s | Rock with thin snow |
| 8.3 s | Bare rock, with two scuffs |
| 16.6 s | A glove laid on a rock, twice |
| 18.6 s | A foot slips, twice |
| 24.5 s | A small jump lands, twice |
| 27.9 s | Hand catches a ledge and he pulls himself over, twice |

## Cons first

1. **Nobody has listened to these.** Shapes and loudness only.
2. **Bare rock steps are nearly lost in a blizzard.** At best 7 dB over it, and only in the high range. In light wind they are clear.
3. **Bare rock may still sound a little like lake ice.** Both are hard and short. Rock has grit under the sole and ice has none.
4. **Scuffs and slips were recorded on gravel.** I found no free recording of a boot sliding on solid rock. They may sound too loose.
5. **The hand on a rock is very quiet.** It is meant for calm moments.
6. **Some layers are the same recordings as the climbing set.** The hands and the falling grit come from one climber and one slope. That fits, but it adds little variety.
7. **No voice in any clip.** For effort, play `grunt_ledge` with the catch. That is another man than the one in SND-STATE-2.

## What the climbing set already covers

SND-NIGHT-1 has hands and feet **on the wall**, the slip warning, the grit that falls, and landing hurt. I did not make those again. This set is for **walking, standing and the edge**.

## The clips

| Clip | Plays when | He learns | Length | Carries | Volume | Priority |
|---|---|---|---|---|---|---|
| `footstep_rock_01..06` | A step on bare rock | Hard ground, no tracks here | 0.38 s | 25 m | 0.45 | medium |
| `footstep_rocksnow_01..06` | A step on rock under thin snow | Snow gives, then stone | 0.42 s | 25 m | 0.45 | medium |
| `rock_scuff_01..04` | He stops hard or turns sharply on rock. At most once in 2 s | My boots are on stone | 0.5 to 0.6 s | 20 m | 0.35 | low |
| `rock_jump_land_01..03` | He lands on rock and is not hurt | Safe | 0.6 s | 30 m | 0.7 | medium |
| `rock_slip_01..03` | A foot slides, then holds | Careful, too steep here | 0.8 to 0.9 s | 25 m | 0.7 | high |
| `rock_ledge_catch_01..03` | A hand catches the edge and takes his weight | Saved | 1.1 s | 25 m | 0.9 | high |
| `rock_ledge_over_01..02` | He pulls himself over the edge | I am up | 1.5 s | 20 m | 0.7 | medium |
| `rock_hand_rest_01..04` | He crouches against a cover rock | I am behind it | 0.4 s | 8 m | 0.5 | low |

## Wiring, for the coder

Code read on `survival/one-1`.

**Missing today, needed first:**
- **Rock in `FallHurt`.** `OnBuilt` calls anything 0.2 m or more above the ground "built". So landing on a cover rock plays `fall_land_thud_wood`. It needs a third answer, rock, asked before "built".
- **Two clips of SND-NIGHT-1.** `fall_land_thud_rock` and `climb_catch` are in no code and not in the game's `Sfx` folder. Copy them from `ArtSource/Sound/snd_night_1/`.
- **A reach per sound.** `Sfx` uses 45 m for everything. The "Carries" column needs new code. Until then, all of these carry 45 m.
- **A crouch on the ground.** I know of none. `rock_hand_rest` waits for it.

1. **`WalkPlayFeel.Under()` never says rock.** It looks at snow only. It needs two new answers, asked after ice and before crust:
   - rock with less than 3 cm of snow: `rock`
   - rock with 3 to 8 cm of snow: `rocksnow`
   - deeper than that: the snow steps, as today
2. **What counts as rock:** `GroundKind.Rock` in the ground, or a placed rock or cliff piece under his foot. The placed ones are objects, not ground, so they need their own check. On them, use the snow shown on the piece.
3. The names fit: `"footstep_" + kind` finds both sets.
4. **`rock_ledge_catch` or `climb_catch`?** Catching the top edge plays `rock_ledge_catch`. Catching the middle of a wall plays `climb_catch`. Never both.
5. **`rock_ledge_over`** takes the place of `climb_ledge` when the edge is rock. Skip the `footstep_packed` that `MoveAct` plays at the end: two steps are already in the clip.
6. **`rock_jump_land`** only when the fall costs no health. From a 1 m drop, `FallHurt` already plays a thud at 0.8 there. On rock, this clip takes its place. Never both. When it hurts, `fall_land_thud_rock` plays instead.
7. **`rock_slip`** is one foot that slips and holds. It is **not** `MoveBody.Sliding`, the real slide on ground too steep to stand on: this clip ends with a foot that holds. No such moment exists today. Proposal: he walks on snowy rock steeper than 35° and `Sliding` is false, at most once in 6 s. It is sound only and does not make him fall.
8. **`rock_hand_rest`** once, when he crouches within 0.6 m of a rock. Not again for 10 s.

All depths, angles and times are my proposals. Nobody has tried them.

## Loudness against wind

Decibels over the wind bed at 0.5, at game volume. Mean of all versions, loudest 0.3 s.

| Clip | Wind | 60-200 Hz | 200-600 | 600-2k | 2-8k |
|---|---|---|---|---|---|
| `footstep_rock` | light | -8 | -21 | +8 | +31 |
| `footstep_rock` | blizzard | -21 | -14 | -3 | +7 |
| `footstep_rocksnow` | light | -11 | -14 | +13 | +28 |
| `footstep_rocksnow` | blizzard | -25 | -7 | +2 | +5 |
| `rock_scuff` | light | -9 | -12 | +14 | +27 |
| `rock_scuff` | blizzard | -22 | -5 | +3 | +3 |
| `rock_jump_land` | light | +8 | -2 | +14 | +29 |
| `rock_jump_land` | blizzard | -6 | +4 | +3 | +5 |
| `rock_slip` | light | +7 | -1 | +24 | +37 |
| `rock_slip` | blizzard | -6 | +6 | +13 | +13 |
| `rock_ledge_catch` | light | +14 | -1 | +19 | +41 |
| `rock_ledge_catch` | blizzard | +1 | +6 | +8 | +17 |
| `rock_ledge_over` | light | +17 | +1 | +21 | +40 |
| `rock_ledge_over` | blizzard | +4 | +8 | +10 | +16 |
| `rock_hand_rest` | light | -9 | -22 | +2 | +30 |
| `rock_hand_rest` | blizzard | -22 | -15 | -9 | +6 |

## Sources

All CC0. Each page was opened today and says so. No synthesis: cutting, layering and filtering only.

| Freesound | Title, by | Used in |
|---|---|---|
| 521590 | Hiking Boot Footsteps on Stone, Fission9 | both footsteps, slip, ledge over |
| 435841 | Small-Shells-Stones-Steps-Impacts-Scrapes, Sonicquinn | the grit in most clips |
| 613849 | Footsteps Mountain Boots Snow Walk, Nox_Sound | rock with snow, slip |
| 558477 | Footsteps Mountain Boots Rock Jump Sequence, Nox_Sound | bare rock (low part), jump land, ledge catch |
| 556002 | Footsteps Mountain Boots Gravel, Nox_Sound | scuff, slip, ledge over |
| 816743 | Climbing a rock, shoes and hands, YannSauvin | ledge catch, ledge over, hand rest |
| 704770 | Leather Gloves Clench Fist, Err0rC0de | ledge catch, hand rest |
| 555307 | Foley Cloth Movement Jacket, Nox_Sound | jump land, slip, both ledges, hand rest |
| 575449 | Badlands, small rocks tumbling down hill, TRP | ledge catch |

From our own CC0 clips: `tumble_hit_01..03`, low part only, in jump land. Its pages are in SND-NIGHT-1.

## Measurements

From the saved files.

| File | Seconds | Peak | RMS | Centre | Below 200 Hz | Above 3 kHz | Fastest rise in 10 ms | Gap at the loop |
|---|---|---|---|---|---|---|---|---|
| `footstep_rock_01` | 0.380 | 0.60 | 0.075 | 825 Hz | 21% | 7% | 40 dB | - |
| `footstep_rock_02` | 0.380 | 0.60 | 0.069 | 1271 Hz | 19% | 10% | 40 dB | - |
| `footstep_rock_03` | 0.380 | 0.60 | 0.061 | 875 Hz | 15% | 7% | 40 dB | - |
| `footstep_rock_04` | 0.380 | 0.60 | 0.087 | 1839 Hz | 21% | 18% | 40 dB | - |
| `footstep_rock_05` | 0.380 | 0.60 | 0.059 | 1919 Hz | 17% | 17% | 40 dB | - |
| `footstep_rock_06` | 0.380 | 0.60 | 0.071 | 1377 Hz | 25% | 13% | 40 dB | - |
| `footstep_rocksnow_01` | 0.420 | 0.60 | 0.111 | 1371 Hz | 0% | 6% | 36 dB | - |
| `footstep_rocksnow_02` | 0.420 | 0.60 | 0.092 | 1432 Hz | 2% | 6% | 28 dB | - |
| `footstep_rocksnow_03` | 0.420 | 0.60 | 0.077 | 1861 Hz | 1% | 11% | 38 dB | - |
| `footstep_rocksnow_04` | 0.420 | 0.60 | 0.098 | 1581 Hz | 1% | 8% | 37 dB | - |
| `footstep_rocksnow_05` | 0.420 | 0.60 | 0.074 | 1133 Hz | 5% | 4% | 38 dB | - |
| `footstep_rocksnow_06` | 0.420 | 0.60 | 0.058 | 1387 Hz | 4% | 8% | 40 dB | - |
| `rock_hand_rest_01` | 0.400 | 0.45 | 0.031 | 3874 Hz | 7% | 45% | 33 dB | - |
| `rock_hand_rest_02` | 0.400 | 0.45 | 0.046 | 1180 Hz | 57% | 11% | 40 dB | - |
| `rock_hand_rest_03` | 0.400 | 0.45 | 0.040 | 2159 Hz | 27% | 23% | 36 dB | - |
| `rock_hand_rest_04` | 0.400 | 0.45 | 0.034 | 2365 Hz | 8% | 23% | 40 dB | - |
| `rock_jump_land_01` | 0.600 | 0.70 | 0.090 | 431 Hz | 41% | 1% | 40 dB | - |
| `rock_jump_land_02` | 0.600 | 0.70 | 0.098 | 435 Hz | 29% | 1% | 40 dB | - |
| `rock_jump_land_03` | 0.600 | 0.70 | 0.077 | 416 Hz | 25% | 0% | 40 dB | - |
| `rock_ledge_catch_01` | 1.100 | 0.70 | 0.066 | 2190 Hz | 20% | 24% | 38 dB | - |
| `rock_ledge_catch_02` | 1.100 | 0.70 | 0.076 | 1514 Hz | 26% | 15% | 40 dB | - |
| `rock_ledge_catch_03` | 1.100 | 0.70 | 0.070 | 1978 Hz | 17% | 21% | 40 dB | - |
| `rock_ledge_over_01` | 1.480 | 0.60 | 0.075 | 1571 Hz | 20% | 15% | 37 dB | - |
| `rock_ledge_over_02` | 1.500 | 0.60 | 0.091 | 1428 Hz | 16% | 12% | 37 dB | - |
| `rock_scuff_01` | 0.500 | 0.45 | 0.070 | 942 Hz | 1% | 3% | 20 dB | - |
| `rock_scuff_02` | 0.500 | 0.45 | 0.067 | 1086 Hz | 0% | 4% | 26 dB | - |
| `rock_scuff_03` | 0.600 | 0.45 | 0.064 | 1036 Hz | 2% | 2% | 32 dB | - |
| `rock_scuff_04` | 0.550 | 0.45 | 0.081 | 1126 Hz | 0% | 3% | 17 dB | - |
| `rock_slip_01` | 0.920 | 0.65 | 0.098 | 896 Hz | 10% | 3% | 32 dB | - |
| `rock_slip_02` | 0.830 | 0.65 | 0.123 | 1033 Hz | 2% | 2% | 20 dB | - |
| `rock_slip_03` | 0.880 | 0.65 | 0.100 | 965 Hz | 7% | 4% | 29 dB | - |

## Not verified

- Not listened to by anybody. Not in the game.
- The wind numbers are sums from the files, not a test in the game mix.
