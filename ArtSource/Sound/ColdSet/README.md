# ColdSet: lamp, cold and freeze sounds for M1 (our own synth, no licence row needed) — PROPOSED, not heard by anyone
Made by `tools/sound/render_cold.py <out dir>` (numpy only, seeded). Mono 44.1 kHz 16-bit WAV, baked at -1 dBFS peak: the game sets the level, volume = 10^(dB/20). Noise and impact only, no musical note (director 12-06, hits answer): a spectrum check found no narrow line more than 9 dB above its surroundings in any file (a tone is 30+). Checked by meters and spectrum only; it needs one listen in the Gym. mp3 previews for the board are in `preview/` (levels are file x volume, +9 dB makeup; the bed preview +27 dB).

| File | Plays when | Length | Level | Volume | Notes |
|---|---|---|---|---|---|
| lamp_off.wav | the Master turns the lamp off (L, `dark_key`) | 0.20 s | -18 dB | 0.12 | toggle snap + latch, a tiny cage tink. 2D, close, on the Master; Factory group |
| lamp_on.wav | lamp on (L, or sprint/shoot/bash/craft/going down relights him) | 0.26 s | -18 dB | 0.12 | latch, snap, a soft warm puff. Same group. A relight by an action: play it, rate-limit 1 per 400 ms |
| cold_fire_out.wav | the COLD timer reaches 0, tutorial C1 "The fire is out" | 1.1 s | -10 dB | 0.32 | the flame gutters, a draught as it collapses, the iron ticks as it contracts. **Play together with the existing `eng_cold_cough` (EngineSet, kept, not replaced, volume 1.0)**: the cough is the engine, this is the fire. 3D at the Engine. Then the engine hum stays gone (snd-rule-audio: you hear at once when it goes cold) |
| freeze_a_01..03.wav | a building freezes as the frost edge passes it | 0.30 s | -16 dB | 0.16 | **Take A, thin ice crack** (bright, centre 5.7 kHz) |
| freeze_b_01..03.wav | same | 0.35 s | -16 dB | 0.16 | **Take B, dull frost crunch** (low, centre 1.6 kHz). Pick one take with the board card; the other is dropped |
| thaw_01..03.wav | a frozen building thaws (the ring rolls back over it) | 0.50 s | -18 dB | 0.12 | soft drips and a wet creak |
| full_freeze.wav | the ring reaches zero (C4 "Everything froze"), the integrity-0 dark path | 3.6 s | -4 dB | 0.63 | one heavy event: a low fall, ice sheet cracking across and slowing, a long hiss of breath turning to frost. 3D at the Engine, spatialBlend 0.5 so the whole base hears it; never culled |
| jump_start_catch.wav | the engine catches after the crank from zero (the last crank pull lands) | 1.8 s | -2 dB | 0.79 | 5 cylinders catching quicker each time, then a heavy swell, frost shedding off. **Play at the catch together with `eng_ignite_rumble` (volume 0.5) as it starts to roll in at +0.55 s**, then the live engine synth takes over. In place of `crank_catch_04` |
| cold_air_bed_loop.wav | the Master stands outside the warm ring while COLD | 8 s seamless | -30 dB | 0.03 | wind with slow gusts, built periodic: no click at the seam. Ambience group, 2D, loop. Fade in 2 s on stepping out, fade out 1 s on stepping in ; always -30 dB. Stops at once when the cold ends |

## Play rules
- **Freeze, 10 in a row:** rotate the 3 variants (never the same twice), volume x 0.85-1.0 at random, pitch plus or minus 4%; at most one per 120 ms and 3 at once; the nearest 6 only; 3D, full volume to 20 m. The `preview/snd-cold_freeze_*_x10.mp3` clips are that test (10 freezes 0.35 s apart).
- **COLD sequence:** `cold_fire_out` + `eng_cold_cough` at 0 s; buildings freeze as the edge passes (stage 0 ring falls R/300 s, so rare and slow); at the ring's zero `full_freeze`; a restart uses `crank_tap_*` (CrankSet) and `jump_start_catch`.
- No UI sound goes with any of these. Player text (HUD) stays on the HUD.

## Locks followed (reports/Studio - Locked.md)
- snd-rule-audio (12-01, approved): the engine is loud only at ignition (0 dB), otherwise behind everything and never gone, so the cold is heard at once; `cold_fire_out` is at -10 dB, the bed at -30.
- snd-bells (12-01): engine and steel sounds only; our own synth here, no stock recordings, so no licence row.
- Loudness ladder: ignition 0, gun and enemies -8, factory -18 (lamp), UI -14.
- of-sys-jump-start A (12-02): a hand crank, many taps, realistic; the catch sound follows the CrankSet.
- systems-cold-shrink and systems-warm-ring-v01 (12-06): the ring falls R_full/300 s when COLD; past the edge buildings freeze, keep their items; zero = full freeze with only a 4 m ember zone; jump start = 8 coal + crank + ship. COLD = ring turns ice colours (HUD), the factory at 50%, 4 hp/s outside.
- Tutorial COLD step v01: C1 fire is out, C3 the frost stopped it, C4 everything froze: the sounds cue those moments; no words in sound.
- snd-m1-picks / hits answer (12-06): no clear pitch, "a sound effect, not an instrument".
- gm-environment (12-01, A cold world): cold, brutal, never cartoony; world/engine words only, no casino wording.
- Draft 1 untouched; no changes to existing sounds.
