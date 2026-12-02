# LoudLog re-run after Sound round 3 trims (Coder, 2026-12-02 23:20)

Logs: _coder_loudness_round3_A.csv / _B.csv (new mix on). Numbers are the power mean per phase (dBFS), the same method for the old logs (2026-12-02 00:27 A, 00:28 B), so compare the deltas, not Sound's own table.

| check | old | now | delta | expected |
|---|---|---|---|---|
| A factory (idle) | -30.4 | -33.2 | -2.8 | -3 OK |
| B factory (idle) | -30.4 | -31.3 | -0.9 | kept OK |
| A strike (engine) | -12.5 | -12.5 | 0 | kept OK |
| B strike (engine) | -12.5 | -16.1 | -3.6 | -4 OK |
| A / B combat (raid) | -21.7 / -22.6 | -20.6 / -21.7 | +1 | kept (about 1 dB run noise) |
| A / B running engine | -26.2 / -26.2 | -16.1 / -16.2 | **+10** | NEW: louder |
| UI | no data | no data | | still not in the script |

- The running engine voice is now about 10 dB over the ladder (target about -27). This is not the round 3 trims: since 2fde151 (22:12) the voice follows the rev needle, and the script holds gas through 1.6 s revs, so it sits near the top. Sound should judge it (by ear, or a new snd_new_engine_run_db value).
- Fix in LoudLog.cs: the script's ignition put no ore in the load, so the tier-0 rule ("add ore to ignite") stopped the engine lighting. It now adds 4 iron ore, and logs a warning if the engine still doesn't light.
