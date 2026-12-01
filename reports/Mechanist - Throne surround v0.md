# Mechanist: Flywheel Throne surround v0 (task #26)
Grand Mechanist, 2026-12-01. Director: engine = option 2, the Flywheel Throne, but **the empty area around the 4 towers needs something** (eng-relic-option).
Base: `ArtSource/Relic/Options/PH_RelicOpt2_FlywheelThrone_s0_v02.blend`, renders `renders/PH_RelicOpt2_s0_v02_*`.

## 1. What is empty
- The plinth has **4 bare corner quadrants**, one between each pair of arms, with an exhaust tower standing in each.
- Round the plinth there is **bare ground** with nothing that says "this is the heart of Home".
- Rule for every option: **it must do a job in the game**, not just decorate. And it must not block the camera glide (F), the x-ray view, the lever boxes or the drop gearboxes.

## 2. Options (each one fills the 4 quadrants; some also add a ring)
| | **A. Feed hoppers** (recommended) | **B. Firing-order floor** | **C. Coolant moat** | **D. The Deep Grate** |
|---|---|---|---|---|
| What it is | Each quadrant holds a big iron **hopper** (fuel in) and an **ash pit** (spent fuel out), one pair per arm | A large brass **dial inlaid in the plinth floor**: 4 sectors, one per arm, each lights in firing order as the engine runs | A ring **channel of pale-green coolant** round the plinth, crossed by 4 bridges at the flywheel ends | The quadrants are **iron grates**; below them a shaft drops into the dark, with a faint glow that pulses with the engine's beat |
| Game job | **Belts end here.** The factory feeds the engine in the open: you watch fuel piles shrink and ash grow. A starving arm shows an empty hopper at a glance. | **Reads the engine's state**: which arm fires, which one is stalled (sector goes dark), the rhythm for hand-cranking. The tutorial points at it. | **Shows heat**: steam when hot, ice skins over when the engine stalls. In a raid, the 4 bridges are chokes round the engine. | **Lore landmark**: the God Engine under Home. The glow is a heartbeat meter: brighter and faster as the engine runs harder. |
| Lore | The rite of feeding: the Ancients fed the god by hand, then by chute | The firing order is the oldest rite; the dial is its prayer wheel | Coolant is the world's water; the moat is the only liquid water near Home | The Grand Engine is the starter of a God Engine sleeping below |
| Cost | Medium: 8 props + belt end points (code: hoppers are the engine's input ports) | Low: floor decal + 4 emissive sectors | Medium: ring mesh, 2 materials (water/ice), pathing for bridges | Low: grate mesh + emissive plane below |
| Risk | Busy: must stay below the arm height so the cut-away still reads | Floor is seen mainly from above (top-down fine, 3rd person weaker) | Blocks building next to the engine; pathing work | Pure mood unless the glow carries information |

**Recommendation: A in the quadrants + B on the centre floor** (around the drive hub). A gives the factory a visible end point at the engine; B gives the hand-crank rhythm a readable picture. C and D are good later layers (C can be the warm-ring edge's first "water", D can come with the God Engine reveal).

## 3. Brief for Art (grey boxes, stage 0)
- **Work from a copy** of `PH_RelicOpt2_FlywheelThrone_s0_v02.blend` (keep the original read only). Save as `ArtSource/Relic/Options/Surround/PH_RelicOpt2_Surround{A,B,C,D}_s0_v01.blend`, plus `PH_RelicOpt2_SurroundAB_s0_v01.blend` (the recommended mix).
- **A. Feed hoppers:** per quadrant, one hopper (open-top tapered box, about 3 m wide, top no higher than the cylinder block tops) with a chute to its arm's block, plus one low ash pit (sunken box with a grate) at the outer corner by the tower. One belt end stub from the plinth edge into each hopper.
- **B. Firing-order floor:** a round brass disc on the plinth round the drive hub, split in 4 sectors; mark sector numbers 1-3-4-2 (firing order); one sector lit (emissive orange), three unlit.
- **C. Coolant moat:** a channel about 2 m wide and 1 m deep, 1–2 m out from the plinth edge, all the way round; 4 bridges at the flywheel ends. Two material slots: pale green coolant and pale white ice (show half and half in one render).
- **D. Deep Grate:** each quadrant replaced by a grate (iron bars) over a dark shaft; one emissive plane about 6 m down, dull orange.
- **Renders:** the same 6 cameras as v02 (top, iso, third, xray, station, centre), 1600×900, so they line up with the existing option-2 renders. Put them in `ArtSource/Relic/Options/renders/` with the same naming.
- **Colours:** the approved grey-box colour plan; brass for B, coolant green for C.
- **Done when:** 5 blends + renders exist; GM builds the board card (one panel per option, recommended first).

## 4. Card
- Card id `eng-throne-surround` in `reports/board/mechanist.json`, once Art's renders are in. Choices: A+B (rec), A only, B only, C, D, mix other.
