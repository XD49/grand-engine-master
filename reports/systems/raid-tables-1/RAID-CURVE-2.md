# RAID-CURVE-2: the raid curve with numbers

The table stands in the [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit), tab **Raid curve**. The numbers are Systems' stand-ins. The rules behind them are on [RAID-CURVE](../sys-sheet-1/RAID-CURVE.md).

![The raid curve](RAID-CURVE-2_picture.png)

## Weak points first

1. **Nobody has played it.** The lines are counted. The game still runs its fixed raid.
2. **After 110 seconds it is harder than today's raid.** Today stops at 84 machines. This one has no last wave: 98 at 120 s, and 203 at 180 s.
3. **It never lets up after the core is free.** The raid clock starts when he is found, about 20 s into the thaw. With a full fire the core is free about 100 s into the raid. Until then both raids have sent 53 machines. Today's sends its last wave at 108 s. This one goes on until he escapes. With a weaker fire he stays longer and meets more.
4. **Tier 2 may be far too much.** It sends 141 machines in the 100 s until the core is free, and 171 in 120 s. Today's whole raid is 84.
5. **Level 1 is easy to escape.** 10 seconds behind rock is enough. The director agreed to 30 seconds when every raid started at 60. Only level 3 keeps that.
6. **If he is not in the light, the siege stays small.** Only 29 machines come in 120 s.
7. **The most alive at once is not in the lines.** If he kills slowly, fewer machines come.
8. **Ring 2 differs from ring 1 only by the charger.** No other machine exists yet.

## How I chose the numbers

- **Level 3 begins at 60.** That is where every find puts him today.
- **Siege 1 follows the raid he found fun.** At 30, 60, 90 and 108 s today sends 5, 18, 40 and 84. The curve sends 6, 20, 41 and 68.
- **The siege adds attention from the moment he is found,** not from the lighting of the fire.
- **Level 5 has 15 machines in a wave and 40 alive.** Today's last wave has 16, and 40 is today's most.
- **Ring 1 has the charger with every 8th wave.** Today it comes once, with wave 8.

The sums are in [sums.py](sums.py). A test in the sheet's own checks compares its numbers with the sheet.

## Decided before, and kept

- One curve. The level sets how much comes, and the place sets what comes.
- A raid never ends by killing.
- Exploring starts at level 1.
- Bosses stand outside the curve.
- One big machine after every five small ones.

## Numbers that need the director

| # | Number | Stand-in | If higher |
|---|---|---|---|
| 1 | How many levels | 5 | Smaller steps |
| 2 | Attention where each level begins | 20, 40, 60, 75, 90 | Later pressure, longer hiding |
| 3 | Machines in a wave | 3, 5, 9, 12, 15 | Harder |
| 4 | Seconds between waves | 20, 17, 13, 10, 8 | Easier |
| 5 | Most alive at once | 10, 18, 26, 34, 40 | Harder for a slow shooter |
| 6 | Start level, siege tier 1 | 1 | Harder from the first second |
| 7 | Start level, siege tier 2 | 3 | The same |
| 8 | Start level, entering a running daughter foundry | 4 | His ammo runs out sooner. Why 4: [SYS-DAUGHTER-1](../sys-daughter-1/SYS-DAUGHTER-1.md) |
| 9 | Where ring 2 begins | 1,500 m | More land with ring 1 |
| 10 | The charger comes with every ... wave | 8 in ring 1, 4 in ring 2 | Fewer chargers |

**One question:** may a level 1 raid be escaped in 10 seconds? My pick is yes: a small raid, a short escape. If no, level 1 must begin higher, or hiding must work more slowly.

## Not checked

- Nothing was run in the game.
- The drawing cost of a raid that never stops was not measured.
