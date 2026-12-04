# Office Coder - bot 20 meltdown cause (Office brief 8, 2026-12-04)

## Answer
- **The bot causes the meltdowns. It's not the sim and not the fight merge.**
- The bot starts another rev from inside the red at about 91-93 heat. If that shift is an over-rev, the red step is 7.8-13 heat (`RedPushLo..Hi` 3-5 × `ShiftHeat[3]` 2.6). With a hidden limit of 96.6-106.5, that crosses the limit.
- The bot's rule allowed it: it ships only when `Tell >= stopTell`, and `stopTell` is random 0.80-0.93. In the red, `Tell = 0.75 + 0.25 × Closeness`, so the bot kept revving up to 72% of the way from the red start to the limit.
- **No commit brought it in.** Every code point has these risky revs ("room" under 13 heat when the rev starts), and about 1 in 7 of them melt (6 of 44). Night's 0 was luck: its golden and merged sets had 11 risky revs between them, and 0 melts out of 11 has about a 19% chance.
- **Fixed in the bot** (`BotPlayer.cs` Burn()): no rev from inside the red unless the room the gauge shows is at least the worst red step (13 heat). It checks before starting a rev, and again before the shift. The game is unchanged.
- **Bot 20 x3 with the fix:** 0 meltdowns, 0 flameouts, integrity 100. That's 6 runs with both fix versions.

## Every meltdown burn (bot 20 seed 2)
| run | code point | coal | limit | heat before → after each push | what killed it | raid |
|---|---|---|---|---|---|---|
| 12-03 14-42 | e281306 (rebuild, before the bot guard) | 12 | 96.6 | 5→24, 24→49, 49→91 (over-rev) | over-rev from 91.5 | none (burn 1, 40 s) |
| 12-03 15-15 | bacf4d0 (before the guard) | 12 | 112.6 | 30→42, 42→99, 99→102 | rev from 102 | 163 s after |
| 12-03 15-42 | 194663c (before the guard) | 12 | 106.5 | 33→74, 74→95, 95→99 | rev from 99 | 351 s after |
| 12-03 16-01 | 194663c (before the guard) | 12 | 101.9 | 32→39, 39→58, 58→92 (over-rev) | over-rev from 91.8 | none |
| 12-04 00-02 | 2802213 (now) | 24 | 105.8 | 30→36→40→69→91, 91→101 (over-rev) | rev from 101 | 9 s after |
| 12-04 00-20 | 2802213 (now) | 12 | 98.5 | 32→92 (over-rev) | over-rev from 92.2 | 428 s after |

- All six are the same move: a rev started inside the red, with less than 13 heat of room left to the limit.
- **Strikes:** no mine-strike or raid code touches engine heat.
- **Raids:** 2 of the 6 had no raid yet, and the others ran 9-428 s after the raid started, so raids don't explain them.
- **Coal:** 5 of the 6 had a normal 12-coal load. The 24-coal burn shows what a long burn adds: more pushes, so more chances to rev from the red.
- **Night (before the rebuild) on 12-02** (runs 04-04, 04-09, 04-14, before the bot guard ee8dbe4): 4 meltdowns in the same shape, each a rev from 90-97 heat with 1.5-11.4 heat of room.

## Risky revs per code point (bot 20 seed 2 logs)
"Risky" means a rev started from the red with less than 13 heat of room to the limit.

| code point | runs | burns | revs from the red | risky revs | meltdowns |
|---|---|---|---|---|---|
| night golden 6b31ae5 | 3 | 37 | 20 | 4 | 0 |
| night merged 9f84ba8 | 3 | 35 | 28 | 7 | 0 |
| rebuild co-op e281306 | 3 | 36 | 20 | 4 | 1 |
| rebuild day 2 0c16ef2 | 3 | 36 | 19 | 4 | 0 |
| rebuild day 3 bacf4d0 | 3 | 35 | 35 | 8 | 1 |
| rebuild days 4-6 194663c | 6 | 76 | 48 | 10 | 2 |
| plain data d6429af | 3 | 38 | 17 | 3 | 0 |
| now 2802213 / 51149aa | 6 | 69 | 41 | 4 | 2 |

- Every point has risky revs at a similar rate, about 1 in 7 of them melt, and there is no step change at any commit.
- **The bisect points the brief named:**
  - 3cf8aba (ee8dbe4 bot guard + engine split): 0 meltdowns in Home's 3 runs
  - 789d838 (fight merge): no bot 20 logs at this commit
  - d6429af (plain data): 0 in 3 runs
  - 51149aa: 2 in 6 runs
  - With about 1-2 risky revs per run, "0 in 3 runs" is expected about half the time. That's why the meltdowns seemed to "appear" at one commit.
- **Code check:** between 3cf8aba and 51149aa, no change touches heat.
  - `git diff 3cf8aba 51149aa` on `EngineCore.cs` only moves the grid slot to `EngineDock` (plain data).
  - `BotPlayer.cs` changes are `Building.Live` checks and the node-spend note. `Burn()` is unchanged.
  - The fight merge (789d838) only touches `Fight.cs`, `Fronts.cs` and `Gleaner.cs`.
- So I didn't spend Unity time re-running 789d838 or 3cf8aba: more runs there can't separate a commit from this chance.

## The fix (bot only)
```csharp
bool TooHotToRev()   // the room the gauge shows is under the worst red step
{
    if (!E.InRed || E.Closeness <= 0.001f) return false;
    float room = (E.Heat - E.RedStart) * (1f / E.Closeness - 1f);
    return room < Tune.RedPushHi * Tune.ShiftHeat[3];   // 5 x 2.6 = 13
}
// deciding the next move: ship instead of starting a rev
bool wantShip = E.Tell >= stopTell || E.Pushes >= maxPush || starving || TooHotToRev() || !E.CanPush;
// during a rev, once the last push has landed: let go of the gas (give up the rev) instead of shifting
if (!E.Spooling && TooHotToRev()) { In.FakeRelease(K.Gas); ... }
```
- `room` is the room left to the limit, read from `Closeness`: the honest gauge the bot already uses through `Tell`.
- **Why two checks:** the bot starts a rev 0.15-0.4 s after a shift, while that push is still spooling up.
  - The first fix had only the decision check. In 3 runs it still let 2 red revs through, with 6.2 and 12.5 heat of room. The heat was below the red when it decided, and the spool landed in the red during the rev.
  - The shift-time check catches those. Giving up a rev is a normal move: the bot already does it after 6 s.
- A rev from below the red can't melt. An over-rev's red part is capped at 13, so it lands at most at red start + 13 (93), and the limit is never below red start + grace (96 at tolerance 0).
- **Cost:** fewer pushes from the red, so slightly fewer bars on a few burns.

## Verify (bot 20 seed 2, `run.sh bot 20 8`)
- **Final fix (both checks), 3 runs:** `2026-12-04_06-00`, `_06-04`, `_06-08`.
- **First fix (decision check only), 3 runs:** `2026-12-04_05-46`, `_05-50`, `_05-54`.

| run | fix | shipped | bars | burns | ships | flameouts | meltdowns | integrity | revs from red | least room at a red rev |
|---|---|---|---|---|---|---|---|---|---|---|
| 05-46 | first | 3620 | 149 | 12 | 12 | 0 | 0 | 100 | 2 | 15.1 |
| 05-50 | first | 3900 | 156 | 12 | 12 | 0 | 0 | 100 | 10 | 12.5 |
| 05-54 | first | 3110 | 133 | 12 | 12 | 0 | 0 | 100 | 5 | **6.2** |
| 06-00 | final | 3470 | 145 | 12 | 12 | 0 | 0 | 100 | 6 | 15.1 |
| 06-04 | final | 3490 | 155 | 12 | 12 | 0 | 0 | 100 | 4 | 13.0 |
| 06-08 | final | **2470** | 126 | 12 | 12 | 0 | 0 | 100 | 2 | 16.7 |
| before the fix (00-02..00-20, 6 runs) | none | 2730-3810 | 127-155 | 10-12 | 9-12 | 0 | 2 runs | 75-100 | | |

- **Meltdowns 0 in all 6 runs.** With the final fix, no red rev started with less than 13 heat of room.
- **Fixed numbers match in every run:** stage 2, research 3, engine level 3, 5 builds, place fails 0, teleports 0, first raid 12.0 min, 1 raid.
- **Bars and shipped didn't drop:** mean bars 144 with the fix vs 139 before, mean shipped 3343 vs 3185.
  - **Run 06-08 shipped 2470**, under the golden 2670-3910 (±10%). Its stage 1 was slow (4-8 bars a burn until 11.7 min), and it picked "40 belts" as the stage reward. Its bars, 126, are inside 133-163 widened by 10%.
  - One burn there (burn 9) shipped after a single over-rev that landed near the red. That's the fix doing its job, at the cost of about 5 bars.
- **Flameouts 0** (the new range is 0-1).
- **Editor tests:**
  - 47 pass, 1 known skip (casino-words), run after a script reload.
  - Gotcha: run straight after bot runs in the same editor, `BeltTests.Inserter_PicksMidLine_AndWreckingATileCutsTheLine` fails ("nothing made or lost", 20 vs 19). It failed 3 times in a row, then passed after `EditorUtility.RequestScriptReload()`. Play-mode state leaks into that test: it's a test-isolation issue, not this fix (the fix only touches `BotPlayer.cs`, which no test uses).
- No bench or tutorial run: this is a bot-only fix, and the brief asks for those only for a sim fix.

## Not done (per the brief)
- No merge into night, no golden re-take, no Turntable work.
- The golden range for flameouts is now 0-1 (Home's note).

## Unity / GPU log (this PC, UTC)
- **Unity open:** 22:44:57 → 23:14:33 (12-03 UTC), ≈ **30 min**, one editor (the office worktree). It was closed well before 02:00 UTC.
- **In that time:**
  - bot 20: 6 × about 4.3 min ≈ 26 min
  - editor tests: 4 runs, plus one script reload
- **GPU time** = Unity open time, ≈ 30 min. No ComfyUI or Blender.
- No Unity time went to the bisect points (789d838, 3cf8aba): the log and code analysis answered the question without them.
