# UI Designer: Rev gauge placement v01 (6 Dec)
**Director:** "The rev gauge doesn't need to go on the centre point. I don't know where to put it. So we need design for this. Design options!" and "The rev gauge should not block the engine. Now it's blocking the flywheel."

**Base:** the clean plate from Coder 1, `reports/playtest/2026-12-06_02-52_rev_view_clean.png` (2048x960, no HUD). It is the real REV view; the camera is not moved or redrawn. Script: `tools/ui-mockups/rev_place_v01.py`.

**Only the Lead's 4 keeps are drawn, with no words:**
1. **Rev gauge:** needle, green shift window with a perfect core, red over-rev (danger), 10 shift lights, and the gear number inside it.
2. **Heat:** quiet (dim red zone) while safe; the red zone lights only near it. A flame mark replaces the word.
3. **Bars if shipped now:** one number and an ingot icon.
4. **Fuel left:** one thin sight-glass tube with a coal lump; no number.

**State drawn:** rev 0.83 (in the window), gear 3, 8 lights on, heat 0.71 (quiet), 3 bars, fuel 55%.

## 0. Free areas and keep-out (`UI - Rev gauge placement v01 - 0 zones.png`)
**Keep out (hatched):**
- the engine block, pistons and crank (x 250-1110);
- the flywheel (about x 1110-1320, y 485 down);
- the Master (about x 1500-1600, y 636-778).

**Free (gold):**
- the top band (y 0-70);
- the left sky (x 0-410, y 0-318);
- the right sky (x 1330-2048, y 0-470);
- beside the Master (x 1610+, y 470-690);
- the floor at the right (y 800+).

**Scenery, not engine:** the buildings at the left and the rail at the right. A gauge may overlap them a little.

Today's gauge (x 1209-1506) and text band (y 598-646) are drawn as ghost outlines, so the flywheel clash is visible.

## Options (one full frame each, same size; all five on `- sheet.png`)
| | Frame | Why | Heat |
|---|---|---|---|
| **A** | `- A beside the master, right sky.png` | The round Lab gauge sits in the big empty right sky, just above and right of the Master. It is near the player, and the engine's diagonal leads the eye to it. Nothing on the engine. | **Own small half-dial** to its left: the same reading as the lever box heat needle |
| B | `- B low arc along the bottom edge.png` | A half tach rising from the floor at the bottom right, like a dashboard edge. It is low and calm, and the sky stays empty. | Combined: an inner arc |
| C | `- C top band above the engine.png` | A straight strip tach across the top edge, over the engine (a rally strip); the whole engine stays clear. | Own small dial in the left sky |
| D | `- D top-right corner cluster.png` | The round gauge tucked in the top-right corner, with bars and fuel under it. It is the tidiest and stays out of the way. | **Combined: an outer ring** round the rev dial |
| E | `- E wrapped round the master.png` | An open arc curving round the Master from above his head down to the floor. The needle is a bead on the arc, so it never crosses him. It is the most "fitted to this camera". | Combined: an inner arc |

**My pick: A.** It is the only option that keeps every lock word as written: big, Lab-style and near the player. It is still iconic: the biggest and brightest thing on screen, on empty sky. The heat dial reads exactly like the lever box needle (one heat picture to learn), and it costs the least, since the Coder only moves and scales today's gauge.

**Runner-up: D**, if the director wants one object (heat as an outer ring). It sits further from the Master and needs the ring tuned in the Lab.

B and E look the most new, but they change the Lab gauge's shape, so they need a Lab/Gym round. C is the weakest for "iconic": the strip is thin and far from the player.

## Checked against locks (`reports/Studio - Locked.md`)
**Kept in all five:**
- **gm-rev-camera-v1 R1 / v2 and f-cam-any-view:** the camera is not moved; the real clean plate is the base.
- **rev-gauge-hud:** the gauge is on screen only, with no picture-in-picture. The needle, green shift window and shift lights are kept, and the lever box needle stays heat.
- **Red is for danger only:** over-rev and the heat red zone. Heat's red stays dim until near.
- **Accent #F2B226:** kept, with a warm needle as in the Lab.
- No casino words, and no words at all on the gauges.

**Flagged:**
1. **B, C and E** change the Lab gauge's round 270 deg shape (a half arc, a strip, an open arc). That bends "Lab-style" in rev-gauge-hud.
2. **C and D** sit away from the Master. That bends "near the player". A keeps it best, E too.
3. **All five** move the gauge from today's spot (x 1209-1506, on the flywheel) and change its size. The look is painted D1, which still waits on the v04 look card.
4. **Today's text band** (BASE / SHIP NOW, y 600-645) is gone in every option, as are the Lead's cuts (RATIO, PERFECT STREAK counter, key-help lines, trays plate, LIT ring, sub-lines, hotbar while revving).
