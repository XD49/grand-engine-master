# ART-SLEEPER-CHARGER-1: the charger of the first raid, frozen in three ways

**All three are meant to be used, so that two sleepers do not look the same.** The core sits behind the vent, the place he shoots in the fight.

**On hold since 25 December, by the director.**

- He wants the core more at the back, so that the player must dodge the charge first and then shoot it from behind.
- He will play that fight before the design goes on. A coder builds the try.
- The drawings below still have the core behind the front vent.

**Corrected on 25 December, after the Checker:** the size line, weak point 2, the note on pose A, three labels and the file list. New on the sheet: whole ice from 30 m without a fire, from the side and from behind. The machine and the poses are the same.

![sheet](sheet.jpg)

*Block-outs drawn in Blender. They are not the game and not finished models. The ice, the flame and the man are stand-ins.*

## What is new and not approved

- **The charger has a skin for the first time.** In the game it is a grey box. I kept the size of the body. In all it is 0.2 m higher, 0.2 m wider and 0.3 m longer than the box. I gave it lapped plates, cables, a knee in each leg, and a toothed ring round the vent.
- The ring and the cables follow the director's direction "Elden Ring cyberpunk".
- **If he likes the skin, the charger in the raid should get it too.** Else the sleeper and the enemy do not look like the same machine.

## Weak points

1. **All three are low: 1.9 to 2.3 m.** He can still get on top and shoot, as he can on today's 2.2 m block. None of the poses solves that.
2. **In whole ice from 30 m, from the front, they are close to each other.** What tells them apart is the raised leg (B, a little in C). From behind, A and B are also close. From the side they differ: A is a long dome, B slopes down to its tail, C is a box. Half thawed they are very different.
3. **The vent is a larger target.** It is 0.6 m high. The box's vent is 0.36 m high. If the fight must stay the same, the game keeps its own hit size, or I make the vent flatter.
4. **B's core is 0.85 m behind the edge of the ram plate.** He reaches over it. Today's reach is 2.8 m, so the game allows it, but his hand will not touch it.
5. **Bars stand in front of the core.** Nothing shows yet how they open when he takes it.
6. **The metal still looks paler by day than the Frontier pictures.** Awake and at night it is dark enough.
7. **It is too heavy for the game:** about 8,400 triangles. The real model must be much lighter.
8. **Each pose needs its own ice in four stages.** I drew two stages here.
9. **Not tried:** Unity, movement of the legs, climbing on it, and real ground.

## Sizes

| | A, it lay down | B, it was climbing out | C, it fell on its side | Awake | The grey box |
|---|---|---|---|---|---|
| Height | 1.9 m | 2.0 m | 2.3 m | 2.5 m | 2.3 m |
| Width | 4.0 m | 3.5 m | 3.4 m | 2.7 m | 2.5 m |
| Length | 4.0 m | 3.6 m | 3.7 m | 3.7 m | 3.4 m |
| Core over the snow | 1.1 m | 1.5 m | 1.1 m | 1.8 m | 1.8 m (its vent) |

He is 1.8 m tall. The sizes are the machine alone. All three fit in the place of the old stand-in, 5.0 x 4.2 m, with room for ice.

## What each pose tells

- **A:** it stopped, folded its legs and waited. The calmest one. I would use it first, because its vent is the easiest to see and to reach. Through whole ice, one foot and the glowing vent show, even from 30 m.
- **B:** it tried to get out. A foot stands out of the ice, so he sees a leg before he knows what it is.
- **C:** something knocked it over. Its belly and cables show, which he never sees in the fight.

## Files

`ArtSource/Props/SleeperSite/charger_v01/`: `charger.py` the machine and the poses, `render_charger.py` the stills, `sheet_charger.py` the sheet. All poses use the same rigid parts, turned at the joints. It needs `knocker_v01/` and `look_v01/` beside it, and `ArtSource/Vehicles/Plane1/v01/`.

The grey box on the sheet is my drawing of it. It has rivets, worn metal and a square vent. The one in the game is plain grey with a rounded vent.
