# Sound: engine heat (spec for the Coder)

**Built in the Mechanic Lab, waiting for the director's ears. Do not build it in Unity before that.** The reference is the code in `studio-board/studio.html`: `heatShape`, `heatLayer`, `knockHit` (port them 1:1, like `synthVoice`). If the director saves a version with different heat sliders, those numbers win.

## What you hear
| Heat (`h`, the `engine.Tell` scale) | Sound |
|---|---|
| 0 to 0.2 | Draft 1, unchanged |
| 0.2 to 0.5 | Idle lifts, tone opens, first ticks of hot iron |
| 0.5 to 0.75 | Rougher pulses, more ticking, steam begins to weep |
| 0.75 (red) | Steam spits, loose tin rattles (from 0.7) |
| 0.78 and up | **Warning knock**: a heavy blow inside the iron, 1.1 per second rising to 4.5; the engine flinches with each |
| 0.97 and up | The knock doubles; some pulses miss |
| Ship or vent | One steam blow-off |
| Engine off but hot | Ticking and a weaker hiss that thin out as it cools |

## Sliders (saved in sound versions)
| Key | Default | Meaning |
|---|---|---|
| `heatLvl` | 1 | Whole layer. 0 = Draft 1 exactly. Below 1 it also scales the idle rise and tone |
| `heatIdle` | 0.2 | Idle rise, share of the rev range |
| `heatTone` | 1 | Brighter and rougher |
| `heatTick` | 1 | Hot iron ticking |
| `heatHiss` | 1 | Steam hiss, spits and blow-off |
| `heatKnock` | 1 | Knock, flinch and rattle |
| `heatBuild` | 1 | Lab only: how fast the toy builds heat. Not for Unity |

## Changes to the engine voice (`ss` = smoothstep 0..1; `h` smoothed over 0.5 s; `on = min(1, heatLvl)`)
| Part | Formula |
|---|---|
| Idle rise (sound rpm only, never the gauge) | `x' = x + heatIdle * on * clamp01(h) * (1 - x)` |
| Muffler | low-pass coefficient frequency x `1 + 0.8 * heatTone * on * ss(0.2, 1, h)` |
| Roughness | `+ 0.28 * heatTone * on * ss(0.35, 1.05, h)` |
| Misfire chance | `+ 0.07 * heatTone * on * ss(0.95, 1.2, h)` |

Both voices (big engine and car layer) get these.

## The heat layer
Added to the synth's mono **after** the auto level and tanh stage, and **before** the engine EQ, duck and engine level. It has its own random generator.

| Element | Recipe |
|---|---|
| Steam | White noise, one-pole low-pass 6000 Hz minus a further one-pole at 1800 Hz. Gain `0.22 * heatHiss * heatLvl * ss(0.38, 1, h)` (x0.6 engine off), times a flutter (random 0.45 to 1.35, new every 50 to 250 ms, smoothed at 4 Hz) plus 2.2 x spit. Spits: `1.3 * ss(0.65, 1.1, h)` per second, running only, 50 ms decay |
| Blow-off | Set to `min(1, h * 1.3)`, 320 ms decay, gain `0.45 * heatHiss * heatLvl` on the same noise |
| Ticks | Running `7 * ss(0.28, 1, h)` per second; off and `h > 0.04`, `0.4 + 5 * min(1, h)`. 4 voices: sine at 1900, 2600, 3400 or 4700 Hz (±4%) plus 0.45 x the 2.76 partial, 4 to 18 ms decay, 1.2 ms noise click at 1.4 x. Level `0.17 * heatTick * heatLvl * (0.35..1)`. Off: pitch x `0.8 + 0.2 * min(1, h)` |
| Rattle | Running. Noise band 500 to 3500 Hz x 1.4, level `clamp01((h - 0.7) / 0.4) * 0.18 * heatKnock * heatLvl`, gated 3 times per idle turn (1.0 first half, 0.2 second) |
| Knock | Running, `h >= 0.78`: `1.1 + 3.4 * ss(0.78, 1.15, h)` per second, ±15% jitter, first one 0.3 s after crossing. `h > 0.97`: second hit 90 ms later at 0.6 |
| Knock tone | 0.42 sine falling from 122 to 72 Hz (70 ms) + 0.17 at 410 Hz (90 ms) + 0.11 at 1130 Hz (45 ms) + 3 ms noise at 0.22. Times `0.9 * (0.75 + 0.25 * throttle) * (0.8 + 0.35 * ss(0.78, 1.1, h)) * heatKnock * heatLvl` |
| Flinch | Engine signal x `1 - 0.3 * dip * min(1, heatKnock * heatLvl)`, dip = 1 at each knock, 60 ms decay |
| Room | Ticks + knock + 0.3 steam into two combs (the reverb's 1116 and 1356 lengths, send 0.35, feedback 0.55, damp 0.35), wet x `min(1, verb * 2.5)` |

## Unity notes
- `h = Clamp(engine.Tell, 0, 1.2)`. Tell already uses this scale (0.75 = red, 1 = limit).
- `EngineVoice` already has an idle floor (`0.18 + 0.2 x heat`) and a plain rattle (`rattleLvl`). Keep one of each: keep the floor (do not add a second rise) and **replace** the rattle with the one above.
- Off but hot: the game rests at `Tune.HeatIdle`, so Tell never reaches 0. For the cooling sound use `h = Tell - 0.75 * HeatIdle / RedStart`, or the ticks never stop.
- Blow-off: on ship and on vent.
- `eng_cold_cough` already carries 3 cooling ticks; the synth ticks follow on after it.

## Levels (offline render, Draft 1 values, before EQ and limiter)
| Heat | Layer, RMS | Engine plus layer, RMS | Peak |
|---|---|---|---|
| 0 | silent | -13.9 idle | -5 |
| 0.6 | -34 | -13.4 | -3 |
| 0.85 | -22 | -13.2 idle, -11.3 pulling | 0 |
| 1.0 | -16 to -18 | -12.9 idle, -11.6 pulling | +2 |
| Engine off, 1.0 | -29 | | -7 |

Peaks above -4 dB go into the limiter. With the sliders at maximum the sum clips hard into it, so keep the limiter.

## Lab heat toy (not game rules)
Builds with gas (`0.008 + 0.06 * throttle * x²` per second), over-rev (`0.12` per second on the limiter) and shifts (short 0.035, good 0.065, perfect 0.055, over-rev 0.14). Falls off the gas and when off. Shipping drops it to 40%. The game keeps its own heat rules.

## Checked
Offline render: with heat at 0, or `heatLvl` at 0, the new page gives the same samples as the old one (difference 0, idle, pulling and off).

## LOCKED: director, round 6 (2026-12-03 20:15)
The heat tone is **C (two beating squares) turning into B (bitcrushed square) at 70% heat**, at half range. The director picked "Late (70%)" with the note "I like C". Lab preset: `heatSq` on, `heatSqMode` 4, `heatSqRange` 0.5, `heatSqX` 0.7. To render: `node tools/sound/render_heat.js studio-board/studio.html <out> --round6`, tag X70. The shift cue at -4 dB still clears it (+8.1 to +8.8 dB broadband). Next: the Unity port with this preset.
