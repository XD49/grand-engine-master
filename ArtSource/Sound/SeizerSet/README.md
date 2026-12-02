# SeizerSet: Seizer clips
44.1 kHz mono 16-bit WAV, baked at -1 dBFS peak, so the game sets the level (Unity AudioSource volume, approved loudness rule: ignition = 0 dB = volume 1.0; volume = 10^(dB/20)). Built from recordings in the licence log (Freesound CC0, Sonniss GDC 2017 Part 3); made by `tools/sound/render_seizer_places.py <decoded source dir> <out dir> seizer_5_death`, then peak-normalised to -1 dBFS.

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| **seizer_death_v2.wav** | Seizer killed. **DECIDED** (director, listening round 5: "Yes, keep the new one") | -2 dB (PROPOSED) | 0.79 | 19 s. It chokes, its engine winds down under a sinking iron groan, its legs buckle, it tips over, then one giant ground impact at 5.8 s (the firebox bursts, the hull rings, debris rains for about 4 s). The hidden breath goes out under it: felt, never heard as an animal, and there is no open roar. Then the Warm Crater crackle from 11 s. Loud on purpose: the kill is the reward. 3D at the Seizer, never voice-capped. The other Seizer clips (steps, seize, firebox, hit) are "right idea" sketches only, not game files yet |

## Seizer MIX candidates (PROPOSED, 12-03; not for the build until the director picks A or B)
For the concept 13 + B body (Systems' Seizer fight v2 §8). Made by `tools/sound/render_seizer_mix.py <decoded source dir> <out dir> --game <dir>`. Where each plays: `reports/explore/Sound - Seizer MIX tail sounds.md`.

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| seizer_tail_tell_A.wav / _B.wav | Tail sweep tell (`seizer_tail_tell_s` = 1.0) | -4 dB | 0.63 | **Exactly 1.0 s**: hydraulics lift the tail (pitch rising), iron joints creak, chain links pull tight (A: 3 ticks at 0 / 0.33 / 0.66 s; B: 2 at 0 / 0.5 s), hidden breath drawn in. The swing starts as it ends. A warning, so never ducked or voice-capped. 3D at the tail |
| seizer_tail_swing_A.wav / _B.wav | Tail sweep (4 m arc behind, 25 damage) | -4 dB | 0.63 | 1.6 s: a huge scrap whoosh, chains whipping round, the tip scraping the ground; A lands hard at 0.5 s, B stops heavier at 0.68 s. Play right after the tell |
| seizer_ramp_break_A.wav / _B.wav | Tail ramp broken (`seizer_ramp_hp` reaches 0) | -2 dB | 0.79 | 4.5 s plus tail. A: one hard metal snap, the plank tears off, the ladder clatters down, 2 Siphons fall. B: two snaps (top bracket, then foot), a heavier plank drop, 3 Siphons fall. The break alone (no engine bed). It's a reward, so it is never voice-capped |
