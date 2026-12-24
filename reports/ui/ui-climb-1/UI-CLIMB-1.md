# UI-CLIMB-1: the screen while he climbs

![Climbing with bare hands](1_climbing.png)

## Cons first
- The glass is 14 px wide. A player who looks up for the next hold can miss it. The shaking arms should say it first. But the shake is turned down to 0.22 of full, and nobody has tested if a player notices it.
- With no marker, a new player may never learn that pale broken rock is a way up.
- Snow lies pale on other rock too. After a blizzard the difference gets smaller. I did not draw that.
- From 150 m the way is still faint. The Checker measured 5.6 grey steps against the rock. I show it from 13 and 26 m only.
- At night without a fire at the foot he will not see the way.
- Nothing tells him before the climb if his stamina is enough.
- His life drops at once, so he does not see how much he lost.

## One thing in the order is old
The order says "stamina line, pick 1A". On 23 December he replaced it with **the glass by his hands**. I drew the glass.

## What the screen shows
| Moment | On the screen | On his body, already in the game |
|---|---|---|
| Fresh | The glass, white | Nothing |
| Under 50 | The level falls | His arms shake |
| Under 30 | The level is red | Arms and knees shake hard, breath and heart |
| Under 14 | Red | A boot slips |
| Empty | The empty glass stays, also while he falls | He falls |
| Holding still on a face of 42 to 60 degrees | It fills 1.5 a second, with no wait. Over 500: nothing | He rests on the wall |
| On a rest | After 2 s it fills, 5 a second. Full: it goes after 1 s | He stands |
| On a rest, pack over 500 | It stays still. The load sign is up | Slow |
| He lands | Life drops. A 4 m fall costs 30 on hard ground, 15 in loose snow over 30 cm. The empty glass stays until it is full again |  The view dips, a thud, a grunt |
| With climbing gear | The same glass. It falls half as fast (proposal) | He wears the gear |

I add no words, no flash and no red screen edge.

## The hand way from its foot
- **My pick: no marker.** The pale strip and the snow heap tell him.
- The strip is 1.7 times as bright as the rock beside it by day from 13 m, 1.5 times from 26 m and by a fire at night. It is easy to see, but not glaring.
- The other way is a small plate with two arrows, only when he looks at the foot from close by. Nobody misses the first way then. But he stops reading the rock and looks for arrows.
- Middle way: no marker, and the first hand way he meets stands right on his path.

## For the coder
- **Corrected 24 December.** My first version hid the glass when it was empty. He decided that it shows on the ground too. So the glass is up whenever it is not full.
- Until the level is over 30 he is out of breath. The white mark at 30 is my proposal from UI-SIGNS-1.
- Red starts under 30, on the thin line of the glass. My older pictures turned red under 25. The game's own warning starts at 30.
- The glass goes when it is full, not when he stands. So he can see it fill on a rest.

## What is real
- Only way A of the cliff is drawn. Way B has another shape. The cliff's lines are not decided.
- The rock is Art's cliff kit v08, rendered by me in Blender from the game's camera distance. It is not the game.
- The climber is cut out of a real game still of 23 December and put on the rock. The rest and foot pictures show a plain test body.
- The picture of him letting go is the last moment on the wall. I have no good still of the fall.
- Glass against the rock: 7.1 to 9.5 by day, 5.2 to 8.3 at night.

Whole screens: [strain](2_strain_1080p.png), [about to fall, night](3_about_to_fall_night_1080p.png), [a rest](4_rest_1080p.png), [after the fall](5_fell_1080p.png), [from the foot](6_foot_no_marker_1080p.png). Scripts: `tools/ui-mockups/ui_climb_1.py`, `ui_climb_1_render.py`.
