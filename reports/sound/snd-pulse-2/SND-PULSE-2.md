# SND-PULSE-2: the core pulse, chosen by the director

25 Dec 2026. The director heard the clips and said the pulse is exactly what he wants. **It replaces pulse A and the short pulse.**

**Hear it:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-pulse-2\clips\pulse_beats.mp4` on the home PC (the last four beats). The clips are not in git.

## Weak points

1. **The licence depends on a subscription.** See "Licence" below.
2. **Almost all of it is deep bass.** On a phone or a small speaker most of the weight is lost.
3. **It is stereo.** If the game plays it from a point in the world, most of the width is lost.
4. **On a small speaker the balance changed.** Without the part under 250 Hz, the blow is 6 to 7 dB weaker than pulse A's, and about as loud as the siren.
5. The Checker passed the sound files. The Coder part below was corrected after that check. Nothing is in the game.

## Files

In `ArtSource/Sound/snd_pulse_2/`. Both are stereo, 44.1 kHz, 16 bit, 8.5 s, and start and end at zero.

| File | The blow comes | Loudest 0.4 s | Peak |
|---|---|---|---|
| `pulse_1_big.wav` | 0.25 s after the start | -11.2 dB | 0.67 |
| `pulse_3_big.wav` | 0.12 s after the start | -11.2 dB | 0.70 |

## For the Coder

Line numbers are from `survival/sleeper-1`.

- **Give the pulse its own name,** not `core_pulse_knock`. That old knock also plays when a machine survives a hit (`SwarmRig.cs:1101`), when the core is dropped (`SwarmSleeper.cs:208`) and when he takes it (`:336`). Leave the old knock in those three places.
- **Replace both lines of the beat, near and far** (`SwarmSleeper.cs:276` and `:277`), with the one new pulse. The rising whine (`core_whine_rise`) goes from the beat too, because it is not in the sound he approved. It stays where it is used for other things.
- **Take turns, starting with `pulse_3_big`,** then `pulse_1_big`, then 3 again. `Sfx` picks a file at random when several share a name (`Sfx.cs:45`), so this needs its own code or two separate names.
- **The same two files play on every beat,** slow or fast. The 12 s rule stays only for the siren: long siren when the next beat is 12 s away or more, short siren when it is less.
- **Pitch exactly 1.0.** `Sfx` changes every sound by up to 6 % (`Sfx.cs:44`), so the pulse must not go through that change.
- **Play it flat (2D) at every distance,** because he approved it in stereo. The price: near the core, the ear no longer tells him where it is.
- **Volume 1.0 near the core, falling with distance on the same curve as the blast boom.** Then the boom stays 3 dB louder than the pulse everywhere. The siren follows the same curve, so it keeps its place behind the pulse at every distance. **The siren's own volume is 0.23, long and short** (it was 0.34; the director found that too loud and chose a third quieter). This curve is my proposal; the director has not heard it.
- **Give it its own two sound players,** one for each file. The shared 16 cut the oldest sound when all are busy, and in a fight that could cut the 8.5 s tail. Two are enough: with beats every 3.5 s, a file comes back after 7 s, when it is almost silent. **These two players must still follow `Sfx.Master`** (0.6, `Sfx.cs:12` and `:44`). Without it the pulse is 4.4 dB too loud, louder than the boom.
- **Start the file before the beat,** 0.12 s for `pulse_3_big` and 0.25 s for `pulse_1_big`, so the blow lands on it.
- **The first beat cannot be known early,** so its file starts on the beat and the blow lands 0.12 s late. That is why `pulse_3_big` goes first. **The same after a fire is lit again:** that beat is not known early either, so start the turns again with `pulse_3_big`.
- `pulse_a_first_beat.wav` and `pulse_a_short.wav` are not needed: there is no draw-in any more.
- **The siren** still comes 2.6 s after the blow. That is 2.72 s after the start of `pulse_3_big` and 2.85 s after the start of `pulse_1_big`.
- When he takes the core the beats stop, as in SND-RAID-6.

## Checked by measuring

- Beats every 3.5 s, as after the blast, with the short siren on each, still at 0.34: the sum peaks at 0.82, so nothing clips. The old echo is about 15 dB under the next blow.
- The last four beats with sirens at 0.34 and the new boom: the sum peaks at 0.92.
- Not tested: how it sounds in the game with guns, wind and machines.

## Licence

- Source: "Gritty Sci-Fi" from Envato Elements, sounds 1 and 3. Downloaded by the director with a monthly subscription.
- The echo is made with a real tunnel recording from Freesound (846029, CC0).
- Read in full by Sound in the browser on 25 Dec 2026 (the Checker could not open the page): https://help.elements.envato.com/hc/en-us/articles/360000628966-Envato-Elements-License (last revised 6 October 2026).
- A game that is sold is allowed, with any number of copies, and the sounds may be changed and mixed.
- **The licence becomes permanent only when the game is completed while the subscription is active.** If the subscription is cancelled before that, the sounds must come out. The director will keep it until the game is finished.
- The page does not say if early access counts as completed, or what happens with updates after cancelling. Ask Envato before cancelling.
- Envato can end a licence, for example after a claim on the sound. Pulse A (`snd_raid_4/pulse_take_a.wav`) stays as the backup.
- **The raw pack stays out of git.** Players must not be able to take the sound out and use it by itself.
