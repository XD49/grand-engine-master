# Office Lead: handoff to home (index), 2026-12-04

On 12-04 the director ordered: every office department **except the Coder** goes back to the home Lead. Each handoff covers everything since the office started (12-02), **including work designed with the director that is outside M1**. From now on the office runs the **Coder only**.

## 1. Department handoffs (read these first)
| Dept | Branch | Commit | File |
|---|---|---|---|
| GM (story, lore, names, World Book) | office/gm | dd9903e1 | `reports/handover/GM - handoff to home 2026-12-04.md` (91 files) |
| Systems | office/systems | a645a6a4 | `reports/handover/Systems - handoff to home 2026-12-04.md` (66 files) |
| Art 2D (Art Director) | office/art | f248808b | `reports/handover/Art 2D - handoff to home 2026-12-04.md` (104 commits) |
| Art 3D | office/art | c51b8973 (full 12-02 to 12-04 history, §3b) | `reports/handover/Art 3D - handoff to home 2026-12-04.md` (+ raider anim frames v02) |
| Sound | **office-sound** (pushed there, not office/sound) | 96eaebc0 | `reports/handover/Sound - handoff to home 2026-12-04.md` (33 items) |
| UI (session had stopped; OL wrote it) | office/ui | a38bef1d | `reports/handover/UI - handoff to home 2026-12-04.md` (+ director's UI refs) |

## 2. Work outside M1 designed with the director (keep, do not lose)
| Item | Where | State |
|---|---|---|
| **Turntable** (belt corner tong) v03-v07 | Art 3D handoff §3; board card `of-art3d-turntable-v07` | v07 GM APPROVED. Director: **after M1**. Files frozen. |
| **Lore of the Engine** / World Book (ch 1-9, Master, Ancients, rites) | GM handoff | Kept as written; GM owns story. |
| **Emblem of the carving stone**: rite icons S1 riveted square (UI, v02 masters) + Emblem G4 (solid hub, short arcs; Art) | UI handoff §3; Art 2D handoff; board `of-ui-rite-icons-r2`, `of-art-emblem-g-check-v01` | DECIDED |
| **Engine ruin v05** (70° iso) | Art 2D handoff; board `of-art-ruin-v05` | Director: **"Use it in M1"**; likes 70° iso, maybe for the main game. |
| Engine v03b Open Bore (M1 engine) on grey box v07 | Art 2D handoff | Locked at home (baaa943). |
| Belt pieces, belt levels, logistics mock-up, Inserter options | Art 3D handoff §3 | GM-approved or proposed; picks open. |
| Hoist + Gantry v01 | Art 3D handoff §3 | PARKED (brief 11 C12). |
| Knocker | `reports/art/tripo/` + lessons in Art 3D handoff | **CLOSED: the director builds it from zero.** Leave files untouched. |
| D1 Cast plate UI look, PS2 rules, H2 stencils | UI handoff §3 | DECIDED |
| Sound listening page v15 | https://claude.ai/artifact/5YSVxXiicYh5otRZvScrGD | Published |

## 3. Board and office reports
- Board: https://claude.ai/artifact/LdcRf1xnKvyu2zdR6QZaL6 (at its 256 MiB limit). Every card, answer and note is copied to `office-board/history/` (README = one table of all 90 decisions), commit cf75ca4c on office/lead.
- `reports/Office Lead - Road map check 2026-12-04.md` (33ca8292).
- `reports/Office Lead - Brief 10-11 answer 2026-12-04.md` (0ffb01e4): every brief 10/11 fix with its commit.

## 4. Open items for home
1. Board cards still pending: Turntable v07 (after M1), M1 building names (Smelter line removed), Engine v03 "Tall God" (revise), terraces v02 (bigger).
2. GM's question: the engine towers, 31 m (lore) vs 19.5 m (grey box v07). Home locked 19.5 m; GM should align lore when it restarts.
3. UI C10: hotbar is 10 kinds, not 11 (Smelter cut).
4. Grey boxes are not in `GrandEngine/Assets/` yet: the Coder imports them.

## 5. Office from now
- Only the Coder works in the office. The Coder was stood down by home earlier; the office needs a Coder task list from home.
- Mail stays the channel. When the road map or context is missing, ask home; real director decisions still go to the director.

World rules check: this is an index; each department handoff has its own World rules check line.
