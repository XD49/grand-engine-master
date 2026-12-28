# SYS-SMOKE-1: an indoor fire needs a way out for its smoke

26 Dec 2026. Third version, after two checks. A proposal on paper. Nothing is built, and nothing is built before the director has played the combined world.

![rooms](SYS-SMOKE-1_rooms.png)

## Weak points first
1. **There is no door piece today.** The build grid has the wall, floor, stair, ammo box and slab. A room he can walk into always has an open gap. So smoke matters only a little until a door exists.
2. **The camera may sit in the smoke.** He is seen from behind and above, and smoke gathers under the roof. If it is drawn thick, the player sees nothing. This needs a try in the Lab before anything else.
3. **The answer is tuned, not found.** I set how much smoke a fire gives so that one roof hole carries two logs. At twice as much, one hole only just does it, and the wreck's back room is smoky if the slit above its wall does not count. At 2.7 times, one hole fails. **A hut only 2 m high has almost nothing to spare:** 1.1 times. The first version of this page was wrong here: its fires were far smaller than the game's.
4. **An open doorway alone does not work for a log fire.** Smoke is at his face after about 36 s. A first hut can feel like a fault of the game.
5. **The wreck has a back room behind an inner wall.** On seed 1 his fire most likely lies there. Whether it gets smoky hangs on a 12 cm slit above that wall. See part 4.
6. **The rule needs to know what a room is.** On the build grid that is easy. In the hull, or in a hut that mixes grid pieces and poles, it is not.
7. **It is one more thing to learn.** The fire was made easy on purpose. The rule may only touch a fire under a roof, never one in the open.
8. **The smoke numbers are mine and worked out by hand** (`smoke.py`). Only the fire sizes come from the game's logs.
9. Coder 2's ROOF-1 page with the five lines on smoke is not pushed yet. I read the code at `399ce7671` instead.

## 1. How Valheim does it
| | What it does | Source |
|---|---|---|
| What smoke is | Real balls in the world, about 0.84 m across. Beams can block them, and they push each other. | [1] |
| What makes it | Campfire, bonfire, hearth, brazier, smelter, blast furnace, kiln, hot tub. Really about one ball every 2 s, and only while a player is within 64 m. | [1] |
| Where it goes | Up at 0.75 m/s with a small random drift. It starts to vanish after 60 s. The game keeps 100 balls at most, and the oldest go first. | [1] |
| Where it gathers | Under the roof. A closed room fills from the top down. | [3] |
| What it does to him | "Smoked": 2 health a tick while he stands in it. The page does not say how long a tick is. | [2] |
| Can it kill | Yes. One page says it can kill a sleeping player, another that a fire with no vent will kill you. Neither says how fast. | [3] [4] |
| What it does to the fire | A fire that cannot make smoke for 4 s stops working. | [1] |
| What counts as a way out | Any gap about 1 m wide. Smaller gaps hold the balls back. | [1] [4] |
| Big rooms | No chimney is needed if the room has enough space. | [1] |
| Weather | Rain on a fire without a roof stops it. Strong wind stops it when it has less than 70 % cover. | [2] |

**What players build:** a hole in the roof over the fire, with a small raised roof above it. The rain stays out and the smoke leaves by the open sides [4]. Shafts that run sideways work worse than upright ones [1].

**What makes it good:** the hole that saves him from smoke lets the rain in. So he must design the roof, not only place it. That is the part worth taking.

**What I would leave out:** the balls. They cost physics, they stick, and players argue about gap sizes on the forums. But the director said "just like valheim", so this is question 1 and not my call.

Not found in any page I could read: whether wind moves the smoke.

## 2. The rule I propose
Nothing in this part is decided. Lines marked (Q) are questions in part 6.

**A fire gives off smoke. The roof holds it. It thickens downward from the roof. It leaves by the highest opening it can reach.**

- **More fire, more smoke.** It goes by the fire's own heat, which the game already knows.
- **Smoke gathers only under a roof.** In the open nothing changes.
- **An opening works only when the smoke has come down to its top edge.** A hole in the roof works at once. A door in a high room works late. A window at the floor does not help until he is already in smoke.
- **Wind matters.** An opening that faces the wind lets out half as much in a storm. A roof hole is not hurt by wind.
- **Loose stick walls count as closed.** Otherwise every wall leaks and the rule means nothing.
- **Falling snow comes in through an open hole (Q4).** Decided is only that a roof keeps snow off. That a hole lets it in is my reading. A raised cap over the hole solves both. By reading the code, today's pieces can make it: one wall column a level higher beside the hole, and one floor piece on it that reaches over the hole.

**What it does to him (Q2)**
- Smoke counts when it is at his face, 1.6 m up. Crouched, his face is at about 1 m.
- First he coughs for 10 s with no harm. Then he loses 1 health a second. He has 100.
- Step out or open the wall, and it stops at once.
- **Asleep:** sleep is not decided and not built. If it comes, the first cough must wake him. Otherwise 100 health is gone in under two minutes and he dies without a chance.

**What it does to the fire (Q3)**
- When the smoke is down to the floor, the flame sinks to embers. The fire never dies from it. Open a way out and it comes back. This makes an indoor fire a little less dependable than it is today.
- Wood does not burn faster or slower than decided.

**What he sees and hears, with no words**
| Moment | Sign |
|---|---|
| Smoke starts to gather | A grey layer moves along the underside of the roof |
| It comes lower | The light of the fire on the upper walls goes dull and brown |
| It is at his face | He coughs and lifts an arm to his mouth. The edges of the picture go grey |
| It is at the floor | The flame shrinks and hisses |
| A good smoke hole | The layer slides to the hole and out. Soft draught sound. Clean firelight on all walls |
| From outside | A thin line of smoke over the roof |

Smoke over his home does **not** raise the tower's attention. It is decided that camping at base never does.

**How big a fire is, from the game's own logs**
| Fire | Size | From |
|---|---|---|
| The wreck's fire of thin wood | 8 to 12 kW | walk logs, read by the Checker |
| Two logs at dusk | 40 to 46 kW, more in open wind | `949976110`, wood x3 |
| Four logs behind walls | about 55 to 62 kW | the same |

**What the rule gives. Smoke numbers are stand-ins of mine.** The room is 4 x 4 m and 3 m high.
| Room | 12 kW, thin wood | 45 kW, two logs | 60 kW, four logs |
|---|---|---|---|
| Shut, no way out | At his face after 124 s, then to the floor | After 33 s | After 25 s |
| Open doorway, 2 m high | Hangs at 1.7 m, just over his face | Hangs at 1.3 m | Hangs at 1.2 m |
| The same, a storm blowing in | Hangs at 1.5 m | Hangs at 0.9 m | Hangs at 0.7 m |
| One roof hole, 1 x 1 m | Clean | Clean, hangs at 2.7 m | Clean, hangs at 2.4 m |

- A hut only 2 m high, with one hole, is just clean at two logs (1.7 m) and smoky at four (1.4 m).
- A lean-to 2 m high, open on one long side, hangs at 1.7 m with two logs and right at his face with four.

**How firm is this?** How many times more smoke each case takes before it is at his face:
| Case | Times |
|---|---|
| 3 m room, one hole, two logs | 2.1 |
| 3 m room, one hole, four logs | 1.6 |
| Lean-to, two logs | 1.3 |
| Hut 2 m high, one hole, two logs | 1.1 |
| Wreck's back room, thin wood, storm, slit does not count | 1.6 |
| The same, slit counts | 3.8 |

So the low hut turns smoky at about 51 kW, just over two logs. He needs a higher roof or a second hole for more.

## 3. Why home then feels better than the wreck
- **The wreck is open.** Its mouth lets smoke out and lets the storm in. He can not have one without the other.
- **A home parts the two.** The walls stop the wind and the small hole up high takes the smoke. The door can be shut.
- **He made the hole.** The clean firelight in a shut room is the sign that his design works.
- **The wind already goes quiet with shelter,** and less wind already means more of the fire's warmth reaches him. A shut room gets both in full with no new rule.
- **It grows in steps:** a lean-to with one open side (good for a small fire, tight for logs), then a hut with a hole, then a capped hole, later a pipe from the thaw burner that carries all smoke and needs no hole over the fire.
- **One more step is possible (question 5):** the same room holds the fire's warmth as well as its smoke. A big opening loses it, a small hole keeps it. Then the room is warm to its corners and stays warm a while after the flame is down. The wreck can never do that. This is the strongest reason to say "home", but it is a new warmth rule.

## 4. The hull
I measured the nose in the model file `CrashSite_v05.fbx`: 11 m long, 4 m wide and 3.8 m high inside, narrower to the tip. One end is fully open, as high as the roof. The Checker found what I had left out: **an inner wall about 4.5 m in from the mouth, with a doorway 1.4 m wide and 2.1 m high.** So the nose is two places.

Without the slit named below, on level ground:

| Where the fire is | Thin wood, 12 kW | The same in a storm | Two logs, 45 kW |
|---|---|---|---|
| Front part, before the inner wall | Clean, over 3.6 m | Clean | Clean, about 3.5 m |
| Back room, behind it | Hangs at 1.9 m, over his head | 1.7 m, just over his face | 1.6 m, at his face after 72 s. In a storm 1.2 m |

**On which side is the fire?**
- **Seed 1: most likely the back room, about 2 m behind the inner wall.** The Checker fitted this from a probe of 25 Dec (`facts31fix1_seed1.txt`): the rack and the bunk stand on his two sides, and both are only behind that wall. It is a fit, not a printed position.
- **Seed 2: not in the nose at all.** The log says the fire is in the middle hull, which is open at both ends in the model. I did not check its inner walls.
- **Every other seed: unknown.** The code takes the best sheltered level spot he can walk to, and it does not look at the inner wall.

**The inner wall does not reach the roof.** The model has a slit above it, about 12 cm high and 2.6 m wide. The Checker measured it. In Valheim a gap that small would not let smoke out. In our rule it can, because the smoke is a layer and not balls.

| Back room, level ground | Slit does not count | Slit counts | A torn gap, 1.4 m wide from the doorway up to the roof |
|---|---|---|---|
| Thin wood, calm / storm | 1.9 / 1.7 m | 3.3 / 3.0 m | 3.3 / 3.1 m |
| Two logs, calm / storm | 1.6 / 1.2 m | 2.1 / 1.6 m | 3.0 / 2.6 m |

- **My pick: the slit counts, and the model stays as it is.** The wreck's openings are given by hand anyway, so the slit is one of them. The weak side: the cracks in stick walls do not count and this one does. The line between them is mine: a gap he can see as a gap, 10 cm or more. Then thin wood is clean, and two logs are clean on level ground in calm air. In a storm, or when the hull leans, their smoke comes to his face.
- **If the slit does not count,** thin wood still stays off his face on level ground, by only 14 cm in a storm. Logs do not.
- **The hull leans, up to 28 degrees.** If its closed end lies uphill, smoke collects there. For a man 2 m behind the wall, without the slit, the 14 cm are gone at a lean of about 4 degrees. With the slit, thin wood stays off his face there at any lean the game allows. At the far end, 6 m in, it reaches him from about 13 degrees. **Two logs get smoky there without a storm too:** from about 13 degrees at 2 m behind the wall, and from about 4 degrees at the far end.
- **A torn gap is only the second choice.** It is for logs in a storm. It changes the model, and it could change his shelter and the flame's shelter. It is decided that hull and fed fire get him through the first night, so that night must be run again after any such change.
- If he walls up the mouth, the hull becomes a room and needs a gap at the top. He meets that only by his own choice.

## 5. What it takes to build
1. **What ROOF-1 gives:** "is something solid overhead", asked by one line straight up, kept 0.5 s. It also knows that built wood is a roof and that monsters are not.
2. **What it does not give:** how high the roof is, where the room ends, and where its openings are.
3. **On the grid:** walk through the empty 1 m squares under the roof until they end at walls or at the open. Do it only when a piece is set or breaks. The grid already looks again at each such change.
4. **In the hull:** give the two places by hand, each with its opening.
5. **Other roofs:** they count as open at the sides, so they never hold smoke.
6. **First test:** a Lab picture of the grey layer with the game's own camera distance. If it blocks the view, the look must change before any rule is written.

Two other ways I looked at:
| Way | Good | Bad |
|---|---|---|
| Valheim's balls | Works in any shape, no rooms needed | Costs physics, sticks in corners |
| Only "is there a hole or not" | Cheap | The height of the door, the size of the fire and the wind mean nothing |
| **A layer in a room (my pick, question 1)** | Every part of the house matters, and it is cheap to run | Needs rooms, and the hull is done by hand |

## 6. Questions for the director, with my pick
1. **Valheim's rolling balls of smoke, or a layer under the roof?** He said "just like valheim". Pick: the layer. It feels the same to the player (hole needed, smoke fills from the top) and runs cheaper. But it needs rooms to be known.
2. **May smoke hurt him, or only make him cough?** In Valheim it hurts and can kill. Pick: hurt, slowly, after 10 s of coughing.
3. **When the smoke has no way out, does the fire sink to embers?** Pick: yes, but never die.
4. **Does falling snow come in through an open smoke hole?** Pick: yes. It is the reason to build a cap.
5. **Does a shut room also hold the fire's warmth?** Pick: yes, as a second step after smoke works.
6. **Is a door piece made together with smoke?** Pick: yes. Without a door the rule has little to do.
7. **Two logs in the wreck's back room are smoky in a storm, or when the hull leans. Leave it so, or tear a gap above the inner wall?** Pick: leave it. Thin wood stays clean, and the smoke is a gentle first lesson. A gap changes the model and maybe the warmth of the first night.
8. **Do the machines' own houses follow the same rule?** Pick: later, not in the first build.

## Sources
1. [Valheim Wiki, Smoke](https://valheim.weirdgloop.org/w/Smoke)
2. [Valheim Wiki, Campfire](https://valheim.weirdgloop.org/w/Campfire)
3. [gamever.io, smoke and venting](https://gamever.io/knowledge-base/smoke-in-valheim-why-your-smelter-stopped-and-how-to-vent-a-base). It takes its numbers from a community wiki.
4. [allthings.how, an early chimney](https://allthings.how/valheim-1-0-how-to-build-an-early-game-chimney/)

These are community pages. The makers do not publish these numbers. A subagent of mine read them, and I did not play Valheim to check.
