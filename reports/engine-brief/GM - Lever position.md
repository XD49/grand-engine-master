# GM: where the lever box goes when the output owns the centre
Grand Mechanist, 2026-12-01. Director on sys-engine-layout: *"where is the lever if the output is in the centre?"* GM owns the station objective (objective 5: the player's station faces the working parts). Also: the output may grow (a 2×3 tray or 3 trays). Input for Systems' test bed; the shape still waits for the mouth play test.

## What the station needs
1. **It faces the working parts:** from the lever box you see the flywheel spin and the Casting Wheel flip bars when you rev and shift.
2. **It stays off the ground lanes:** the mouths (M1 at ±2 tiles) and the output in the centre need their tiles free for inserters, belts and a bigger tray.
3. **It's close to the output:** at tier 0 you crank, then pick bars by hand, so it should be a few steps away, not a walk.
4. **The same on every side** (objective 10).

## Options (seen from outside, facing one side)
```
        L1 Pulpit above          L2 Beside the bay (rec)       L3 Inside the bay
   step 1: [LEVER]              step 1:  [LEVER]>  |bay|        |  bay  |
           |  bay  |                     |  bay: wheel  |       | wheel |
           | wheel |                     |   + flywheel |       [LEVER]  (back to factory)
   ground: fuel [TRAY] ore      ground: fuel [ TRAY ] ore       ground: fuel [TRAY] ore
```
| | **L1. Pulpit above** | **L2. Beside the bay** (GM pick) | **L3. Inside the bay** |
|---|---|---|---|
| Where | On step 1, right above the centre output, facing out | On step 1 at the bay's edge, turned sideways to look **across** the bay at the flywheel and the Casting Wheel | In the bay, between the wheel and the tray, facing the engine |
| Faces the working parts | Partly: the wheel is behind and below you | **Yes**: the wheel and flywheel fill the view, the tray below | Yes, fully |
| Ground lanes | Free | **Free** | The tray's back is blocked |
| Bigger output (2×3, 3 trays) | Fits | **Fits**: the tray grows on the ground in front; the lever stays on the step | Hard: less room in the bay |
| Feel | A priest's pulpit; a grand view | A driver's cab next to the machine | Inside the machine; cramped, and the camera is boxed in |
| Raid | Good overview, exposed | Short stairs, a wall at your side | Trapped in a pit |

**GM pick: L2.** It keeps the station's cause and effect (you shift, you see the wheel answer), leaves every ground tile to the factory, and doesn't move when the output grows. Short stairs from the ground beside the tray keep the tier 0 "crank, then grab bars" trip to a few steps.
- Which side of the bay (left or right)? Put it on the side **away from the fuel mouth**, so feeding by hand and cranking don't stand in each other's way. Same on all four sides.
- Lore: the Ancients' **"cab"**: the priest stood beside the wheel, not over the offering. The rev dial on the lever box is the HUD dial (Engine details lore list).

## For the test bed (Systems, Coder)
- Knob `lever_pos`: L1 / L2 / L3, so the director can try it in the same play test as the mouths. L2 as the default.
- A grey-box stair (3 steps) and a 2×2 landing are enough; no art.
