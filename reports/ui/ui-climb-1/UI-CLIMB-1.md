# UI-CLIMB-1: the screen while he climbs

![Climbing with bare hands](1_climbing.png)

**New on 24 December:** the views from the foot and from far are redone with the bigger notch of ART-CLIFF-1e. The pictures on the wall are redone with Art's calmer paint.

## Cons first
- The glass is 14 px wide. A player who looks up for the next hold can miss it. The shaking arms should say it first. But the shake is turned down to 0.22 of full, and nobody has tested if a player notices it.
- With no marker, a new player may never learn that pale broken rock is a way up.
- Snow lies pale on other rock too. After a blizzard the difference gets smaller. I did not draw that.
- "No marker" now hangs on the bigger notch. It is a shape test, not built. Without it the way is hard to find beyond about 90 m.
- At night he does not see the way. With a fire at the foot he sees only the heap and the lower steps.
- **The wall in my pictures is one short piece, standing alone.** The notch is in its middle, and the camera points almost at it. In the game the cliff line runs on past both sides. Finding the notch in a long line is not tested.
- I know where the way is. Nobody who does not know it has looked for it yet. That needs a play test.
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
- **My pick stays: no marker.** The check, by day in the game's own fog as copied by Art:

| From | What tells him | Notch today | Notch twice as big | Normal bumps |
|---|---|---|---|---|
| 150 m | Only the notch, faint: rock and sky are 8 grey steps apart | 10 px | **18 px** | 5 px |
| 120 m | The notch, 16 grey steps | 13 px | **23 px** | 6 to 7 px |
| 90 m | The notch, 37 grey steps | 17 px | **29 px** | 9 to 10 px |
| 60 m | The notch and the white steps, one above the other | 23 px | **38 px** | 12 to 16 px |
| 26 and 13 m | Notch, steps and snow heap on one line | | | |

- The white steps are 2.1 times as bright as the dark rock. The way as a whole is only 1.1 to 1.2 times brighter, because Art's paint is calmer now. My older 1.7 is no longer true.
- My pixels differ a little from Art's (13 and 23 at 120 m, Art has 12 and 23). My camera is the game's, a little behind him.
- These numbers are for a cliff at the height of the crash. The Checker found that the real ones stand about 14 to 41 m higher, where the fog is thinner. So the notch should show more, not less. I have not drawn that.
- **At night the check fails.** At 25 m with no fire he sees nothing. I would keep it so: he finds a way by day and remembers it. If a way must be found at night, it needs a light in the world, not a sign on the screen. That is for the Lead or the director.
- The other way is a small plate with two arrows, only when he looks at the foot from close by. Nobody misses the first way then. But he stops reading the rock and looks for arrows.
- Middle way: no marker, and the first hand way he meets stands right on his path.

## For the coder
- **Corrected 24 December.** My first version hid the glass when it was empty. He decided that it shows on the ground too. So the glass is up whenever it is not full.
- Until the level is over 30 he is out of breath. The white mark at 30 is my proposal from UI-SIGNS-1.
- Red starts under 30, on the thin line of the glass. My older pictures turned red under 25. The game's own warning starts at 30.
- The glass goes when it is full, not when he stands. So he can see it fill on a rest.

## What is real
- Only way A of the cliff is drawn. Way B has another shape. The cliff's lines are not decided.
- The rock is Art's cliff kit v08 with the paint of ART-CLIFF-4b, rendered by me in Blender from the game's camera distance. It is not the game.
- The climber is cut out of a real game still of 23 December and put on the rock. The rest and foot pictures show a plain test body.
- The bigger notch is Art's old piece, bent. The snow heap has its size of today, as Art suggests. With the bigger notch the way is 2 m shorter; the stamina numbers here are still for 25 m.
- The picture of him letting go is the last moment on the wall. I have no good still of the fall.
- Glass against the rock: 9.0 to 12.5 by day, 6.1 to 10.0 at night.

Whole screens: [strain](2_strain_1080p.png), [about to fall, night](3_about_to_fall_night_1080p.png), [a rest](4_rest_1080p.png), [after the fall](5_fell_1080p.png), [from the foot](6_foot_no_marker_1080p.png), [from 120 m](7_far_no_marker_1080p.png), [the foot at night](8_foot_night_1080p.png). Scripts: `tools/ui-mockups/ui_climb_1.py`, `ui_climb_1_render.py`, `ui_climb_2_render.py`.
