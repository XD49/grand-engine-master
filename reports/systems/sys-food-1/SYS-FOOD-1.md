# SYS-FOOD-1: how food works (three options)

For the director to pick one. Nothing is built. **Every number marked (P) is my proposal.**
Picture: `SYS-FOOD-1_sheet.png`. The sums: `sys_food1_sim.py`.

**The thing to differ from:** Valheim gives three food slots, each raising max health and max stamina on a timer.

**What all three share:** no hunger, no slots, no bigger bars, one food at a time, no timer icon. He never has to eat.

**My pick: A, hot food,** with two changes to the Lead's idea (section 2).

## 1. Cons first

**About all three**
- **Food does little on a calm first evening.** The careful player never needs a tin. He keeps both.
- **The stamina half does almost nothing that evening.** Walking costs no stamina. It pays when he climbs or runs.
- **There are only two tins.** Nothing in the game makes more food. Without a second source, food is a wreck find and not a system. See question 2.
- **These are sums, not a play.** The climbing and stamina values are from Coder 6's current branch.

**About A, hot food (the Lead's idea)**
- **As first written, it does nothing on a wall.** Stamina does not come back while he hangs; it only drains. A faster refill gives 0 extra seconds on a 15 s climb.
- **Reheating can become a chore.** If he must place the tin, wait and pick it up, he does that before every trip.
- **Cooling hardly matters on the first evening.** The best play is to eat at the fire just before he leaves. Cooling only counts on trips of a few minutes.
- **Code cost: medium.** Each tin needs its own heat, which changes every second, is saved, and stops tins from stacking. Items can already carry their own value (axe wear, in `Inventory.cs`), so it is not a new system.
- **It is weakest in an emergency.** A cold tin gives nothing.

**About B, body fuel**
- **He cannot easily see how much is left.** Breath alone is a rough sign.
- **There is no choice in it.** He eats before every trip, because it never goes to waste.
- **It softens the first night most.** The greedy player with a patrol loses 0 health instead of 26.

**About C, borrowed strength**
- **It punishes eating.** Some players will feel cheated by the weak time after it.
- **It is close to a potion.** Instant stamina is the least realistic of the three.
- **It can kill.** Eaten too early, the weak time hits him far from the fire.

## 2. Option A: hot food (my pick)

*Food is heat he carries. Eat it hot, or it is only a tin.*

1. **Heating:** a tin in his pack warms by itself while he stands at a fire, 15 s (P). No placing, no button.
2. **Cooling:** it loses heat at the same "feels like" cold that he does. Wind and blizzard are already in that number.
3. **Eating:** hold a key 1.5 s (P). It gives +8 degrees and +2 stamina a second for 30 s (P). A half-hot tin lasts 15 s.
4. **On the wall:** the +2 works everywhere, also while he climbs. This is my main change.
5. **The body shows it:** the tin steams from his pack and the steam thins as it cools. After eating, his breath is thick and the frost pulls back.

**How long a tin stays hot (P)**

| It feels like | Time until cold | Heat left after a 4 min walk |
|---|---|---|
| -5 | 15 min | 73% |
| -10 | 7 min | 45% |
| -18 (23:00, first night) | 4 min | 0 |
| -29 (blizzard) | 2.5 min | 0 |

**My two changes:** it heats by itself, which removes the chore. The stamina works on the wall, which gives climbing a reason to eat.

**Why I pick it:** it makes the fire matter more, it follows our rule that things react to heat, and the player can guess the rule without being told. Neither of the others needs the fire.

## 3. Option B: body fuel

*Food is fuel. The body burns it only when it needs it.*

1. He eats it cold or hot, any time. No heating.
2. It holds 40 s of burning (P). It burns only while he is losing warmth or stamina.
3. While it burns: +5 degrees and +1.5 stamina a second (P). By a fire it stops and waits.
4. Different from Valheim: no clock. Rest is free, and hard work uses it up.
5. The body shows it: thick, fast breath while it burns, thin breath when it is gone.

**Code cost:** small. One number on the body.

## 4. Option C: borrowed strength

*Food gives now and takes back later.*

1. He can eat it anywhere, also hanging on a wall with one hand.
2. At once: +60 stamina, and +8 degrees for 20 s (P).
3. Then 40 s weak: -3 degrees, and stamina returns at a third of the speed (P).
4. Different from Valheim: it is a loan, and the skill is when to take it. Be at a fire when it ends.
5. The body shows it: a flush and strong breath, then heavy steps and shaking hands.

**Code cost:** small to medium. A state on the body, plus an eating move on the wall for Art.

## 5. Numbers

The coat (+3) is on in every row, because it is decided. One tin is eaten.

| | No food | A hot | B fuel | C loan |
|---|---|---|---|---|
| **In the open before he shivers** | | | | |
| 21:00 | 41 s | **60 s** | 57 s | 53 s |
| 23:00 | 35 s | **50 s** | 48 s | 45 s |
| Blizzard | 20 s | **30 s** | 25 s | 27 s |
| **Climbing, bare hands** | | | | |
| Full bar to empty | 15 s | 22 s | 20 s | **25 s** |
| Same, but he starts very cold (warmth 14) | 11 s | 16 s | 14 s | **20 s** |
| Rest needed on a ledge in a 30 s climb | 21 s | 9 s | 9 s | 9 s |
| **Running, full bar to empty** | 60 s | 90 s | 96 s | 96 s |

C is counted at its best moment. Eaten too early, it gives less.
A very cold man climbs a shorter time because the game already lowers the top of his stamina bar below 50 warmth. Food that warms him helps there too.

**The two evenings** (Level Designer's routes, my finds, game health rate, bites not counted)

| | No food | A hot | B fuel | C loan |
|---|---|---|---|---|
| Careful: health lost | 0 | 0 | 0 | 0 |
| Careful: tins left | 2 | 2 | 2 | 2 |
| Careful + 20 s patrol: seconds shivering | 7 | 7 | 0 | 0 |
| Greedy: seconds shivering | 25 | 23 | 12 | 25 |
| Greedy + 20 s patrol: health lost | 26 | **26** | 0 | 2 |

- **A leaves the danger in.** The greedy player rushes out before his tin is hot, so it cannot save that trip.
- **B and C forgive that mistake.** He can eat straight from the body he found it on.
- **Careful + patrol with A:** his fire stop before that trip is 13 s, and the tin needs 15 s. He leaves 2 s too early. If he waits for the steam, he eats it hot, gets about 25 more warmth and does not shiver.

## 6. Day two and later

| | A hot | B fuel | C loan |
|---|---|---|---|
| **Long walks** | Sets how far he can go and still have a hot meal. A new fire on the way (matches) resets it. | Eat and forget. Lasts longer in mild weather. | Kept for trouble. |
| **Climbs** | Heat it at the foot of the wall, eat, climb 22 s. A reason to camp below a climb. | Eat at the start. | Eat on the wall when the arms shake. |
| **Blizzard** | +9 s in the open. It cools in 2.5 min, so it is a short dash. | +5 s. | +6 s, then a weak time in the worst place. |
| **Better food later** | Holds heat longer, or gives more. A lined flask can be a bench item. | More fuel. | Smaller debt. |
| **Risk of going stale** | Medium: one more stop at the fire. | High: always the same habit. | Low. |

## 7. Questions only you can answer

1. **Which one: A, B or C?** My answer: A, with the two changes.
2. **If A: may he refill the empty tin with snow and heat it as hot water?** My answer: yes, at half strength (+4 degrees, +1 stamina). Then the tin is a tool he keeps, and food never runs out. The con: it is free warmth before every trip, so it must stay weak.
3. **Does food also heal?** On 12-14 you said health comes back only from food. The game now gives health back by itself when he is warm. My answer: leave healing out of food for now, and decide it with the health bar.
