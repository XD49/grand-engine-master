# Sound: Coder swap list for M1 (2026-12-04)
**For:** home's Coder, via the Office Lead.
**Checked against:** `origin/coder1/sim-split` 1a6a920 (12-04): `Sfx.cs`, `Fight.cs`, `Gleaner.cs`, `Resources/Sfx_engine/`.

All new files are in `ArtSource/Sound/RaiderSet/`. They are mono 44.1 kHz, baked to -1 dBFS peak. Levels, 3D rules and play rules are in that folder's `README.md`. Copy each file you wire into `Resources/Sfx_engine/`. All are set-B combat clips, so play them through `PlayB` (README volume × `SoundSet.GainB`), which keeps them on the LoudLog ladder.

## 1. Bug: the Knocker plays the old 1.9 m tell
- `Sfx.cs`: `KnockerTellClip = "Sfx_engine/knocker_charge_tell_1p9m"` is the **old 1.9 m Knocker's** tell, which was kept only for A/B.
- M1 uses size B (the 5 m Knocker). The DECIDED tell is **`knocker_charge_tell_v2.wav`**: the same 0.6 s and the same knocks at 0, 0.2 and 0.4 s, so the timing doesn't change.
- **Fix:**
  - Copy `knocker_charge_tell_v2.wav` into `Resources/Sfx_engine/`.
  - Set `KnockerTellClip = "Sfx_engine/knocker_charge_tell_v2"`.
  - Keep the volume at 0.63 (-4 dB) and keep the 3D code as it is.
- The comment above it also points at the wrong file: it says size B swaps to `knocker_charge_tell`, which is the v1 synth. Update that comment too.

## 2. The Glowplug tell is not wired
- Files: `glowplug_tell_v2.wav`, and `glowplug_tell_b_v2.wav` for a second pouncer 0.35 s later.
- Volume 0.50 (-6 dB). Start it on the pounce-tell event (`hunter_pounce_tell_s` = 0.5). The click at 0.500 s is the dodge cue.
- Use the same 3D setup as `KnockerTell`: never ducked, not in the voice pool, and the gun and other enemies dip 4 dB while it plays.
- The second tell is baked 3 semitones higher. Don't pitch the AudioSource, because that would shorten the clip.

## 3. New raider clips (the DECIDED raider redo)
| Event | Today | Swap to | Volume |
|---|---|---|---|
| Glowplug pounce | none | `glowplug_pounce.wav`, at the dodge click (when the tell ends) | 0.63 |
| Siphon attack (`Sfx.Bite` in `Gleaner.cs` for the Siphon kind) | synth bite | `siphon_strike.wav` | 0.40 |
| Siphon stealing from a tray or belt | none | `siphon_steal.wav`, on the Siphon, repeated with a 0.3 s gap while it steals | 0.32 |
| Siphon moving | none | `siphon_move_loop.wav`, 3D loop with a random start, the 6 nearest only | 0.16 |
| Siphon killed (`Sfx.Die`) | `enemy_die_01/02` (thin) | `siphon_death_01/02`, random, pitch ±3% | 0.40 |
| Knocker killed (`Sfx.Die(big)`) | `enemy_die` pitched to 0.8 | `knocker_death_v2.wav`, no pitch change | 0.71 |
| Knocker footfall | `knocker_step_01..03` (v1, if wired) | `knocker_step_v2_01..03`, same rules | 0.50 |
| Knocker charge lands | none | `knocker_charge_hit.wav`, where it lands | 0.79 |
| Knocker breaks a wall | none | `knocker_wall_break.wav`; the punch is at 0.8 s (see README) | 0.63 |

`Sfx.Die(bool big)` would need to know the raider kind (Siphon, Glowplug or Knocker), not only big or small. Until the Glowplug death is picked, the Glowplug can keep `enemy_die`.

## 4. Still coming from Sound (the director picks on listening page v15)
- The gun (to replace `gun_shot_01-04`).
- Hits: armour ping vs weak-spot thud (to replace `hit_splat_01-03`).
- The Glowplug death.
- Build place, deny and remove (to replace the synth `Place` and `Deny`).

There is also a separate heat tone port spec: `reports/Sound - Heat tone port spec.md`.
