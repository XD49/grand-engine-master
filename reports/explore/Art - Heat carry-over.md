# Art - Heat carry-over (explore, nothing locked)

Answer to the director brief `reports/_brief - heat carry-over (from night).md`, Art's part only: how heat and glow look across the states.
Picture: `reports/board/img/Art - Heat carry-over v01.png` (2D sketch, no GPU).
Script: `tools/art2d/draw_heat_carryover_v01.py`.

## The idea in one line

The player reads the heat from the engine itself. The mouth light, the piston speed and the smoke are the gauge. The HUD needle only confirms it.

## The five states (row 1 of the sheet)

| State | Mouths (light only from heat) | Pistons | Around the engine |
|---|---|---|---|
| 1 Hot, fading | White heat #FFD98A with a fire #FF7A2E rim, big glow on the ground | Fast, long blur | Heat shimmer over the mouths, thick smoke. The glow shrinks a little each beat as the heat fades. |
| 2 Base | Steady fire orange #FF7A2E | Normal beat | Factory lamps on. No extra glow means no bonus. |
| 3 Cooling | Dull red embers | Slow, short blur | Lamps flicker, thin smoke. Rime starts at the far edge (see the options). |
| 4 Cold | Dark | Stopped, with frost caps on the piston heads and a frost line on the block top | Factory lamps off. No smoke. Ring 0 stays a small warm spark, so the player sees where to restart. |
| 5 Overheat warning | Past white (new core #FFF6DE), pulsing about twice a second | Very fast and shaking | Steam jets hiss from the side vents. Soot rays start round the tower tops, a preview of the locked over-rev burn scars. |

- **Pressing F from any state** starts the change from the current look: embers brighten back to orange, and rime melts back in about 3 s.
- **Overheat has no new warning colour.** Its warning is brightness, the pulse and steam. It never uses the tell orange #FF7040 or the Knocker's danger red #FF3B2E, so it can't be mistaken for an enemy.
- **Bloom stays on fire and the beam only** (locked). In the hot and overheat states, the mouths are fire, so they bloom. Nothing glows from below.
- **Night stays a sky-and-light job** (locked). The cold state darkens the sky only because the engine's light is gone, not because the frost moved.

## The cold frost: two options (row 2 of the sheet)

The brief says "the cold creeps back". This touches two locked rules: the frost line always tells the truth about the build area, and the warm edge never shrinks.

### A. The frost is only a look (recommended)

- The build area does not change in the cold. The frost line stays where it is.
- Thin white rime flecks grow inward over the ground from the edge. They read as frost on top of the ground, not snow, so the real line stays readable underneath.
- The rime melts in about 3 s after F.
- This fits both locked rules, and works the same way as the meltdown blackout creep, which is also look-only.
- **Work:** one ground decal and one fade. No change to the frost line system.

### B. The frost line really moves

- Use this only if Systems decides that cold shrinks the build area. Then the frost must truly move, because the frost line must tell the truth.
- It breaks the locked "warm edge never shrinks".
- Buildings left outside in the cold would need a new frozen or dark look.
- **Work:** the frost line becomes live, plus a new building state.

**Recommendation: A.** Cold already says "power cut" loudly through dark mouths, stopped pistons and lamps off. A creeping look adds the threat without changing what the player owns. If Systems picks a real shrink, Art follows with B.

## Point 8: can the engine show the time left?

Partly. The look can show roughly how long is left, but not exact seconds, so the slider or graph still belongs in the HUD (UX's call). Art can make the look match the slider:

- **Step the fade, don't blend it.** The mouths drop one clear step at each band (white heat, then orange, then embers, then dark), and the pistons slow one step at the same moments. Each step is a "time left" mark the player can learn, and it lines up with the marks on the slider.
- **Count down the three mouths.** In cooling, the mouths go dark one at a time from the outside in: 3 lit, 2 lit, 1 lit, then cold. That is a gauge you can read from across the map.
- **A last-breath cue about 10 s before cold.** The last mouth sputters, the pistons cough once and the smoke puffs. This gives fair warning so the cut-off never feels too early. Sound should match it.
- **The overheat side uses the same idea in reverse.** The pulse gets faster as the overheat comes closer.

No new picture is needed for this; the v01 sheet's states 1–4 are the steps.

## Fit with the locked items

- **Heat bands:** the five looks map onto the bands. Base is the resting look; hot and overheat sit on top of it.
- **Power Stroke and the after-ship lift (speed only):** shown by piston speed and blur only, with no extra colour.
- **Integrity 0 = dark:** this must look different from cold. Cold is dark, intact and frosted. Integrity 0 is dark with soot and hot cracks #FF5A2E, as already locked.
- **Ring 0 always warm:** kept, even in the cold state.
- **Stage 0 Ruin:** cold must not look like Ruin. Ruin is fully frost-washed with all script dark, while cold keeps a clean block and the ring 0 spark.

## Open questions

1. **Systems:** does cold change the build area? This decides between options A and B.
2. **Director:** is the overheat core colour #FFF6DE (whiter than white heat) OK as a new palette colour?
3. **Systems/UX:** how long are the states? The sheet assumes fading takes tens of seconds and the rime melts in about 3 s.
4. **Later, with the GPU:** one Eevee test of the five glow levels on the real Grand Engine model, to check bloom and the #404040 floor in the cold state.
