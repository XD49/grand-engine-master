# Level Designer: the phase 1 yard made symmetric, with the port B Gasket (card draft)

Level Designer, 2026-12-02. This answers the director on ld-court-r3 (`Studio - Locked.md`):
> "Yes, port B … The phase 1 buildable layout is not symmetric: fix it." The trays are also being made symmetric (sys-engine-trays: Y2 kept, stairs up from both sides).

**Pictures** (`reports/board/img/`):
1. `Level Designer - phase 1 yard now vs symmetric.png`: the south face as it is now, next to the proposal.
2. `Level Designer - court with port B.png`: the whole court, with port B on every face.

**Script:** `tools/level/ld_sym.py`.

## Why it's not symmetric now
1. **My start area (S2):**
   - The ring-0 pairs sit at uneven places, built around one fuel line:
     - coal 5 across, 17 m out;
     - iron 18 across, 16 m out;
     - iron −13 across, 19 m out;
     - copper −24 across, 21 m out.
   - The stair is on the west only.
   - The spilled pile is off to the east.
   - The mouths are uneven (+5, +10, −11).
   - It was laid out for the first lesson, not for the shape.
2. **The game (`Layout.cs`, `PlaceRings`, L2):**
   - Ring 0 is placed on 4 bearings across ±30°. Each bearing is jittered, each distance is rolled anywhere from 14 to 20 m, and each patch is flipped at random.
   - The type order is iron, coal, iron, copper, so coal is off-centre.
   - **So every world gets a different, lopsided ring 0,** even with a symmetric plan.
   - (`Ruin.cs` has nothing to do with it: it only makes the red outlines of buildings destroyed in raids.)
3. **The power field (`Power.Covers`) is already symmetric:** ±29.5 m across, 22.5 m deep at the start. Nothing to fix there.

## The proposal: mirror-symmetric, the same on every face
The south face is shown. The other faces are the same layout turned 90°, with their ore frozen.

| What | Where (tiles/m from the face centre, m out from the 1.5× edge) |
|---|---|
| Bar plates | −4..−3, −1..+1, +3..+4 (Systems' Y2, already mirrored) |
| Stairs | **both sides**, ±7..8, each with its 2 × 3 apron |
| Trays | fuel −11..−10, ore +10..+11. Mirrored places; Systems is redrawing the real numbers |
| Low centre bay | −5..+5, 4 out (Systems) |
| Spilled pile | **centred**, 2 × 2, about 6 m out, just past the low bay |
| Ring 0, inner pairs | on each tray's line, 16 m out: **coal on the fuel side, iron on the ore side**. Their belts run straight into the tray |
| Ring 0, outer pairs | at ±24 across, 19 m out: **copper (fuel side), iron (ore side)**. Each belt turns in to join its side's tray line. The gap to the inner pair is 8.5 m (≥ 8). The bearing is about 29.5°, inside the ±30° rule and the power field |
| The Gasket | 25 m out. **Port B: one 24 m intake port, centred (−12..+12)**. The exhaust ports are the corner openings, 6 m (3 m each side) |

- **The shape is mirror-symmetric; the ore colours are not.** Ring 0 has to be 2 iron : 1 coal : 1 copper (Systems), which can't be mirrored by colour. So coal and copper share the fuel side, and the two irons the ore side. Each side's ore matches its tray.
- **Port B fits every lane straight**, as long as Systems keeps every tray within tiles ±11. That leaves 0.5 m spare inside the 24 m port. I've asked Systems for that.
- **The lessons still work:**
  - the coal pair sits 16 m out, straight on the fuel tray's line, so the first belt is about 16 tiles (`start_belts` 24 still covers it);
  - the pile is where you wake, in front of the plates.
- **R3 with port B:** each open face has one 24 m port plus the corners. Gap-seek (20 m) finds the port from most of a front, so the port is where you fight. Systems' `gap_cap` 6 applies to the port.

## For the Coder (after the card)
1. **L2 ring 0 becomes a fixed table:**
   - 4 slots per face, as above;
   - no jitter, no random distance, no flip;
   - mirrored by the face's own axis.
   - Ring 1 and beyond stay seeded.
   - Knob `ring0_fixed` 1.
2. **The sealed faces** get the same 4 slots, frozen (locked: frozen ore). This replaces `sealed_pockets_per_side`.
3. **The pile:** centred, about 6 m out.
4. **The Gasket:**
   - foundation pieces from the corner openings (3 m) to the port (±12) on each face;
   - walls snap on at `foundation_wall_cost_mult` 0.5.
5. **The bot** reads the table, not positions.

## Needs the director's decision (one card)
1. **The symmetric phase 1 yard as drawn** (stairs both sides, centred pile, ring 0 mirrored on the tray lines, port B 24 m centred): yes?
2. **Ore colours by side:** coal + copper on the fuel side, iron + iron on the ore side (★ each side matches its tray), or the 2 irons as the inner pair (coal and copper further out, so the first coal belt is about 24 m long and runs across the yard)?

## Depends on
- **Systems' symmetric Y2 redraw:** the tray numbers above are my stand-in until it arrives. If the trays move, the inner pairs move with them, still on the tray lines.
- **Art:** the Gasket grey box changes from 8 m gates to the 24 m port. Its corners stay as they are.
