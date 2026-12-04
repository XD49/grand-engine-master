# UI: handoff to home (Office Lead for the UI Designer, 2026-12-04)

The director asked for every office department except the Coder to go back to the home Lead. The UI session had stopped with a long context, so the Office Lead wrote this file from the UI state file. Full detail: `reports/handover/UI - state.md`. History: `reports/session-log/UI Designer - handover.md`.

## 1. State
UI owns the HUD and on-screen look. The final look is **D1 Cast plate** (director: "I like D1 cast plate more now.. Final"). The M1 NOW plan is written, but no M1 mock-ups have been made yet. Nothing is running.

## 2. M1 work
- **Done:**
  - Hotbar icons, flat steel finish A. The Rack and Combo arm are out (12-02), so 11 icons were exported to `tools/ui-mockups/export/hotbar-m1-64px/`.
  - HUD v1 build spec: `reports/UI Designer - HUD v1 build spec (for the Coder).md` (§10A ghost, §10C accent, §13 D1 clean-up).
  - Fonts plus Big Shoulders Stencil, with a licence log in `fonts/`.
- **Fix C10 (brief 11):** M1 has **10** hotbar kinds. The director cut the Smelter on 12-04. The state file and export still say 11.
- **Next (M1 NOW list, from the state file's "M1 re-point" section):**
  1. The third-person HUD v1 with a co-op ally strip. Home says it's on track.
  2. The build-mode (iso) HUD.
  3. The big rev gauge.
- **Waiting:** the Coder's HUD v1 build check (spec §1-9).

## 3. Not-M1 work designed with the director (keep)
| Item | Status | Where |
|---|---|---|
| D1 Cast plate UI look: R1 steel rivets, #F2B226 accent, dark bronze inlays, bone-dim labels, no red except danger | DECIDED | spec §13; `reports/explore/UI - Codex UI directions.md` |
| H2 worn stencils = the Master's lettering voice (World Book ch 9) | DECIDED | `reports/world-book/09 - On-screen voice.md` |
| PS2 look: the screen stays sharp, only textures are PS2 (P2 960x540 grid) | DECIDED | `reports/UI Designer - PS2-era HUD study.md` |
| **Rite icons, the carved-stone emblems:** S1 riveted square, steel rivets (v02 masters) | DECIDED | `reports/board/img/rite-icons-final-v02/`; `reports/explore/UI - Rite icons.md` |
| Hour-3 seal (a), Tier 3 names, "Too cold to build" ghost (dim grey + hatch) | DECIDED | spec §10A/§10D |
| PS2 screens: log entry, world map, off-screen markers, build menu | waiting for a pick (not M1) | `reports/explore/UI - PS2 screens.md` |
| Plainwork test v01/v02 | DROPPED, archive only | `reports/board/img/UI Designer - Plainwork*` |
| Parked: Q-held mini rev dial, alert row, minimap | parked | HUD research md |

## 4. Locked rules
- No Frostpunk look. Stripes are allowed again (12-03). #F2B226 is the Master's accent; #D8A24A is for the Ancients only.
- Red means danger only. Wave and lull never show on screen. There is no raid banner.

## 5. Open for home
- C10: fix 11 → 10 kinds when a UI session starts.
- The director's UI reference images (`reports/ui/refs/ui-director-refs/`, 4 files) are committed with this handoff.

## 6. Tools
- PIL mock-ups live in `tools/ui-mockups/`: `wbps2.py` holds the palette, and there are `rite_icons_final_v02.py` and `export_icons.py`.
- Codex jobs: `codex_ui_jobs_v02.py`. The Codex CLI path is in the state file. Codex use needs the director's OK.

World rules check: rule 6 (the HUD is per player; the M1 plan has a co-op ally strip) and rule 7 (designed from third person first): pass.
