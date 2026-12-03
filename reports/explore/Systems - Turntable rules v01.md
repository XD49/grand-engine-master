# Turntable rules v01: the only item mover (Systems, explore)
office-Systems, 2026-12-04. **PROPOSED.**
- **Director (12-04):** the Turntable replaces the inserter outright. Options A–D are dropped.
- **Name and look come from GM:** "Turntable" (PROPOSED), a closed 6-spoke ring, never 4 arms (that's the Turn emblem).
- **Code read:** `coder1/sim-split` 51149aa. No code is changed by this note.

## 1. Footprint and neighbours: 1×1, rims mesh like gears
- **Base:** one tile. It grabs from the tile behind it and drops on a neighbouring tile (§3). The sim shape is the same as today's inserter (`Back` → `Front`, adjacent tiles).
- **The collision problem:** a ring big enough to reach neighbouring tile centres (radius 1 tile) sweeps straight through the hub of the turntable next to it.
  - That happens in every row along a belt, which is the most common layout.
  - Staggering ring heights doesn't fix it, because the ring still passes the neighbour's hub post.
  - A "no two side by side" rule would kill tight layouts.
- **Systems' call: keep the rim inside its own tile and let the tongs reach out.**
  - The ring's rim has a radius of ~0.45 tile.
  - A tong reaches out on a short hinged finger **only at the grab and drop stations**, to the neighbour tile's centre, then folds back. That is the overhang.
  - Two turntables side by side then have rims 0.1 tile apart, with the tongs as teeth, so **they mesh like gears**.
  - Diagonal neighbours (1.41 apart) never touch.
- **Sync (needed for the mesh):**
  - All turntables share one global angle from the sim clock. That's deterministic, so it's safe for host-authoritative co-op.
  - The spin direction alternates in a checkerboard: (x+y) even turns clockwise, odd turns anticlockwise.
  - Odd tiles' sockets are offset by 30°.
  - The fixed 6 sockets keep the mesh true whatever the tong count.
  - This forces **one global speed and tong count** (research, §2), which is how today's inserter speed already works (`Tech.InserterMult`).
- **Tightest legal layout:** a turntable on every tile of a row, with no gaps.

```
  B B B B B B    B = belt (the turntables grab from it)
  T T T T T T    T = turntables, each one meshing with its neighbours (alternate ones turn the other way)
  M M M M M M    M = machines (180° drops)
```

  Corners work too: a turntable at a row's end can drop 90° into the side tile.
- **No placement rule is needed.** Any tile is legal, as today.

**Gear-sync check (added 12-04, for GM's look; tile = 1 m, hub ~1.22 m): it works as a rule.**
- **Odd chains can't happen.** Real gears jam in an odd loop (three meshing gears in a triangle can't turn). Here the spin direction is fixed by the tile's checkerboard colour, not passed along the chain. Side-by-side tiles are always opposite colours, so every row, L, 2×2 block or closed loop locks. That holds for any length, any shape, in any build order.
- **Adding or removing a turntable never flips its neighbours.** Each one already knows its own direction and phase from its tile and the global clock.
- **Mixed tong counts lock too.** The sockets are fixed (6 at 60°, odd tiles +30°), and empty sockets just pass empty.
- **Speed is global** (research), so every ring changes speed together and stays meshed.
- **The one thing that has to give: the closed rim is at most 1 m across** (radius ≤ 0.5 m; 0.45 m proposed).
  - Two closed rims of radius 1 m, 1 m apart, cross each other at all times, whatever the phase. Only open things (tongs and fingers) can pass between each other.
  - So the overhang onto the neighbouring tiles is the tongs and fingers, never the rim.
  - Diagonal neighbours (1.41 m apart, same direction) have ≥ 0.3 m between tongs, if the tong head is ≤ 0.25 m wide.

## 2. Tong tiers on the 6-socket ring
**Rate:** seconds per item = turn time ÷ tongs. A tong only grabs as it passes the back station, so grabs land every turn ÷ tongs. Each tong holds 1 item; "2+ items at once" is just what the ring shows.

| Tier | How you get it | Tongs (sockets) | Turn | Seconds per item | Today's inserter |
|---|---|---|---|---|---|
| Crude | start (hand-made, as today) | 2 (0, 3) | 3.6 s | **1.8** | crude, half speed: 1.8 |
| Basic | node `inserters` → rename **"Oiled bearings"** (60) | 2 | 1.8 s | **0.9** | 0.9 |
| Third tong | **new node** (~400, needs Automation) | 3 (0, 2, 4) | 1.8 s | **0.6** | none |
| Full ring | node `fasthands` (1200) → **"Full ring"** | 6 | 1.8 s | **0.3** | 0.64 (×1.4) |

- **The first hour is unchanged:** crude and basic give the same seconds per item as today. Fast hands still gives the combo arm its ×1.4.
- **Belt cap:** `turntable_rate_cap` = belt lane rate.
  - A full belt carries 2.2 tiles/s ÷ 0.34 gap = **~6.5 items/s** (crude belt ~3.2/s). The full ring moves 3.3/s.
  - **So the cap never binds in today's build.** It stays as a guard for later speed buffs.
- **⚠ Balance flag:** the full ring is ~2× today's top inserter rate. Machines are normally the bottleneck, but bot `factory_bench` should confirm before the director signs.

## 3. Drops, filters, reach and the 2×2
- **Drops:** it always grabs from the back. It drops at the **front (180°)** or **left/right (90°)**, chosen when placing (R rotates, a second key picks the side).
  - The rate is the same either way; only how long one item rides changes (up to ¾ of a turn on the long way round).
  - A turntable never grabs from or drops into another turntable, as with today's inserter.
- **Filters:** they carry over as today (`SetFilter`, lit kinds only). One filter per turntable, shared by all its tongs.
- **Long reach:** **no.** A finger longer than one tile would cross the neighbours' fingers and break the 1×1 grid. Use a belt instead.
- **The 2×2 bulk tier: gone.** The full ring already moves half a belt's worth. Two turntables side by side do the rest, and keeping one size keeps the mesh simple.
- **Combo arm:** it isn't an inserter in play (it's the Q-fired helper), so it stays unless the director says otherwise.

## 4. What the swap costs (from 51149aa)
**Sim, small:** the pick and push logic in `Machines2.cs` `Inserter` (the belt line, rack, drill buffer, chest, the lab rules, the filter) is reused as it is. The changes:
- the timer becomes the global phase (turn ÷ tongs);
- a drop-side field;
- `Front` comes from `dir` + side.

**Rename and wiring, wide:** ~30 files, ~200 lines.

| Area | Where | What changes |
|---|---|---|
| Type and save | `GameState.cs`: `BKind.Inserter`, `BNames`, cost 60, `Tune.InserterTime` 0.9 | Rename the enum member **but keep its number**, so old saves load. New tunes: `turntable_turn_s` 1.8, `turntable_tongs` 2/3/6, `turntable_crude_turn_s` 3.6 |
| Research | `Progress.cs`: `InserterMult`, `Crude`, nodes `inserters` and `fasthands`, the recipe `B(BKind.Inserter, …)`, build menu order | The §2 tiers, the new Third tong node, and `Tech.Tongs` |
| Commands (net) | `Cmd.cs`: place (`Inserter.Make(origin, dir)`), `SetFilter` type check | **Add the drop side to the place command** (a host-authoritative format change) |
| Engine and layout | `EngineDock.cs`, `Layout.cs` (shelf, trays, mouths, the centre-bay "low parts" list :258, the pad glow :920), `Grid.cs` comments | Type rename. **GM/LD check:** is the Turntable still a "low part" in the bar shelf bay? |
| View | `InserterView` | **New:** the ring, sockets, tongs, fingers, the global spin and parity. The biggest single cost, plus the Art 3D model |
| UI | `HudBuilding.cs` (9 refs), `HudWindows.cs` (8 refs), the hint `Belts.cs:113` "PUT AN INSERTER BETWEEN" plus telemetry `hint_inserter` | The word, plus a drop-side toggle in the window |
| Tutorial | `Tutorial.cs`: lock and unlock lists, `Give(BKind.Inserter, belt 20)` | Rename only. The unlock stays at belt 20 tiles |
| Tests | `BeltTests` 5, `SimTests` 6, `SleepTests` 9 | Timing still holds at crude and basic. Add tests for phase, drop side and tongs |
| Bots | `BotPlayer.cs` (28 refs), `StressRun.cs` 4, `tools/bot/factory_bench` 8, `stress` 7, `tutorial` 3, `views` 5 | Rename, plus the bot picks a drop side |
| Small mentions | `BarDrop`, `Deposit`, `EngineCore`, `Engineer`, `HopperDrop`, `Lab`, `RelicBuild`, `Shift` (1–2 each) | Type checks and comments |

**Docs to update** (not code):
- Tutorial build order step 10 + T4, and Tutorial series v1 step 10 + the line about the belt-20 unlock. The new line: "Put a turntable beside the ore tray".
- The first-hour sheets v01/v02 (the 3–5 min row).
- Art's logistics grey boxes s0 and the Style Guide.
- GM's Lexicon v0 entry.

Old playtest logs stay as history.

## Knobs
`turntable_turn_s` 1.8 · `turntable_crude_turn_s` 3.6 · `turntable_tongs` 2/3/6 · `turntable_sockets` 6 · `turntable_rim_r` 0.45 · `turntable_finger_reach` 1 tile · `turntable_drop_side` front/left/right · `turntable_rate_cap` = belt lane rate · `turntable_sync` = global, checkerboard direction, 30° odd offset

**For the director:**
1. The rims mesh like gears and the tongs reach out at the stations (instead of a full-size ring)? **Systems' pick: yes.**
2. The full ring at 0.3 s per item (about 2× today's top rate)? **Systems' pick: yes, after a bot bench.**
