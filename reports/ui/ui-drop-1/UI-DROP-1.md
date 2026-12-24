# UI-DROP-1: how dropped loot looks on the ground

Drawings only. Nobody has approved this yet.

![three directions](1_three_directions_1080p.png)

## Weak points first

- **The game has none of this today.** Nothing drops gear. There are no ranks. A searched body puts its things straight in the pack.
- The column of light is the genre's own sign. I made it from grains of lit frost, but he will still know where it comes from.
- The Watcher's gaze is also a beam. Ours stands up, is coloured and is small. The two were never seen together.
- At night on flat snow, B shows more colour than my pick (table below).
- Worn and Normal gear has no light. At 30 m it is only a small mark over a dark spot.
- Materials and ammo cannot be seen at 30 m. He finds them only by the body or the machine beside them.
- The item names are my examples. Five ranks side by side is forced, to compare them.
- Fog, light, smoke, names and signs are drawn over a Blender picture. The snow, the bodies and the distances are real 3D. The dead machine and the rifles are grey stand-ins.

## The five ranks

| Rank | Name colour | Cuts | Light |
|---|---|---|---|
| Worn | dull grey 158 152 142 | 1 | none |
| Normal | bone white 228 234 240 | 2 | none |
| Rare | green 92 214 128 | 3 | 1.5 m high |
| Special | blue 72 146 250 | 4 | 2.4 m high |
| Unique | violet 240 160 255 | 5 | 3.8 m high |

- The best is violet, not gold, because amber means heat here. White light is the Watcher's. Red is danger.
- The cuts under the name and the height of the light say the rank without colour. Blue and violet are the closest pair for red-weak eyes.
- By day a light cannot be brighter than snow. So by day it colours the snow, in a darker green, blue or violet. At night it glows.

## Three directions

| | For | Against |
|---|---|---|
| **A Light in the frost (my pick)** | Its height should show over a fold, a drift or a body. Height also tells the rank. | The genre's own sign. Many at once would look like a fair. |
| B A lamp on the thing | Quiet. The clearest at night on flat snow. | A fold hides it. It can be taken for the eye of a live machine. |
| C Coloured smoke | Strong by day. | Faint at night. A blizzard would blow it away. Smoke already means a fire. |

**Why A:** it works in all three lights, and the ground here is not flat. The part about folds is reasoned, not drawn.

Measured at 30 m on a 1920x1080 picture: how many screen points clearly change colour (dE over 12).

| | Day: Rare / Unique | Night: Rare / Unique | Fog 60 m: Rare / Unique |
|---|---|---|---|
| A | 331 / 1342 | 543 / 1235 | 186 / 883 |
| B | 249 / 1042 | 987 / 1993 | 215 / 1084 |
| C | 325 / 1461 | 207 / 1013 | 169 / 1039 |

I made A wider at 30 m after a first measurement, because it was the weakest in fog. The sizes of all three are mine, so read this as a guide.

## Finding it again

**At 5 m:** the name, the light, and a dark hollow where the warm thing melted the snow.

![5 m at night](2_pick_5m_night_1080p.png)
![5 m by day](3_pick_5m_day_1080p.png)

**At 30 m:** no names. The light, and one small mark over each piece of gear.

![30 m in fog](4_pick_30m_fog_1080p.png)
![30 m at night](5_pick_30m_night_1080p.png)

- Names show within about 12 m. They stack, so they never cover each other.
- The light keeps at least 55 % of its strength in fog. That is a cheat, on purpose.
- Falling snow never buries a drop.
- While he aims, the names fade and the lights stay.

## Two kinds

- **Materials and ammo:** walked over. One small grey sign for a heap, only close by. No name, no light.
- **Gear:** needs a hand. Name, cuts, and a light from Rare up.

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
3. The small list on the right edge when he takes something: yes (my pick) or no?

Made by `tools/ui-mockups/ui_drop_1_render.py` and `ui_drop_1.py`.
