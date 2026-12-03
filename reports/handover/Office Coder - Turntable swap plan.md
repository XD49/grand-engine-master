# Office Coder - Turntable A swap plan (Brief 8, 2026-12-04)

- **Goal:** replace the inserter's behaviour with **Turntable A** (meshing), per Systems' Turntable rules **v01–v04** (office/systems 06495f6a; v04 overrides the earlier pages where they differ).
- **Rates stay** 0.4 / 0.8 / 1.2 / 2.4 / 4.8 items/s.
- **Timing:** the item lands at touchdown, and the destination is reserved at jaw-open.
- **Branch:** `coder1/turntable-a`, off 51149aa, in a new worktree `D:\Game Dev\Grand Engine Master\GE-turntable-office`. Pushed to that branch only. No force-push, no rebase, nothing to night.
- **Visuals:** the placeholder inserter model and its `Hand` animation hook stay. No art import.

## The sim model (one global ring clock)
- **The clock:**
  - One shared clock, `Turntable.Clock`, in sim seconds. It is advanced once per `Sim.TickBuildings` by dt (not per building), so it is deterministic and the same for every turntable.
  - It's also safe for host-authoritative co-op, and the editor tests that call `TickBuildings` directly still move the rings.
- **The ring:**
  - It turns at `turntable_turn_s` 2.5 s per turn (144°/s).
  - Its direction comes from the tile's checkerboard colour: (x+y) even = clockwise, odd = anticlockwise.
  - Odd tiles' sockets are offset by `turntable_odd_offset_deg` 30°.
- **Tongs per tier** (`Tech.Tongs`) sit on the 6 sockets: 1 = {0}, 2 = {0, 3}, 3 = {0, 2, 4}, 6 = all.
- **Each tong's angle** is measured along the spin from the grab station: the back tile is 0°. The drop station is the front tile at 180°, or a side tile at 90°/270° (which one depends on the spin direction and the chosen side).
- **Grab:** when an empty tong passes 0°, it takes 1 item (or `Tech.Hand` of the same kind) from the back. The pick rules are today's, unchanged: belt line, rack, drill buffer, chest, lab to lab, engine dock, filter.
- **Jaw-open** (drop station + `turntable_jaw_open_deg[tier]`): the tong checks whether the destination can take the item.
  - **Yes:** the destination is reserved.
  - **No:** the tong keeps the item, carries it round, and tries again at the next pass. It can't grab while it's full.
- **Touchdown** (drop station + `turntable_land_deg[tier]`, 64 / 49 / 34): the item enters the destination (`Push`), and the reservation ends.
- **Rate** = tongs ÷ turn; the ring never stops. The first item in a chain arrives later by land_deg ÷ 144 s.
- **Sleep:** the turntable still sleeps when it has nothing to do (day-8 rules). When it wakes, it doesn't replay the missed passes: it waits for the next station crossing.
- **`Hand`**, for the placeholder view and the HUD: the first item any tong is carrying.

## Knobs (all data, nothing hard-coded)
- **Turn and sync:** `turntable_turn_s` 2.5 · `turntable_sockets` 6 · `turntable_odd_offset_deg` 30 · `turntable_mesh` 1 (0 = all one direction)
- **Tongs per tier:** `turntable_tongs_crude` 1 · `turntable_tongs_t1` 2 · `turntable_tongs_t2` 3 · `turntable_tongs_t3` 6 · `turntable_hand` 1 (2 = Wide tongs)
- **Drop angles per tong count** (1–2 / 3 / 6):
  - `turntable_drop_wait_deg_{1,3,6}` 60/45/20: view only, so the Art v06 look can retune it
  - `turntable_jaw_open_deg_{1,3,6}` 35/20/5
  - `turntable_land_deg_{1,3,6}` 64/49/34
- **Drop side:** `turntable_drop_side` default 0 = front (1 = left, 2 = right), the default for a newly placed turntable.

## Steps (one commit each; every commit compiles and passes its tests)
1. **Worktree + plan.** This note.
2. **Sim core.** In `Machines2.cs`, the Inserter becomes the turntable:
   - the clock, the tongs, grab / jaw-open / touchdown, the reservation, and the knobs
   - `Tech.Tongs` / `Tech.Hand` in `Progress.cs`: crude 1 tong; node `inserters` → 2; `fasthands` → 6, with the combo arm keeping its ×1.4
   - `Sim.TickBuildings` advances the clock
   - **Tests:** update the BeltTests/SimTests timing (later by land_deg ÷ 144 s), and add tests for the rate per tier, for jaw-open/touchdown/reserve, for the carry round when full, and for checkerboard direction and offset.
3. **Drop side.** A `side` field, `Front` from dir + side, and side in the Place command (Cmd struct + host apply; the default front keeps old commands working). The place-time key, the HUD window toggle and the bot always using the front come later, once a key is agreed (question 3).
4. **Words.** The player-facing text becomes "Turntable": BNames, build hints, `Belts.cs`/`Engineer.cs` hint ("put a turntable between"), the HUD window, and the tech node names and descriptions (GM's v02 names: Second tong, Full ring).
   - **Code names stay** (`BKind.Inserter`, `class Inserter`), so saves and the net format keep working and the diff stays small. A later pure rename is possible.
   - `techs.csv` names follow.
5. **Checks:** the Brief 7 merge-check set: tests, factory bench, tutorial 1–12, bot 20 ×3, bot 60 ×1, and the editor stress. Every difference from 51149aa is reported.

## The tests that change
- `BeltTests.Inserter_PicksMidLine_AndWreckingATileCutsTheLine`: the timing moves later by the land angle, and the grab happens at the tong pass.
- `SimTests.ChestInserterChest_RunWithNoViews_AndViewsOnlyRead`: tick counts.
- `SimTests` line 214 (the inserter in the plain-data test): checked, probably unchanged.
- `SleepTests` (sleep on vs off must match): this needs the clock to be global and not skipped by sleep. That is covered by the design; checked, not loosened.
- The bench (`factory_bench.cs`) lines A and C use inserters. Their numbers will move, because crude inserters went from 0.56/s to a 0.4/s tong and basic from 1.11/s to 0.8/s (Systems' flag F1). These are expected changes and will be reported, not tuned.

## Risks
1. **Balance (F1):** early inserter rates drop by 28%. Bot 20/60 bars, ships and burns will likely fall, and a crude 1-tong engine feed "only just" keeps up with a burn, so flameouts may come back. I'll report the numbers; any tuning is Systems' or the director's call.
2. **Power:** today an inserter's speed scales with power (0 = stopped, a hot burn = faster). A global meshing clock can't scale per building. Proposal: power gates the turntable (below 0.5, its tongs neither grab nor drop), and the hot-burn speed-up is dropped for turntables. → **question to Systems.**
3. **Reservation scope:** turntables respect each other's reservations. Belt flow, drills and the player's hand don't. If one of those fills the spot in the 0.2 s window, the tong keeps the item and carries it round (the v04 "full" path). → **question to Systems** (OK, or must every source respect it).
4. **Research nodes:** "Third tong" (~400, needs Automation) and "Wide tongs" (T6) don't exist in the tree. Adding them is a tree/pacing change. The plan wires the hooks and knobs but adds **no new nodes** until Systems confirms the position and cost. → **question to Systems.**
5. **Art v06** may move the jaw-open and land angles (Systems: "Coder handoff HELD until v06"). Everything is a knob, so a v06 change is a knob edit plus a test-constant update.
6. **Bot behaviour:** BotPlayer places inserters from its build plan. It keeps placing them front-only; if rates fall, its plan may run late. Reported, not tuned.
7. **Unity:** there's only one editor; the new worktree reuses a copy of the Library to skip a full import. Unity closes and the GPU is released by Fri 05:00 UTC, or on "PAUSE GPU".
