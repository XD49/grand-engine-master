# Coder 2 - raider sim as plain data (week plan item 10)

Coder 2, Sat 5 Dec 2026. Branch `coder2/raider-sim` (rebased on main 41108734, with the omen cut). **Not merged.**

## What changed
- **The new `Raider.cs` holds the Siphon / Glowplug / Knocker brain and state as plain data:** position, timers, target, loot, aggro and gap-seek. `Raider.StepAll` steps every raider from `Sim.Step` (the host-authoritative step, the same place as the factory). There's no per-GameObject `Update` any more.
- **`Gleaner.cs` is now the view only.**
  - It draws the raider between its last two sim steps (`Sim.Alpha`).
  - It carries the collider the gun hits.
  - It plays the hit flash, the tell glow, the head glow, the sack, the lunge, the scuttle bob and the Knocker A animation.
  - Its old public fields became properties that forward to its `Raider`, so BotPlayer, Tutorial, HudV1, StrikeCall, Nest, Gasket, Director, HudFight and the tests compile unchanged.
- **The brain code moved over unchanged:** same rules and same knob reads (E1 hit-aggro and the group join, the E2 12 m rule, the Knocker tell and charge, the hunter pounce token, dashes and leaps, gap-seek, wall chewing, loot and flee).
- **The brain runs at 60 Hz inside each 20 Hz sim step** (knob `fight_raider_hz`, default 60 in code, no csv row). At plain 20 Hz every timer rounded up to the next 50 ms step, and a Siphon's strike cycle ran about 0.15 s slow. At 60 Hz the timings match the old per-frame brain.

## Shared-file hooks
- **Sim.cs:** one line in `Step()`, `Raider.StepAll(Dt);`, placed after `Tutorial.SimTick()`.
- **Nothing else shared.** Fight.cs (mine) also clears `Raider.All` in its reset.

## Checks (PC1, editor)
| Check | Result |
|---|---|
| Edit-mode tests | 49 passed, 1 skipped (same as main) |
| bot20 | 11 ships, 0 flameouts, 0 meltdowns, 0 place fails, raid held 13/13, 0 ore lost: golden |
| Melee check, Siphon at 6 m (3 runs) | hits at 1.23 / 3.6 / 5.99 s; main 1.25 / 3.57 / 5.98 s |
| Melee check, hunter | 18.8 at 0.81 s, then 9 every ~0.6 s (as expected) |
| Knocker shot at 6 m | tell, then charge 30, then smashes of 35 |
| Hit-aggro group | shoot 1 of 3 Siphons 25 m away: all 3 come in (25 to 13 m in 2.5 s); a 4th 25 m from the group doesn't. With no shot, none of them come. |
| Fight Gym, 300 mixed (100 of each kind, 25-45 m ahead) | **82 fps, avg 12.3 ms, p95 14.4 ms**; main 81 fps, p95 14.0 ms |
| Fight Gym, 150 mixed | 115 fps; main 112 fps |

**The frame rate is the same as main, which is expected.** The brain costs about 1.2 ms per sim step at 300 raiders (20 steps a second, so about 0.3 ms a frame). The rest of the frame is drawing 300 GameObjects with about 9 renderers each, plus the animated Knocker A. If we want more raiders later, the next win is instanced drawing like the swarm, now that the view is separate.

## Known differences / not checked
- **The view is up to one sim step (50 ms) behind the brain** (interpolation). The gun hits the view's collider, which is where the player sees the raider.
- **In the old Knocker charge tell the root turned to face the Driver.** Now the root and the body both face the Driver (the same look).
- **No human has played it yet.** The Fight Gym spawns and the 20 min bot are the only live checks.
- **The pounce token and the wall-chew counts in Fight.cs still key on the view (`Gleaner`).** That's fine for one host; for co-op they would key on the Raider.

## Files
- **New:** `Raider.cs`
- **Rewritten as the view:** `Gleaner.cs`
- **One line each:** `Sim.cs`, `Fight.cs`
