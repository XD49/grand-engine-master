# Engine ruin v05 spec: a broken silhouette, and new ways to see behind the engine

**Grand Mechanist, 2026-12-04.**
- **The director's verdict on ruin v04 + Heart view (board, via OL), REVISE:** *"I think heart view is not working, we need a new solution. Another thing is I think the ruined version. We need to have the pyramid shape chipped away too. The ruin doesn't really communicate in this version yet for me."*
- **What changes:**
  - **§A:** the ruin now damages the pyramid's silhouette itself, not just the cuts.
  - **§B:** the Heart view is **REJECTED**. Art and Systems mock up 2–3 new ideas for the director to pick from.
- **Kept from ruin v04 (Art APPROVED r2, office/art d468084d):**
  - the Choke in the N/E/W cuts;
  - the frozen S engine (the title image);
  - the stubs, with rungs above the break;
  - the bare seat with the Turn;
  - the 4 fallen Governor pieces;
  - stairs A with rubble;
  - one ruin set per face;
  - the full function check (§C).
- **Art's queue:** after Turntable v06 round 2. **Built on:** ruin v04 v02 (`make_art_engine_ruin_v04_openbore_v02.py`), with a new script and new output names (v05); v04 is kept.

## A. The ruin must read in the SILHOUETTE
- **Why v04 failed:** all the damage sat inside the cuts and on the treads. From 110 m and in the build view, the outline was still a perfect pyramid, so it read as "whole engine, a bit dirty".
- **The fix:** break the outline. The test is a **black silhouette at 110 m**: if you can't tell ruin from whole as a flat shape, it isn't done.
- **The lore:** the god's body fell. The towers fell into their own arms (the Choke). The **shock of the Burnout** threw the summit courses off and sheared the corners, where the faces meet and the stone has least support.

### A1. Silhouette damage (all above the 4.4 m landing)
1. **Broken summit line:**
   - the top **4–6 courses are gone over about half the summit edge**, so the skyline under the stubs steps down unevenly instead of running flat;
   - the seat platform keeps its centre (the bare seat and the Turn stay readable in plan);
   - its edges are bitten.
2. **Sheared corners (the arrises), the main read:**
   - **each of the 4 corners loses a big notch**: a stepped bite **4–8 m deep into the corner and 6–12 m tall**;
   - the notches are at different heights on different corners, so the shape is never symmetrical;
   - the 47 × 47 m footprint stays, but the outline from any side gets **ragged shoulders**;
   - the inside of each notch shows broken course ends, not a clean cut.
3. **Slumps on 2 faces:**
   - on two faces (one of them N, the most frost), **a run of courses has slid down**: a shallow scoop in the face, a **debris fan** below it on the body and terraces;
   - the fan stays off the trays, shelf, stair feet and lanes, ending at least **1.5 m** from any play feature (as the Governor pieces);
   - a visible slope of fallen blocks, not gravel (same block size as the Choke).
4. **Collapsed terrace edges, corners only:**
   - **at the 4 corners only**, the terrace edge blocks are broken and tipped;
   - this stays visual on the outside corners, away from the trays, shelf, bar mouths and stair feet;
   - **the terrace v02 profile at every play spot is unchanged** (signed gate).
5. **Keep from v04:**
   - the stubs;
   - the whole but cracked S tower;
   - 2–3 forever-missing blocks per face (these are now in addition to the notches).
- **Value:** the breaks and notch faces are **lighter, fresh-broken stone**, against the sooted, frosted old faces. That contrast makes the damage read from far away.

### A2. Rebuild tie (Rebuild sequence v03)
- **Each face's wake** restores its own Choke, steps, slump and summit edge (one set per face, as v04).
- **The corners and the summit line restore last, at the 4th face with the crown.** All four cranes set the corner blocks back, then the crown. That is "the first time the whole silhouette has stood in a thousand years" (v03 §C), now literal.
- **New set:** `Ruin_corners` (shared), swapped at the crown. GM updates Rebuild v03 after approval.

### A3. Systems question (colliders)
- The body above the working floor band is **not climbable** (v03 spec §5a), so notches and slumps above 4.4 m should need **no collider change**.
- **Systems confirms:**
  1. a notch doesn't let the camera sphere-cast catch or snap on the old body collider;
  2. no raider path or bot uses the corner terraces;
  3. the debris fans can be art only.

## B. Seeing the Master and cursor behind the engine (Heart view REJECTED)
- **The problem:** in the build view (iso 35°/45°), the Master or cursor behind the 22 m engine is hidden.
- **The ask:** **Art + Systems mock up 3 ideas, one quick frame each** (the Master on the N court, camera from S), plus a one-line cost from Systems. The director picks.
- **GM's three candidates.** Systems may swap one for a better idea, as long as there are still 3.
  1. **Turn the view:**
     - the build-view camera swings in **90° steps** to look at the face the Master is on (automatic when the Master is hidden for about 1 s, plus manual Q/E);
     - the engine is never between the camera and the Master, and nothing is cut or faded;
     - mock-up: 2 frames, before (hidden) and after (turned, Master in view).
  2. **High view:**
     - when the Master or cursor is behind the engine, the camera **pitch rises smoothly to about 70°** (near top-down) and back when clear;
     - from above, the 22 m pyramid hides almost nothing behind it;
     - mock-up: the same spot at 35° and at 70°.
  3. **Spyglass:**
     - a **small round inset** in a screen corner shows the Master from the opposite side while they're hidden;
     - the main view never moves;
     - lore: the Master's brass-free steel spyglass (Master language, a plain bolted ring frame);
     - mock-up: the hidden view with the inset showing the Master on the N court.
- **The rule for all three:** stone is never cut or ghosted (that's the rejected Heart view), and nothing glows.
- **Names:** PROPOSED only after the director picks one.

## C. Function check (unchanged from v04 §6, plus new items)
1. The play floor is unchanged: trays, shelf, bar mouths, stairs colliders, the Pulpit and its back wall, the walk lane, the Heart Court and the crank pit.
2. All silhouette damage (notches, slumps, the summit line) stays **above the 4.4 m landing**. The corner terrace breaks are the only exception, and only away from play features.
3. Debris fans and spill end **≥ 1.5 m** from lanes, trays, the shelf, stair feet and bot feed rows.
4. The REV x-ray still sees the relic (all stone, including the new breaks, stays Section-compatible).
5. No glow.
6. The stairs read as stone from every camera.
7. One ruin set per face, plus `Ruin_corners` and `Ruin_common`.
8. **New test:** a black-silhouette pair (whole | ruin) at 110 m from S and E, and in the iso build view. The ruin must read as broken from the shape alone.

## D. For Art: the v05 board
1. **Silhouette pairs, whole | ruin:**
   - 110 m from S and from E, the plaza corner, iso 35°/45°;
   - each also as a **flat black silhouette**.
2. **One corner notch close-up:** broken course ends, fresh-broken stone, frost and soot round it.
3. **One slump face (N):** the scoop and the debris fan, with the lanes overlaid.
4. **Summit edge from the plaza:** the stepped-down skyline under the stubs.
5. **§B:** the 3 see-behind mock-ups (4–5 frames total) with Systems' cost line under each.
6. **The function check (§C).**
