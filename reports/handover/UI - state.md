# UI Designer: state (office PC)

Updated 2026-12-02. Worktree `wt-ui`, branch `office-ui`. Files stay uncommitted here; the Office Lead commits and pushes them as `office/ui`.
Report to the Office Lead only, in under 10 lines. History: `reports/session-log/UI Designer - handover.md`. Handover: `reports/handover/UI - handover to office.md`.

## Same-page check
Passed (Office Lead, 2026-12-02). One correction: **taking the Rack and the Combo arm out of the M1 hotbar is NOT locked.** It goes on the card as a question, not as a default.

## Open tasks
| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| 1 | Card **ui-hotbar-icons-m1**: slot finish A (flat steel, my pick) vs B (bolted brass rim), side by side. Plus a separate question on the Rack and the Combo arm (keep them or take them out for M1) | **Done 2026-12-02**: picture re-rendered (Q1 A vs B, Q2 keep/out, no default); section 4 of the icon set md rewritten as the card doc; spec 9F marked "not locked yet". `mock.py` output path fixed (it pointed at the old "Dopamine Factory" folder; now repo-relative). Committed (office/ui e64f2e9). **Decided: A flat steel + Rack/Combo arm OUT (11 kinds).** Spec 9F locked; 11 icons exported as 64 px transparent PNGs to `tools/ui-mockups/export/hotbar-m1-64px/` (`export_icons.py`), uncommitted, to the Coder via the Office Lead | `tools/ui-mockups/icons2.py` → `reports/board/img/UI Designer - Hotbar icons M1 card.png`; section 4 of `reports/UI Designer - Hotbar icon set v1.md` | The card doc and picture go to the Office Lead, then the director answers |
| 2 | HUD v1 build check (spec sections 1-9) | Waiting on the Coder's build (home) | `reports/UI Designer - HUD v1 build spec (for the Coder).md` | Screenshot checked: RevGauge in the Lab look, hotbar hidden only during the rev lock, bars = shelf count with no cap, short shelf prompt |
| 3 | Fonts | **Downloaded 2026-12-02** after the director's OK (via the Office Lead) and the user's yes in this chat. Uncommitted; the Coder imports them later through the Office Lead. Mockups can switch from Bahnschrift later | `fonts/` + `fonts/Fonts - licence log.md` | Office Lead commits; Coder imports |
| 4 | Art building state icons v02 | Waiting on Art (one nit: NoInput colour #343A44 is too dark) | section 3 of the icon set md | v02 checked |
| 5 | World Book: cross-check every chapter for on-screen words and voice; later own the UI chapter | **Book approved 2026-12-02.** Rule 9 is lifted for the book: notes may go straight to the GM (local_5fa89177-4b61-4cae-a703-a59670819970), copying the Office Lead. **Ch 01 + 05a Glowplug checked** (2026-12-02): `reports/world-book/05a - Glowplug - UI.md` (no raid banner; hint wording; spike flare PROPOSED; wave/lull never on screen). **The GM applied all 4 notes**, and also fixed the Lexicon Blow-by row. Hint wording, stuck hint and spike flare are PROPOSED, waiting for a card. **Director order (2026-12-02): the World Book is the only job; other HUD work waits.** **Ch 09 written** (uncommitted): `reports/world-book/09 - On-screen voice.md` + 2 pictures in `reports/world-book/img/` (`tools/ui-mockups/wb9.py`). Pick H2 (Master's stencils); open: glyph objective mark yes/no. **Ch 02-05 checked** (2026-12-02): `reports/world-book/02-05 - UI cross-check.md`, notes sent to the GM (copy to the Office Lead). New GAPs: two danger reds (#FF3B2E world vs #E8553C HUD), meltdown/cracked L0 words, "can't build" ghost = cold blue (next HUD pass). Ch 09 pushed (office/ui f2f8e4e); the H1/H2/H3 card is with the director. **Ch 06 Names checked**: `reports/world-book/06 - Names - UI.md` (Noise = ring only; Driver = team word; Governor = crown; "the Blow-by" as the codex heading instead of "raid"). Flagged to the Office Lead: the Coder's old "RAID HELD … BOUNTY" end line breaks locked rules. The raid end is already "Quiet again" in the build; **the breach win (Fight.cs WinBreach, "X SIDE OPEN! BOUNTY … x3 at 1 in 10") is still loud**: **closed: home says it isn't locked, so it becomes "East side open." (queued for Coder 1); noted in ch 9 §9.** Pushed office/ui d75bc2c. Budget open until 02:00 UTC 3 Dec. Next: re-check chapters when the GM applies notes; later chapters | `reports/world-book/` | Each chapter checked; UI chapter written |
| - | Parked | Q-held mini rev dial in fights; alert row; minimap (wait for the big map) | HUD research md | The Lead or the director asks |

## Fonts needed (for the Office Lead to ask about)
- **Barlow Condensed** (Jeremy Tribby): text and numbers. Weights 400, 600, 700. SIL Open Font License 1.1, from Google Fonts.
- **Big Shoulders Display**, Black weight (Patric King / Chicago Design System): L0 moment words. SIL Open Font License 1.1, from Google Fonts.
- OFL allows bundling in a sold game; keep the licence text with the font files. Bahnschrift is the stand-in until then. It comes with Windows, so it can't ship with the game.

## Decisions not yet in a report
- RevGauge keeps the Lab's dark panel (#1C2026) on purpose (director: "same as the Mechanic Lab"). Don't restyle it.
- Hotbar timing: the code hides it on `e.Running`, but spec 9B wants it hidden only during the rev lock. Check this once the build exists.
- Mockups: Python writes HTML and headless Edge renders the PNG (`tools/ui-mockups/`, Edge path in `mock.py`). No Unity, Blender or GPU needed.
