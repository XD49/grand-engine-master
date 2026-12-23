# SND-ENV-1: ice under him, the warning, the hole and the water

12-24, Sound Designer. 44 clips and one demo in `ArtSource/Sound/snd_env_1/`. Not wired. Nothing in Unity was touched.

**Listen first:** `demo_thin_ice_in_blizzard.wav` (15 s). He walks on good ice, then thin ice, the creaks close in, the crack, the hole, the splash, then he climbs out. The blizzard loop plays under all of it.

## Cons first

1. Nobody has listened to any clip. I checked them by meter and by spectrogram only.
2. The first, quietest creak (`ice_creak_01` at volume 0.55) is only 2 to 6 dB over the blizzard in its own range. It may be missed in a full storm. If so, raise the starting volume in the code from 0.55 to 0.7.
3. `ice_crack_01` and `_02` measure almost the same. They may sound like one clip.
4. `splash_small` is mostly a small object dropped in a sink, plus tin and our machine power-down. It may sound too small.
5. `footstep_ice_thin` has no trigger in the code. The walk code knows "ice", not "thin ice".
6. `wade_step`, `wade_step_heavy`, `climb_out`, `ice_hiss_loop` and `ice_slip` have no trigger either.
7. The sources are the site's compressed preview files, not the full originals.

## Creak against crack

He must know "careful" from "get off now" with his eyes shut.

| | Creak | Crack |
|---|---|---|
| Start | swells in, no edge | full on the first sample |
| Tone centre | 290 to 690 Hz | 1140 to 1480 Hz |
| Over the blizzard, 2 to 8 kHz | -11 to +4 dB (at 0.55) | +17 to +26 dB (at 1.0) |
| Shape | slow groan | sharp hit, then a falling ring that runs away |

The falling ring is real. Lake ice makes it when it splits.

I took that ring out of the thin-ice step, so a crack always means danger.

## The clips

| Id | Count | Length | What it is |
|---|---|---|---|
| `ice_creak` | 4 | 0.7-0.8 s | ice bending under a boot, slowed to about a third |
| `ice_crack` | 3 | 0.98 s | log on ice for the edge, 15 cm lake ice splitting for the body |
| `ice_crack_run` | 3 | 0.39 s | a small quick piece of the same |
| `ice_break` | 3 | 1.7 s | slowed lake crack, plates giving way, water under |
| `splash_big` | 3 | 1.46 s | a person jumping into water, slowed a little |
| `splash_small` | 4 | 0.7 s | small object in water, tin, machine power-down |
| `wade_step` | 5 | 0.5 s | wading, with a low push of water |
| `wade_step_heavy` | 3 | 0.86 s | the same at half speed, with a low thump |
| `climb_out` | 2 | 1.15 s | water pouring off a body, wet cloth, a scrape on ice |
| `ice_hiss_loop` | 1 | 5.0 s | water on a burning fireplace and on a hotplate |
| `footstep_ice_bare` | 6 | 0.36 s | steps on a frozen lake, with a hard boot under |
| `footstep_ice_thin` | 4 | 0.41 s | thinner, brighter step with a small tick after |
| `ice_slip` | 3 | 0.6 s | a short slide on ice; an extra, not on the list |

All are mono, 44.1 kHz, 16-bit, peak 0.71 or lower.

## Wiring, for the Coder

Lines are from `Loop/IcePlay/IceField.cs` on `survival/env-1`. These clips are already at the right pitch, so set pitch to 1.

| Where | Now | Use |
|---|---|---|
| line 150, first crack | `ice_crack_big`, 1, 1.2 | `ice_crack`, 1, 1 |
| line 151, crack runs on | `ice_crack_big`, 0.7, 1.4 | `ice_crack_run`, 0.7, 1 |
| line 159, creak | `wood_crack`, pitch 0.42-0.55 | `ice_creak`, same volume, pitch 0.95 to 1.1 with `k` |
| line 206, hole | `ice_crack_big` + `log_drop_snow` | `ice_break`, 1, 1 (the water is in it) |
| line 240, machine drowns | `log_drop_snow` | `splash_small`, 0.6, 1 |
| line 274, body sinks | `log_drop_snow` | `splash_big`, 1, 1 |
| line 58, load ahead | the three stand-ins | the six new ids |

For steps, copy `footstep_ice_bare_01..06` over the old `footstep_ice` set, as `footstep_ice_01..06`. The old four are steps on snowy gravel. The walk code then needs no change.

With 20 machines on the ice, keep the crack on top: let at most three `splash_small` play at once, as the code does now.

## Sources

All real recordings, no synthesis. Every Freesound page below showed Creative Commons 0 on 24 December 2026. No credit is required.

| Freesound id | Author | Title | Used in |
|---|---|---|---|
| 737896 | Vrymaa | Ice - Lake fractures | crack, crack run, break, creak 02, heavy wade |
| 677230 | davilca | Break Ice | crack, crack run, break |
| 621138 | wwstudioswastaken | Ice_Bending_01 | creak |
| 838106 | Wigglesworth | Ice crackles under pressure | creak |
| 268862 | PhilllChabbb | Slow Cracking Ice | crack, thin step |
| 177410 | ecfike | Large Object Fall Through Ice | break 01 |
| 347389 | wilhelmsqueek | ice_sheets_breaking_wet_splashing | break 02, 03 |
| 732880 | SoundsLikeYukon | Footsteps on frozen lake | bare step |
| 785106 | Vrymaa | Footsteps Ice - Walk | bare step |
| 843138 | Artiom_Constantinov | footsteps on a frozen lake | thin step |
| 785105 | Vrymaa | Ice - Manipulation | slip, climb out |
| 585744 | Nox_Sound | Foley_Natural_Water_Jump_Mono | big splash, break, wading |
| 693541 | dannyraye | Splooshes 1 | small splash |
| 342932 | ryansitz | Wading in Shallow Water | wading |
| 637948 | kyles | water movement body step out of pool | climb out |
| 391125 | Alexbuk | wet cloth | climb out |
| 870180 | bassimat | Water Poured onto a Burning Fireplace | hiss |
| 435832 | Sonicquinn | Steam-Crackle_Water-Drips-On-Hotplate | hiss |
| 768293 | Chuksums | metal_tin_tapping | small splash |

Two of our own clips are reused: `climb_foot_rock` (SND-NIGHT-1) under the steps, and `machine_die_01` (placeholder set) in the small splash. The demo also uses our blizzard loop.
