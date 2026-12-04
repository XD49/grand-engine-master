# Office Coder - co-op-ready audit (office brief 12e item 1), 2026-12-04

Branch `coder1/recode-signoff`, cut from `coder1/third-person` 34777f4d. That branch holds the sim-split code plus third person; sim-split's only later commit is a doc note.
**The rule:** player input or a view may read sim state and give local feedback, but it changes the sim only by sending a `Cmd`. The sim applies the queue in `Sim.Step` on the host.

**How it was found:** a read of every input/view script (Builder, Hud*, EngineView/RevGauge/LeverStand, Tutorial, Engineer, Fight, StrikeCall, IsoCamera, Shift, MarkUp, TuningPanel), plus the new replay test (item 2). The replay test found two leaks the read could not: the sim playing sounds, and the carry built into the backpack view.

## Already clean

- **Building:** Builder only checks and sends (Place, Remove, Rotate, Rebuild, ClearRuin, Click).
- **Windows:** the item windows send Put/Take/Collect/SetFilter/SetLimit/SetRecipe/Craft/CraftCancel/Trash/Research. The trees send EngineNode/BuyRelic.
- **Engine keys:** ignite, ship, vent, socket, close report and fire arm are sent from Engineer and Hud. The rev game is local (EngineView) and sends only `Shift`.
- **Every CmdKind has a sender.**

## Fixed (my files)

| file:line | before | after |
|---|---|---|
| HudBuilding.cs:155 | the engine window wrote `e.OreOff[t]` | sends `SetFilter` on the engine dock id; Cmd.cs:134 applies it (engine_filter is logged there) |
| HudBuilding.cs:163 | the engine window wrote `e.CoalLimit` | `Cmds.SetLimit(e.id, v)`; CmdItems.cs:147 applies it for the engine dock (-1 = full) |
| HudBuilding.cs:173 | the drill window did `en.Add(d.buffer.Dequeue())` | `Cmds.TakeOut(d.id, null, n, Via.Window)`; ApplyTake already took from drills; drill_take is logged there |
| Hud.cs:31, EngineCore.cs:237 | the quota (`Shift.Shipped`) counted only because the HUD wired `OnBar`; a host with no HUD never counted it | EngineCore counts it in the sim; the HUD keeps only its float text |
| HudWindows.cs:37, Sim.cs:46 | `Craft.Tick` / `Tech.Tick(Time.deltaTime)` ran in `Hud.Update` | they run in `Sim.Step` with the sim's Dt; the research banner is `Sim.Researched` (set, not added: no domain reload) |
| Engineer.cs:349, CmdItems.cs (ApplyPickUp) | `Add(pile.TakeOne())` straight from the spill pile | new `CmdKind.PickUp`: the host finds the nearest pile within reach of that player |
| Engineer.cs:401, CmdItems.cs (ApplyMine) | hand mining added the ore, the tutorial event and the charge roll locally | new `CmdKind.Mine` (tile = vein, a = ore won). The strike rhythm stays local, like Shift; the host checks the vein, the reach and the tutorial gate, adds the ore and rolls the charge |
| Engineer.cs Add/RemoveAt/RemoveTop | the carry list and the backpack cubes changed together (create/Destroy inside the sim's Put/Take) | the carry is sim data; `LateUpdate` redraws the cubes when it changed (at most the 18 shown) |
| Sfx.cs:19 | the sim's Place called `Sfx.Place()`; outside Play mode that threw (DontDestroyOnLoad) | Sfx does nothing outside Play mode. **Still open:** the sim calling sounds at all (see below) |

New enum values go at the end (`PickUp`, `Mine`), so the existing byte values don't move.

## Still not a command (open)

| where | what | why not fixed today |
|---|---|---|
| Hud.cs:174-175, 184; BotPlayer.cs:73-74 | omen accept/refuse (`sh.AnswerOffer`), stage gift (`sh.Pick`): Catalysts, quota, Omens, Stock, Integrity | These modals pause with `Time.timeScale = 0`, so `Sim.Step` doesn't run and a queued Cmd would never apply. It needs a host pause rule first (the sim applies commands while paused, or the pause becomes sim state). Then `AnswerOmen` / `PickReward` |
| Hud.cs:192, Shift.cs:132, Layout.cs:789 (F10/F11) | `Shift.Restart()` wipes the world | the same pause; it should be a host-only `Restart` |
| Tutorial.cs:201-205, 258-264 | `Unlocks()` / `Give()` write `Tech.Unlocked` and Stock from `TutorialHud.Update` | it should run sim-side from applied results. `Mine` and `PickUp` now fire `mined` / `pickup` from the sim, which is a start |
| Shift.cs:100,146; MarkUp.cs:60,81; Fight.cs:706,713 | `Time.timeScale` for modals, the F9 note and hit-stop | a client must not pause or slow the host: host-only pause, view-only hit-stop |
| Cmd.cs Place (`Sfx.Place`), CmdEngine/EngineCore cues | the sim plays sounds | they should be view reactions to `Cmds.OnResult` / sim events |
| Engineer.cs:131, 32-52, 98-116 | hp regen, down (the carry spills), respawn | host-owned player state, not a Cmd. Needs the per-player engineer map (`Cmds.Who`) |
| Spill, Surges | spill piles are GameObjects with no sim id; mining surges roll and spawn locally inside the strike | `PickUp` finds the pile by position for now; spills need sim ids |

**Coder 2's files (option a, listed only):**

| file:line | what | suggested |
|---|---|---|
| Fight.cs:210 → 759 | `ShootFromCamera` → `g.Hit(dmg, dir)`: raider hp, kill, loot, strike charge | new `Shoot` (origin, dir; the host raycasts) |
| Fight.cs:763 | `n.Hit(dmg, true)`: nest hp, bounty, Fronts.NestCleared | the same `Shoot` |
| Fight.cs:29-36, 208 | `Ammo--`, `ReloadT` | per-player gun state, checked inside `Shoot` |
| Fight.cs:177-187 | `On = !On`, the view, `Builder.I.on` | local per player; the host needs a per-player `On` for raider targeting |
| StrikeCall.cs:93-104, 131→149, 227-232 | Q/E power stroke: `Stored.RemoveAt`, bolt damage | new `Strike` (pos, grade): the rev stays local, like Shift |
| BotPlayer.cs:1029, 1100, 1134 | `Fight.BotFire`, `StrikeCall.Call` | the same `Shoot` / `Strike` |

**Out of scope, noted:** `Fight.Update` runs the raid sim (Director, waves, breach, spawns) at frame rate, and so do Gleaner AI and `Ruin.Update`. None of that is input, but it is sim work outside `Sim.Step`.
