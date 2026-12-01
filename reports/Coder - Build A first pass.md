# Coder: Build A, first pass (items 1, 3, 5, 6, 8)

Status: built on `night/engine-draft1-unity`, **not committed**. It compiles with 0 console errors. Edit-mode tests: 23 pass, 1 skipped (the casino-words test, as before).
Spec: `reports/Systems - Loop v3.md`. Not started: item 2 (raid size and gap from shipping; it goes behind one function), item 4 (Power Stroke as the airstrike, per the Lead's update), item 7 (the nest).

## What changed
| Item | What it does now | Where |
|---|---|---|
| 5 Tier gate | A stage clear is a gift pick only. **Tier 1 complete** = all 17 techs in columns 0–2 of techs.csv. That grants the first breach charge. `CanBreach` stays false before it, even with a charge left over. The HUD line shows "finish the tier 1 research (N left)". | `Fight.OnResearch`, `Tier1Left`, `CanBreach`; the call is removed from `Shift.Pick`; `Progress.Tick`; `HudFight`; `Engineer` (seal prompt) |
| 8 Pressure | 1 in 4 Siphons per raid is a **biter** that goes for the Driver from any range. A Knocker that is hit **charges**: 3 s at double speed, passes buildings, hits for 15 and knocks the Driver back. Regen starts after 8 s (was 6), at 3/s (was 5). Siphon carry is 10 (was 6). | `Gleaner` (`biter`, `chargeT`, `MoveTo(rush)`), `Engineer.Knock`, `Fight` constants |
| 1 Tell | A raid now starts with 5–7 s of red pulsing sunlight and a rising rumble ("THE GROUND SHAKES ... from the north"). With a Knocker it lasts 8 s and is stronger ("SHAKES HARD ... something heavy"). Then "RAID!", and the swoop into Fight mode. | `Fight.RaidTick`, `TellTick` |
| 3 Report, bounty, wrecks | Each raid ends with one line: "RAID HELD: 9 down, 0 ore lost, 1 wrecked, BOUNTY +15 iron (8-16, x3 at 1 in 10)" or "RAID LOST: 7 got away with 57 ore, you went down". **Held** = the Driver stayed up and at most a quarter of the raiders got away. That is one swappable rule (`Fight.RaidHeld`), for Systems to tune. The bounty spills where the last raider fell. After each raid, a glowing marker spins over every wreck and goes away when the wreck is mended. | `Fight.EndRaid`, `RaidHeld`, `WreckMarker` |
| 6 Bot fights for real | The bot switches to Fight mode (H) to defend and to breach, then switches back. It turns at a human rate and needs 0.3 s to react to a new target. Its aim starts about 7° off and settles to about 1.8° over 0.8 s, lags a moving target, and is worse while walking. Every shot is a real raycast. The old perfect `BotShoot` and the shooting from Build mode are gone. | `BotPlayer.AimAndFire`, `Fight.BotFire` |

## 40-minute bot runs (speed 8)
| | Before (50ecd0a) | Run 2 (13:41) | **Run 3 (13:58, final)** |
|---|---|---|---|
| Raids, held/lost | 15, no report | 14, 9/4 | 15, **6/9** |
| Downs | 0 | 0 | **10** (none in the first 3 raids; first down at 16.6 min) |
| Gun hit rate | perfect aim | 35% | 68% |
| Knocker charges / hits on the Driver | n/a | 21 / 0 (stuck on drills) | 12 / 4 |
| Ore stolen | 66 | 140 | **794** |
| Tier 1 complete, sides open | n/a, 4 sides open by minute 28 | 34.8 min, 2 | 32.7 min, 2 (one breach, won) |
| Buildings wrecked | 10 | 82 | 25 |

Two bugs found in run 2 and fixed before run 3:
- Charging Knockers stopped to chew any drill in their path, so 76 drills were wrecked and no charge reached the Driver.
- The raid report counted breach kills as raid kills.

## What Systems should look at (tuning, not code)
- Pressure now **overshoots**: 10 downs in 15 raids, against the target of about 1 down per 5 raids late in tier 1.
- Several raids end with 0 kills and 12–14 Siphons escaping with 100+ ore. The bot was downed, or was mid-burn when the raid hit. A burn doesn't stop for a raid, for the bot or for a person.
- Easy knobs: `Fight.BiterEvery` (4, try 5 or 6), `Gleaner.ChargeHit` (15), the regen numbers in `Fight`, and Siphon carry (10).
- Raids are 12–14 Siphons with 2 Knockers from minute 12, because Attention sits at 90–100. Item 2 (the tension director) will set these.
- The bot reached tier 1 complete at about 33 minutes; Systems expects about 2:08 for a person. The bot researches fast. Its run is a ceiling, not a target.

## Notes
- Player text keeps today's words ("Gleaners", "Brute", "breach charge"); the renames are the GM's task #7.
- Logs: `GrandEngine/PlaytestLogs/bot_2026-12-01_13-58-26.txt` and the matching session_*.jsonl (events `raid_end`, `tier1_complete`, `knocker_charge`, `knocker_charge_hit`).
