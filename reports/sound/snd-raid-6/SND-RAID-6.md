# SND-RAID-6: the short pulse and the short siren, for the fast beats

The director approved SND-RAID-5 and picked **siren A, one siren behind the mountains**. The raid sound is now pulse A, then siren A 2.6 s after the blow, and no thaw sound.

Those two sounds are too long when the beats come fast. This page adds a short form of each. They are the same two sounds, not new ideas.

**See and hear:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-raid-6\clips\index.html` on the home PC. 6 clips, 3.2 MB, not in git.
**First one to hear:** `ending`, the last four beats and then the blast. It is 30 s.

**Corrected after the Checker's first look:** I had counted the beats with a 3 minute thaw. In the crash world the thaw takes 2 minutes, so the beats are fewer and further apart. The `fast` clip is gone and `ending` takes its place. The two short sounds did not change.

## Weak points first

1. **Nobody has listened to any of this.**
2. **The boom of the blast is weaker than the new pulse.** It should be the biggest sound of the raid. Its loudest part is 4 dB quieter than the pulse's blow, and 7 dB quieter on a phone. It is my old sound from 20 December, and it also clicks at its start and its end. I did not change it, because nobody has ordered that. In these clips I only faded its two ends.
3. **After the blast the beats are only 3.5 s apart,** and the short siren is 4.2 s long. With a siren on every beat, one runs into the next without a pause. On a phone the blow is only about 2 dB louder than the siren.
4. **The short siren climbs less.** It starts near 590 Hz, peaks near 790 and ends near 560. The long one holds near 830 for some seconds, and that hold is what I took out.
5. **The change from long to short is sudden:** one beat is long and the next is short. The `change` clip is there to judge that.
6. **Every short beat is the same recording.** Five play before the blast, and more after it if he waits. A small random change of speed in the game helps. Real variants can come next.
7. **The machines, the guns, the fire and the breaking ice are not in these clips.**
8. **I worked the times out from the code.** I did not measure them in a running game.

## The clips

| Clip | What it is |
|---|---|
| `ending` | the last four beats with a full fire, then the blast. The gaps are 9.2, 7.1 and 5.4 s, and the blast comes 2.4 s after the last beat. That beat has no siren |
| `after_every` | the blast, 10 s of quiet, then beats 3.5 s apart with a siren on every beat |
| `after_second` | the same, with a siren on every second beat |
| `change` | one long beat, then one short beat |
| `pulse_short` | the pulse alone, 3.7 s |
| `siren_short` | the siren alone, 4.2 s |

**The short pulse** is cut from the locked file. The first 0.9 s of the blow is the same, sample for sample. The draw-in before it is 0.6 s instead of 2.1, and the tail fades sooner.

**The short siren** is made from the same recording, pitch curve and space as siren A. The long hold is out, and it has one echo instead of two.

## For the Coder, when it is wired

The times come from `SwarmSleeper.cs` and `CrashWatchSettings.cs` on `origin/survival/sleeper-1`. The thaw takes 120 s with a full fire. That gives 9 beats before the blast: 4 long and 5 short. The gaps go from 22 s down to 5.4 s. A weaker fire thaws more slowly and gives more beats.

| | Long | Short |
|---|---|---|
| Use when the next beat is | 12 s away or more | less than 12 s away |
| Pulse file | `snd_raid_4/pulse_take_a.wav` | `snd_raid_6/pulse_a_short.wav` |
| The blow is this far into the file | 2.12 s | 0.60 s |
| Siren file | `snd_raid_5/siren_far_a.wav` | `snd_raid_6/siren_far_a_short.wav` |
| Siren starts, after the pulse file starts | 4.72 s | 3.20 s |
| Siren volume, against the pulse | 0.42 | 0.42 |

- **Start the pulse file early** when the next beat is known, by 2.12 or 0.60 s, so that the blow lands on the beat and on the flash. If the file starts on the beat instead, the blow comes late, and by a different amount in each form.
- **The first beat is not known early.** It comes when the thaw passes 0.08, or when the fire is lit again. My advice is to wait 2.12 s from that moment and let the pulse draw in first. The first wave then also comes 2.12 s later, so the Lead must agree. If not, start the long file 2.12 s in, at the blow, for that beat only.
- **If the beat is called off while the pulse draws in,** because the fire goes out or he takes the core, fade the pulse out in 0.2 s.
- The siren is always 2.6 s after the blow.
- Let the siren ring out over the next pulse. Do not cut it.
- **At the blast, drop a siren that is still waiting.** With a full fire the last siren would start 0.2 s after the boom, in the quiet that is meant to be his chance. If a siren is already sounding, fade it out in 0.5 s under the boom.
- **After the blast it is quiet for 10 s.** Then a beat comes every 3.5 s until he takes the core, if the fire still burns. Use the short files. Whether the siren is on every beat or every second one is question 2.
- When he carries the core, the gaps go from 6 s to 20 s. The same 12 s rule works there.
- If the fire goes out, no new beat comes. A siren already waiting for its 2.6 s should still play: the core did call.
- A siren and the next blow together can reach 0.9 of full volume, before any other sound. The mix needs room for that.

## Questions for him

1. Do the last beats feel right: yes, too much siren, or too busy?
2. After the blast: a siren on every beat, or on every second beat?
3. Is the change from long to short fine: yes or no?

My pick for question 2, unheard: every second beat. The blow then lands clear of the siren half the time.

## Files

`ArtSource/Sound/snd_raid_6/`, 6 files: mono, 44.1 kHz, 16 bit, peak 0.70 or lower. The four `demo_` files are for listening only. Nothing is in Unity and nothing is wired.

![Spectrograms](spectrograms.jpg)

## Sources

Nothing new. The pulse's sources are on the SND-RAID-4 page. The siren is Freesound [376039](https://freesound.org/s/376039/), Siren in distance_01, kmckinney7, in the space of [846029](https://freesound.org/s/846029/), Balloon Pop, 300m Long Steel Tunnel, modusmogulus. Both are Creative Commons 0.
