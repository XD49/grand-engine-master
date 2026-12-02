# UI Designer: state (office PC)

Updated 2026-12-02. Worktree `wt-ui`, branch `office-ui`. Files stay uncommitted here; the Office Lead commits and pushes them as `office/ui`.
Report to the Office Lead only, in under 10 lines. History: `reports/session-log/UI Designer - handover.md`. Handover: `reports/handover/UI - handover to office.md`.

## Same-page check
Passed (Office Lead, 2026-12-02). One correction: **taking the Rack and the Combo arm out of the M1 hotbar is NOT locked.** It goes on the card as a question, not as a default.

## Open tasks
| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| 1 | Card **ui-hotbar-icons-m1**: slot finish A (flat steel, my pick) vs B (bolted brass rim), side by side. Plus a separate question on the Rack and the Combo arm (keep them or take them out for M1) | **Done 2026-12-02**: picture re-rendered (Q1 A vs B, Q2 keep/out, no default); section 4 of the icon set md rewritten as the card doc; spec 9F marked "not locked yet". `mock.py` output path fixed (it pointed at the old "Dopamine Factory" folder; now repo-relative). Sent to the Office Lead; waiting on the director | `tools/ui-mockups/icons2.py` → `reports/board/img/UI Designer - Hotbar icons M1 card.png`; section 4 of `reports/UI Designer - Hotbar icon set v1.md` | The card doc and picture go to the Office Lead, then the director answers |
| 2 | HUD v1 build check (spec sections 1-9) | Waiting on the Coder's build (home) | `reports/UI Designer - HUD v1 build spec (for the Coder).md` | Screenshot checked: RevGauge in the Lab look, hotbar hidden only during the rev lock, bars = shelf count with no cap, short shelf prompt |
| 3 | Fonts | **Don't download** (Office Lead). Send the list and licences; the Office Lead asks the director | none | Director's answer |
| 4 | Art building state icons v02 | Waiting on Art (one nit: NoInput colour #343A44 is too dark) | section 3 of the icon set md | v02 checked |
| 5 | World Book UI chapter (on-screen voice, words, icons) | Waiting for the director to approve the book plan | `reports/world-book/` (later) | Plan approved |
| - | Parked | Q-held mini rev dial in fights; alert row; minimap (wait for the big map) | HUD research md | The Lead or the director asks |

## Fonts needed (for the Office Lead to ask about)
- **Barlow Condensed** (Jeremy Tribby): text and numbers. Weights 400, 600, 700. SIL Open Font License 1.1, from Google Fonts.
- **Big Shoulders Display**, Black weight (Patric King / Chicago Design System): L0 moment words. SIL Open Font License 1.1, from Google Fonts.
- OFL allows bundling in a sold game; keep the licence text with the font files. Bahnschrift is the stand-in until then. It comes with Windows, so it can't ship with the game.

## Decisions not yet in a report
- RevGauge keeps the Lab's dark panel (#1C2026) on purpose (director: "same as the Mechanic Lab"). Don't restyle it.
- Hotbar timing: the code hides it on `e.Running`, but spec 9B wants it hidden only during the rev lock. Check this once the build exists.
- Mockups: Python writes HTML and headless Edge renders the PNG (`tools/ui-mockups/`, Edge path in `mock.py`). No Unity, Blender or GPU needed.
