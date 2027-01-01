# HIT SHAPES: metres from the feet

For the enemy coder. One box per row. All numbers come from the block drawing (`tools/blockout.py`), so they match the play sheets.

- **Centre height** = height of the box centre above the feet.
- **Width** = left to right. **Height** = up. **Depth** = front to back.
- **Front + / back -** = how far the box centre sits in front of (+) or behind (-) the body centre line.
- **Side** = how far to the side. + is the staff side. "+-" means one on each side.
- Boxes stand upright unless the note says they lean.

## Shepherd (stands, 2.7 m)

| Kind | Name | Centre height | Width | Height | Depth | Front + / back - | Side | Note |
|---|---|---|---|---|---|---|---|---|
| Part | Core | 1.38 | 0.34 | 0.34 | 0.34 | 0 | 0 | x2. Open only after breast or back plate is off. |
| Part | Head | 2.40 | 0.30 | 0.56 | 0.30 | 0 | 0 | Not a weak point. |
| Part | Striker motor | 1.95 | 0.24 | 0.28 | 0.28 | 0 | +0.48 | Staff side. Under that shoulder plate. |
| Part | Heat lamp | 1.66 | 0.28 | 0.30 | 0.28 | +0.62 | -0.50 | No plate. Hangs in front. |
| Part | Walk drive | 1.08 | 0.40 | 0.28 | 0.28 | -0.24 | 0 | Under the 2 rear skirt plates. |
| Plate | Breast | 1.50 | 0.58 | 0.72 | 0.12 | +0.33 | 0 | Covers the core from the front. |
| Plate | Back | 1.50 | 0.58 | 0.72 | 0.12 | -0.33 | 0 | Covers the core from behind. |
| Plate | Flank x2 | 1.47 | 0.12 | 0.66 | 0.45 | 0 | +-0.33 | Cover the core from the sides. |
| Plate | Shoulder x2 | 1.91 | 0.40 | 0.50 | 0.60 | 0 | +-0.45 | Staff side one covers the striker motor. |
| Plate | Skirt front x2 | 0.69 | 0.40 | 0.98 | 0.12 | +0.49 | +-0.20 | Leans out 15 degrees at the foot. |
| Plate | Skirt side x4 | 0.69 | 0.12 | 0.98 | 0.40 | +-0.20 | +-0.49 | Leans out 15 degrees at the foot. |
| Plate | Skirt rear x2 | 0.69 | 0.40 | 0.98 | 0.12 | -0.49 | +-0.20 | Cover the walk drive. |
| Body | Frame | 1.03 | 0.50 | 2.05 | 0.40 | 0 | 0 | What is hit when a plate is gone. |

14 plate boxes + 5 part boxes + 1 body box = 20 boxes on one Shepherd. Plates block bullets fully until they break off.

## Swarm: ON HOLD

The bell body was rejected by the director on 1 Jan 2027. The numbers below are the old bell, kept only to show the row format. Do not build them.

| Kind | Name | Centre height | Width | Height | Depth | Front + / back - | Side | Note |
|---|---|---|---|---|---|---|---|---|
| Part | Core | 0.64 | 0.28 | 0.28 | 0.28 | 0 | 0 | x2. Open from every side. |
| Part | Head | 1.07 | 0.24 | 0.14 | 0.24 | 0 | 0 | Not a weak point. |
| Body | Body | 0.60 | 0.72 | 1.20 | 0.72 | 0 | 0 | No plates. |

Whatever body is picked, a swarm machine is 3 boxes: core, head, body.

## What the numbers on screen assume

- The game allows at most 96 machines with a hit shape at once and 20 hunting one player.
- The swarm budget (about 400 triangles near, 150 far) assumes **96 swarm on screen, 20 of them near**: 20 x 400 + 76 x 150 = about 19,400 triangles.
- Plus one Shepherd at about 3,000. A whole raid is about 22,000 triangles.
- 96 swarm x 3 boxes + 20 Shepherd boxes = about 308 hit boxes at the worst.
- These are estimates. Nothing was measured in the engine.


## SWARM = ROLLER (1 Jan 2027, replaces the on-hold bell rows above)

Metres from the feet, when it has stopped and looks at him. One set of boxes per kind. The core and ram boxes are fixed to the shell and turn with it.

| Box | Centre height | Width | Height | Depth | Front + / back - |
|---|---|---|---|---|---|
| CORE (the eye) | 0.35 | 0.26 | 0.26 | 0.16 | +0.24 |
| RAM (kick ram, my proposal in place of a head) | 0.35 | 0.14 | 0.14 | 0.18 | -0.27 |
| BODY | 0.35 | 0.70 | 0.70 | 0.70 | 0 |

- A ball has no head. If a head box is wanted, say so and I will draw a unit with one.
- If the unit grows to 0.9 m (my advice), multiply every number by 1.29.
- 96 at once: 3 boxes each = 288 boxes. About 220 triangles near and 80 far, 20 near + 76 far = about 10,500. Estimates.
- In a joined form every unit keeps its own boxes.


## SWARM = SPIKED MINE, 0.9 m shell (ROLLER-2; 0.9 m DECIDED 1 Jan 2027; replaces the smooth roller rows above)

Metres from the feet, stopped on hard ground, eye aimed at him. Core and ram turn with the shell.

| Box | Centre height | Width | Height | Depth | Front + / back - |
|---|---|---|---|---|---|
| CORE (the eye) | 0.58 | 0.26 | 0.26 | 0.16 | +0.38 |
| RAM (the fat spike, my proposal) | 0.58 | 0.16 | 0.16 | 0.22 | -0.50 |
| BODY (over the spikes) | 0.58 | 1.17 | 1.17 | 1.17 | 0 |

- Body could be the shell only (0.90) if shots between spikes should miss.
- Clamped on a metal wall the same boxes apply, turned with the unit; its centre is 0.55 m out from the plate.
- In fresh snow the unit sits up to 0.4 m lower.


## SHEPHERD-2: main boxes for the three looks (1 Jan 2027)

Metres from the feet; width, height, depth; front + / back -. Plate boxes follow for the picked look only. The older 20-box table at the top is for the first robed look (bell skirt, rejected shape).

| Look | Box | Centre height | Width | Height | Depth | Front/back |
|---|---|---|---|---|---|---|
| A vested | Core | 1.45 | 0.34 | 0.34 | 0.34 | 0 |
| A vested | Head | 2.40 | 0.30 | 0.56 | 0.30 | +0.03 |
| A vested | Striker motor | 1.98 | 0.26 | 0.28 | 0.28 | +0.32 |
| A vested | Lamp on staff | 2.82 | 0.30 | 0.30 | 0.30 | +1.15 |
| A vested | Walk drive | 0.85 | 0.40 | 0.30 | 0.30 | 0 |
| A vested | Frame | 1.05 | 0.50 | 2.10 | 0.50 | 0 |
| B pile driver | Core | 1.62 | 0.34 | 0.34 | 0.34 | -0.05 |
| B pile driver | Head | 2.32 | 0.32 | 0.36 | 0.32 | -0.05 |
| B pile driver | Hoist motor | 2.78 | 0.34 | 0.26 | 0.34 | +0.62 |
| B pile driver | Brazier | 3.12 | 0.34 | 0.32 | 0.34 | -0.20 |
| B pile driver | Knee drives | 0.70 | 0.70 | 0.30 | 0.40 | -0.03 |
| B pile driver | Frame, hammer, rail | 1.10 | 1.10 | 2.20 | 1.10 | 0 |
| C lamp bearer | Core | 1.84 | 0.34 | 0.34 | 0.34 | 0 |
| C lamp bearer | Head | 1.72 | 0.26 | 0.24 | 0.28 | +0.98 |
| C lamp bearer | Bellows | 2.12 | 0.40 | 0.30 | 0.42 | -0.62 |
| C lamp bearer | Lamp on neck | 2.95 | 0.36 | 0.34 | 0.36 | +1.50 |
| C lamp bearer | Leg drive x4 | 1.55 | 0.30 | 0.30 | 0.30 | +-0.60 |
| C lamp bearer | Frame and legs | 1.15 | 0.90 | 2.30 | 2.00 | 0 |


## (OUT OF DATE, replaced by SHEPHERD-6 below) SHEPHERD-4: the CROSS CARRIER, 14 plates and components (1 Jan 2027)

This is the decided Shepherd look. It replaces every Shepherd table above. Measured from the block model `tools/carrier.py` (output `work/c4_boxes_walk.json`, `c4_boxes_plant.json`). Picture: `SHEPHERD4_plates_boxes.jpg`.

Metres. Centre height from the feet; width is left-right, depth is front-back. Front/back = box centre in front (+) or behind (-) of the axle. Left/right = left (+), right (-). The machine faces forward.

Weak points: boxes are upright boxes around tilted plates, so back and chest boxes (2 to 6) are bigger than the plates; two sets are given because the frame tips from 42 to 64 degrees and the rail goes upright; boxes that follow the bones would need only one set. The leg boxes are for one leg position only. The component list and what each does when broken is a plan, not a decision.

### Walking

| # | Box | Under it | Centre height | Width | Height | Depth | Front/back | Left/right |
|---|---|---|---|---|---|---|---|---|
| 1 | Hood | nothing (empty cover) | 2.65 | 0.66 | 1.32 | 0.67 | +1.31 | +0.00 |
| 2 | Back plate, upper | pump | 2.97 | 0.54 | 0.52 | 0.48 | +0.72 | +0.00 |
| 3 | Back plate, middle | CORE (from behind) | 2.58 | 0.60 | 0.50 | 0.47 | +0.36 | +0.00 |
| 4 | Back plate, lower | coil | 2.20 | 0.66 | 0.49 | 0.45 | +0.01 | +0.00 |
| 5 | Chest plate, upper | pump | 2.32 | 0.44 | 0.43 | 0.48 | +1.10 | +0.00 |
| 6 | Chest plate, lower | coil | 1.85 | 0.50 | 0.46 | 0.51 | +0.58 | +0.00 |
| 7 | Flank plate, left | CORE (from the left) | 2.27 | 0.05 | 0.87 | 0.91 | +0.54 | +0.29 |
| 8 | Flank plate, right | CORE (from the right) | 2.27 | 0.05 | 0.87 | 0.91 | +0.54 | -0.29 |
| 9 | Hip plate, left | walk drive | 1.62 | 0.05 | 0.58 | 0.53 | -0.04 | +0.76 |
| 10 | Hip plate, right | walk drive | 1.62 | 0.05 | 0.58 | 0.53 | -0.04 | -0.76 |
| 11 | Shin plate, left | leg piston | 0.74 | 0.05 | 0.49 | 0.64 | +0.30 | +0.74 |
| 12 | Shin plate, right | leg piston | 0.74 | 0.05 | 0.62 | 0.52 | -0.43 | -0.74 |
| 13 | Winch guard, left | hoist motor, hammer catch | 3.75 | 0.05 | 0.84 | 0.84 | +1.26 | +0.27 |
| 14 | Winch guard, right | hoist motor, hammer catch | 3.75 | 0.05 | 0.84 | 0.84 | +1.26 | -0.27 |
| A | CORE | component | 2.29 | 0.30 | 0.30 | 0.30 | +0.59 | +0.00 |
| B | Coil | component | 1.95 | 0.24 | 0.24 | 0.26 | +0.15 | +0.00 |
| C | Pump | component | 2.71 | 0.24 | 0.24 | 0.30 | +0.95 | +0.00 |
| D | Walk drive | component | 1.62 | 1.10 | 0.30 | 0.34 | +0.00 | +0.00 |
| E | Hoist motor | component | 3.56 | 0.34 | 0.34 | 0.34 | +1.39 | +0.00 |
| F | Hammer catch | component | 3.52 | 0.30 | 0.24 | 0.24 | +0.91 | +0.00 |
| G | Hammer block | component | 2.86 | 0.50 | 0.76 | 0.74 | +0.33 | +0.00 |
| H | Censer fire | component | 2.12 | 0.24 | 0.24 | 0.23 | +1.84 | +0.00 |
| - | WHOLE MACHINE (rough) | | 2.08 | 1.62 | 4.17 | 4.61 | -0.28 | 0 |

### Planted

| # | Box | Under it | Centre height | Width | Height | Depth | Front/back | Left/right |
|---|---|---|---|---|---|---|---|---|
| 1 | Hood | nothing (empty cover) | 3.06 | 0.66 | 1.26 | 0.66 | +0.73 | +0.00 |
| 2 | Back plate, upper | pump | 3.15 | 0.54 | 0.64 | 0.28 | +0.21 | +0.00 |
| 3 | Back plate, middle | CORE (from behind) | 2.65 | 0.60 | 0.62 | 0.27 | +0.02 | +0.00 |
| 4 | Back plate, lower | coil | 2.17 | 0.66 | 0.60 | 0.26 | -0.16 | +0.00 |
| 5 | Chest plate, upper | pump | 2.69 | 0.44 | 0.56 | 0.30 | +0.80 | +0.00 |
| 6 | Chest plate, lower | coil | 2.06 | 0.50 | 0.59 | 0.32 | +0.50 | +0.00 |
| 7 | Flank plate, left | CORE (from the left) | 2.44 | 0.05 | 0.95 | 0.74 | +0.30 | +0.29 |
| 8 | Flank plate, right | CORE (from the right) | 2.44 | 0.05 | 0.95 | 0.74 | +0.30 | -0.29 |
| 9 | Hip plate, left | walk drive | 1.62 | 0.05 | 0.58 | 0.53 | -0.04 | +0.76 |
| 10 | Hip plate, right | walk drive | 1.62 | 0.05 | 0.58 | 0.53 | -0.04 | -0.76 |
| 11 | Shin plate, left | leg piston | 0.74 | 0.05 | 0.51 | 0.63 | +0.19 | +0.74 |
| 12 | Shin plate, right | leg piston | 0.74 | 0.05 | 0.63 | 0.49 | -0.50 | -0.74 |
| 13 | Winch guard, left | hoist motor, hammer catch | 5.05 | 0.05 | 0.79 | 0.79 | +2.05 | +0.27 |
| 14 | Winch guard, right | hoist motor, hammer catch | 5.05 | 0.05 | 0.79 | 0.79 | +2.05 | -0.27 |
| A | CORE | component | 2.47 | 0.30 | 0.30 | 0.30 | +0.35 | +0.00 |
| B | Coil | component | 2.00 | 0.24 | 0.24 | 0.26 | +0.06 | +0.00 |
| C | Pump | component | 3.00 | 0.24 | 0.24 | 0.30 | +0.52 | +0.00 |
| D | Walk drive | component | 1.62 | 1.10 | 0.30 | 0.34 | +0.00 | +0.00 |
| E | Hoist motor | component | 5.00 | 0.34 | 0.34 | 0.34 | +2.27 | +0.00 |
| F | Hammer catch | component | 4.65 | 0.30 | 0.24 | 0.24 | +1.95 | +0.00 |
| G | Hammer block | component | 4.05 | 0.50 | 0.66 | 0.40 | +1.95 | +0.00 |
| H | Censer fire | component | 4.17 | 0.24 | 0.24 | 0.23 | +2.57 | +0.00 |
| - | WHOLE MACHINE (rough) | | 2.73 | 1.62 | 5.45 | 3.66 | +0.93 | 0 |

## SHEPHERD-6: the CROSS CARRIER, 8 plates, 1 core, 2 modules (11 hit boxes)

Metres from the feet. Replaces the SHEPHERD-4 table of 14 plates. Shapes and places are Art 2's proposal; counts are the director's; cover and health are from `reports/lead/talk-pages-01-01/cross-carrier-req-1.html`.


### WALKING

| Kind | Name | Centre height | Width | Height | Depth | Front + / back - | Side |
|---|---|---|---|---|---|---|---|
| Plate 1 | Hood | 2.60 | 0.66 | 1.32 | 0.67 | +1.31 | +0.00 |
| Plate 2 | Chest, upper | 2.20 | 0.58 | 0.57 | 0.62 | +1.13 | +0.00 |
| Plate 3 | Chest, lower | 1.78 | 0.62 | 0.57 | 0.62 | +0.57 | +0.00 |
| Plate 4 | Back, upper | 2.82 | 0.66 | 0.63 | 0.69 | +0.64 | +0.00 |
| Plate 5 | Back, lower | 2.23 | 0.70 | 0.62 | 0.68 | +0.11 | +0.00 |
| Plate 6 | Hoist guard | 4.62 | 0.74 | 1.41 | 1.42 | +1.93 | +0.00 |
| Plate 7 | Hip guard, left | 1.61 | 0.06 | 0.96 | 1.00 | +0.14 | +0.84 |
| Plate 8 | Hip guard, right | 1.61 | 0.06 | 0.96 | 1.00 | +0.14 | -0.84 |
| Module 1 | Hoist motor | 4.63 | 0.96 | 0.79 | 0.81 | +1.94 | +0.02 |
| Module 2 | Walk drive | 1.72 | 1.52 | 0.99 | 0.80 | +0.14 | +0.00 |
| Core | Core | 2.26 | 0.27 | 0.32 | 0.29 | +0.61 | +0.00 |

### PLANTED

| Kind | Name | Centre height | Width | Height | Depth | Front + / back - | Side |
|---|---|---|---|---|---|---|---|
| Plate 1 | Hood | 2.53 | 0.66 | 1.32 | 0.67 | +1.31 | +0.00 |
| Plate 2 | Chest, upper | 2.12 | 0.58 | 0.57 | 0.62 | +1.13 | +0.00 |
| Plate 3 | Chest, lower | 1.70 | 0.62 | 0.57 | 0.62 | +0.57 | +0.00 |
| Plate 4 | Back, upper | 2.74 | 0.66 | 0.63 | 0.69 | +0.64 | +0.00 |
| Plate 5 | Back, lower | 2.16 | 0.70 | 0.62 | 0.68 | +0.11 | +0.00 |
| Plate 6 | Hoist guard | 6.02 | 0.74 | 1.08 | 1.14 | +0.04 | +0.00 |
| Plate 7 | Hip guard, left | 1.53 | 0.06 | 0.96 | 1.00 | +0.14 | +0.84 |
| Plate 8 | Hip guard, right | 1.53 | 0.06 | 0.96 | 1.00 | +0.14 | -0.84 |
| Module 1 | Hoist motor | 5.98 | 0.96 | 0.60 | 0.92 | +0.06 | +0.02 |
| Module 2 | Walk drive | 1.65 | 1.52 | 0.99 | 0.80 | +0.14 | +0.00 |
| Core | Core | 2.18 | 0.27 | 0.32 | 0.29 | +0.61 | +0.00 |
