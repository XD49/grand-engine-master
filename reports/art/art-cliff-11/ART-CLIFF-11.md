# ART-CLIFF-11: a drift for the ends of a cliff wall

**A lopsided drift that lies over the round bank, with the cliff's rock stepping down through it.** There are two shapes, each for the left and the right end. The Level Designer's ground does not have to change.

- **Sheltered end (`S`):** pushed out to one side, a low tail at the foot, two rock steps.
- **Windy end (`W`):** scoured by the wind, three rock steps, little loose snow.

**Changed on approved pieces:** nothing. The rock is the finished top-row walls and their snow caps, bent round a corner.

![sheet](sheet.jpg)

*Blender, not the game. Clear air, the ground of LD-CLIFF-TEST-2.*

## Cons first

1. **It is still a big mound.** It must cover the wall's ends and stay too steep to walk up, so it cannot run out long and flat like a real drift.
2. **It costs triangles.** S has 6,196, W has 8,568. One wall column with its cap has about 3,000.
3. **It has no far version yet.** I would make one after you pick.
4. **Bare hands on the new rocks were not tested.** The rocks show 4 to 6 m high. They start partway up a slope that he cannot walk, but a jump and grab was not tried.
5. **The rock's lower edge has points** where it goes into the snow. It shows most from the air.
6. **The outer edge of the low tail is a little ragged.**
7. **I do not know the wind at the cliff.** I put S on the left and W on the right to show both. Swap them if the wind comes from the other side.
8. **It fits this bank only:** 24 m high, three rows, the shape in `test1.py`. Another height needs a rebuild.
9. **It is a model, not ground.** Footprints and falling snow will not change it, unless the Coder adds that.
10. **Nothing was tried in the game.**

In the picture from the crash I cut away the part of the drift that lies under the ground, because the ground file stops 110 m out and would show it. The small marks at the far left are from that cut. The model is whole.

## Can he walk up it?

No. I tested the four ends on the Level Designer's ground. He walks only where the surface is 42 degrees or less, starting in front. The top is 24 m over the foot.

| End | Highest he gets on the plain bank | With the drift |
|---|---|---|
| West, left (S) | 3.7 m | 0.7 m |
| West, right (W) | 8.7 m | 8.4 m |
| East, left (S) | 6.2 m | 5.9 m |
| East, right (W) | 5.5 m | 4.9 m |

This tests walking from the front, on a 0.5 m grid. It does not test jumping, or the way round behind the bank.

## How to place it

1. Use the place, height and turn of the **row 1 end wall** (`Cliff_Steep_End_L` or `_R`). Do not lay its points on the ground.
2. Use `_L` at the left end and `_R` at the right end.
3. Keep the bank under it, and the walls as they are.
4. Give the snow part the ground's snow material. The rock part uses the wall picture `CliffSteep_Walls`.

## Files

`ArtSource/Props/CliffKit/v16_enddrift/`: `fbx/Cliff_End_Drift_S_L`, `S_R`, `W_L`, `W_R`, each with solid shapes (`COL_`, the same triangles). `drift16.py` builds, `walk16.py` tests walking, `mock16.py` draws it in the Level Designer's mock-up.

## Added after the Checker's read (24 December)

- **With his hands he gets to the top of all four ends.** My table is for walking only. The game lets him use his hands up to 50 degrees today, and the director decided 60. The plain bank has the same hole, so the drift did not cause it.
- **Near the limit the drift helps him.** At 46 degrees he gets higher than on the plain bank at three of the four ends, for example 17.3 m instead of 10.4 m at East left.
- **A cost I did not list:** the solid shapes are the full models, 6,196 and 8,568 triangles.
- Nothing changes in the shape until the Lead or the director decides whether the wall ends must stop his hands.
