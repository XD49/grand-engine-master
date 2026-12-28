# SND-ENV-1: ice under him, the warning, the hole and the water

12-24, Sound Designer. 44 clips and one demo in `ArtSource/Sound/snd_env_1/`. Not wired. Nothing in Unity was touched.

**Listen first:** `demo_thin_ice_in_blizzard.wav` (15 s). He walks on good ice, then thin ice, the creaks close in, the crack, the hole, the splash, then he climbs out. The blizzard loop plays under all of it.

**Version 2, after the Checker's note.** Creaks softened, a longer hiss, less deep bass in the break and the small splash, a wrong source taken out, and the wiring of the big splash settled.

## Cons first

1. Nobody has listened to any clip. I checked them by meter and by spectrogram only.
2. The first, quietest creak (`ice_creak_01` at volume 0.55) is level with the blizzard, at most 4 dB over it, in its own range. It may be missed in a full storm. If so, raise the starting volume in the code from 0.55 to 0.7.
3. `ice_crack_01` and `_02` measure almost the same. They may sound like one clip.
4. `splash_small` is mostly a small object dropped in a sink, plus tin and our machine power-down. It may sound too small.
5. `footstep_ice_thin` has no trigger in the code. The walk code knows "ice", not "thin ice".
6. `wade_step`, `wade_step_heavy`, `climb_out`, `ice_hiss_loop` and `ice_slip` have no trigger either.
7. The sources are the site's compressed preview files, not the full originals.

8. `ice_break_03` still has 59% of its sound below 200 Hz, and `ice_break_01` 39%. A laptop speaker gives only the cracking part.

## Creak against crack

He must know "careful" from "get off now" with his eyes shut.

| | Creak | Crack |
|---|---|---|
| Start | rises at most 12 to 17 dB in 10 ms | full on the first sample, 38 dB or more in 10 ms |
| Tone centre | 290 to 700 Hz | 1140 to 1480 Hz |
| Over the blizzard, 2 to 8 kHz | -12 to -1 dB (at 0.55) | +17 to +26 dB (at 1.0) |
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
| `ice_hiss_loop` | 1 | 6.0 s | water on a burning fireplace and on a hotplate |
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
| line 206, hole | `ice_crack_big` + `log_drop_snow` | `ice_break`, 1, 1, always. Add `splash_big`, 1, 1, 0.2 s later, when he or another heavy body stands over the hole. This is what the demo does, and what your list asked for |
| line 240, machine drowns | `log_drop_snow` | `splash_small`, 0.6, 1 |
| line 274, body sinks | `log_drop_snow` | `splash_big`, 1, 1, but not if line 206 played it in the last second |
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
| 843138 | Artiom_Constantinov | footsteps on a frozen lake | bare step, thin step |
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

785106 "Footsteps Ice - Walk" was in version 1. Its page says frost-covered grass, so it is out.

## Measurements

From the files as they are now. Measured, not heard. The hiss does not repeat inside its 6 s.

| File | Seconds | Peak | RMS | Centre | Below 200 Hz | Above 3 kHz | Fastest rise in 10 ms | Gap at the loop |
|---|---|---|---|---|---|---|---|---|
| `climb_out_01` | 1.130 | 0.60 | 0.076 | 2504 Hz | 0% | 26% | 22 dB | - |
| `climb_out_02` | 1.150 | 0.60 | 0.085 | 1895 Hz | 0% | 15% | 17 dB | - |
| `footstep_ice_bare_01` | 0.340 | 0.55 | 0.131 | 1299 Hz | 9% | 7% | 37 dB | - |
| `footstep_ice_bare_02` | 0.340 | 0.55 | 0.168 | 1195 Hz | 10% | 4% | 37 dB | - |
| `footstep_ice_bare_03` | 0.340 | 0.55 | 0.084 | 711 Hz | 43% | 2% | 37 dB | - |
| `footstep_ice_bare_04` | 0.340 | 0.55 | 0.121 | 1110 Hz | 6% | 4% | 35 dB | - |
| `footstep_ice_bare_05` | 0.340 | 0.55 | 0.150 | 904 Hz | 19% | 2% | 39 dB | - |
| `footstep_ice_bare_06` | 0.340 | 0.55 | 0.112 | 1265 Hz | 5% | 8% | 35 dB | - |
| `footstep_ice_thin_01` | 0.400 | 0.55 | 0.121 | 4897 Hz | 8% | 52% | 35 dB | - |
| `footstep_ice_thin_02` | 0.400 | 0.55 | 0.165 | 3146 Hz | 10% | 29% | 38 dB | - |
| `footstep_ice_thin_03` | 0.400 | 0.55 | 0.100 | 2058 Hz | 34% | 21% | 39 dB | - |
| `footstep_ice_thin_04` | 0.400 | 0.55 | 0.082 | 3347 Hz | 19% | 31% | 38 dB | - |
| `ice_break_01` | 1.700 | 0.71 | 0.101 | 1422 Hz | 39% | 12% | 37 dB | - |
| `ice_break_02` | 1.700 | 0.71 | 0.119 | 2558 Hz | 27% | 33% | 38 dB | - |
| `ice_break_03` | 1.700 | 0.71 | 0.119 | 1609 Hz | 59% | 23% | 40 dB | - |
| `ice_crack_01` | 0.980 | 0.71 | 0.185 | 1477 Hz | 20% | 13% | 38 dB | - |
| `ice_crack_02` | 0.980 | 0.71 | 0.188 | 1463 Hz | 19% | 13% | 39 dB | - |
| `ice_crack_03` | 0.980 | 0.71 | 0.148 | 1143 Hz | 28% | 7% | 40 dB | - |
| `ice_crack_run_01` | 0.368 | 0.60 | 0.093 | 2046 Hz | 2% | 19% | 40 dB | - |
| `ice_crack_run_02` | 0.368 | 0.60 | 0.122 | 1073 Hz | 4% | 5% | 40 dB | - |
| `ice_crack_run_03` | 0.368 | 0.60 | 0.142 | 946 Hz | 4% | 4% | 39 dB | - |
| `ice_creak_01` | 0.700 | 0.42 | 0.074 | 441 Hz | 31% | 0% | 12 dB | - |
| `ice_creak_02` | 0.800 | 0.42 | 0.105 | 291 Hz | 43% | 0% | 13 dB | - |
| `ice_creak_03` | 0.750 | 0.42 | 0.098 | 697 Hz | 12% | 0% | 14 dB | - |
| `ice_creak_04` | 0.700 | 0.42 | 0.091 | 560 Hz | 21% | 0% | 17 dB | - |
| `ice_hiss_loop_01` | 6.000 | 0.40 | 0.025 | 6466 Hz | 0% | 62% | 31 dB | 0.006 |
| `ice_slip_01` | 0.562 | 0.45 | 0.061 | 3310 Hz | 0% | 58% | 28 dB | - |
| `ice_slip_02` | 0.562 | 0.45 | 0.080 | 2850 Hz | 0% | 42% | 21 dB | - |
| `ice_slip_03` | 0.625 | 0.45 | 0.052 | 2595 Hz | 0% | 28% | 24 dB | - |
| `splash_big_01` | 1.450 | 0.71 | 0.121 | 1036 Hz | 16% | 7% | 40 dB | - |
| `splash_big_02` | 1.450 | 0.71 | 0.161 | 961 Hz | 14% | 6% | 36 dB | - |
| `splash_big_03` | 1.450 | 0.71 | 0.116 | 936 Hz | 21% | 5% | 40 dB | - |
| `splash_small_01` | 0.700 | 0.60 | 0.095 | 415 Hz | 9% | 0% | 40 dB | - |
| `splash_small_02` | 0.700 | 0.60 | 0.094 | 471 Hz | 11% | 0% | 40 dB | - |
| `splash_small_03` | 0.700 | 0.60 | 0.056 | 1038 Hz | 21% | 2% | 40 dB | - |
| `splash_small_04` | 0.700 | 0.60 | 0.088 | 527 Hz | 30% | 1% | 39 dB | - |
| `wade_step_01` | 0.480 | 0.55 | 0.120 | 819 Hz | 2% | 1% | 24 dB | - |
| `wade_step_02` | 0.480 | 0.55 | 0.114 | 803 Hz | 3% | 1% | 20 dB | - |
| `wade_step_03` | 0.480 | 0.55 | 0.128 | 695 Hz | 6% | 0% | 21 dB | - |
| `wade_step_04` | 0.480 | 0.55 | 0.129 | 985 Hz | 2% | 1% | 30 dB | - |
| `wade_step_05` | 0.480 | 0.55 | 0.079 | 802 Hz | 3% | 0% | 24 dB | - |
| `wade_step_heavy_01` | 0.850 | 0.65 | 0.202 | 473 Hz | 32% | 0% | 28 dB | - |
| `wade_step_heavy_02` | 0.850 | 0.65 | 0.187 | 426 Hz | 37% | 0% | 30 dB | - |
| `wade_step_heavy_03` | 0.850 | 0.65 | 0.192 | 445 Hz | 37% | 0% | 29 dB | - |
