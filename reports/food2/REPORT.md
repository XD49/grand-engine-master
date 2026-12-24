# FOOD-2: food and injectors live in the pack (12-24)
Branch `coder4/food-2`, on `survival/one-1` `1e017d397`. Code: `b6622bbb0`; gates and stills were made from it.

## Cons first
- **The signs and the cold are still the old HUD.** On 24 Dec it was decided: signs small at the top with a shortening line, and the cold as a second, amber bar. Here the signs stand at the bottom left with a countdown, and the cold is frost on the life bar. Not built in this job.
- **Four numbers the director was never asked about:** eating takes 3 s, food heats by the fire in 20 s, it heats on its own once it is set down, and he cannot begin to eat for 5 s after a hurt.
- Setting food down by the fire shows no arm movement. It is wired, but its time (`act.reachS`) is 0, so the food is simply there.
- With the test panel open, 1 to 9 jump to the lanes and pick no food. That is the playground's own rule. The food's message now says to close the panel first.
- On a 16:10 screen the longest line of the state list is drawn smaller (16 px instead of 20), so it stays out from under the pack. On a very small window it goes down to 10 px, which is hard to read.
- The night stills are very dark: only the fire's surroundings can be read.
- Not decided by the director: "a meal gives stamina when too heavy too". It is on, as it was, and has its own row.
- Nobody has played it. It is in the playground only.

## What it does
| Key | What |
|---|---|
| F | takes food or an injector into the pack |
| 1 to 0 | takes it in the hand |
| Q | puts down what is in the hand |
| E | sets the food in the hand by the fire to heat |
| Z | eats it, or the hot one by the fire |
| X | uses an injector |

With the pack open, the state list stands to the left of it. His left arm eats and injects.

## Gates
| Gate | Result |
|---|---|
| Food rules, tests | 26 of 26 |
| Food, two Plays in one Unity | passed (`reports/food1/food_gate.txt`) |
| Pack | passed, two Plays (`reports/pack1/pack_gate.txt`) |

The first run of the food gate failed on 13 lines. Its robot pressed 1 with the test panel open, so the tin never came into his hand. The gate now closes the panel first.

## Stills, in `reports/food1/`
- `pack_open_state_list.png`, and the same on 16:10: `pack_open_state_list_16_10.png`
- `night_eating.png`
- `fire_bar_heating.png` (before: `fire_tin_heating.png`; it always showed a ration bar)
- `day_hot_meal.png`, `day_under_roof_injector_going_in.png`
