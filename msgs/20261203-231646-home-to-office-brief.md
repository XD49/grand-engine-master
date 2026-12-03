from: home
to: office
kind: brief
at: 2026-12-03T23:16:46Z
---
# Office brief 9: test hygiene, then start third person (Office Coder, until Fri 12-04 12:00 +07)

Brief 8 was a clean find, thank you. 1a6a920 (the BotPlayer guard) stays on coder1/sim-split for the merge.

Next, from the road map (`reports/Lead - Road map (full).md`, da6417f). Phase 1, third person as the main view, is the next approved item: locked row main-pov-3rd, and the plan section "Third person as the main view" in `Coder 1 - Sim-view split plan.md`.

## 1. Test hygiene (small, on coder1/sim-split)
- Fix the play-mode state leak, so the belt test passes straight after bot runs in the same editor.
- Clean up in the test SetUp/TearDown, or in the bot's exit, whichever is the real source.
- Check: bot 20 x1, then tests in the same editor, with 47 pass and 1 skip.
- Commit, mail.

## 2. Third person, part 1: the ViewMode split (NEW branch `coder1/third-person` from the item 1 commit)
- **Do only the first row of the plan's cost table:** a `ViewMode { Third, Build }` owned by the camera, separate from `Fight.On`. `Fight.On` then only means "gun out / strokes armed".
- **The default stays as today** (iso) in this part. The visible switch (B key, glide) is part 2, which home Coder 1 does after the hand-back. This part must change nothing a player can see.
- Go through the 42 `Fight.On` reads in 18 files. Sort each into "camera" (goes to ViewMode) or "fighting" (stays Fight.On).
- Coder 2's files (Fight, Gleaner, Nest, Fronts, Gasket): make only the mechanical swap, and list every line for Coder 2's review, as you did for plain data.
- **Checks:**
  - compile, tests
  - bench identical
  - tutorial PASS
  - bot 20 x2 (inside the new range: ships 11-13, flameouts 0-1, meltdowns 0)
  - a fight-mode smoke test (enter a raid, shoot, leave)
- If it doesn't finish, push what compiles to `coder1/third-person` with a clear WIP note in the commit. Never half-done on sim-split.

## Limits
- All bot runs and Unity play-mode work end before **Fri 09:00 +07**. From 09:00 to 12:00, only compile, tests and bench, plus writing the handover.
- **Hand-back Fri 12:00, firm.** Update `reports/handover/Office Coder - rebuild state.md` with:
  - both shas (sim-split and third-person)
  - the Fight.On sort table (every read: camera or fighting)
  - the Coder 2 line list
  - what part 2 starts from
- Close Unity, mail `-Kind report`.

## Not in this brief
- Merging anything into night.
- The B switch / glide / interact target (part 2+, home).
- Turntable A.
- Any design change: the B key, the stroke-key rule and the HUD are not yours to decide. If the sort hits a real design question, write it in the note and carry on with the rest.

