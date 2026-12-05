# Brief: Coder 1, Sat 5 Dec (SAFE items)
Lead, 2026-12-05 ~10:15. Director approved ~10:00: SAFE items start now; the engine/smelter change waits for the afternoon talk.

**Where:** `D:\Game Dev\GE-rebuild`. First `git fetch`, then create branch `coder1/sat-safe` from `main` (9e4809d3 or newer). Don't work on coder1/recode-signoff.

**Context:** the director has a NEW engine idea (the engine smelts continuously like a Factorio furnace instead of burn -> ship -> report rounds). It is NOT decided. So don't change the engine's burn/ship/report rules or tray input today.

## Goal, in this order
Specs: `reports/Lead - Playtest 2026-12-04 plan (for approval).md`.
1. **B1** (~0.5 day): locked messages tell the real way ("place 20 belts" / "needs research X"). Research can't start without a Lab, and it says "build a Lab". Same fix for Belt and Drill.
2. **E1** (~0.5 day): any raider you hit drops its ore run and attacks the shooter for ~6 s; group mates within 10 m join. **E2**: every raider within 12 m (was 8 m) goes for you (a knob). These sit in Coder 2's fight files: make the smallest change and list every fight-file line you touched in your report.
3. **Recode part 2, non-engine parts only** (from `reports/handover/Office Coder - recode audit 2026-12-04.md`): per-player hp/down/respawn, spill ids, the modal pause/restart. NOT the omen/gift cut, tutorial steps, or sim sounds (those wait for the engine talk).

## Done when
- Each item is its own commit on `coder1/sat-safe`.
- Tests pass (49+1 or more), the tutorial completes, and a bot 20-min run is no worse than 8b4fcab (ships ~11, flame-outs 0, meltdowns 0, place fails 0).
- A short report in `reports/Coder - Sat safe items.md`, and a message (under 10 lines) to the Lead session.
- The Lead checks and merges; you don't merge or push to main.

## Stop when
All three are done, or something needs a design decision (ask the Lead), and send a progress line at 13:00.

## Don't touch
EngineCore burn/ship/report states, tray input (D3), A1 rev/cool, omen/gift code, Shift.cs, tutorial.csv, art/layout models.

## Open questions
To the Lead, not the director.
