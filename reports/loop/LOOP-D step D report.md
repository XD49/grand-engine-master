# LOOP-D: the inventory (first loop, step D)

Branch survival/loop-c. The hook commit 21c0b33b (FireScene/WoodFireHold.cs, two lines, Lead OK 12-17), then this step.

## What it is
- **Inventory/** (pure data, no engine): 30 places, 10 on the bar plus 20 in the pack. It is weightless and holds one kind per place, with a live stack size per kind (twig 20, stick 10, kindling 20, anything else 5). It fills the bar first. A swap of two places of the same kind tops one up. 6 EditMode tests.
- **Loop/LoopInventory** sits on the fire rig object and does the play side.
- **One-hand rule (live, LoopSettings, Lead 12-17):** cold wood no longer than 1.0 m and no heavier than 1.5 kg. Twigs, sticks and the thin half of a burnt tree go into the inventory. The 9 cm burnt butt pieces (about 2.2 kg) and logs stay in the arms.
  - Readable without text: the pieces that won't go in are the thick ones (8-9 cm against 2-6 cm).
  - F on one is never a dead press: it falls straight through to the fire rig's arms take.
- **Death** drops the inventory where he fell (the position just before dying). **R** (a new run) empties it.
- **ITEMS-1 ground things** (kindling, flake, cobble...) go in the same way when an ItemsRig is in the scene (Items/ItemsRig.InReach added for hold F). There is no ItemsRig in the LoopC scene yet, so this path is not gate-tested.

## Every key Loop now reads
The fire rig's own key reader is off (InputOn = false), so F belongs to Loop. Nothing is lost:

| key | what |
|---|---|
| F tap | the aimed one-hand thing into the inventory; anything else is the fire rig's own F (arms take, drag, set down) |
| F hold (0.35 s) | every one-hand thing of the aimed kind within 2.5 m |
| 1-0 | one from that bar place in the hand; the next comes up after a throw or set-down; the same key again empties the hands |
| B | the pack (5x4 grey grid, cursor free; click two places to swap) |
| Q tap / hold | the fire rig's QTap / QAll (its own hold time) |
| G | ThrowTop |
| Tab | SwapHands |
| C | Strike, only with matches |
| I | the fire rig's debug readout |
| F3 | weather rows |
| H | full help (and the dig HUD with it, as before) |

The LoopRig help line adds "hold F all    1-0 bar    B pack", plus one full-help line.

## The gate (all PASSED, 0 errors)
- tap F: the stick under the crosshair goes into the inventory;
- hold F: 7 sticks taken in reach, the twig among them left lying;
- an 8.5 cm, 2.2 kg piece under the crosshair: F puts it in the arms, not the pack;
- bar key 1: one stick in the hand (8 -> 7);
- after a throw (G) the next stick comes up (7 -> 6);
- the same key again: hands empty, the stick back (7);
- B grid: bar place 1 swapped with pack place 8;
- death 20 m out: the 3 carried sticks lie where he fell; inventory 0;
- R: inventory 8 -> 0;
- all of step C still passes (help, scatter, camera, feed, R, wake).

## Stills
- 07_bar_stick_in_hand: the bar, place 1 selected (stick 7), one stick in the hand.
- 08_pack_grid: B open; the sticks moved to pack place 8.

In play the inventory is a screen overlay: it always draws over the world. A camera-space canvas sorts under his transparent frost shell. A batch camera still cannot see an overlay, so for 07 and 08 the gate draws the same UI with a camera and lays it over the world image. The slots look a little lighter in the stills than in play.

## Known / left
- The thin end of a 9 cm to 4 cm burnt tree: the pieces in the middle are judged by kg, so where the line falls depends on the piece.
- The bar shows text only ("stick 7"); no icons (no new art).
