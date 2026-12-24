# Check: SYS-SHEET-PLAN-1, one spreadsheet for the balance

**Update, version 4 (`96c28302b`): PASS.** The stack is 6 and the 6 spare fill 1 slot. The new example, machine health 20 to 30, gives 3 body hits instead of 2. I ran the sums and they match. It can go to the director.

**Late note, 25 Dec:** I passed this without the newest line of the park file (add 157). The Lead now reads the stack as 6 magazines in a slot, not 5, and a tap on an ammo case fills the pack up to 6. The slot counts on the page must follow. The rounds stay right.

**PASS, version 3 (`68ff7c1ea`).** All eight points of the first check are repaired, on the page and in the picture. It can go to the director.

- The example is now magazines in an ammo case, 1 to 2. I ran the new sums: 538 rounds instead of 313, 3 slots instead of 2. They match.
- The day file, the home of 0.104 and the ice test scene are right.
- The sheet starts with today's numbers. The approved ones stand beside them and go in last.
- Health 20 or 40 is now question 3 for the director.
- Tiers 7 and 8 and the 85% are named.

**Still true:** no sheet exists and nothing was run in the game. 5 magazines in a slot is a stand-in, and the page says so. The 43 rounds at the start come from the raid logs, while the code's own test expects 45.

## Older check

**SEND BACK for small repairs, before the director sees it.** The plan fits his order and the sums are right. But its main example was overtaken by his decision of today, and three homes of today's numbers are wrong or missing.

Checked at `5fa3317ed` (page, picture, sums), the code at `923aeb373`, decisions up to add 156 (`3e412d77b`).

1. **The example "spare magazines 6 to 12" is out of date.** On 25 Dec he decided that magazines are a pack item that stacks, with no cap (memory `magazines-in-the-pack`). The decision came after the page. Touched: lines 41, 88, 89, 91 and 105, and steps 1 and 3 in the picture. The 315 and 585 rounds go too. The open number is now magazines per slot; 5 is the Lead's stand-in.
2. **World: the day file is the wrong one.** Line 110 names `One/Settings/OneDaySettings.asset`. The sleeper world's scene (`LoopScene/Scenes/Survival_Loop.unity`) uses `FireScene/Settings/NightDaySettings.asset` and has no link to the other. Both hold 20 and 10 minutes, so the numbers on the page are right. A coder who edits the named file would change nothing in the game.
3. **Cold: 0.104 lives in `LoopNight.asset`, line 133.** The page names only `Fire/Cold.cs` (line 111). That one is a default. At the start `NightScene.cs:41` puts the `LoopNight.asset` values over the body's. The day wind (1.2 m/s, line 24) and the night air at dusk and dawn (-4 and -14) are in that file too, and the World row does not name it.
4. **"Today's numbers" and the 7 minutes do not agree.** Line 123 fills the sheet with today's numbers. Line 125 checks that the game plays as before. But the Fire tab shows the approved 7 minutes, and the page itself says that the code gives about 50. So either the sheet starts with 50, or the fire step changes the game. The page must say which.
5. **The health choice is his, but it is not in his questions.** His table of 19 Dec starts at 40 ("swarm 40 -> 140 over six tiers", memory `balance-tiers-coop-decisions`). Line 128 would use 20, and the picture shows 20 as settled. With 40, the same sums give 4 or 6 hits, not 2 or 3. So "2 or 3 hits on every tier" is true only for 20.
6. **Tiers 7 and 8 are Systems' own step.** The x1.3 rule was agreed for six tiers. The eight tiers are a later decision about loot. The table does not say that its last two columns are stretched.
7. **The 5.7 minutes need one more fact on the page.** The sum uses 0.9 m/s of wind at the fire. That is 6 m/s with 85% stopped by the hull. The page never says 85%.
8. **Another copy is missing in section 6.** The ice test scene saves its own health 40, damage 10, magazine 45 and spares (`Survival_IcePlay.unity`, lines 446 to 451 and 1227). It matters only if that scene is still used.

**Answers to the five things Systems asked:**

- **Homes:** the health, damage, magazine, coat, clothes, cloth and wood x3 homes hold. The wrong or missing ones are findings 2, 3 and 8.
- **Day air -6:** it holds. The sleeper world loads `LoopNight.asset`: 0.5 by day, then -6.5 from `FrozenDead`. The extra -5 in the same file is off, because `hardWeather` is 0. This is still air without wind chill.
- **Tier table:** I ran `plan_sums.py`. All 32 cells and the other sums came out the same.
- **50 minutes:** line 150 of SYS-COAL-2 says it. It was read in the code, not run, and at another branch (`survival/one-1`). The page says "I read", which is fair.
- **Decisions:** no other conflict found. Loading into the game, Google Sheets, his own hands on the numbers and tier 1 first all match.

**Holds up:** weak points come first. The picture matches the page. The nine waves match `RaidClock.cs`, with 53 machines by 96 s. The private sheet does not touch the Ultimate Board.

**Not proved:** nothing was run in the game, by Systems or by me. "About 80 numbers" is marked as an estimate. The 43 rounds in the rifle at the start come from the logs of the raid runs, as in my check of SYS-RAID-DAY-2. The code's own test (`CwProbe.cs:1150`) expects 45. I did not find out why they differ.
