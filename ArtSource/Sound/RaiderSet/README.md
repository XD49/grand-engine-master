# RaiderSet: raider clips (v1: our own synth, no licence row needed; v2: built from logged recordings, see `reports/Sound - license log.md`)
All 44.1 kHz mono 16-bit WAV, baked at -1 dBFS peak, so the game sets the level (Unity AudioSource volume), using the dB figures from the approved loudness rule (ignition = 0 dB = volume 1.0). Volume = 10^(dB/20). Made by `tools/sound/render_raiders.js <out dir> --game ArtSource/Sound/RaiderSet` (seeded, so every render is the same).

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| knocker_charge_tell.wav | Knocker charge tell (C4 locked: `fight_knocker_charge_tell_s` = 0.6), **size B, the 5 m Knocker** | -4 dB | 0.63 | Body 8 semitones lower than the 1.9 m version, tak +2 dB. Exactly 0.6 s: three knocks at 0, 0.2 and 0.4 s, each harder than the last; the charge starts as the clip ends. 3D on the Knocker. **The only warning** (the director turned down the HUD flare), so it is never ducked or dropped by the voice cap. While it plays, dip the gun and all other enemy sounds by 4 dB (10 ms down, 150 ms back up); never dip the tells themselves. Each knock has a hard iron "tak" on top. Fire it on the charge-tell event |
| glowplug_tell.wav | Glowplug pounce tell (`hunter_pounce_tell_s` = 0.5) | -6 dB | 0.50 | 0.53 s: a rising whine and a sizzle that climbs in 3 steps (at 0, 0.167 and 0.333 s, with a small tick each, in sync with Art's 3-ring heat collar), then **the click at 0.500 s = the dodge cue**, then a 30 ms tail. Start it on the tell event. Never ducked. Made by `tools/sound/render_glowplug.js <out> --game ArtSource/Sound/RaiderSet` |
| glowplug_tell_b.wav | The second Glowplug's tell when two pounce 0.35 s apart (live knob) | -6 dB | 0.50 | The same tell **3 semitones higher**, baked (do not pitch the AudioSource: that would shorten it). Both tells always play in full; the second never cuts the first |
| **knocker_charge_tell_v2.wav** | Knocker charge tell, **raider redo (DECIDED: director, listening round 2, "New is right, keep it")**; replaces knocker_charge_tell.wav | -4 dB | 0.63 | Real recordings (iron plate, pipe hit, robot step, parry tak; hidden horse-breath layer at -14, hydraulics at -20), 5 m size. Exactly 0.6 s: knocks at 0, 0.2, 0.4 s. Mask test +9.0 dB with the dip. Made by `tools/sound/render_raiders_v2.py`; sources in the licence log (Freesound CC0, Sonniss GDC 2017) |
| **glowplug_tell_v2.wav** | Glowplug pounce tell, raider redo (DECIDED, same answer); replaces glowplug_tell.wav | -6 dB | 0.50 | Real recordings (blowtorch, welding sparks, parry click; hidden beast-breath inhale). 0.53 s: sizzle steps at 0, 0.167, 0.333 s, click at 0.500 s. Soft-limited core. Mask test +10.6 dB with the dip. A v2 of glowplug_tell_b (3 st higher) is not made yet |
| knocker_charge_tell_1p9m.wav | The old 1.9 m Knocker's tell, kept for A/B | -4 dB | 0.63 | Same timing; not for the size B build |
| knocker_step_01..03.wav | 5 m Knocker footfall (walking and the charge) | -6 dB | 0.50 | 0.9 s each: a deep knock, an iron tak, then grit and scrap settling. Pick one at random, pitch plus or minus 3%. 3D, heard out to 60 m: custom rolloff with a low-pass that closes with distance (far = only the low thump). Walking about 1 step per 0.9 s; in the charge the steps speed up to about 0.15 s apart (cut each step's tail when the next one starts). Not a warning, so it can be ducked and voice-capped (max 2 Knockers) |

## 3D rule for attack tells (Coder 1; applies to all three files)
The HUD marker says where, never "now", so the tell sound must say both (UI study, office/ui 215d93c).
- AudioSource on the attacker: `spatialBlend` 1, `spread` 0, `dopplerLevel` 0, `priority` 0. Never culled by the voice cap, the camera view or occlusion.
- The AudioListener sits on the Driver, turned with the camera's yaw (not on the camera), so left and right match the screen.
- Custom rolloff: full volume out to 15 m, then down to -12 dB at 40 m.
- An attacker behind the Driver keeps full level, with a low-pass of about 6 kHz, so "behind" is heard as behind.
- While a tell plays: the gun and other enemy sounds dip 4 dB (10 ms down, 150 ms back up).

Size B (Knocker ~5 m) is in: the knock is 8 semitones lower with the same timing (08 §5.8). Mask test (busy raid: gun 10/s, swarm of 8, Blow-by roar): the 5 m tell at -4 dB with the 4 dB dip clears the bed by +7.1 dB (the 1.9 m version: +6.2).
