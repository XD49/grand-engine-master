# SYS-TUMBLE-1: what a tumble down a slope costs

![The four ways and the hang places](SYS-TUMBLE-1_sheet.png)

## Read this first

1. **That a tumble costs health is already decided.** On 23 December the Lead's rule was "42-60 slopes = tumble with damage by height lost". The director answered "Yes. Agree." (`free-climb-by-gear`; `DECISIONS.md` line 320 has the short form.)
2. **So the world is missing a link to a decision.** Way 1 below would undo it. Way 4 would change it.
3. **What is open is only how much.** He agreed to a cost by height lost. He did not agree to "the same as a fall". Ways 2 and 3 both go by height, so both fit his words.
4. **His yes was about running out of stamina.** A fall off a wall that ends on a slope fits it. A push off the slope is the player's own key, and his yes does not name it.
5. **Known hang places make a cost unfair.** There the game holds him, not his own mistake. One of them may cost about half his health.
6. Nothing was run for this page. I read the code and counted. The hang places are Coder 6's draft: seed 1 only, bare hands, test keys.

## What exists

- **The fall rule.** Nothing under 1.5 m. 10 health at 2 m. 10 more for each further metre. Half of that when he lands in more than 0.3 m of loose snow.
- Only "10 at 2 m" is the director's. The other three numbers are stand-ins from the code.
- **The playground's tumble uses the same rule.** It takes the height lost from top to bottom. How steep the slope is does not matter.
- A real drop on the way down is paid once. The tumble subtracts it.
- **The world takes health only for free falls.** It never listens for the tumble. A real drop inside a tumble does cost health in the world today.
- A tumble has three causes: no stamina left on a slope, a push off the slope, and a fall that ends on a slope. One link covers all three, so the push would cost health too.
- **Deep water is a gap, by reading.** A free fall into deep water does not hurt. The tumble does not know water, so one that ends in deep water would cost the full amount. **Whoever builds the link must not charge a tumble that ends in deep water.**
- The code tumbles him on faces up to 75 degrees. The rule of 23 December says 42 to 60, and a free fall above that. It matters only for way 3.

## The four ways

| | He learns | Kills from full health at | Against it |
|---|---|---|---|
| **1. No cost, as now** | Empty stamina on a slope is safe | Never | Undoes 23 December. Tumbling can become the quick way down |
| **2. The full fall rule** | Height is the danger, on a wall and on a slope | 11 m; 21 m in loose snow | A long tumble on a gentle slope hurts as much as a straight drop. That may feel too hard |
| **3. Softer on gentler slopes** | Steeper ground is worse | 21 m at 50 degrees; 15 m at 60 degrees; about twice that in loose snow | A second rule. He cannot read an angle well by eye |
| **4. Warmth in place of health** | A tumble makes the next hour colder | Never by itself | At a fire it costs almost nothing. The same slip on a wall costs health |

Stand-ins, all mine:
- Way 3 takes a third of the fall rule at 42 degrees and all of it at 75, in a straight line between.
- Way 4 takes as many points of warmth as way 2 takes of health.
- Stamina is no real choice for way 4. His stamina is already empty in the main case.

**Health lost, hard snow:**

| Height lost | Way 2 | Way 3 at 50 degrees | Way 3 at 60 degrees |
|---|---|---|---|
| 2 m | 10 | 5 | 7 |
| 4 m | 30 | 15 | 21 |
| 6 m | 50 | 25 | 35 |
| 8 m | 70 | 35 | 49 |
| 11 m | 100, dead | 49 | 70 |
| 15 m | dead | 69 | 98 |

Coder 2 once read two tumbles in the playground: health 100 to 68, and 100 to 62 (park, update 348). The heights are not given there.

One injector gives back 50 health. That is one 6 m tumble in way 2.

## At the known hang places (seed 1)

These are the places left **with** Coder 6's mend in (`0c04e061f`). The play branch does not have that mend yet, so it has more.

| Place | How he goes down | Today | Way 2 | Way 3 |
|---|---|---|---|---|
| (20.2, -229.0) | Out of stamina, tumble of about 6 m. **A guess, not read** | 0 | 52 to 54; about 26 in loose snow | 37 to 39; about 19 in loose snow |
| (20.2, -229.0) | Left Ctrl, free fall of 6.2 to 6.4 m, read three times | 54, 54, and 26 in loose snow | the same | the same |
| (134.8, -78.2) | Tumble of 0.7 m, read 5 of 5 | 0 | 0 | 0 |
| (19.9, -214.0) | Left Ctrl, free fall of 11.5 to 11.9 m. No tumble in 60 s | **105 to 109, dead** | the same | the same |
| (20.1, -163.9) | Left Ctrl, free fall of 10.2 to 10.5 m. Tumble not read | 92 to 95 | the same | the same |

- At (20.2, -229.0) getting off by key costs about half his health today. Way 2 would make waiting there cost about the same.
- Way 1 is today's column. Way 4 takes way 2's number from warmth.
- Way 3 is counted at 61 degrees, the face where he hangs. The slope below it is not known.
- **The worst places are not about tumbles.** Left Ctrl is the key that gets him off a hang. At (19.9, -214.0) it kills him from full health today, whichever way is picked.
- At two places on seed 2 left Ctrl cost no health in 48 tries. The mend ends both hangs.
- Seeds 2 and 3 have no list of left-over hang places yet.

## How it sits with the decided rules

- **Make it hard:** ways 2 and 3 add a danger. Way 1 removes one.
- **Barefoot is harsh on purpose:** ways 2 and 3 fit. Neither makes him slower.
- **Free climb by gear:** no gear catches him, so gear does not change any of the four.
- **Realistic world:** only the environment has to be realistic. Way 3 is closer to a real slide, but that is no reason by itself.
- **16 December:** a stumble was agreed as a slide with a "small hurt". That is a stumble while walking. The 23 December rule is later and is about climbing.

## My pick

**Way 2, the full fall rule.** It fits what he agreed to, the playground has it, and one rule is easier to learn than two. If he finds long tumbles too hard after playing, way 3 is the softer step.

I would not switch it on before the tumble at (20.2, -229.0) is read. The game holds him there, so half his health would go through no fault of his.

## One item for the card

> **A tumble down a slope costs no health in the world yet. On 23 December you agreed that it should, by the height lost. How much?**
> - The same as a fall: 6 m takes half his health, 11 m kills (my pick)
> - Softer on gentler slopes: 6 m takes 25 to 35
>
> This also counts when he pushes himself off a slope and tumbles.
>
> Either way it is switched on only after one spot on seed 1 is checked. There the game can hold him on a slope, and the tumble may take half his health through no fault of his.

## Not verified

- No run was made. The table numbers come from `sums.py`.
- The code was read at `343d49fe9`. Coder 6 names the same places in the play commit `321f8f238`; I did not read that one. The Checker found the climber's files, `FallHurt.cs` and `MoveSettings.cs` the same on the play branch at `4ec04a121`.
- How often he tumbles in normal play is not known.

Code places, for whoever builds it: the tumble is counted in `FreeClimberSlope.cs` (`TumbleStep`, event `Tumbled`). The playground listens in `PlaygroundFreeClimb.cs` line 46. The world listens for falls only in `FallHurt.cs` line 35.
