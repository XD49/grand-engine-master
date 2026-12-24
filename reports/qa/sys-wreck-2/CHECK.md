# Check: SYS-WRECK-2 version 5, the open fire put right

**PASS.** Every fault from version 4 is fixed, and the new numbers come out the same in my run.

Checked at `20041492b`: the changes, the sheet and `cold.py`, run again. I ran no Unity.

- A fed fire and no wreck: he dies after 7.6 minutes at the crash in made clothes, and after 7.5, 6.5 and 7.3 in the suit. Page, sheet and sums agree, and so do the game's logs.
- The page says that version 4 was wrong, and that he wore no clothes in the game's runs.
- 1.3 m/s now stands in the weak points, on the page and on the sheet.
- The page says what the suit takes from coal. The sheet does not, but the coal sheet does.

For the Lead: does a scout's call at an old wreck bring a full raid or a few machines? Still open. The two questions for the director can go out.

Not proved, and the page says so: the walk in the game, load and deep snow, the shelter of half a roof and a blanket, the wing seen from the gate. Seed 2 still fails.

---

## Older check: SYS-WRECK-2 version 4, the suit at the last gate

**SEND BACK, for one statement to the director.** The page says his rule "a fire alone freezes him" is weak. The game's own runs say it holds. The new plan's other numbers are right.

Checked at `408a36f96`: the page, the sheet and `cold.py`, run again. I also read the four open-fire runs in the game's logs (`origin/survival/one-1`, `reports/world/crash-watcher/`). I ran no Unity.

1. **He dies at an open fire in all four runs of the game** (page lines 106 and 113, and the sheet's row "A fire, but no wreck").
   - `facts10open_seed1`: dead at 02:30. `facts11open_seed1`, `2` and `3`: dead at 02:14, 01:26 and 01:51.
   - He wore no clothes there. The page's crash column has made clothes, which none of these four runs has.
2. **The sums use the best open fire of the four runs, +21.** The wind also eats the fire, and the sums leave that out.
   - In 6 m/s of wind the newer runs show +18, +9 and +16 on average. All four together give +17.
   - The change is small and the result is not. Always at the fire, one whole night:

| Heat of the open fire in the gale | Crash, clothes | Seed 1, suit | Seed 2, suit | Seed 3, suit |
|---|---|---|---|---|
| +21, as on the page | 89 health | 79 | Dead 7.7 min | 51 |
| +18 | Dead 7.9 min | Dead 7.8 | Dead 6.7 | Dead 7.5 |
| +17, the mean of the logs | Dead 7.4 min | Dead 7.3 | Dead 6.4 | Dead 7.1 |

   (All rows have +31 in the calm hours, as in the logs. The page has +21 there too, so its 77 and 50 are 79 and 51 here.)

   - So the row and the bullet should say: he dies in the game's runs without clothes, and with clothes in sums that use the logs' mean heat.
3. **1.3 m/s already ends the trip, not only 1.4** (con 5). At 1.3 he dies after 10.3, 11.7 and 18.0 minutes on seeds 1, 2 and 3. That is a tenth more wind than today. `cold.py` prints it. The page leaves it out.
4. **The suit also reaches SYS-COAL-1,** and neither page says so. See that check.

Holds up:
- The clock is right now: 50 seconds an hour, a night of 10 minutes.
- The way: 86 and 74 warmth at the wreck. 8% slower costs 16 health on seed 1, 12% kills him. Seed 3 forgives 20%. Seed 2 fails.
- The turn at the gate or the wing, the way home on day two, and +14 for the last walk.
- As he arrives with no fire: 2.5 and 3.2 minutes. Two minutes without fire cost 52 health on seed 1.
- The scout decision now stands in its full words.

For the Lead: does a scout's call at an old wreck bring a full raid or a few machines? Still open.

Not proved: any of the walk in the game, load and deep snow, the shelter of half a roof and a blanket, the wing seen from the gate.

---

## Older check: SYS-WRECK-2 version 3, two days to the wing and the wreck

**SEND BACK, for the night table and for how thin the plan is.** The new plan stands on its own times. The page does not say how little it takes to break it.

Checked at `e900b791d` as a new page: the page, the sheet and `cold.py`, run as it is and again with slower walks, other winds and the game's own clock.

1. **On seed 1, a walk 8% slower kills him before the wreck.**
   - At 4% slower he arrives with 87 health and no warmth. At 6% slower, with 43 health. At 8% slower he is dead at minute 22.9.
   - On seed 3 he dies when he is 20% slower.
   - The page says load and deep snow are not in the times. It only says that a long stop costs health. The sheet says "Lives".
2. **A little more wind kills him before the gate.** At 1.4 m/s instead of 1.2 he dies after 8.4 to 8.8 minutes on all three seeds.
   - Section 7 says the wind chill starts with a jump. It does not say that the jump ends the trip on day one.
3. **"With no fire he lives about 4 minutes" counts from full warmth** (section 5 and the sheet). He does not arrive warm. From the state the plan leaves him in, he lives 1.8 minutes on seed 1 and 3.2 on seed 3.
4. **The night runs too slowly in the sums** (`cold_rules.py`, lines 3 and 11 to 16). A night hour is 50 seconds and the night is 10 minutes, 19:00 to 07:00 (`DayClock.cs`, lines 14, 15 and 77). With the game's clock:

| In the suit | Seed 1, page / game clock | Seed 2 | Seed 3 |
|---|---|---|---|
| Wreck, no fire | 4.0 / 3.7 min | 3.4 / 3.2 | 3.9 / 3.6 |
| **Fire out for 2 minutes** | 1 health / **dead** | Dead / dead | Dead / dead |
| Fed fire, no wreck | 51 / 85 health | Dead at 8.6 / 7.7 | 17 / 57 health |

   - At the crash, in clothes, 2 minutes without fire then kill him too. The page says 9 health.
   - The walks hardly change: seed 1 reaches the wreck with 38 warmth, not 42.
5. **The fire goes out at minute 5 in that table, and the page does not say so.** At minute 7 he lives through 2 minutes on seeds 1 and 3, with 14 and 4 health.
6. **"A scout, never a siege" is shortened** (section 6). The decision reads: "sometimes a scout or a few machines wait there; never a siege" (`scrap-and-raw-materials-talk`, 20 Dec).
   - It speaks of what waits at a wreck. It does not speak of what a scout may call.
   - So the two rules do not settle it. The page rightly says that this is your reading and that the Lead should check it.

Holds up:
- Every number on the page repeats from your script. The air, the wind and both fire heats match the logs.
- The +9 suit does not open the last walk, and +14 does on seeds 1 and 3. So two trips follow from the cold.
- Seed 2, the full first day and the death on the way back from the wing are said openly.
- All points of my last check are answered.

For the Lead:
- Does a scout's call at an old wreck bring a full raid, or only a few machines? No decision says.

Not proved: the walk itself, the shelter of half a roof, and whether the wing can be seen from the gate. The page says so.

---

## Older check: SYS-WRECK-2 version 2, the wreck half way to the Watcher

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
