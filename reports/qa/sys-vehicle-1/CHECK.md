# Check: SYS-VEHICLE-1

**PASS WITH NOTES.** The sums hold and the cons come first. One new decision overtakes it, two lines go against locked rules, and many rules are not among its five questions.

Checked: `reports/systems/sys-vehicle-1/` at `9a2511ece` (report, sheet, sums run again), the five memory files you named, and the code facts at `778901e77`.

1. **A decision made after the report is not in it.**
   - `game-concept-12-23` (`96096d348`, 8 minutes later): one weapon system for hand gun, base turret and vehicle mount, with the same items, slots and mods.
   - The gun mount (line 67) takes his own gun with its mods, which fits. Turrets are not mentioned.
2. **"On foot he goes to 50°" is out of date** (line 8, and the sheet).
   - `free-climb-by-gear`, 22 Dec: bare hands climb to 60° from the start.
3. **"A running engine counts as a fire" makes no exception for the train** (line 113).
   - `train-system-approved`: raiders don't hunt trains. They target only the wagon that players ride.
4. **The train row adds a rule to a locked design** (lines 38 and 39): rail wheels found on a dead train and brought home by the crawler.
   - This is not in `train-system-approved`, and it is not asked in section 9.
   - The sheet shows it beside "The design approved on 5 December".
5. **"The second base" has no live decision behind it** (lines 9, 40, 165).
   - The memory about finding a second base is marked superseded. The later outpost fire is only a proposal.
   - Question 1 depends on it. I am unsure whether the director still counts on a second base.
6. **Upgrading a module is not answered.**
   - `game-concept-12-23`: vehicles must be "able module upgrade able too".
   - The frame has a level (line 55). The report does not say whether a module has one.
7. **The swarm has two walking speeds.** Line 115 calls 2.2 m/s "about his walking speed". The 22 min walk in line 20 uses 1.67 m/s.
8. **"They catch him on a 10° slope" rests on 0.1 m/s** (line 115). The sum gives 1.9 for the swarm and 1.8 for the loaded sled with a sledge.
9. **Three crawler numbers are not in the sums:** 4 m/s, about 25°, and "one night costs 8 of its 12 logs" (line 169). Only the general line "every vehicle number is mine" covers them.

## Rules the director was never asked

Section 9 asks five things: after base two, same logs, no speed modules, never lost, a night in the crawler. The report says it is a proposal, but these rules are not put to him as questions:

| Rule | Line |
|---|---|
| Four steps, and each vehicle brings home the part for the next | 33 to 39 |
| Engine vehicles cost metal and a core of their tier | 39 |
| Only logs in the tank, not sticks | 51 |
| Free slots 1, 2, 3, 4 by rarity (guns are undecided too, as it says) | 59 |
| Every module's drawback, such as the heater raising notice from 40 to 60 m | 63 to 71 |
| Level gives pulling power, not speed | 99 |
| Modules are swapped only at home | 101 |
| Machines never drop a vehicle or module | 107 |
| No skill level limit on vehicles. Guns have one | 109 |
| A running engine draws machines like a fire | 113 |
| 25 s cold start, 5 s warm | 114 |
| No random breakdowns | 118 |
| Seats: 2 on the sled, 4 in the crawler | 43, 123, 124 |
| The crawler breaks pond ice | 136 |

Rule 1 under "Cannot carry over" is wider than question 3. The question is about speed only, but line 105 is headed "stacking multipliers". He asked for "the same system" as weapons, so he may not expect that.

Matches: walk and sled times, both builds, slopes, fuel, bites and the breaker's charge agree with the sums. The sheet agrees with the text. The code facts on the sledge are right. What is untested is said in section 8.
