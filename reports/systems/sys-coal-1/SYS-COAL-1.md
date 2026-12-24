# SYS-COAL-1: coal at home, as a comfort only

**OLD. Answered by the director on 24 Dec and replaced by SYS-COAL-2.** Yes to the 7-minute log. No to coal that only holds the fire.

Systems, 24 Dec 2026, version 5 (the cold and the clock corrected after the Checker's notes: the game's night is 6.5 degrees colder than I first used, and 10 minutes long). A proposal, for the director through the Lead. Picture: `SYS-COAL-1_sheet.png`. Sums: `sums.py`. Nothing here was run in Unity.

**The rule in one sentence:** coal keeps the fire alive, wood keeps him warm.

**Decided, 24 Dec:** fires at home may burn coal, as a comfort only. **On record from the Lead:** a coal heater can end the night feeding, and that feeding is the tension the director approved to try.

## 1. Weak points first

1. **The night feeding is already gone in the game, before any coal.** A log flames about 50 minutes in shelter, and the night is 10. He lays logs at dusk and is done. So coal is not the real danger to the tension. The log is.
2. **The coal rule only means something if logs burn shorter.** Question 1 asks for that. If the answer is no, coal at home gives nothing he can feel.
3. **Shorter logs undo a wish of the director's.** On 17 Dec they asked that wood last three times longer in the fire for the same warmth (commit `7abc8ed3c`, through the Lead). My rule keeps that for sticks. For logs it takes back more than the wish gave: 17 minutes before it, 50 now, 7 with my rule. It also costs wood: about 4 logs a night for one fire, two thirds of a big tree.
4. **Coal does less than on the card they approved.** That card's picture showed a coal heater burning until morning. Here coal only keeps the fire alive.
5. **It needs new code, not only a setting.** My first version changed two settings. That was wrong: they also set the heat, and forest fires use them too.
6. **Every comfort takes some fear away.** With coal, one missed feeding does not hurt him. Without it, he loses almost half his health. That is the comfort, and also its price.
7. **It is a small gift for a new material.** The big reasons for coal stay the turret and the engines.
8. **I counted a calm, closed hut.** Wind and a blizzard were not counted. Both make every number harder.

## 2. What wood does today

From the fire's own rule in the code. The night lasts 10 minutes.

| Piece | Flames in shelter | Flames in the night wind, 6 m/s | Feedings in a night, in shelter |
|---|---|---|---|
| Wreck piece, 1.8 cm | 3.1 min | 1.3 min | 5 to 6 trips, as decided for the crash night |
| Stick, 2 cm | 3.7 min | 1.5 min | about 3 |
| **Log, 10 cm** | **50 min** | 20 min | **0 after dusk** |
| Round, 25 cm | 3.5 hours | 1.4 hours | 0 |

- **Where the "two feedings a night" came from:** the plan of 11 Dec, a big round each 7 minutes. The code has moved on since. My pages SYS-VEHICLE-1 and SYS-DEMAND-1 repeated the old plan as if it were true. I have corrected them.
- **One log alone does not hold a fire.** It takes two or more. So one feeding means two logs.

## 3. First, wood: a log should last 7 minutes

**My proposal:** no piece in his fire flames longer than 7 minutes. So the night asks for two feedings: at dusk, and once in the dark.

| Piece, in shelter | Today | Proposed |
|---|---|---|
| Wreck piece | 3.1 min | The same |
| Stick | 3.7 min | The same |
| **Log** | **50 min** | **7 min** |
| Round | 3.5 hours | 7 min. It gives more heat than a log, not more time |

- **The heat stays as it is.** Only the wood burns away faster. That is how the rule of 17 Dec works too (`fuelLastsMul`), only the other way round. So a good fire stays as warm as it is.
- **Everything up to 3 cm thick is unchanged.** Those pieces flame under 7 minutes already.
- **In the open wind** of the night, 6 m/s, a log would last about 3 minutes, not 20. So he needs a wall or a roof round the fire. **That makes an open fire less dependable, and the director wants fire to be dependable.** A frozen core thaws in 2 minutes beside a fire, so one log just covers it.
- **What is less true to life:** a real log outlasts a stick by far more, and here it gives up most of its heat for nothing.
- **Undoing the x3 alone is not enough.** A log would still flame 17 minutes, longer than the night.

**What the coder must keep out of it:**
- **Forest fires** do not change. They have their own burning, and I leave `lifeS` and `lifePow` alone.
- **The crash fires** keep their own time. Some are laid to last longer than 7 minutes, and the big ones are made of logs. So the wood laid at the crash needs a mark that says "not capped".
- **The far-away fire** (`WoodFireAway.cs`) works out burning by itself and needs the same limit. Else a fire lasts longer when he walks away.

## 4. Then, coal: it holds the fire

1. **Coal does not light by itself.** He lays it on burning wood.
2. **5 loose lumps hold a bed for one night.** That is one place in the pack, weight 50. More lumps do nothing.
3. **The bed gives +4 degrees.** A good wood fire gives about +29 in the crash logs. In version 3 I asked for +8. That came from a night that ran too slowly in my sums. +4 is enough.
4. **A log laid on the bed catches** within 30 seconds. No match, no kindling. That is already the game's rule for hot embers.
5. **No new building.** Coal goes on the fire he has.
6. **Not on the crash night.** There is no coal yet.

**What one mistake costs him**, in made clothes, in a closed hut, with 7-minute logs:

| | Wood only | With a coal bed |
|---|---|---|
| **Fed at dusk and once more** | Warm all night | The same |
| **The second feeding comes 1 min late** | Warmth falls to 59. No health lost | Warmth falls to 71. No health lost |
| **The second feeding is missed** | **45 health lost** by dawn | Warmth falls to 20. No health lost |
| **No wood at all that night** | Dead after 3.4 min | Dead after 4.6 min |

At the coldest hour he feels +14 at a good fire, -10 at a coal bed, and -14 with no fire.

So a man with coal still gets up for wood. If he misses one feeding, he has a bad night and lives. If he brings no wood at all, coal does not save him.

**This makes question 1 harder.** With 7-minute logs and no coal yet, one missed feeding costs almost half his health. It is a near thing: with logs of 6.5 minutes he dies after 9.3 minutes. With coal he then still loses 18 health. Today, with 50-minute logs, neither can happen.

**A warmer suit takes away most of what coal gives.** SYS-WRECK-2 proposes a flight suit of +9. The same missed feeding, with 7-minute logs:

| | Wood only | With a coal bed |
|---|---|---|
| Made clothes, +6 | **45 health lost** | Warmth falls to 20 |
| **Flight suit, +9** | **Warmth falls to 9. No health lost** | Warmth falls to 51 |

So coal matters most before he has the suit. With no wood at all he still dies in the suit, after 4.3 minutes without coal and 6.1 with it. If the director says yes to both pages, coal must come first.

## 5. The other ways I looked at

| Coal does this | Feedings left in the night | Why not |
|---|---|---|
| Burns hot until morning (my first idea) | 0 | The Lead's worry, exactly |
| Burns twice as long as wood | 0 | 14 minutes is already longer than the night |
| Burns hotter, as long as wood | 1 | A good fire already warms him. He would not feel it |
| **Holds a small bed (my pick)** | **1** | Its cost: one mistake is forgiven |

**The limit to remember:** anything at home that gives full heat for more than 10 minutes ends the night feeding.

## 6. What it means for the rest

- **The turret stays the reason for coal.** It burns a crate of 20 lumps a night. The bed takes 5.
- **On coal, the turret needs no refill at night.** Then the fire is the only thing he still has to feed in the dark. That is a reason to keep it.
- **Wood stays in use to the end.** Every night needs logs, also in a rich home.
- **Machines:** a coal bed is a small fire, and they notice it as one. No special rule.
- **When the feeding may end:** later, when a machine at home does it for him. That belongs to automation, which is not designed.

## 7. Not verified

- The burn times come from the code's formula. They fit two tests: Coder 2's table of split logs, and Coder 3's wreck wood. Nobody has timed a log in the camp itself.
- The night's cold follows the game's log, down to -20.5 (`../cold_rules.py`), and clothes give +6. The hut is taken as free of wind.
- That the heat stays the same is read from the code, not run.
- The +4, the 5 lumps and the 7 minutes are first tries.
- Whether getting up once in the night is fun. The director approved it only to try.

## 8. Questions for the director

1. **Should a log burn 7 minutes, so he feeds the fire once in the night?** My pick: yes. **It takes back more than your wish of 17 Dec gave.** Then you asked that wood last three times longer. A log flamed 17 minutes before that, 50 now, and would flame 7. Sticks keep your three times. In the open night wind a log would last 3 minutes, not 20. **It is also dangerous:** without coal, one missed feeding costs almost half his health. Today a load laid at dusk is still burning the next night, and nothing pulls him out of bed. If you like the calm night, say no, and coal at home can wait.
2. **Does coal only hold the fire, with wood still needed for warmth?** My pick: yes. **The card you approved showed a heater that burns until morning. This does less.** It forgives one mistake and does not end the feeding. With the flight suit of SYS-WRECK-2 he needs that help much less.
