# Mechanist: Grand Engine design v1 (task #31, track 2)
Grand Mechanist, 2026-12-01. One card that locks the engine; then the Coder builds it in one pass (rule 14).
**Locked inputs:** scale **1.5×** to try first (designed to grow to 2×); bars come out of a **Casting Wheel** (M1); the pyramid goes toward **P1 stepped**, with the engine slowly rebuilding from a ruin (director); no glow from below; light from the top (tower caps, apex, beam).
Director's words: *"I like P1 with the progression idea of how the engine slowly rebuilds; maybe at first it looks more like a ruin. Add more detail and lore on why the design is like this. Watch the wheel in front; make sure it doesn't intersect the front wall."* And: *"each side has one [casting wheel], right? So the input from that side spits out from the same side."*

> **SUPERSEDED layout (2026-12-03, GM):** the layout here (hopper left, output right, one tray) is old. The locked layout is symmetric: twin hopper trays, a centre bar shelf, the Pulpit in the face and stairs from both sides (World Book ch3; trays v06). The lore (§1) and stages (§2) are still read as DRAFT in ch3. The stage strip needs redoing on the locked layout.

## 1. Why it looks like this (lore)
- **The Grand Engine is a temple first.** The Ancients built every engine as a place of worship, and the Grand Engine, their masterpiece, is a **stepped pyramid** because their rite was a climb.
- **Four steps = the four strokes.** A priest climbed in order: **intake** (the bottom step, where fuel is fed), **compression**, **power**, **exhaust** (the top floor). The apex is where the engine's power leaves the world as the beam: the power stroke made visible. Every bar shipped "climbs the steps".
- **The steps are also how it cools.** Heat climbs the stone and leaves at the top, so frost never settles on a running engine (the warm ring starts here).
- **Four corner towers** are the watch towers of the four guardian orders, one per side. Each is also its arm's great exhaust. A lit tower means "this side's arm is awake".
- **Four arms, four sides, one rite each.** Each arm is fed and drained on its own side: fuel goes into its hopper, bars come out of its Casting Wheel (the Offering Wheel), all on the same face. The Ancients never carried an offering round the temple.
- **Why it is a ruin.** In the **Great Burnout** the God Engines' blast tore the temple apart: the apex cap was thrown down, the upper steps cracked, three towers fell. The core (arms, crank, flywheels) survived, because it was built never to break. **You don't build the Grand Engine; you restore it.** Each side you wake brings its quarter of the temple back, and the player sees, piece by piece, what the Ancients built.

## 2. Stages: ruin → whole
| Stage | When | What you see |
|---|---|---|
| **0. Ruin** | Start, before the first ignition | Broken steps with rubble; the apex cap lies in pieces at the foot of the north side; three towers are broken stubs, the south one cracked; frost on everything; script dark |
| **1. First fire** | First ignition (~0:02) | The **south** arm runs: its hopper, flywheel and Casting Wheel move; the south quarter is restored clean and its tower lit (rebuilt in one short moment, like the other sides). The rest is still ruin. |
| **2. Second side** | East breach (~2:15) | The east quarter rebuilds: steps clean, rubble gone, the east tower stands whole and lit, script on its step edges glows faintly |
| **3. Third side** | North breach (tier 4) | Same for the north; the fallen cap pieces are cleared |
| **4. Whole** | Fourth side | The west quarter rebuilds and the **apex cap goes back on and lights**; the beam fires from the tip; the full pyramid silhouette |
Rule: the rebuild happens **as a short moment** when the side opens (stones lift into place, the tower lights): a reward beat, not a slow change.

## 3. One side's layout (the same on all four faces)
Seen from outside, facing one side:
| Left | Centre | Right |
|---|---|---|
| **Hopper** (input): belts end here | **Flywheel bay**: the flywheel stands in an open notch cut through the steps, with a pit below; the **lever box** at the bay's mouth where the player stands | **Casting Wheel** (output): driven by a belt from the flywheel; bars flip in an arc onto a ramp into a **tray**; later the Bar chute tech puts an inserter on the tray |
- **The wheel never touches the wall:** each arm's outer end sits in a **flywheel bay**: a notch through all the steps, the wheel's width plus 1 m each side, open to the sky, with a pit 1 m deeper than the wheel's lowest point. The steps' front walls stop at the bay's edges.
- Input left, output right, on every side, so the player learns it once.
- The arm's own exhaust stacks (which poked through the slope in P1 v01) move into the corner towers: one big exhaust per side, not four small ones.

## 4. Size: 1.5× now, ready for 2×
- At 1.5×: base 44 m, 4 steps of ~3.9 m, apex ~36 m, flywheel ~10.5 m, Casting Wheel ~7 m.
- **Grow rule (for 2×):** the temple (steps, towers, cap, flywheels, arms) scales; the **human-sized parts don't** (lever box, hopper mouth, tray, stairs, railings stay at today's size). Then 2× is one number for the Coder, not a redesign.
- The factory camera zooms out near the engine (Art's scale study: at today's zoom 1.5× shows only one corner).

## 5. Brief for Art (#31 renders, grey box, 1.5×)
1. **Stage strip:** stages 0, 1, 2, 4 (skip 3) from the iso camera and the far side view. Stage 0 must read as a ruin (rubble, fallen cap, tower stubs, frost); each stage after it shows the restored quarter clean and its tower lit.
2. **One side close-up:** front view and top view of the south face at stage 1: hopper left, flywheel in its bay with the pit and the lever box, Casting Wheel right with ramp and tray. Show clearly that the wheel clears the step walls (a dimension line).
3. **2× check:** one iso frame of stage 4 at 2× with the lever box, hopper and tray at human size next to the Driver.
- Base it on `ArtSource/Relic/Options/Pyramid/PH_RelicOpt2_PyramidP1_s0_v01.blend` (copy). Board sheet: `reports/board/img/Art - Engine v1 stages.png` and `Art - Engine v1 side layout.png`.

## 6. Card
`eng-design-v1`: one question, "Lock this engine design?" (yes / change some), with the stage strip, the side layout and the lore. On yes: `Studio - Locked.md`, then the Coder.

## 7. Art's v1 renders (2026-12-01) and three confirmed choices
- Sheets: `Art - Engine v1 stages.png`, `Art - Engine v1 side layout.png`, `Art - Engine v1 2x check.png`. Blend `ArtSource/Relic/EngineV1/PH_GrandEngine_v1_s0_v01.blend`.
- The wheel clears each bay wall by 1.05 m, with 1.05 m behind it; the pit is 1 m below.
- Confirmed: (1) stage 1 restores the whole south quarter clean; (2) the Casting Wheel stays 7 m at 2× (bars are human-sized, so its moulds are too); (3) the fallen cap pieces lie at the north foot.
