# SND-RAID-3: the raid sounds, second round

The director answered snd-raid-2 on 24 Dec at 22:56: revise, no to all four questions. His words, as the Lead passed them on: "No sound is good enough yet." This round has 3 takes of the melting ice, 3 of the core's pulse, 4 of the siren, and 4 other raid sounds made again.

**See and hear:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-raid-3\clips\index.html` on the home PC. 19 clips, 3 MB, not in git.
**First one to hear:** the three pulses, `pulse_a`, `pulse_b`, `pulse_c`. Use headphones or real speakers.

## Weak points first

1. **Nobody has listened to any of this.** I shaped the sounds by measurements and spectrograms. I can show that a note falls. I cannot tell whether it feels intense.
2. **The pulses need real speakers.** Much of a bass drop is below what a phone plays. I added an electric layer higher up, so a phone still gives the hit, but at about half the strength.
3. **Thaw A can still fail the way the last one did.** It has short dry cracks in it. I slowed them and put ringing icicles and running water over them. If he hears twigs again, take B or C.
4. **Thaw B may sound like frying.** It is ice on a hot pan and water on a hot stove.
5. **Thaw C is hardly water.** It is mostly deep ice. It can also be mistaken for the core, because its cracks fall in pitch too.
6. **Siren C holds one note for about 2 s.** Held notes belong to the Watcher. If he picks C, I will bend it.
7. **The takes repeat.** Each is one version. The picked ones still need two or three variants. The thaw needs a slow and a fast form, and the pulse an early and a late form.
8. **The pictures are stills,** the same ones as last round. The thaw and ice-off pictures show the wrong machine: they show the Knocker, and the first sleeper is now the charger. The clips say so.
9. **Loudness is not the game's.** Every clip is raised to the same peak, 0.70. In the first version the LAST clips of ice off, prying and core in hand were quieter than NEW, so NEW could win for that alone. That is repaired. Equal peaks do not mean equally loud to the ear.

## The takes

| Clip | What it is |
|---|---|
| `thaw_a` | icicles ringing, slowed cracks, melt water in a gutter, two faint lake-ice cracks |
| `thaw_b` | drops hissing on hot metal, ice sizzling, two cracks |
| `thaw_c` | thick lake ice cracking deep down, icicles, a little water |
| `pulse_a` | one hit. A big Tesla coil and a low gong fall together into the bass |
| `pulse_b` | it draws in for 1 s, stops dead, then drops further than A |
| `pulse_c` | two hits 0.4 s apart, like a heart, with sparks |
| `siren_a` | a hand-cranked siren through a blown horn speaker, which cuts out for a moment |
| `siren_b` | a foghorn that the wind bends and covers |
| `siren_c` | a ship horn, torn by the hum of a power station |
| `siren_d` | a city siren, slowed, out of tune with itself, over cracking ice |
| `both` | pulse A, then siren A half as loud, half a second later. **That delay is my proposal.** Today the game starts both at the same moment |

**My pick, unheard:** pulse B, siren A, thaw A. Pulse B is the closest to his words: a drop needs the silence before it. Clip `both` uses pulse A, because it is short enough to repeat.

## Made again

The `LAST` clip is last round's sound and `NEW` is this one.

| Sound | What was wrong | Now |
|---|---|---|
| All the ice comes off | close to something breaking | thick lake ice giving way, ice falling, icicles, a short hiss |
| Prying the core out | a creaking lamp neck | ice cracks while the current climbs |
| The core is in your hands | an electric motor running down, so an engine | an ice snap, then a short energy drop |
| You got away | a diesel and a vacuum cleaner | the current dies away over three weaker and weaker pulses |

**"You got away" never plays in the Watcher's raid.** The game only runs it when that raid is switched off.

## Left as they are

- **First ice, more ice, last big piece falls:** they must match the thaw he picks, so I make them after his answer. They come from last round's kind of ice, so expect them to change.
- **A machine answers, near and far:** made from the same diesel as the old core. A machine may sound like an engine, but he has not judged that.
- **A new wave comes** and **the machines leave:** legs only, no engine and no ice.

## Questions for him

1. Which melting ice: A, B, C or none?
2. Which pulse: A, B, C or none?
3. Which siren: A, B, C, D or none?
4. Do the four new ones beat the last ones?

## One rule to decide later

Today a siren plays with every beat, and beats come down to 3.5 s apart. These sirens are 4.6 to 5.6 s long, so they would overlap. I suggest the pulse on every beat and the siren on every third one, half a second after its pulse. Pulse B is 3.3 s, which just fits.

## Measured

"Loudest" is the strongest 0.4 s. "On a phone" is the same with everything under 300 Hz taken away.

| Sound | Seconds | Loudest | On a phone |
|---|---|---|---|
| last round's core beat | 2.1 | 0.25 | 0.20 |
| pulse A | 2.8 | 0.30 | 0.16 |
| pulse B | 3.3 | 0.33 | 0.13 |
| pulse C | 2.5 | 0.33 | 0.14 |
| siren A | 4.6 | 0.38 | 0.38 |
| siren B | 5.2 | 0.34 | 0.23 |
| siren C | 4.8 | 0.32 | 0.20 |
| siren D | 5.6 | 0.32 | 0.26 |
| thaw A | 8.0 loop | 0.14 | 0.13 |
| thaw B | 8.0 loop | 0.11 | 0.11 |
| thaw C | 8.0 loop | 0.28 | 0.09 |

All 14 files are in `ArtSource/Sound/snd_raid_3/`: mono, 44.1 kHz, 16 bit, peak 0.70 or lower. Nothing is in Unity and nothing is wired.

![Spectrograms](spectrograms.jpg)

## Sources

All show Creative Commons 0 on their own page. No synthesis: cut, slowed, bent in speed, filtered, overdriven and layered only. I worked from the site's free preview files, which are compressed.

| Freesound | Title | Used in |
|---|---|---|
| [677719](https://freesound.org/s/677719/) | Breaking icicles, AugustSandberg | thaw A and C, ice off, core in hand |
| [168712](https://freesound.org/s/168712/) | Ice Cracks, karlis.stigis | thaw A and B, prying, core in hand |
| [169897](https://freesound.org/s/169897/) | ice_cracking_01, Mooe | thaw A |
| [737896](https://freesound.org/s/737896/) | Ice - Lake fractures, Vrymaa | thaw A and C, pulse C, siren D, ice off, prying |
| [850047](https://freesound.org/s/850047/) | Ice melting in gutters, one_moment | all thaws |
| [108239](https://freesound.org/s/108239/) | Melting Ice (on a hot pan), cgero88 | thaw A and B |
| [870180](https://freesound.org/s/870180/) | Water Poured onto a Burning Fireplace, bassimat | thaw B, ice off |
| [235597](https://freesound.org/s/235597/) | Water_Sizzle_TwoDrops, tcrocker68 | thaw B |
| [320722](https://freesound.org/s/320722/) | Freezer Ice Bucket, AlfredHitch | ice off |
| [145505](https://freesound.org/s/145505/) | Tesla descending, Rmutt | all pulses, prying, core in hand, got away |
| [235459](https://freesound.org/s/235459/) | Gong_Hits_slow, jcdecha | all pulses, core in hand, got away |
| [362975](https://freesound.org/s/362975/) | Big Tesla coil sound cut, follytowers | pulses A and C, siren A, core in hand |
| [148154](https://freesound.org/s/148154/) | Raw Dykes power station, EMF recording, LeicesterSoundmap | pulse B, siren C |
| [243614](https://freesound.org/s/243614/) | Thunderstorm lightning strike, foad | pulses A and B, siren C |
| [239498](https://freesound.org/s/239498/) | Hand cranked siren, mikewest | siren A |
| [543897](https://freesound.org/s/543897/) | Foghorn *4 BLASTS*, SoundsExciting | siren B |
| [777497](https://freesound.org/s/777497/) | Cruise ship fog horn, Lord_Tarkus | siren C |
| [336640](https://freesound.org/s/336640/) | Alarm, Air Raid Siren, Test, Devonport, Sony PCM M-10, audiojacked | siren D |

Siren B also uses the wind from SND-WIND-HEIGHT-1.
