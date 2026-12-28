# SYS-FOOD-1: eat at the fire (version 2)

> **Replaced by `../sys-food-2/SYS-FOOD-2.md` (12-23):** cold food is allowed, food heals, and the time counts from the moment he eats.

The director's rule, 12-23: he eats at the fire only. This replaces the three options; they are in git at `9199881ba`.
Nothing is built. **Every number marked (P) is my proposal.** The sums: `sys_food1_sim.py`. Picture: the tin on `../sys-wreck-1/SYS-WRECK-1_sheet.png`.

## The rule

1. A tin is frozen when he finds it. Frozen, it does nothing.
2. He sets it at a burning fire. It is hot after 20 s and stays hot while that fire burns.
3. He eats it there. He is now **fed: +4 degrees and +2 stamina a second, for 90 s (P)**.
4. The 90 s run only while he is away from a fire.
5. Eating again only refills the 90 s. It never stacks. Nothing bad happens when it ends.

## Cons first

- **A careful player still does not need food on a calm first evening.** It makes his trips safer, not possible.
- **Waiting 20 s can feel long.** With the coat on, his fire stops are only 13-18 s. That is why the tin should keep heating while he is out: set it down, go, come back to a hot meal.
- **It does not help a long walk.** 90 s is about 150 m on foot. After that he needs a new fire, so matches matter more.
- **It softens greed if he is patient.** Greedy with a patrol loses 26 health. If he waits 20 s and eats first, he loses 0.
- **Only two tins exist.** Until other wrecks hold more, food is a rare find.
- **These are sums, not a play.** The climbing values are from Coder 6's current branch.

## The numbers

**Degrees, not a slower drain.** The game shows one "feels like" number, and everything that warms him is inside it. Degrees also stay weak in the blizzard. A 30% slower drain would give 29 s there instead of 24.

| Coat on, one meal | No food | Fed |
|---|---|---|
| In the open before he shivers, 21:00 | 41 s | **60 s** |
| Same, 23:00 | 35 s | **47 s** |
| Same, blizzard | 21 s | **24 s** |
| Bare-hand climb, full bar to empty | 15 s | **22 s** |
| Running, full bar to empty | 60 s | **168 s** |

- **The stamina must also work on the wall.** Stamina never comes back while he hangs. A faster refill alone would add 0 s to a climb.
- **The wall can be about 110 m from the fire.** Closer than that, he gets the whole 22 s.
- **Running is nearly free while fed.** A run costs 1.7 stamina a second and food gives 2. I think this is good: eat, then run. If it is too strong, give +1.
- **Two tins do not make the night trivial.** They cover 3 min, never at once, and add only 3 s to each blizzard trip. The hull and the fire still decide the night.

## The two evenings

Same routes and finds as SYS-WRECK-1. Bites are not counted.

| | No food | Fed for the trip after the pallet | Waits 20 s, fed for the pallet trip |
|---|---|---|---|
| **Careful:** health lost / seconds shivering | 0 / 0 | 0 / 0 | 0 / 0 |
| **Careful + 20 s patrol:** health / shivering | 0 / 7 | **0 / 0** | 0 / 10 |
| **Greedy:** health / shivering | 0 / 25 | 0 / 23 | 0 / 14 |
| **Greedy + 20 s patrol:** health / shivering | 26 / 45 | 26 / 43 | **0 / 34** |
| Done and warm, careful / greedy | 23:07 / 00:10 | 23:01 / 00:01 | 23:31 / 00:24 |

- **Careful:** at 20:34 he sets the tin by the first fire and fetches the pallet wood. He comes back, eats, and leaves at 21:24. He returns at 76, was 65. The second tin is still in his pack for the blizzard.
- **Greedy:** he rushes out for the 69 s pallet trip with the tin uneaten. He comes back at 14, eats, and his next trip ends at 57, was 41.
- **The lesson is simple:** eat before the big trip, not after it.

## How he knows

- **The tin:** frost melts off, then it steams and hisses. Hot is seen and heard.
- **The body:** the frost edge pulls back when he eats. His breath is thick and steaming while he is fed, and thin again when it ends.
- **One mark, yes, but no icon and no timer.** Breath is hard to see from behind and in snow, and he must know before he starts a climb. So the stamina line beside him turns warm orange while he is fed, and fades back in the last 10 s (P). The "feels like" line also says "hot food +4°", as it does for clothes.

## Day two and later

- **Climbs:** make a fire at the foot of the wall, eat, climb 22 s. Food and matches become the climbing kit.
- **Long trips:** each new fire is a place to eat. Tins and matches decide how far he goes.
- **Blizzard:** one short dash of 24 s instead of 21.
- **More food:** tins in other wrecks, as a reason to visit them. Better food can last longer; it never stacks.
- **Possible later gear, not in this job:** a flask that carries one hot drink.

## Different from Valheim

Valheim: three slots of farmed and cooked food, eaten anywhere, raise max health and max stamina.
Ours: one found tin, eaten only at a fire, gives one warm state and no bigger bars.

## One question for the director

**May the tin keep heating while he is away?** My answer: yes. It removes the waiting, and it gives him a reason to come back to the same fire. If the fire dies, the tin freezes again and is not lost.
