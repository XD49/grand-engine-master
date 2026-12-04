# Office Lead: final handover to the home Grand Engine lead (2026-12-04)

From 22:00 tonight (token reset) the home lead is the main lead again, and all office Grand Engine work goes back to home. This file is the top page. Details:
- `reports/Office Lead - Handoff to home 2026-12-04.md` (office/lead 027fc32c) indexes the six department handoffs. Each covers everything since 12-02, including the non-M1 work done with the director.
- `office-board/history/README.md` holds every board card and answer (90 decisions).

## 1. Who did what (12-02 to 12-04)
| Seat | Did | State now |
|---|---|---|
| Office Lead | Ran the board, routed reviews, road map check (33ca8292), brief 10-11 answer (0ffb01e4), handoff index | Handing back at 22:00 |
| GM | World Book / engine lore, names, GM review of all Art | Handed back: office/gm dd9903e1. Idle |
| Art Director (2D) | Engine designs (v03b Open Bore = M1 engine), ruin v05, emblems, raider designs | Handed back: office/art f248808b. Idle |
| Art 3D | M1 grey boxes x10 + Wall v3, Siphon/Glowplug rigs, Turntable v03-v07 | Handed back: office/art c51b8973. Idle |
| Systems | M1 pack v01, world-rule fixes (brief 10/11) | Handed back: office/systems a645a6a4. Idle |
| Sound | M1 swap list, listening page v15 | Handed back: **office-sound** 96eaebc0. Idle |
| UI | D1 Cast plate look, HUD v1 spec, rite icons | Handed back: office/ui a38bef1d (written by the OL) |
| Coder | Briefs 12 / 12b / 12c on `coder1/m1-greybox` (below) | Working until 22:00, then the state note |

## 2. Coder: briefs 12, 12b and 12c
| Step | Commit | Work |
|---|---|---|
| Item 1 | office/merge-trial 51156f2 | Trial merge of sim-split into night: no conflicts (night not pushed) |
| Item 2 | coder1/third-person 34777f4 | Third person part 2, accepted |
| Item 3 | be213e70 | M1 grey boxes + Wall v3 in game (view-only), accepted |
| 6 | 11ada7f4 | Q3-Q5 + Q8 (hotkeys to Build, Esc clears ghost, tutorial line, Gasket-row Plinth) |
| 7 | adec6479 | Siphon + Glowplug stage-0 rigs on raider views |
| 8 | e000dad2 | M1 sound swap list |
| 9 | fbb0f8d2 | Code shapes collider-only where an Art model exists (accepted) |
| 10 | 1bd0a814 | HUD v1 gap check, decided gaps built (accepted) |
| 12 | 48c60ec8 | Raider sound hooks |
| 13 | 5029cc35 | M1 bot suite M1-T + M1-R, 4 seeds each, report only |
| 14 | running | Raider ladder B behind a knob (default OFF): ON vs OFF fight checks |
| 11 | by 22:00 | Closing checks + state note (the Coder mails its sha) |

Coder next (home decides): merge `coder1/m1-greybox` after the closing checks. Known issue: the Splitter filter and Forge rack side show swapped until Art 3D mirrors X in Blender and re-exports (Q7).

## 3. Open for home
1. GM: tower height in the lore is 31 m, but grey box v07 is locked at 19.5 m. Align the lore.
2. UI: the hotbar has 10 kinds, not 11 (the Smelter is cut).
3. Art 3D: mirror X and re-export the Splitter and Forge (Q7).
4. Hoist + Gantry: parked (brief 11 C12).
5. Knocker: closed. The director builds it from zero. Leave its files untouched.

## 4. Waiting on Tanskul (board cards they asked for)
- Turntable v07 (GM approved). Tanskul said "after M1".
- M1 building names (the Smelter line is removed).
- Engine v03 "Tall God": revise. Stepped terraces v02: "make it bigger".
- Art picks still open: logistics mock-up A/B/C, Inserter option, engine grey box v05-v07 (flywheel / crown).

Board: https://claude.ai/artifact/LdcRf1xnKvyu2zdR6QZaL6 (at the 256 MiB size limit; remove old images before adding new ones).

## 5. Lesson
The office drifted ahead of M1: about half of the 12-01 to 12-03 design work was parked, the Knocker 3D work was lost, and there were about 10 world-rule breaks (now fixed). If an office team starts again, set the working rules first:
- work only from home's M1 NOW list;
- every doc needs a World rules check line;
- departments report only to their lead;
- when the road map, plan or context is missing or unclear, the lead asks the home lead (not Tanskul); real director decisions still go to Tanskul.
