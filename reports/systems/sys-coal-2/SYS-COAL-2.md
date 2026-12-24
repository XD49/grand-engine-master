# SYS-COAL-2: coal is a better fuel, and that is it

Systems, 24 Dec 2026. A proposal. It replaces SYS-COAL-1. Counted from the game's own cold rules. Not run in Unity, not played.

**Decided, 24 Dec:** a log burns 7 minutes, so he feeds a wood fire once in the night. Coal is only a better fuel: it burns longer and gives more heat. The end of feeding the fire every night is progress.

**The proposal: a crate of coal burns 90 minutes and gives 1.2 times the heat of wood. He feeds the fire every three days.**

Picture: `SYS-COAL-2_sheet.png`. Sums: `sums.py`, `sums_out.txt`.

## Weak points first

1. **Coal may come too early.** It lies only 5 to 8 minutes from the crash. He could have it on day two. Then the night feeding lasts one or two nights and he never misses it. Section 3 has my way out.
2. **With coal, a calm night at home asks nothing of him.** That is the reward, but it is also an empty night. See section 4.
3. **A fire that goes out unseen kills.** In made clothes and a closed hut: if it goes out at dusk and he does not relight it, he is dead in 3.4 minutes. After three quiet days he will have forgotten it. The fire must show that it is running low.
4. **Half a crate is enough in a closed hut.** A clever player halves the price. I would leave that to him.
5. **He cannot bring coal home today.** Mining is not designed. The pickaxe waits for the director's yes. The sledge takes only logs.
6. **On paper coal is far better than wood for its weight.** A crate weighs as much as one log and burns 13 times as long. In an engine it only goes twice as far. Real coal is not that much better. I choose it for the three days.

## 1. The two fuels

| | Wood | Coal |
|---|---|---|
| **One load on the fire** | 2 logs | 1 crate, 20 lumps |
| **Burns, behind walls** | 7 minutes | **90 minutes**, three days and nights |
| **Burns, in the open night wind** | 3 minutes | 36 minutes |
| **Heat, in a closed hut** | +29 | **+35** |
| **He feeds it** | At dusk and once in the night | **Every three days** |
| **He feels, at the coldest hour, in made clothes** | +14 | +20 |

- **Why 90 minutes:** a day and a night are 30 minutes. So the fire goes out at the same hour he fed it, three days later. If he feeds it by day, behind walls, it never goes out in the dark. With 75 minutes it could.
- **No special rule.** Each lump burns 90 minutes and gives its share of the heat, like any piece of wood. Fewer lumps give a weaker fire, not a shorter one.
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

**My pick: the pickaxe needs one part that a machine drops.** So he must win a fight first. It is already decided that machines drop parts and wrecks give metal.

- **Then the order is:** nights with wood, the first raid, the pickaxe, the coal, and then the turret and the quiet fire together.
- **Its bad side:** a player who avoids every fight never gets coal. For him the feeding stays.
- **The other way:** put the coal farther away. But the first turret needs coal within a walk from home. So I would not.

## 4. What the night at home asks of him then

**My pick: nothing new on a calm night.** He earned it. He sleeps, or works at the bench. A new chore in place of the old one would take the reward back.

**Trouble comes on some nights, and he can see it coming:**

| | What it asks | Where it stands |
|---|---|---|
| **A raid** | Hold the base and load the turret | The raid is decided. How often is not |
| **A scout sees an open fire** | Close the hut, or fight | Decided, never on the first night |
| **A blizzard** | Wind gets in through a gap or a broken wall. The fire burns up to 2.5 times as fast, and he must close it | **New, my proposal** |
| **The next camp, away from home** | Wood, walls and feeding all over again | Follows from the numbers above |

So the feeding does not leave the game. It moves out to where he goes next.

## 5. What a coder would need

- A lump as a piece of fuel with its own burning time and heat. Not a change to the wood settings: forest fires use those.
- The far-away fire must use the same time (`WoodFireAway.cs`).
- A sign of a low fire. For example, in the last 10 minutes the flames sink, and a word stands there when he looks at it.

## Not checked

- **Guesses:** 90 minutes, 1.2 times, 20 lumps, the pickaxe part.
- **That a part of a crate gives the same part of the heat** is my reading. Nobody ran it.
- **The blizzard at home** I did not count. The 2.5 is the wind of a normal night, 6 m/s. A storm is stronger.
- The time to mine a crate is not known.
- Two older pages still say that coal only holds the fire: SYS-DEMAND-1 and SYS-VEHICLE-1. I correct them when these numbers are approved.

## For the director

1. **Does one crate of coal keep the fire for three days and nights?** My pick: yes. The other choice is one day and night: then he still feeds it every day, but never in the dark.
2. **Does the pickaxe need a part from a machine?** My pick: yes. The other choice is metal and sticks only: easier, but he may have coal on day two, before wood has asked anything of him.
3. **Is a calm night at home allowed to be easy once he has coal?** My pick: yes, with raids and blizzards on some nights. The other choice is a new small task every night.
