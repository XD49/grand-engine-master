# SND-RAID-4: the raid sounds, made big

The director sent the whole SND-RAID-3 card back. His words, as the Lead passed them on: "I think i want the sound to sound cinematic. Imagine Dune. Something big." So the thaw, the pulse and the siren start again from nothing. No take from last round is reused.

**See and hear:** `D:\Game Dev\Dopamine Factory\reports\sound\snd-raid-4\clips\index.html` on the home PC. 10 clips, 3 MB, not in git.
**First one to hear:** `scene`, the whole moment in 24 s. Then the single takes. Use headphones or real speakers the first time.

## Weak points first

1. **Nobody has listened to any of this.** I worked from measurements and pictures of the sound. They show that a blow is loud, falls and rings. They cannot show that it feels big.
2. **The deepest bass is lost on a phone.** See the table below. Pulse A dives to about 55 Hz, and a phone does not play that. I gave each hit short overtones, so the blow is still the loudest thing on a phone, but there it is a hit and not a drop.
3. **The pulses and the sirens are too long for the end of the thaw.** The pulses last 8 to 9 s and the sirens about 9.3 s. The game starts with 22 s between beats and ends with 3.5 s. A picked pulse needs a short form for the end. A picked siren needs one too, or it must not play on every beat.
4. **Pulses A and B begin before the blow.** A draws in for 2.1 s and B for 1.1 s. In the game the blow would come that much after the beat, unless a Coder starts the sound early.
5. **The thaws repeat every 10 s,** and each has big moments he will learn to recognise. For the game I would split a picked thaw into a quiet bed and separate breaks at random times.
6. **Siren C is the closest to the Watcher.** Both are long, bending tones. If he picks it, compare the two before it goes in the game.
7. **Siren B has a real bull in it.** If he hears a cow, it has failed. Take A or C.
8. **All of it is mono,** like our other sounds. Films get much of their size from left and right. If he likes the direction but wants it wider, that is the next thing to add.
9. **The pictures are stills.** The thaw pictures show the Knocker, and the first sleeper is now the charger. The clips say so.

## What makes them big

- **The space is real, then stretched.** Most layers ring in a recording of a 300 m steel tunnel, slowed until the space sounds more than twice as large.
- **Silence before the blow.** In pulse A and B everything stops for about 0.1 to 0.2 s first.
- **The bass lands and stays.** Pulse A falls from 173 to 58 Hz in the first second, then holds near 55 for about 3 s more.
- **The mountains answer.** The pulses and siren B come back quieter and duller after 1.5 to 3 s.
- **Dune was used for size only.** I left out chanting and throat singing, because those films are known for it.

## The takes

| Clip | The idea |
|---|---|
| `scene` | thaw A works, the air is pulled in, silence, pulse A, then siren A comes over the hills |
| `pulse_a` | the valley breathes in, then one blow. A slowed human breath, a cannon, a big gong |
| `pulse_b` | stored power lets go. An electric current dives, beating slower and slower as it empties |
| `pulse_c` | ice cracks far away, the ground rolls towards you, and the wave goes through you |
| `siren_a` | a hand siren slowed until it is as big as a valley. The second one answers from far off |
| `siren_b` | a machine with a throat: horns, a ship and a bull, bent together |
| `siren_c` | the wind howls through dead machines |
| `thaw_a` | a glacier breaks: heavy falls with the ground under them |
| `thaw_b` | the frozen lake sings: cracks that dive, icicles slowed into bells |
| `thaw_c` | something breathes under the ice, and the steel groans |

**My pick, unheard:** pulse A, siren A, thaw A. That is why they are in the scene. But **pulse B is closest to his own words**, so judge B as seriously as A. If he picks B, I make the scene again with it. Siren A keeps the siren he said he liked, without the clean sound.

**In the scene the siren starts 2.6 s after the blow and fades in.** The sound still gets quieter until about 4.5 s after the blow, and the siren is loudest at about 7 to 8 s. That timing is my proposal. Today the game starts both at the same moment.

## Questions for him

1. Is this the right direction: yes or no?
2. Which pulse: A, B, C or none? His words for it, on the round before last, as the Lead passed them on: "It should be more like energy with bass drop feeling, intense energy pulse instead. I think the pulse needs to have a very scifi energy bass drop pulse."
3. Which siren: A, B, C or none?
4. Which thaw: A, B, C or none?

## What is lost on small speakers

Measured, not heard. I removed the low end the way a small speaker does and measured the loudest 0.4 s again. The numbers are dB lost. 6 dB is half.

| Clip | Laptop (under 150 Hz gone) | Phone (under 250 Hz gone) | Tiny phone (under 400 Hz gone) | What you miss on a phone |
|---|---|---|---|---|
| scene | 3 | 7 | 11 | the floor under the blow |
| pulse A | 3 | 7 | 10 | the long low hold after the hit |
| pulse B | 1 | 6 | 9 | the drop. The beating current stays |
| pulse C | 4 | 7 | 11 | the ground rolling in |
| siren A | 1 | 3 | 5 | little |
| siren B | 3 | 5 | 7 | the chest of it |
| siren C | 2 | 5 | 11 | the lower howl |
| thaw A | 5 | 8 | 12 | the weight of the falls |
| thaw B | 8 | 12 | 18 | most of the dives. **Weakest on a phone** |
| thaw C | 7 | 11 | 15 | much of the breathing |

In the scene the blow is louder than the siren everywhere: by 6 dB on full-range speakers and by 1.6 dB on a phone. On headphones nothing sits under 30 Hz, so no power is wasted there.

## Files

`ArtSource/Sound/snd_raid_4/`, 10 files: mono, 44.1 kHz, 16 bit, peak 0.70. Pulses 8 to 9 s, sirens about 9.3 s, thaws 10 s loops, the scene 24 s. The first version of thaw A and C was likely to click where the loop joins (a jump of 1126 and 1425). That is mended: the jumps are now 1, 66 and 61 for A, B and C, and the sound's own steps in the 50 ms around them reach 259 to 395. Nothing is in Unity and nothing is wired.

![Spectrograms](spectrograms.jpg)

## Sources

All show Creative Commons 0 on their own page. No synthesis: cut, slowed, bent in speed, filtered, overdriven, layered and placed in a real recorded space. I worked from the site's free preview files, which are compressed.

| Freesound | Title | Used in |
|---|---|---|
| [846029](https://freesound.org/s/846029/) | Balloon Pop, 300m Long Steel Tunnel, modusmogulus | the space of everything |
| [235459](https://freesound.org/s/235459/) | Gong_Hits_slow, jcdecha | the bass of all pulses, thaws and siren B |
| [316642](https://freesound.org/s/316642/) | gong.aiff, bevibeldesign | pulses A and B |
| [187767](https://freesound.org/s/187767/) | Cannon Shot, qubodup (from a US government video) | pulses A and B |
| [511256](https://freesound.org/s/511256/) | slow deep breath and sharp intake of breath, Tac_333 | pulse A |
| [145505](https://freesound.org/s/145505/) | Tesla descending, Rmutt | pulse B |
| [737896](https://freesound.org/s/737896/) | Ice - Lake fractures, Vrymaa | all pulses, all thaws |
| [675736](https://freesound.org/s/675736/) | S24-18 Landslide, craigsmith | pulse C |
| [271008](https://freesound.org/s/271008/) | glacierCalving, CCCanary | pulse C, siren C, thaw A |
| [239498](https://freesound.org/s/239498/) | Hand cranked siren, mikewest | siren A |
| [479998](https://freesound.org/s/479998/) | R12-46-Blowing Note on Cow Horn, craigsmith | siren B |
| [507468](https://freesound.org/s/507468/) | Alpenhorn (a blown PVC pipe), Danjocross | siren B |
| [827111](https://freesound.org/s/827111/) | Loud Bellow from Hereford Bull, TheKingOfGeeks360 | siren B |
| [777497](https://freesound.org/s/777497/) | Cruise ship fog horn, Lord_Tarkus | siren B |
| [500009](https://freesound.org/s/500009/) | liner fenders squeaking, phonoflora | siren B, thaw C |
| [527775](https://freesound.org/s/527775/) | pipe howl sound effect, Garuda1982 | siren C |
| [543809](https://freesound.org/s/543809/) | Wind Howl 4 inch Pipe, Takkyi | siren C |
| [594608](https://freesound.org/s/594608/) | breathing, TshepangNcwane_200253 | thaw C |
| [677719](https://freesound.org/s/677719/) | Breaking icicles, AugustSandberg | thaw B |
| [168712](https://freesound.org/s/168712/) | Ice Cracks, karlis.stigis | thaws A and C |
| [850047](https://freesound.org/s/850047/) | Ice melting in gutters, one_moment | all thaws |
| [133754](https://freesound.org/s/133754/) | Ice is melting and crisping at the surface of the lake, felix.blume | thaw B |

Turned down: 702903 (made by generative AI), 455295 and 537673 (computed spaces, not recorded), 621296 (a finished music track, I could not show it is a recording), 816640 and 732443 (throat singing).
