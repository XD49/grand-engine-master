# SND-WIND-HEIGHT-1: the wind grows as he climbs

**Version 2, after the Checker's notes:** the wiring now covers the starting coat, the night, shelter and the old loops. I also found a fault of my own. In version 1 the flapping in the demo was 3.3 times louder than the clip can play in the game. `cloth_flap_loop_01` and the demo are new, at volumes the game can reach.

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
5. **It may tire the ear.** At 50 m the cloth is about 4 dB over the wind and never stops. If he works long at that height, turn it down after a minute.
6. **On a windy day the coat lifts already at the crash.** There the wind is 2.0, right at the limit. That is true by the rule, but the warning is then weaker.
7. **The howl from the cliff in SND-WIND-1 has lost its reason.** There is no edge any more. I would drop it on normal days and keep it only for the bad morning, if that still exists. The Lead decides.
8. **UI-WIND-1 still speaks of the edge.** The flapping in the picture should follow the same two numbers.
9. **At night the cloth no longer warns him of height.** It flaps everywhere outside.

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

**Two rules it needs are not in the game yet:** the wind that grows with height, and what clothes keep out (both SYS-COLD-GATE-1). Without them only the calm loop makes sense.

Five looping 2D sources. The numbers are `Sfx.SetLoop` volumes, before the master volume.

- `w` is the open wind at his height, **without** shelter (`rig.WindMs` plus the height rule). It drives calm, blow and hiss. They are then turned down by `WindShelter.Quiet`, as the loops are today.
- `b` is the wind that reaches his body, **with** shelter. It drives the cloth. The cloth is **not** turned down by `Quiet` again.
- `k` is what his clothes keep out: 2 for made clothes, 4 for the suit. **For the starting coat use 1.6 in the sound,** though it keeps out nothing. With less it would move at the crash already.

| Loop | At 1.2 m/s | 1.55 | 2.0 | 2.9 and over |
|---|---|---|---|---|
| calm | 0.10 | 0.085 | 0.07 | 0.04 |
| blow | 0 | 0.04 | 0.11 | 0.69 |
| hiss | 0 | 0.02 | 0.05 | 0.27 |

| Loop | Volume by `b - k` |
|---|---|
| cloth lift | 0 at -0.4, 0.72 at 0, 0.29 from +0.5 |
| cloth flap | 0 at -0.05, 0.9 from +1.0 |

1. **Volumes only, no switches.** No line in the world starts or stops anything.
2. Smooth each volume over about 1 s, so entering a hut is quick but not a click.
3. Going down plays the same thing backwards. The coat goes quiet: he is safe.
4. While the Watcher locks him, take the wind and the cloth down by a third.
5. **`wind_calm_loop` takes the place of `wind_light_loop`.** Do not play both.

**The night and the blizzard**

6. `wind_rise_night` and `wind_blizzard_loop` stay as they are today.
7. As the blizzard loop comes in (`blizIn` in `LoopSfx`), calm, blow and hiss go out: times `1 - blizIn`. So there is never a second wind on top.
8. The cloth stays, at half volume. The night wind reaches 6 m/s, so outside it flaps at any height, in the suit too. **At night it does not tell him about height. It tells him that he stands in a wind his clothes do not hold.** In a hut it goes quiet, because `b` is small there.

## Measured

Level in the demo, before his steps are added. The suit is the last part.

| Height | Wind | Cloth |
|---|---|---|
| 15 m | -45 dB | none |
| 20 m | -42 | none |
| 30 m | -39 | -39 dB |
| 35 m | -38 | -32 |
| 40 m | -31 | -26 |
| 45 m | -28 | -21 |
| 50 m | -21 | -18 |
| 55 m, suit | -22 | none |

The wind's own gusts are in these numbers, so they do not rise evenly.

| Clip | Peak | Loudness (RMS) | Jump at the loop |
|---|---|---|---|
| `wind_calm_loop_01` | 0.40 | 0.077 | 0.000 |
| `wind_blow_loop_01` | 0.60 | 0.102 | 0.005 |
| `wind_snow_hiss_loop_01` | 0.50 | 0.098 | 0.025 |
| `cloth_lift_loop_01` | 0.50 | 0.026 | 0.000 |
| `cloth_flap_loop_01` | 0.70 | 0.146 | 0.067 |

The jumps of the hiss and the cloth are smaller than their normal movement. Mono, 44.1 kHz, 16 bit.

## Sources

All showed Creative Commons 0 on their own page on 24 December 2026. Cut, evened out, filtered and layered only, no synthesis.

| Freesound | Title | Used for |
|---|---|---|
| [454092](https://freesound.org/s/454092/) | mountain wind, Swiss Alps, kyles | calm air, snow hiss |
| [473815](https://freesound.org/s/473815/) | Wind during snow storm #1, guyburns | the blow |
| [569539](https://freesound.org/s/569539/) | Tent Fabric Blow in Heavy Wind, bmacphail | both cloth loops |

His steps in the demo are our own `footstep_snow`.
