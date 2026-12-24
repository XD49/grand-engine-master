# Check: OFFICE-COREHOME-1, the bot that brings a core home

**PASS WITH NOTES.** The core came home in 5 of 5 daytime runs, and the logs show it. The page gives a wrong number for the cold, and the approved way to end the raid was not tested.

Checked at `ab9e9e5bc` on `office/corehome-1`: the page, the whole code change, the logs and the game code it quotes at `70c76666c`. I ran no Unity. Newest park note: add 178.

1. **The bot does not play the approved end of the raid, and the page does not say so.** The director said yes to "take the core and run" (memory `board-answers-12-24-afternoon`). The bot stays on the block 62 to 69 s after the ice is off, until all 87 machines are dead. Then it walks home with 0 alive. So leaving with machines behind him is untested.
2. **"Warmth falls about 0.25 a second for the first 300 m" is wrong.** The page's own table gives 0.45 on seed 1 (99 to 26 in 164 s), 0.37 on seed 3 and 0.29 on seed 2.
3. **"The same loss" on the last stretch is wrong too.** In `trace_s1` the loss grows to about 0.67 a second there (warmth 25 at 170 s, 5 at 200 s). So two things cost him on seed 1: the deep snow and a faster loss late in the day. The page names only the snow. He walks home from about 16:40 to 19:41.
4. **The gaze losses on the five walks cannot be checked.** The page quotes the game's WATCHGAZE lines (1, 1, 1, 3, 3 losses). None of the five logs holds one such line; only `trace_s1` does. The 35 of 36 "Locked" is right.
5. **He wears only the wreck's coat (+3), and the page does not say so.** The flat day is -6 without clothes, and made clothes give +6. So these runs show the cold for a man in half the clothes, not for a clothed man.
6. **The whole ice melted almost without feeding the fire.** Logs fed from the pile: 1, 1, 1, 4 and 0. On seed 3 he fed none, and the ice was off 123 s after he began to climb. The page tells of the pile faults but not of this.
7. **The trace run was bitten 5 times, and its row does not say so.** Its lowest health was 46. All bites were on the ground, so "0 bites on top" holds.
8. **"His own footprints" is not shown for the last 90 m.** The bot follows points it stored, not prints it sees. The page itself says new loose snow, 0.58 m deep, came after his walk out. Whether a print can still be seen there was not looked at.
9. **Small: the night run was at warmth 0 by 74 s, not 90 s.** Also, the first night is meant to be sat out with hull and fire (memory `first-night-fire-and-shelter`). So this run shows that walking out at night kills. It is no test of the first night.

**Holds up:**
- All five HOME lines: metres, seconds, warmth, health, rounds and what was left.
- The warmth table, all 40 cells and the last row.
- 0 bites on top in every run that got there. The block was left each time after 26 s of quiet, with 0 alive.
- The decision to leave uses no alive count and no raid table; they are only printed.
- The steering round unseen machines is off on every walk of this mode.
- Only test code is changed. The slow stretch, the pile case and the quoted game lines agree with the code.
- The page itself names the forced noon, the all-round sight, the safe top and the earlier wins that do not count.

**For the Lead:**
- **Should a run be ordered that takes the core as soon as the ice is off and runs?** My pick is yes, after the swarm can climb the block.
- On seed 1 a coat-only man who does everything right gets home at warmth 0 with health 24 to 29. Whether that is wanted is the director's call.
- The game gives no sign that the raid is over. With "take the core and run" he may not need one.

**Not proved:** where the 0.58 m of snow comes from (being traced), the slow stretch on seed 3, a raid with machines that climb, a full first night, and a human's aim.
