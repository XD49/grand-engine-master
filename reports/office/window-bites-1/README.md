# WINDOW-BITES-1: do the machines bite him while the one window is open?

Checks only. No game code, no number and no switch is changed. "Steel protects" stays as the director decided.

- **Why:** the window check at bdcf8c8df, seed 1, 51 rows: 4 sent from 12 m, 0 bites in 40 s. It asked beside the bench at the hull,
  where steel, the bench or closed ground can stand between them.
- **A, the bench:** as before, now only a printed line.
- **B, open ground:** the nearest place 25 m or more from every solid of the wreck where four machines 12 m off all have a clear
  line to him. Read from the world of that seed, no fixed place. Here they must bite, the window must stay open and flash red.
- **The log:** once a second for each machine: how far, how high, what it does, whether it sees him and what is in the way, steel
  between, its ground open or closed; and bites, bites stopped by steel, wind-ups.
- **Run alone:** `GE.Survival.Hud.EditorTools.HudGate.WindowBites` with `-mySwitches` (the play set). Answer in `reports/hud1/window_bites.txt`.
  The long check `HudGate.Window` uses the same A and B.
- **Forced:** noon, clear weather, his warmth and health held up, his death off, scrap laid for the bench, the four machines sent by the check.

**State: compiles outside Unity. Not run yet.**
