# CLOTH-WIND-1: a torn cloth moved by the game's own wind

Code at `ad5750e74`, branch `coder4/cloth-wind-1`. A bench only: it is off unless started, and it is not in the play branch.

## Cons
1. The wind in every still and in the clip was set by the bench. The game itself was blowing 1.22 m/s at the cloth.
2. The world's stronger weathers, 5 and 15 m/s, were not tried. By the formula the lean is 79 degrees at 4 m/s, 83 at 5 and 89 at 15, and the hard flap is already full at 3.5. So above 4 only the flapping speed changes: about 4 flaps a second at 5 and 11 at 15. Nobody has seen how that looks.
3. The picture and the mesh are the older `TornCloth/v01`, not the finer v02. Changing to v02 needs a new wind mesh from Art, because the tears moved.
4. The cloth shows the wind at its own height, 1.22 m/s. That is almost twice the wind at his feet, 0.67.
5. There is no collision: it can blow through the mast, a rock or a wall.
6. At night it is black on near black; at 10 m only its outline reads. In grey daylight it is also nearly black.
7. The long outer strip looks thread-thin when it is seen edge-on. The torn edges look pixelled up close.
8. At 60 m, 1.2 and 2 m/s look close to each other. 4 is clearly different.
9. Thick fog and a blizzard were not tried. The day fog was 180 to 850 m.
10. The shader has no day-air lift, so far cloths may look darker than the land.
11. The mast is a grey stand-in, on one place and one seed. The lean and flap numbers are my first picks.

## What was measured
- Wind: the cold rules' own number at the cloth's middle, and the game's own direction.
- Hanging angle off straight down, as seen from the side: 25, 57 and 84 degrees at 1.2, 2 and 4 m/s. The formula gives 25, 52 and 79.
- Graphics card cost: too small to measure here (1.14 ms with no cloth, 1.28 with one, 1.22 with 200).
- Main thread: 6.52 ms with none or one, 8.16 ms with 200. Other sessions were loading the PC.
- Gate: passed, 0 errors, two Plays in a row, the moved number kept.
- One check was changed on the way: it measured sideways distance, which barely grows near level, and now measures the hanging angle.

## To see it
Menu GE > Play the cloth bench; F7 opens the wind slider and the live rows.
