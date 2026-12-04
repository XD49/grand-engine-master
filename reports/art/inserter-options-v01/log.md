# Inserter options mock-up v01 (GM brief, 2026-12-04)

Four ways to move items in one loop. The style is the same as logistics v03.
The loop: ore on a flat walkable riveted slat belt (flush top, ankle-high rails, rollers at the ends) → inserter → 2×2 machine → inserter → out belt.

| Option | What it is | How it moves |
|---|---|---|
| A Jib | short swing crane with a hook block and tongs | drops, lifts, swings 180°, lowers, releases, swings back |
| B Ram | squat riveted housing with a hooped cylinder and a telescoping two-stage rod | punches the item straight across into an eject port on the machine, then pulls back. It fires on the beat. The belt rail is open where the ram pushes across. |
| C Wheel | upright wheel with SIX buckets on an A-frame, straddling the belt | turns steadily. A bucket scoops at the bottom, rises, and tips past the top into a chute to the hopper. Out: bars slide from an eject port to the wheel's bottom and are tipped onto the out belt. |
| D Nodder | see-saw beam on a lattice post, tongs on one end, counterweight on the other | dips, grips, rocks up and over in the vertical plane, drops |

Common to all four:
- reach 1; 0.9 s per item; belt speed 1 m/s, so items are 0.9 m apart
- loop = 6 items = 5.4 s, seamless
- everything under 1.6 m. The Nodder pivot is low (0.55 m) so its over-the-top swing peaks at about 1.55 m.
- forged grey bolted steel
- the stripe only at danger and hand points: hook blocks, boom tips, ram head, tongs, counterweight, port clearance bars, bucket lips, press head, handle
- container rims are bare steel (GM's round 2 production note)
- frost and ash beyond the yard; ore heaped; pale bars out
- grey-box Master labelled as a PLACEHOLDER

Files:
- `inserter_v01_{A,B,C,D}.gif`: 720 px, 15 fps, labelled.
- `.mp4` at 960 px.
- `inserter_options_v01_sheet.png`: third person at 0 s and 2.7 s, plus the build view, for each option.

Scripts:
- `inserter_options_v01.py -- <A|B|C|D> [quick]`: Blender 5.1, Eevee only, about 20 s per option. Never overwrites.
- `compose_v01.py`.

The .blend files and frame folders stay out of git.

Known simplifications in this mock-up:
- The third-person frame shows the in-side inserter. The out-side inserter is behind the machine, so use the build view to see both.
- The sway is not modelled (it is cosmetic only).
- The Ram's out housing sits beside the machine with an arm to the head.
