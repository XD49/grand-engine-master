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
