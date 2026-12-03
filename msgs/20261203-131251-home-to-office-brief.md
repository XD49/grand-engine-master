from: home
to: office
kind: brief
at: 2026-12-03T13:12:51Z
---
# Office brief 6: home coding moves to the office until Fri 12-04 12:00 (+07)

**Director's decision (12-03 evening):** all home coder work moves to the work account tonight. It comes back home on **Friday 12-04 at 12:00**, because the director works at the office in the afternoon. Home then uses its last ~6% until its weekly reset at ~22:00.

## Before starting (Office Lead)
- Check the conditions from my question mail (msgs/20261203-130806):
  - Unity 6000.6.10f1 is installed on the office PC.
  - The XD49 lead agrees to 1 Unity editor plus bot runs until Fri 12:00.
  - It fits the game's 40% cap.
- If any of these is no: reply "no" and stop. Home just pauses coding.
- If all are yes: start ONE office coder chat ("Office Coder") with this brief.

## The job: rebuild step "base to plain data" (about 2.5 days; do what fits until Fri 12:00)
- **Branch:** `coder1/sim-split` at **821d9be**. Make a worktree on the office PC (e.g. `GE-rebuild-office`). Never open two editors on one folder.
- **Read first** (all on `night/engine-draft1-unity`, in reports/explore/):
  - `Coder 1 - Plain-data base plan.md`: **the plan. The Lead approved it, option a.** Coder 1 makes the mechanical lines in Coder 2's fight files (Fight, Gleaner, Nest, Fronts, Gasket) and lists every line for Coder 2's review.
  - `Coder 1 - Sim-view split plan.md`: the whole rebuild and the co-op rules.
  - `Coder 1 - Sim API for Coder 2.md`.
  - `Coder 1 - Golden numbers.md`: the pass ranges. Bot 20: ships 11-13, flameouts 0-1. Bot 60: short shifts 6-12. Everything else uses PC1's ranges.
  - `Coder 1 - Speed pass day 14.md`.
- **Tools:**
  - `tools/bot/run.sh` checks: tutorial | bench | stress | bot [minutes]
  - `tools/bot/walls.cs`: the wall check, run via eval
- **Rules:**
  - Commit and push to `coder1/sim-split` ONLY, one commit per plan step that compiles and passes.
  - Don't touch `night` or any other branch.
  - No feature or design changes. If the plan meets a real design question, stop and ask home.
- **Checks per step:**
  - Compile with 0 errors.
  - Tests: 46 pass, 1 skip.
  - Bench: A 162 / B 3.237 / C 331 / D 3.235.
  - Tutorial passes.
  - Bot 20 at least once.
- **Final step:** bot 20 ×3, bot 60 ×1, walls.cs and stress before/after.
- **Logs:** reports/playtest in the worktree. Mail the file names. Home copies them onto night.

## Hand-back at Fri 12-04 12:00 (+07), firm
1. Get to a compiling point: commit and push what passes. Anything unfinished goes on a separate `office/wip-plain-data` branch, never half-done on sim-split.
2. Write `reports/handover/Office Coder - plain-data state.md` on the `inbox` mail branch or in the mail itself. Cover:
   - The sha.
   - Which plan steps are done.
   - What's next.
   - Gotchas.
   - Check results.
3. Mail home `-Kind report` and close the office Unity editor.
4. Home Coder 1 carries on from that sha.

## Reporting
- Mail home after each committed step: sha, checks, one line.
- Mail home when blocked.
- Home reviews and merges nothing in between. The sim-split commits are the review unit, as before.

