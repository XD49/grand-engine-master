# SND-THAW-STEPS-1: the ice comes off in four steps

Three new clips and one demo in `ArtSource/Sound/snd_thaw_steps_1/`. The fourth step is `core_ice_off_01` from SND-RAID-1, unchanged.

**Hear first:** `demo_thaw_steps.wav`, 58 s.

| Time | What |
|---|---|
| 0:01, 0:05, 0:10 | The three new steps, each alone |
| 0:16 | The last step: all the ice off, with the blast |
| 0:22 to 0:58 | The same four in a short thaw, with fire, drips and the core's beats. They come at 0:30, 0:38, 0:45 and 0:52 |

## Doubts first

1. **Nobody has listened to it.** Meters and pictures only. Nothing is wired or run in Unity.
2. **A sound cannot hide the jump alone.** If he looks at the ice, he still sees it change in one frame. A puff of steam at the same moment would hide it. Art or the coder must make that, I cannot.
3. **The steps get lost if a core beat falls on them.** In the demo they are kept apart by hand. Late in the thaw the beats come every 3.5 s, so in the game they will sometimes meet.
4. **Steam over a wood fire is louder here than in nature.** Real ice melts nearly without a sound.
5. **One version of each.** He hears each once in a raid. Three sleepers sound the same.

## The clips

Each is steam that bursts out, a slab that slides faster and faster, and its fall in the snow. Every step is longer and heavier than the one before. In the files step 3 is a little quieter than step 2 (0.119 against 0.127), so the volumes below put that right.

| Clip | At thaw | What falls | Lands after |
|---|---|---|---|
| `ice_step_a_01` | 25% | a thin plate | 0.52 s |
| `ice_step_b_01` | 50% | a slab | 0.72 s |
| `ice_step_c_01` | 75% | a heavy slab, then a second piece | 0.88 s, 1.30 s |
| `core_ice_off_01` | 100% | everything, with the blast | at once |

## It is not a crack

A crack is one very short spike in silence. I measured how far the loudest moments stand over the middle level of the clip:

| Clip | Loudest over middle |
|---|---|
| `ice_step_a`, `b`, `c` | 7, 8 and 6 times |
| `core_ice_off_01` | 5 times |
| `ice_crack_big_01`, `_02`, the lake | 142 and 144 times |

The Checker measured it another way and got 11 to 15 times for step 3, and 42 to 187 for the lake. The answer is the same.

## Wiring

In `SwarmSleeper.cs`, where Art's four models are swapped (ART-SLEEPER-ICE-1, step 2).

1. **Play the sound first, then swap the model 0.12 s later.** The steam needs that long to be near its loudest.
2. `Sfx.Play("ice_step_a", core, 0.8)` at 25%, `b` at 50% with 0.85, `c` at 75% with 1.0.
3. At 100% `core_ice_off`, once. **Take out `ice_crack_big` in both places:** in `Blast` (line 397) and in `IceOff` (line 415), on `survival/sleeper-1`. If one stays, he hears the lake. He may take the core only then, so this sound also means "now".
4. Each step only once, also if the thaw jumps over one.
5. **If a beat is due within 1 s of a step, let the beat wait 1 s.** Only if it is easy.
6. If the steam puff is made, start it with the sound.

## Measured

| Clip | Seconds | Peak | Loudness (RMS) | Half loud after | Below 200 Hz |
|---|---|---|---|---|---|
| `ice_step_a_01` | 2.40 | 0.66 | 0.117 | 43 ms | 43% |
| `ice_step_b_01` | 2.90 | 0.66 | 0.127 | 30 ms | 52% |
| `ice_step_c_01` | 3.60 | 0.66 | 0.119 | 52 ms | 49% |

Mono, 44.1 kHz, 16 bit.

## Sources

All show Creative Commons 0 on their own page. Cut, slowed, filtered and layered only, no synthesis.

| Freesound | Title | Used for |
|---|---|---|
| [571622](https://freesound.org/s/571622/) | Water on hot rocks, TRP | steam |
| [439231](https://freesound.org/s/439231/) | Wet towel on a hot plate, Sonicquinn | steam at the start |
| [675734](https://freesound.org/s/675734/) | Ice avalanche sliding, craigsmith | the slide, the thrown snow |
| [675895](https://freesound.org/s/675895/) | Body falls in hard snow, craigsmith | the landing |
| [384971](https://freesound.org/s/384971/) | Water dripping on rain gutter, majkanolan | drops afterwards |

The landing also uses our own `log_drop_snow_01`.
