# SND-RAID-5: the siren, higher and far away

The director's answer to SND-RAID-4, as the Lead passed it on: "I think the siren can be higher sound.. but it can be more like a distant siren.. and for thawing sound... maybe usually we dont here ice melt.. so we can have it as no sound for now tho.. however I like the Core pulse A already. keep it"

- **Pulse A is locked.** The file is not touched: `ArtSource/Sound/snd_raid_4/pulse_take_a.wav`.
- **The thaw has no sound for now.** I made nothing for it.
- **The siren has three new takes,** made from other recordings than last round, except the hand siren in C. The faintest layer of B was used in SND-RAID-3.

**See and hear:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-raid-5\clips\index.html` on the home PC. 6 clips, 2 MB, not in git.
**First one to hear:** `whole`, pulse A and then siren B. It is 15 s.

## Weak points first

1. **Nobody has listened to any of this.** I can measure that it is higher, dull and full of echo. I cannot tell whether it feels far away.
2. **These are real air raid and storm sirens,** and they sound like it. If he wants the world to feel less like Earth, this is where it shows.
3. **B can turn into a haze.** Many sirens cross in it, and each has an echo. If he cannot follow it, take A.
4. **C is the brightest,** so it may feel nearer than the other two.
5. **The sirens have no deep sound at all.** That is what makes them high and far, but the size now comes only from the echo and from pulse A before it.
6. **They are too long for the last beats.** Each is 9.6 s, and beats come down to 3.5 s apart. The picked one needs a short form, or must not play on every beat.
7. **The start 2.6 s after the blow is approved but not in the game.** Today the game starts both together.
8. **All mono, and the picture is a still.** A far siren from one side would feel further away. That can come later from where the game places it.

## The takes

| Clip | The idea | Main tone |
|---|---|---|
| `siren_a` | one siren winds up behind the mountains, holds, and winds down | climbs to about 830 Hz, ends near 500 to 560 |
| `siren_b` | many sirens in different places, out of tune, crossing each other. The main recording is several villages in one Swiss valley | moves between about 500 and 1000 Hz |
| `siren_c` | one hand siren cries out high, then sinks for a long time | 1000 to 2000 Hz at first, ends near 700 |
| `whole` | pulse A, then siren B 2.6 s after the blow | |
| `whole_a`, `whole_c` | the same moment with siren A and with siren C | |

Last round's three sirens had their main tone between 75 and 450 Hz. The Watcher's held tone is near 340 Hz, so the two no longer meet.

**How the distance is made:** the highs are dulled, as air does over a long way. The level rises and falls with our own wind recording. Echoes come back after 1.7 and 3.1 s.

**My pick, unheard:** B. It is the only one that says there is something out there in more than one place.

## In the whole moment

The blow is 9 dB louder than the siren on full-range speakers, and about 2 dB louder on a phone. On a phone the sirens lose almost nothing, because nearly all of their sound is above 300 Hz. The siren is loudest about 7 s after the blow.

## Questions for him

1. Which siren: A, B, C or none?
2. In the `whole` clips, is it far enough away: yes, further, or nearer? Please judge this only there. In them the siren is about 7 dB quieter than in its own clip, so alone it always seems nearer.

## For the Coder, when it is wired

- `pulse_take_a.wav` draws in first. **The blow is 2.1 s into the file.**
- **Start the siren 4.7 s after the pulse file starts.** That is 2.6 s after the blow.
- Play the siren at 0.42 of the pulse's volume to match the `whole` clips.
- If the blow must land on the beat, start the pulse file 2.1 s before it.

## Files

`ArtSource/Sound/snd_raid_5/`, 4 files: mono, 44.1 kHz, 16 bit, peak 0.70. Nothing is in Unity and nothing is wired.

![Spectrograms](spectrograms.jpg)

## Sources

All show Creative Commons 0 on their own page. No synthesis: cut, bent in speed, filtered, lightly overdriven, layered and placed in a real recorded space. I worked from the site's free preview files, which are compressed.

| Freesound | Title | Used in |
|---|---|---|
| [376039](https://freesound.org/s/376039/) | Siren in distance_01, kmckinney7 | siren A |
| [617134](https://freesound.org/s/617134/) | Sirenenalarm, Sindbad13 | siren B |
| [336640](https://freesound.org/s/336640/) | Alarm, Air Raid Siren, Test, Devonport, Sony PCM M-10, audiojacked | siren B, the faintest layer |
| [239498](https://freesound.org/s/239498/) | Hand cranked siren, mikewest | siren C |
| [846029](https://freesound.org/s/846029/) | Balloon Pop, 300m Long Steel Tunnel, modusmogulus | the echo in all |

The wind that moves the level is our own `snd_wind_height_1/wind_blow_loop_01`. The sources of pulse A are on the SND-RAID-4 page.

Turned down: 813503, a siren recorded in Belgorod in June 2025. It may be a real wartime alarm, so it does not belong in a game.
