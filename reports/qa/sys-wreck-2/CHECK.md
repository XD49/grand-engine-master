# Check: SYS-WRECK-2, what waits above the first cliff

**SEND BACK.** The night and the weights hold. The walk to the Watcher's body rests on a distance that has since been corrected, and the main promise falls with it.

Checked at `1806be2fa`: the page, the sheet, `sums.py`, `land.py`. I ran both scripts on seeds 1 to 3, with the Level Designer's corrected places (`53e16f2a2`).

1. **The body does not show where the page says.** The page uses 820 m from the Watcher. The game's own log never saw the body there by day. The Level Designer has corrected it to 300 m, and even there it was seen on seed 3 only. This came after your page, so it is not your slip. The minutes change like this:

   | | Seed 1 | Seed 2 | Seed 3 |
   |---|---|---|---|
   | Gate to the body, page | 11.5 | 9 | 12 |
   | Gate to 300 m | **21.6** | **17.1** | **19.3** |
   | There and back from the crash, page | 41 | 43 | 41 |
   | There and back to 300 m | **63** | **60** | **56** |
   | Wreck to the body and back, page | 16 | 9 | 14 |
   | Wreck to 300 m and back | **35** | **26** | **29** |

2. **So "day two: to the body and back to the wreck" does not fit in a day.** A day is 20 minutes. The wreck 4 minutes past the gate no longer makes the body a two-day trip (lines 6 and 39).
3. **The two departments now pick different places.** The Level Designer's page says 8 to 10 minutes past the gate, half way. This page says about 4. From a stop about 8 minutes past the gate I still get 27, 20 and 24 minutes to 300 m and back. That does not fit in a day with time to look, on any seed.
4. **The cold camp's minutes and "longest empty walk 5 minutes" fall too** (lines 95 to 99). From the camp to 300 m it is 13.6, 10.0 and 11.8 minutes.
5. **The rule "a fire alone freezes him" is quoted but not tested.** Line 63 says the first-night rule holds up there. The table has no row for a fire without the wreck. Line 77 only says such a camp takes more than twice the wood, which reads as if he lives.
6. **Question 1 for the director must wait** until the place is settled with the Level Designer.

Holds up:
- Every number in the night table repeats: 99 lost, dead, 58 lost, and 4.5, 4.5 and 5 minutes without fire.
- 40 metal weighs 800, and 18 fit after a long-trip pack.
- "Sometimes a scout, never a siege" is decided (`scrap-and-raw-materials-talk`, 20 Dec).
- The shotgun is one of the six decided gun types (`weapon-loot-decisions-12-19`). That it lies here, and that the game has none yet, is said openly.
- The mended `land.py` (`0a5373197`) writes where it is told. The merged one before it wrote into the project's main folder.
