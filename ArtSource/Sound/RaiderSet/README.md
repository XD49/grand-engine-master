# RaiderSet: raider clips (our own synth, no licence row needed)
All 44.1 kHz mono 16-bit WAV, baked at -1 dBFS peak, so the game sets the level (Unity AudioSource volume), using the dB figures from the approved loudness rule (ignition = 0 dB = volume 1.0). Volume = 10^(dB/20). Made by `tools/sound/render_raiders.js <out dir> --game ArtSource/Sound/RaiderSet` (seeded, so every render is the same).

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| knocker_charge_tell.wav | Knocker charge tell (C4 locked: `fight_knocker_charge_tell_s` = 0.6) | -6 dB | 0.50 | Exactly 0.6 s: three knocks at 0, 0.2 and 0.4 s, each harder than the last; the charge starts as the clip ends. 3D on the Knocker. A warning, so it is never ducked or dropped by the voice cap (same rule as the Glowplug tell). Fire it on the same event as the UI flare |

If the size card makes the Knocker bigger, this knock may go lower in pitch later (same timing).
