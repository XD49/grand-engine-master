# Turntable v03 log

**Brief.** The Lead (director go) asked for a mock-up of the 1×1 Turntable with these shots:
- a single unit on the loop
- a row, side by side
- a 90° corner
- a tier strip

Sources: Systems' Turntable rules (office/systems 5ba132ad; gear-sync confirmed in 724b66c2; sizes from v02 §5 in 94925bf5) and GM's look notes.

**Added later.** The director asked, via the Lead and GM, to compare A (meshing) and B (same way) side by side:
- Shots: the row and the corner, same camera, same loop, 3 tongs.
- Speed: fixed 2.5 s per turn.
- Crude tier: 1 tong plus a bolted counterweight in the opposite socket.
- HARD limits: rim r ≤ 0.5 and tong head ≤ 0.25.

Eevee only, flat-shaded.

## Outputs
- **`turntable_v03_sheet.png`** (main sheet):
  - hero close-up with the 1.6 m line
  - build view, 90° corner, wide view
  - tier strip: Crude 1 / 2 / 3 / 6 tongs
  - footprint and sizes
  - lore caption (the Governor)
- **`turntable_v03_AB_sheet.png`**: A meshing | B same way, for the row of 4 and the corner pair (close-up and build view). Each panel shows the clash check numbers.
- **Loops (7.5 s, 3 turns):**
  - `turntable_{close,wide,build}_v03.gif/.mp4`: single unit
  - `turntable_{row,pair}_AB_{build,close}_v03.gif/.mp4`: A and B side by side
- **Scripts:** `turntable_v03.py` (all modes: `[t1|t2|t6] [row|pair] [same] [quick]`) and `compose_v03.py`. `meta_v03*.json` holds the heights, gaps and clash counts.
- The .blend file and the frame folders stay out of git.

## Sizes
| | A meshing | B same way |
|---|---|---|
| Rim r | 0.45 m | 0.35 m |
| Hub | 1.22 m | 1.22 m |
| Tong head | 0.24 m open (0.18 m closed) | same |
| Peak | 1.36 m | 1.36 m |

Base 1×1. The fingers reach 1 tile only at the grab and drop stations.

## A/B clash check
Every frame is checked. A red ring would mark any two neighbouring tongs closer than one head width (0.24 m), or fingers closer than 0.05 m. No frame was marked in any of the four loops.

| Layout | Version | Tong gap | Finger gap |
|---|---|---|---|
| Row of 4 | A | 0.70 m | 0.23 m |
| Row of 4 | B (r 0.35) | 0.61 m | 0.35 m |
| Corner pair | A | 0.93 m | 0.23 m |
| Corner pair | B (r 0.35) | 0.76 m | 0.39 m |

**Side finding for Systems.** In this mock-up's motion, each folded tong trails its socket by about 92°. As it passes the neighbour, its finger is out at a station, so the tongs never sit tooth-to-tooth. Before Systems' v02 sizes arrived, a quick test of B at A's size (r 0.45) also showed no clash: closest tong gap 0.40 m in the pair and 0.94 m in the row. Systems' rule says B collides at that size, so B is drawn at r 0.35 as specified. Systems should check which motion model the game will use.

**Corner in B.** All turns are clockwise, so the right-hand corner Turntable carries 270° (¾ turn, the long way) for its 90° drop. In A it carries 90°.

## Simplifications
- In the row, belt items appear 1.3 m before each Turntable's grab. It is not a full belt simulation.
- In the corner pair, the two in-belts come from the back, so each Turntable has its own feed.

## Not committed (unsent drafts)
- `turntable-v02`: 1.8 s per turn, partial renders, superseded.
- `turntable-v01`: overhanging ring.
- `inserter-options-v04`: E carousel.
