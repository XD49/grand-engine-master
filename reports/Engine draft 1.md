# Engine draft 1 (sound and feel)

Locked by the director on 2026-11-30 as the first draft of the engine: how it sounds, revs, shifts and times the green zone.

- **Where to hear it:** Mechanic Lab, Sound & motion page, version **"Final 1st Draft"** (db `lab/sound`, version id `vmx3gvypx`): https://claude.ai/artifact/GDL6NJhDVsoGnW9KGWCXv5
- **Code that plays it:** `studio-board/studio.html` at git tag `engine-draft-1` (lab v21, commit 63dc5a8). The synth is `synthVoice` + `synthBlock`.

## The idea in one line

A building-sized engine (30 m) that **opens on explosions** and **becomes a car engine by about 45% of the rev range**, all in one shared room.

## Engine

| Setting | Value | Meaning |
|---|---|---|
| Engine (preset) | thumper | 1 cylinder, one bang every two turns |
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
| Explosion loudness | 0.25 | low; the car carries most of the sound |
| Car engine layer | 1 | full |
| Rev crossfade | 0.9 | strong |
| Car fully takes over by | 0.45 | of the rev range |
| Muffler chamber ring | 0.25 | |
| Straight pipe | 0.15 | |
| Block crack | 0.5 | |
| Reverb amount | 0.3 | |
| Reverb space | 0.75 | large hall |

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
