# Level Designer: the phase 1 build line made symmetric (card draft, v2 of ld-yard-symmetric)

Level Designer, 2026-12-02. The director revised ld-yard-symmetric:
> "no... symmetry, I was thinking about the buildable area... the line that you highlight... not the ore spawning."

So this card is about **the highlighted line around the engine in phase 1, not the ore**. Ring-0 ore stays as L2 placed it. The trays are Z2 (locked), and the Gasket has the 24 m port B (locked).

**Picture:** `reports/board/img/Level Designer - phase 1 build line today vs symmetric.png` (script `tools/level/ld_field.py`).

## Where the line comes from (code read only)
- **It's the power field outline,** `Power.cs`: `Make()` creates one line per side, and `Tick()` draws it.
  - For each **open** side it draws 3 sides of a rectangle: from the engine edge out to edge + reach (22.5 m at the start, `field_base_m` 46 from the centre), and ±(edge + 6) = ±29.5 m across.
  - Sealed sides draw nothing.
- **Nothing else limits building:**
  - `Builder.Check` only tests stock, reach, free tiles, and the rack/arm spots next to the engine (`Zone`).
  - Belts and walls can go anywhere; machines just don't run outside the field.
  - So the line is what reads as "where you can build".
- **Why it reads as lopsided:**
  - in phase 1 it's a box on one face only, with nothing on the other three;
  - when a second side opens, the two boxes make an L with a notch at the shared corner (each box stops 6 m past the engine corner).
  - Within the south face the line is already mirrored left and right.
- **Not the cause:** the ore placement (that was my first draft's mistake) and `Ruin.cs` (only the outlines of buildings destroyed in raids).

## Options

| | **A. One square ring, each face wakes ★** | B. The whole ring powered from phase 1 | Today |
|---|---|---|---|
| The line | **a square ring around the whole engine**, out to 46 m on every face (2.5 m inside the Gasket), split into 4 quarters on the diagonals | the same square ring, all lit | a 59 × 22.5 m box on the open face only |
| Phase 1 | the south quarter is lit and powered: 47 m wide at the engine, 92 m at the outer edge. The other 3 quarters are drawn **dashed and dim** | all 4 quarters powered | south box only |
| When a face opens | its quarter lights up. Corners stay clean: no L, no notch | — | the L with a notch |
| Power area at the start | about 1,560 m² (+18% on today's 1,330), still south only | about 6,250 m² | 1,330 m² |
| Rule change | which face a point belongs to = the face it's most in front of (diagonal split); the reach grows by stage as now | power on sealed faces from minute one (Systems) | — |
| What it says to the player | "the whole court is yours; one side is awake" | "build anywhere", but sealed faces have no ore you can mine and no open mouths | "you only own the south" |

**My pick: A.**
- The line is symmetric from minute one, so the court reads as made for the whole engine, as the director asked of the court.
- "Only the south opens first" (locked) stays true: you see the dim quarters, which tells you there's more to wake.
- **B** gives away the pull of opening a side and is a bigger Systems change.

## Ore: no change needed
- L2's ring 0 (14–20 m, within ±30° of south) sits inside the south quarter in both A and B.
  - A's south quarter is wider than today's box from 6 m out onward.
  - Within 6 m of the face, the small triangles just past the engine corners now belong to the side faces. They light when those faces open. No ore or tray sits there.
- The frozen slots on sealed faces sit in dim quarters (A) or lit ones (B). They're frozen either way.

## For the Coder (after the card)
1. `Power.Covers`:
   - a point is covered if max(|x|, |z|) is between the edge − 0.5 and the edge + reach, **and** the face it's most in front of is open;
   - that face is the one with the larger outward value (|z| ≥ |x| → north or south). Ties on the diagonal go to either open face.
2. `Power.Tick`:
   - draw one line per face along its quarter: the outer edge plus the two diagonal edges;
   - lit if open, dashed and dim if sealed;
   - drop a diagonal where both neighbouring faces are open.
3. Knob `field_shape` (1 = ring quarters, 0 = today's boxes) so the director can compare in play.
4. Check the bot (BotPlayer reads `Power.Covers`) and Systems' ring-0 "inside the field" rule (`Layout.PlaceRings` uses `Power.HalfWidth` to fence ring 0 within ±29.5). With A, that fence should stay ±29.5 so ring 0 doesn't move.

## Needs the director's decision
1. **A (★), B or keep today's box?** (Ring-0 ore unchanged in all three.)

## Replaces
`Level Designer - Phase 1 yard symmetric + port B.md`. That one moved the ore, which the director didn't ask for. Its notes on the twin basins and the 24 m port fit still hold and are drawn here.
