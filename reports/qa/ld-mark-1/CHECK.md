# Check: LD-MARK-1, how he finds the first way up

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
