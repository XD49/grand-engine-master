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
