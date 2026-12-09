# TONIGHT-CHECK (Coder 4, Wed 9 Dec, 14:05)

**Verdict: tonight = a8ea30aa + gather/campfire, with `ring1_inv_slots` left at 0.**

## How it was checked

- Trunk a8ea30aa, my worktree, batch Unity only.
- Tonight's knob set was written into the knobs.csv working copy and restored with git afterwards. Nothing in knobs.csv is committed.
- The driver is `Editor/TonightCheck.cs`, on branch `coder4/tonight-check`. It is logs-only and scripted from a fresh start in Graybox. It uses the real input paths:
  - In.FakeMove for walking;
  - holding E through In.FakeHeld;
  - the recipe window's own call, `Cmds.CraftAdd`;
  - the SetDown command and `Cmds.Put`.
- Save safety:
  - `ring1_save_load` was 0 in the runs, and the save path was moved to `Logs/` on the first frame.
  - There is no `ring1_save.json` in the shared persistentDataPath, so nobody's save was touched.

## Cons and risks first

1. **The first raid at 12:00 kills an idle player again and again.**
   - One raider killed the AFK bot 3 times in 32 s. It respawns beside it.
   - The raider wrecked the home heat (3 ruins).
   - This existed before GATHER-1. It is the hard design working, but the director should know the respawn can be camped.
2. **Blizzards come although `ring1_storm_on` is 0.**
   - `Storm.Enabled` is also true when `ring1_weather_on` is 1 (WX-1 design).
   - Measured: warning at 14:40, blizzard 16:10–19:20 game time, cold x2.
   - That is the "blizzard at 30 m is lethal" case that is still open with Coder 3.
   - If you meant no blizzard tonight, weather has to be 0, or the WX-1 line has to change.
3. **INV-1 is not fit for tonight (no).**
   - With `ring1_inv_slots` 10, a fresh start has only 3 free slots.
   - The start kit fills the rest: 8 iron bars = 2 slots, 9 clips = 2 slots, and the starting home-stock buildings count as sack slots (`GameState.Stock` in `Inv1.SlotsUsed`).
   - After 3 snags (6 wood) the sack read 10/10 "Sack full". The 3 scrap chunks could not be picked up, so no pick could be made.
   - Fix for INV-1c: home stock must not count as sack slots, or the start kit must change. That is a design call, not a one-liner for tonight.
   - INV-1b is not on the trunk anyway.
4. **The first pick now forces a trip out of the warm area.** It costs 3 scrap + 2 wood, and wood exists only out there. Intended, but it is the first thing the director meets.
5. **The tests with tonight's set: 506 passed, 8 failed.** All 8 are expected:
   - 6 "ships 0 / off does nothing" asserts (look_v2, weather, sleep_night, sleep_factory, the weather clock, the look);
   - R12 "3 scrap make a pick" (now + 2 wood);
   - Storm1 "storm_on 0: never" (point 2).
6. **No ration on the route.** The script gave one to test eating. Crates hold a ration at 50%, and the route took no crate.

## (a) Wood, ration, campfire end to end with `ring1_inv_slots` 0: yes

- **3 snags (holding E)** gave 6 wood. Hold times were 4.9–15.6 s including the walk.
- **3 scrap chunks (holding E)** gave 3 scrap.
- **Pick recipe** reads Scrap+Scrap+Scrap+Wood+Wood. It shows in the window and can be made. Ordered through `Cmds.CraftAdd` (the tile's own call), it was made in 1.0 s.
- **Campfire recipe** reads Wood x3. It shows, has its tile in the FIELD tab, and can be made. Ordered the same way, it was made in 1.0 s and landed in the pockets.
- **Set down** 25 m from base, outside the warm: accepted. Feeding 1 wood lit it (burn 89 s), and the player was warm beside it.
- **Eating:** holding E by it ate the ration. That gave 180 s at drain x0.5. No window popped open on E.
- **Not checked:** the tile was not clicked with a mouse; batch has no mouse. The click calls exactly `Cmds.CraftAdd(t.r, times)` (HudWindows MakeClick).
- **No fix is needed.**

## (b) Snag and scrap from a fresh start (seed 2), pace_v2

- **Nearest from the start:**
  - snags 21, 24, 35, 41 m;
  - scrap chunks 20, 27, 34, 41 m;
  - coal 16 m;
  - crate 17 m.
- The warm ends 16 m out, so the first snag is 5 m into the cold.
- **The whole route** (3 snags out to 57 m, 3 scrap, make, set down, eat, walk home) took 76 s.
  - Lowest warmth: 39 s of 90.
  - Health stayed at 100 and nobody died.
- **No knob change is needed.**

## (c) Two 20-minute runs with tonight's set, from a fresh start

The same script, then standing at the bunk at x4 to 20 game minutes:
- game errors: **0** (both runs);
- raids: **1**, at 12:00;
- deaths: **3**, all in that raid, AFK (cons point 1);
- blizzards: **1** (cons point 2). With the home heat wrecked, the player sits at the bunk's 5 s warmth floor through the blizzard and does not die.

The runs were deterministic: the second matched the first to the second.

## (d) Full suite

| Knob set | Total | Passed | Failed | Skipped |
|---|---|---|---|---|
| Defaults | 515 | 514 | 0 | 1 |
| Tonight's set | 515 | 506 | 8 | 1 |

The 8 failures are the expected ones in cons point 5.

## Not checked

- Real mouse and keyboard.
- A player who fights the raid.
- Night sleep and the sleep factory over a whole night.
- look_v2 visuals.
- Co-op.
