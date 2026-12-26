# SYS-SMOKE-1: an indoor fire needs a way out for its smoke

26 Dec 2026. A proposal on paper. Nothing is built, and nothing is built before the director has played the combined world.

![rooms](SYS-SMOKE-1_rooms.png)

## Weak points first
1. **There is no door piece today.** The build grid has the wall, floor, stair, ammo box and slab. A room he can walk into always has an open gap. So smoke matters only a little until a door exists.
2. **The camera may sit in the smoke.** He is seen from behind and above, and smoke gathers under the roof. If it is drawn thick, the player sees nothing. This needs a try in the Lab before anything else.
3. **Low huts are touchy.** In a hut 2 m high, smoke in an open doorway hangs at 1.6 m, right at his face. My numbers can make a first hut feel like a fault of the game.
4. **The rule needs to know what a room is.** On the build grid that is easy. In the hull, or in a hut that mixes grid pieces and poles, it is not.
5. **It is one more thing to learn.** The fire was made easy on purpose. The rule may only touch a fire under a roof, never one in the open.
6. **All numbers are mine and worked out by hand** (`smoke.py`). None is measured in the game.
7. Coder 2's ROOF-1 page with the five lines on smoke is not pushed yet. I read the code at `399ce7671` instead.

## 1. How Valheim does it
| | What it does | Source |
|---|---|---|
| What smoke is | Real balls in the world, about 0.84 m across. They bump into walls, roofs and each other. | [1] |
| What makes it | Campfire, bonfire, hearth, brazier, smelter, blast furnace, kiln, hot tub. Really about one ball every 2 s. | [1] |
| Where it goes | Up at 0.75 m/s with a small random drift. It starts to vanish after 60 s. The game keeps 100 balls at most, and the oldest go first. | [1] |
| Where it gathers | Under the roof. A closed room fills from the top down. | [3] |
| What it does to him | "Smoked": 2 health a tick while he stands in it. The page does not say how long a tick is. | [2] |
| What it does to the fire | A fire that cannot make smoke for 4 s stops working. | [1] |
| What counts as a way out | Any gap about 1 m wide. Smaller gaps hold the balls back. | [1] [4] |
| Big rooms | No chimney is needed if the room has enough space. | [1] |
| Weather | Rain on a fire without a roof stops it. Strong wind stops it when it has less than 70 % cover. | [2] |

**What players build:** a hole in the roof over the fire, with a small raised roof above it. The rain stays out and the smoke leaves by the open sides [4]. Straight shafts work better than bent ones, because balls stick in corners [1].

**What makes it good:** the hole that saves him from smoke lets the rain in. So he must design the roof, not only place it. That is the part worth taking.

**What I would not take:** the balls. They cost physics, they stick in corners, and players argue about gap sizes on the forums.

Not found in any page I could read: whether smoke can kill him, and whether wind moves the smoke.

## 2. The rule for us
**A fire gives off smoke. The roof holds it. It thickens downward from the roof. It leaves by the highest opening it can reach.**

- **More fire, more smoke.** It goes by the fire's own heat, which the game already knows.
- **Smoke gathers only under a roof.** In the open nothing changes.
- **An opening works only when the smoke has come down to its top edge.** A hole in the roof works at once. A door in a high room works late. A window at the floor does not help until he is already in smoke.
- **Wind matters.** An opening that faces the wind lets out half as much in a storm. A roof hole is not hurt by wind.
- **Loose stick walls count as closed.** Otherwise every wall leaks and the rule means nothing.
- **Falling snow comes in through an open hole.** That follows from the roof rule already decided. A raised cap over the hole solves both. By reading the code, today's pieces can make it: one wall column a level higher beside the hole, and one floor piece on it that reaches over the hole.

**What it does to him**
- Smoke counts when it is at his face, 1.6 m up. Crouched, his face is at about 1 m.
- First he coughs for 10 s with no harm. Then he loses 1 health a second. He has 100.
- Step out or open the wall, and it stops at once.

**What it does to the fire**
- When the smoke is down to the floor, the flame sinks to embers. The fire never dies from it. Open a way out and it comes back.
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

**Numbers, all stand-ins of mine.** The room is 4 x 4 m and 3 m high.
| Room | 4 kW, a small home fire | 10 kW, a big one |
|---|---|---|
| Shut, no way out | At his face after 70 s, then to the floor | At his face after 28 s |
| Open doorway, 2 m high | Hangs at 1.6 m | Hangs at 1.2 m |
| The same, a storm blowing in | Hangs at 1.3 m | Hangs at 0.8 m |
| One roof hole, 1 x 1 m | Clean | Clean, hangs at 2.6 m |

So one roof hole carries about 10 kW in a room 3 m high. At 20 kW two holes are needed. A 2 m hut with one hole is clean at 4 kW and smoky at 10 kW.

## 3. Why home then feels better than the wreck
- **The wreck is open.** Its mouth lets smoke out and lets the storm in. He can not have one without the other.
- **A home parts the two.** The walls stop the wind and the small hole up high takes the smoke. The door can be shut.
- **He made the hole.** The clean firelight in a shut room is the sign that his design works.
- **The wind already goes quiet with shelter,** and less wind already means more of the fire's warmth reaches him. A shut room gets both in full with no new rule.
- **It grows in steps:** a lean-to with one open side, then a hut with a hole, then a capped hole, later a pipe from the thaw burner that carries all smoke and needs no hole over the fire.
- **One more step is possible (question 3):** the same room holds the fire's warmth as well as its smoke. A big opening loses it, a small hole keeps it. Then the room is warm to its corners and stays warm a while after the flame is down. The wreck can never do that. This is the strongest reason to say "home", but it is a new warmth rule.

## 4. The hull
I measured the nose, where his night fire is, in the model file `CrashSite_v05.fbx`: 11 m long, 4 m wide and 3.7 m high inside. One end is fully open, as high as the roof.

- **Under this rule the hull needs no change.** Smoke of a 4 kW fire lies about 0.2 m deep under the roof and runs out. With a storm blowing in, 0.3 m. At 10 kW it is still over 3 m up.
- **So the first night does not get harder.** That fits the director's words that an easier night is fine.
- **One case is different.** The hull leans with the ground, up to 28 degrees. If the closed end lies uphill, smoke collects there. On 13 degrees it would reach his face more than about 8 m in from the mouth. On 28 degrees, more than about 3.5 m in. I have not checked which way the hull lies on each seed, or how far in his fire is.
- **If he walls up the mouth, the hull becomes a room** and needs a gap at the top. That is the first lesson, and he meets it only by his own choice.
- Snow drifts in the mouth are at the floor, so they do not block smoke. I left the inner bulkhead out of the sums.

## 5. What it takes to build
1. **What ROOF-1 gives:** "is something solid overhead", asked by one line straight up, kept 0.5 s. It also knows that built wood is a roof and that monsters are not.
2. **What it does not give:** how high the roof is, where the room ends, and where its openings are.
3. **On the grid:** walk through the empty 1 m squares under the roof until they end at walls or at the open. Do it only when a piece is set or breaks. The grid already looks again at each such change.
4. **In the hull:** give it by hand as one room with one mouth.
5. **Other roofs:** they count as open at the sides, so they never hold smoke.
6. **First test:** a Lab picture of the grey layer with the game's own camera distance. If it blocks the view, the look must change before any rule is written.

Two other ways I looked at:
| Way | Good | Bad |
|---|---|---|
| Valheim's balls | Works in any shape, no rooms needed | Costs physics, sticks in corners |
| Only "is there a hole or not" | Cheap | The height of the door, the size of the fire and the wind mean nothing |
| **A layer in a room (my pick)** | Every part of the house matters, and it is cheap to run | Needs rooms, and the hull is done by hand |

## 6. Questions for the director, with my pick
1. **May smoke hurt him, or only make him cough?** Pick: hurt, slowly, after 10 s of coughing.
2. **When the smoke has no way out, does the fire sink to embers?** Pick: yes, but never die.
3. **Does a shut room also hold the fire's warmth?** Pick: yes, as a second step after smoke works.
4. **Does falling snow come in through an open smoke hole?** Pick: yes. It is the reason to build a cap.
5. **Is a door piece made together with smoke?** Pick: yes. Without a door the rule has little to do.
6. **Do the machines' own houses follow the same rule** (a blocked vent fills the station with smoke)? Pick: later, not in the first build.

## Sources
1. [Valheim Wiki, Smoke](https://valheim.weirdgloop.org/w/Smoke)
2. [Valheim Wiki, Campfire](https://valheim.weirdgloop.org/w/Campfire)
3. [gamever.io, smoke and venting](https://gamever.io/knowledge-base/smoke-in-valheim-why-your-smelter-stopped-and-how-to-vent-a-base). It takes its numbers from a community wiki.
4. [allthings.how, an early chimney](https://allthings.how/valheim-1-0-how-to-build-an-early-game-chimney/)

These are community pages. The makers do not publish these numbers. A subagent of mine read them, and I did not play Valheim to check.
