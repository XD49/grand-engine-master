# Sound: Coder import list for M1 (file → event), 2026-12-06
One page. Levels, 3D rules and play rules are in each folder's `README.md`; the longer notes are in `Sound - Coder swap list M1.md`. Copy each file you wire into `Resources/Sfx_engine/`. All are mono 44.1 kHz WAV, baked at -1 dBFS; volume = 10^(dB/20).

## Ready now
| Event | File (folder) | Volume |
|---|---|---|
| Raid warning | `raid_warning` (RaiderSet) | 0.50 |
| Knocker charge tell (swap the old 1.9 m clip) | `knocker_charge_tell_v2` (RaiderSet) | 0.63 |
| Knocker footfall | `knocker_step_v2_01..03` | 0.50 |
| Knocker charge lands / breaks a wall / dies | `knocker_charge_hit` / `knocker_wall_break` / `knocker_death_v2` | 0.79 / 0.63 / 0.71 |
| Kindler pounce tell (second pouncer 0.35 s later) | `glowplug_tell_v2` / `glowplug_tell_b_v2` | 0.50 |
| Kindler pounce | `glowplug_pounce` | 0.63 |
| Siphon moves (loop, 6 nearest) / steals / attacks / dies | `siphon_move_loop` / `siphon_steal` / `siphon_strike` / `siphon_death_01..02` | 0.16 / 0.32 / 0.40 / 0.40 |
| Crank pull | `crank_tap_01..04`, **on the beat** `crank_tap_good` (CrankSet) | 0.32 / 0.40 |
| Crank miss | `crank_slip` | 0.25 |
| Cylinder catches during a restart (1st to 4th) | `crank_catch_01..04` | 0.50 |
| Restart fails | `crank_die`, then `eng_cold_cough` | 0.40 / 1.0 |
| Engine catches | `eng_ignite_rumble` (EngineSet) | 1.0 |
| Shift rewards, mining | RewardSet-engine, `mine_pick_01..03`, `mine_drill_loop` | as in their READMEs |

## Picked 2026-12-06 (board answer): gun B, Kindler death B, build A. Hits: neither, redone
- **Cut now, in `ArtSource/Sound/M1Set/` (levels in its README; PROPOSED cuts from the page demos, not yet heard):** gun `gun_b_shot_01..03` (-8 dB, 0.40; use `gun_b_shot_low_01..03` for rounds 26-30, `gun_b_empty` at 0.25); Kindler death `kindler_death_b` (0.40); build `build_a_place_small/mid/big`, `build_a_deny`, `build_a_remove` (0.20). Replace `gun_shot_*`, `Sfx.Place`, `Sfx.Deny`. Cleaner masters come later under the same names.
- **Hits v02, APPROVED by the director (card snd-m1-hits-v02, 15:32)**, folder `ArtSource/Sound/HitSet/`, 5 variants each: `hit_armour_v02_01..05` (a bullet hits armour; -8 dB, volume 0.40) and `hit_weak_v02_01..05` (a bullet hits a weak spot; -6 dB, volume 0.50). Pick at random, never the same file twice in a row; pitch plus or minus 3%. At most one hit sound per 60 ms per target (10 shots a second stays readable). 3D at the hit point, Fight group, priority 0. Replace the `hit_splat_*` placeholders. Not yet heard in the game. (`m1_hits_v02_demo.wav` in that folder is a listening demo, not for import.)

## Cold and lamp set (proposed, not yet heard; details in `ArtSource/Sound/ColdSet/README.md`)
| Event | File | Volume |
|---|---|---|
| Lamp off / on | `lamp_off` / `lamp_on` | 0.12 |
| COLD reaches 0 | `cold_fire_out` + existing `eng_cold_cough` | 0.32 / 1.0 |
| A building freezes (A or B take, pending the board card) | `freeze_a_01..03` or `freeze_b_01..03` | 0.16 |
| A building thaws | `thaw_01..03` | 0.12 |
| Full freeze | `full_freeze` | 0.63 |
| Jump start catches | `jump_start_catch` + `eng_ignite_rumble` at 0.5 | 0.79 |
| Standing outside the ring while COLD | `cold_air_bed_loop` (loop, fades 2 s / 1 s) | 0.03 |

## Needs the Coder (small)
- The Knocker's `KnockerTellClip` path points at the old 1.9 m clip: set it to `knocker_charge_tell_v2`.
- `Sfx.Die(bool big)` must know the raider kind (Siphon, Kindler, Knocker) to choose the death file.
- Rhythm crank: play `crank_tap_good` when a pull lands on the beat, otherwise a plain tap; one tap per 150 ms at most.

## Still to come for M1 (not rendered): Hand tick and wall shot, Swarf rise and bite, Whistle call, the 0.4 s Knocker scrape ahead of the knocks. Founder, Ladle, Tender and the Witness wait.
