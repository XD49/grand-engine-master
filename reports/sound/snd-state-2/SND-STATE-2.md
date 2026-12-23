# SND-STATE-2: more versions, and one man's breath

Sound Designer, 24 Dec 2026. For the Lead, the Checker and the coders. Follows SND-STATE-1.
**Version 2, same day.** The ticking metal in the heated cues came from a file built in music software (539514). It is replaced by a real wood stove warming up.
24 clips and 1 demo in `ArtSource/Sound/snd_state_2/`. **This folder replaces `snd_state_1` whole.** The four wet and oiled clips are the same files.

**Hear this first:** `demo_states_2.wav` (54 s). It has three parts:
1. 0 to 25 s, light wind: sheltered and heated come and go three times, a new version each time.
2. 26 to 42 s, blizzard: burning, frostbite, heavy and fed, with the new breath.
3. 42 s to the end: five cues while the Watcher holds him (sound family A).

## Cons first

1. **Nobody has listened to these.** Shapes and loudness only.
2. **The director's card holds SND-STATE-1.** If he judges that one, he has not heard the new breath or the new versions.
3. **The breath is one man inside this set only.** Climbing breaths, fall gasps and hurt grunts in other sets are other men. Recutting those is a separate job.
4. **The swallow and the dry gulp are still two other people.** I found no free set where one man does all four. A swallow has no voice in it, so I expect nobody to notice.
5. **The new breath was recorded very close and is hissy.** I took the hiss out of the quick breaths. They may sound a little dull.
6. **The gasp is not a real gasp.** It is the first part of a loud, fast breath in.
7. **The three sheltered versions are close to each other.** All come from one recording of flapping cloth, at different moments.
8. **While the Watcher holds him, comfort cues are partly covered.** Most sit below its tone. See the last two columns, and rule 12.

## What changed

| Cue | Before | Now |
|---|---|---|
| Sheltered on, sheltered off | 1 version each | 3 each. `_01` is the old one |
| Heated on | 1 | 3. All with the new man's breath out. `_03` also has his coat opening |
| Heated off | 1 | 3. `_01` is the old one with new ticks. `_02` has other ticks and teeth. `_03` has a quick breath in instead of teeth |
| Burning, frostbite, heavy, fed: on and off | Five people | One man, 444726. Swallow and gulp excepted |
| Oiled, wet | 1 | Same files |

## Loudness against wind and Watcher

Decibels. Loudest 0.4 s of each clip, **at its volume in the game**. Four columns over the blizzard bed at 0.5. Two columns over the Watcher's held tone (family A, step 2, at 0.4).

| Clip | Volume | Wind 60-200 Hz | 200-600 | 600-2k | 2-8k | Watcher 200-600 | 600-2k |
|---|---|---|---|---|---|---|---|
| `state_burning_on` | 1.0 | +15 | +16 | +20 | +27 | +8 | +13 |
| `state_burning_off` | 0.8 | -4 | +2 | +6 | +21 | -6 | -2 |
| `state_frostbite_on` | 1.0 | -21 | +7 | +13 | +19 | -1 | +6 |
| `state_frostbite_off` | 0.8 | -23 | +2 | +13 | +21 | -6 | +6 |
| `state_oiled_on` | 1.0 | -8 | +5 | +23 | +26 | -3 | +15 |
| `state_oiled_off` | 0.7 | -13 | +1 | +1 | +12 | -7 | -7 |
| `state_heavy_on` | 1.0 | +9 | +17 | +21 | +20 | +9 | +14 |
| `state_heavy_off` | 0.7 | -15 | -1 | +14 | +15 | -9 | +7 |
| `state_wet_on` | 1.0 | -9 | -4 | +7 | +18 | -12 | 0 |
| `state_wet_off` | 0.7 | -11 | -3 | -4 | -1 | -11 | -12 |
| `state_fed_on` | 0.6 | -34 | -5 | +6 | +9 | -12 | -2 |
| `state_fed_off` | 0.6 | -29 | -20 | -11 | -10 | -27 | -19 |
| `state_heated_on_01` | 0.6 | -10 | 0 | +10 | +13 | -8 | +3 |
| `state_heated_on_02` | 0.6 | -10 | -2 | +13 | +10 | -10 | +5 |
| `state_heated_on_03` | 0.6 | -9 | -3 | +9 | +15 | -11 | +2 |
| `state_heated_off_01` | 0.6 | -17 | -8 | -3 | +8 | -16 | -11 |
| `state_heated_off_02` | 0.6 | -16 | -3 | -8 | -3 | -11 | -16 |
| `state_heated_off_03` | 0.6 | -37 | 0 | +7 | +8 | -8 | 0 |
| `state_sheltered_on_01` | 0.6 | -7 | +5 | +3 | +4 | -3 | -4 |
| `state_sheltered_on_02` | 0.6 | -7 | +1 | -1 | +3 | -7 | -8 |
| `state_sheltered_on_03` | 0.6 | -7 | 0 | 0 | +4 | -8 | -7 |
| `state_sheltered_off_01` | 0.6 | -8 | +4 | +2 | +6 | -3 | -5 |
| `state_sheltered_off_02` | 0.6 | -8 | +1 | 0 | +3 | -7 | -7 |
| `state_sheltered_off_03` | 0.6 | -8 | +3 | +6 | +10 | -4 | -1 |

- All five danger cues are at least 18 dB over the blizzard in one range or more. They are also over the Watcher's tone, except wet.
- Sheltered on is level with a full blizzard. In the game the wind should drop at that moment, which helps it.

## Wiring

All rules of SND-STATE-1 stay. Two notes:

- **Names.** `Sfx.Play("state_sheltered_on")` already picks among `_01` to `_03` by itself. Delete the old files without a number, or `Sfx` counts them as a fourth version.
- **12. While the Watcher holds him, skip comfort and "comfort over" cues.** Danger cues still play. This is my proposal.

`Sfx` picks at random, so the same version can come twice in a row. The 20 s limit makes that hard to notice.

## Sources

The sources of SND-STATE-1, without 519201, 398944 and 539514, and without our `fall_gasp_01` and `effort_breath_01`. New:

| Freesound | Title, by | Used in |
|---|---|---|
| 444726 | Male Breathing Exhale Grunts, gtrempe | all breaths, gasps and grunts here |
| 624429 | closed_wood_stove_heating_up_01, wwstudioswastaken | ticks in heated on and off |

CC0, page opened today. "Studio recording of a male breathing, in/out, grunting." No synthesis: cutting, layering, slowing and filtering only.

## Measurements

From the saved files.

| File | Seconds | Peak | RMS | Centre | Below 200 Hz | Above 3 kHz | Fastest rise in 10 ms | Gap at the loop |
|---|---|---|---|---|---|---|---|---|
| `state_burning_off` | 1.400 | 0.50 | 0.083 | 1899 Hz | 16% | 24% | 24 dB | - |
| `state_burning_on` | 1.500 | 0.71 | 0.207 | 1179 Hz | 32% | 7% | 15 dB | - |
| `state_fed_off` | 0.900 | 0.28 | 0.022 | 886 Hz | 4% | 4% | 31 dB | - |
| `state_fed_on` | 1.550 | 0.40 | 0.051 | 973 Hz | 9% | 0% | 30 dB | - |
| `state_frostbite_off` | 1.260 | 0.42 | 0.061 | 1667 Hz | 0% | 8% | 21 dB | - |
| `state_frostbite_on` | 1.350 | 0.71 | 0.071 | 4583 Hz | 0% | 37% | 38 dB | - |
| `state_heated_off_01` | 0.770 | 0.28 | 0.034 | 1431 Hz | 10% | 11% | 36 dB | - |
| `state_heated_off_02` | 0.850 | 0.28 | 0.023 | 1265 Hz | 6% | 11% | 33 dB | - |
| `state_heated_off_03` | 1.000 | 0.28 | 0.051 | 1129 Hz | 5% | 1% | 35 dB | - |
| `state_heated_on_01` | 1.700 | 0.36 | 0.068 | 1256 Hz | 5% | 0% | 14 dB | - |
| `state_heated_on_02` | 1.750 | 0.36 | 0.057 | 1188 Hz | 6% | 0% | 16 dB | - |
| `state_heated_on_03` | 1.650 | 0.36 | 0.051 | 1249 Hz | 13% | 2% | 13 dB | - |
| `state_heavy_off` | 1.280 | 0.40 | 0.066 | 1706 Hz | 0% | 9% | 38 dB | - |
| `state_heavy_on` | 1.190 | 0.71 | 0.165 | 1243 Hz | 8% | 7% | 32 dB | - |
| `state_oiled_off` | 0.700 | 0.40 | 0.036 | 1680 Hz | 5% | 19% | 30 dB | - |
| `state_oiled_on` | 1.450 | 0.65 | 0.162 | 1248 Hz | 0% | 5% | 23 dB | - |
| `state_sheltered_off_01` | 1.100 | 0.36 | 0.048 | 665 Hz | 12% | 2% | 34 dB | - |
| `state_sheltered_off_02` | 1.050 | 0.36 | 0.048 | 551 Hz | 22% | 2% | 24 dB | - |
| `state_sheltered_off_03` | 1.100 | 0.36 | 0.047 | 725 Hz | 15% | 2% | 23 dB | - |
| `state_sheltered_on_01` | 1.650 | 0.36 | 0.042 | 509 Hz | 15% | 1% | 26 dB | - |
| `state_sheltered_on_02` | 1.530 | 0.36 | 0.034 | 601 Hz | 19% | 2% | 32 dB | - |
| `state_sheltered_on_03` | 1.350 | 0.36 | 0.039 | 561 Hz | 21% | 1% | 32 dB | - |
| `state_wet_off` | 0.650 | 0.38 | 0.051 | 583 Hz | 19% | 2% | 40 dB | - |
| `state_wet_on` | 1.260 | 0.65 | 0.044 | 4493 Hz | 7% | 50% | 35 dB | - |

## Not verified

- Not listened to by anybody. Not in the game.
- The wind and Watcher numbers are sums from the files, not a test in the game mix.
