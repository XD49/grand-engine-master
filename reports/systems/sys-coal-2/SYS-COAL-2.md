# SYS-COAL-2: coal is a better fuel, and that is it

Systems, 24 Dec 2026, version 4. Section 5 now follows the newest decision: the fire counts the wind as it is now, and tonight's weather waits for the sleeper verdict. A crate is 100 minutes, not 90, because some wind always gets into a hut. **Approved by the director on 24 Dec: a crate lasts three nights, and the pickaxe needs one part from a machine.** It replaces SYS-COAL-1. Counted from the game's own cold rules. Not run in Unity, not played.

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

**Decided by the director:** the words show when he looks at the fire from close by. Feeding stays by hand. The answer changes when something around the fire changes. **Until the sleeper verdict it counts the wind as it is now.** Tonight's weather and a forecast come after the verdict.

**The weak points of this first:**

1. **Counting only the wind of now, it says yes too easily.** The wind rises at midnight, so near the limit "Lasts the night" is wrong. The table below shows by how much.
2. **"Lasts the night" speaks about the fire, not about him.** Behind bad walls he can freeze beside a burning fire.
3. **Two answers are not enough for wood.** Two logs burn about 6 minutes in a good hut, and the night is 10. So a wood fire would say "Will not last the night" every evening.

**What the count takes now:**

| | What exactly |
|---|---|
| **The fuel on the fire** | How long the pieces that burn now, or that will catch, still last. Not the pile beside it |
| **The wind that reaches the fire** | The wind of now, through the walls and the roof as they stand now |
| **The time** | From now to 07:00. By day it counts the rest of the day too |

**When it counts again:** fuel laid on or taken off, a wall, door or roof opened, closed or broken, and when the wind changes. It takes the mean wind of the last minute, so it does not flicker with every gust.

**One evening as an example.** Coal with 12 minutes left at dusk:

| What happens | What the fire says |
|---|---|
| A wall stands open, the walls keep out 25% | Will not last the night |
| He closes it, to 85% | Lasts the night |
| Or he adds coal | Lasts the night |
| A machine breaks the wall again | Will not last the night |

**For the Lead: what does "the wind as it is now" mean?** Fuel the fire needs at dusk on an ordinary night, in minutes of still air:

| Walls keep out | By the wind of the moment | By the ordinary night's known wind | If he has just enough by the first, the fire goes out at |
|---|---|---|---|
| 85%, no gap | 10.4 | 11.2 | 06:07 |
| 76%, as the crashed hull | 10.7 | 12.0 | 05:40 |
| 59%, a small gap | 11.2 | 13.4 | 05:02 |
| 25%, bad walls | 12.2 | 16.1 | 04:17 |

- **My pick: the wind of the moment.** It is what the director said, and it is the simplest to build. In a good hut it misses by less than an hour of game time.
- **The other choice: the ordinary night's wind.** Then it is right every ordinary night. But it already looks ahead, and that was put off.

**After the verdict: tonight's weather.** This part waits. It is kept here so that it need not be counted again:

| Walls keep out | Ordinary night | Late blizzard, from 01:00 | Blizzard all night |
|---|---|---|---|
| 85%, no gap | 11 | 13 | 15 |
| 76%, as the crashed hull | 12 | 14 | 18 |
| 59%, a small gap | 13 | 18 | 23 |
| 25%, bad walls | 16 | 24 | 34 |

- **In a good hut a blizzard costs little.** Behind bad walls it doubles the fuel.
- By the code, the game can know the coming wind. I only read that.

**My proposal for wood: a third answer, "Lasts the night if you feed it".** It counts the wood that he carries or that lies beside the fire, fed piece by piece. If that is not enough either, it says "Will not last the night". "Lasts the night" alone always means that he may sleep. SYS-FINDS-2 needs this answer too: the thin wood in the small wreck never lasts the night by itself.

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

The second question, "The wind will rise tonight", is taken back. It is a forecast, and that waits for the verdict.
