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

## v2: LOCKED direction (director, round 8): "we walk up into the engine just for the lever"
This replaces the L1/L2/L3 pick above. The station is a **raised platform you walk up to, inside the engine's face**, above and behind the centre output. Tray and belts stay clear below.

### Placement (for Systems' sys-engine-layout revision)
- **The Stroke Pulpit** (Ancient name; on screen just "the lever"): a platform **3 × 3 m** at the **top of step 1** (~3.9 m up at 1.5×), set **back into the centre of the side**, right above the output.
- **Facing in:** the lever box stands at the platform's inner edge, so the player faces **into** the engine: the flywheel turning in its bay straight ahead, and the Casting Wheel flipping bars below and to the side. You shift, and the wheel answers in front of you.
- **Below it, clear:** the output (tray, or a 2×3 tray, or 3 trays) sits on the ground under and in front of the platform. Belts and inserters run under it and round it; the platform's underside is open, at least 3 m clear.
- **The way up:** one **straight stair or ramp cut into the step face**, along the side **away from the fuel mouth**, from the ground beside the output to the platform. It's the same on all 4 sides.
- **Human scale (never scales):** stair 1.5 m wide, 0.2 m rise / 0.3 m tread (a ramp at ≤ 1:4 instead if the Driver's movement prefers it), rails 1.1 m, platform 3 × 3 m, lever box today's size. At 2× only the stair gets longer (more steps); nothing else changes.
- **Hand-feed walk (tier 0):** crank on the platform, walk down ~20 steps (about 4–5 s), grab bars from the tray. The trip is short, and the stair gives the rhythm a beat.
- **Camera:** the F glide ends behind and above the platform, looking over the lever into the bay. In a raid the platform is a raised spot with one way up: a good place to fight from, and a risk.
- **Knobs for the test bed:** `pulpit_h` (default = step 1 height), `pulpit_setback_m` (how far into the face, default 2), `stair_side` (away from fuel).

### Lore: why you climb
- **The rite was a climb** (design v1 §1: four steps = the four strokes). The first step is **intake**, the stroke where the god breathes in. The Ancients said **the Master's hand is the god's first breath**, so the priest never worked the lever from the ground. They climbed one step *into* the god and stood at its intake, above the offering, facing its heart.
- **Above the offering, never on it:** the bars land below the pulpit. The priest gives the rhythm; the wheel gives the offering down to the people. The tray is the people's, the lever is the Master's.
- **Facing in:** a mechanic faces the machine, not the crowd. The pulpit has no view of the base, only of the god's working parts; that is the Ancients' humility.
- The pulpit's floor carries the **four-stroke glyph**, and its rail is a **tick ring** (Engine details lore list). Each pulpit has its side's guardian plate (south 1, east 3, north 4, west 2).

## Locked (director, 2026-12-02)
- **F (the burn view) works only on the Stroke Pulpit**, at the lever. Hand-feeding (E) stays at the trays. Lore: the tray is the people's, the lever the Master's; the climb is the rite.
