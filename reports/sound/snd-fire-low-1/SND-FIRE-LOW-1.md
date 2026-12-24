# SND-FIRE-LOW-1: a dying fire he can hear

Two new loops and one demo in `ArtSource/Sound/snd_fire_low_1/`. The full fire is the loop the game has, `fire_big_loop`, unchanged.

**Hear first:** `demo_fire_low.wav`, 76 s, he stands 3 m from the fire.

| Time | What |
|---|---|
| 0:00 | The fire burns well |
| 0:12 to 0:46 | It dies down. Ten minutes are pressed into 34 s |
| 0:46 to 0:58 | Nearly out: a low flutter, few pops, embers that tick |
| 1:00 to 1:16 | A blizzard night in the crashed hull: first the full fire, from 1:08 the dying one |

## Doubts first

1. **"The last 10 minutes" does not fit wood.** Two logs burn 7 minutes in all (SYS-COAL-2). With a fixed 10 minutes every wood fire sounds dying from the moment he lights it, and then the sound means nothing. **My pick: the last 10 minutes for coal, the last 3 for wood.** Systems should check the 3.
2. **Nobody has listened to it.** Meters and pictures only. Nothing is wired or run in Unity.
3. **Ten minutes is too slow to notice.** He will not hear it change. He will hear it when he comes back in, or wakes, and it sounds different from before.
4. **In a blizzard it is weak.** In the hull the dying fire is 6 dB under the wind between 300 and 1500 Hz. Its deep flutter and its ticks are only 3 dB over it. Between the pops he may think it is out.
5. **The sound is about the fire, the words are about the night.** With 8 minutes left at 05:30 the fire lasts the night and still sounds low. I think that is right: it is low. But the two can disagree.
6. **The game already makes a weak fire quieter.** `LoopSfx` lowers the loop as the heat falls. Both together may make the dying fire too quiet.
7. **The full fire repeats every 4.4 s.** That was so before. I did not change it.

## The two states

| | Burns well | Dying |
|---|---|---|
| Clip | `fire_big_loop`, `fire_small_loop` | `fire_low_loop_01` (17 s), `_02` (19 s) |
| The flame | a steady roar | a low flutter that comes and goes |
| Pops and ticks each second | 3.4 | 1.2 |
| Embers | none | tick in short runs that slow down |
| Loudness | 0 dB | about 12 dB less |

## Wiring

All in `LoopSfx.cs`.

1. **Minutes left:** the same number SYS-COAL-2 counts for the words. Do not count it twice.
2. `x` = minutes left divided by 10 for coal or 3 for wood, held between 0 and 1.
3. Volume of the full loops times `sin(x · 90°)`. A third source, `fire_low_loop`, gets `0.6 · cos(x · 90°)`.
4. **The dying loop does not follow the heat.** Otherwise fault 6 happens.
5. When he lays wood on and it catches, `x` rises again. Let it move over about 4 s, so the fire is heard to come back.
6. `Sfx.Loop` takes only the first of the two versions. That is enough for one fire. Coal and wood use the same sound.
7. When the last flame goes out, the game's own `FireDies` plays, as today.

## Measured

| Clip | Seconds | Peak | Loudness (RMS) | Jump at the loop |
|---|---|---|---|---|
| `fire_low_loop_01` | 17.0 | 0.55 | 0.030 | 0.001 |
| `fire_low_loop_02` | 19.0 | 0.55 | 0.033 | 0.001 |

Level at his ears, 3 m from the fire, before the last volume:

| | 60 to 300 Hz | 300 to 1500 | 1500 to 8000 |
|---|---|---|---|
| Fire burns well | -28 dB | -43 | -46 |
| Dying fire | -39 dB | -53 | -54 |
| Blizzard inside the hull | -42 dB | -47 | -57 |

The hull keeps out 76% of the wind, by SYS-COAL-2. I took the same share off the wind's loudness. That is a guess.

## Sources

All show Creative Commons 0 on their own page. Cut, slowed, filtered and layered only, no synthesis.

| Source | Title | Used for |
|---|---|---|
| our `fire_big_loop` | OpenGameArt, Fireplace Sound Loop | the flutter |
| [508845](https://freesound.org/s/508845/) | Dying Fire, AugustSandberg | pops |
| [800660](https://freesound.org/s/800660/) | Inside fireplace, Sadiquecat | pops, ticks |
| [841845](https://freesound.org/s/841845/) | dying campfire's embers, ben.jablonski | ticks |
