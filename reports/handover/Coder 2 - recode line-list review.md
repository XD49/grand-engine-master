# Coder 2 - recode line-list review

Coder 2, 2026-12-04. Reviewed `git diff 789d838 origin/coder1/third-person` (34777f4), limited to Fight.cs, Fronts.cs, Gleaner.cs and HudFight.cs. This was read only: nothing compiled, and nothing pushed to coder1/*. I read the API each hunk calls on third-person: `Building.Alive`/`Building.Live` (Grid.cs:82-84), `EngineDock : Building` (EngineDock.cs:14, registered at EngineCore.cs:434), `Chest.Steal`/`Drill.Steal`, `Views.Spawn(b, name, pos[, rot])` and the `GS` style pool (HudV1.cs:76).

**Verdict: all 33 hunks are OK.** Three lines the recode did not touch need a fix, listed under **WRONG** at the end. One of them is my own WreckMarker code, which the plain-data views step has now exposed.

## Fight.cs
| Line (third-person) | Change | Verdict |
|---|---|---|
| 116 `PlayerLook` | `On` becomes `IsoCamera.Third` | **OK.** A hunter now leads with the camera yaw whenever you're in third person, gun drawn or not. That's right now that third person is the main view. |
| 160 `Make` | `IsoCamera.Mode = Third`, `Blend = 1` | **OK.** The game starts in third person. `On` (the gun) still starts false. |
| 179-180 fight key | toggles only the gun; drawing in Build switches to Third | **OK** |
| 188 raid swoop | draws the gun; switches to Third only from Build | **OK** |
| 190-196 `look` / `armed` | the mouse-look follows Third (off during the Relic phase); aim, reload and fire need `armed` | **OK.** The gun can't fire while holstered, but the camera still turns. That matches "the fight key is only the gun". |
| 210-211 reload/fire | `look` becomes `armed` | **OK** |
| 399 `WaveTick` | `if (chew)` becomes `chew != null` | **OK.** The wave picked `chew` this frame, so it can't be stale. |
| 461 `WaveBreachTile` | `EngineCore` becomes `EngineDock` | **OK.** The engine's footprint is now the dock building. |
| 486 `ChewedNear` | `w == null` becomes `!Building.Live(w)` | **OK.** This is the right check: `chewers` keeps walls that may have gone to a ruin since. |
| 509 `StartTally` | `EngineCore` becomes `EngineDock` in the rBase count | **OK.** The count of buildings at raid start still leaves out the engine. |
| 554 `PickSide` | `if (c)` becomes `c != null` on `Chest.All` | **OK.** `Chest.All` holds only live chests. |
| 658 `ToEngine` | comment only | **OK** |
| 661-667 `Holster()` (new) | B to Build holsters the gun | **OK.** It mirrors `ToEngine`, and the telemetry tag "build" is separate. |
| 891 `WreckMarker.MarkAll` | `EngineCore` becomes `EngineDock` | **OK** |
| 946-948 `Wall.Make` | `new Wall {...}`, then `Views.Spawn<WallView>(w, "Wall", Grid.ToWorld(tile))` | **OK.** This is the plain-data shape: the sim part, then the view at the tile, as Chest/Lab do. WallView.Build is unchanged. |

## Fronts.cs
| Line | Change | Verdict |
|---|---|---|
| 147 `HoleNear` | `w == null` becomes `!Building.Live(w)` | **OK.** `holes` keeps walls that may have gone to a ruin. |

## Gleaner.cs
| Line | Change | Verdict |
|---|---|---|
| 34 `target` | `Component` becomes `object` | **OK.** The target is a Spill (MonoBehaviour) or a building (plain data). `(object)ahead != target` at 337 compares references, as before. |
| 222 drill bite | `bd != null` becomes `bd.Alive`, still `Cmds.DamageBuilding(bd.id, 1, Gleaner)` | **OK.** Damage still goes through the command, and `Alive` drops a drill that was removed since Think picked it. |
| 244-252 `Think` | `if (target)` becomes `target != null` (x4) | **OK.** `target` was set to null at the top of Think, so `!= null` means "picked this call". |
| 275-276 `TakeOne` | `.Alive` checks; `c.Steal()` / `d.Steal()` | **OK.** `Steal` is the host call that touches the sleepers, so it's better than `TakeAt` or `Dequeue`. |
| 315, 337-339, 574 | `EngineCore` becomes `EngineDock` (slide along the engine, a charge passing buildings, `Solid`) | **OK** |
| 535 `PickChew` | `chewTile != null` becomes `Building.Live(chewTile)` | **OK.** A Pending's `chew` can sit for seconds before the raider spawns. |
| 555 `PickChew` | `best ? best : t` becomes `best != null ? best : t` | **OK** |
| 591 `GapSeek` | `gapWall` becomes `Building.Live(gapWall)` | **OK** |

## HudFight.cs
| Line | Change | Verdict |
|---|---|---|
| 14, 30, 57, 68, 117 | `new GUIStyle(x) {..}` becomes `GS(x, ..)` | **OK.** Each GS call gets its own pooled style, set from `from`. The later edits (`st2.normal.textColor = FGold`, `ast.normal.textColor`) change only that copy. HudFight is part of the Hud partial class, so `GS` and the pool restart in OnGUI apply. |

## Checked as asked
- **Null checks on plain-data buildings.** Every reference held across frames (`chewers`, `holes`, `chewTile`, Pending `chew`, `gapWall` at 591, the drill/chest target) now uses `Live`/`Alive`. The exceptions are the three lines below. References fetched in the same frame (`Grid.At`, `Chest.All`, `Grid.all`) correctly use `!= null`.
- **Damage goes through `Cmds.DamageBuilding`.** Both raider bites do (drill 222, wall or building 348). There are no direct `.Damage(` calls left in the fight files.
- **WreckMarker follows the view.** It follows `Views.Get(b.id)`, and drops itself when `Grid.Get(b.id) != b`. The offset is wrong for some buildings (fix 3 below).
- **Raider targeting by sim ID.** Not yet: `target`, `chewTile` and `gapWall` are object references, now guarded by `Alive`. That is safe on one machine and matches the API doc ("keep holding references until day 10-11; new code holds ids"). For co-op the targets should become ids (`int targetId` + `Grid.Get`). I'd do that as its own small job, with the fight-sync work, not in this sign-off.

## WRONG: lines the recode didn't touch
1. **Gleaner.cs:583** `if (gapWall != null && !gapWall.wrecked)`. This should be `Building.Live(gapWall) && !gapWall.wrecked`. Line 591 got `Live`, but this one, the stage-3 "keep chewing the gap wall" step, didn't. When the wall a raider chews goes to a ruin, `wrecked` stays false and the reference is non-null, so the raider keeps walking at a removed wall's Centre and never goes back to gap-seek.
2. **Fight.cs:475** `ChewCount`: `if (w == null || ...)` should be `if (!Building.Live(w) || ...)`. The effect is small: a removed wall still counts its chewers for 1.5 s, which can turn a newcomer away to a "full" tile that is already gone. But it should match `ChewedNear`.
3. **Fight.cs:925 `WreckMarker.At()`** (my code). It returns `b.Centre + (view.position - Grid.ToWorld(b.origin))`, which assumes every view sits at its origin tile. The drill view is spawned at `d.Centre + up*0.5` (Deposit.cs:415) and the splitter's at half a tile (Deposit.cs:237), so their marker is shifted by the Centre offset again, half a tile on a 2x2 drill. The fix is to follow the view directly: `v ? new Vector3(v.transform.position.x, 0f, v.transform.position.z) : b.Centre`. That holds for every view, as long as views spawn at their building's centre or origin tile; for 1x1 buildings those are the same.

I can make all three fixes on a coder2 branch cut from main. They are one line each, in my own files. Say the word.
