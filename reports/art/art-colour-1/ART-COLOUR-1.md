# ART-COLOUR-1: three colour directions for the things he reacts with

**My pick is A: army red, brass, ice blue.** These are pictures for choosing a direction. No game file, FBX or skin was changed.

![three directions](sheet.jpg)

## The three directions

| | Human-made | Loot | Machine | How the colour sits on human things |
|---|---|---|---|---|
| **A Unit marks** | army red | brass | ice blue | Bands, hatch rims and stencil arrows. The rest stays bare steel. |
| **B Warning marks** | warning yellow | teal | blood red | Slanted bars at hatches, sills and lids, where a hand or foot must take care. |
| **C Field paint** | field green | rescue orange | violet | Whole plates and whole crates, with bare plates between them. |

## Why A

- Red on dark steel shows clearly from 18 m, and it still looks like old army paint.
- Ice blue is the furthest from fire. A blue ring can never be taken for a camp.
- Most of the steel stays bare, so the frost, rust and burnt edges still lead.

## Weak points

1. **All three clash with the loot grades he approved on 25 December.** Those are white, blue, gold and orange-red. In A, brass is close to gold (Special) and ice blue is near blue (Rare). In B, yellow is close to gold and blood red is near orange-red (Unique). In C, orange is near orange-red. If loot gets one colour, someone must decide how the grades still show.
2. **A: brass is close to firelight.** Beside a fire at night its light is the weakest of the three. Teal in B is the clearest, and it is already the approved light for ammo and materials.
3. **A with teal loot is not a free fix.** Teal and ice blue are neighbours, so loot and machine could be mixed up in fog.
4. **B looks the most modern.** Slanted bars can feel like a factory of today. Red also already means danger and low health.
5. **C is the quietest.** Green on the hull is weak by day, and firelight turns it yellow. Violet feels the least like this world.
6. **Fire makes every paint stronger.** The red and yellow lines inside look fresher at night than by day.

## What is a stand-in

- The machine is the four-legged walker we have. Its flat saw ring is hidden, and I put a thin upright ring behind its head. The ring is the point, not the body.
- The loot is the kit bag with a dyed cloth and a low light. It has no name plate and no grade.
- The blanket is a quick cloth drop with the wool we have.
- The day camera is 18 m away with a narrower view than the game's. In the game the hull looks smaller at that distance.
- A thin old red line on a wall pipe and the red fire extinguisher are still there in B and C.
- These are Blender pictures. Fog, white day and night are as in the earlier Nose pictures. The dusk behind the machine is new. Nothing was tested in the game.

## Files

`ArtSource/Concepts/ColourTry/v01/`: `dirs.py` holds the nine colours, `tint.py` lays them on by mask, `render.py` makes the views, `sheet.py` makes the sheet. The tinted skins are not in the repo.
