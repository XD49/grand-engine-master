# Sound: loudness offsets from the logs (2026-12-01 23:25 set A, 23:26 set B)
Reference: ignition = 0 dB = -12 dBFS (both logs: engine group at ignition -11.7 / -12.0). Targets from the approved ladder, in dBFS: running -26, idle -30, gun and enemies -20, strikes about -10, factory -30 (about -38 ducked in a fight), UI -26.

| Group, phase | Set A measured | Set B measured | Target | Offset A | Offset B |
|---|---|---|---|---|---|
| Engine voice, running | -15.7 | -15.7 | -26 | **-10.3** | **-10.3** |
| Engine, ignition | -11.7 | -12.0 | -12 (0 dB) | 0 | 0 |
| Strike (engine group, with bed) | -13.6 | -12.7 | about -10 | +3 | +3 (check) |
| Combat (gun, hits, enemies), raid | -16.3 | -22.9 | -20 | **-3.7** | **+2.9** |
| Factory (pick, place, bar), idle+mining | -24.4 | -33.9 | -30 | **-5.6** | **+3.9** |
| UI | no data | no data | -26 | keep -13, unverified | same |

Notes:
1. The engine offset must apply only to the running and idle voice. Ignition (the loud clip) and the shift and strike cues stay at 0 dB, otherwise ignition drops too and the "one loud moment" is lost. This needs a separate knob (for example snd_new_engine_run_db = -10.3, ignition 0). The current single engine knob (0) leaves running 14 dB too loud.
2. The current knobs (combat -10, factory -15.5) are wrong for A: they would put combat at -26 (6 dB too quiet) and factory at -40 (10 dB too quiet). Use the values above.
3. Set B is quieter than A for combat and factory because the README volumes are for the ladder in absolute terms but the old cues are louder. Simplest: raise B volumes by the offsets (gun +2.9 dB is about x1.4, picks +3.9 dB about x1.57) instead of stacking F7 on B.
4. Not verified: idle at -30 (the logged idle phase is engine-off, -43/-46), UI (no events logged), factory ducking in a fight (no factory cues during the raid), the cold cue (engine stays at -15.6 during cold because the cough is not wired yet), drill loop.
5. After applying, re-run the same scripted log; expected total in a raid falls from -14 to about -19 dBFS, so the master gain may need a small lift. Add UI events and a few factory cues inside the raid to the script.
