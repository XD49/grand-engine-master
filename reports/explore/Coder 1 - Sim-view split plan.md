# Coder 1: sim/view split plan (rebuild step 1)
Coder 1, 2026-12-03. This is the plan only; nothing is ported until the director approves it. Decision: Studio - Locked.md, row "world-rebuild-first" (c49cef3).
**Goal:** the home factory runs as plain C# data on a fixed tick, and GameObjects only draw it. Same 240 m map, same gameplay, same numbers as step 0 ("Coder 1 - Golden numbers.md").

## The shape (one paragraph)
**The building classes keep their names** (Drill, Smelter, Chest, Wall, Inserter, BeltTile, ...), but they become plain C# classes, not MonoBehaviours. Each class keeps its rules (Tick, CanTake, Take, Push, Drain), and its look moves into a small view class next to it.
- **Grid** keeps `Grid.At`, `Grid.all` and `Grid.Free`, keyed by 64 m zone underneath.
- **The sim ticks at a fixed 20 Hz**, from an accumulator in one driver. Player actions reach it only as commands, and every entity has a stable ID (co-op ready, see below).
- **Belts:** straight runs of belt tiles join into one belt line with a gap list. `BeltTile` stays as a thin per-tile handle (origin, dir, a line and an offset), so code that asks "is this a belt" still works.
- **The engine stays a MonoBehaviour.** Its trays and bar shelf are a sim "dock" that inserters talk to.

Keeping the names means most callers (BotPlayer, Gleaner, HUD) only lose their Unity-object calls (`if (b)`, `.gameObject`, `transform`), not their logic.

## Co-op ready (Studio - Locked.md row "coop-plan", 9d9af03)
The host runs the sim (host-authoritative); there's no lockstep. This replaces my earlier "no multiplayer, no determinism" line. We still don't need determinism: the host is the only one who simulates. No networking code is written in step 1. These rules are built in from day 1:
- **One command path.** Every player action goes into the sim as a small command record (`Cmd`) in one queue, and the sim applies them at the start of each tick:
  - build, remove, rotate
  - set filter or limit
  - insert into or take from a building
  - research
  - load the engine, ship
  - breach
  The HUD, the Builder, the Engineer and the tutorial never change a sim object directly. Later, a client sends the same records over the network.
- **Stable IDs.** Every building, belt line, item stack and the engine dock gets an `int` ID from the sim, never a GameObject reference. Views, Fight and the HUD look buildings up by ID. Saves (later) and network messages use the same IDs.
- **Only the sim writes world state.** Views read only, and a view destroyed or missing changes nothing.
- **The rev game stays local and real-time.** The engine is split in two:
  - The local part (gauge, needle, voice, F camera, shift timing) runs on the player's PC at frame rate.
  - When a shift or ship ends, it sends one `Cmd` with the result (grade, rpm, load). The sim checks the result (in range, engine in the right state) and applies it: heat, bars, luck.
  - Today the engine writes these straight into GameState. That changes to the command.
- **The bot becomes a "client".** BotPlayer goes through the same command path, so every bot run also tests the path a remote player will use.

**Extra cost: +5 days (about 1 week), as the Lead guessed:**
- 2 days for the command path and IDs (day 1-2 work, before the buildings)
- 2 days to split the engine into local rev + result command
- 1 day for moving the Builder, HUD, tutorial and bot onto commands

Step 1 becomes **20 working days (4 weeks)**. Coder 2's part grows by about a day: raider damage to buildings goes through a `Cmd` too (`DamageBuilding(id, amount, source)`). Raiders run on the host, so it's a host-side call, but it keeps one path.

## What full 2-4 player co-op costs later (not now)
On top of this rebuild, after save/load and the seed world (both are needed first: join = send the host's save).

| Part | Who | Cost |
|---|---|---|
| Network layer, host/join, lobby + relay (no port forwarding) | Coder 1 | 1.5-2 wk |
| Sim to clients: each client gets a snapshot of its nearby zones on entering, then per-tick changes by ID. Belt lines are small (a gap list), so the bandwidth is low | Coder 1 | 2-3 wk |
| Players: movement sync and smoothing, per-player hands and inventory, interactions as commands | Coder 1 | 1-1.5 wk |
| Engine for a non-host player: local rev timing, host checks the result, two players at one engine (who holds the lever) | Coder 1 | 1 wk |
| Fight sync: raiders run on the host and are sent as snapshots. Shots are claimed by the client and checked by the host (so aiming feels instant). The raid size grows with the player count | **Coder 2** | 3-4 wk |
| Join mid-game, drop and rejoin (no host migration: the host leaves = the session ends) | Coder 1 | 1 wk |
| Two-PC testing with fake lag, which runs alongside everything else | both | +1-2 wk |
| **Total** | | **Coder 1 ~8-10 wk, Coder 2 ~3-4 wk alongside** |

**Which network library:**
- **Netcode for GameObjects (NGO) + Unity Relay + Lobby: my pick.** It's Unity's own and fits host-authoritative. We'd use it for players and raiders (NetworkObjects), but not for the factory: the sim is sent as our own compact messages (NGO custom messages), because thousands of buildings as NetworkObjects would be too heavy. Relay/Lobby are pay-as-you-go above a free tier.
- **If we ship on Steam:** Steam's lobby and relay (free) as the NGO transport instead of Unity Relay. Same game code, a different transport. The director picks the store later; nothing in step 1 depends on it.
- **FishNet or Mirror:** free and also fine for host-authoritative, with no clear win for us over NGO.
- **Netcode for Entities:** no. It needs Unity ECS, a rewrite of everything.

## Third person as the main view (Locked row "main-pov-3rd", fe7dc78)
**Today:**
- Iso is the default view. Third person exists only as "fight mode" (`Fight.On`, in Coder 2's Fight.cs).
- It has its own Yaw/Pitch, a locked cursor, and Q/E as stroke keys.
- `Fight.On` is read in 42 places across 18 files, so "third person" and "fighting" are the same switch today.

**What changes:**
- **Camera.** Third person (over the shoulder, the current fight camera) becomes the default. One key (**B**, build) switches into iso build mode and back. Opening the build menu also switches to iso. Leaving build mode (B, Esc or right-click with nothing held) glides back behind the player.
  - New: one `ViewMode { Third, Build }` owned by the camera, separate from `Fight.On`. Fight then only means "gun out / strokes armed", not "which camera".
- **Movement.** Already camera-relative (`Engineer.Move` uses the active yaw), so walking needs no new work.
- **Interaction from third person:**
  - **E** (take, insert, open, pull the lever) and **Q** (load and the rev game at the engine) act on the nearest thing in front of the player, inside reach, with an on-screen prompt.
  - No mouse hover is needed. HudAlt's building info follows that same target.
  - Q/E stroke keys clash with this. Fix: strokes only while the gun is out (right mouse held, or a draw key). That's Coder 2's call.
- **F rev view.** No change. FCamCut already glides in from any camera and back to the one you came from.
- **Building.** In build mode, the Builder works as today: the mouse on the ground, ghosts, drag lines. Placing doesn't depend on the view, because every place, remove and rotate is a `Cmd` (the co-op rules above). So no sim work is lost.

**Tutorial and bots:**
- **Tutorial:** the step texts and hints change ("press B to build", "walk up to the engine and press Q"). The step order stays the same, plus one new step, "switch to build mode". `tools/bot/tutorial.cs` gets that step and still has to show `done=True`.
- **Bot:** today it aims with a fake mouse on the ground (`In.FakeMouseWorld`).
  - It switches into build mode before each placement and back after.
  - It uses the "nearest thing in front" target for E/Q, which means a turn-to-face step before each use.
  - The golden numbers then get re-taken once after this change. It changes timing (switching, turning), so a bot run with third person won't match the old range exactly.

**Cost:** about **6-8 days** for Coder 1, plus **2-3 days** for Coder 2.
| Part | Days |
|---|---|
| ViewMode split from `Fight.On` | 1.5 |
| The B switch with a glide | 0.5 |
| Interact target + prompt, E/Q from third person | 2 |
| HudAlt and windows on the target | 1 |
| Tutorial steps and texts | 1 |
| Bot changes + re-taking the golden numbers | 1-1.5 |
| Polish | 0.5 |
| **Coder 2:** fight mode becomes "gun out", the Q/E stroke-key rule, and the fight HUD and camera hand-off | 2-3 |

**When: right after the rebuild, as the first Milestone 1 item. Not inside it.**
- The rebuild's merge check only works if the gameplay is unchanged. Changing the camera, the keys, the tutorial and the bot at the same time would move every golden number, and a sim bug could hide behind a control change.
- It touches Builder, Engineer, HudAlt and the tutorial: the same files I'm porting. Done alongside, in main, it would clash at the merge.
- Nothing is lost by waiting: the rebuild's command path already makes actions independent of the camera.
- **One thing does go into the rebuild now:** the new interaction code takes "which building" as a sim ID, not a mouse hit. That's already the rule, so no extra days.

## Day by day (15 working days = 3 weeks, before the co-op rules: +5 days, 20 in total)
| Day | Work |
|---|---|
| 1 | Sim core: `Sim` driver (20 Hz accumulator, tick counter, a sleep list), the plain `Building` base **with stable IDs**, Grid on top of it, and a view registry (spawn/despawn view per building, looked up by ID) |
| +1, +2 | **Co-op:** the command queue and the `Cmd` records, applied at the start of each tick; the ID registry |
| 2 | Chest, Rack and Wall, plus Inserter (all its pick rules), each as data + view |
| 3 | Deposit, Drill, Smelter, Forge, Assembler and Lab as data + view; surges and spills still fire from the drill |
| 4-6 | **Belt lines**: gap list, corners, side-loads, joining and cutting lines on build/remove/rotate, inserters picking from a line, Splitter, Crossing, ComboArm |
| 7 | Item drawing: items drawn from the gap lists in one instanced draw per ore type, moved smoothly between ticks; no GameObject per item |
| 8 | Sleep and wake: machines and inserters sleep when blocked or empty and a neighbour wakes them; full or empty lines stop costing anything |
| 9 | Engine dock (trays, shelf) and `Power.At` per building. **The API freezes here** and Coder 2 starts |
| +3, +4 | **Co-op:** the engine split into local rev + a shift/ship result command checked by the sim |
| 10 (+5) | Builder (ghosts, place, rotate, remove), Ruin/wreck/repair, the HUD windows (HudBuilding, HudAlt, HudWindows), the tutorial hooks, **all as commands** |
| 11 | BotPlayer (45 building references), Telemetry, the editor tests (IntegrityZero and the rest) |
| 12 | Merge in Coder 2's Fight part, then the first full golden check |
| 13 | Fix whatever the golden check shows |
| 14 | Speed pass: a 1,000-belt / 200-machine stress map vs today, frame time with the profiler |
| 15 | Spare day, then the director plays it |

## Keeping the live game playable meanwhile
- **A second folder, not a branch switch here.** The work goes in a git worktree, `D:/Game Dev/GE-rebuild`, on the branch `coder1/sim-split`, opened in a **second Unity editor** (the same Unity 6000.6.10f1).
  - This checkout and its editor stay on today's game untouched, for you, Art, Sound and the director's playtests.
  - Nothing switches branches in this checkout.
  - The first open of the second editor rebuilds its Library, which takes about 20-40 minutes once. There's 143 GB free on D:.
- **You commit on that branch, as now.** I only tell you the paths. I don't touch `GrandEngine/Assets` in this checkout during the rebuild, except for hotfixes you ask for.
- **Unity safety:**
  - Two editors must never open the same folder.
  - The `unity` CLI picks the editor by the folder you run it from, so I always `cd` into the right one.
  - .meta files: new scripts get new GUIDs in the worktree only. Deleted MonoBehaviours would break the scenes if a scene still references them. Today the factory buildings are made in code (`Make`), not saved in scenes, so I expect no scene edits. I check with a GUID search before merging.
- **Freeze:** no new factory features in either folder until the merge (as locked). Knob changes in knobs.csv are fine. I copy them across before the merge.
- **If it goes wrong:** the branch is thrown away and main is unchanged.

## Coder 2's part (Fight reads and damages sim buildings)
Starts on **day 9 (+4 = working day 13)**, when the API freezes. About 3-5 days on their branch, from my branch, including the `DamageBuilding` command.
- Because the names stay, `b is Drill dr`, `Grid.At(...)`, `Grid.all`, `.Damage()`, `.wrecked`, `.Centre` and `.origin` all keep working.
- What they change:
  - **Gleaner.cs:** Unity null checks (`bd && ...` → `bd != null && ...`) and the drill bite target.
  - **Fight.cs:** `chewers`/`WreckMarker` keyed by building (fine as is). WreckMarker's pin follows the building's view, not its transform. `rBase` counting.
  - **Gasket.cs:** wall placement goes through the new `Wall` data plus its view.
  - **Fight.cs `class Wall` (Lead, 2026-12-03, rebuild day 2):** move the Wall visuals (Make's block and cap, WallFade, the Wall camera layer) into a `WallView`; Wall has no sim state today. Coder 1 left it untouched because Fight.cs is Coder 2's file.
- Every other fight file is untouched. I list every changed signature in `reports/explore/Coder 1 - Sim API for Coder 2.md` on that day.
- **Order:** I merge their commit into my branch on day 12 (+5), then the golden check covers both.

## The merge check (against step 0)
The branch merges only when all of these pass, run in the worktree editor:
1. **Editor tests:** all pass (31 + 1 skipped today, plus the new sim tests: a belt-line join/cut test and a sleep/wake test).
2. **Factory bench** (`./tools/bot/run.sh bench`): every number within the tolerance in the golden numbers report. The sim ticks at 20 Hz instead of 60, so tiny timing steps move the numbers a little. That's why there are tolerances, not exact matches.
3. **Tutorial:** `done=True`, steps 1..12 in order, all unlocks True.
4. **Bot 20 at seed 2, three runs:** every summary number inside the golden range (bars forged, shipped, burns, first raid minute, built list, place fails 0, teleports 0).
5. **Bot 60 on PC1:** inside the golden range for stage, research count and raids held/lost.
6. **Telemetry:** the same event types, with counts per run inside the golden range.
7. **Frame time:** never worse than today on the same bot run; the stress map is better.
8. **The director plays 15 minutes** and feels no difference, except that the factory runs smoother.

## Risks
| Risk | What I do about it |
|---|---|
| Belt lines are the hardest part (corners, side-loads, splitters, crossings, inserters picking mid-line) | Three days for it, and its own tests; the bench chains cover each case |
| Hidden Unity-object code (`if (b)`, `Destroy(b.gameObject)`, `GetComponent<Building>`, raycasts that hit building colliders) | Search for all of them on day 1. Clicks on buildings go by tile (`Grid.At(ToTile(hit))`), not by collider |
| The 20 Hz tick feels steppy (items, inserter arms) | The views move smoothly between ticks. If it still shows, the tick goes to 30 Hz (one constant) |
| Numbers drift from golden | Fixed-seed bench and bot runs, run every day from day 6, not only at the end |
| Coder 2 is busy with the fight | Their part is small and starts on a fixed day; if they're late, I make the Gleaner changes and they review |
| Fixes land in main while I'm on the branch | Freeze rule. Any hotfix in main is merged into the branch the same day |
| Second editor + Library rebuild costs disk and time | One-off, about 30 min; 143 GB free on D: |
| 4 weeks becomes 5 | Day 15 (+5) is the buffer; I report every 5 working days against this table |
