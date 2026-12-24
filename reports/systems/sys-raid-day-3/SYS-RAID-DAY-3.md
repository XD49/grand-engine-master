# SYS-RAID-DAY-3: the raid count again, with the ammo box

Systems, 24 Dec 2026. Tier 1 only. Sheet: `SYS-RAID-DAY-3_sheet.png`. Sums: `sums3.py`, `sums3_out.txt`.
The director, 24 Dec: "Yes, ammo box at the sleeper". Nothing was run in Unity.

**Short answer: yes. At one hit in four a careful person holds until the ice is off, in all 300 counted fights. He uses about 230 rounds.**

## Weak points first

1. **The run home is still not counted.** With the box he can leave with a full load, but about 24 machines are alive and two more waves come. No bot has got home.
2. **With the box, ammo gives no tension.** Even the worst bot start (71 rounds) is enough. About 290 rounds are left over.
3. **The five cases at the crash are no longer needed for the fight.** They only help against the patrol and on the way.
4. **The box does not help slow hands.** If he needs 1 s to aim at the next machine, one hit in four holds only 80%.
5. **The patrol is not counted.** It killed two of the ten bots before they reached the fight. The box only helps if he gets to it.
6. **Walls are not counted.** The approved road allows them.
7. **My count takes him as standing by the box the whole fight.** If he must leave it, he has only what he carries.
8. **How often a person hits is a guess.** The bot's kills fit about 15% to 33%.

## The box, read from the code at `first-raid-fun-12-20`

| | Number | Where |
|---|---|---|
| Magazines in a new box | 10, so **450 rounds** | `GridBuild.cs`, `boxFullMags` |
| How near he must stand | 1.4 m | `boxTakeM` (also in the scene file) |
| Speed | one magazine every 0.4 s | `boxBeatS` |
| When it is empty | it stays empty | `BoxesTick` |

- **It fills only his spare magazines.** He still reloads by hand, 2 s each.
- **The raid he liked also let him carry 12 spare magazines** (`FirstRaid.cs`). The crash world allows 6. Only the box was decided, so I count with 6.
- **In that raid he placed the box himself.** So the code gives no fixed place for it at a sleeper.

## Does he hold until the ice is off?

300 counted fights for each number. The fight is the one from SYS-RAID-DAY-2, not changed.

| Shots that hit | 128 rounds, no box (bot run 1) | 128 and the box | Rounds he uses with the box |
|---|---|---|---|
| 15% | 0% | 51% | 308 |
| 20% | 0% | 93% | 266 |
| **25%** | **3%** | **100%** | **230** |
| 30% | 24% | 100% | 202 |
| 40% | 92% | 100% | 164 |

- **At one hit in four he kills about 29 of 53 machines.** Nine times in ten he uses fewer than 260 rounds.
- **He starts with 71, 128 or 313 rounds: with the box the result is the same.**
- He needs about 245 rounds in all, carried and in the box together. The box alone holds 450.
- **Below one hit in four, time kills him and not the ammo.** The machines come faster than he drops them.

## What he has left for the run

At one hit in four, 128 rounds and the box: 348 are left. He can carry 315 of them. Without the box he had none.
**He must stand by the box once more just before he goes.** Six magazines take about 2.4 s.

## One thing Coder 3 needs: where the box stands

**My pick: beside the place where he fights, 3 to 4 m from the fire, on the side away from the ice.** There he needs it for the longest time.
The spot beside the block, for the last seconds, is about 7 m from there. So he fills up first and then moves.
This is a pick, not a count. The next ten bot runs will show if it works.
