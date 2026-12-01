# Sound: engine start, heat pitch, gun and mining (spec for the Coder)

**Proposal only.** Built after the director's yes. From Playtest 1 section C, items 9, 10, 11. Levels follow the approved loudness rule: ignition = 0 dB (the one loud engine moment); engine running about -14; idle about -18; going cold heard at once.

## What I found in the code (so the Coder can check first)
- `DraftOne.On = true` makes `EngineCore` add `EngineVoice` and **not** `EngineHum` (`EngineCore.cs:304`). `EngineHum` is the old voice whose pitch rose with heat (`engine.Tell`). That is the lost "pitch rising with heat": Draft 1's voice follows revs (`x`), not heat. Not a bug, a replacement; the heat link was never ported.
- After the catch, `EngineVoice.Update` sets `x = 0.18, thr = 0.6` and the lab's auto-level pulls the volume down, so ignition has no body and "goes quiet". There is no separate start rumble.
- Gun and mining **already call sounds**: `Fight.cs:440 Sfx.Shot()`, hits `Sfx.Tick()` (`:435`), mining `Sfx.Pick()` (`Engineer.cs:367`) and `Sfx.Klink` (`:319`). So "no sound" is probably a routing or level problem, not missing code. Check first: `Sfx.Init()` runs and its AudioSource exists in the fight scene; `Sfx.Volume` (0.5) times `Play` volume (0.35 for Shot) times the `MasterLimiter` is not near silent; the drills' own mining (not the Diver's pick) has no call at all.

## 1. Engine start rumble (item 9)
Sequence on ignition, all inside `EngineVoice` plus one baked clip:
| Time | What | Level |
|---|---|---|
| Hold ignite | Starter whine rising, low crank rumble (sub 40 Hz plus filtered noise) | -6 dB, rising to -3 |
| Catch (`running && !wasRunning`) | Loud first bang and rumble burst | **0 dB** (the one loud moment) |
| 0 to 4 s after the catch | Decay of the burst down to the running level; the rumble sub layer stays under the engine | 0 dB to -14 dB, smooth |
| Running | Low steady rumble (sub layer) always present under the pulses so it never reads as silence | about -14 dB |
Rule: the engine is never fully silent while running; the sub layer's level follows `thr` a little.
New file: `eng_ignite_rumble.wav` (2.5 s: starter whine, catch burst, rumble tail). Use it as a one-shot at the catch; the synth carries on underneath. Keep `Sfx.Ignite()` for now and drop it if it doubles.

## 2. Idle loop and pitch with heat (item 10)
Heat input: `engine.Tell` (0 to 1.2, already used by `EngineHum`).
| Tell | Idle rpm (normalised x) | Brightness | Extra |
|---|---|---|---|
| 0 (cold) | 0.18 | dull (the current -6 dB treble shelf) | steady, low |
| 0.5 | 0.26 | normal | slightly rougher pulses |
| 0.75 (red starts) | 0.32 | brighter | light rattle starts |
| 1.0 and over | 0.38 | brightest | rattle up to the `EngineHum` figure (0.18 at Tell 1.1) |
Formula: `xIdle = 0.18 + 0.2 * clamp01(Tell)`; revs add on top as today (`x = max(x, xBase + ...)`). Apply the heat term to the floor that `x` decays to (the `x = max(0, x - ...)` line), so the engine settles at the hot idle, not at zero. Smooth it (about 1.5 s) so it does not step.
Level: idle -18 dB at Tell 0, rising to -14 dB at Tell 1; heat never makes it louder than running level.
Going cold (stall or `dying`): within 0.3 s pitch sags to 0 and the sub layer and factory hum fade out; then `eng_cold_cough.wav` plays. Heard at once, as the rule says.
New files: `eng_cold_cough.wav` (0.6 s cough, plus 3 cooling ticks, 2.5 s total). Idle itself needs no file; it is the synth.

## 3. Gun and mining (item 11)
First fix the routing above. If the existing procedural sounds are too weak, use these quick placeholders (all synth, no licence):
| Event | Where | Files | Notes |
|---|---|---|---|
| Gun shot | `Fight.cs:440` | `gun_shot_01..04.wav` (0.12 s) | Clack plus short bang, level -8 dB; random pitch plus or minus 3% |
| Bullet hits a Gleaner | `Fight.cs:435` | `hit_splat_01..03.wav` (0.15 s) | wet metal splat; max 8 at once |
| Gleaner dies | on kill | `enemy_die_01..02.wav` (0.3 s) | slightly longer splat |
| Mining by the Diver | `Engineer.cs:367` | `mine_pick_01..03.wav` (0.2 s) | struck stone plus metal; keep the `Klink` pitch rise |
| Drill running | per drill | `mine_drill_loop.wav` (2 s loop) | steady chug at -18 dB, 3D, max 4 voices, fades with distance |
Gun and splats go to the Combat group, drills to Factory. The mixer is not set up yet, so for now scale by the dB values above in code.

## Files to make (me, after the yes)
`eng_ignite_rumble.wav`, `eng_cold_cough.wav`, `gun_shot_01..04.wav`, `hit_splat_01..03.wav`, `enemy_die_01..02.wav`, `mine_pick_01..03.wav`, `mine_drill_loop.wav`. 44.1 kHz mono 16-bit WAV, in `ArtSource/Sound/EngineSet/`, same drop-in rules as the reward set. 15 files, about 2 MB.

## Asks of the Coder
1. Check why Shot and Pick are silent (see above) before anything else.
2. Add the heat floor to `EngineVoice` (formula in section 2).
3. Add the catch burst and sub layer; add the cold cough.
4. Include these in the A/B switch (task #25) where there is an old version to compare.

## 4. Chained shifts (no pause after a shift, director lock 2026-12-02)
Shifts can now follow each other with no gap. Rules so they never clip or pile up (for the Coder):
| Rule | Setting |
|---|---|
| Voice cap | Shift reward sounds (bang, clang, whine, stinger): max 3 at once, oldest fades in 60 ms, never cut hard |
| Gear clunk | Max 1 at a time, a new shift retriggers it (fade the old one 30 ms); 3 variants, never the same twice in a row |
| Tail trim | Each reward tail is cut to 0.6 s when a new shift lands; the new bang always wins |
| Level stack | Rewards go through one Rewards group with a limiter; stacked sounds are summed then capped at +2 dB, so a fast chain is never louder than the one-shot peak |
| Streak ladder | A semitone per perfect, capped at +7 semitones; the crackle and roar layers are sustained loops that fade in and out, not retriggered per shift |
| Rate limit | Bang at most every 80 ms; closer shifts play only the clunk and the engine pitch step |
| Test | Fire 10 shifts at 150 ms spacing with the LoudLog on: peak must stay under -1 dBFS and the Rewards group under +2 dB vs ignition |
