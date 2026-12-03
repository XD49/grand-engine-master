---
name: engine-camera-cutaway
description: "Director picked cut-away camera (B) for the engine; it triggers when F starts the crank, not on walk-in (2026-12-01)"
metadata:
  node_type: memory
  type: project
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-11-30T18:29:50.796Z
---

Director chose Option B (cinematic cut-away, letterbox, front wall cut away, big rev dial low-left, trace in bottom bar) from the engine bay mockup (artifact https://claude.ai/artifact/Fw6XRW3wt6nUhM6FJjmyjL, Blender script tools/blender/make_engine_mockup.py, commit 5c10fc0).

On F the camera smoothly MOVES (glides, not a hard cut) from 3rd person into the B framing; this happens when the player presses F near the engine to start cranking — NOT when they simply walk up. Walking around stays normal 3rd person. Open question raised 2026-12-01: how B works when the player can stand on any of the engine's 4 sides.

**Why:** the move should feel like a deliberate "take the controls" moment tied to the hand crank ([[hand-crank-progression]]).
**How to apply:** F was "hold: ship" in the mockup — F now also means crank-start, so ship needs a context rule or another key. See [[core-loop-direction]].

**Idea proposed by the director (2026-12-01, not yet approved as final):** the mockup engine is 1/4 of the Grand Engine. Four identical engines form the sides of a square, each with its see-through side and lever stand at the middle of the outer face, so every side looks the same (this answers the four-sides camera question). The flywheels face each other in the central courtyard; a light beam rises from the gap between them and calls enemies to the base (raid lure). Geometry note: an inline engine's flywheel sits at its end, so for the flywheels to face inward from the middle of each side they need a side drive (gearbox at mid-crank). Corners are free for exhaust towers.

**Director, 2026-12-01 (proposed, discussing):** the engine is ancient-civilisation relic tech (lore in reports/Brainstorm - urgency and end goal.md: restore and fire the relic, Grand Ignition, restoration wakes guardians) — the Blender mockup's modern inline-6 look is graybox only. The beam fires at the END of the ignition sequence with a big explosion as the finale; the number of gears pushed through the gearshift sets how big the beam and explosion are. Open: how the sequence ends (player chooses when to fire vs auto at top gear vs on a failed shift).

**Director correction, 2026-12-01:** all four relic engines are ALWAYS there; the player never builds them, they learn how to use them. The ending question is already answered by the existing burn rule: pushing more gears raises the risk of meltdown (lose everything), so the player chooses to ship early. Ship = the beam + explosion finale, sized by gears pushed. Meltdown stays the bad outcome.

**Plan approved 2026-12-01:** https://claude.ai/artifact/TEWBd1VskeCaXSVjFyHXGD (repo copy reports/Plan - ignition sequence and four relic sides.md). Answers: build and do everything in 3rd person with one key to switch to top-down any time; two sides can run at once (by then one side runs long, so two brings pressure back; later upgrades link sides to run together); idle sides stall. Next: engine (relic) design exploration with options, then Unity slices 1-5.

**Director, 2026-12-01 (design pick):** rejected the four style options (stone/brass/monolith/ruin); kept the ORIGINAL mockup inline-6 design language, reskinned as ancient unbreakable, irreproducible old steel. The relic is a PLUS of four linear engines: flywheels at the inner ends around the beam pit, levers at the outer tips, side pipes and exhausts added. Gliding in on F = x-ray view (near wall turns to faint glass). Plus render: tools/blender/make_relic_plus.py, page https://claude.ai/artifact/Y5T69TA8LWJcWYkkkau8ZW, commit 19ba247; finishes offered: black forged / watered (damascus-like) / weathered.

**Director's own engine concept, 2026-12-01 (supersedes my plus blockout):** the director modelled the relic in Blender: four detailed V8s in a plus on a square platform, open square in the centre. The belt/pulley front ends face the centre; the bellhousing (flywheel housing) is at each outer end, with the lever box beside it where the player stands. Each bank has 4 tall velocity stacks on top. The exhaust headers sweep out of both banks in long bundles that fill the four corners and end in open pipe mouths at the platform edge. File location not yet known (not in the repo).

**Director, 2026-12-01 (art direction):** the pipe mouths on the platform edges are where fuel/ore goes IN and smelted ore comes OUT. Art style is LOW POLY with low-res realistic PBR textures, PS2-like. "Black forged" steel, but not too black. X-ray must be a REAL section cut showing pistons in the cylinders, not glass. Rebuild: tools/blender/make_relic_v8.py (128 px numpy textures gunmetal/hammered/blued/burnished in ArtSource/_RelicV8/tex), page https://claude.ai/artifact/8T3Un75str7LPLqX2wWH2Q, commit 615ba0c. The V8 cut goes through one bank's cylinder centres with the camera about 45° down (a 90° V can't be cut from a level side view).


**Correction 2026-12-01:** the V8 in the concept was a mistake (it came from a downloaded model). Each arm is a STRAIGHT 4: one row of four cylinders per side, pistons VERTICAL to the floor, firing order 1-3-4-2. The director is now modelling the relic themself, working from ArtSource/_RelicReference/GrandEngine_RelicReference.blend and "reports/Relic engine - rigging guide.md" (names and pivots the code drives; no armature).

**Built 2026-12-01 (night):** the burn view glides to the director's own Blender camera ("Camera ref": low, 14 mm, at the outer-left corner of the arm, looking across its side), copied to whichever side the player stands at. The x-ray is a real section cut through the bore centres, as the director wanted. See [[relic-build-state]].
