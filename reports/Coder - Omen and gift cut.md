# Coder 1 - Omen and gift cut + recode part 2 leftovers (Sat 5 Dec)
Branch `coder1/omen-gift-cut` from origin/main c01ab995. Not merged.

## 1. Omens and gifts cut (locked 12-04: nothing in their place)
- `Shift.cs`: the omen pool, omen offers (`pendingOffer`, `AnswerOffer`), the stage gifts (`Reward`, `RewardPool`, `picks`, `Pick`) are gone. `Modal` is only the engine-dark screen now.
- Stage end: no modal, no pause. It plays the stage sound, flashes "THE ENGINE WAKES - STAGE n" and the next stage starts.
- `Hud.cs`: the omen and gift panels are gone. `HudV1.cs`: the F12 omen line is gone.
- `BotPlayer.cs`: no more gift picks / offer answers.
- Omen multipliers removed from the drills, belts and ore field (`Deposit.cs`, `Machines2.cs`, `GameState.cs`) and `Omens.Clear()` from Bootstrap, FightGym, GymScene, TestMapsMenu, Restart. `FreshStatics` test helper updated.
- **Left on purpose (engine core, not touched):** `Omens` is now 4 constants (PayMult 1, BlastMult 1, RampMult 1, CeilingShift 0), read only by `EngineCore.cs` (39, 41, 645) and `GameState.CeilingMean`. Delete them when the engine core is recoded. `Shift.AddLuck` is telemetry only now (the ship still calls it); `luck_per_heat` knob kept.
- Tutorial: no step or line used omens or gifts, so nothing to remove there.

## 2. Co-op items (not engine core)
- **Place sound:** the sim's `Place` no longer calls `Sfx.Place()`; `Builder.OnCmd` plays it on any player's applied Place (view reaction).
- **Tutorial unlocks:** the "fill" check that moves step 2 (and so the unlocks/stock gift) runs in `Sim.Step` (`Tutorial.SimTick`), not in `TutorialHud.Update`. The unlock klink plays in the view (`TutorialHud`, from `Tutorial.Unlocked`).
- The omen/gift `Time.timeScale` modals are gone with the cut, so that audit row is closed.

## Checks
- Tests: all pass, 1 known skip (PlayerText_HasNoCasinoWords).
- Tutorial: done=True, all unlocks True (`2026-12-05_10-47_tutorial.txt`).
- Bot 20: ships 12, flameouts 0, meltdowns 0, place fails 0, stage 2 reached with no modal, raid held (golden 11-13 / 0-1 / 0 ✔) (`2026-12-05_10-47_bot20.txt`).

## Part 2 left
**Blocked on the smelter pick (engine core):** stage advance from ships (`Shift.Update`, frame rate); the engine sound cues in `CmdEngine`/`EngineCore`; the `Omens` constants and luck in the ship; the Report state pause.
**Not blocked, but not mine / needs a rule first:** host pause rule for `MarkUp` F9 and the Fight hit-stop; Coder 2's `Shoot`/`Strike` commands; Fight/Gleaner/Ruin sim at frame rate; mining surges spawned locally in the strike.
