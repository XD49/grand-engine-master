# Check: LD-MARK-1 version 2, the marked way leads on

**PASS WITH NOTES.** The table is right, and version 1's fault is real and fixed. But on seeds 1 and 3 the marked way leads past the last gate, where SYS-WRECK-2 puts the warm suit. Notes 2 and 3 should be on the page before the director sees it.

Checked at `77df54e04`: the README, both pictures, `mark1.py`. I ran the script again on seeds 1 to 6: same numbers, and both pictures match byte for byte. I also tried other limits, 16 spots round each crash, and the cold on the marked way (`reports/systems/cold_rules.py`). I ran no Unity.

1. **The marked way and the suit do not meet on seeds 1 and 3.** Both pages are proposals.
   - SYS-WRECK-2 puts the +9 suit at the last gate. From the marked way, the shortest way to the wreck passes that gate at 269 m on seed 1 and 183 m on seed 3. On seed 2 it goes through the gate.
   - The wreck is as near by the marked way: 19 minutes on all three seeds, against 21, 20 and 19 by the gate.
   - In made clothes he dies on it after 10 and 12 minutes. So a player who follows the lamp and goes on misses the suit and dies before the wreck.
   - Even with the suit from the start he arrives weaker this way: 19 and 12 warmth, against 86 and 74.
2. **He sees the lamp at night, but he cannot walk to it at night.** The page says "works at night on all six seeds" (line 65) and does not count the cold.
   - At midnight he dies after about 1 minute in the open, with or without clothes. The foot of the way is 2.6 to 7.2 minutes away.
   - If he leaves at 19:00 in made clothes, he reaches it on seeds 1, 3 and 4 with 82, 82 and 41 health. On seeds 2, 5 and 6 he dies on the way.
   - So he must remember the direction and go by day, when the lamp is off today. This matters most for the second question, the lamp by day.
3. **The scout line is still out of date** (line 76, noted for version 1). On 24 December the director decided that a scout may also find an open camp fire (card sys-watch-1). Whether a lamp calls scouts is not decided.
4. **The mast is still counted about twice as dark as the model** (line 86, noted for version 1). The script gives 53 steps at 290 m. Art measured 13 to 15 on average at 300 m (ART-MAST-1).
5. **Three of the four limits sit close to one seed.** The page says that the limits came after the seeds. This is how close:

| Limit | Decides | That seed has | Fails when the limit is |
|---|---|---|---|
| 8 minutes on foot | Seed 2 | 7.2 | 7 |
| 4 minutes longer | Seed 5 | 3.4 | 3 |
| 120 m of the walk | Seed 3 | 100 m | 90 m |
| Lamp on half of the walk | Seed 3 | 52% | 55% |

   So "that did not happen on six seeds" (line 33) proves little. On seeds 2, 3 and 5 no second way passes the rule.

Holds up:
- Version 1's ways on seeds 2 and 3: 41 and 55 minutes to 300 m from the Watcher.
- The times by the best gate match SYS-WRECK-2: 31, 30 and 28 minutes.
- Seed 3's small lamp works. It shows from all 16 spots, up to 50 m round the crash. One of the two lamps shows from 98% of the low land within 200 m.
- Seed 5's fault from version 1, the lamp lost near the crash, is gone with the new way.

For the Lead:
- Who changes, the mark or the place of the suit? Show LD-MARK-1 and SYS-WRECK-2 to the director together, or settle this first.
- Marker or none, the lamp by day, and "a slow blink means people were here" are still questions, not decisions.

Not proved: whether a player sees the mast or the lamp. Rocks and trees are not in the numbers. My sums take the whole way as open ground, and 1.5 minutes for the climb, as the page does.

---

## Older check: LD-MARK-1, how he finds the first way up

**PASS WITH NOTES.** The rule picks a way on all six seeds, and the table is right. Seed 5 is weaker than the table says, and the day mast is about half as dark as the page counts on.

Checked at `4c84a5017`: the README, both pictures, `mark1.py`. I ran the script again on seeds 1 to 6: same numbers, and both pictures match byte for byte. I also tested spots round the crash, the ways the rule dropped, and the land behind each mast. I ran no Unity.

1. **On seed 5 the lamp is lost a few steps from the crash.** The table says "All" of the mast shows. That is true only at the crash point itself. I tried 16 directions round it. At 20 m, less than 4 m shows in 5 of them. At 30 m, the lamp is gone in 3. At 50 m, it is gone in 6. README line 18 gives the 57%, but not that it starts this close. The rule tests one point only.
2. **The mast is about half as dark as this page counts on.** The script gives 53 grey steps against the sky on seed 1 (290 m). Art measured the real models at 300 m: 13 to 15 on average, and I read 25 to 28 at the darkest pixels (ART-MAST-1). The script takes a solid dark pole that fills its pixels. So the 34 steps on seed 2 (line 17) and the 20 steps behind the 15% limit (line 80) are too kind.
3. **Seed 2: the land behind the mast is snow, but only just.** It slopes 35° from 20 to 36 m behind the mast. The game starts to draw bare rock at 36°. The mast has almost no contrast against rock, as the README says. So one or two degrees decide it.
4. **Seed 3 passes only just.** At the crash 6.2 m shows, and the limit is 4. At 10 to 50 m from the crash it falls to 3.0 to 3.8 m in one or two directions. The lamp itself never disappears there.
5. **The scout rule in line 70 is out of date.** It quotes 20 December: scouts notice only his body and gunfire. On 24 December the director decided that a scout may also find an open camp fire (card sys-watch-1). Whether a lamp calls scouts is not decided anywhere.
6. **"Every marked way leads onto the big upper land" (line 42) has no proof here.** The script does not test it, and no other page is named.

The three limits, as asked:
- **4 m of mast:** decides seed 3. With 7 m, seed 3 would have no way.
- **80% of the walk:** decides seed 2. Its nearest way shows the lamp on 42% of the walk. Any limit from 43% to 90% gives the same six picks.
- **5 minutes:** decides nothing now. I tried 4 to 7 minutes, and all give the same six picks.

Holds up:
- Seed 3 is solved for the lamp: it shows on 94% of the walk, with a longest gap of 20 m.
- On seed 2 the nearest way loses the lamp for 190 m.
- The blink of 2 s on and 3 s off, "at dusk only" and "ignores the weather" match the code of the old far light on Coder 3's branch.
- The README says that the closed line is not decided, and that nothing was seen in the game.

For the Lead:
- Marker or none, and a weak lamp by day, are questions for the director. The README asks them as questions.
- "A slow blink means people were here" would be a new rule for lights. It is a proposal.

Not proved: whether a player sees the mast or the lamp. Rocks and trees are not in the numbers.
