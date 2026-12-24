# SND-PULSE-2: pulse, endless rise and blast (the one wiring page)

25 Dec 2026. The director chose all three sounds himself, by ear, in chat. **This page replaces the wiring parts of SND-RAID-4, 5 and 6.**

**Changed later the same day:** the endless rise replaces the siren. There is no siren any more, long or short.

**Hear it:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-pulse-2\clips\` on the home PC. `rise_third_speed_with_pulses.mp4` has the pulse and the rise, `blast_in_the_raid.mp4` has the blast (with the old siren). No clip has the rise and the blast together. The clips are not in git.

## Weak points

1. **The pulse and the blast depend on a subscription.** See "Licence".
2. **The blast is only 2 dB louder than the pulse.** It is much brighter (about 9 dB louder above 250 Hz) and lasts longer, but if it does not feel like the biggest sound, turn the pulse and the rise down. The blast has no room left.
3. **The pulse is almost all deep bass.** On a phone or small speaker most of its weight is lost.
4. **The rise is very quiet,** 20 dB under the pulse, as he asked. Wind and guns may cover it. It is one number to turn up.
5. Not tested in the game with guns, wind and machines.

## What he has approved, and what he has not heard

| He heard it and said yes | His words |
|---|---|
| The pulse: `pulse_1_big` and `pulse_3_big`, taking turns, one form for slow and fast beats | "exactly what i want" |
| The endless rise (it seems to climb for ever), made from the real siren, at half the siren's last loudness, one octave in 36 s | "I like the endless rise", "A third" (of the first speed) |
| The blast: `core_blast_big` | "Bigger" |

**My proposals, not heard by him. Build these behind a switch:**
- P1. The volume with distance (the curve below) for the pulse and the rise.
- P2. Both ice cracks left out at the blast.
- P3. The dying machine sound stays as it is today when the blast kills one. It is not in the clip he heard.

- P4. When the rise starts, stops and comes back (see "The endless rise"). He heard it fading in over 6 s under the last four beats, nothing else.

## Files

All 44.1 kHz, 16 bit. All start and end at zero except the rise, whose end runs straight into its start.

| Sound | File in `ArtSource/Sound/` | Length | The hit comes | Volume |
|---|---|---|---|---|
| Pulse, first and every odd beat | `snd_pulse_2/pulse_3_big.wav`, stereo | 8.5 s | 0.12 s after the start | 1.0 |
| Pulse, every even beat | `snd_pulse_2/pulse_1_big.wav`, stereo | 8.5 s | 0.25 s after the start | 1.0 |
| Endless rise, a loop | `snd_pulse_2/rise_loop_slow.wav`, stereo | 36.0 s | | 0.20 |
| Blast | `snd_pulse_2/core_blast_big.wav`, stereo | 9.4 s | at once (full after 0.08 s) | 1.0 |

Not used any more: `siren_far_a`, `siren_far_a_short`, `pulse_take_a`, `pulse_a_short`, `pulse_a_first_beat`, `core_blast_boom_new`. Keep them as free backups.

## For the Coder

Line numbers are from `survival/sleeper-1`.

**All three**
- **Play them flat (2D),** because he approved the pulse and the blast in stereo. The price: near the core, the ear does not tell him where it is.
- **Pitch exactly 1.0.** `Sfx` changes every sound by up to 6 % (`Sfx.cs:44`), so these must go around that.
- **Give them their own sound players:** two for the pulse, one for the rise, one for the blast. The shared 16 cut the oldest sound when all are busy.
- **These players must still follow `Sfx.Master`** (0.6, `Sfx.cs:12` and `:44`). The blast file peaks at 0.95 and needs that headroom.
- **P1, volume with distance:** one curve for all three, the one the blast has today: full up to 20 m, falling to 0.45 at 160 m. Then the balance between them is the same everywhere. Switch off = no fall with distance.

**The pulse**
- **Its own name,** not `core_pulse_knock`. The old knock stays for hits (`SwarmRig.cs:1101`), the drop (`SwarmSleeper.cs:208`) and the take (`:336`).
- **Replace both beat lines, near and far** (`SwarmSleeper.cs:276` and `:277`). The rising whine (`core_whine_rise`) goes from the beat, because it is not in the sound he approved. It stays where it is used for other things.
- **Taking turns needs its own code.** `Sfx` picks a file at random (`Sfx.cs:45`).
- **Start the file before the beat** by 0.12 or 0.25 s, so the hit lands on it. If the beat is called off in that time, fade the pulse out in 0.1 s.
- **The first beat, and the first after a fire is lit again,** cannot be known early. Start the file on the beat, and always with `pulse_3_big`: its hit is then only 0.12 s late.
- Let each pulse ring out under the next.

**The endless rise**
- One looping player, from the first sample to the last. Import it as PCM or Vorbis, never MP3: MP3 adds a gap at the join.
- It must not start again on every beat. It runs on by itself under them.
- **P4, one switch, off = the rise plays from the first beat until the core is taken:**
  - It starts 2.7 s after the first beat and fades in over 6 s.
  - If the fire goes out it fades out in 2 s. It fades in again after the next beat.
  - At the blast it stops in 0.15 s. The sudden silence should make the blast feel bigger.
  - After the 10 quiet seconds it comes back with the beats, fading in over 6 s.
  - When he takes the core it fades out in 0.5 s.
- **Always, with the switch on or off, the loop must stop:**
  - When he dies: fade out in 0.5 s.
  - When a save is loaded or the world restarts: stop at once. If the loaded raid is running, it fades in again after the next beat.
  - When he goes so far that the beats no longer play: fade out in 2 s. It fades in again after the next beat he can hear.
  - When the game is paused, it pauses too.

**The blast**
- Its own name, played where `core_blast_boom` plays now (`SwarmSleeper.cs:397`).
- **P2, the ice cracks:** two play at the blast today, at the same moment: one with the blast (`:397`) and one when the ice comes off (`IceOff`, `:415`). Neither is in the sound he approved, so leave out both. One switch for both: on = both play, as today. If the last blast is turned off (`lastBlast`), the crack in `IceOff` always plays, because then it is the only sound.
- **P3, the dying machine:** `machine_die` (`:398`) also plays at full volume when the blast kills one. Leave it as it is.
- **Fade a pulse that is still sounding out in 0.1 s,** starting at the blast. The thaw can finish right after a beat, and without the fade the two together reach 1.62 (0.97 after Master), which leaves no room for guns. With it the sum never goes above the blast's own 0.95 (0.57 after Master).
- The rise stops here too (P4).
- 10 s of quiet follow, as today. Then the beats come every 3.5 s.

## Checked by measuring

| | Loudest 0.4 s, both ears | Without the part under 250 Hz |
|---|---|---|
| Blast | -8.6 dB | -12.2 dB |
| Pulse | -10.6 dB | -20.8 dB |

- The blast file is the same, byte for byte, as the one in the clip he chose. Peak 0.95, no flat tops. At 9.2 s it is at -66 dB, before the first beat after the quiet.
- Rise: loudness steady within 0.6 dB over 3 s (over 0.4 s it moves 4.2 dB), and the step where it loops (0.010) is smaller than the normal steps around it (0.041). At volume 0.20 it is at -30.8 dB, 7 dB under the last siren (-23.7), so slightly less than half. The clip he chose has this same level.
- The join of the rise has a very small kink above 6 kHz, near -81 dB at volume 0.20 (found by the Checker). Nobody should hear it. Fix it if the file is ever made again.
- Peaks before Master: pulse and rise 0.80 at most, blast and a fading rise 1.05 at most (0.63 after Master).
- Pulse and blast together, with the blast at any moment up to 3.5 s after a hit: 1.62 at worst without the 0.1 s fade, 0.95 with it. In the clip he heard, the pulse was not faded, but it was already far below the blast there. This does not count the ice cracks, a dying machine or guns.

## Licence

- Pulse: "Gritty Sci-Fi", sounds 1 and 3. Blast: "Explosion Sci-Fi" (`ODY-1572-002`). Both from Envato Elements, downloaded by the director with a monthly subscription.
- The echo on both is made with a real tunnel recording from Freesound (846029, CC0). The rise is made from the same CC0 siren as before (Freesound 376039, see SND-RAID-5) and the same tunnel, no synthesis.
- Read in full by Sound in the browser on 25 Dec 2026 (the Checker could not open the page): https://help.elements.envato.com/hc/en-us/articles/360000628966-Envato-Elements-License (last revised 6 October 2026).
- A game that is sold is allowed, with any number of copies, and the sounds may be changed and mixed.
- **The licence becomes permanent only when the game is completed while the subscription is active.** If the subscription is cancelled before that, the sounds must come out. The director will keep it until the game is finished.
- The page does not say if early access counts as completed, or what happens with updates after cancelling. Ask Envato before cancelling.
- Envato can end a licence, for example after a claim on the sound. The free backups are pulse A (`snd_raid_4/pulse_take_a.wav`) and `snd_raid_6/core_blast_boom_new.wav`.
- **The raw packs stay out of git.** Players must not be able to take a sound out and use it by itself.
