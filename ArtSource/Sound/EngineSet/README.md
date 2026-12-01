# EngineSet: engine, gun and mining clips (our own synth, no licence row needed)
All 44.1 kHz mono 16-bit WAV. Files are baked near full scale, so the game sets the level (Unity AudioSource volume), using the dB figures from the approved loudness rule (ignition = 0 dB = volume 1.0). Volume = 10^(dB/20).

| File(s) | Event | Level | Volume | Notes |
|---|---|---|---|---|
| eng_ignite_rumble.wav | engine catch | baked at 0 dB | 0.9 as baked, play at 1.0 | one-shot at the catch, then the synth takes over |
| eng_cold_cough.wav | engine goes cold | baked at -6 dB | 1.0 | with the pitch sag and hum fade |
| gun_shot_01..04.wav | Diver's gun, 5 shots/s | -8 dB | 0.40 | pick one at random, pitch plus or minus 3% |
| hit_splat_01..03.wav | bullet hits a Gleaner | -12 dB | 0.25 | max 8 at once, oldest dropped |
| enemy_die_01..02.wav | Gleaner dies | -10 dB | 0.32 | rate-limit to 4 per second |
| mine_pick_01..03.wav | Diver mines ore | -12 dB | 0.25 | keep the Klink pitch rise |
| mine_drill_loop.wav | drill running | -18 dB | 0.25 (baked at half scale) | 2 s seamless loop, 3D, max 4 voices |
These replace the Coder's louder placeholders when the director confirms them in the A/B switch.
