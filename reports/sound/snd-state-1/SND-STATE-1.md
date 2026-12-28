# SND-STATE-1: a sound for each state coming on and going off

Sound Designer, 24 Dec 2026. For the director, the Checker and the coders. Rules from `SYS-STATE-1.md`.
16 clips and 1 demo in `ArtSource/Sound/snd_state_1/`.
**Do not wire these files.** The director sent them back: several voices, and a squelch (516643) that sounds like a radio. SND-STATE-2 replaces the clips. The rules on this page stay.

**Hear this first:** `demo_states.wav` (42 s). The five bad states play in a blizzard. Then the wind drops and the three good ones play.

## Cons first

1. **Nobody has listened to these.** I checked shapes and loudness only. The director's ears decide.
2. **One version of each.** A state that comes and goes often will sound the same each time. Sheltered and heated are the likely ones. The wiring below limits how often they play.
3. **The voice is not one man.** The gasp, the effort breath, two exhales, the swallow and the dry gulp come from different people. They are mostly breath, not words.
4. **Teeth and the frost crackle are thin and high.** They cut through wind, but may sound small on big speakers.
5. **Heavy is the busiest cue.** Leather, metal and a grunt in 1.2 s. If he carries no metal, the rattle is a lie.
6. **Oiled may sound like mud.** I found no recording of thick oil on clothes. It is mud and wet squelch, slowed down.
7. **`state_wet_off`, `state_fed_off` and `state_fed_on` get lost in a blizzard.** That is on purpose: nothing is dangerous then.
8. **Cold and hot food share one sound.** The two have different effects and signs, but he hears no difference.
9. **A few things already have a sound.** Diving into snow, wading and eating do. These cues sit on top of them.

## The clips

All are one-shots, mono, 44.1 kHz.

| State | Clip | What it is | He understands | Volume |
|---|---|---|---|---|
| **Burning** | `state_burning_on` | Flame takes the cloth with a whoosh, the coat flaps, a gasp | I am on fire | 1.0 |
| | `state_burning_off` | A wet sizzle dies, snow, a breath | It is out | 0.8 |
| **Frostbite** | `state_frostbite_on` | Stiff frozen leather crackles, a gasp, teeth chatter fast | The cold is hurting me now | 1.0 |
| | `state_frostbite_off` | Three slow taps of the teeth, then a long breath | The worst is over | 0.8 |
| **Oiled** | `state_oiled_on` | Thick, slow squelch that sticks | Something is on me | 1.0 |
| | `state_oiled_off` | A short sticky peel, a cloth shake | It is gone | 0.7 |
| **Too heavy** | `state_heavy_on` | Straps stretch, gear knocks, a grunt | This is too much | 1.0 |
| | `state_heavy_off` | Gear settles, straps ease, a breath | Lighter | 0.7 |
| **Wet** | `state_wet_on` | Soaked cloth slaps and drips | My clothes are wet | 1.0 |
| | `state_wet_off` | Two dry flaps of cloth | Dry again | 0.7 |
| **Fed** | `state_fed_on` | A swallow, a slow breath out | That helped | 0.6 |
| | `state_fed_off` | A dry gulp, a short breath | It has worn off | 0.6 |
| **Heated** | `state_heated_on` | A slow warm breath, buckles tick as they warm | The fire reaches me | 0.6 |
| | `state_heated_off` | Buckles tick, cloth pulled close, two taps of teeth | The heat is gone | 0.6 |
| **Sheltered** | `state_sheltered_on` | The coat flaps, slower and duller, then stops | The wind lets go | 0.6 |
| | `state_sheltered_off` | The coat catches the wind again | The wind is back | 0.6 |

**No cracking ice in any of them.** A crack always means the lake is breaking (SND-ENV-1).

## Do they cut through a blizzard?

Decibels over the blizzard bed at 0.5, in four ranges of pitch (Hz). Loudest 0.4 s of each clip. Good states are measured at 0.6, all others at 1.0. The "off" cues of the bad states play at 0.7 or 0.8, so in the game they are 2 to 3 dB lower than here.

| Clip | 60-200 | 200-600 | 600-2k | 2-8k |
|---|---|---|---|---|
| `state_burning_on` | +17 | +16 | +15 | +20 |
| `state_burning_off` | -2 | +4 | +8 | +23 |
| `state_frostbite_on` | +10 | +12 | +15 | +12 |
| `state_frostbite_off` | -23 | -0 | +13 | +28 |
| `state_oiled_on` | -8 | +5 | +23 | +26 |
| `state_oiled_off` | -10 | +4 | +4 | +15 |
| `state_heavy_on` | +6 | +9 | +20 | +24 |
| `state_heavy_off` | -18 | +3 | +13 | +19 |
| `state_wet_on` | -9 | -4 | +7 | +18 |
| `state_wet_off` | -8 | -0 | -1 | +2 |
| `state_fed_on` | -7 | +0 | -2 | -4 |
| `state_fed_off` | -29 | -20 | -12 | -10 |
| `state_heated_on` | -9 | +3 | +12 | +13 |
| `state_heated_off` | -16 | -8 | -7 | +7 |
| `state_sheltered_on` | -7 | +5 | +3 | +4 |
| `state_sheltered_off` | -8 | +4 | +2 | +6 |

- All five bad states are 12 dB or more over the wind in at least one range when they come on.
- The good ones are close to the wind. Heated is the clearest of them, at +13.

## Wiring, for the coder

`Sfx.Play("state_<name>_on")` and `Sfx.Play("state_<name>_off")` from the one list of states. Play them at his body.

**Two code changes are needed first.** Read in `Sfx.cs` on `survival/one-1`:
- A way to play without pitch change. `Sfx.Shot` always changes pitch by up to 6%. Needed for rule 7.
- A way to stop a one-shot. `shiver` is one, and `Sfx` cannot stop it. Needed for rule 9.

**Four groups.** "Bad news" cues warn. "Good news" cues relieve.

| Group | Cues |
|---|---|
| Danger | burning on, frostbite on, oiled on, heavy on, wet on |
| Danger over | burning off, frostbite off, oiled off, heavy off, wet off |
| Comfort | fed on, heated on, sheltered on |
| Comfort over | fed off, heated off, sheltered off |

1. **Never the same clip twice within 8 s.** For sheltered and heated, 20 s.
2. **Wait before comfort.** Play sheltered or heated on only after the state has held for 1 s. Walking past a rock should be silent.
3. **One danger cue at a time.** If two come on together, play the higher one in the list. Play the next 0.6 s later.
4. **The other three groups give way.** None of them within 2 s of a danger cue, or in a fight. Skip it, do not queue it.
5. **No "off" without its "on".** If the "on" was skipped, skip the "off" too. Keep one yes/no per state for this.
6. **Loading a save and dying play nothing.**
7. **No pitch change on burning, frostbite, heavy, fed and heated.** They have a voice in them. `Sfx` changes pitch by 6%.
8. **Burning needs a loop under it.** Use `fire_small_loop` at 0.5 on his body for as long as he burns.
9. **Frostbite:** stop `shiver` for 1.5 s when `state_frostbite_on` plays. Both are teeth and cloth.
10. **Wet:** after `ice_break` or `splash_big`, delay `state_wet_on` until he climbs out.
11. **Another player's states:** play the danger cues only, at that body.

## Sources

All CC0. Each page was opened today and says so. No synthesis by me: cutting, layering, slowing and filtering only. **One source breaks my own rule:** 539514 was built from samples in music software. It is gone in SND-STATE-2.

| Freesound | Title, by | Used in |
|---|---|---|
| 260555 | Basic Fire Whoosh 2, LookIMadeAThing | burning on |
| 244926 | fire-whoosh, hnhnh | burning on, heated on |
| 155660 | cig_extinguish, the_semen_incident | burning off |
| 701647 | Fabric Flapping, IENBA | burning on, sheltered on and off |
| 584396 | belt leather creaking, breadparticles | frostbite on |
| 182867 | Chattering Teeth (foley), FableVision_Studios | frostbite on and off, heated off |
| 519201 | Man sighs in frustration, sandralaughs | frostbite off, fed off |
| 398944 | 151920_exhale_mono, carroll27 | burning off, heavy off, fed on, heated on |
| 516643 | Squelch, LucasDuff | oiled on |
| 560953 | Water Squelch, Bricklover | oiled on and off |
| 207142 | MudSquelch, ahill86 | oiled on |
| 536187 | Leather Creak / Stretching, IENBA | heavy on |
| 388307 | creaky-leather, isbeorn | heavy on and off |
| 617023 | Metal rattling, dynamique | heavy on and off |
| 846431 | Wet Cloth Hits, ChristopherJngs | wet on |
| 391125 | wet cloth, Alexbuk | wet on |
| 481905 | R26-10-Shaking Heavy Cloth, craigsmith | oiled off, wet off, heated off |
| 368711 | heavy_swallow, Mikes-MultiMedia | fed on |
| 570878 | Single Dry Gulp of Saliva, GemstoneProductions99 | fed off |
| 539514 | Clicking Engine Cooldown, CmdRobot | heated on and off |

From our own CC0 clips: `fall_gasp_01` (509880), `effort_breath_01`, `cant_thud_01` and `dive_snow_01` (675895). The pages are in SND-NIGHT-1 and `placeholder_12-18/sources.md`.

## Measurements

From the saved files.

| File | Seconds | Peak | RMS | Centre | Below 200 Hz | Above 3 kHz | Fastest rise in 10 ms | Gap at the loop |
|---|---|---|---|---|---|---|---|---|
| `state_burning_off` | 1.250 | 0.50 | 0.080 | 1971 Hz | 20% | 28% | 24 dB | - |
| `state_burning_on` | 1.500 | 0.71 | 0.165 | 1029 Hz | 47% | 9% | 14 dB | - |
| `state_fed_off` | 0.780 | 0.28 | 0.022 | 1686 Hz | 5% | 16% | 31 dB | - |
| `state_fed_on` | 1.500 | 0.40 | 0.042 | 640 Hz | 15% | 0% | 30 dB | - |
| `state_frostbite_off` | 1.130 | 0.42 | 0.085 | 2649 Hz | 0% | 41% | 26 dB | - |
| `state_frostbite_on` | 1.350 | 0.71 | 0.083 | 2887 Hz | 28% | 22% | 38 dB | - |
| `state_heated_off` | 0.900 | 0.28 | 0.032 | 1619 Hz | 10% | 15% | 36 dB | - |
| `state_heated_on` | 1.700 | 0.36 | 0.070 | 969 Hz | 6% | 0% | 14 dB | - |
| `state_heavy_off` | 1.200 | 0.40 | 0.054 | 1946 Hz | 0% | 20% | 40 dB | - |
| `state_heavy_on` | 1.200 | 0.71 | 0.144 | 1474 Hz | 14% | 15% | 33 dB | - |
| `state_oiled_off` | 0.700 | 0.40 | 0.036 | 1680 Hz | 5% | 19% | 30 dB | - |
| `state_oiled_on` | 1.450 | 0.65 | 0.162 | 1248 Hz | 0% | 5% | 23 dB | - |
| `state_sheltered_off` | 1.100 | 0.36 | 0.048 | 665 Hz | 12% | 2% | 34 dB | - |
| `state_sheltered_on` | 1.650 | 0.36 | 0.042 | 509 Hz | 15% | 1% | 26 dB | - |
| `state_wet_off` | 0.650 | 0.38 | 0.051 | 583 Hz | 19% | 2% | 40 dB | - |
| `state_wet_on` | 1.260 | 0.65 | 0.044 | 4493 Hz | 7% | 50% | 35 dB | - |

## Not verified

- Not listened to by anybody.
- Not in the game. The states are not built yet, so the limits in the wiring are guesses.
- The blizzard numbers are sums from the files, not a test in the game mix.
