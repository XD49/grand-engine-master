# M1Set: game files for the director's picks (2026-12-06) — PROPOSED CUTS, not yet heard
Cut by `tools/sound/cut_m1_picks.py` (Blender's Python, no installs) from the listening-page demos (lossy mp3, a little room reverb). Mono 44.1 kHz 16-bit WAV, baked at -1 dBFS peak; volume = 10^(dB/20). Clean masters come from `render_m1_picks.py` on a PC with the decoded source recordings and scipy; names stay the same.
| File | Event | Level | Volume |
|---|---|---|---|
| gun_b_shot_01..03 | one shot; rotate, never the same twice in a row | -8 dB | 0.40 |
| gun_b_shot_low_01..03 | shots 26-30 of the 30-round magazine (a thin click on top) | -8 dB | 0.40 |
| gun_b_empty | empty magazine click | -12 dB | 0.25 |
| kindler_death_b | Kindler dies (3.3 s) | -8 dB | 0.40 |
| build_a_place_small / mid / big | place a part by its size | -14 dB | 0.20 |
| build_a_deny | refused placement | -14 dB | 0.20 |
| build_a_remove | remove a part | -14 dB | 0.20 |
Gun and death: Fight group, 3D at the source (death: spatialBlend 1). Build: UI/Factory group, 2D.
