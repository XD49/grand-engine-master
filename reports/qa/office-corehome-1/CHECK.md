# Check: OFFICE-COREHOME-1, my seven corrections

**PASS.** All seven are on the page.

Checked at `2bef8df6a` on `office/corehome-1`, the page only. Newest park note: add 211.

- The fault is now named at the line "He gets home frozen", and in the night section.
- The trail claim is marked "not proved". It is measured now, see `reports/qa/office-snow-reload-1/CHECK.md`: no foot presses a print in this world.
- The cause of the snow jump, the stuck count (14), the low end of the warmth (7 an hour) and the date are corrected.

**Not proved:** the day walks and the night walk home have not been run again with the snow fix.

## Older check

# Check: OFFICE-COREHOME-1, corrections, the snow trace and the night in the hull

**PASS WITH NOTES.** All nine older points are corrected, and the snow jump is proved by the logs. One claim about his trail is not proved by the way it was measured.

Checked at `04a702d40` on `office/corehome-1`: the page, all eleven traces, the test code and the game code it quotes. I ran no Unity. Newest park note: add 196.

1. **"His own trail never counts as trail" is not proved.** The trace asks the fine prints at each stored point of his way (`CwProbeSnow.cs`, `SnowPath30`). That point is the middle of his body. The fine grid is 0.1 m, and the night scene sets `FootPrintsOnly`, so only the soles press, not the body's middle (`MoveBody.cs:179`, `AnimRig.cs:174`). A point between two footprints reads 0 even on a good trail. The trace must ask at the prints themselves. **This matters because the Lead keeps "his trail as trodden" as a question for the director.**
2. **The page's top still gives the warmth and health at home without the fault.** "He gets home frozen on seed 1" stands there with 29, 24 and 27 health. The Office's message says to treat these as affected by the likely fault. The page should say it at that line. The Lead has ruled the same (park add 194).
3. **The night run met the same deep snow, and its section does not say so.** `hullnight_seed1`: loose 0.58 m from about 172 s, speed 0.7 to the end of the 260 s. So "warmth 0, health 99" is affected too.
4. **"The other two are the same" says more than the traces hold.** The number "pressed by walking" was printed in `snowtrace_eb6` only. What the feet read at the points was printed in two of three. The first run shows the jump by its slow-walk lines. All three are seed 1.
5. **The night's trips cost more than they would without the bot's snag.** He was stuck 14 times in that run. On trips 1 to 6 he was stuck once each time at the hull's nose, for at least 3 s. The page names only the one on the walk out.
6. **"He regains about 20 to 70 warmth per game hour" is too high at the low end.** From 02:01 to 02:25 he went from 44 to 47, about 7 an hour, with the fire at 3.7 kW.
7. **Small:** the page dates my check and the trace 12-26. It is 25 December.

**The snow, what holds:**
- The jump comes with ground window move 6, 258 m from the crash, in all three runs. 1 s after it, 16 stored points (3 to 23) read 0.45 m or more. Before it, none.
- The snow itself stays 0.09 loose, 0.19 packed, 0.28 in all. "Pressed by walking" goes from 0.044 to 0.194, exactly the 0.150 m of born crust.
- The code agrees: `PressedAt` is packed snow less the born crust (`GroundData.cs:163`). With the crust's record lost, the crust counts as his own pressing. The page's last guess is to be corrected in the next push, as the Office said.
- The sum 0.09 + 0.194 / 0.4 = 0.58 is right. It also happens on `eb6c80a9f`.

**The night, what holds:**
- The clock was never set, and the log has no FORCED line. He got home with the core.
- 6 trips out, which fits the decision "about 5-6 wood trips through the night" (memory `first-night-fire-and-shelter`).
- Hull and a fed fire carried him through, as decided. His warmth fell to 4 at 03:07. The same memory asks for "a visible margin", so this one run is near the edge, with the bot's snags in it.
- He left by the light he saw, 0.705 against 0.239 at the darkest.

**The older nine:** closed. I checked the warmth rates, the 74 s, the 87 machines, the logs fed, the 5 bites and the gaze losses (1, 1, 1, 3, 3) against the traces.

**For the Lead:**
- Hold the question about the trail for the director until point 1 is measured at the prints.
- After the snow fix, the five day walks and the night walk home need a rerun before anyone judges the cold.

**Not proved:** why the crust's record is lost, any seed but 1 for the snow and the night, a night with machines (none came), the older points this check did not reopen.

## Older check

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
