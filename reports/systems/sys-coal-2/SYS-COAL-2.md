# SYS-COAL-2: coal is a better fuel, and that is it

Systems, 24 Dec 2026, version 3. New: section 5, how the fire counts whether it lasts the night. A crate is 100 minutes, not 90, because some wind always gets into a hut. **Approved by the director on 24 Dec: a crate lasts three nights, and the pickaxe needs one part from a machine.** It replaces SYS-COAL-1. Counted from the game's own cold rules. Not run in Unity, not played.

**Decided, 24 Dec:** a log burns 7 minutes, so he feeds a wood fire once in the night. Coal is only a better fuel: it burns longer and gives more heat. The end of feeding the fire every night is progress.

**The proposal: a crate of coal burns about 90 minutes in a good hut and gives 1.2 times the heat of wood. He feeds the fire every three days, and the fire tells him if it will last the night.**

Picture: `SYS-COAL-2_sheet.png`. Sums: `sums.py`, `wind.py`, `line.py`, each with its `_out.txt`.

## Weak points first

1. **Coal may come too early.** It lies only 5 to 8 minutes from the crash. He could have it on day two. Then the night feeding lasts one or two nights and he never misses it. Section 3 has my way out.
2. **With coal, a calm night at home asks nothing of him.** That is the reward, but it is also an empty night. See section 4.
3. **A fire that goes out unseen kills.** In made clothes and a closed hut: if it goes out at dusk and he does not relight it, he is dead in 3.4 minutes. After three quiet days he will have forgotten it. **No burning time prevents this**, because every hut lets in a different wind. So the fire must tell him (section 1).
4. **8 lumps of 20 are enough in a closed hut**, if heat goes by the share of the crate. So a clever player gets about a week from one crate, not three days. I would leave that to him. If it feels too cheap, a crate holds fewer lumps.
5. **He cannot bring coal home today.** Mining is not designed. The sledge takes only logs.
6. **On paper coal is far better than wood for its weight.** A crate weighs as much as one log and burns 13 to 14 times as long. In an engine it only goes twice as far. Real coal is not that much better. I choose it for the three days.

## 1. The two fuels

| | Wood | Coal |
|---|---|---|
| **One load on the fire** | 2 logs | 1 crate, 20 lumps |
| **Burns, in still air** | 7 minutes | **100 minutes** |
| **Burns, in a hut as tight as the crashed hull** | About 6 minutes | **89 minutes**, three days and nights |
| **Burns, in the open night wind** | 3 minutes | 40 minutes |
| **Heat, in a closed hut** | +29 | **+35** |
| **He feeds it** | At dusk and once in the night | **Every three days** |
| **He feels, at the coldest hour, in made clothes** | +14 | +20 |

- **Why 100 minutes:** three days and nights are 90 minutes. The game burns fuel faster in wind, and no wall stops all of it. In the hull a crate of 100 lasts 89. Fed by day there, it goes out by day, or so near dawn that he is safe.
- **In other huts it can still go out in the dark.** Walls that stop 59% of the wind make it 83 to 85 minutes. If he fed it in the first four minutes of the day, it goes out 5 to 7 minutes into the third night, and he dies if he does nothing. In a tighter hut that happens after a feeding at dusk. In a bad hut that stops only 25%, a crate lasts 72 to 76 minutes, and a feeding 5 to 14 minutes after dawn kills.
- **Wood has the same problem.** Two feedings, the first at dusk, last 11.9 minutes in the hull, 10.6 behind walls that stop 59%, and 9.4 at 42%. The night is 10. So "once in the night" holds only behind good walls.
- **So the fire tells him.** When he looks at it, one line says "Lasts the night" or "Will not last the night". The game counts it from the coal that is left and the wind that gets in. He adds coal at dusk, or he does not, but he knows. **Approved by the director on 24 Dec, in these words.** Section 5 says how it counts.
- **No special rule.** Each lump burns the full time and gives its share of the heat, like any piece of wood. Fewer lumps give a weaker fire, not a shorter one.
- **Coal needs a burning wood fire to catch.** That is all it needs from wood.

**What the extra heat gives him:**

| In made clothes, the fire fed all night | Wood | Coal |
|---|---|---|
| Closed hut | Warm | Warm. No difference |
| Bad walls, a quarter of the wind kept out | Warmth falls to 24 | Stays full |
| No walls at all | **Dead after 7.6 minutes** | Lives, but loses 28 health |
| Highest closed camp without harm | 150 m | 225 m |

**Why not hotter:** at 1.4 times, he sleeps in the open field without harm. Then he needs no walls.

## 2. What it costs

| For three nights | Wood | Coal |
|---|---|---|
| Fuel | 12 logs, two big trees | 1 crate |
| Work | About 8 minutes of chopping, near home | A way of 10 to 16 minutes there and back, and the mining |
| He needs | An axe | A pickaxe, a crate, a sledge |

- **One trip with the sledge brings 4 crates.** That is 12 nights of fire. The work moves from every night to one trip.
- **The turret wants the same coal.** It burns a crate every night it runs. With both, a trip lasts 3 nights. So he goes out again, or saves coal by using less of the turret.

**Wood stays useful:**
- It lights every fire, also the coal fire.
- Walls, floors, crates, the sledge and the tools are made of it.
- It is the fuel for every camp away from home. The 5 loose lumps his pack may hold are not enough: with them alone he is dead after 7.6 minutes, in a closed hut. **In the flight suit they are enough,** and warmth falls to 26. Then wood is less needed on trips.

## 3. How coal stays an upgrade

**My pick: the pickaxe needs one part that a machine drops.** So he must win a fight first. It is already decided that machines drop parts and wrecks give metal. **This changes my own older pages:** SYS-PRICE-1 has the pickaxe at 4 metal and 2 sticks, and SYS-DEMAND-1 has wreck metal and sticks. It would become 4 metal, 2 sticks and 1 part.

- **Then the order is:** nights with wood, the first raid, a turret that burns wood and falls short (decided 23 Dec), the pickaxe, the coal, and then the quiet fire and a turret that keeps up.
- **Its bad side:** a player who avoids every fight never gets coal. For him the feeding stays.
- **The other way:** put the coal farther away. But the first turret needs coal within a walk from home. So I would not.

## 4. What the night at home asks of him then

**My pick: nothing new on a calm night.** He earned it. He sleeps, or works at the bench. A new chore in place of the old one would take the reward back.

**Trouble comes on some nights, and he can see it coming:**

| | What it asks | Where it stands |
|---|---|---|
| **A raid** | Hold the base and load the turret | The raid is decided. How often is not |
| **A scout sees an open fire** | Close the hut, or fight | Decided, never on the first night |
| **A blizzard** | Wind gets in through a gap or a broken wall. In the open the fire burns up to 4 times as fast. He must close the gap | **New, my proposal** |
| **The next camp, away from home** | Wood, walls and feeding all over again | Follows from the numbers above |

So the feeding does not leave the game. It moves out to where he goes next.

## 5. How the fire counts whether it lasts the night

**Decided by the director, as the Lead reported it:** the words show when he looks at the fire from close by. Feeding stays by hand. The answer can change when something around the fire changes. And he must be able to plan for a blizzard tonight.

**The weak points of this first:**

1. **"Lasts the night" speaks about the fire, not about him.** Behind walls that keep out only a quarter of the wind, he dies in a blizzard before 03:00, beside a wood fire that burns all night.
2. **It tells him tonight's weather for nothing.** Whoever looks at the fire at noon learns that the night will be bad. A later forecast tool must then give more than that.
3. **Two answers are not enough for wood.** Two logs burn about 6 minutes in a good hut, and the night is 10. So a wood fire would say "Will not last the night" every evening.

**What the count takes:**

| | What exactly |
|---|---|
| **The fuel on the fire** | How long the pieces that burn now, or that will catch, still last. Not the pile beside it |
| **The wind that reaches the fire** | Through the walls and the roof as they stand now |
| **Tonight's wind, hour by hour** | From now to 07:00. Not only the wind of this moment |
| **The time** | By day it counts the rest of the day too |

**When it counts again:** fuel laid on or taken off, a wall, door or roof opened, closed or broken, and when the weather to come changes. Nothing else moves it, so it does not flicker with every gust.

**What tonight's weather does.** Fuel the fire needs at dusk to reach the morning, in minutes of still air:

| Walls keep out | Ordinary night | Late blizzard, from 01:00 | Blizzard all night |
|---|---|---|---|
| 85%, no gap | 11 | 13 | 15 |
| 76%, as the crashed hull | 12 | 14 | 18 |
| 59%, a small gap | 13 | 18 | 23 |
| 25%, bad walls | 16 | 24 | 34 |

- **In a good hut a blizzard costs little.** Behind bad walls it doubles the fuel. So closing the wall is worth more than fuel.

**One evening as an example.** Coal with 17 minutes left at dusk, walls that keep out 59%, a blizzard comes and blows all night:

| What happens | What the fire says |
|---|---|
| The same evening before an ordinary night | Lasts the night |
| A blizzard is coming, the air is still calm | **Will not last the night** (it would go out at 03:38) |
| He closes the gap, to 85% | Lasts the night |
| Or he adds coal | Lasts the night |
| A machine breaks the wall again | Will not last the night |

**When tonight is worse than now, it says the truth about tonight.** It says so while the air is still calm. **My proposal: then a second line gives the reason, "The wind will rise tonight".** It shows only if the same fuel would last an ordinary night. Otherwise he looks for a fault in his hut that is not there.

**My proposal for wood: a third answer, "Lasts the night if you feed it".** It counts the wood that he carries or that lies beside the fire, fed piece by piece. If that is not enough either, it says "Will not last the night". "Lasts the night" alone always means that he may sleep. SYS-FINDS-2 needs this answer too: the thin wood in the small wreck never lasts the night by itself.

**Can the game know the coming wind?** I read the code, I did not run it.

- **In the crash world: yes.** Every night has the same wind there. It rises to 6 m/s at about midnight.
- **With the changing weather that is written but not used there: also yes.** One seed always gives the same weather (`WeatherSim.cs`). A copy can run ahead to the morning. A coder must confirm that.
- **Then no answer turns out wrong because of the weather.** That is a must. If it lies once, he stops believing it.

## 6. What a coder would need

- A lump as a piece of fuel with its own burning time and heat. Not a change to the wood settings: forest fires use those.
- The far-away fire must use the same time (`WoodFireAway.cs`).
- The line on the fire, counted as in section 5, for wood and for coal. In the last 10 minutes the flames sink as well.

## Not checked

- **Guesses:** 100 minutes, 1.2 times, 20 lumps, the pickaxe part.
- **That a part of a crate gives the same part of the heat** is my reading. Nobody ran it.
- **The blizzard is a guess in part.** Its wind (15 m/s) and length come from the weather code: 10 to 14 minutes with its rise and fall. That it starts at dusk, and that the air is as cold as in an ordinary night, are my guesses. Snow that falls into the fire is not counted.
- The time to mine a crate is not known.

## For the director

Decided on 24 Dec: a crate lasts three nights, the pickaxe needs a part from a machine, and the fire says in words if it lasts the night.

1. **May the fire give a third answer, "Lasts the night if you feed it"?** My pick: yes. The other choice is the two answers alone. Then either a wood fire says "Will not last the night" every evening, or "Lasts the night" counts the wood beside it too, and he sleeps while the fire goes out.
2. **When only tonight's weather is the reason, does the fire say so: "The wind will rise tonight"?** My pick: yes. The other choice is the two answers alone. Then he sees that it will not last, but not why.
