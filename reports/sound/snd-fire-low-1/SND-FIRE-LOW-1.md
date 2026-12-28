# SND-FIRE-LOW-1: a dying fire he can hear

**Version 2, after the Checker's notes:** only the wiring changed. The dying sound now ends with the last flame, and one rule covers wood, coal and both.

Two new loops and one demo in `ArtSource/Sound/snd_fire_low_1/`. The full fire is the loop the game has, `fire_big_loop`, unchanged.

**Hear first:** `demo_fire_low.wav`, 76 s, he stands 3 m from the fire.

| Time | What |
|---|---|
| 0:00 | The fire burns well |
| 0:12 to 0:46 | It dies down. Ten minutes are pressed into 34 s |
| 0:46 to 0:58 | Nearly out: a low flutter, few pops, embers that tick |
| 1:00 to 1:16 | A blizzard night in the crashed hull: first the full fire, from 1:08 the dying one |

## Doubts first

1. **"The last 10 minutes" does not fit wood.** Two logs burn 7 minutes in all (SYS-COAL-2). With a fixed 10 minutes every wood fire sounds dying from the moment he lights it, and then the sound means nothing. **My pick: the last 30% of what he laid on, but never more than 10 minutes.** That is 2 minutes for two logs in still air and 10 for a crate of coal. The 30% is my guess. Version 1 said 3 minutes for wood. In the open night wind that was the whole fire.
2. **Nobody has listened to it.** Meters and pictures only. Nothing is wired or run in Unity.
3. **Ten minutes is too slow to notice.** He will not hear it change. He will hear it when he comes back in, or wakes, and it sounds different from before.
4. **In a blizzard it is weak.** In the hull the dying fire is 6 dB under the wind between 300 and 1500 Hz. Its deep flutter and its ticks are only 3 dB over it. Between the pops he may think it is out.
5. **The sound is about the fire, the words are about the night.** With 8 minutes left at 05:30 the fire lasts the night and still sounds low. I think that is right: it is low. But the two can disagree.
6. **The game already makes a weak fire quieter.** `LoopSfx` lowers the loop as the heat falls. Both together may make the dying fire too quiet.
7. **The full fire repeats every 4.4 s.** That was so before. I did not change it.
8. **A fire of thin sticks sounds healthy for most of its short life.** The rule goes by share, not by minutes. The words on the fire must tell him it will not last.
9. **It cannot be tested with logs yet.** In the code a log burns about 50 minutes, not the approved 7 (SYS-COAL-2, section 5a).

## The two states

| | Burns well | Dying |
|---|---|---|
| Clip | `fire_big_loop`, `fire_small_loop` | `fire_low_loop_01` (17 s), `_02` (19 s) |
| The flame | a steady roar | a low flutter that comes and goes |
| Pops and ticks each second | 3.4 | 1.2 |
| Embers | none | tick in short runs that slow down |
| Loudness | 0 dB | about 12 dB less |

## Wiring

All in `LoopSfx.cs`. One rule for wood, coal and both together:

1. **`left`** = minutes until the last flame, from the count in SYS-COAL-2 section 5a. Two things are missing there for this: it stops counting at 07:00, and it runs only while the words are on screen. The sound needs it to run to the last flame, about every 5 s, for the fire he hears.
2. **`full`** = the value of `left` right after he last laid something on.
3. **`low`** = 30% of `full`, but never more than 10 minutes.
4. `x` = `left / low`, held between 0 and 1.
5. The full loops: their volume of today times `sin(x · 90°)`. A third source, `fire_low_loop`: `0.6 · cos(x · 90°)`.
6. **Only while a flame burns.** `fire_low_loop` is 0 when `LoopFeedback`'s fire state is not 2. When the last flame goes, fade it out over 2 s.
7. **Then it is silent.** At the last flame the game plays `FireEmbers`, as today. The glow makes no sound. When the glow is gone too, `FireDies` plays, as today. So silence means: no flame.
8. The dying loop does not follow the heat while it plays. Otherwise fault 6 happens.
9. When he lays wood on, `x` goes back up. Let it move over about 4 s, so he hears the fire come back.
10. One version is enough for one fire. `Sfx.Loop` takes only the first.

What the rule gives:

| Fuel | Where | Burns | Sounds dying for the last |
|---|---|---|---|
| 2 logs | still air | 7 min | 2.1 min |
| 2 logs | the hull | about 6 | 1.8 |
| 2 logs | open night wind | 3 | 0.9 |
| 1 crate of coal | the hull | 89 | 10 |
| 1 crate of coal | open night wind | 40 | 10 |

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
