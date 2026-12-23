# SYS-CARRY-1: table for the playground pack (version 3, limit 500)

**This replaces every earlier table.** The director set the limit at about 500, on Valheim's scale (12-23).
The other numbers are proposals. Nothing is play-tested. Keep every number tunable. The full list is `weights.csv`. Items not in the code yet have ids I made up.

**The pack**
- Places: 10 on the bar + **30** in the pack (today 20). **Still unanswered (12-23):** the director agreed to 20 on 12-16. Build with 20 until he answers.
- Weight limit: **500**.
- Worn clothes, his two guns and his tool have no weight. A spare gun in the pack counts.
- Something held in the arms or pulled on a rope does not count. The haul rules handle that already.

**Do not send this weight to `Walker.SetLoad`.** That curve slows him from 10 kg. Up to 500, the pack costs nothing.

**Over 500**
- He walks at 60% speed.
- No run, jump, dodge or climb.
- Stamina does not come back. It does not drain either.
- At **600** nothing more goes in.

**Taking things**
- Tap F may take him over 500, and the pack screen says so.
- Hold F stops at 500. It takes the small things first, and metal and stone last.

**The ones the playground has now**

| id | Weight | Stack |
|---|---|---|
| `stick` | 2 | 50 |
| `kindling` | 0.5 | 50 |
| `cobble` | 2 | 50 |
| `tin` | 1 | 10 |
| `bar` | 0.5 | 20 |
| `officer` | 1 | 10 |
| `injector` | 1 | 2 |

- `stick` stacks to 50 where the wood rules are on, 10 elsewhere, as today.
- He carries 2 injectors at most.

**Never in the pack:** a log, a round, a crate. Each is one load, 200 on this scale. A log's haul weight in the code stays as it is.
