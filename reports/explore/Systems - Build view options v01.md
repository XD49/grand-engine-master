# Build view options v01: seeing the Master behind the engine (Systems, explore)
office-Systems, 2026-12-04. **PROPOSED.** This replaces Heart view, which the director rejected on 12-04: *"I think heart view is not working, we need a new solution."* GM owns the look and the names. This page covers the function and the code cost.

**The problem:** the iso camera is orthographic and looks 35° down, so a body 22 m tall hides about **31 m of ground** behind it (1.43 × height). In the build view, the Master, the cursor and the build ghost vanish there.

**What exists today (51149aa):**
- **The camera turns** in 90° steps (`IsoCamera`: RotLeft and RotRight, a smooth yaw).
- **`WallFade`:**
  - a dither along the sight line from the camera to the Master (radius 2.4 m in the iso view);
  - it works on any renderer given its material;
  - it is used on walls today.
- **The Section shader:**
  - a cut box (`FCamCut`, used by the REV x-ray);
  - stone needs Section-compatible materials to use it.

## The options, cheapest first
| # | Option | What the player sees | Code | Art | Main risk |
|---|---|---|---|---|---|
| **1** | **Turn to see** | When the Master or cursor has been hidden for more than 0.4 s, an edge arrow says which way to turn. On a tap, the camera turns 90° to the nearest side where the sight line is clear. Optional setting: it turns by itself. | **LOW.** A raycast from the camera to the Master against the engine collider, tried at the 4 yaws. Reuses the existing turn. | An arrow icon | The view moving on its own can disorient, so auto-turn is off by default |
| **2** | **Show-through outline** | The Master, the cursor, the build ghost and **the build grid near the cursor** draw on top of the stone as a flat outline, or a grid in the iso colours. The stone stays whole, so the pyramid never opens. | **LOW–MEDIUM.** A second pass that draws only where the target is hidden behind the stone, on 3 layers (Player, Ghost, Grid). The grid patch is a decal drawn over everything. | An outline colour; the grid style | It shows *where*, not *what is there*: your own belts behind the engine stay hidden |
| **3** | **Lid off** (a horizontal slice) | While the cursor or Master is behind the engine, all the engine stone **above a set height** (4.4 m, the top of the play floor) is sliced off at once, leaving a dark cut-face cap and a faint outline of the pyramid. Everything on the ground shows. | **MEDIUM.** Reuses the Section shader with one horizontal plane instead of a box along the sight line. Needs Section-compatible stone everywhere (the same Art cost Heart view had). | Section-compatible stone; the cut-face cap; the faint outline | The whole engine "pops" each time you walk behind it, so it needs a fade-in (0.25 s) and a hold of about 1 s before it closes |
| 4 | *Inset view* (listed, not recommended) | A small corner window from the opposite side, shown while the Master is hidden | **MEDIUM:** a second camera render, so perf cost all the time it is open | None | Two views to read while building; it reads as UI, not world |

**Systems' pick: 1 + 2 together** (both LOW, and they don't touch the engine's look).
- **Option 2** always shows where the Master and cursor are, so you never lose them.
- **Option 1** gets you a clear view when you need to place something behind the engine.
- **Option 3** is the fallback if the director wants to see the ground itself without turning. It costs the same as Heart view, but it's a clean "lid" instead of a hole through the body.

The plain dither (WallFade on the engine stone) stays the cheapest code path, but it's the look Heart view was meant to replace, so it isn't offered as new.

## Ruin v05: the director wants the pyramid shape chipped away
**Silhouette damage is allowed only inside these bounds:**
1. **Nothing below the 4.4 m landing, and nothing in front of o −6.2** (where the body starts). The play floor stays exactly as it is:
   - the trays, shelf and bar mouths;
   - the stairs A colliders and stone cheek walls;
   - the Pulpit (3.9 m) and its back wall;
   - the Heart Court, the crank pit, the walk lane and the plaza.
2. **Every locked landing keeps its edge and its height** (GM's terraces v03 rule).
   - A chip may take the courses between landings, never a landing tread.
3. **No fallen block or spill on any walk surface:**
   - not on the 4.4 m landing, the stairs, the Pulpit or the court;
   - not within **1.5 m** of the walk lane or the stair feet (the Governor-piece rule from ruin v04).
   - Spill stays on the body's own courses above 4.4 m, or in the cuts.
4. **Visual only.**
   - No collider changes. The body above 4.4 m was never walkable.
   - The 3rd-person camera ignores only the Player, Debris and Wall layers. Keep chipped-off blocks out of any collider, or put them on the Debris layer, so the camera never snaps in on them.
5. **The three cuts keep the Choke inside the rules from ruin v04:** behind o −11, above 4.4 m.

**Systems' side notes:**
- **Chipping helps the build view.** Every metre taken off the top shrinks the hidden ground by 1.43 m. A summit lowered from 22 to 18 m hides ~26 m instead of 31 m. That's a small gain and doesn't replace options 1–3.
- **The silhouette is restored at the rebuilds.** If the chips come back face by face, that needs the same per-face `woken[4]` save flag already on the Coder list. No new flag.
- **Option 3 and the ruin must agree:** if option 3 is picked, the chipped stone needs Section-compatible materials too.

## Knobs (all view only)
- **Turn to see:** `buildview_hidden_s` 0.4 · `buildview_autoturn` off
- **Show-through outline:** `buildview_outline_layers` = Player, Ghost, Grid · `buildview_grid_r` 3 tiles
- **Lid off (option 3 only):** `buildview_lid_h` 4.4 · `buildview_lid_in_s` 0.25 · `buildview_lid_hold_s` 1.0

**For the director, via GM's card:** pick 1 + 2 (Systems' pick), 3, or a mix.

## Engine v03b note 12-04 (GM truth check v02, T9)
- v03b is taller: the corner towers top out at 31 m and the Governor crown at ~36 m (vs the 22 m summit above). Hidden ground behind the engine in iso (1.43 × height) grows from ~31 m to **~44 m behind the towers**. The crown is thin (Ø a few m), so it hides only a strip, up to ~51 m long.
- **The options still hold:** the outline (2) and turn to see (1) don't depend on height; Lid off (3) cuts at 4.4 m, unchanged. Option 3's cut must also clear the towers and crown (Section-compatible materials on them too).
- **The ruin chip note is stale:** "22 → 18 m" no longer applies; chipping can't shrink the hidden ground much on v03b.
- **FCamCut** (the REV x-ray cut box) is a Coder setting, not a Systems number: its top goes to ~36 m as GM says. No raid, tutorial, fight or M1 pack number changes.

**World rules check:** rule 7 (iso is build mode only; this note is iso-only); others n/a.
