# SND-STATE-2: one man's voice, and no radio

Sound Designer, 24 Dec 2026. For the director, the Lead, the Checker and the coders. Follows SND-STATE-1.
**Version 3.** The director heard SND-STATE-1 and sent it back: the breaths came from different people, and something at second 10 sounded like a radio.
24 clips and 1 demo in `ArtSource/Sound/snd_state_2/`. **This folder replaces `snd_state_1` whole.**

**Hear this:** `demo_states_old_new.wav` (72 s). First, every cue that changed plays twice, old then new. From 51 s come the extra versions of heated and sheltered. The time list is below.

## Cons first

1. **Nobody has listened to these.** Shapes and loudness only.
2. **The radio is found by measuring, not by ear.** I am fairly sure, because only one recording in that clip behaves like speech. His ears decide.
3. **The breath is one man inside this set only.** The climbing breaths and fall gasps (SND-NIGHT-1) come from three other people. The hurt grunts, the effort breath and the snow dive are others again. In the game he will still hear several throats until those are recut.
4. **Fed is harder to recognise now.** The swallow and the gulp are gone. What is left is a breath in and a slow breath out.
5. **The teeth are another person's.** There is no voice in them, only clicks. This man's recording has no teeth in it.
6. **The gasp is not a real gasp.** It is the first part of a loud, fast breath in.
7. **The breath was recorded very close and is hissy.** I took the hiss out of the quick breaths. They may sound a little dull.
8. **The new oil is thinner than the old one.** It has less body in the low range. It is still 24 dB over a blizzard in the high range.
9. **The three sheltered versions are close to each other.** All come from one recording of flapping cloth.

## 1. One voice

The old set mixed **six people**. Everything he breathes now comes from one recording of one man: **444726**.

| Old voice | Where he heard it | Now |
|---|---|---|
| Our `fall_gasp_01` (509880) | burning on, frostbite on | 444726 |
| Our `effort_breath_01` | heavy on | 444726 |
| 398944, an exhale | burning off, heavy off, fed on, heated on | 444726 |
| 519201, a sigh | frostbite off, fed off | 444726 |
| 368711, a swallow | fed on | **Dropped** |
| 570878, a dry gulp | fed off | **Dropped** |
| A quiet exhale hidden inside our snow-dive clip (`effort_breath_01` again) | burning off | The plain snow recording, 675895 |

- **He covers every state except the swallow and the gulp.** So I dropped those two and did not borrow another throat.
- The breaths were already changed in version 2. The director's card held SND-STATE-1, so he had not heard that.
- Oiled, wet and sheltered have no voice at all.

## 2. The radio at second 10

- In the old demo, `state_oiled_on` starts at second 10.2.
- The cause is **516643, "Squelch"**. It holds one gliding note with others above it, as a voice does. I had slowed it down, and that made it sound like muffled talk.
- By my meter, 37% of the old clip has a voice-like pitch. The new clip has 4%.
- **516643 is out.** The new clip uses the two other wet recordings that were already in it, 560953 and 207142.

## 3. The rest

- **Same files as he heard:** oiled off, wet on and off, and the first version of sheltered on and off.
- **Changed in version 2:** the ticking metal in heated on and off, because its file was made in music software.
- **New to him:** versions 2 and 3 of heated and sheltered. They are made the same way, from other moments of mostly the same recordings.

## What plays when

`demo_states_old_new.wav`. Blizzard until about 32 s, then light wind.

| Cue | Old at | New at |
|---|---|---|
| Burning on | 1.0 s | 3.0 s |
| Burning off | 5.8 s | 7.6 s |
| Frostbite on | 10.2 s | 12.1 s |
| Frostbite off | 14.7 s | 16.4 s |
| **Oiled on (the radio)** | **18.9 s** | **20.9 s** |
| Too heavy on | 23.8 s | 25.5 s |
| Too heavy off | 27.9 s | 29.7 s |
| Fed on | 33.4 s | 35.5 s |
| Fed off | 38.3 s | 39.6 s |
| Heated on | 41.5 s | 43.8 s |
| Heated off | 46.7 s | 48.2 s |

Then the extra versions, which he has not heard. New only:

| Cue | On at | Off at |
|---|---|---|
| Heated, version 2 | 51.2 s | 53.7 s |
| Heated, version 3 | 55.4 s | 57.8 s |
| Sheltered, version 1 (as he heard it) | 59.6 s | 62.1 s |
| Sheltered, version 2 | 64.0 s | 66.3 s |
| Sheltered, version 3 | 68.2 s | 70.3 s |

**Not in the demo:** oiled off, wet on and wet off. They are the same files he heard.

## More versions, from version 2

| Cue | Versions |
|---|---|
| Sheltered on, sheltered off | 3 each. `_01` is the old one |
| Heated on | 3. `_03` also has his coat opening |
| Heated off | 3. `_03` has a quick breath in instead of teeth |
| Everything else | 1 |

## Loudness against wind and Watcher

Decibels. Loudest 0.4 s of each clip, **at its volume in the game**. Four columns over the blizzard bed at 0.5. Two columns over the Watcher's held tone (family A, step 2, at 0.4).

| Clip | Volume | Wind 60-200 Hz | 200-600 | 600-2k | 2-8k | Watcher 200-600 | 600-2k |
|---|---|---|---|---|---|---|---|
| `state_burning_on` | 1.0 | +15 | +16 | +20 | +27 | +8 | +13 |
| `state_burning_off` | 0.8 | -4 | +2 | +6 | +21 | -6 | -1 |
| `state_frostbite_on` | 1.0 | -21 | +7 | +13 | +19 | -1 | +6 |
| `state_frostbite_off` | 0.8 | -23 | +2 | +13 | +21 | -6 | +6 |
| `state_oiled_on` | 1.0 | -11 | -5 | +12 | +24 | -12 | +5 |
| `state_oiled_off` | 0.7 | -13 | +1 | +1 | +12 | -7 | -7 |
| `state_heavy_on` | 1.0 | +9 | +17 | +21 | +20 | +9 | +14 |
| `state_heavy_off` | 0.7 | -15 | -1 | +14 | +15 | -9 | +7 |
| `state_wet_on` | 1.0 | -9 | -4 | +7 | +18 | -12 | 0 |
| `state_wet_off` | 0.7 | -11 | -3 | -4 | -1 | -11 | -12 |
| `state_fed_on` | 0.6 | -35 | -4 | +9 | +11 | -12 | +1 |
| `state_fed_off` | 0.6 | -42 | -12 | +3 | +8 | -20 | -4 |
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

The sources of SND-STATE-1, without 516643, 368711, 570878, 519201, 398944 and 539514, and without our `fall_gasp_01` and `effort_breath_01`. New:

| Freesound | Title, by | Used in |
|---|---|---|
| 444726 | Male Breathing Exhale Grunts, gtrempe | all breaths, gasps and grunts here |
| 624429 | closed_wood_stove_heating_up_01, wwstudioswastaken | ticks in heated on and off |
| 675895 | S29-30 Body falls in hard snow, craigsmith | snow in burning off. It was in our mixed clip before |

CC0, page opened today. "Studio recording of a male breathing, in/out, grunting." No synthesis: cutting, layering, slowing and filtering only.

## Measurements

From the saved files.

| File | Seconds | Peak | RMS | Centre | Below 200 Hz | Above 3 kHz | Fastest rise in 10 ms | Gap at the loop |
|---|---|---|---|---|---|---|---|---|
| `state_burning_off` | 1.400 | 0.50 | 0.084 | 1866 Hz | 17% | 23% | 23 dB | - |
| `state_burning_on` | 1.500 | 0.71 | 0.207 | 1179 Hz | 32% | 7% | 15 dB | - |
| `state_fed_off` | 0.650 | 0.16 | 0.031 | 1576 Hz | 0% | 9% | 22 dB | - |
| `state_fed_on` | 1.570 | 0.22 | 0.040 | 1302 Hz | 0% | 0% | 12 dB | - |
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
| `state_oiled_on` | 1.566 | 0.65 | 0.097 | 1763 Hz | 8% | 12% | 18 dB | - |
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
