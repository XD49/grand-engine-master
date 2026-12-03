# Engine v03b spec: the Open Bore (a variant of the Tall God that reads as an ENGINE in one look)

**Grand Mechanist, 2026-12-04.** The director on Tall God v02: *"looks very grand"*, but it's hard to tell at a glance that it's an engine. *"carve around the piston to show me of the mechanic hiding inside"* and *"can you check if the crown still able to rotate and not hit the exhaust pipes?"*
- **This is a VARIANT** for the director to compare. Tall God v02 (shape) and states v02 stay as they are (office/art 8bd85f58, a83701cd), as do all milestones.
- GM has full creative control. The play floor and the function check are unchanged.
- **Base:** `GM - Engine v03 vision spec.md` with amendment 1 (the profile, 22 m crown seat, towers at 4.5 m from the centre). Only the changes are below.

## 0. The idea in one line
**Cut the god open along its four arms, so you see four straight-four engines standing in a plus, pumping in firing order.**
- This is the relic as the home team built it (4 straight-4 engines in a plus, pistons vertical, one row each). v03b just lets the world see it **without the x-ray**.
- **From the build camera,** the four open cuts make a plus of moving pistons and nodding rockers. **From 110 m,** each face has a dark cut up its centre line, with the flywheel turning at its foot and smoke leaving the tower at its head.
- **Engine reads in one look,** in this order of strength:
  1. motion (pistons, rockers, the flywheel, the Governor);
  2. repetition (four in a row, four rows);
  3. fire in the heads;
  4. exhaust puffs in the beat.

## 1. The Bore Cut (name PROPOSED), one per face
- **Where:** an open slot up the face's centre line, **x ±3.0 (6 m wide)**, from the back of the Heart Court (o −11) to **o −20.5**, open to the sky.
- **Its walls:** vertical cut stone with tick-ring lines on the jambs, the same carving language as the court. The outer courses wrap into the cut, so the step lines turn the corner.
- **Its floor: the cylinder deck at 8.0 m.** Above it you see the top ~5 m of each cylinder jacket, the heads (13.05 m) and the valve gear. The crank stays below the deck.
- **What shows, from front to back:**
  1. **Cylinders 1–4** (o −10/−13/−16/−19, the x-ray positions, unchanged). Cylinder 1 already stands in the court; 2–4 now stand open in the cut.
  2. **A piston sight slot** in each cylinder jacket: a tall slot with dark bronze bars facing out along the cut. Through it you see the **piston crown** rising and falling. At each cylinder's firing moment the slot flashes dull orange (heat light, from the side, not from below).
  3. **Open valve gear on each head:** two cast rocker arms that **nod** in firing order 1-3-4-2, with push rods running down the jacket. This is the clearest engine sign at iso distance.
  4. **Crank grates:** a dark bronze grate in the deck over each crank throw (the Inspection Port language), through which the connecting rods swing below. **Motion only, no glow** (the "no glow from below" rule).
  5. **The exhaust manifold:** four cast pipes, one per head, curving up the cut's back wall into the **tower base**.
- **The tower bridges the cut:** each tower now stands on a **cast arch over the end of its cut**, directly over head 4. Its exhaust goes straight up: **one puff per firing, 1-3-4-2** (VFX).
- **What it replaces:**
  - hatches **H2–H4 are removed**: the heads are open now, so there's nothing to hatch;
  - the head rungs move onto the cut's side wall;
  - the rocker columns and the hidden manifold from the v03 spec become these visible parts.

## 2. The crank pit in the Heart Court
- Between the flywheel and cylinder 1 (o −8.0..−10.5, x ±2.5), the court floor drops to **2.0 m**, so the **crank throw and cylinder 1's connecting rod** swing in the open beside the turning flywheel.
- This is the front-view engine read at 110 m and from the plaza: wheel, crank, rod, piston in one line.
- **Bounds:**
  - it stays behind the Pulpit's back wall, which is unchanged;
  - it's not walkable, with no collider path into it;
  - nothing glows in it.

## 3. The summit becomes the plus
- The four cuts end 3 m from the centre, so the summit becomes a **6 × 6 m centre seat for the Governor** plus four corner blocks between the cuts. Seen from above, the summit **is** the plus of engines meeting at the crown.
- **The towers:** same positions (4.5 m from the centre, Ø 3, top 31 m), each on its arch over its cut. The crane well and folded crane are kept; the shutter faces outward.

## 4. Crown clearance (the director's question): the rule
- **A risk I can see in the numbers:**
  - The towers' inner faces are **3.0 m from the centre**. A flyball governor's balls **swing outward as the revs rise**.
  - If the balls ride below the tower tops and swing past 3.0 m, they hit the towers each time they pass a tower's axis.
  - Any fixed rod or pipe from the Governor to a tower would also block the turn.
- **The rule, for any v03 variant:**
  1. **The ball plane sits above the tower tops:** the lowest point of any turning part is at **≥ 32.2 m**. That's 0.6 m over the folded crane heads (31.6 m), which are themselves 0.6 m over the tower tops (31 m). At that height the balls may swing out to **4.5 m** at full revs and still clear everything.
  2. **Below 32.2 m, nothing turning reaches past 2.5 m** from the centre (the spindle and its base only).
  3. **No fixed link** from the Governor to the towers at any height the balls sweep. The exhaust goes **up the towers**, never across to the crown.
- **The look gain:** the Governor now **crowns** the towers instead of standing between them. Its top is about 36 m.
- **Art's sweep result decides the numbers:** a full turn at the lowest revs and at full revs, with the closest gap reported. If the sweep shows a clash on v02, this rule is the fix for both v02 and v03b.

## 5. Must NOT break (function check, plus new lines)
All of v03 §4 still applies, plus:
1. **The play floor is unchanged:**
   - the Heart Court front, the Pulpit and its back wall, the stairs, trays and shelf are as before;
   - the crank pit sits behind the Pulpit's back wall;
   - the cut starts behind the court.
2. **Colliders:**
   - the cut's walls are vertical;
   - nothing in the cut or the crank pit can be reached on foot;
   - outside, the stepped boxes are as before.
3. **The REV x-ray still works.** It now shows the parts below the deck (the crank and lower jackets).
4. **No glow from below:**
   - the crank grates show motion only;
   - the piston slots glow from the side, at firing only;
   - the heads glow from above.
5. **The pyramid read at 110 m:** a 6 m cut in a 47 m face must still read as a stepped pyramid with a central groove, never as four separate blocks. **Art judges this against v02 side by side.** If the cut reads too strongly, the fallback is **x ±2.25**.
6. **Falls and dot row:** unchanged (u 5.6+ and ±6.6/±10). They stay clear of the cut edge at 3.0.

## 6. For Systems (gameplay costs to flag)
| # | Change | Possible cost |
|---|---|---|
| 1 | **The relic is visible in normal view** (the cylinders, pistons, rockers and rods of all 4 faces), not only in the x-ray | It needs the relic's animation running in world view: 16 pistons, 32 rockers, 4 cranks, plus a firing glow tied to the engine beat. Performance and a Coder hook to the beat |
| 2 | **Cuts and the crank pit** remove mass | They can only help the iso view and camera checks. Check the Pulpit 3rd-person arc against the crank pit edge |
| 3 | **Exhaust puffs and piston glow in firing order** | VFX tied to the same beat as the dot row (display only) |
| 4 | **Raiders** | No change: they stay on the ground |
| 5 | **The Governor's ball plane above the towers** | Display only. The F x-ray cut box (`FCamCut`) top is raised to ~36 m |

## 7. For Art: the v03b board (on the v02 shape, S1)
1. Blockout pairs, **Tall God v02 left, v03b right**, at the same cameras:
   - 110 m from S and E;
   - the plaza corner;
   - the iso build view at 35°/45°.
2. **One "engine running" strip** for one face: 4 frames through one 1-3-4-2 cycle, showing the pistons, nodding rockers, head glow and tower puffs.
3. A section along one cut: the deck at 8 m, the cylinders, crank grates, crank pit, manifold, and the tower on its arch.
4. A summit plan: the plus of cuts, the Governor seat, the towers on their arches.
5. **The crown sweep:** a top and side view of a full turn at low and full revs, with the closest gap marked.
6. The function check: v03 §4 plus §5 here.
- **Ruin v04 stays on hold.**

## 8. Names (PROPOSED)
| Name | Lore | Game job | Look |
|---|---|---|---|
| **Bore Cut** | The Ancients left the god's arms open to the sky so the city could watch the god work; only the stone of its body was closed | Shows the engine running (display only) | A 6 m slot, vertical carved walls, open to the sky |
| **Cylinder deck** | Where the head-tenders walked between the heads, listening | The floor of the cut (not walkable for the player) | Cut stone with bronze crank grates |
| **Sight slot** | A tender read the stroke through the barred slot | Shows the piston moving and the firing flash | A tall barred slot in each jacket |
| **Crank pit** | The heart's pit, where the first arm meets the wheel | Shows crank and rod motion | A sunken floor between the flywheel and cylinder 1 |
