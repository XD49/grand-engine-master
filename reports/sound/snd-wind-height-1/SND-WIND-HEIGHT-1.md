# SND-WIND-HEIGHT-1: the wind grows as he climbs

Five loops and one demo in `ArtSource/Sound/snd_wind_height_1/`. This replaces the parts of SND-WIND-1 that spoke of a cliff edge. It follows the approved curve in SYS-COLD-GATE-1 version 2.

**Hear first:** `demo_wind_height.wav`, 95 s. A normal day, 1.2 m/s at the crash. He walks up from 15 to 55 m without a stop, in real time.

| Time | Height | Wind | In made clothes he hears |
|---|---|---|---|
| 0:00 | 15 m | 1.3 m/s | almost nothing but his steps |
| 0:21 | 26 m | 1.6 | the coat lifts now and then |
| 0:36 | 34 m | 2.0 | **the first quick flaps: the wind starts to get through** |
| 0:47 | 40 m | 2.4 | the coat flaps without a rest, the wind roars low |
| 1:06 | 50 m | 2.9 | coat and wind drown his steps |
| 1:21 | 55 m | 2.9 | cut to the flight suit in the same wind: no flapping |

## What he hears just before it becomes deadly

**The coat changes from single lifts to flapping that never rests.** That happens around 34 m, where the wind passes the 2 m/s his made clothes keep out.

By SYS-COLD-GATE-1 he then still has time. From full health and warmth he lives 15 minutes at 30 m, 6.7 at 40 m and 3.5 at 50 m. So the sound comes well before the danger, and it gets stronger with it.

**The cloth is the warning, the wind is only weather.** The cloth follows the wind minus what his clothes keep out. The same rule gives a calm coat in the flight suit, with no extra work.

## Doubts first

1. **Nobody has listened to it.** Meters and pictures only. Nothing is wired or run in Unity.
2. **A slow change is easy to miss.** The biggest change in one second is 2.7 dB. That is what was asked for, no step. The start of the flapping must carry the warning.
3. **He may think the coat flaps because it looks good.** Nothing tells him that it means danger. The first time, the cold itself must teach him.
4. **The flapping is far louder than nature.** At 2 or 3 m/s a real coat hardly moves.
5. **It may tire the ear.** At 50 m the cloth is about 6 dB over the wind and never stops. If he works long at that height, turn it down after a minute.
6. **On a windy day the coat lifts already at the crash.** There the wind is 2.0, right at the limit. That is true by the rule, but the warning is then weaker.
7. **The howl from the cliff in SND-WIND-1 has lost its reason.** There is no edge any more. I would drop it on normal days and keep it only for the bad morning, if that still exists. The Lead decides.
8. **UI-WIND-1 still speaks of the edge.** The flapping in the picture should follow the same two numbers.

## The loops

| Clip | Seconds | What |
|---|---|---|
| `wind_calm_loop_01` | 24 | calm air. It can also replace `wind_light_loop`, which has a note inside the Watcher's range |
| `wind_blow_loop_01` | 21 | the deep blow at his ears |
| `wind_snow_hiss_loop_01` | 19 | snow blowing past |
| `cloth_lift_loop_01` | 26 | the coat lifts now and then |
| `cloth_flap_loop_01` | 23 | the coat flaps |

All lengths differ, so together they do not repeat for a long time.

## Wiring

Five looping 2D sources. `w` is the wind at him in m/s, with height and shelter. `k` is what his clothes keep out: 0 for the coat, 2 for made clothes, 4 for the suit.

| Loop | Volume |
|---|---|
| calm | full at 1.2 m/s, falls to 40% at 2.9 |
| blow | silent at 1.2, then rises evenly in dB (30 dB) to full at 2.9 |
| hiss | the same, over 28 dB |
| cloth lift | 0 at `w - k` = -0.4, up to 75% at 0, down to 30% at +0.5 |
| cloth flap | 0 at `w - k` = -0.05, full at +1.0, never over 115% |

1. **Volumes only, no switches.** No line in the world starts or stops anything.
2. Smooth each volume over about 1 s, so entering a hut is quick but not a click.
3. Going down plays the same thing backwards. The coat goes quiet: he is safe.
4. **The coat with `k` = 0 would flap everywhere.** For the starting coat use 1.2, so that it is still at the crash.
5. While the Watcher locks him, take the wind and the cloth down by a third.

## Measured

Level in the demo, before his steps are added. The suit is the last part.

| Height | Wind | Cloth |
|---|---|---|
| 15 m | -45 dB | none |
| 20 m | -42 | none |
| 30 m | -39 | -39 dB |
| 35 m | -38 | -31 |
| 40 m | -31 | -24 |
| 45 m | -28 | -19 |
| 50 m | -21 | -15 |
| 55 m, suit | -22 | none |

The wind's own gusts are in these numbers, so they do not rise evenly.

| Clip | Peak | Loudness (RMS) | Jump at the loop |
|---|---|---|---|
| `wind_calm_loop_01` | 0.40 | 0.077 | 0.000 |
| `wind_blow_loop_01` | 0.60 | 0.102 | 0.005 |
| `wind_snow_hiss_loop_01` | 0.50 | 0.098 | 0.025 |
| `cloth_lift_loop_01` | 0.50 | 0.026 | 0.000 |
| `cloth_flap_loop_01` | 0.60 | 0.053 | 0.031 |

The jumps of the hiss and the cloth are smaller than their normal movement. Mono, 44.1 kHz, 16 bit.

## Sources

All showed Creative Commons 0 on their own page on 24 December 2026. Cut, evened out, filtered and layered only, no synthesis.

| Freesound | Title | Used for |
|---|---|---|
| [454092](https://freesound.org/s/454092/) | mountain wind, Swiss Alps, kyles | calm air, snow hiss |
| [473815](https://freesound.org/s/473815/) | Wind during snow storm #1, guyburns | the blow |
| [569539](https://freesound.org/s/569539/) | Tent Fabric Blow in Heavy Wind, bmacphail | both cloth loops |

His steps in the demo are our own `footstep_snow`.
