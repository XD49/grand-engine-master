# RaiderSet: raider clips (our own synth, no licence row needed)
All 44.1 kHz mono 16-bit WAV, baked at -1 dBFS peak, so the game sets the level (Unity AudioSource volume), using the dB figures from the approved loudness rule (ignition = 0 dB = volume 1.0). Volume = 10^(dB/20). Made by `tools/sound/render_raiders.js <out dir> --game ArtSource/Sound/RaiderSet` (seeded, so every render is the same).

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| knocker_charge_tell.wav | Knocker charge tell (C4 locked: `fight_knocker_charge_tell_s` = 0.6) | -4 dB | 0.63 | Exactly 0.6 s: three knocks at 0, 0.2 and 0.4 s, each harder than the last; the charge starts as the clip ends. 3D on the Knocker. **The only warning** (the director turned down the HUD flare), so it is never ducked or dropped by the voice cap. While it plays, dip the gun and all other enemy sounds by 4 dB (10 ms down, 150 ms back up); never dip the tells themselves. Each knock has a hard iron "tak" on top. Fire it on the charge-tell event |

If the size card makes the Knocker bigger, this knock may go lower in pitch later (same timing).
