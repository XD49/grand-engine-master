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

## The proof, second play (code 70c66115f, same seed and rows, 31 Dec): the machines' map is read too early

The map is read before the height of the hull's floor is known, so the floor counts as steel. The check read the map again and asked once more:

| | the bench, as the game is | the bench, map read again by the check | open ground |
|---|---|---|---|
| bitten | no, 40 s, nearest 3.4 m | **yes, after 6.1 s** | yes, after 6.2 s |
| window open and red | no bite, no flash | yes | yes |

- 108 cells were closed and are open after the second read, none the other way; 20 of them within 8 m of him. His own cell was closed and is open.
- One full read of the map takes 387 to 423 ms (three reads). Seen in play that is a stop of the picture: it must be behind the black, or only the wreck's box.
- Steel still stopped the way elsewhere: the hull's walls stayed closed. 0 bites were stopped by steel in the check.
- **The game itself is not mended.** Only this check reads the map again.

**Not proven:** other seeds, other rows, the whole long window check with the new steps.
