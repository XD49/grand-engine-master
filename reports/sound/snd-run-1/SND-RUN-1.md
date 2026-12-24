# SND-RUN-1: the run home with the core

Five new clips and one demo in `ArtSource/Sound/snd_run_1/`. The rest is sound we already have.

**Hear first:** `demo_run_home.wav`, 58 s. The first raid, in real time.

| Time | What |
|---|---|
| 0:02 | The core comes free. He runs |
| 0:08, 0:15, 0:24, 0:36 | The core beats on his back. Two seconds later machines answer from the fog, near ones and far ones |
| 0:47 | 150 m. The core tries once more, does not catch, and dies. The legs behind him fade. Nothing answers |
| 0:53 | He stops running |

## Doubts first

1. **Nobody has listened to it.** Meters and pictures only. Nothing is wired or run in Unity.
2. **He may not understand that he is free.** The core goes quiet, but by then the beats are far apart. The last one came at 34 s, the next would come at 48 s, and he is free at about 45 s. So he can be sure only when no beat follows.
3. **This is only for the first raid.** Under the Watcher's raid a carried core does not beat, so nothing here plays. The run there needs its own thought.
4. **Only about four beats fall in the run.** The code makes them slower as he runs, so the run gets calmer towards its end. A chase should get tighter. I would keep the beat at about 7 s until he is free. Systems decides, since each beat also calls machines.
5. **The answers do not say how many machines come.** Two or three answer, also when thirty come. The legs loop tells him the number.
6. **The demo has no directions.** It is mono. In the game he hears which side they are on, and that is half of the message.
7. **In the demo I guessed where the machines are.** Nobody recorded a real run for it.

## What we have and keep

**The beats and `core_take` are made but not in the game yet.** SND-RAID-1 steps 2 and 4 must go in first. Today every carried beat still plays the knock and the siren.

| Moment | Clip | Volume |
|---|---|---|
| Core in his hands | `core_take_01` | 0.9 |
| Each beat on his back | `core_beat_early_01`, `_02` | 0.6 |
| Machines behind him | `swarm_legs_loop`, `swarm_bed_loop` | as today |
| Breaker | its own set | as today |

## What was missing

| Clip | When | What he hears |
|---|---|---|
| `machine_answer_near_01`, `_02` | a called machine within 40 m | its motor catches twice, short, and its legs dig in |
| `machine_answer_far_01`, `_02` | a called machine at 40 to 120 m | the same, dull, with the land giving it back |
| `core_quiet_01` | he is 150 m away | the beat, weaker. It turns twice, fails, runs down. Three ticks of cooling metal |

**Today there is a fault here.** The machine that takes up the hunt plays the core's old siren at more than double speed (`SwarmLife.cs`, `Refilled`). That is one held note of 3.5 s. Held notes belong to the Watcher. And beyond 45 m he hears nothing at all.

**The free moment is not like the Watcher letting go.** `watch_free` is a long ringing note. `core_quiet` has no note, it is a motor that fails.

## Wiring

On `survival/sleeper-1`.

1. **The answer, in `SwarmSleeper.Pulse`,** where a carried beat calls `life.Call(pl.position, S.callM)`. Take up to three of the machines that were called, on different sides of him. The nearest answers first. **`SwarmLife.Call` needs a small change for this:** today it gives back only how many it called, not which.
2. **Wait until the beat is over.** The first answer comes 2.1 s after the beat, the next ones 0.3 to 0.7 s apart. In my first version they came too early and the beat covered them.
3. **Place each one on the line from him to the machine, at most 20 m away.** `Sfx` cuts everything beyond 45 m. Near clip under 40 m, far clip over it. Volume 0.75 up to 20 m, then falling to a third of that at 120 m.
4. **`SwarmLife.Refilled`:** play `machine_answer_near` at `callVol`, pitch 1, instead of the siren. Under 45 m only.
5. **`Escape`:** play `core_quiet` in 2D at 0.8 instead of the slowed siren. Take out the siren. This replaces step 7 of SND-RAID-1.
6. **Let the legs loops fade over 5 s after that,** also if the machines are still near. They have lost him, and he should hear it.
7. **No answer after `Escaped`.** Drop answers that still wait.
8. If he drops the core, the beat goes on at the core. Nobody is called then, so nobody answers.

## Measured

"Voice-like" is the share of the clip with a steady pitch between 80 and 900 Hz.

| Clip | Seconds | Peak | Loudness (RMS) | Voice-like |
|---|---|---|---|---|
| `machine_answer_near_01` | 1.30 | 0.60 | 0.125 | 2% |
| `machine_answer_near_02` | 1.50 | 0.60 | 0.108 | 2% |
| `machine_answer_far_01` | 2.10 | 0.60 | 0.114 | 10% |
| `machine_answer_far_02` | 2.30 | 0.60 | 0.101 | 5% |
| `core_quiet_01` | 4.20 | 0.60 | 0.099 | 8% |
| the siren they replace, sped up | 3.50 | - | - | 100% |

Are the answers heard while he runs? Level between 300 and 1500 Hz in the demo, before the last volume:

| | Level |
|---|---|
| The core's beat | -23 dB |
| Answer at 18 m | -28 |
| Answer at 60 m | -30 |
| Answer at 100 m | -34 |
| Legs behind him | -43 |
| His own steps | -51 |

With a breaker or bites close by, the far ones will be lost. That is all right.

## Sources

All show Creative Commons 0 on their own page. Cut, slowed or sped up, filtered and layered only, no synthesis. The far echo is the clip itself, delayed and duller.

| Freesound | Title | Used for |
|---|---|---|
| [622829](https://freesound.org/s/622829/) | Cold start of old diesel car, Mullumbimby | answers, core quiet |
| [438651](https://freesound.org/s/438651/) | Old Vacuum Cleaner, craigsmith | answers, core quiet |
| [340537](https://freesound.org/s/340537/) | Bucket of scrap metal rattles, mickyman5000 | the legs in the answers |
| [637480](https://freesound.org/s/637480/) | heavy knock, kyles (already in the game) | core quiet |
| [675856](https://freesound.org/s/675856/) | Dropping large piece of ice, craigsmith | the ticks |

The demo also uses `core_take_01` and the beats from SND-RAID-1, the calm air from SND-WIND-HEIGHT-1, and the game's own steps and legs.
