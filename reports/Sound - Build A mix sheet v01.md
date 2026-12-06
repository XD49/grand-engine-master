# Sound: Build A mix sheet v01 (playtest A, first 30 minutes), 2026-12-06
Sound, PROPOSED. Written, not heard: nothing here was played on speakers; levels come from the READMEs, the loudness ladder and the code on main (62606f99). Nothing is committed by Sound.
**Ladder (ignition = 0 dB, volume = 10^(dB/20)):** running about -14, idle about -18, gun and enemies -8, hits -8 / -6, factory -18 (ducked 8 dB in a fight), UI -14, cold bed -30. Game files are mono 44.1 kHz WAV baked at -1 dBFS.

## Read this first: three things that decide whether playtest A hears any of it
1. **Set B is off by default.** `SoundSet.B` and `SoundSet.NewMix` come from PlayerPrefs, default 0 (F8 set, F7 mix). `FightSfx` (gun B, Kindler), `HitSfx` and the set-B pick all return false when B is off, so a fresh install plays the **old synth placeholders** (bells and sine blips). For playtest A: B and the new mix on by default, or the bot and the director never hear any file in this sheet. This is a Coder call, not mine.
2. **The code adds offsets on top of the README volumes.** With the new mix on, set-B combat clips are multiplied by `snd_b_combat_db` +5.7 dB and factory clips by +8.5 dB (-8 more in a fight). So gun B (README -8) really plays near -2 dB. That was set by the round-3 measurement ("B sits under the ladder"), but it was measured on the old clips; the new gun, hit and Kindler files were cut at README level and have not been re-measured. **Check once in the Gym before playtest A (LoudLog).**
3. **The old tonal blips are still the sound of everything not in B yet** (Klink on each pick, Bar, Shift, Ship, Research, Milestone, Surge). The director just said "too pitchy, like an instrument" about the hits; these are the same kind. They are not in this sheet's file list, but they will be heard all 30 minutes (rows U1-U8).

State words: **IN** = the file is in `Resources/Sfx_engine` or `Resources/Sfx` and called by code on main. **FILE** = the file exists in ArtSource but is not copied into the game or not called. **MISSING** = not rendered yet.

## A. Engine (Engine group)
| # | File | Trigger | Level | 2D/3D | Max voices | State |
|---|---|---|---|---|---|---|
| E1 | `eng_ignite_rumble` | the engine catches (also the cold-start catch) | 0 dB (1.0) | 2D | 1 (one-shot channel of EngineVoice) | **IN** (`Resources/Sfx`, EngineVoice) |
| E2 | `eng_cold_cough` | the engine goes cold | -6 dB baked, 1.0 | 2D | 1 (same channel, stops the rumble) | **IN** (EngineVoice) |
| E3 | live engine synth (idle, run, heat) | always | idle -18, running -14, heat per spec | 2D | 1 | **IN** (EngineVoice); heat sound not yet ported (Lab v36 only) |
| E4 | `jump_start_catch` (+ `eng_ignite_rumble` at 0.5) | the engine catches after a crank from zero | -2 dB (0.79) | 2D | 1 | **FILE** (ColdSet) |
| E5 | `cold_fire_out` (+ E2) | COLD timer reaches 0 | -10 dB (0.32) | 3D at the Engine | 1 | **FILE** |
| E6 | `full_freeze` | the ring reaches zero | -4 dB (0.63) | 3D, spatialBlend 0.5, never culled | 1 | **FILE** |
| E7 | `cold_air_bed_loop` | Master outside the ring while COLD | -30 dB (0.03) | 2D loop, 2 s in / 1 s out | 1 | **FILE** |

## B. Crank and stall (Factory group, 3D at the lever, one tap per 150 ms)
| # | File | Trigger | Level | Max voices | State |
|---|---|---|---|---|---|
| C1 | `crank_tap_01..04` | a crank pull | -10 dB (0.32) | 2 | **FILE** (CrankSet). The code has the crank (`EngineSmelter` Spin, `HudBurn` bar) but no sound call |
| C2 | `crank_tap_good` | a pull inside the chuff window | -8 dB (0.40) | 1 | **FILE** |
| C3 | `crank_slip` | a missed pull | -12 dB (0.25) | 1 | **FILE** |
| C4 | `crank_catch_01..04` | a cylinder picks up under the crank | -6 dB (0.50) | 1 | **FILE** |
| C5 | `crank_die` then E2 | a restart fails | -8 dB (0.40) | 1 | **FILE** |

## C. Fight: gun and hits (Combat group)
| # | File | Trigger | Level | 2D/3D | Max voices | State |
|---|---|---|---|---|---|---|
| F1 | `gun_b_shot_01..03` | each shot, 10 a second | -8 dB (0.40) | 3D at the muzzle | pool 8 (shared with the Kindler sounds: see flag 1) | **IN** (FightSfx) |
| F2 | `gun_b_shot_low_01..03` | shots 26-30 of the magazine | -8 dB (0.40) | 3D | same | **IN** |
| F3 | `gun_b_empty` | magazine empty | -12 dB (0.25) | 3D | same | **IN** |
| F4 | `hit_weak_v02_01..05` | a bullet hits a weak spot | -6 dB (0.50) | 3D at the hit | pool 8, 1 per 60 ms per target | **IN** (HitSfx, approved card) |
| F5 | `hit_armour_v02_01..05` | a bullet hits armour | -8 dB (0.40) | 3D at the hit | same | **IN** |

## D. Enemies (Combat group)
| # | File | Trigger | Level | 2D/3D | Max voices | State |
|---|---|---|---|---|---|---|
| R1 | `raid_warning` | a raid is called, once | -6 dB (0.50) | 3D at the warm ring's edge, flat rolloff, never ducked | 1 | **IN** (`Sfx.RaidWarning`). Wind-dip hook exists but there is no wind bed (flag 5) |
| R2 | `glowplug_tell_v2` / `_b_v2` (Kindler tell, twin 0.35 s later) | the Kindler locks on, 0.53 s, click at 0.5 s | -6 dB (0.50) | 2D, never ducked | 1 | **IN** (FightSfx). The "other sounds dip 4 dB while a tell plays" rule is **not coded** (flag 2) |
| R3 | `glowplug_pounce` | the pounce | -4 dB (0.63) | 2D | 1 | **IN** |
| R4 | `kindler_death_b` | a Kindler dies | -8 dB (0.40) | 3D at the body | pool 8 | **IN** |
| R5 | `knocker_charge_tell_v2` | the Knocker charge tell, 0.6 s | -4 dB (0.63) | 3D on the Knocker, full to 15 m, priority 0 | 1 per Knocker | **PARTLY**: code plays the **old** `knocker_charge_tell_1p9m` (const `KnockerTellClip`); the v2 file is not in Resources |
| R6 | `knocker_step_v2_01..03`, `knocker_charge_hit`, `knocker_wall_break`, `knocker_death_v2` | footfall, charge lands, wall breaks, dies | -6 / -2 / -4 / -3 dB (0.50 / 0.79 / 0.63 / 0.71) | 3D | 4 footfalls | **FILE** (RaiderSet). Code uses `Sfx.Bite`/`Boom` blips for these |
| R7 | `siphon_move_loop` (6 nearest), `siphon_steal`, `siphon_strike`, `siphon_death_01..02` | Siphon moves / takes coal / hits / dies | -16 / -10 / -8 / -8 dB (0.16 / 0.32 / 0.40 / 0.40) | 3D | 6 loops | **FILE** (RaiderSet). Code uses `Sfx.Bite`, `Sfx.Die(true)` |
| R8 | Hand tick, wall shot, Swarf rise and bite, Whistle call, Knocker 0.4 s scrape, Stoker | M1 enemies | per the family doc | 3D | | **MISSING** (not rendered) |

## E. Cold, lamp, build, mining (Factory group, ducked 8 dB in a fight)
| # | File | Trigger | Level | 2D/3D | Max voices | State |
|---|---|---|---|---|---|---|
| K1 | `lamp_off` / `lamp_on` | the lamp key L; relight by sprint/shoot/bash/craft/down | -18 dB (0.12) | 2D, on the Master | 1 | **FILE** (ColdSet) |
| K2 | `freeze_a_01..03` or `freeze_b_01..03` (pending the board pick) | a building freezes as the frost edge passes | -16 dB (0.16) | 3D, full to 20 m, nearest 6 | 3, one per 120 ms | **FILE** |
| K3 | `thaw_01..03` | a frozen building thaws | -18 dB (0.12) | 3D | 3 | **FILE** |
| B1 | `build_a_place_small/mid/big` | a building is placed | -14 dB (0.20) | 2D | 2 | **FILE** (M1Set). Code: `Sfx.Place()` is the old 150 Hz blip |
| B2 | `build_a_deny` | a refused placement (too cold, no bars) | -14 dB (0.20) | 2D | 1 | **FILE**. Code: `Sfx.Deny()` = place blip pitched down |
| B3 | `build_a_remove` | a part is removed | -14 dB (0.20) | 2D | 1 | **FILE** |
| M1 | `mine_pick_01..03`, `mine_drill_loop` | the Master mines; a drill runs | -12 dB (0.25), loop -18 | pick 2D, drill 3D | 4 drill loops | pick **IN** (Sfx.Pick, set B); drill loop **FILE** |

## F. UI and rewards (UI group -14, and old placeholders still in use)
| # | Sound | Trigger | Level | State |
|---|---|---|---|---|
| U1 | `ShiftSounds` (Draft 1: recorded gear shift per shift, bang + bonus bell on good, bang + Powerful Reward on perfect, Confirmation Fail on a miss, relay ticks climbing to green) and `Sfx.Shift` | each shift on the revving screen | lab levels, MasterLimiter | **IN**: stock recordings from `Resources/Sfx` (licence rows still UNKNOWN for 7 of them: gear-1/2/3, bell, bonus-2, bonus-3, fail), or the engine-and-steel set from `Sfx_engine` when set B is on. These are the sounds the director approved in Draft 1, so they stay; flagged only because they are tonal bells over a noise mix |
| U2 | `Sfx.Bar` | a bar drops | 0.45, rate-limited 60 ms | old bell blip, climbs in pitch |
| U3 | `Sfx.Klink` | each ore pick, drill strike | 0.22, up to 3 per 100 ms | old bell blip with a note |
| U4 | `Sfx.Ship` | a ship | 0.8 | old two-note bell + noise |
| U5 | `Sfx.Research` / `Milestone` / `Stage` | tech bought, milestone, stage | UI | old bells (arpeggios) |
| U6 | `Sfx.Surge` | surge on a deposit | 1.0 | long bell shower |
| U7 | `Sfx.Boom` | nest / seal / shell explosion | 1.0, strike gain | old noise + sine boom |
| U8 | `Sfx.Hurt` / `Bite` / `Squeal` | player hurt, raider bite, raider squeal | Combat | old placeholders; `Die(big)` falls back to squeal when set B off |

## Flags: sounds that fire in the same moment and could mask each other
1. **Gun shot (-8) + hit (-8 / -6) + Kindler tell (-6), all in the fight pool.** At 10 shots a second each shot is followed ~30 ms later by a hit; the weak-spot punch (centre ~0.5 kHz, -6) lies in the same band as the gun's low thump (gun B is "lower and thicker"), so on a weak-spot run the punch can disappear into the gun. The armour clank (4 kHz) survives. **FightSfx and HitSfx each have their own pool of 8 voices**; during a Kindler pounce the tell, pounce and gun could take the 8 and cut the oldest. Suggest: raise the pool to 12, keep priority 0 on the tell and pounce, check the weak-spot hit in the Gym at 10 a second with the gun.
2. **Kindler tell (0.53 s, its click at 0.5 s is the dodge cue) over gunfire.** The click is a short bright tick; shots at 10/s have bright content every 100 ms and can hide it. The rule "other sounds dip 4 dB while a tell plays" (locked in my Kindler spec) is **not in the code**. Cheapest fix: duck the gun and hit pools by 4 dB from the tell's start to 0.6 s.
3. **Raid warning + Knocker tell + Kindler tell in one raid.** R1 is 2D-flat full level everywhere and 3D from the raid side; if a Knocker charge tell (3 knocks over 0.6 s, -4 dB) lands within the warning's first 5 s, the knocks sit under the warning's wail. The warning's first 2.3 s are silent by design, so the overlap is only after that. Keep the Knocker tell unducked and let the **wind dip** (-16 dB for 4 s) carry the room; there is no wind bed yet, so the dip hook does nothing. Use `cold_air_bed_loop` (E7) as the wind bed and multiply `Sfx.WindDip` into it: this is the one place two sounds can cooperate instead of masking.
4. **COLD start: `cold_fire_out` + `eng_cold_cough` + the tutorial text moment.** Same moment by design, 1.1 s fire-out over the cough; the cough is low (-6 baked) and the fire-out is mid (-10). They are layered on purpose; if the Gym says the cough is lost, drop `cold_fire_out` to 0.25.
5. **Full freeze (-4, 3.6 s) vs a fight in progress.** It is the loudest cold event and fires at the ring's zero, which is also when the 4 hp/s cold hurts and raids still come. The Kindler tell cannot be ducked and the full freeze is heavy low noise, so the freeze's body can bury a tell for ~1 s. Suggest: the full freeze skips its first 0.5 s boom if a Kindler tell is playing (or play the tell first).
6. **Lamp on (-18) fires on every shot, sprint, bash, craft.** It is inaudible under the gun (-8) and adds noise. Play `lamp_on` only on the L key or an out-of-fight relight; skip it when a shot caused the relight.
7. **Freeze (-16) x many while crank (-10) is going.** A restart (8-12 s) happens during the freeze: the ring's edge is falling, freezing buildings, while the crank taps play. Cap freeze to 3 voices and one per 120 ms (README) and the taps stay clear: the taps are mid, the freeze A bright; if Take B (dull crunch, 1.6 kHz) is picked it sits in the same band as the taps, so **Take A is the safer pick for the crank moment**.
8. **Old tonal bells (U1-U6) vs new noise sounds.** A pitched bell blip on every ore pick (Klink at the pick rate, 3 per 100 ms) under hit sounds with no pitch makes the bells the most noticeable thing in the mix. Not a masking problem; a taste problem the director has already named.
9. **`build_a_place` (-14) and `build_a_deny` (-14) in a fight.** Factory group is ducked 8 dB in a fight, so building during a raid is nearly silent (-22). Intended; flag it so nobody reads it as a bug.

## Order I would do before playtest A (Sound's pick, the Coder decides)
1. Set B and the new mix on by default (item 1 above), then one Gym pass with LoudLog on gun + hits + tell at 10/s (flags 1, 2).
2. Import CrankSet, the cold set and `build_a_*`, `knocker_charge_tell_v2`, Knocker v2 and Siphon files per the import list.
3. Wire the cold bed to the wind dip; skip `lamp_on` on shot relights; add the 4 dB duck during a tell.
4. Sound renders the missing M1 enemy sounds (R8) and, if the director asks, replaces the tonal bells with engine-and-steel sounds.
