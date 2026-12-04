# Heart view v01: the build-view fade shows the machine (REJECTED)

> **REJECTED 12-04 (director, board, ruin v04 card):** *"I think heart view is not working, we need a new solution."* The name "Heart view" and this look are dropped. New ideas for seeing the Master/cursor behind the engine: `explore/GM - Engine ruin v05 spec.md` §B. **Kept:** stone stays Section-compatible, because the REV x-ray (FCamCut) uses the same shader. This note stays as history.

**Grand Mechanist, 2026-12-04.**
- **The director's idea (via OL):** when the player walks behind the engine in the build view, **only the stone fades** and the mechanism inside stays visible. *"we can have only the stone gone. And the xray only see the mechanic inside. That would be very cool right?"*
- **Systems** is checking feasibility and cost. This note is the look only.
- Any Art mock-up waits for Systems' yes.

## AMENDMENT 1 (12-04, Systems: feasible, MEDIUM cost, replaces the plain dither fade)
- **How it's built (Systems):** reuse FCamCut's **Section shader**. The cut box follows the camera-to-Master line; the stone inside it is cut away; the relic stays solid and running.
- **What this changes in my look (GM agrees, it's better):**
  1. **No dither, no course-line ghost.** It's a clean section cut, with a **dark, rough "cut face" fill** on the cut stone so it never looks hollow or shows sky between the arms. The thin **dark-bronze section line** stays at the cut edge (the REV x-ray language, now exactly the same shader).
  2. **No 50% fade on cast parts.** It's replaced by a **silhouette outline of the Master and the cursor** when a cylinder bank hides them (Systems' pick).
  3. **The stairs in the box:** the cut face fill shows the tread edges where the box slices the flights. Art checks this in the mock-up.
- **Art rules (Systems):**
  - **every stone surface uses the Section-compatible stone material**: courses, terraces, court walls, summit, tower shafts, **and the ruin Choke stone**;
  - the mechanism stays on its own materials;
  - the inside doesn't need full modelling; the cut-face fill covers it.
- **Unchanged:** stone goes and cast stays; the beat comes from the real relic; in the ruin the Choke is cut away to show the still, buried engines; the name "Heart view" (PROPOSED).

## 0. The rule in one line
**Stone fades; cast metal stays.** This is the signed lore ("the heart never broke; the stone body fell") made into a camera rule. The fade shows the player exactly the part of the god that survived.
- **It's a material rule, not a list of parts.** Every Ancient part made of **cast iron or dark bronze** stays; every **stone** part fades. Art tags by material, and new parts follow automatically.

## 1. What shows through (cast = stays)
1. **All four engines:** jackets, heads, pistons (through the sight slots), rockers and push rods, connecting rods, the crank and its webs, crank grates, manifolds.
2. **Flywheels** and the **Casting Wheels**.
3. **The Governor:** spindle, cage, arms and balls, all turning.
4. **The bronze bridges**, the **tower cranes** (folded) and the **cast rungs and shaft linings**.
5. **The Inspection Port grate**, the Lectern and lever.
- **What fades (stone):**
  - the body courses and terraces;
  - the summit seat and corner blocks;
  - the tower shafts;
  - the stairs (but see §3);
  - **the Choke rubble** (§4).
- **The Master's own builds** (belts, Turntables, steel) are not part of the engine and never fade. The player is looking for them; that's why the fade exists.

## 2. How the fade looks
- **Where:**
  - only a **soft circle round the line from the camera to the Master** (the Systems pick: a dither fade above ~4 m while the cursor or Master is behind);
  - never the whole engine, so the pyramid outline stays.
- **The edge:**
  - **dithered**, matching Systems' pick and the PS2 look, never a smooth alpha blend;
  - at the cut edge of the stone, a **thin dark-bronze section line**, the same line the REV x-ray's Section shader draws. One "seeing inside" language for the whole game: the player learns it once.
- **A ghost of the stone:** inside the circle, the stone leaves **only its course lines, faint (10–15%)**, so you still read *where* the body is and how high you are. No fill.
- **No new light:**
  - the parts keep their own lighting;
  - the only glow is the existing head glow and slot flash, from above or the side (no glow from below);
  - no rim-light or "hologram" tint: it should look like **the god with its skin off**, not a UI overlay.

## 3. Safety for play
1. **The Master is never hidden by the machine.** The flywheel (Ø 6.8 at the foot) and cylinder 1 are big. If a cast part covers the Master inside the circle, that part drops to a **50% dither** too.
   - Backup, Systems' call: a plain **occluded silhouette** for the Master.
2. **The stairs inside the circle keep their tread edges** in the course-line ghost, so a player on the stairs still sees the steps under their feet.
3. **The trays, shelf and bar mouths** are below ~4 m and never fade (they're under the fade height anyway).

## 4. Tie to the beat: yes, by being real
- The fade shows **the running relic as it is**:
  - pistons, rockers and cranks move on 1-3-4-2;
  - the head glow and slot flash fire on their beat (the one-source rule from Systems, office/systems 51149aa).
- **There's no extra pulse on the fade edge.** The build view is for working; a beating edge would nag. The engine inside already beats.

## 5. In the ruin (v04)
- **The Choke is stone, so it fades.** Walking behind a choked face shows **the buried engine under the rubble.**
- **Unwoken faces' engines are still:** frozen, sooted, no glow. **Woken faces run.** So the fade becomes a **progress read**: from the build view you can see which arms are alive. It's also a teaser: the player sees what the next wake will dig out.
- The fallen Governor pieces at the north foot are cast and sit out in the plaza, so they're unaffected.
- **The bare seat with the Turn carving** is stone: it fades with the summit.

## 6. Name (PROPOSED)
| Name | Lore | Game job | Look |
|---|---|---|---|
| **Heart view** | "The heart never broke": the Master sees through the fallen body to the part of the god that survived | The build-view fade when the Master or cursor is behind the engine: stone fades, cast parts stay | Dithered circle, faint course-line ghost, dark-bronze section line at the cut, the engines running inside |

## 7. For Art (only after Systems says yes)
1. One iso build-view mock-up, with the Master behind the S face: woken (engine running), a 4-frame strip on 1-3-4-2.
2. The same from behind a choked face in the ruin (a still, buried engine).
3. A close-up of the edge: the dither, the course-line ghost, the section line.
4. The "Master hidden by the flywheel" case, with the 50% drop.
5. Material tagging list: every Ancient part tagged stone or cast.
