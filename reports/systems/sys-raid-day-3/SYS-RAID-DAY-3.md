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
6. **Walls are not counted.** The approved road allows them. The build menu of Coder 4 (`coder4/walls-cw-1`, not on by default) can already make this same box in the crash world: 2 sticks, and it comes full. This was read in the code, not tried. So the player could make more boxes.
7. **In today's build he must fill up twice:** once before he lights the fire, once before he runs. That build still stops at 6 spare. If he forgets the second time, he runs with about 85 rounds. When the cap is out of the game, one fill of all ten is enough.
8. **How often a person hits is a guess.** The bot's kills fit about 15% to 33%.

## The box, read from the code at `first-raid-fun-12-20`

| | Number | Where |
|---|---|---|
| Magazines in a new box | 10, so **450 rounds** | `GridBuild.cs`, `boxFullMags` |
| How near he must stand | 1.4 m | `boxTakeM` (also in the scene file) |
| Speed | one magazine every 0.4 s | `boxBeatS` |
| When it is empty | it stays empty | `BoxesTick` |

- **It fills only his spare magazines.** He still reloads by hand, 2 s each.
- **The cap on spare magazines goes away** (decided by the director on 25 Dec, not built yet: `spareMagsMax` is still 6 in the build he played). Magazines are a pack item that stacks, 6 in a slot (the Lead's reading of the director's "until 6"). He carries as many as he has room for in his ten slots. My count below was made with 6 spare. More can only help him, so the fight results are a lower limit.
- **In that raid he placed the box himself.** So the code gives no fixed place for it at a sleeper.

## Does he hold until the ice is off?

300 counted fights for each number. The fight is the one from SYS-RAID-DAY-2, not changed. **He needs 0.4 s to aim at the next machine. The 100% depends on that:** with 1 s it is 80%.

| Shots that hit | 128 rounds, no box (bot run 1) | 128 and the box | Rounds he uses with the box |
|---|---|---|---|
| 15% | 0% | 51% | 308 |
| 20% | 0% | 93% | 266 |
| **25%** | **3%** | **100%** | **230** |
| 30% | 24% | 100% | 202 |
| 40% | 92% | 100% | 164 |

- **At one hit in four he kills about 29 of 53 machines.** Nine times in ten he uses fewer than 260 rounds.
- **He starts with 71, 128 or 313 rounds: with the box the result is the same.**
- He needs about 245 rounds in all. **So one fill before the fight (315 rounds) does the same as standing by the box:** 47% at 15% hits, 93% at 20%, 100% at 25%. He is free to move in the fight.
- **Below one hit in four, time kills him and not the ammo.** The machines come faster than he drops them.

## What he has left for the run

At one hit in four, 128 rounds and the box: 348 are left. Without the cap he can carry all of them. With today's cap of 6 it is 315. Without the box he had none.
**Until the cap is out of the game, he must stand by the box once more before he goes.** Six magazines take about 2.4 s.
**After that he need not come back.** He can take all ten magazines before he lights the fire: 4 s, and 2 slots with the 2 he brought. The price is pack space. **Open:** the director wants the ammo cases at the crash to stop at 6 magazines. Nobody has said if the box here stops at 6 too. If it does, he must come back to it as today. If he leaves some, he must stand by the box once more before he goes.

## One thing Coder 3 needs: where the box stands

**My pick: beside the ice block, about 2 m from its side, one step from where he stands in the last seconds.**
He fills up there before he lights the fire. He comes back there for the last blast, takes any magazines he left, takes the core and runs.
In the fight itself he does not need the box. (The first version of this page put it at the fight spot. That was a weaker reason.)
The blast in the code hurts only machines, so it does not break the box. I did not check if the machines attack it.
This is a pick, not a count. The next ten bot runs will show if it works.
