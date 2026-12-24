# UI-DROP-1: how dropped loot looks on the ground

Drawings only. The look is not approved yet.

Two rules are the director's (24 Dec), and everything here follows them:
- Materials and ammo are picked up by walking over them. Only gear needs a hand and gets the coloured name.
- Every drop has a light that reads through fog.

![three directions](1_three_directions_1080p.png)

## Weak points first

- **The game has none of this today.** Nothing drops gear. There are no ranks. A searched body puts its things straight in the pack.
- The column of light is the genre's own sign. I made it from grains of lit frost, but he will still know where it comes from.
- The Watcher's gaze is also a beam. Ours stands up, is coloured and is small. The two were never seen together.
- At night on flat snow, B shows more colour than my pick (table below).
- Every drop has a light now, so a big fight leaves many lights. The ordinary ones are low and share one colour to keep it calm. I have not drawn a big fight.
- The ordinary teal is close to violet for green-weak eyes. The height tells them apart: under 1 m against 3.8 m.
- The item names are my examples. Five ranks side by side is forced, to compare them.
- Fog, light, smoke, names and signs are drawn over a Blender picture. The snow, the bodies and the distances are real 3D. The dead machine and the rifles are grey stand-ins.

## The five ranks

| Rank | Name colour | Cuts | Light |
|---|---|---|---|
| Materials, ammo | no name | none | teal 112 206 214, 0.35 m high |
| Worn | dull grey 158 152 142 | 1 | the same teal, 0.6 m high |
| Normal | bone white 228 234 240 | 2 | the same teal, 0.9 m high |
| Rare | green 92 214 128 | 3 | green, 1.5 m high |
| Special | blue 72 146 250 | 4 | blue, 2.4 m high |
| Unique | violet 240 160 255 | 5 | violet, 3.8 m high |

- The best is violet, not gold, because amber means heat here. White light is the Watcher's. Red is danger.
- The cuts under the name and the height of the light say the rank without colour. Blue and violet are the closest pair for red-weak eyes.
- By day a light cannot be brighter than snow. So by day it colours the snow, in a darker shade. At night it glows.

## Three directions

| | For | Against |
|---|---|---|
| **A Light in the frost (my pick)** | Its height should show over a fold, a drift or a body. Height also tells the rank. | The genre's own sign. Many at once would look like a fair. |
| B A lamp on the thing | Quiet. The clearest at night on flat snow. | A fold hides it. It can be taken for the eye of a live machine. |
| C Coloured smoke | Strong by day. | **Breaks the rule:** small drops are lost in fog at 30 m. Faint at night. A blizzard would blow it away. Smoke already means a fire. |

**Why A:** it works in all three lights, and the ground here is not flat. The part about folds is reasoned, not drawn.

Measured at 30 m on a 1920x1080 picture: how many screen points clearly change colour (dE over 12).

| | Day: Ammo / Rare / Unique | Night: Ammo / Rare / Unique | Fog 60 m: Ammo / Rare / Unique |
|---|---|---|---|
| A | 80 / 338 / 1361 | 177 / 546 / 1231 | 74 / 182 / 883 |
| B | 40 / 249 / 1042 | 169 / 987 / 1993 | 58 / 215 / 1084 |
| C | 0 / 325 / 1461 | 20 / 207 / 1013 | 0 / 169 / 1039 |

I made A wider at 30 m after a first measurement, because it was the weakest in fog. The ordinary lights in A are also never lower than 14 to 22 points on the screen. The sizes of all three are mine, so read this as a guide.

## Finding it again

**At 5 m:** the name, the light, and a dark hollow where the warm thing melted the snow.

![5 m at night](2_pick_5m_night_1080p.png)
![5 m by day](3_pick_5m_day_1080p.png)

**At 30 m:** no names. Every drop shows its light. Gear also has one small mark over it.

![30 m in fog](4_pick_30m_fog_1080p.png)
![30 m at night](5_pick_30m_night_1080p.png)

- Names show within about 12 m. They stack, so they never cover each other.
- In fog a good light keeps at least 55 % of its strength, and an ordinary one 90 % because it is small. That is a cheat, on purpose.
- Falling snow never buries a drop.
- While he aims, the names fade and the lights stay.

## Two kinds

- **Materials and ammo:** walked over. One small grey sign for a heap, only close by. No name. A low teal light, one for the heap.
- **Gear:** needs a hand. Name, cuts, and a light in its colour from Rare up. Worn and Normal keep the teal.

## A searched body, and the pick-up

The things fall beside the body. F sits on the nearest name, only within reach. I used 2.4 m, today's reach for searching a body.

![searched](6_searched_night_1080p.png)

He takes it: the light goes out and the name moves to the right edge, over the injector. It fades after about 3 seconds. Ammo and materials show there as a sign and "+2", and the same thing adds up in one line.

![taken](7_taken_night_1080p.png)

- This small list is **new on the approved HUD**, so it is a proposal. Nothing approved is moved or changed.
- By day: [searched](8_searched_day_1080p.png), [taken](9_taken_day_1080p.png).

## For the director

1. Which direction: A light in the frost (my pick), B lamp, or C smoke?
2. Violet for the best, because gold would read as heat: yes (my pick) or no?
3. One low teal light for everything ordinary, because white is the Watcher's: yes (my pick) or no?
4. The small list on the right edge when he takes something: yes (my pick) or no?

Made by `tools/ui-mockups/ui_drop_1_render.py` and `ui_drop_1.py`.
