# Coder 1 - A1: the needle starts at the heat, cools off the gas, stalls at 0 (Sat 5 Dec)
Branch `coder1/a1-rev-cool` from main 9ee68380 (worktree GE-c5). Not merged.

## What changed
- **Start:** F starts the needle at `HeatRpm(heat)` with no clamp. A cold start begins at heat 0, which is 0 rpm. A warm engine starts at its carried heat, as before.
- **Below the idle mark:** the needle can now sit below the gauge's idle mark, down to 0 rpm (`EngineCore.MinRev`, x about -0.11). The gauge arc and the "0" number extend to show it. The pistons slow to a stop there (`FCamCut.NeedleSpin`).
- **Idle cool:** burning with no Q cools the heat at `burn_idle_cool` (new knob, 0.5 heat/s: base 30 to 0 in about 60 s). Off the gas, the needle falls back onto the heat's rpm and rides it down. The pistons follow the needle.
- **Stall:** at heat 0 with no gas for `burn_stall_s` (new knob, 4 s), the engine stalls. The fuel, ore and charges stay in, there is a flash, and you hold F to restart. Holding Q keeps it alive. A cold start that isn't revved stalls after 4 s; the hand crank (A2) replaces that start later.
- **Idle:** `idle_rpm` 750 -> 700 (the knob, the code default and the Tuning panel).
- **Gauge after a run:** the gauge stays up after a ship or a stall while the engineer is at the engine and H > 0. The needle follows H as it cools (`EngineCore.GaugeRev`).

## Checks
- Editor tests: all pass (1 skip). `ReplayTests` lit a cold engine with no view (so no gas) and now stalls it after 4 s. The test pins `burn_stall_s` 999, the same way it already pins `field_shape`.
- Scripted play (GE-c5, fake keys):
  - Cold start: rev -0.115, 0 rpm.
  - 5 s with no gas: stalled, fuel kept.
  - Restart, 3 shifts to heat 50, off the gas: needle 983 rpm.
  - Cooling (knob x10 for the test): 843 / 703 / 471 / 238 rpm, matching the heat.
  - Ship: the gauge stays up and falls with H (1031 -> 951 rpm in 6 s).
- Tutorial: PASS (`reports/playtest/2026-12-05_12-32_tutorial`).
- Bot 20: golden OK. Ships 11, flameouts 0, meltdowns 0, stalls 0, integrity 100 (`reports/playtest/2026-12-05_12-32_bot20`).

## Not checked / open
- The engine voice still clamps at the idle mark (`EngineVoice` x = Clamp01(Rev)), so below 700 rpm the sound doesn't drop further. Say if it should.
- The first replay-test run once failed on a destroyed AudioSource (left over from play mode). It didn't happen again after a recompile.
