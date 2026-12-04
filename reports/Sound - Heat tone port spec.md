# Sound: heat tone port spec for Unity (2026-12-04)
**For:** home's Coder, via the Office Lead.
**What it is:** the LOCKED engine heat sound (director, round 6, 12-03: "Late (70%)", "I like C").
**Today's build:** `EngineVoice.cs` (coder1/sim-split 1a6a920) has the heat idle floor and the heat carry-over after a ship, but **none of the heat tone**.

## What the director locked
A tone that rises with heat and sits on top of the engine:
- **C:** two square waves, slightly detuned so they beat against each other, softly distorted.
- **B:** a bit-crushed square (sample-and-hold, 3-step quantised).
- **C turns into B around 70% heat**, over ±0.12. The pitch rises over **half** the range.

Lab preset, the only numbers that change from the Lab defaults: `heatSq` 1, `heatSqMode` 4, `heatSqRange` 0.5, `heatSqX` 0.7.

**Reference code to port 1:1:** `studio-board/studio.html`, in the heat layer function (around lines 883-898: the `sq*` constants and the `sqM===4` branch). The rest of the heat layer (steam, ticks, rattle, knock, flinch) is already specced in `reports/Sound - Engine heat v0.md`. Port it in the same pass, at the Lab's default sliders.

## Per block (h = `Clamp(engine.Tell, 0, 1.2)`, smoothed over 0.5 s; `ss(a,b,x)` = smoothstep)
```
lvl   = heatLvl (1)
sqL   = 0.11 * heatSq(1) * lvl
hq    = min(1.15, h)
cq    = 0.3*hq + 0.7*hq^3                           // slow at first, steepest near the red
sqR   = heatSqRange (0.5)
sqF   = 55 * 2^(4.3 * ((1 - sqR)/2 + sqR*cq))       // Hz; with range 0.5: about 116 Hz at h=0, about 514 Hz at h=1
sqA   = sqL * (0.15 + 0.85*min(1,hq)) * (h > 0.02 ? 1 : 0) * (running ? 1 : 0.6)
sqLp  = 1 - exp(-2*pi * min(sr/3, 700 + 5300*min(1,hq)) / sr)     // one-pole low-pass coefficient
sqXB  = ss(heatSqX - 0.12, heatSqX + 0.12, h)        // heatSqX = 0.7: 0 below 0.58, 1 above 0.82
gC    = cos(sqXB * pi/2);  gB = sin(sqXB * pi/2)     // equal-power crossfade, C into B
beat  = 1 + 13 * ss(0.5, 1.05, h)                   // Hz between the two C squares
hold  = max(1, round(sr / (5200 - 3800*min(1,hq)))) // sample-and-hold length for B (coarser as it heats)
dr    = 2.5 + 4*min(1,hq)                           // drive
```

## Per sample (state persists between blocks: q1, q2, qlc, ql, qc, qh)
```
q1 = (q1 + sqF/sr) % 1;           s1 = q1 < 0.5 ? 1 : -1
q2 = (q2 + (sqF + beat)/sr) % 1;  s2 = q2 < 0.5 ? 1 : -1
qlc += sqLp * (0.6*s1 + 0.6*s2 - qlc)      // C path: two beating squares, low-passed
ql  += sqLp * (s1 - ql)                    // B path: one square, low-passed
if (++qc >= hold) { qc = 0; qh = round(ql*3)/3 }   // B: sample-and-hold, 3 steps
sq = sqA * (gC*tanh(qlc*dr) + gB*tanh(qh*dr)) / tanh(dr)
```
Both paths always run, so the crossfade never clicks.

## Where it goes in the mix
- `sq` is added to the engine's mono output in the same sum as the other heat elements (steam, ticks, rattle, knock): **after** the auto level and tanh stage, **before** the engine EQ, duck and engine level (Lab line ~929: `out = (o*flinch + clat + roar)*pg + steam + tick + rat + knock + whine + sq + wet*room`).
- Use one mono value and feed it to both voices' sum once, not per voice.

## Levels and checks (from the Lab renders, X70 tag)
- At h = 0 it is silent (and below h = 0.02). At h = 1, `sqA` = 0.11 (running) before the engine EQ and level.
- **The shift cue at -4 dB still clears it** by +8.1 to +8.8 dB (broadband). Keep `snd_shift_cue_db` = -4 (locked).
- Engine off but hot: run it at 0.6 × level and use the cooling `h` from the heat v0 spec (`Tell - 0.75 * HeatIdle / RedStart`), or it never goes silent.
- Reference renders: `node tools/sound/render_heat.js studio-board/studio.html <out> --round6`. The X70 files are what the director heard. A Unity capture at h = 0.3, 0.6, 0.75, 0.9 and 1.0 should match these by ear and within about 1 dB RMS.

## Don't
- Don't add a second idle rise: `EngineVoice` already has the floor (`0.18 + 0.2 × heat`).
- Don't drive the gauge from the sound rpm.
- Don't change the locked numbers above. If they need retuning, Sound renders new takes for the director.
