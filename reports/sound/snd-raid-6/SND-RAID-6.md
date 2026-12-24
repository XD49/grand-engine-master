# SND-RAID-6: the fast beats and the blast

**Changed on 25 Dec by the director: see `../snd-pulse-2/SND-PULSE-2.md`.** There is a new pulse, and the siren is at 0.23, not 0.34. Where the two pages differ, that page is right. The siren files, the 12 s rule for the siren, the boom, and the rules at the blast still come from here.

The director approved SND-RAID-5 and picked **siren A, one siren behind the mountains**. The raid sound is now pulse A, then siren A 2.6 s after the blow, and no thaw sound.

Those two sounds are too long when the beats come fast. This page adds a short form of each. They are the same two sounds, not new ideas. It also has **a new boom for the blast**, because the old one was weaker than the new pulse and clicked.

**See and hear:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-raid-6\clips\index.html` on the home PC. 8 clips, 4.5 MB, not in git.
**First one to hear:** `ending`, the last four beats and then the blast. It is 30 s.

**Corrected after the Checker's first look:** I had counted the beats with a 3 minute thaw. In the crash world the thaw takes 2 minutes, so the beats are fewer and further apart. The `fast` clip is gone and `ending` takes its place. The two short sounds did not change.

## Weak points first

1. **Nobody has listened to any of this.**
2. **The new boom is still dense,** so it may sound rough on good headphones. The first version was also clipped flat in its first half second, and the Checker caught it. That is gone, and it cost 1 dB of loudness.
3. **After the blast the beats are only 3.5 s apart,** and the short siren is 4.2 s long. With a siren on every beat, one runs into the next without a pause. On a phone the blow is only about 2 dB louder than the siren.
4. **The short siren climbs less.** It starts near 590 Hz, peaks near 790 and ends near 560. The long one holds near 830 for some seconds, and that hold is what I took out.
5. **The change from long to short is sudden:** one beat is long and the next is short. The `change` clip is there to judge that.
6. **Every short beat is the same recording.** Five play before the blast, and more after it if he waits. A small random change of speed in the game helps. Real variants can come next.
7. **The machines, the guns, the fire and the breaking ice are not in these clips.**
8. **In `ending` the clip stops before the boom has died away.** The `boom` clip has all of it.
9. **I worked the times out from the code.** I did not measure them in a running game.

## The clips

All clips play at the volumes the game should use, so he can compare them. That makes `siren_short` quiet when heard alone.

| Clip | What it is |
|---|---|
| `ending` | the last four beats with a full fire, then the blast. The gaps are 9.2, 7.1 and 5.4 s, and the blast comes 2.4 s after the last beat. That beat has no siren |
| `boom` | the new boom alone, 9.2 s |
| `after_every` | the blast, 10 s of quiet, then beats 3.5 s apart with a siren on every beat |
| `after_second` | the same, with a siren on every second beat |
| `first_beat` | the first beat of all, from the blow and then with the draw-in |
| `change` | one long beat, then one short beat |
| `pulse_short` | the pulse alone, 3.7 s |
| `siren_short` | the siren alone, 4.2 s |

**The short pulse** is cut from the locked file. The first 0.9 s of the blow is the same, sample for sample. The draw-in before it is 0.6 s instead of 2.1, and the tail fades sooner.

**The short siren** is made from the same recording, pitch curve and space as siren A. The long hold is out, and it has one echo instead of two.

**The new boom** is built around two real dynamite blasts in the Andes, with a cannon, thunder, a glacier breaking and the same gong as the pulse, bent lower. It hits at once, falls for 9 s, and the mountains answer. It starts and ends at zero, so it does not click.

| Loudest 0.4 s | Full range | Phone |
|---|---|---|
| Old boom | -13.0 dB | -23.6 dB |
| Pulse A, the blow | -9.0 dB | -16.2 dB |
| **New boom** | **-8.0 dB** | **-14.3 dB** |

These are the files at full volume. In the game the pulse plays at 0.80, so the boom is 3 dB louder than the pulse, and about 4 dB louder on a phone. It also stays loud for much longer.

"Phone" means everything under 250 Hz is taken away. It is a simulation.

**The first beat from the blow** does not sound cut off as far as I can measure: the pulse has a tenth of a second of near silence before its blow, and the cut is there. What is lost is the warning. I cannot hear it, so both ways are in one clip.

## For the Coder, when it is wired

The times come from `SwarmSleeper.cs` and `CrashWatchSettings.cs` on `origin/survival/sleeper-1`. The thaw takes 120 s with a full fire. That gives 9 beats before the blast: 4 long and 5 short. The gaps go from 22 s down to 5.4 s. A weaker fire thaws more slowly and gives more beats.

| | Long | Short |
|---|---|---|
| Use when the next beat is | 12 s away or more | less than 12 s away |
| Pulse file | `snd_raid_4/pulse_take_a.wav` | `snd_raid_6/pulse_a_short.wav` |
| The blow is this far into the file | 2.12 s | 0.60 s |
| Siren file | `snd_raid_5/siren_far_a.wav` | `snd_raid_6/siren_far_a_short.wav` |
| Siren starts, after the pulse file starts | 4.72 s | 3.20 s |
| Pulse volume | 0.80 | 0.80 |
| Siren volume | 0.34 | 0.34 |

- **Volumes:** the boom plays at 1.0 and the pulse at 0.80, so the boom is 3 dB louder. The siren is still 0.42 of the pulse, which gives 0.34.
- **Start the pulse file early** when the next beat is known, by 2.12 or 0.60 s, so that the blow lands on the beat and on the flash. If the file starts on the beat instead, the blow comes late, and by a different amount in each form.
- **The first beat has no draw-in** (the Lead's ruling, because this beat also calls the Watcher's gaze: a wait would move the gaze and the raid too, not only the first wave). It comes when the thaw passes 0.08, or when the fire is lit again, and nothing knows that time before. Play `snd_raid_6/pulse_a_first_beat.wav` on the beat: its blow is at 0 s. The siren starts 2.60 s later, long or short by the 12 s rule, because a fire lit again late can have fast beats at once. Every later beat has the draw-in.
- **If the beat is called off while the pulse draws in,** because the fire goes out or he takes the core, fade the pulse out in 0.2 s.
- The siren is always 2.6 s after the blow.
- Let the siren ring out over the next pulse. Do not cut it.
- **The boom** is `snd_raid_6/core_blast_boom_new.wav`. It hits at 0 s, so play it at the moment of the blast. The old `core_blast_boom` stays under its own name until the director has heard the new one.
- **At the blast, drop a siren that is still waiting.** With a full fire the last siren would start 0.2 s after the boom, in the quiet that is meant to be his chance. If a siren is already sounding, fade it out in 0.5 s under the boom.
- **After the blast it is quiet for 10 s.** Then a beat comes every 3.5 s until he takes the core, if the fire still burns. Use the short files. Whether the siren is on every beat or every second one is question 2.
- **When he takes the core, the beats stop.** His Play button starts the world with the Watcher's raid on, and then a taken or dropped core is silent. Drop a siren that is still waiting, and fade a sounding one out in 0.5 s. Only with the Watcher's raid off does a carried core go on beating, with gaps from 6 to 20 s. The same 12 s rule works there.
- If the fire goes out, no new beat comes. A siren already waiting for its 2.6 s should still play: the core did call.
- At these volumes a siren and the next blow together stay under 0.75 of full volume, before any other sound.

## Questions for him

1. Do the last beats feel right: yes, too much siren, or too busy?
2. After the blast: a siren on every beat, or on every second beat?
3. Is the change from long to short fine: yes or no?

My pick for question 2, unheard: every second beat. The blow then lands clear of the siren half the time.

## Files

`ArtSource/Sound/snd_raid_6/`, 9 files: mono, 44.1 kHz, 16 bit, peak 0.70 or lower. The five `demo_` files are for listening only. Nothing is in Unity and nothing is wired.

![Spectrograms](spectrograms.jpg)

## Sources

All show Creative Commons 0 on their own page. No synthesis. I worked from the site's free preview files, which are compressed.

The pulse's sources are on the SND-RAID-4 page. The rest:

| Freesound | Title | Used in |
|---|---|---|
| [251401](https://freesound.org/s/251401/) | Dynamite explosion in the mountain, felix.blume | boom |
| [160798](https://freesound.org/s/160798/) | 120527 09 Dynamite 4, Evan Cruder | boom, the mountain echo |
| [187767](https://freesound.org/s/187767/) | Cannon Shot, qubodup (from a US government video) | boom |
| [243614](https://freesound.org/s/243614/) | Thunderstorm lightning strike, foad | boom |
| [271008](https://freesound.org/s/271008/) | glacierCalving, CCCanary | boom |
| [737896](https://freesound.org/s/737896/) | Ice - Lake fractures, Vrymaa | boom |
| [677719](https://freesound.org/s/677719/) | Breaking icicles, AugustSandberg | boom, the pieces coming down |
| [235459](https://freesound.org/s/235459/) | Gong_Hits_slow, jcdecha | boom, the bass |
| [376039](https://freesound.org/s/376039/) | Siren in distance_01, kmckinney7 | siren |
| [846029](https://freesound.org/s/846029/) | Balloon Pop, 300m Long Steel Tunnel, modusmogulus | the space of all |

Turned down: 231765, Tank Explosion. Its own page says it is synthesised.
