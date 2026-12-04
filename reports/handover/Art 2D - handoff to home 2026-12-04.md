# Art 2D: handoff to home, 2026-12-04

From the Office Art Director (Art 2D) to the home Lead. Branch `office/art` (worktree `wt-art`). Commits are short hashes on office/art.

## 1. State
- **Done and on the board:**
  - Engine ruin v05: commit eb83ec9a. GM r1 APPROVED with notes (2bb64f59). It is on the director's board now (1faf523f).
  - The brief 10 world-scale check: d756427f.
- **M1 2D:** no work is open. The M1 grey boxes for all machines are Art 3D's, handed over in their own file.
- **Holding:** nothing is half-done in 2D. The one leftover is the ruin v05 polish pass from GM's notes (section 3).

## 2. M1 work
- **Done:**
  - The belt pieces v02 (42cd88e3), on GM's notes: they fit the Turntable, with stripes on the roller ends only.
  - The Turntable mock-ups v03–v07, under `reports/art/turntable-v0N/`. v07 (0f27b251) was GM-approved and is on the board.
  - The belt levels v01 frames (`reports/art/belt-levels-v01/`). Its blend, frames and log are untracked (section 5).
  - The state icons v05 (870ee749).
- **Half-done:** none.
- **Next (home decides):** M1 cards only. Each card ends with a World rules check line, and each sheet gets an eye-height row before any iso view (brief 10, rule 7).

## 3. NOT-M1 work that home must keep
| Item | Status | Commit / path |
|---|---|---|
| Engine shape grey boxes v01–v07 (towers 19.5 m) | functional layout SIGNED (locks L30) | `reports/explore/Art - Engine grey box v0N plan.md`; milestone cd7c982 (never touch) |
| Silhouettes step 2 (signed bases, 8 tops, picks 1/4/7) | DECIDED bases | 7911e40a |
| Detail paint-overs v01 (3 directions on v07) | done; directions follow the concept gallery, Plainwork dropped by the director | aa0b4c38, f88b549f |
| Design language v01/v02 (Ancient tech vs Master tech), detail scale test | done | 6f4c8999, 2b264829 |
| Engine v03 Tall God (blockout v01/v02, states S0/S1/S2) | GM-approved through round 1 | 956c9190, 8bd85f58, ccef148e, a83701cd |
| Engine v03b Open Bore v01–v03 (the front read) | GM fixes in; v03 is the base for the ruins | bc62e63a, a23f03b2, 8992eb62 |
| Ruin v01–v03 (one big break at 110 m, mixed rubble, snow and frost) | superseded, kept; ruin v03 is never touched | b28266f6, d3a7eff4, 40d4f652 |
| Ruin v04 on v03b (S frozen, N/E/W choked, Governor fallen, Heart view) | round 2 done | d4ca4e8d, d468084d; `reports/art/engine-ruin-v04/` |
| **Ruin v05** (4 corner notches, stepped summit, N/W slumps, see-behind mock-ups) | **on the director's board**; check ALL PASS | eb83ec9a; `reports/art/engine-ruin-v05/` |
| Emblem "the Turn" v01 + look-alike check | PROPOSED (D12), a pure shape with no figures | 2b264829, b28266f6 |
| Carving style v01/v02, carving scale test | carving rule signed (L34–L37) | b28266f6, 2b264829 |
| Murals | faceless figures SIGNED (L38); mural order PROPOSED (D13); GM look brief v03 | locks v07 |
| Turntable 2D sheets v01–v07 | v07 approved, on the board | `reports/art/turntable-v0N/` |
| The Master options v01–v03 (GM A/B/C + Keeper heat states; no long coats + 4-player co-op lineup; Japanese work wear + the director's helmet in worn steel) | PROPOSED; v03 is the latest | 010d8033, 39e40856, 56e6bf98 |
| Concept gallery (40 concepts, batches 1–3 + 10 starred) | done (gallery v4: 39 of 40) | 67463fb9, c55fcb5d, adc0055f, e2d4e7f4 |
| Raider designs (Siphon A, Glowplug A, Knocker A build guides; Seizer mix) | looks DECIDED (L22, L26) | 8063af05, 886b9bee, 38e45dd7, 91b91d6e, 55554cb9 |
| Knocker director reference v01 (hi-res + 3-view of the director's image) | done; the director builds the Knocker | a2836716; `reports/art/knocker-director-ref-v01/` |
| PS2 pass ("sharp": hard edges, pixel look in the textures) | locked look (L16) | `reports/Art - PS2 materials plan.md`, `reports/Art - PS2 style calibration v0.md` |
| Landmark kit (Deadblock nest + outposts as one reusable kit) | DECIDED by home, LATER: a concept sheet later, no 3D until phase 3 | d756427f |

**Ruin v05, GM's 4 notes (2bb64f59), all for the next pass:**
1. The High view shows the Master on 0 of 18 rays at both 35° and 70° from the S side. Keep that count on the card.
2. Make the NW depth match: the sheet says 4.6 m, the log says 4.4 m.
3. The fresh-break stone reads near-white at iso (like snow). Drop it about 20% toward the old stone.
4. The SE close-up is busy; that is fine for the board.

## 4. Locked decisions and rules I follow
- **The look and the engine:** the master list is the locks v07, `reports/art/codex/engine/engine_concepts_locked_v07.md` (L01–L38, D-items). Every picture is checked against it.
- **No Frostpunk look (L15):** no Victorian dress, no round crater city, no orange heat rings, no ornate brass. The concept may be like Frostpunk; the look must be our own. Director, 12-03; 020e3d9d, 3fc37c00.
- **Stripes are allowed:** the director lifted the stripe ban (54026273). The engine mark is black and yellow only (L27). The Master's builds use stencilled hazard stripes (L21).
- **The metal order (L13):** stone and cast iron, then dark bronze `#6E5236`. Brass only on the lever, the quadrant and the rails.
- **Size ladder B (L29):** Siphon 1.3 m < Master 1.8 m < Glowplug ~3 m < Knocker ~5 m < Seizer 8–10 m.
- **The review loop:** it started as Art → GM until APPROVED, then the Lead. The latest director order: no messages between departments; everything goes through the Lead, and the Lead routes it to GM.
- **Files and safety:**
  - versioned files only; scripts refuse to overwrite;
  - the milestone cd7c982, engine-terraces-v02 and ruin v03 are never touched;
  - never write into GrandEngine/Assets; never drive Unity.
- **Rendering and AI:**
  - Eevee only, never Cycles; no GPU AI or video runs without the Lead's OK;
  - label AI images "Codex base + Art pass";
  - Codex prompts never hold names, emails, studios or paths;
  - credits (Tripo, Meshy, Kling) and downloads need the director's yes through the Lead.
- **Animation order:** AI clips → GM pick → board → the director's yes → only then keyframing.
- **Push** with `git push origin HEAD:office/art` (never office-art).
- **New from the Lead:** every Art doc and card ends with a World rules check line.

## 5. Open questions for home, and uncommitted files
- **Open questions:**
  - Ruin v05: does the director keep it or park it (board)? If kept, make the v06 polish from GM's notes 1–3.
  - Brass on the shelf top (L13): the director still has to confirm it.
  - The mural order (D13) and the Turn emblem (D12) are still PROPOSED.
- **Uncommitted** in `wt-art` (not mine to commit, or scratch work):
  - `ArtSource/Environment/EngineGreyBox/renders/ART_EngineSilPass_base_*_v01.png` (6 silhouette pass renders);
  - `reports/art/belt-levels-v01/` (blend, frames, render log);
  - `ArtSource/Creatures/Glowplug/renders/anim_s0_v02/` (Art 3D's frames);
  - in grand-engine: `make_glowplug_a_s1_v02.py`, `make_knocker_a_s1_v03.py`, `make_siphon_a_s1_v02.py`.

  Home should decide whether to keep or drop them.

## 6. Tools and scripts
- **Blender 5.1:** `"C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python <script>`.
  - Engine scripts are in `tools/blender/` (`make_art_engine_*`).
  - With `RV_TESTDIR=<dir>`, ruin v05 renders at half size and saves no blend; `RV_ONLY=a,b` limits the renders.
- **Python with Pillow and numpy:** `C:/Users/tansk/Documents/ComfyUI/.venv/Scripts/python.exe`.
- **Sheet composers:** `tools/art2d/compose_*.py`, and `reports/art/<item>/compose_v0N.py`.
- **Codex CLI:** `C:/Program Files/WindowsApps/OpenAI.Codex_26.1123.12889.0_x64__2p2nqsd0c76g0/app/resources/codex.exe`.
  - Call: `exec -C <dir> -s workspace-write --ephemeral --color never -i <ref.png> -o <last.txt> <prompt>`.
  - Run folder: `wt-art/_codex/` (untracked).
  - Art-pass tools: `tools/art2d/codex_artpass_v02.py`, `codex_concepts_batch_v01.py`, `codex_scene_artpass_v01.py`.
  - Method: `reports/Art - Concept art methods v0.md`.
- **ComfyUI (local Wan 2.2 video refs):** `tools/comfy/`, venv as above. Needs the Lead's OK before any GPU run.

## 7. World rules check
Rules 1, 2, 7 and 10:
- engine VFX and the ruin restore are view only;
- the debris is static art, not items;
- sheets still need an eye-height row;
- no dense far-ring content is promised, and the landmark kit comes later.

## 8. Everything Art 2D made in the office (12-02 to 12-04)

This covers every Art 2D commit on office/art from the first office day, oldest first (104 commits). Art 3D's and Board commits are left out.

Status:
- **done:** made and kept.
- **APPROVED / DECIDED / PROPOSED:** as the commit says.
- A later version of an item replaces the earlier one, but every version is kept.
- Section 3 gives the current decided status of each design.

| Date | Commit | Item | Main path | Status |
|---|---|---|---|---|
| 12-02 | e4698f18 | frost v02 shader source (tools/unity/Frost), handover | `reports/session-log/Art - handover.md` | done |
| 12-02 | a471e9fb | frost edge v03 (soft gradient + edge noise outside the build line; _FrostBlend 8, _FrostWobble 1.5, _EdgeNoise 0.45, _EdgeNoiseTile 3); before/after sheet | `reports/session-log` | done |
| 12-02 | cfe1cbf0 | lever box v04 (Lectern + dial slabs normals fixed, same nodes as v02) | `tools/blender` | done |
| 12-02 | 459ae97d | bar ingot stage 0 v01 (iron + copper FBX, Eevee render) | `tools/blender` | done |
| 12-02 | c4c08b18 | engine outline v13 - x -3/+3 bar-mouth holes on all 4 faces (matches LD v08) | `tools/blender` | done |
| 12-02 | 8365db5a | Offering Table v01 sheet (DRAFT), World Book art layers ch 1 + Glowplug, state | `reports/handover` | done |
| 12-02 | 33e7692c | Offering Table v02 (game bronze), WB art parts with GM answers | `reports/handover` | done |
| 12-02 | 998bad92 | Glowplug s1 sheet v01+v02 (Eevee RT), world palette v01 | `tools/art2d` | done |
| 12-02 | bb108e8d | ch 1 key image v01 (DRAFT) + sources and tools | `reports/handover` | done |
| 12-02 | c03c3cfc | WB art parts ch 2-4 + sheets v01/v02 | `reports/handover` | done |
| 12-02 | 337d7a51 | WB art part ch 5 + creature sheets v01/v02 | `reports/world-book` | done |
| 12-02 | 20305ae0 | WB ch 7 Look + ch 7b workflow; lantern colour PROPOSED | `reports/handover` | PROPOSED |
| 12-02 | f635337a | Raider size chart v01 (today / A / B) | `reports/handover/Art - state.md` | done |
| 12-02 | 2a76f43d | Glowplug final look v01 (job c, 1 of 4) | `tools/art2d` | done |
| 12-02 | 846aba01 | final-look sheets Siphon, Knocker, nest v01 (job c done) | `reports/handover` | done |
| 12-02 | dad0f052 | colour fix cards (body lift, lantern amber) | `reports/board/of-art-colour-fixes.json` | done |
| 12-02 | f672621b | Knocker final look v02 (5 m), Seizer final look v01, Glowplug 3 m note | `reports/handover` | done |
| 12-02 | 6746b7db | Glowplug final look v03 (3 m), Knocker v03 sheet, ch 5 sizes + Seizer arms | `reports/handover` | done |
| 12-03 | 0a9819d2 | heat carry-over answer + 2D sheet (explore) | `reports/explore` | done |
| 12-03 | da0db4da | heat carry-over point 8, time left in the engine's look | `reports/explore/Art - Heat carry-over.md` | done |
| 12-03 | 74c40f48 | body value floor lowered, amber lanterns, ch 7 4b PS2 pixel pass + test picture | `reports/handover` | done |
| 12-03 | ac1c6403 | World Book sample pictures 1, 3, 4, 7 (2D, PS2 pixels) | `reports/handover` | done |
| 12-03 | 50fa67dc | ch 7 §4b game render 960x540 (one grid with the HUD); Seizer name DECIDED in ch 5 | `reports/world-book/05 - Creatures and raiders - Art.md` | DECIDED |
| 12-03 | e84c659a | ch 7 §4b PS2 DECIDED "sharp" (full-res screen, PS2 in textures/models only) | `reports/handover/Art - state.md` | DECIDED |
| 12-03 | 9a4ff59f | Codex image test (Art-passed tile) + source log with Codex rules | `reports/Art - source log.md` | done |
| 12-03 | 2a997be7 | Codex paint-over test v01 (Glowplug, Knocker) + source log | `reports` | done |
| 12-03 | bfdb5490 | Knocker codex design explore v01 (8 silhouettes, 3 designs), Art-pass tool, Codex rule in ch 7 | `reports` | done |
| 12-03 | 38e45dd7 | Knocker A refined build guide (Codex base + Art pass v02), ch 5 §5c DECIDED, art pass v02 | `reports` | DECIDED |
| 12-03 | 8063af05 | Siphon codex design explore v01 (A/B/C) + card draft | `reports` | done |
| 12-03 | 886b9bee | Glowplug codex design explore v01 (A/B/C) + card draft; Siphon sheet grid fix | `reports` | done |
| 12-03 | 970453bf | Knocker A stage 1 model v01 (blend, fbx, ortho renders, board sheet) | `ArtSource/Creatures/Knocker` | done |
| 12-03 | 55554cb9 | Seizer design explore v01 (Codex base + Art pass), card draft | `reports` | done |
| 12-03 | e2d4e7f4 | 10 starred world concepts (Codex base + Art pass) + contact sheet | `reports` | done |
| 12-03 | 26db8eee | state, world-book notes (Seizer B hold, decided designs) | `reports/handover` | DECIDED |
| 12-03 | 91b91d6e | Siphon A + Glowplug A refined sheets (Codex base + Art pass), card drafts | `reports` | done |
| 12-03 | 67463fb9 | concepts batch 1 of 30 (Codex base + Art pass) | `reports` | done |
| 12-03 | 82c8c615 | Knocker A overlap check v01 + s1 v02 build script (arm moved 0.6 m out) | `tools/art2d/draw_knocker_a_overlap_check_v01.py` | done |
| 12-03 | c55fcb5d | Knocker A s1 v02 fix, Siphon A s1, Glowplug A s1 (Blender), concepts batch 2 | `ArtSource/Creatures/Glowplug` | done |
| 12-03 | 530d646d | Master scale figure band is plain worn yellow with rivet rows (no stripes) | `tools/blender/creature_s1_common.py` | done |
| 12-03 | adc0055f | concept batch 3 (27-32, 36, 37, 39, 40; no stripes), L2 map heat as ground | `reports` | done |
| 12-03 | 763cb9e0 | ch7 section 3 reworded to the 12-03 metal order | `reports/world-book/07 - Look - Art.md` | done |
| 12-03 | 0ec8a4ee | ch7 look sheet v03 (dark bronze swatches) | `reports/world-book/07 - Look - Art.md` | done |
| 12-03 | f027e9f2 | engine motifs round 2 (card, sheet, singles), ch1 three materials v03 | `reports/art/codex/motifs` | done |
| 12-03 | 82eb1d03 | Seizer mix refined sheet; Knocker A multi-view set and Meshy compare scripts | `reports/art/meshy` | done |
| 12-03 | fd822886 | World Book page pictures (ch2, ch3, L2 map) and more-like-this job 1 | `reports/art/codex/more` | done |
| 12-03 | 98d57ead | ch3/ch7 metal order fixes (port dark bronze, shelf top brass) | `reports/world-book/03 - The Grand Engine - Art.md` | done |
| 12-03 | a33da9ed | Lectern brass only on lever/quadrant/rails; Inspection Port s0 colours to dark bronze | `reports/Art - Inspection Port game model s0.md` | done |
| 12-03 | 51c7ea3b | more-like-this jobs 2-3, contact sheets, 12 picks sheet | `reports/handover` | done |
| 12-03 | aba21573 | 04a/35a v02 fixes, relabelled old pictures (ch1 §6), tools | `reports` | done |
| 12-03 | 5b0c5b9e | Seizer dragon explore v01 (3 variants + card draft), state icons v03/v04 (#F2B226 frames) | `reports` | done |
| 12-03 | 55c8274f | Seizer v1 refined design sheet v01, grey views for 3D, card draft | `reports` | done |
| 12-03 | 010d8033 | The Master options v01 (GM A/B/C + Keeper heat states), sheet + captions JSON, options sheet tool | `tools/art2d` | done |
| 12-03 | 0ab62ca0 | Who the Siphons are v01 (D4 options A/B/C), sheet + captions JSON | `reports/art/codex/siphons` | done |
| 12-03 | 99ea53b2 | The mend (Stitch) v01 sheet, engine locked list v02 | `reports/art/codex/engine` | done |
| 12-03 | 1e1cbafe | Endgame options A/B/C v01 sheet + captions | `reports/art/codex/endgame` | done |
| 12-03 | eb4bc771 | Grand Engine 20 concepts (v02 redos for locked breaks), contact sheet, captions v02, log + state | `reports` | done |
| 12-03 | 93c1946e | Seizer v1 refined v02, one firebox door (chest front ~2.3 m) in every view | `reports` | done |
| 12-03 | 4ac1aa23 | First hour storyboard v01 (9 frames) | `reports` | done |
| 12-03 | f5875aef | Logistics concepts v01 (lines A-D, arms A-C, extras) | `reports` | done |
| 12-03 | b56f2da8 | Knocker views v02 check (pass) + UI edge caps metal-order check | `reports/explore/Art - Knocker views v02 and UI edging check v01.md` | done |
| 12-03 | 194904ee | Knocker A animation from a ComfyUI Wan reference (anim v03: smash hit 26->30 over the top, faster death topple) | `reports/art/tripo/prod-v01/animref` | done |
| 12-03 | b6544430 | first hour storyboard v02 (no Seizer in hour 1, third person, Systems script v02) | `reports` | done |
| 12-03 | 6af62d3f | engine grey box v02 sheet, whole current engine for sign-off | `reports/explore` | done |
| 12-03 | 39e40856 | Master options v02 (job 8) - 4 new looks without long coats + 4-player co-op lineup (Codex base + Art pass) | `reports` | done |
| 12-03 | bcf61430 | engine grey box v03 + crown options v01 (director notes on v02) | `reports/explore` | done |
| 12-03 | f1b1686e | engine grey box v04 - crown E (A ribs on C wide base), Lectern moved back to the deck's back edge | `reports/explore` | done |
| 12-03 | 56e6bf98 | Master options v03 - Japanese work wear (2 silhouettes x 2, wildcard, 2 co-op lineups) + the director's helmet in worn steel | `reports` | done |
| 12-03 | cd77e765 | engine grey box v05 - flywheel at 1.0x / 1.25x / 1.5x (6.8 / 8.5 / 10.2 m), clearance checked, Art pick 1.25x | `reports/explore` | done |
| 12-03 | ada450fe | Plainwork test v01 sheet (one machine 3 ways + UI strip), Codex base + Art pass | `reports` | done |
| 12-03 | 548996a6 | Plainwork test v02 (6 options at machine scale + Ancient twins); lock grey box v05 at 1.25x (L12, L30) | `reports` | done |
| 12-03 | 7911e40a | engine silhouettes step 2 v01 (signed base silhouettes, 8 DRAFT tops, picks 1/4/7 painted) | `reports` | DECIDED |
| 12-03 | 00991e90 | locks list v04, crown E signed with v05 (L31); towers and exhaust stay DRAFT | `reports/art/codex/engine/engine_concepts_locked_v04.md` | DECIDED |
| 12-03 | 796579d8 | Plainwork as Rams would design it, trial v01 (kit system, 6 parts in Blender/Eevee, 5 renders, sheet) | `reports/explore` | done |
| 12-03 | aaf4b8ef | engine grey box v06, pick 4 towers (DRAFT, top 29.8 m) + crown E at v05/+25%/+50% (Art pick +25%) | `reports/explore` | done |
| 12-03 | f88b549f | v06 plan, paint-over directions follow the concept gallery look (Plainwork dropped by the director) | `reports/explore/Art - Engine grey box v06 plan.md` | done |
| 12-03 | 541821df | engine grey box v07 - crown E +25% with lower towers at 4 heights (drawn 21.3 m) | `reports/explore` | done |
| 12-03 | aa0b4c38 | engine detail paint-overs v01 (Job 2, 3 directions on grey box v07 at 19.5 m) + locked list v05 | `reports` | done |
| 12-03 | 6f4c8999 | design language v01 (Ancient tech, Master tech) and detail scale + ruin test v01 | `reports` | done |
| 12-03 | 2b264829 | locks v06, design language v02, carving scale test v02, emblem the Turn v01 | `reports` | done |
| 12-04 | cd7c982f | engine milestone 2026-12-04 pre-ruin (v07 + towers 19.5 m), blend + ground/Pulpit/110 m renders | `tools/blender` | done |
| 12-04 | b28266f6 | engine ruin remodel v01 (Blender only), emblem G look-alike check, carving style v01+v02, locks v07 | `reports` | done |
| 12-04 | 9df06e8d | engine stairs v01, option A stone vs B black cast iron (Blender only) | `tools/art2d` | done |
| 12-04 | d3a7eff4 | engine ruin v02 (Blender only, Eevee): one big break at 110 m, mixed rubble, worn far faces, smaller collapse, snow/frost shader | `tools/art2d` | done |
| 12-04 | 40d4f652 | engine ruin remodel v03 (GM round 1 fixes + ch3 stage 0 spec) | `tools/art2d` | done |
| 12-04 | 30221ac5 | tower rebuild storyboard v01 (6 frames, east/NE tower) | `tools/art2d` | done |
| 12-04 | 51f7a397 | tower rebuild storyboard v02 (GM round 2: low hero camera, thaw, rebuilt not renewed; Systems timings; keystone frame left open) | `tools/art2d` | done |
| 12-04 | 7429977a | tower rebuild storyboard v03 (GM round 3: G4 Turn on keystone and seat; cranes lift the fallen crown pieces, craters stay; first fire 10 s) | `tools/art2d` | done |
| 12-04 | 86b95741 | cooling terraces v01 on a new milestone file, stone stairs A (GM spec v03) | `tools/art2d` | done |
| 12-04 | d750d8c8 | cooling terraces v02 (GM round 1): Base glow faded, courses win over fins, scale frames, lit tread edges, Meltdown split | `tools/art2d` | done |
| 12-04 | 070cf4da | Turntable v03 mock-up, A meshing vs B same-way, 2.5 s turn, Crude-to-6 tier strip | `reports/art/turntable-v03` | done |
| 12-04 | 7ebe6139 | walkable belt pieces v01 (straight, corner, ramp, turnaround) | `reports/art/belt-pieces-v01` | done |
| 12-04 | 42cd88e3 | belt pieces v02 (GM notes: fits the Turntable, roller-end stripes only, Turntable reach check at 0.12 and 0.62 m) | `reports/art/belt-pieces-v02` | done |
| 12-04 | 956c9190 | Engine v03 Tall God blockout v01 (S1), GM spec + amendment 1 option A | `tools/art2d` | done |
| 12-04 | 8bd85f58 | Engine v03 Tall God blockout v02 (GM round 1 fixes, shape unchanged) | `tools/art2d` | done |
| 12-04 | ccef148e | Engine v03 Tall God states v01 (S0 frozen ruin / S1 / S2 coolant runs) on the approved v02 shape | `tools/art2d` | APPROVED (GM) |
| 12-04 | a83701cd | Engine v03 Tall God states v02 (GM round 1 read fixes, S2) | `tools/art2d` | done |
| 12-04 | e6a55eef | Engine v03 crown 360 sweep v01 - governor flyballs hit the towers beyond +/-16 deg; cage turns free (0.20 m) | `tools/blender` | done |
| 12-04 | a23f03b2 | Engine v03b Open Bore v02 + Tall God v02 crown fix (GM round 1) | `tools/art2d` | done |
| 12-04 | 8992eb62 | Engine v03b Open Bore v03, the front read (GM review fixes 1 and 3) | `tools/art2d` | done |
| 12-04 | b747a70c | Turntable v04 calm drop (meshing A; hover, hold 0.14 s, dip 0.1 m, drop; window 55 deg; pair 0 clash) | `reports/art/turntable-v04` | done |
| 12-04 | d4ca4e8d | Engine ruin v04 on v03b Open Bore (S frozen, N/E/W choked, Governor fallen) + Heart view mock-up v01 | `reports/art/engine-ruin-v04` | done |
| 12-04 | eb83ec9a | engine ruin v05 (corner notches, broken summit, N/W slumps, see-behind mock-ups), check ALL PASS | `reports/art/engine-ruin-v05` | done |
| 12-04 | d756427f | brief 10 world-scale check (with the World rules check line) | `reports/art/Art 2D - brief 10 world-scale check.md` | done |
| 12-04 | 1a1ec3e4 | handoff to home 2026-12-04 | `reports/handover/Art 2D - handoff to home 2026-12-04.md` | done |

World rules check: n/a for this list (see section 7).
