# Logistics mock-up v03 (GM review round 1 fixes on v02)

These things stay the same as v02:
- the three options (A buckets, B carts, C chutes + crane)
- the loop (ore → Jib 1 → 2×2 machine → Jib 2 → out), the Jib and its motion
- the seamless 5 s loop and the third-person camera

GM's six fixes, from the look brief v03 rules:

1. **No brass, no rust.** The Master's steel is forged grey: mid greys, never near-black and never rust-orange. His only colour is the yellow/black hazard stripe #F2B226. It is used on container rims, the machine deck edge, the press head, the jib base ring, boom tips, hooks, cranks and handles, the crane counterweight and the tunnel clearance bars.
2. **Bolted, not smooth.** Plates have:
   - angle iron on the corners
   - rivet rows top and bottom on every side
   - seam straps with rivets on wide faces
   - bolted patch plates
   Lattice joints are bolted. You can count the bolts.
3. **No wood.** These are now steel lattice or angle iron:
   - the ropeway towers (A)
   - the bin frame, chute props and cradle leg (C)
   - the sleepers and tunnel portal frames (B)
   - the crane mast and boom (C)
   - the Master's staff
   The crane load is a bundle of steel plates.
4. **The world is cold.** The ground is a warm worked yard inside a frost line. It runs from earth to ash grey to frost by distance from the works, broken up with noise. Outside the yard there are frost and ash drifts, and frost skirts on the rock spires. The light is still warm dusk.
5. **Ore reads.** Ore is heaped as a mound well above the bucket, cart and bin rims. It is pale ochre, lighter than the steel. The out-carriers carry a stack of pale bars, and the C wagon is heaped with bars.
6. **The Master is a placeholder.** Every GIF frame and the sheet say so.

I also fixed a v02 bug: it placed the feed bin (A) and the pick tray, cradle and wagon (C) at the world origin. They now stand in their places.

Files:
- `logistics_mockup_v03_{A,B,C}.gif`: 720 px, 15 fps, 5 s loop, labelled.
- `.mp4` at 960 px.
- `logistics_mockup_v03_sheet.png`: third person at 0 s and 2.5 s, plus the build-mode iso.

Scripts:
- `logistics_mockup_v03.py -- <A|B|C> [quick]`: Blender 5.1, Eevee, 960×540 third person and 960×600 iso; never overwrites.
- `compose_v03.py`: labels, GIF, mp4 and sheet.

The .blend files and frame folders stay out of git.

Not done yet: paint wear at the handles (stripe colours only). This is a flat-shaded mock-up with no texture wear.

## GM review, round 2 (2026-12-04): APPROVED for the board
- GM: all six fixes landed. Skip the paint wear for now; this is a flat mock-up.
- Production note, not a fix now: keep the hazard stripe to danger and hand points (hooks, cranks, boom tips, the press head, clearance bars). Leave container rims mostly bare steel so the stripe keeps its meaning.
- The option pick (A, B or C) is the director's.
