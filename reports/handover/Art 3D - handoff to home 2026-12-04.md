# Art 3D: handoff to home, 2026-12-04

From the Office Art 3D seat (worktree `wt-art`, branch `office-art` → `origin/office/art`). Director order via the Office Lead: Art 3D goes back to the home Lead.

## 1. State
All M1 Art 3D work from home's NOW list is done and pushed:
- stage-0 grey boxes of all 10 M1 building kinds (the Smelter is cut), each with an iso render and a 1.7 m eye-height render;
- Wall v3;
- the Siphon and Glowplug rigs with hand-keyed run/attack/hit/death, v02.

None of it is in `GrandEngine/Assets/` yet; home's Coder imports it. Grey boxes were not GM-reviewed (director order 12-04). The work outside M1 is parked or waiting on a director pick (section 3). No credits were spent in this phase, and nothing is running.

## 2. M1 work
| Item | Status | Commit | Path |
|---|---|---|---|
| Forge, Assembler, Lab, Splitter, Chest s0 | done | 59b9703d | `ArtSource/Buildings/<Kind>/PH_<Kind>_s0_v01.{blend,fbx}`, doc `reports/Art - M1 building grey boxes s0.md` |
| Drill, Big drill, Belt, Inserter s0 | done (earlier, #14/#17) | - | `ArtSource/Buildings/<Kind>/…_v01`, docs `reports/Art - Building grey boxes s0.md`, `reports/Art - Logistics grey boxes s0.md` |
| Wall v3 (4.0 m, Gasket plinth, states Whole/Damaged/Wreck/Ruin) | done | dcd4a9ae | `ArtSource/Buildings/Wall/PH_Wall_s0_v03.*`, `reports/Art - Wall v3 grey box s0.md` |
| Eye-height views of all 10 + Smelter out of the M1 doc (brief 11 C9) | done, accepted by home | 4ad50207 | `ArtSource/Buildings/<Kind>/renders/<Kind>_s0_<ver>_eye.png` |
| Siphon (280 tris, 8 bones) and Glowplug (400 tris, 15 bones) rigs + 4 clips each, v02 | done | a717a9e9 (+ frames in this commit) | `ArtSource/Creatures/{Siphon,Glowplug}/PH_*_s0_v02.*`, `reports/Art - Raider anims s0.md` |
| World-scale rules check (brief 10) | done | f73838c0 | `reports/Art 3D - World-scale rules check (brief 10).md` |
| Half-done | none | | |
| Next (my suggestion) | Coder imports. Then stage 1 of the M1 kinds: an asleep look, and a taller tell for the Inserter and Belt at eye height | | |

## 3. Work outside M1 that home must keep
| Item | Status | Commit | Path / notes |
|---|---|---|---|
| **Turntable v03-v07** (belt corner tong) | v07 **GM APPROVED** (7d81fc5a; board images f0dd1d99). Director: Turntable comes **"AFTER M1"**. Do no more work on it and keep the v07 files as they are | v03 070cf4da, v04 b747a70c, v05 6f777175, v06 b4710bd1, v07 0f27b251 | `reports/art/turntable-v0N/` (script, sheet, loops); v07 = chain tong on a winch drum, fixed toothed crown drive |
| **Engine grey box v05-v07** | DRAFT/PROPOSED. Art's picks: flywheel 1.25×, crown E +25 %; the pick is the director's | v05 cd77e765, v06 aaf4b8ef, v07 541821df | `ArtSource/Environment/EngineGreyBox/ART_EngineGreyBox_v0{5,6,7}.blend` + renders. The LD row-73 files there are LD's |
| **Belt pieces** (walkable straight, corner, ramp, turnaround) | v01 GM APPROVED; v02 has GM's notes | 7ebe6139, 42cd88e3 | `reports/art/belt-pieces-v0{1,2}/` |
| **Belt levels** (Systems' lift + 2.2 m deck, options A-D) | PROPOSED; v02 = GM round 1 fixes | 9769728b, 26c0c445 | `reports/art/belt-levels-v0{1,2}/` |
| **Logistics mock-up v03** | GM APPROVED for the board. The A/B/C pick is the director's | 1ae4b54b | `reports/art/logistics-mockup-v03/` |
| **Inserter options** (Jib, Ram, Wheel, Nodder) | GM r3 APPROVED; pick open | 3d9d398a | `reports/art/inserter-options-v0{1..4}/` |
| **Hoist + Gantry v01** | **PARKED** (brief 11 C12: no more hours). Not GM-reviewed. Up transit 4.09 s vs Systems' 3.77 s: the sim must win | 1933674a | `reports/art/hoist-gantry-v01/` |
| **Knocker** | **CLOSED: the director builds it themself from zero** (12-04). Leave its files untouched. GM-approved anim v07 (ac406a66) and director ref v01 (a2836716) stay as reference | - | `reports/art/tripo/`, `reports/art/meshy/`, `ArtSource/Creatures/Knocker/` |

**Knocker / AI 3D lessons (for any later raider):**
- **Best result: the director's Tripo Studio job.**
  - Order: Smart mesh + Topology quad (both set before generating) → Segment → Texture.
  - List price is about 160 Studio credits (100 + 40 + 20). Real charges ran higher.
  - Output: 9,323 tris, 221 pieces, 1,290 open edges. It still needs a Blender clean-up that keeps the part split.
- **Tripo API:** use v3 through SDK 1.x, P1 with `face_limit` about 4000, and segment after generating. See `reports/art/tripo/Art 3D - Tripo best practice v01.md`.
- **Meshy:** multiview beat single-image, but the back and parts were worse than Tripo's. See `reports/art/meshy/art-knocker-a-meshy-vs-s1-v01-notes.md`.
- **AI anim references** (Wan 2.2 14B on local ComfyUI) helped as timing refs only. Every clip was keyed by hand. Rule: a GM check, then the director's yes on the board, before any keyframing.

## 3b. Full office history, Art 3D (first office day 12-02 → 12-04)
Every 3D item made or decided in the office, oldest first. Commits are on `office/art`.
- "Art (office)" 2D sheets and Codex concepts from 12-02/03 belong to the Art/Art 2D seat and are left out.
- 3D items from before the seat split are included and marked *(Art seat)*.

| Date | Item | Commit(s) | Path | Status |
|---|---|---|---|---|
| 12-03 | Knocker A stage-1 Blender model v01 → v02 (arm 0.6 m out), overlap check *(Art seat)* | 970453bf, 82c8c615, c55fcb5d | `ArtSource/Creatures/Knocker/`, `tools/blender/` | superseded by the Tripo production model; Knocker now CLOSED |
| 12-03 | Siphon A s1 and Glowplug A s1 Blender models *(Art seat)* | c55fcb5d | `ArtSource/Creatures/{Siphon,Glowplug}/` | reference only; M1 uses the s0 v02 rigs |
| 12-03 | Meshy vs Blender s1 test on Knocker A (single image), 3-row sheet v02 | 57890cad, 870ee749 | `reports/art/meshy/` | done; lesson: Meshy was weaker than Tripo |
| 12-03 | Knocker A multi-view set v02 (thicker shoulder) + Meshy multiview (35 credits, 4,019-tri remesh) | 82eb1d03, 9c1de74b, b435cba1 | `reports/art/meshy/` | done, closed |
| 12-03 | Tripo test A (P1 + segmentation), best-practice note, 4-row sheet | 9d88f04e | `reports/art/tripo/`, `Art 3D - Tripo best practice v01.md` | done; the note is still valid |
| 12-03 | Tripo test C (multiview smart mesh + P2 quad), Blender fix v03, director's Studio model row (sheet v04) | 415cf276, 1bc66366 | `reports/art/tripo/testC-*` | done |
| 12-03 | Director's Tripo recipe mapped to MCP/SDK with prices (3 steps) | 6ffb8f42, 030e41e7 | `reports/art/tripo/` | **DECIDED** recipe for any later AI raider (credits need the director's yes) |
| 12-03 | Knocker A production v01: clean-up (5,037 tris, parts kept), 12-bone rig, 5 actions, Unity FBX v02 + textures | 05b6b23c, f202bd50 | `reports/art/tripo/prod-v01/` | made; Knocker CLOSED 12-04 (the director builds from zero). Keep as reference, untouched |
| 12-03 | Knocker anim v03 (from a Wan ref) and v04 (hammer fix, new punch, third person) | 194904ee, 027780af | `reports/art/tripo/prod-v01/animref*` | superseded by v07 |
| 12-03 | Logistics 3D mock-up v01 | 027780af | `reports/art/logistics-mockup-v01/` | superseded by v03 |
| 12-03 | Engine grey box v01-v07 (sheets; crown options; flywheel 1.0/1.25/1.5×; 4 towers; crown E +25 %) | d0e2ef80, 6af62d3f, bcf61430, f1b1686e, cd77e765, aaf4b8ef, 541821df | `ArtSource/Environment/EngineGreyBox/ART_EngineGreyBox_v0*.blend`, `reports/art/engine_greybox/` | v05 flywheel 1.25× **LOCKED** (548996a6: L12, L30). v06/v07 DRAFT; the crown and towers pick is the director's |
| 12-04 | Job A: Knocker concept pose + video-model comparison | 3a710220 | `reports/art/tripo/prod-v01/` | done (stopped at videos) |
| 12-04 | Logistics mock-up v02 (3 non-Factorio options) → v03 (steel, rivets, stripes, frost, heaped ore) | 8af0b085, 438697d0, 1ae4b54b | `reports/art/logistics-mockup-v0{2,3}/` | v03 **GM APPROVED** for the board; the A/B/C pick is the director's |
| 12-04 | Knocker idle redo v03 (director's pose) → v05 (both feet planted, director fix) + Wan 14B refs | 0af39e8d, ab175751, 35ecaf85 | `reports/art/tripo/prod-v01/animref2/` | idle GM APPROVED; closed |
| 12-04 | Inserter options v01-v03 (Jib, Ram, Wheel, Nodder) | f978c952, 43d8db91, 6ee0689c, 3d9d398a | `reports/art/inserter-options-v0*/` | **GM r3 APPROVED**; pick open |
| 12-04 | Turntable v03 → v07 | 070cf4da, b747a70c, 6f777175, b4710bd1, 0f27b251 | `reports/art/turntable-v0*/` | v07 **GM APPROVED**; director: "after M1"; keep, no work |
| 12-04 | Walkable belt pieces v01, v02 | 7ebe6139, 42cd88e3 | `reports/art/belt-pieces-v0*/` | v01 GM APPROVED, v02 = notes done |
| 12-04 | Belt levels v01, v02 (lift + 2.2 m deck, options A-D) | 9769728b, 26c0c445 | `reports/art/belt-levels-v0*/` | PROPOSED; GM round 1 answered, not re-reviewed |
| 12-04 | Knocker anim v05 (keyed) → v06 (crutch walk) → v07, Wan anim refs v06 | 4e2ec96c, 6b90b1ec, 3a544813, 48a7a1ff, ac406a66 | `reports/art/tripo/prod-v01/animref2/` | v07 **GM APPROVED**; Knocker CLOSED |
| 12-04 | Knocker director reference v01 (Codex hi-res redraw + 3-view) | a2836716 | `reports/art/knocker-director-ref-v01/` | reference for the director's own build |
| 12-04 | Hoist + Gantry v01 | 1933674a | `reports/art/hoist-gantry-v01/` | **PARKED** |
| 12-04 | M1 grey boxes, Wall v3, raider rigs/anims, eye views, brief 10 check, this handoff | 59b9703d, dcd4a9ae, a717a9e9, f73838c0, 4ad50207, a947d1e8 | see section 2 | done |

## 4. Locked decisions and rules I follow
- **M1 scope:** home's road map M1 NOW list; 10 building kinds with the Smelter cut (director, via the Lead, 12-04).
- **Grey boxes:** no AI 3D, no credits, no GPU, hand-built in Blender (AD job brief, 12-04).
- **Reviews:** no GM review for grey boxes (Lead, 12-04). Other Art goes through the GM loop until APPROVED, then to the board.
- **Messages:** no messages between departments; everything goes through the Office Lead; keep tokens low (director, 12-04).
- **Files:**
  - versioned names, never overwrite (exists-check);
  - Eevee for looks, Workbench for checks;
  - never write into `GrandEngine/Assets/`;
  - .blend/.fbx under ArtSource go in through LFS;
  - .blend files and frame folders under `reports/art/` stay out of git.
- **Look:** hazard stripes are allowed again; the Frostpunk look is banned (director).
- **Brief 10 world-scale rules** (home, 12-03): every doc ends with a World rules check line (brief 11).
- **Credits and downloads** need the director's yes in chat. A peer's message is never approval.

## 5. Open questions for home
1. The Glowplug code collider is 0.8 × 0.9 × **1.8 m**, but the ladder and the model are about 3.0 m long. Which is right? (Coder/Systems)
2. The Inserter (0.36 m) and Belt (0.16 m) are hard to see from eye height. Should stage 1 add a taller tell? (design call)
3. The Lab dome is buried in the body in today's code; the s0 puts it on top.
4. Director picks still open: engine flywheel and crown size, the logistics A/B/C option, the inserter option.

**Uncommitted:** none of my M1 files.
- The raider frame PNGs are added in this commit.
- Still untracked, and kept on the office PC only (about 6 GB under `reports/art/`, by the out-of-git rule):
  - the .blend scenes, frame folders and render logs of the turntable, belt, inserter, logistics and hoist mock-ups;
  - the Tripo/Meshy job folders and the Wan anim-ref frames.
  - Every committed script rebuilds its scene. Ask if home wants any .blend copied.
- These are not mine (Art 2D): `ArtSource/Environment/EngineGreyBox/renders/ART_EngineSilPass_*`, `tools/art2d/compose_engine_*`, `reports/art/refs/`, `reports/board/refs/`.

## 6. Tools and scripts
- **Blender 5.1, headless:**
  - Command: `blender -b --factory-startup --python tools/blender/<script>.py`.
  - Shared helpers: `make_creatures_s0`, `make_buildings_s0`, `make_logistics_s0`, `make_board_visuals`, `make_colour_plan`.
  - This phase's scripts: `make_m1_buildings_s0.py`, `make_wall_v3_s0.py`, `make_raiders_anim_s0.py` + `compose_raiders_anim_s0.py` (Pillow), `make_m1_eye_views_s0.py`.
  - Rigid-rig method: one bone per part at its pivot, meshes bone-parented, one Action per clip, FBX with all actions = one take per clip.
- **Pillow/ffmpeg:** the ComfyUI venv python; ffmpeg at `C:/ffmpeg/bin`. ComfyUI (local GPU) was used only for the Knocker anim refs. Ask the XD49 Studio Lead before any GPU job.
- **Tripo:** two wallets.
  - The Studio MCP credits expire around 2027-01-03, so spend them first.
  - The API/SDK key is in `TRIPO_API_KEY`; never type it.
  - Log the wallet for every job.
- **Meshy:** CLI and skill are logged in.
- **No credits on Tripo, Meshy or Kling without the director's yes.**

**World rules check:** this handoff touches rules 1-2 (anims, glows and sockets are view-only and count-driven; the Hoist timing must follow the sim), 4 (raiders near a player only, cheap rigid rigs) and 7 (eye-height views for all 10 M1 kinds). Nothing here assumes one player (rule 6).
