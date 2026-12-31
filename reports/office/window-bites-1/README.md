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

## Result: seed 1, the 51 rows, one play, 31 Dec, code 3cfef6225

Gate passed, no exception, no refused sheet, 51 rows taken.

- **B, open ground (26.3 m from the nearest solid of the wreck): YES.** First bite after 6.1 s, 1 wind-up, none stopped by steel.
  The window stayed open and flashed red once (seen in the drawn band and in the still).
- **A, the bench: 0 bites in 40 s, 0 wind-ups, 0 stopped by steel.** The four hunted him and came round to the other side of the
  hull's nose. The nearest came to 3.4 m; a bite needs 1.35 m. The hull's nose stood in the line then. Their way to him ended
  there (way left 0 at 3.4 to 4.7 m). Height was not the reason (0.2 m). He was found again and again, not lost for good.

**Not proven:** other seeds, other rows, the whole long window check with the new steps, and why the way ends outside the hull
(from the code: his own cell reads closed at the bench, so the way is made to the nearest open cell, which can lie across the steel).
