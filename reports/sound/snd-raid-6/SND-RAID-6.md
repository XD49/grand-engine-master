# SND-RAID-6: the short pulse and the short siren, for the fast beats

The director approved SND-RAID-5 and picked **siren A, one siren behind the mountains**. The raid sound is now pulse A, then siren A 2.6 s after the blow, and no thaw sound.

Those two sounds are too long when the beats come fast. This page adds a short form of each. They are the same two sounds, not new ideas.

**See and hear:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-raid-6\clips\index.html` on the home PC. 4 clips, 1.8 MB, not in git.
**First one to hear:** `fast`, the last five beats at their real speed. It is 30 s.

## Weak points first

1. **Nobody has listened to any of this.**
2. **In the last two gaps the siren runs into the next pulse.** Those gaps are 4.4 and 3.7 s, and the siren is loudest 4.6 s after its blow. The blow is still 9.5 dB louder on full-range speakers, but only about 2 dB on a phone. I kept the 2.6 s wait because he approved it.
3. **Every short beat is the same recording.** About seven play in the last 45 s, so he may notice the repeat. A small random change of speed in the game helps. Real variants can come next.
4. **The short siren climbs less.** It starts near 590 Hz, peaks near 790 and ends near 560. The long one holds near 830 for some seconds, and that hold is what I took out.
5. **The change from long to short is sudden:** one beat is long and the next is short. The `change` clip is there to judge that.
6. **The machines, the guns and the fire are not in these clips.** In the real last minute they are all sounding too.

## The clips

| Clip | What it is |
|---|---|
| `fast` | the last five beats before the ice is gone, with the game's own gaps: 7.5, 6.3, 5.3 and 4.4 s |
| `change` | one long beat, then one short beat |
| `pulse_short` | the pulse alone, 3.7 s |
| `siren_short` | the siren alone, 4.2 s |

**The short pulse** is cut from the locked file. The first 0.9 s of the blow is the same, sample for sample. The draw-in before it is 0.6 s instead of 2.1, and the tail fades sooner.

**The short siren** is made from the same recording, pitch curve and space as siren A. The long hold is out, and it has one echo instead of two.

## For the Coder, when it is wired

The gaps come from `SwarmSleeper.cs` on `origin/survival/sleeper-1`: 22 s at first, 3.5 s at the end. With a full fire that is 14 beats in 3 minutes.

| | Long | Short |
|---|---|---|
| Use when the next beat is | 12 s away or more | less than 12 s away |
| Pulse file | `snd_raid_4/pulse_take_a.wav` | `snd_raid_6/pulse_a_short.wav` |
| The blow is this far into the file | 2.12 s | 0.60 s |
| Siren file | `snd_raid_5/siren_far_a.wav` | `snd_raid_6/siren_far_a_short.wav` |
| Siren starts, after the pulse file starts | 4.72 s | 3.20 s |
| Siren volume, against the pulse | 0.42 | 0.42 |

- **Start the pulse file early,** by 2.12 or 0.60 s, so that the blow lands on the beat and on the flash. If the file starts on the beat instead, the blow comes late, and by a different amount in each form.
- The siren is always 2.6 s after the blow.
- Let the siren ring out over the next pulse. Do not cut it.
- When he carries the core, the gaps go from 6 s to 20 s. The same 12 s rule works there.
- If the fire goes out, no new beat comes. A siren already waiting for its 2.6 s should still play: the core did call.
- The siren and the next blow together reach 0.9 of full volume in the fastest beats, before any other sound. The mix needs room for that.

## Questions for him

1. Do the last beats feel right: yes, too much siren, or too busy?
2. Is the change from long to short fine: yes or no?

If it is too much siren, my first fix is to play it on every second beat when the gap is under 6 s. That needs no new sound.

## Files

`ArtSource/Sound/snd_raid_6/`, 4 files: mono, 44.1 kHz, 16 bit, peak 0.70 or lower. The two `demo_` files are for listening only. Nothing is in Unity and nothing is wired.

![Spectrograms](spectrograms.jpg)

## Sources

Nothing new. The pulse's sources are on the SND-RAID-4 page. The siren is Freesound [376039](https://freesound.org/s/376039/), Siren in distance_01, kmckinney7, in the space of [846029](https://freesound.org/s/846029/), Balloon Pop, 300m Long Steel Tunnel, modusmogulus. Both are Creative Commons 0.
