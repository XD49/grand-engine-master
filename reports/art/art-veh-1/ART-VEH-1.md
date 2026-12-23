# ART-VEH-1: three grey hulls for the vehicle playground

Files: `ArtSource/Vehicles/VEH1/s0_v01/VEH1_Sled.fbx`, `VEH1_Crawler.fbx`, `VEH1_Truck.fbx`. Sheet: `ART-VEH-1_sheet.png`.

## Gaps and cons first

- Not opened in Unity. I read the FBX files back instead: names, places, no turned axes, scale 1.
- The game's rider still stands. My seats are for a rider who sits, with his hips on the cushion.
- The truck seat point is at 0.95 m, not the preset's 0.65 m. At 0.65 m he would sit almost on the floor. Keep 0.65 m until the sitting pose is in, or the standing stand-in goes through the roof.
- Head room is measured with a bare head. In the truck a hat or hood has 20 cm. Bumps are not counted.
- The riders have no pack. A pack on his back would go into the seat backs. Someone must decide if it comes off.
- The crawler's three rear seats are tight: 36 cm each, and the shoulders overlap by about 11 cm.
- The sled is 3.5 cm wider than its preset, because the skis are where the preset puts them.
- The sled stands high on its ski legs. The 20 cm of travel needs that room.
- The truck's guards stand high over the wheels, for the 30 cm of travel.
- The shapes do not follow the size sliders. A changed length or width needs a scaled or new model.
- Hitch parts hang down to 0.26 m. The hull above them starts at 0.30 m (sled), 0.45 m (crawler) and 0.47 m (truck).
- No snow blade, no weapon mount, no doors that open. No UVs and no texture.

## What was checked

- Every moving part was tried at 9 heights through its full travel. Skis and front wheels were also tried at 5 steering angles to 28 degrees. Nothing touches the hull.
- The ski legs go through their collars on purpose, so the legs were left out of that test.

## For the import (Coder 4)

- Axes are Unity's: x right, y up, z forward, metres. The origin is on the ground under the middle.
- Each part's pivot is the place in the table. Move it up and down from there; it is not the same height as the boxes in VehicleLook.
- Turn skis and front wheels about y. Roll wheels about x.
- Three material slots: `VEH_Hull`, `VEH_Run`, `VEH_Glass` (glass is see-through).
- Exit points are 0.7 m outside the hull, level with the seat. That is the same distance the game uses now.

### Sled

2.80 x 1.14 x 1.10 m (long, wide, high), 780 triangles.

| Part or point | x | y | z |
|---|---|---|---|
| `Sled_Body` | 0.000 | 0.000 | 0.000 |
| `Sled_exit_left` | -1.250 | 0.000 | -0.336 |
| `Sled_exit_right` | 1.250 | 0.000 | -0.336 |
| `Sled_hitch` | 0.000 | 0.300 | -1.400 |
| `Sled_seat` | 0.000 | 0.760 | -0.336 |
| `Sled_seat_2` | 0.000 | 0.800 | -0.860 |
| `Sled_Ski_L` | -0.468 | 0.000 | 0.980 |
| `Sled_Ski_R` | 0.468 | 0.000 | 0.980 |
| `Sled_Track` | 0.000 | 0.165 | -0.620 |

- Sled seat 1: top of the head 1.64 m, no roof.
- Sled seat 2: top of the head 1.69 m, no roof.

### Crawler

4.60 x 2.50 x 2.40 m (long, wide, high), 1812 triangles.

| Part or point | x | y | z |
|---|---|---|---|
| `Crawler_Body` | 0.000 | 0.000 | 0.000 |
| `Crawler_exit_left` | -1.950 | 0.000 | 0.552 |
| `Crawler_exit_right` | 1.950 | 0.000 | 0.552 |
| `Crawler_hitch` | 0.000 | 0.300 | -2.300 |
| `Crawler_seat` | 0.000 | 0.950 | 0.552 |
| `Crawler_seat_2` | -0.360 | 0.950 | -0.500 |
| `Crawler_seat_3` | 0.360 | 0.950 | -0.500 |
| `Crawler_seat_4` | 0.000 | 0.950 | -0.500 |
| `Crawler_Track_L` | -0.938 | 0.450 | 0.000 |
| `Crawler_Track_R` | 0.938 | 0.450 | 0.000 |

- Crawler seat 1: top of the head 1.84 m, 50 cm to the roof.
- Crawler seat 2: top of the head 1.84 m, 49 cm to the roof.
- Crawler seat 3: top of the head 1.84 m, 49 cm to the roof.
- Crawler seat 4: top of the head 1.84 m, 49 cm to the roof.

### Truck

4.60 x 2.00 x 2.10 m (long, wide, high), 2248 triangles.

| Part or point | x | y | z |
|---|---|---|---|
| `Truck_Body` | 0.000 | 0.000 | 0.000 |
| `Truck_exit_left` | -1.700 | 0.000 | 0.552 |
| `Truck_exit_right` | 1.700 | 0.000 | 0.552 |
| `Truck_hitch` | 0.000 | 0.300 | -2.300 |
| `Truck_seat` | 0.000 | 0.950 | 0.552 |
| `Truck_Wheel_BL` | -0.850 | 0.600 | -1.564 |
| `Truck_Wheel_BR` | 0.850 | 0.600 | -1.564 |
| `Truck_Wheel_FL` | -0.850 | 0.600 | 1.564 |
| `Truck_Wheel_FR` | 0.850 | 0.600 | 1.564 |

- Truck seat 1: top of the head 1.84 m, 20 cm to the roof.
