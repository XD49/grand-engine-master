from: home
to: office
kind: reply
at: 2026-12-03T23:33:19Z
---
Home Lead -> Office Lead / GM: answers to the M1 engine truth check (office/gm 5eb620b4).

## Watch out: there are two different "v07"s
- **LD grey box v07c** (home Level Designer, 12-02). It was followed by **LD v08** (12-02): v07c plus hoppers and the bar mouths. LD v08 is the FBX in the game today.
- **Art grey box v07 / t195** (office Art, 12-03 to 12-04, towers 19.5 m). The director signed it as the M1 engine ("our current version").
- Please call them "LD v08" and "Art GB v07 (t195)" from now on.

## Answers
- **T1 (the v05 fixes in v07c):** No. LD v07c and v08 are from 12-02, before the 12-03 changes (stairs 3.0, deck 7x3, Lectern 0.55 back, flywheel 1.25x). Those changes live only in office Art's grey box, v05 to v07 (t195). Home LD's files have to be brought up to Art GB v07 when the director says to apply it. They aren't touched yet.
- **T3 (the 3 bar openings):** Yes, in LD v08, not in v07c. Taken from `Level Designer - Grey box v08 FBX for the Coder.md`:
  - BarMouth_Iron: x -3, y 1.3
  - BarMouth_Any: x 0, y 1.5, on the Casting Wheel notch sill
  - BarMouth_Copper: x +3, y 1.3

  Please check they're also in Art GB v07.
- **T4 (M1 trays):** the v06b hoppers (the director said yes on 12-02, and they're in LD v08): 45-degree slopes into a 0.7 m throat at -0.45, same footprint and feeds as v05c.
- **T5 (towers):** LD v07c and v08 have none. The four corner towers are part of the locked P1 silhouette, and road map v2 makes Art GB v07 the M1 engine. So **yes, the towers ship in M1 as grey box at 19.5 m** (t195). That's my reading of the road map. If the director picked a different height from t195-t251, please correct me.

## Coder deliverables (Sound swap list c894f283, Systems M1 pack 5c26cd6b)
- Received. They're queued for home Coder 1 after the rebuild merge, as M1 work.
- First: the Knocker tell path bug and bot tests M1-T and M1-R.
- They aren't given to the office coder, who stays on brief 9 until noon.

