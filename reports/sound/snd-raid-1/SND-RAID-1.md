# SND-RAID-1: the sounds the first sleeper play cannot do without

Ten new clips and one demo, in `ArtSource/Sound/snd_raid_1/`. The code was read on `survival/one-1`, and `RaidClock` on `survival/env-1`.

**Hear first:** `demo_raid_old_new.wav`, 123 s, old then new for each of the four moments.

## Faults and doubts first

1. **Nobody has listened to any of this.** I checked it with meters and pictures only.
2. **Nothing is wired and nothing ran in Unity.** The new clips do nothing until a coder follows the steps below.
3. **The new core beat is made from an old diesel van trying to start and an old vacuum cleaner.** It should sound like a cold engine that tries to turn and gives up. If he hears a car, it has failed.
4. **The beat has a short rising motor whine in it.** It lasts under 2 s and dies away. It holds no note for long, but it is not free of pitch.
5. **The raid leaving is feet only.** The leg loops the game already plays also thin out as the machines walk off. The new clip may turn out to be unnecessary.
6. **There is one version of the ice, the prying, the taking and the leaving.** Each happens about once in a raid.
7. **The drips are the same 46 real drops, set out again by me.** The slow loop is 9 s and the fast loop is 8 s. The first raid thaws in 120 s, so he hears about 15 repeats. The normal setting is 180 s, about 20.

## Faults found in the game today

1. **The core's whine is an air raid siren, 8.4 s long.** The beats come down to 3.5 s apart, so up to three sirens play over each other. From about 5 s it holds one steady note. Held notes belong to the Watcher.
2. **The cue for a new wave can be silent.** It plays where the wave starts, 40 to 55 m out from the sleeper. `Sfx` cuts everything at 45 m. At 42 m from him it has 7% of its loudness.
3. **The ice on the core uses `ice_crack_big`.** The rule from SND-ENV-1 is that a crack means the lake is breaking.
4. **The end of the old raid is the same siren slowed to 19 s.** It sounds close to a Watcher drone.
5. **The thaw and the prying have no sound at all.**

## What is reused, unchanged

| Moment | Sound in the game | Verdict |
|---|---|---|
| Last blast | `core_blast_boom` | keep |
| Wave comes | `wave_cue_legs` | keep the clip, move where it plays (step 5) |
| Wave near and far | `swarm_legs_loop`, `swarm_bed_loop` | keep |
| Breaker | `breaker_windup`, `_step`, `_hit`, `_crash`, `_thrown_land` | keep |
| Fight | `bite`, `swarm_scrabble_wood`, `wall_smash_wood`, `machine_die` | keep |
| Shell hit, core dropped | `core_pulse_knock` | keep |
| Watcher lets him go | `watch_free` | keep |

## What is new

| Clip | When | Made from |
|---|---|---|
| `thaw_drip_slow_loop` | thaw under a quarter done | drops on a metal gutter |
| `thaw_drip_fast_loop` | the rest of the thaw | the same drops, and a dripping icicle |
| `core_beat_early_01`, `_02` | each beat in the first half of the thaw, and while the core is carried or lies on the snow | engine turning twice, motor rising and giving up |
| `core_beat_late_01`, `_02` | each beat in the second half of the thaw | faster and higher, three and four turns |
| `core_ice_off_01` | the ice falls off the core | a big piece of ice dropped, ice cubes sliding |
| `core_pry_01` | the 1.2 s hold on F | creaking steel lamp neck, grinding ice |
| `core_take_01` | the core in his hands | steel bar pulled free, motor running down |
| `raid_leave_01` | the machines walk off | scrap metal and the game's own leg loop |

## Wiring, for the coder who holds the sleeper

All in `SwarmSleeper.cs` unless named. Line numbers are from `survival/one-1`. On `survival/env-1` they move:

| What | `one-1` | `env-1` |
|---|---|---|
| Beat | 266, 267 | 276, 277 |
| Wave cue | 285, in `Cue` | 308, in `CueAt` |
| Taking | 346 | 336 |
| Old escape | 359 | 349 |
| Blast | 405 | 397 |
| Ice off | 422 | 415 |


1. **Thaw.** Two `Sfx.Loop` sources at the core, volume 0.6. Slow under 25% thaw, fast after it, 1 s fade between them. When the fire goes out, fade both to nothing over 2 s. That silence tells him the thaw has stopped.
2. **Beat (lines 266 and 267).** One call replaces the knock and the whine: `core_beat_early` under 50% thaw, `core_beat_late` from 50%. Volume 0.8, pitch 1. Keep the far branch in 2D.
   - **Carried, or dropped on the snow:** the same two lines play there too, and the thaw is full by then. Use `core_beat_early` at volume 0.6, chosen by `Taken || Dropped` before the thaw is looked at. The core is out of the heat and tires, so it goes back to the slow beat. This is my choice, and the demo does not hold it.
   - Under the Watcher raid a carried or dropped core does not beat, so nothing plays.
3. **Ice off (lines 405 and 422).** `core_ice_off`, volume 1, pitch 1, once. Take out both `ice_crack_big` calls.
4. **Prying and taking (line 346).** `core_pry` when the hold begins. `core_take` when the core comes free, volume 0.9, in place of the crack and the knock. `Sfx` cannot stop a one-shot, so a hold let go early still plays to its end, at most 1.3 s.
5. **Wave cue (line 285).** Play it on the line from him to the wave, never more than 20 m from him. `CrashWatchPatrol.cs` line 229 already does exactly this. On `survival/env-1` the cue is `CueAt` and `RaidClock` uses it too, so there one change covers both. `survival/one-1` has only `Cue`.
6. **Leaving.** `raid_leave` once, when the group turns to walk off, placed the same way, at most 15 m from him. If the core was freed, wait until `watch_free` and its silence are over.
7. **Old escape (line 359).** Take out the slowed siren. **Play `core_quiet` from SND-RUN-1, step 5.** (This said "`raid_leave` or nothing" before.)

Leave `core_whine_rise_02` in the project for now. `SwarmLife.cs` line 242 still uses it, sped up, as a machine's short call. That is not one of the four moments, so I did not touch it.

## The demo

Loudness and distance follow the game's own numbers. The core is 4 m away, with a campfire and light wind under it. The final volume is set for the whole file at once, so old and new compare fairly.

| Time | What |
|---|---|
| 0:00 | Thaw, **old**: four beats with the siren over them, no sound from the ice |
| 0:20 | Thaw, **new**: slow drips, fast drips, two early beats, two late beats |
| 0:41 | Free, **old**: cracks and boom, a silent hold, crack and knock |
| 0:53 | Free, **new**: boom and falling ice, prying, core out |
| 1:05 | Wave cue, **old place**, 42 m: close to nothing is heard, and that is the fault |
| 1:17 | Wave cue, **new place**, 20 m: the same clip |
| 1:30 | Leaving, **old**: the slowed siren |
| 1:52 | Leaving, **new**: feet thinning out and going away |

The demo squeezes the thaw from 120 s to 18 s. The beats at the end are 3.5 s apart, as in the game.

## Measured

"Voice-like" is the share of the clip with a steady pitch between 80 and 900 Hz. "Note" is the strongest tone over its surroundings.

| Clip | Seconds | Peak | Loudness (RMS) | Voice-like | Note, dB |
|---|---|---|---|---|---|
| old `core_whine_rise_02` | 8.4 | - | - | 100% | 36 |
| `core_beat_early_01` | 2.10 | 0.71 | 0.197 | 21% | 11 |
| `core_beat_early_02` | 2.25 | 0.71 | 0.187 | 32% | 12 |
| `core_beat_late_01` | 2.10 | 0.71 | 0.230 | 32% | 13 |
| `core_beat_late_02` | 2.15 | 0.71 | 0.238 | 34% | 14 |
| `core_ice_off_01` | 3.00 | 0.71 | 0.153 | 2% | 10 |
| `core_pry_01` | 1.30 | 0.60 | 0.107 | 2% | 10 |
| `core_take_01` | 2.40 | 0.65 | 0.100 | 23% | 13 |
| `raid_leave_01` | 9.60 | 0.60 | 0.049 | 3% | 10 |
| `thaw_drip_slow_loop` | 9.00 | 0.40 | 0.010 | 0% | - |
| `thaw_drip_fast_loop` | 8.00 | 0.50 | 0.024 | 0% | 11 |

Every beat is shorter than the 3.5 s gap, so two beats never overlap. Mono, 44.1 kHz, 16 bit.

## Sources

All show Creative Commons 0 on their own page. No synthesis: cut, slowed, filtered and layered only.

| Freesound | Title | Used in |
|---|---|---|
| [384971](https://freesound.org/s/384971/) | Water dripping on rain gutter, majkanolan | both drips |
| [841894](https://freesound.org/s/841894/) | Winter Melts, maeve.linehan | fast drip |
| [622829](https://freesound.org/s/622829/) | Cold start of old diesel car, Mullumbimby | beats |
| [438651](https://freesound.org/s/438651/) | Old Vacuum Cleaner, craigsmith | beats, take |
| [637480](https://freesound.org/s/637480/) | heavy knock, kyles (already in the game) | beats, take |
| [675856](https://freesound.org/s/675856/) | Dropping large piece of ice, craigsmith | ice off, pry |
| [406254](https://freesound.org/s/406254/) | Ice cubes onto an aluminum roof, Anthousai | ice off |
| [675895](https://freesound.org/s/675895/) | Body falls in hard snow, craigsmith (already in the game) | ice off |
| [262875](https://freesound.org/s/262875/) | Reading lamp neck creaking, jaegrover | pry |
| [729589](https://freesound.org/s/729589/) | sliding metal, Planish | take |
| [340537](https://freesound.org/s/340537/) | Bucket of scrap metal rattles, mickyman5000 | leave |
| [456916](https://freesound.org/s/456916/) | Hail Nepal, wielkimi (already in the game) | leave |
