# Coder: playtest checklist (after every build)

Use it for every build, from bot runs and from human playtests. Copy the table into the build's report and fill it in.

## 1. Before you play
- [ ] Build label in `Progress.cs` matches the release name.
- [ ] The exe starts, with no console errors in the first minute.
- [ ] Bot run: `BotPlayer.Run(8, 40)`, saved to `GrandEngine/PlaytestLogs/`.

## 2. Bot numbers (40 game minutes)
| Check | Pass when | Result |
|---|---|---|
| Console errors | 0 | |
| Stuck walks or teleports | 0–1 | |
| Place fails | 0 | |
| Tier times (PACE line) | In order, and near the targets | |
| Burns: shipped / flameouts / meltdowns | Mostly shipped | |
| Shifts: short / clean / perfect / over | Perfect 30–60% (bot timing error 0.035) | |
| Raids, kills, stolen ore | Ore lost < 15% of mined | |
| Downs, engine bites, cracks | Some pressure (not all zeros), integrity > 50% | |
| Strikes called / stored | Strikes get used, not just stored | |

## 3. Feel (by a person; the bot can't judge these)
| Question | How to measure | Result |
|---|---|---|
| **Time to first fun** | Minutes until the first "oh nice" moment (first ship, first surge, first kill). Target under 2 minutes. | |
| **Dead moments** | Any stretch over 30 s with nothing to decide or do. Note the minute and what you were waiting for. | |
| **Difficulty** | Downs, near misses and engine cracks per raid. Too easy, right, or too hard? | |
| **Did the loop happen?** | Tick each: Build → Tend → Raid → Strike, in one sitting, without being told. | B ☐ T ☐ R ☐ S ☐ |
| **Tending while building** | Did you rev and ship without stopping your build? Fun or a chore (1–5)? | |
| **Raid moment** | Surprise or annoyance? Did the switch to third person feel good? | |
| **Strike** | Did you call one? Did a perfect feel worth it? | |
| **Would you keep playing?** | Yes / no, and why. | |

## 4. North star check
- Did third person feel like part of the game, or a visit?
- Did the fights feel like a swarm (Helldivers), or a few stragglers?
- Was building quick and arcade, or a Factorio chore?
- Any casino word visible to the player? (It must be none.)

## 5. Write-up
- Three lines: best moment, worst moment, one fix to try next.
- Mark the minute of each moment with F9 in game, so the telemetry log lines up.
