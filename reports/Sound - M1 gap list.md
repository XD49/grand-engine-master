# Sound: M1 gap list (2026-12-04)
This checks the road map's M1 sound list (da6417f, section 2) against what Sound has delivered. The newest build I can see is `origin/coder1/sim-split` 1a6a920 (12-04): `Sfx.cs`, `EngineVoice.cs`, and `Resources/Sfx*`.

| M1 item | In the build today | Delivered by Sound | Gap |
|---|---|---|---|
| Raid alarm | `raid_warning.wav` with WindDip | DECIDED, game file 8caae3f | none |
| Shift rewards | `ShiftSounds`, sets A and B | chosen | none |
| Gun | `gun_shot_01-04` (set B, thin placeholders) | no redo yet (loop list item 6) | **a gun redo, for a director pick** |
| Hits and kills | `hit_splat_01-03`, `enemy_die_01/02` (thin; the "enemies feel weak" note) | The DECIDED raider redo has 3-layer kills (impact, body, debris), but only as page clips | **game files from the decided redo**, plus a weak-spot thud vs armour ping (ch8 5.7) |
| Siphon | synth `Bite` / `Squeal` placeholders | DECIDED redo: moving, stealing, strike, death, swarm (page clips only) | **game files** (render only: already decided) |
| Glowplug | no tell in the build | `glowplug_tell_v2` and `_b_v2` game files, DECIDED | wiring only (Coder); body and death game files from the redo |
| Knocker | **the old 1.9 m tell** (`knocker_charge_tell_1p9m`) | `knocker_charge_tell_v2` (size B, DECIDED); steps are still v1 synth | Coder: swap in the v2 tell (one path change); **v2 step game files** from the redo |
| Engine under load and heat | `EngineVoice`: revs follow load, heat carries over after a ship | The heat tone is LOCKED (C into B at 70%: heatSq on, mode 4, range 0.5, X 0.7), but it lives only in the Mechanic Lab | **a port spec for the Coder** (text plus numbers), so the build gets the locked tone |
| Build placement | synth `Place`, plus `Deny` (place pitched down; "placeholder until Sound makes one") | nothing | **place / deny / remove, for a director pick** |

## Order (PROPOSED)
1. **Decided game files:** render-only, with no pick needed.
   - Siphon set, 3-layer kills, Knocker steps v2, Glowplug body and death.
   - Exported from `render_raiders_v2.py` with exists-checks into `ArtSource/Sound/RaiderSet/`, with a README row for each.
   - The Coder's swap list goes with them, including the Knocker tell path.
2. **Heat tone port spec** for the Coder: text only.
3. **Gun and hits:** 2 takes each, on listening page v15.
   - Gun at 10/s.
   - Hit on armour vs weak spot.
4. **Build place / deny / remove:** 2 takes each, on the same page.

All of it is CC0 or our own synthesis, from files we already have. Levels stay on the locked LoudLog ladder.
