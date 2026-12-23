# SYS-CARRY-1: table for the playground pack (version 2, stick now 0.3)

**This replaces the first table (limit 50).** The director wants a pack that does not frustrate (12-23).
Nothing here is approved or play-tested. Keep every number tunable. The full list is `weights.csv`. Items not in the code yet have ids I made up.

**The pack**
- Places: 10 on the bar + **30** in the pack (today 20).
- Weight limit: **100**.
- Worn clothes, his two guns and his tool have no weight. A spare gun in the pack counts.
- Something held in the arms or pulled on a rope does not count. The haul rules handle that already.

**Do not send this weight to `Walker.SetLoad`.** That curve slows him from 10 kg. Under 100, the pack costs nothing.

**Over 100**
- He walks at 60% speed.
- No run, jump, dodge or climb.
- Stamina does not come back. It does not drain either.
- At **150** nothing more goes in.

**Taking things**
- Tap F may take him over 100, and the pack screen says so.
- Hold F stops at 100. It takes the small things first, and metal and stone last.

**The ones the playground has now**

| id | Weight | Stack |
|---|---|---|
| `stick` | 0.3 | 50 |
| `kindling` | 0.1 | 50 |
| `cobble` | 1 | 20 |
| `tin` | 1 | 10 |
| `bar` | 0.3 | 20 |
| `officer` | 1 | 10 |
| `injector` | 0.5 | 2 |

- `stick` stacks to 50 where the wood rules are on, 10 elsewhere, as today.
- He carries 2 injectors at most.

**Never in the pack:** a log, a round, a crate (about 35 each).
