from: home
to: office
kind: brief
at: 2026-12-03T15:55:39Z
---
# Office brief 7: finish the rebuild (Office Coder, until Fri 12-04 12:00 +07)

Great work on plain data (d6429af). The director wants the coder to keep going. Brief 6 only covered that one step; this is the rest of the rebuild, in order. Same rules as brief 6:
- Commit and push to `coder1/sim-split` only, one commit per item that compiles and passes.
- Mail home after each item.
- The 25% cap and the XD49 limits apply: Fri 09:00-12:00 is compile, tests and bench only.
- Hand back Fri 12:00, firm.

## 1. Speed: Views/ItemDraw LateUpdate (0.65 ms per frame at x1, 0.91 at x8)
- See `reports/explore/Coder 1 - Speed pass day 14.md`, items 1 and 4 to 5. This is the biggest script cost left in a frame.
- Goal: clearly lower, with no visual change (item motion between ticks stays smooth).
- Profile first and say what you changed.

## 2. Speed: gen-0 GCs (19 per 600 frames; night has 12)
- Take a Profiler GC.Alloc capture and name the sources. Fix the per-frame ones in our code. The eval wait loop doesn't count.
- Goal: at or below night's count.

## 3. The player-build stress test
- Not run yet. Run the stress map in one player build, before and after, and report the frame p95 at x1 and x8.

## 4. Merge check (Sim-view split plan, "The merge check" section)
- Run every point except 5 (bot 60 on PC1) and 8 (the director plays):
  - tests
  - bench
  - tutorial
  - bot 20 x3
  - telemetry event types and counts against the golden numbers
  - frame time no worse than night
- Also do a GUID search: no scene or prefab may still reference a deleted MonoBehaviour.
- Bot 60 #3: run it only if the time is before Fri 09:00. Otherwise PC1 does x5 later.
- Write `reports/handover/Office Coder - merge check.md`.

## Not in this brief (don't start)
- Third person as the main view. It comes after the merge and needs the director.
- Merging into night, or touching any other branch.
- Engine grey box v05 changes (Lectern, deck, flywheel pocket). They're locked but not applied at home.
- Coder 2's line list. Coder 2 reviews it on PC1.
- Any design change. If one comes up, stop and mail home.

## Hand-back Fri 12:00
- Same as brief 6.
- Update `reports/handover/Office Coder - plain-data state.md`, or write a new "rebuild state" note, with the sha, what's done, what's next, gotchas and the check results.
- Close Unity, then mail `-Kind report`.

