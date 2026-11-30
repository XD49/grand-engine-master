# Engine draft 1 (sound and feel)

Locked by the director on 2026-11-30 as the first draft of the engine: how it sounds, revs, shifts, rewards and times the green zone. Updated the same night to the director's own save "1st DRAFT" plus the lab v34 shift sounds; this replaces the earlier "Final 1st Draft" save (deleted by the director).

- **Where to hear it:** Mechanic Lab, Sound & motion page, version **"1st DRAFT"** (db `lab/sound`, version id `vmx3izo30`, saved 2026-11-30 17:12 UTC): https://claude.ai/artifact/GDL6NJhDVsoGnW9KGWCXv5
- **Code that plays it:** `studio-board/studio.html` at git tag `engine-draft-1-final` (lab v34, commit ab58fe0), with the recorded sounds in `studio-board/sfx/`. The synth is `synthVoice` + `synthBlock`; shift sounds are `cue()`. The older tag `engine-draft-1` (lab v21) is the synth before the volume and shift-sound work.

## The idea in one line

A building-sized engine (30 m) that **opens on explosions** and **becomes a car engine by about 45% of the rev range**, all in one shared room.

## Engine

| Setting | Value | Meaning |
|---|---|---|
| Engine (preset) | i6 ("6 in a row") | six even bangs, silky |
| Size | 30 m | building-sized: slow, long pipe, iron noise, needs the starter |
| Big engine revs (fast) | 0.7 | most of the way to car-like rpm, so it can rev high |
| Start | starter (hold) | too heavy to hand-crank at this size |
| Shift style | C | left hand Q/E |
| Gears | 8 | |

## Rev and shift feel

| Setting | Value |
|---|---|
| Rev curve | natural |
| Punch | 0.5 |
| Top end | 0.5 |
| Weight | 0.8 |
| Rev speed | 0.5 |
| Gear slow-down | 0.15 |
| Gear drop (rpm after a shift) | 0.62 |

## Sound

| Setting | Value | Meaning |
|---|---|---|
| Pipe length | 2.2 | |
| Muffler cut-off | 750 Hz | dark |
| Roughness | 0.1 | |
| Misfire | 0 | |
| Big bangs: crack (highs) | 0.6 | |
| Explosion loudness | 0.1 | very low; the car carries the sound |
| Car engine layer | 1 | full |
| Rev crossfade | 0.9 | strong |
| Car fully takes over by | 0.45 | of the rev range |
| Muffler chamber ring | 0.25 | |
| Straight pipe | 0.15 | |
| Block crack | 0.5 | |
| Reverb amount | 0.3 | |
| Reverb space | 0.75 | large hall |

## Mix

| Setting | Value |
|---|---|
| Auto level | 1 (on) |
| Engine level | 0.85 |
| EQ bass | −2 dB |
| EQ treble | −6 dB (dark) |
| Engine duck under results | 0.2 (light) |
| Result sounds level | 1.6 |
| Limiter | −4 dB, ratio 20 |

## Shift sounds (kit "Recorded shifts", lab v34)

| Moment | Sound |
|---|---|
| Timing ticks | mechanical relay ticks |
| Every shift | one of 3 recorded gear shifts; pitch climbs a semitone per combo step (max an octave) |
| Good shift | bang + Game Bonus Bell (`sfx/bell.wav`) |
| Perfect shift | bang + Powerful Reward 1 or 2 (`sfx/bonus-2.wav`, `bonus-3.wav`), played +4 dB; climbs a semitone per perfect in a row (first at normal pitch, max an octave) |
| Miss (short or over-rev) | Confirmation Fail (`sfx/fail.wav`) |

Combo: good and perfect add to it; a miss, a stall or shipping resets it. Perfect streak: any shift that is not perfect resets it, and so do a stall and shipping.

## Start

Starter (hold) is saved in this draft. The director likes the hand-crank start (see reports/Design - hand crank.md) but could not press it in the lab page; that is noted, not fixed. Crank values saved: speed to catch 0.6, push per tap 0.21.

## Green zone timing (engine strike window)

| Setting | Value |
|---|---|
| Green zone earliest spot | 0.77 |
| Green zone latest spot | 0.93 |
| Green zone width (half) | 0.045 |
| Perfect share of window | 0.23 |
| Rev time (s to full) | 1.05 |
| Hold F to ignite/ship | 0.45 s |
| Cold after | 120 s |
| Cold power | 0.5 |

The game build still uses its own timing (0.66–0.86). Moving these numbers into the Unity build is a separate step and has not been approved.

## Pillar check

This is feel work on the engine you drive by hand. It serves "hand first, automation later" and "master of the engine".
