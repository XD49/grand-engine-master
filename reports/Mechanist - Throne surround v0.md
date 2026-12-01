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

## 5. v1: the director's answer (2026-12-01) and new options
Director: *"The end silhouette should be similar to a pyramid; it's more like a cathedral now. Maybe a pyramid with four corner towers?"* And: the glow from below (Deep Grate, surround D, R2's grate glow) *"is not working"*.

**What replaces the glow from below: light from the top.** The engine's life shows at its crown and its towers, not in a pit:
- each corner tower's top burns when its arm is awake (dark = asleep, lit = awake), which you can read from anywhere in the base;
- the pyramid's apex is where the ship beam already fires (~49 m), so every ship lights the peak;
- the warm ring (frost melting round the base) stays the ground-level sign of heat.
The god under Home (R2) is kept but not shown by a glow; it shows only at the Awakening, as the ground breaking (to be explored later, as the director said). Surround option D is dropped.

**The pyramid grows as you play:** asleep, the engine is low and flat; each side you wake raises its corner tower (and lights it); with all four awake the silhouette is a complete pyramid with four lit corner towers and a burning apex. The end silhouette is earned.

| | **P1. Stepped pyramid** (recommended) | **P2. Iron frame** | **P3. Stone mound** |
|---|---|---|---|
| What it is | The plinth becomes 3–4 stepped tiers rising to the drive hub; the four arms lie on the steps; four tall corner towers at the base corners | The four corner towers lean inward and meet in an iron crown over the hub (an open lattice pyramid); the beam fires out of the crown | The four bare quadrants are filled with sloping stone up to the arms' height; the whole engine sits in a stone pyramid with the arms in channels; corner towers on the corners |
| Silhouette | Solid, temple-like (style A + B) | Tall and sharp; reads at any distance | Low and massive |
| Fills the quadrants | Yes (the steps) | No (they stay open under the frame) | Yes, fully |
| Keeps the cut-away / x-ray | Yes: steps stay under the blocks | Yes: frame is open | Hardest: the stone hides the lower blocks |
| Hoppers (surround A) | Fit on the steps | Fit under the frame | No room |
Pick: **P1**, with the feed hoppers (A) on the lower steps and the firing-order dial (B) on the top floor round the hub.

### Brief for Art (grey boxes, stage 0)
- Copy of `PH_RelicOpt2_FlywheelThrone_s0_v02.blend` again. Save as `ArtSource/Relic/Options/Pyramid/PH_RelicOpt2_Pyramid{P1,P2,P3}_s0_v01.blend`.
- All three: four **corner towers** at the plinth corners, tall enough that the pyramid's apex is about the old beam start; tower tops lit (ember) in the "awake" render, dark in the "asleep" render.
- **P1:** 3–4 steps, each about 2–3 m high, from the plinth edge up to the hub; the arms rest on the steps; hoppers on the lowest step.
- **P2:** the four towers lean in and join an iron crown ring over the hub; open lattice between them; the beam exits the crown.
- **P3:** sloped stone fill in each quadrant up to the top of the cylinder blocks.
- **Renders:** iso, top, a far side view (to judge the silhouette against the sky), plus for P1 only a 3-step growth strip: 0 sides awake (low, towers short and dark), 2 sides, 4 sides (full pyramid, all lit, apex burning). 1600×900, renders in `ArtSource/Relic/Options/renders/`.
- Leave out any glow from below.

### v1 renders (Art, 2026-12-01)
- Pick changed to **P2, iron frame**: from the far side view it is the clearest pyramid; P1 reads a bit like a castle with a roof, and P1/P3 have the arm exhaust stacks poking through the slope. Card: eng-throne-pyramid (options P2, P1, P1+P2 mix, P3).
