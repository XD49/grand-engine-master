# SYS-CARRY-1: first table for the playground pack

First numbers, ahead of the page. Nothing here is approved or play-tested. All numbers are to be tuned in play.
The full list is `weights.csv` (id, weight, stack). Items not in the code yet have ids I made up.

**The pack**
- Places: 10 on the bar + 20 in the pack, as today.
- Weight limit: **50**. One weight is about 1 kg, but some light things count more for their size (a stick is 0.25 kg of wood and weighs 0.5 here).
- Everything on him counts: pack, bar, guns, ammo and worn clothes.
- Something held in the arms or pulled on a rope does not count. The haul rules handle that already.

**Do not send this weight to `Walker.SetLoad`.** That curve slows him from 10 kg, so a normal pack would punish him all the time. Under 50, the pack costs nothing.

**Over 50**
- He walks at 60% speed.
- No run, jump, dodge or climb.
- Stamina does not come back. It does not drain either.
- Back to normal at 50 or less.

**Taking things**
- Tap F may take him over 50, and the pack screen says so. **At 75 nothing more goes in** (added after the trip sums: without a top, one slow trip with everything nearly matches the sledge).
- Hold F stops at 50.

**The ones the playground has now**

| id | Weight | Stack |
|---|---|---|
| `stick` | 0.5 | 50 where the wood rules are on (10 elsewhere, as today) |
| `kindling` | 0.1 | 20 |
| `cobble` | 2 | 10 (today 5) |
| `tin` | 1 | 5 |
| `bar` | 0.3 | 10 |
| `officer` | 1 | 5 |
| `injector` | 0.5 | 2, and 2 at most |

**Never in the pack:** a log, a round, a crate (about 35 each).
