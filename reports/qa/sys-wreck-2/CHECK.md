# Check: SYS-WRECK-2 version 2, the wreck half way to the Watcher

**SEND BACK.** The sums start from air 2 degrees too warm by day and 6.5 too warm at night. With the game's air the +9 suit does not open the last walk.

Checked at `69e0f4cd3`: the page, the sheet, `sums.py` and `stops.py`, both run again. I then ran the same walk with the game's own air and wind (Coder 3's branch, `4bb285856`).

1. **The day air is -6 in the game, not -4** (`stops.py` line 36).
   - On 19 December the director set the start himself: -6 without clothes, and clothes +6 (`loop-play-verdict-12-19`). The -4 is from 18 December.
   - The code has it: `FrozenDead.cs` line 21 shifts all air by -6.5, on top of the +0.5 in `LoopNight.asset`.
   - The game's log agrees: at 07:00 at the crash the air is -6.0.
2. **The night air is -10.5 to -20.5, not -4 to -14** (`sums.py` line 11). The same -6.5 shift works at night. The logs show about -19 to -21 at midnight.
3. **So the suit does not save him** (sections 3 and 8, question 2). The game's ordinary day has 1.2 m/s of wind, and it grows with height. Straight there and back from the wreck, in the open:

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Clothes +6, the page | Dead after 12 min | 5 | 10 |
| Clothes +6, game air, no wind | 8 | 4 | 7 |
| Clothes +6, game air, 1.2 m/s | 5 | 3 | 4 |
| Suit +9, the page | Back, warm | Dead after 8 min | Back, warm |
| **Suit +9, game air, no wind** | Back, 23 health | 6 | **Dead after 15 min** |
| **Suit +9, game air, 1.2 m/s** | **Dead after 8 min** | **4** | **7** |

   With that wind, a fire at the cold camp and a hot ration do not save the +9 man either: dead after 14, 4 and 12 minutes.
4. **Day one fails too.** With 1.2 m/s, in made clothes, he dies after 20, 15 and 18 minutes. The wreck is at 21, 20 and 19. Without wind he reaches it on seed 3 only, with 33 health. The page says only the coat fails there.
5. **The table of mistakes is too mild** (section 5). With the game's night air, a fire out for 3 minutes kills him on all three seeds, in the clothes and in the suit. With no fire at all he lives 2.3 to 2.7 minutes in clothes, not 4 to 5.
6. **The table of the open fire needs the same change.** It has the wind but not the right air. Its fire is +17. The game's log reads about +21 at an open fire in 6 m/s. So I give no new numbers for it.
7. **The three questions must wait.** Question 2 says the suit is what gets him to the Watcher. That is not true with these numbers.
8. **"Is he safe there?" leaves out a decided rule** (line 128). Since 24 December a scout may find an open camp fire and bring a raid, never on the first night (card sys-watch-1). He makes a fire in a half-open wreck on two nights. The page should say if that rule counts there.

Holds up:
- Every number on the page repeats from your scripts, and my copy of the walk gives your own death times with your air. So only the air and the wind change the result.
- Points 1, 3 and 4 of my first check are answered. Point 2 is answered in minutes, but not in cold.
- 0.06 degrees a metre is right.
- The page says openly that +9 may be too little in wind, and that nothing is decided.

For the Lead:
- **I missed the -4 myself.** It is also in SYS-COAL-1 and SYS-ICE-2, which I passed, and in SYS-CLIMB-1 line 98.
- SYS-COAL-1 is sent back today for it. Please hold its questions until it is fixed.

Not proved:
- Nobody has walked it in the game. My numbers are sums too. They take the way as open ground, with no shelter from the wind.

---

## Older check: SYS-WRECK-2, what waits above the first cliff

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
