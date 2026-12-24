# SND-PULSE-2: the core pulse, chosen by the director

25 Dec 2026. The director heard the clips and said the pulse is exactly what he wants. **It replaces pulse A and the short pulse.**

**Hear it:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-pulse-2\clips\pulse_beats.mp4` on the home PC (the last four beats). The clips are not in git.

## Weak points

1. **The licence depends on a subscription.** See "Licence" below.
2. **Almost all of it is deep bass.** On a phone or a small speaker most of the weight is lost.
3. **It is stereo.** If the game plays it from a point in the world, most of the width is lost.
4. Not checked by the Checker, and not in the game.

## Files

In `ArtSource/Sound/snd_pulse_2/`. Both are stereo, 44.1 kHz, 16 bit, 8.5 s, and start and end at zero.

| File | The blow comes | Loudest 0.4 s | Peak |
|---|---|---|---|
| `pulse_1_big.wav` | 0.25 s after the start | -11.2 dB | 0.67 |
| `pulse_3_big.wav` | 0.12 s after the start | -11.2 dB | 0.70 |

## For the Coder

- **Take turns:** beat 1 plays `pulse_1_big`, beat 2 plays `pulse_3_big`, then 1 again, and so on.
- **The same two files play on every beat,** slow or fast. The 12 s rule for the pulse is gone. (It stays for the siren: long siren when the next beat is 12 s away or more, short siren when it is less.)
- **Volume 1.0** (pulse A was 0.80). The files are quieter, so the balance stays as it was: the boom at 1.0 is 3 dB louder than the pulse.
- **Pitch 1.0, always.** The code now changes the pitch of the old knock a little on each beat (`SwarmSleeper.cs:276`). Leave that out.
- **Play it flat (`Play2D`) at every distance,** because he approved it in stereo. The code already does this beyond 40 m, with the volume falling with distance. The price is that the ear no longer tells him where the core is when he is near it.
- **Let each pulse ring out** under the next one. Do not cut it off.
- **Start the file 0.25 s or 0.12 s before the beat,** so the blow lands on it. If that is hard, start it on the beat.
- **There is no draw-in any more,** so the first beat needs nothing special. `pulse_a_first_beat.wav` and `pulse_a_short.wav` are not needed.
- **The siren** still comes 2.6 s after the blow, at 0.34. That is 2.85 s after the start of `pulse_1_big` and 2.72 s after the start of `pulse_3_big`.
- When he takes the core the beats stop, as in SND-RAID-6.

## Checked by measuring

- Beats every 3.5 s, as after the blast, with the short siren on each: the sum peaks at 0.82, so nothing clips. The old echo is about 15 dB under the next blow.
- The last four beats with sirens and the new boom: the sum peaks at 0.92.

## Licence

- Source: "Gritty Sci-Fi" from Envato Elements, sounds 1 and 3. Downloaded by the director with a monthly subscription.
- The echo is made with a real tunnel recording from Freesound (846029, CC0).
- Read on 25 Dec 2026: https://help.elements.envato.com/hc/en-us/articles/360000628966-Envato-Elements-License (last revised 6 October 2026).
- A game that is sold is allowed, with any number of copies, and the sounds may be changed and mixed.
- **The licence becomes permanent only when the game is completed while the subscription is active.** If the subscription is cancelled before that, the sounds must come out. The director will keep it until the game is finished.
- The page does not say if early access counts as completed, or what happens with updates after cancelling. Ask Envato before cancelling.
- Envato can end a licence, for example after a claim on the sound. Pulse A (`snd_raid_4/pulse_take_a.wav`) stays as the backup.
- **The raw pack stays out of git.** Players must not be able to take the sound out and use it by itself.
