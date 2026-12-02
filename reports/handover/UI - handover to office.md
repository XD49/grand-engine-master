# UI Designer: handover to the office PC (2026-12-02)

**Read first:**
- `reports/Team - how we work.md`: the team rules. Rule 9 says report to the Lead only.
- `reports/session-log/UI Designer - handover.md`: the full history of UI work, with every file.
- `reports/Studio - Locked.md` and `reports/Studio - Work list.md`.
- `reports/UI Designer - HUD v1 build spec (for the Coder).md`. **Section 9 overrides older lines.**

**Rules:**
- Don't commit, push or switch branches. The Lead commits.
- Edit only UI Designer files and `tools/ui-mockups/`.
- Update the `ui` line in `reports/board/status.json` every turn.
- Words on screen follow the GM's Lexicon: no casino words and no wave text.
- Red is for danger only. Never use red in hotbar icons.

## 1. Open UI tasks

| Task | Status | Files | Done when |
|---|---|---|---|
| Card **ui-hotbar-icons-m1** (board v105) | **Waiting on the director.** The card asks for slot finish A, flat steel (recommended), or B, bolted brass-rim plates. Its summary says the Rack and the Combo arm leave the M1 hotbar (9F). | `reports/board/img/UI Designer - Hotbar icons M1 card.png` (made by `tools/ui-mockups/icons2.py`); section 4 of `reports/UI Designer - Hotbar icon set v1.md` | The director answers. Then: if A, the Lead tells the Coder to export the drafts as 64 px PNGs; if B, redo the slot style in the spec (section 1). Art redraws the icons in the PS2 look later. If the director objects to 9F, put the two icons back. |
| HUD v1 spec, **section 9** (fixes for the rev gauge, no card hand, P2 shelf, trays A) | Written and committed (18e0d24). Coder 1 builds it. | the build spec above, sections 9A to 9F | Coder 1 builds it. Then check a screenshot against the spec: RevGauge in the Lab look, the hotbar hidden only during the rev lock, the bars row = shelf count with no cap, the short shelf prompt, and no Rack or Combo arm. |
| Building state icons (5) | Art v01 is OK for HUD v1. One nit for v02: the NoInput colour #343A44. | section 3 of the icon set md | Art's v02 arrives (through the Lead), and the Coder hooks them up with a 1.5 s grace. |
| Pulpit lever box (dial = **heat**) | Art v01 is OK. The deck placement is solved (LD v06b). | `reports/UI Designer - Pulpit instruments.md` (its 560 px burn dial is superseded by RevGauge) | Nothing to do unless Art or the LD changes the box. |
| Parked | The Q-held mini rev dial in fights (proposal 5) is not locked. The alert row and the minimap wait for the big map. | `reports/UI Designer - HUD research (Factorio, Helldivers, PS2).md` | Only if the Lead or the director asks. |

## 2. Numbers and decisions not yet in a report
- **The rev gauge breaks the palette on purpose.** `RevGauge.cs` keeps the Lab's dark panel (#1C2026) and the Lab's colours, because the director asked for the Lab look. Don't restyle it unless the director asks.
- **Hotbar timing:** the code hides the hotbar on `e.Running`. Spec 9B wants it hidden only during the rev lock (`RevGauge.Shown`). If those two are the same span, there is nothing to change. Check this once the Coder replies.
- **Fonts:** Art picked Barlow Condensed and Big Shoulders Display, but neither is downloaded. Ask the Lead or the director before you download them. Bahnschrift is the stand-in.

## 3. What stays on the home PC
- **Nothing in UI needs Unity or Blender.** The mockups are Python scripts that write HTML, and headless Edge renders it to PNG in `reports/board/img/`. Run `python <script>.py` from `tools/ui-mockups/`; the Edge path is in `mock.py`.
- **Unity and the editor belong to the Coder.** UI sends specs through the Lead.
- **Board cards live in an Artifact database** that the Lead manages on the home PC. UI only supplies the doc and the pictures.
