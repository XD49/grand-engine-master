# RaiderSet: raider clips (v1: our own synth, no licence row needed; v2: built from logged recordings, see `reports/Sound - license log.md`)
All 44.1 kHz mono 16-bit WAV, baked at -1 dBFS peak, so the game sets the level (Unity AudioSource volume), using the dB figures from the approved loudness rule (ignition = 0 dB = volume 1.0). Volume = 10^(dB/20). Made by `tools/sound/render_raiders.js <out dir> --game ArtSource/Sound/RaiderSet` (seeded, so every render is the same).

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| knocker_charge_tell.wav | Knocker charge tell (C4 locked: `fight_knocker_charge_tell_s` = 0.6), **size B, the 5 m Knocker** | -4 dB | 0.63 | Body 8 semitones lower than the 1.9 m version, tak +2 dB. Exactly 0.6 s: three knocks at 0, 0.2 and 0.4 s, each harder than the last; the charge starts as the clip ends. 3D on the Knocker. **The only warning** (the director turned down the HUD flare), so it is never ducked or dropped by the voice cap. While it plays, dip the gun and all other enemy sounds by 4 dB (10 ms down, 150 ms back up); never dip the tells themselves. Each knock has a hard iron "tak" on top. Fire it on the charge-tell event |
| glowplug_tell.wav | Glowplug pounce tell (`hunter_pounce_tell_s` = 0.5) | -6 dB | 0.50 | 0.53 s: a rising whine and a sizzle that climbs in 3 steps (at 0, 0.167 and 0.333 s, with a small tick each, in sync with Art's 3-ring heat collar), then **the click at 0.500 s = the dodge cue**, then a 30 ms tail. Start it on the tell event. Never ducked. Made by `tools/sound/render_glowplug.js <out> --game ArtSource/Sound/RaiderSet` |
| glowplug_tell_b.wav | The second Glowplug's tell when two pounce 0.35 s apart (live knob) | -6 dB | 0.50 | The same tell **3 semitones higher**, baked (do not pitch the AudioSource: that would shorten it). Both tells always play in full; the second never cuts the first |
| **knocker_charge_tell_v2.wav** | Knocker charge tell, **raider redo (DECIDED: director, listening round 2, "New is right, keep it")**; replaces knocker_charge_tell.wav | -4 dB | 0.63 | Real recordings (iron plate, pipe hit, robot step, parry tak; hidden horse-breath layer at -14, hydraulics at -20), 5 m size. Exactly 0.6 s: knocks at 0, 0.2, 0.4 s. Mask test +9.0 dB with the dip. Made by `tools/sound/render_raiders_v2.py`; sources in the licence log (Freesound CC0, Sonniss GDC 2017) |
| **glowplug_tell_v2.wav** | Glowplug pounce tell, raider redo (DECIDED, same answer); replaces glowplug_tell.wav | -6 dB | 0.50 | Real recordings (blowtorch, welding sparks, parry click; hidden beast-breath inhale). 0.53 s: sizzle steps at 0, 0.167, 0.333 s, click at 0.500 s. Soft-limited core. Mask test +10.6 dB with the dip. Its +3 st twin is glowplug_tell_b_v2.wav |
| **glowplug_tell_b_v2.wav** | The second Glowplug's tell when two pounce 0.35 s apart (live knob); raider redo v2 of glowplug_tell_b.wav (it follows the DECIDED v2 tell) | -6 dB | 0.50 | The v2 tell with its sounds **3 semitones higher** (torch, sizzle, ticks, click, hidden inhale), baked, with the **same timing**: 0.53 s, steps at 0, 0.167 and 0.333 s, the click at 0.500 s. Do not pitch the AudioSource. Both tells always play in full. Made by `tools/sound/render_raiders_v2.py <cache> <out> none --game <dir>`; the other two v2 game files re-render byte-identical |
| **raid_warning.wav** | The raid warning, raider redo v2 (DECIDED: listening clip `raid_1_warning_v2`; director said yes 12-03 to swapping it in for the build's Sfx.Alarm, which is retired) | -6 dB | 0.50 | 11.1 s. 0 to 2.3 s is silent on purpose: that is the wind drop, done by the game (play rule below). Then dust and frost lift (2.4 s), lantern rattles come out of the smoke (3.3 s), the Blow-by roar grows from 4.5 s (peak about 6-7 s) with scrap rattling and the hidden breath, then a 2 s tail. **No horn, siren or countdown** (Locked). Never ducked. Made by `tools/sound/render_raiders_v2.py <cache> <out> none --warning-game ArtSource/Sound/RaiderSet` (it never overwrites; the page clip re-renders byte-identical) |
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

## Play rule: raid_warning.wav (Sound, 12-03)
- Fire it on the raid-warning event, **once per raid**, at -6 dB (volume 0.50). It replaces Sfx.Alarm; retire the alarm clip.
- **The wind drop is the game's job:** at the same moment, dip the wind bed by 16 dB over 0.6 s (start 0.1 s after firing), hold it, and bring it back over 0.8 s from 4.5 s to 5.3 s. If the wind is one 2D bed, dip all of it; if it has side emitters, dip the one on the raid side. The silence is the first thing the player hears.
- AudioSource on the raid side, at the edge of the warm ground facing where the raid comes from: `spatialBlend` 1, `spread` 0, `dopplerLevel` 0, `priority` 0, full volume (no rolloff past 15 m), so the ear hears **which side**. Never ducked or voice-capped (08 §1: the raid warning is never ducked).
- No HUD countdown or text goes with it (Locked: raids are not waves).
- Licence: built from CC0 Freesound cuts and Sonniss GDC 2017 Part 3 cuts (son-machfar, son-tank, son-cefa), processed and mixed. The Sonniss EULA allows this in a commercial game; only this mix ships, never the raw files (`reports/Sound - license log.md`).

## Raider redo game files (DECIDED redo, 12-04; for M1)
Made by `tools/sound/render_raider_game.py <cache> ArtSource/Sound/RaiderSet` (fixed seeds, so every render is byte-identical; it never overwrites without `--force`). These are the same recipes as the decided page clips, cut into one-shots and loops: dry, or with only their own short tail, so the game's 3D adds the space. 44.1 kHz mono 16-bit, -1 dBFS peak. Levels follow the ladder (ignition 0 dB). The sources are in the licence log, and only these mixes ship.

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| siphon_move_loop.wav | A Siphon moving (loop) | -16 dB | 0.16 | 4.0 s, loops cleanly: scurry, lantern rattle, the hidden breath. 3D, rolloff out to 30 m. Start each Siphon at a random point in the loop. Voice cap: the 6 nearest, the rest are dropped (a swarm of 8 reads as many) |
| siphon_steal.wav | A Siphon stealing fuel (a tray, a belt) | -10 dB | 0.32 | 3.2 s: the hose sucks, then a deep gurgle in the tank. The key "it's robbing you" sound. Loop it with a 0.3 s gap while the steal lasts |
| siphon_strike.wav | A Siphon's attack on the Master | -8 dB | 0.40 | 0.9 s: spray jet, pressure hiss, hose whip |
| siphon_death_01/02.wav | A Siphon killed (3 layers: impact, the tank gushing out, the lantern glass) | -8 dB | 0.40 | 3.5 s. Pick one at random, pitch plus or minus 3%. **Replaces `enemy_die_01/02` for Siphons**. Max 3 at once; a 4th within 0.2 s plays only the first 0.4 s |
| knocker_step_v2_01..03.wav | 5 m Knocker footfall, redo; replaces `knocker_step_01..03` | -6 dB | 0.50 | 0.9 s each; the same rules as the v1 steps (random pick, pitch plus or minus 3%, low-pass with distance out to 60 m, cut the tail on the next step in the charge) |
| knocker_charge_hit.wav | The Knocker's charge lands (on the Master or a building) | -2 dB | 0.79 | 2.2 s: a giant impact, debris, the iron ring after the blow. Plays where it lands |
| knocker_wall_break.wav | A Knocker breaks a wall | -4 dB | 0.63 | 3.4 s: the ram, the punch at 0.8 s, steel tearing, debris. Line up the punch with the wall breaking: start it 0.8 s before, or cut the first 0.8 s if there is no lead-in |
| knocker_death_v2.wav | A Knocker killed | -3 dB | 0.71 | 7.5 s: ragged knocks, the pistons seize, the long hiss, its last breath. **Replaces `enemy_die_*` for Knockers** |
| glowplug_pounce.wav | A Glowplug pounces (fires as the tell ends, at the dodge click) | -4 dB | 0.63 | 1.8 s: a burst of fire and iron, then the sparks trailing. The tell is its own file (`glowplug_tell_v2`) |

Not made yet: a **Glowplug death** (the redo had none) and the **hits** on raiders (armour vs weak spot). Both go to the director's pick on listening page v15, with the gun.
