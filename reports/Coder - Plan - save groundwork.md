# Coder plan: save groundwork (free lane, waiting for approval)

Status: **a proposal only; nothing is built.** It is free-lane work: it never jumps ahead of Milestone 1 loop work.
Why: the game is one long world ([[one-long-world]]), but today closing the game loses everything. Only the run tree's cores and relics persist, in PlayerPrefs. Saving is the biggest technical gap from my state report.

## What a save has to hold (today's build)
| Part | Where it lives now | Size |
|---|---|---|
| **World seed** and vein positions | `Bootstrap.Build`: `Random.InitState(TickCount)`, so veins move every start | 1 number + about 30 veins |
| **Buildings** | the `Factory` grid: kind, origin, dir, hp, wrecked, plus contents (belt items, chest stock, drill buffer, inserter hand, assembler recipe, lab parts) | about 50–300 records |
| **Engine** | `EngineCore`: hopper and tray contents, smelt queue, integrity, cold timer, fire tier, open sides | small |
| **Progress** | `Shift` (stage, quota, shipped), `Tech.Done` plus the active research and queue, `EngineTree` (level, XP, nodes), `GameState` statics (embers, charges and so on) | small |
| **Fight** | `Fight` (Attention, next raid time, breach charges and cooldown), `StrikeCall.Stored` | small |
| **Player** | position, carry, HP, quickbar | small |
| **Not saved** | Gleaners on the field, spills and burns in progress. Saving waits until the engine is idle and no raid is live (as Factorio autosaves between ticks; for us, between events). | |

## Options
- **A. One JSON snapshot (recommended).**
  - Every system writes and reads its own small `[Serializable]` record into one `SaveData` file under `Application.persistentDataPath/saves/`.
  - Autosave every 3 minutes when it is safe, and on quit. Manual save is F5, load is F9 (F9 is the feeling marker today: pick another key).
  - **Pros:** simple, readable, easy to diff in bug reports.
  - **Cons:** each new system must add its record (a test catches a missed one).
- **B. Seed plus an event log replay.** Tiny files, but every rule change breaks old saves, and loading gets slower the longer the world lives. Not for a long world.
- **C. Unity's scene serialization.** It doesn't fit: the world is built in code, not as scene objects.

## Groundwork steps (if approved, about 1–1.5 days, in this order)
1. **Seeded world:** one saved seed drives the vein layout. The same seed gives the same map. This also helps bot runs, which become repeatable. *(Small, useful even without saving.)*
2. **The `SaveData` records** plus a round-trip test: save, rebuild the world, load, save again; the two files must match.
3. **Save and load** for progress, engine, fight and player.
4. **Buildings and their contents.**
5. **Autosave** at safe moments, plus a "saved" toast. The format has a version number, so old saves warn instead of crashing.

## What it does not touch
No rules, numbers or feel change. Bot runs and Milestone 1 builds keep working without a save file.

## Decision for the director
Approve option A as free-lane work after Build A? Or wait until Milestone 1 is done?
