# Coder: R1c (retune 4, seed 2, 80 min, bot_hold_side 0 vs 1)

Status: **not committed**. Tests: 28 pass. Knobs: retune 4 (raid scale 2.0, surge ramp 0.03 up to 0.25, strain_per_raider 2, max_alive 30, wave_gap 18, wave_hold_strain 80, biter_every 7), `world_seed` 2, new 3rd small iron vein at (-8, wall-9).
Logs: `GrandEngine/PlaytestLogs/bot_2026-12-01_18-57-03.txt` (hold 0), `bot_2026-12-01_19-29-29.txt` (hold 1).

## Verdict: holding the raid side passes the temporary bands; not holding fails
| Band | Target | Hold 0 | Hold 1 |
|---|---|---|---|
| Raids held | ≥ 1 in 3 | **0 / 4** | **5 / 7** |
| Downs | ≤ 1 per 2 raids | **3 in 4** | **0 in 7** |
| Raid points at 0:40 | 26–32 | 32 | 30 |
| Raid points at 1:20 | 34–42 | (run hung) | 42 |
| Kills per raid | about double with hold | 7.5 | 27.7 (3.7×) |
| Gun hits | | 33% | 60% |
| Peak Strain > 90 | < 10% | 12% | 0% |
| Peak Strain > 50 | ≥ 40% | 42% | **2%** (now too calm) |
| Copper carried | under ~60 | 0–81 | 67 at the end |

Hold 1 RAID lines (raiders / killed / shots / hits / fire_s): 16/14/89/43/18, 22/12/198/40/40 (lost), 26/24/130/74/26, 35/25/167/83/33, 28/14/213/59/43 (lost), 33/29/141/96/28, 36/24/195/87/39. Hold trips 7 (one per raid). 2 nests made, 2 killed; 6 strokes called.

## Findings
- **Standing at the raid side is the whole difference.** Without it the bot arrives late (fire_s 9–19 per raid), hits 33%, and loses every raid. With it, fire_s 18–43 and 60% hits. So the raid size now fits a player who goes to the tell.
- **Hold 1 is now too calm on Strain:** Peak over 50 only 2% of the time (band ≥ 40%), mean Peak Strain 15. Raids are held, but they never feel close. Raids could grow a little, or `strain_per_raider` could go back up.
- **The 3rd iron vein works:** "third iron drill to a chest" was built in both runs (skipped in R1b). Hold 1 got to the gear and circuit lines and 13 techs; tier 1 has 4 left at 1:20.
- **Hold 0 run hung at 38 min (a bot bug, not the game's):** after 2 downs in raid 4 (36.5 min) the bot dropped everything it carried, then sat in "burning" for 42 min. The engine was full, but nothing shipped, research stopped at 8, and no more raids came (haul froze at 1574, Strain 0). The rows up to 36 min are valid (4 raids). Cause not found yet; likely the burn loop waiting on an engine state after a down. Not fixed.

## Fix after R1c: the bot freeze
- Cause: while the Driver is downed, `Engineer.Update` skips input, so a "hold F to ship" press made in that moment was lost. The bot's burn loop pressed only once, so it waited forever while the engine sat in Burning.
- Fix (`BotPlayer.Burn`): wait while downed; if still Burning 2 s after a ship press, press F again; let go of a rev after 6 s. The DIRECTOR line now shows "ship re-presses N".
- Checked live (no unit test; it needs the whole scene): 6 downs mid-burn, the bot kept shipping; 3 forced lost presses, the bot re-pressed and every burn finished. Edit-mode tests pass.
