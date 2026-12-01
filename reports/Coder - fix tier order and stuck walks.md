# Coder: task #2, two bug fixes (tier order, stuck walks)

Date: 2026-12-01. Branch `night/engine-draft1-unity`. Not committed (the Lead commits).

## What changed
| File | Change |
|---|---|
| `GrandEngine/Assets/_Game/Scripts/Pacing.cs` (`Check`) | **Tiers are a ladder now.** A tier counts only once the tier before it is reached. Before, opening sides by winning breaches "reached" tier 2 (2 sides) and tier 3 (3 sides) ahead of tier 1 Automation. |
| `GrandEngine/Assets/_Game/Scripts/BotPlayer.cs` (`WalkTo`) | **The bot walks round the engine.** If the straight line to a target crosses the 31 × 31 engine block, it goes via one or two of the block's corners (18.5 m out). The old walk loop is now `Step`; its sidestep and 30 s teleport stay as a safety net. Bot only: the player is unaffected. |

Correction to my state report: the stuck walks were **not** caused by the relic. The slice 2 logs (2026-11-30) show the same stuck walks with the old graybox plinth, up to 9 per run. They happened whenever the bot crossed from the south side to the north seal or back.

## How I tested
- Recompiled in the open Editor: 0 errors.
- Ran one bot run, `BotPlayer.Run(8, 40)`, in Play mode on the Graybox scene. Log: `GrandEngine/PlaytestLogs/bot_2026-12-01_13-14-43.txt`.
- Console after the run: 0 errors, 0 warnings.

| | Before (20-min run, 04-23-16) | After (40-min run, 13-14-43) |
|---|---|---|
| Teleports (stuck walks) | 3 | **0** |
| Tier order in the PACE line | 2 at 0:09, 3 at 0:15, then 1 at 0:19 | **1, 2, 3 at 0:22, then 4 at 0:28** |
| Breaches won | 2 | 3 (all 4 sides open) |
| Console errors | 0 | 0 |

## 40-minute baseline (for later comparisons)
- **Stages:**
  - stage 6 reached;
  - stages 2, 3, 4, 5 and 6 began at 5.3, 13.9, 22.4, 31.9 and 39.3 minutes.
- **Engine:**
  - 68 burns: 66 shipped, 2 flameouts, 0 meltdowns;
  - 1,865 bars;
  - shifts short/clean/perfect/over: 17/126/111/37;
  - engine level 10.
- **Fight:**
  - 15 raids, 220 kills;
  - 66 ore stolen out of 4,132 strikes (1.6%);
  - 0 downs, 0 engine bites, 10 buildings broken.
- **Strikes:** 11 called (short/clean/perfect/over: 2/1/7/1), killing 36.

## Things I noticed (not fixed, for the loop work)
- **Tiers 1 to 3 now land together at minute 22.** By the time Automation is researched, the breaches have already opened 3 sides. Tier 4 follows at minute 28. With side-opening as the tier trigger, tiers 2 and 3 mean little in a 40-minute game. This is for Systems: the tier conditions belong in the loop numbers.
- **Research is slow:** 9 of 26, with 0 labs. The bot's fixed build order never got to labs this run.
- **Fights are still too safe for the bot:** 0 downs, 0 engine bites, every breach won.
