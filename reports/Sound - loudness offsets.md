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

## Round 2 (logs 2026-12-02 00:17 set A, 00:18 set B, max per phase, dBFS)
| Item | A | B | Target | Result |
|---|---|---|---|---|
| Engine running | -25.9 | -25.9 | -26 | OK |
| Combat in raid | -20.1 | -22.8 | -20 | A OK; B 2.8 dB low |
| Ignition (engine group) | -15.4 | -15.4 | -12 (reference) | **3.4 dB low**: the -10.3 offset also hit the catch; ignition clip not wired yet |
| Strike (engine group) | -15.2 | -15.2 | about -10 | 5.2 dB low (+5 now, not +3: the reference moved) |
| Factory idle+mining | -32.3 | -34.6 | -30 | A 2.3 low; **B moved only -0.7 instead of +3.9: offset looks not applied** |
| UI | no data | no data | -26 | unverified |
Next knobs: ignition and shift +3.4, strike +5.2 (separate), factory A +2.3 more, factory B +4.6 more (or find why snd_b_factory_db did nothing), gun clips for B: raise baked peak by about 2 dB if the volume is clamped at 1.0. Raid total is -21.6 (A) and -27.3 (B); after these fixes lift master by about 3 dB and re-measure; B's total is 4 dB under A at the same engine level, so check what A adds that B does not.

## Round 3 (logs 2026-12-02 00:27 A, 00:28 B), judged against the new ignition level (A -13.1, B -13.8; master +3 moved the whole scale)
Running -26.0 (target ignition-14: -27.1 / -27.8) +1.1 / +1.8 OK. Combat A -19.9 (target -21.1) +1.2 OK; B -21.4 (target -21.8) OK. Strike A -9.3 (target -11.1) +1.8 OK; **B -6.9 (target -11.8) +4.9 too loud**: B strike -4 dB. Factory A -27.7 (target -31.1) **+3.4 too loud**: A factory -3 dB; B -30.0 (target -31.8) +1.8 OK. UI still no data. Raid total -18.4 / -19.6, close enough. With these two small trims the mix matches the approved ladder within about 2 dB; lock it after UI is in the script.
