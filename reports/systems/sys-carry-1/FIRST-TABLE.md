# SYS-CARRY-1: final table for the pack (version 4)

**This replaces every earlier table.** Nothing is play-tested, so keep every number tunable. The full list is `weights.csv`. Items not in the code yet have ids I made up.

**Decided by the director, 12-23**

| | |
|---|---|
| **Places** | 10 on the bar + 30 in the pack = 40 |
| **Limit** | 500. Up to 500 the pack costs nothing |
| **Top** | 600. Nothing more goes in |
| **Over 500** | Slow walk. No run, no jump, no dodge. Stamina does not come back |
| **Climbing over 500** | Allowed, at **double** the stamina |
| **No weight** | Worn clothes, his two guns and his tool. A spare gun in the pack counts |
| **Heavy on purpose** | Only metal and stone blocks |
| **Left in a wreck** | It stays until he comes back, and the save keeps it |

**Start values (mine)**
- Slow walk: 60% speed. Walking over 500 does not drain stamina either.

**What "double" covers (my reading, on your numbers of today)**

| On the wall | Up to 500 | Over 500 |
|---|---|---|
| Moving, a second | 6.5 | 13 |
| Holding still, a second | 2 | 4 |
| A leap on the wall, or a push-off | 12 | 24 |
| Catching a face in the air | 8, and 2 for each m/s | 16, and 4 for each m/s |
| Slopes he climbs on hands, for each metre up | 0.5 | 1 |

- Resting on a slope gives nothing back over 500.
- A full bar is about 15 s of climbing, and about 8 s over 500.
- A leap on the wall counts as climbing. The jump from the ground stays off.
- If he goes under 500 on the wall, the normal costs return at once.

**What this changes in your build** (read at `e0ea28d49`, not run)
- The rule is set to `NoRunNoRest`. It should be `Slow`, with 0.6 and 600 as they are.
- `Slow` sets `NoTake`, so he cannot take hold of a wall. That must go: he can climb now.
- `FreeClimber.Drain` looks like the one place for the double. The catch also checks if he has enough stamina, so it needs the double cost too.
- 30 places in the pack is already in your settings.

**Do not send this weight to `Walker.SetLoad`.** That curve slows him from 10 kg.

Something held in the arms or pulled on a rope does not count. The haul rules handle that already.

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
