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
4. ~~Collapsed terrace edges, corners only~~ **DROPPED (Systems bounds, 23d6092a):** nothing goes below the 4.4 m landing, and every locked landing keeps its edge and height. Chips take only the courses *between* landings.
5. **Keep from v04:**
   - the stubs;
   - the whole but cracked S tower;
   - 2–3 forever-missing blocks per face (these are now in addition to the notches).
- **Value:** the breaks and notch faces are **lighter, fresh-broken stone**, against the sooted, frosted old faces. That contrast makes the damage read from far away.

### A2. Rebuild tie (Rebuild sequence v03)
- **Each face's wake** restores its own Choke, steps, slump and summit edge (one set per face, as v04).
- **The corners and the summit line restore last, at the 4th face with the crown.** All four cranes set the corner blocks back, then the crown. That is "the first time the whole silhouette has stood in a thousand years" (v03 §C), now literal.
- **New set:** `Ruin_corners` (shared), swapped at the crown. GM updates Rebuild v03 after approval.

### A3. Systems bounds (answered 12-04, office/systems 23d6092a), binding
1. **Nothing goes below the 4.4 m landing or in front of o −6.2** (where the body starts). The play floor stays exactly as it is.
2. **Every locked landing keeps its edge and its height.** Chips take only the courses between landings.
3. **No spill on any walk surface:**
   - not on the 4.4 m landing, the stairs, the Pulpit or the court;
   - not within **1.5 m** of the walk lane or the stair feet.
   - Spill stays on the body's courses above 4.4 m or in the cuts.
4. **Visual only, no collider changes.**
   - Chipped and fallen blocks have no collider, or go on the **Debris layer**, so the 3rd-person camera never snaps in on them.
5. **The Choke** stays behind o −11 and above 4.4 m (as v04).
6. **COL_Engine stays the smooth old body (Systems 12-04, binding).**
   - Art must NOT recut the collider to follow notches or slumps; hard notch edges would make the 3rd-person camera pull in and jump.
   - In a notch, the camera stops in open air at the old face, which is fine.
7. **No false paths:** no break may LOOK walkable (no ramp of steps ≤ 0.35 m), because the collider won't let anyone in.
8. **Debris fans:** art only, with no `COL_` prefix.
- **Side note:** the lower summit also helps the build view, by 1.43 m less hidden ground per metre off the top.
- **The per-face restore** uses the existing `woken[4]` flag (no new flag).

## B. Seeing the Master and cursor behind the engine (Heart view REJECTED)
- **The problem:** in the build view (orthographic iso at 35°), the 22 m body hides about **31 m of ground** behind it (1.43 × height).
- **AMENDMENT 12-04: one agreed list with Systems** (`Systems - Build view options v01.md`, office/systems 23d6092a). This replaces GM's first draft (Turn the view / High view / Spyglass).
  - **High view** is dropped: Lid off does the same job without moving the camera.
  - **Spyglass inset** is dropped: Systems advises against it, because a second camera costs performance all the time and it reads as UI, not world. GM agrees.
- **The rule for all three:** no hole through the body (that's the rejected Heart view), and **nothing glows**.
- **Names:** all PROPOSED, to be signed with the director's pick.

- **AMENDMENT 2 (12-04, Systems' cost reply to the first draft):** Systems costed **High view LOW** and ranked it **strongest for function**. The body batter is ~57°, so above ~60° pitch the camera looks down the far face, and only the towers still hide a strip (0.36 × height at 70°). **High view is put back as a card option (B3b).** It's still 3 card choices, because Look round + Chalk line are one package. **Systems confirms (f843b38c + 12-04 reply):** they back either A or High view; Plan cut with cast parts cut at 4.4 m is fine for function.

### B1. Turn to see (Systems LOW). Name: none needed; the prompt reads **"Look round"**
- **Function:**
  - after **0.4 s** hidden, an **edge arrow** shows which way to turn;
  - a tap turns the camera **90° to the nearest clear side** (the existing turn);
  - auto-turn is a setting, **off** by default.
- **Look:**
  - the arrow is a small **forged-steel plate**, bolted, in Master language;
  - plain grey with a dark outline, on the screen edge nearest the hidden Master;
  - it settles in place without bouncing, and no glow.
- **No "Turn" on screen:** "the Turn" is the signed emblem name (the carving on the seat), so the prompt is "Look round".
- **Never "spin"** in player text.

### B2. Chalk line (Systems LOW–MED)
- **Function:** the Master, the cursor, the build ghost and a **3-tile grid patch** round the cursor draw **over the stone as an outline** while hidden. The stone stays whole and the pyramid never opens.
- **Lore:** masons snap a **chalk line** to mark where stone is to go, even through a wall they can't see past. The Master marks their own place and work the same way; it is the builder's mark, not the god's.
- **Look:**
  - a flat **chalk off-white line, 2 px**, with **no fill, no glow and no pulse**;
  - the Master is a solid outline; the cursor and build ghost are a **dashed** outline (as a snapped chalk line), in the ghost's own valid/invalid tint;
  - the grid patch is **chalk dots at the tile corners**, not full lines, so it never reads as a hologram over the stone.
- **Limit (Systems):** it shows *where*, not what is there; your own belts behind the engine stay hidden. B1 covers that.

### B3. Plan cut (Systems MED, the fallback). Systems' working name: "Lid off"
- **Function:**
  - while the cursor or Master is behind the engine, **all engine stone above 4.4 m is sliced off at once** (one horizontal Section plane), so everything on the ground shows;
  - it takes 0.25 s to fade in and holds ~1 s before closing.
- **Lore:** a **plan** is a draughtsman's drawing cut level through a building. The Master reads the god "in plan", the way it was drawn before it was built.
- **Look:**
  - the cut top is a **dark, rough cut-face cap**, with the **thin dark-bronze section line** at its edge (the REV x-ray language);
  - above it, a **faint course-line outline of the missing pyramid** (10–15%), so the shape is still there;
  - cast parts above 4.4 m (bridges, towers' rungs, the Governor) are cut too: a clean level cut, same language.
- **Art cost (Systems):** Section-compatible stone everywhere, **including the v05 chipped stone**. This is already the rule for the REV x-ray, so it costs little extra.

### B3b. High view (Systems LOW, strongest for function)
- **Function:**
  - while the Master or cursor is hidden, the build camera's pitch **eases from 35° to ~70°** over 0.3 s, at a fixed ortho size;
  - it holds there, then drops back once the view is clear.
- **Look:**
  - no new art and nothing on the engine: you simply look down on the god from above, the way the tower cranes see it;
  - the pyramid stays whole.
- **Risk:** every Art and UI piece made for 35° needs a **70° check**. Art includes one 70° frame in the mock-ups.
- **Name:** none needed (the plain setting name is "High view").

### B4. GM's recommendation for the card
- **Systems' pick, 1 + 2 together:** B2 means you never lose the Master; B1 gets a clear view when you need to place a build behind the engine.
- **3 is the fallback,** if the director wants to see the ground without turning.
- GM backs **1 + 2**: they leave the engine's look untouched, and the engine is the star.

### B5. The board card (director)
> **Seeing the Master behind the Grand Engine** (Heart view is out). Pick one:
> **A. Look round + Chalk line (Systems and GM back it).** Behind the engine, you and your cursor show through the stone as a chalk outline, and an arrow lets you turn the camera to the clear side in one tap. The engine is never cut and the camera never moves by itself.
> **B. High view (Systems backs it too, the strongest for function).** Behind the engine, the camera tilts up to look down from above, so the pyramid hides almost nothing. It's cheap and keeps the engine whole, but the view changes angle while you build.
> **C. Plan cut.** Behind the engine, everything above head height is sliced off level, showing the ground; a faint outline keeps the pyramid's shape. The engine opens up every time.
> **D. A mix:** say which.
> *(Not offered: an inset camera window. It costs performance all the time and reads as a menu, not the world.)*

### B6. Mock-ups for Art (with Systems), the Master on the N court, camera from S
1. **Look round:** the hidden frame with the edge arrow, then the turned frame.
2. **Chalk line:** the Master, the cursor ghost and the grid dots over whole stone.
3. **High view:** the same spot at 35° and at 70°.
4. **Plan cut:** the sliced engine with the cap, section line and faint outline.
- 6 frames, with Systems' cost line under each.

## C. Function check (unchanged from v04 §6, plus new items)
1. The play floor is unchanged: trays, shelf, bar mouths, stairs colliders, the Pulpit and its back wall, the walk lane, the Heart Court and the crank pit.
2. All silhouette damage (notches, slumps, the summit line) stays **above the 4.4 m landing and behind o −6.2**, with no exceptions. Every landing keeps its edge and height. Chipped blocks have no collider or go on the Debris layer.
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
5. **§B6:** the see-behind mock-ups (6 frames) with Systems' cost line under each.
6. **The function check (§C).**

## GM review r1 (12-04): APPROVED (office/art eb83ec9a, sheet v01 + 6 frames)
- **§A:** all 4 notches are within spec (4.4–7.5 m deep, 6.6–11.4 m tall); the summit steps down; slumps on N and W; everything sits above 4.4 m and behind o −6.2. The pairs read as ruined from 110 m (3–5% of the outline removed). v03b play floor unchanged; function check ALL PASS.
- **§B:** all four see-behind options are mocked on v03b, with the Systems cost and the Master ray count on each frame.
- **Notes, for the card text and the next pass (not blocking):**
  1. **High view (B) shows the Master on 0 of 18 rays at both 35° and 70°** from the S side. The card must keep that count on the frame, so the director sees that the High view alone doesn't clear the N court.
  2. The sheet text says NW 4.6 m deep; the log says 4.4 m. Make them match.
  3. The fresh-break stone reads near-white at iso (it looks like snow). Drop it about 20% toward the old stone.
  4. The SE close-up is busy (Art's own note); fine for the board.

**World rules check:** rule 7 (the see-behind options are iso/build-mode only, and third person is unaffected); rule 1 (the ruin is visual only). Pass.
