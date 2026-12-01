# UI Designer: chained shifts feedback

UI Designer, 2026-12-02. This responds to the director's lock **"No pause after a shift (A)"** (`Studio - Locked.md`).
- The gas works again straight after a shift.
- Heat eases over the 0.6 s spool in the background.
- So a good player can shift about **once a second**.

The burn HUD in v1 was timed for slower shifts. This report re-times it so that chained shifts still read clearly.

Picture: `reports/board/img/UI Designer - Chained shifts feedback.png`
- Four instrument frames, from 0 to 1.75 s.
- A timeline lane for each feedback piece.
- Today's pile-up for comparison.

Script: `tools/ui-mockups/chain.py`.

## The problem today
Each shift sets `pop` / `popSub` (`HudBurn.cs:62–69`), which show for **1.6 s** with a sentence underneath. At one shift a second, the next shift lands while the last pop is still on screen. The words pile up, and the sentence never gets read. `ShiftPop` (fades at 1.2/s) and `StepPop` (2.5/s) are fine for this.

## Rules (all at 1080p, × s)
1. **The rule that matters most: each shift's feedback ends before the next shift can land.** The longest per-shift piece is 0.45 s.
2. **The newest shift wins.** A new shift cuts every per-shift effect from the last one and restarts it. Nothing queues or stacks.
3. **Never cover the needle or the shift window.** The player starts revving again at once.
   - The grade tag sits in a fixed slot above the shift lights.
   - The gold ring sits outside the arc.
4. **Grade tag:** SHORT, CLEAN, PERFECT or OVER-REV, at L2 size (34–46 px).

   | Phase | Time |
   |---|---|
   | In | 0.06 s |
   | Hold | 0.25 s |
   | Out | 0.14 s |
   | **Total** | **0.45 s** |

   Colours: gold for perfect, bone for clean, steel_hi for short or over.
5. **Ratio:** the number rolls up to its new value over 0.25 s and pops to 1.12× for 0.12 s. If a new shift lands during the roll, snap to the current value and roll again.
6. **Firing-order dots (Art fix 3):** a 4-dot row in 1-3-4-2 order replaces the 9-tag shift log (`HudBurn.cs:257–274`).
   - Each shift lights one dot in its grade colour.
   - After the 4th dot the row empties and starts again, so the rhythm can be felt.
   - A short or over-rev shift (which breaks Rhythm) empties the row.
7. **Gold ring:** perfect shifts only, 0.3 s.
8. **Shift lights** always follow the live revs. They do not hold after a shift, because the gas is live again.
9. **Shake:** 0.08 per perfect shift and 0 for a clean shift. Good shifts together are capped at 0.15 per second. In v1 it was 0.12 for clean and 0.2 for perfect, which adds up when shifts chain. No flash per shift.
   - The kick at the start of every shift (`EngineCore.cs:569`, `Kick(0.2f)`) goes too, or it adds up the same way.
   - **A MISS stays big (Systems' condition).**
     - A MISS is a short shift or an over-rev.
     - It keeps today's over-rev kick, `0.35 + 0.04 × Pushes`, and the red fire burst (`EngineCore.cs:770`).
     - A short shift now gets the same kick and burst (today it is `Kick(0.05f)` with no burst, `EngineCore.cs:769`).
     - A MISS is **not** counted against the 0.15 per second cap.
     - So a bad shift always reads clearly, even in a fast chain.
10. **Words above L2:** only on a Rhythm tier-up (an L0 word, 1.0 s) or RHYTHM BROKEN (in the grade-tag slot, steel_hi, 0.6 s).
    - At most one L0 word per 2 s; a bigger one replaces it.
    - The `popSub` sentences become one-time hints shown under the objective.
11. **Sound:** a sound for each grade is Sound's call. A chain may want rising pitch; that is for the Lead to raise with Sound if wanted.

## What this changes from v1
- Moments list v1, clean shift: shake 0.12 → 0. Perfect shift: 0.2 → 0.08, with the cap. Short shift: 0.05 → the big MISS kick and red burst, the same as an over-rev.
- Shift word 0.6 s → 0.45 s.
- The shift log becomes the dot row.

The burn layout is otherwise unchanged. This is for the burn part of the HUD, which the Coder builds after the ui-hud-v1-final card is confirmed.
