# Team working plan v2 (Lead, 2026-12-01). Waiting on the director's yes

The director's feedback: departments finish their part of the milestone, then keep working on their own. The milestone waits for them; nobody waits for the milestone.

## The best move now: 2 answers from you unblock everyone
1. **God name (hm-god-name):** "The Grand Engine is the god, you are its Master." GM agrees and suggests:
   - The whole world is the Grand Engine, stalled long ago.
   - The machine in your base is its small starting engine, working name **"the Waking Engine"**. Real giant engines were started by a small "pony engine", so the base machine is never called the Grand Engine.
   - Edge zone **The Last Exhaust** = the god's final exhaust before it stalled.
   - "Great Flywheel" becomes a sacred part, not the god.
2. **Engine pick (eng-relic-option):** GM and Art both say **2, Flywheel Throne**. On a stalled giant engine, you turn it over by hand with a bar in the flywheel rim, and that is the Master's first act. Option 1 is the safe fallback.

With those 2 answers, the Coder can start building and everyone has locked names.

## Milestone 1, "The Waking Engine": a small playable slice
Each department has a **Milestone task** (feeds the slice, done first) and a **Free lane** (its own list, worked whenever the milestone task is done or blocked). Free-lane work never waits on you. It comes to the board as cards only when it needs a decision.

| Department | Milestone task (first) | Free lane (after, or while blocked) |
|---|---|---|
| Grand Mechanist | Lore 1-pager for the Grand Engine and Waking Engine; names for the relic's parts; Lexicon update | Lore Bible chapters, tech names, enemy names |
| Art Director | Final stage-0 grey box of the chosen relic; culture and palette **mockups** (redo) | Enemy and building grey boxes, texture tests, style sheet |
| Systems | Numbers for the slice: crank rhythm, stall, first raid timing (the rising split is decided) | Tech tree pacing, raid scaling, economy sheet |
| Sound | 5 prototype sounds: crank, engine idle and rev, stall, raid alarm | Sound list, music sketches, license log |
| Coder | Build the chosen relic in Unity: collider fix, x-ray, renames; then a test build | Bug fixes, tools, playtest checklist, tests |
| Lead | Card order, locked list, notes to the departments, commits | Board phase 1 |

## How we stay together while working apart
1. **Locked list** `reports/Studio - Locked.md`: every decision with its date and the departments it affects. Every department reads it before a task and uses only locked names or ones marked draft.
2. **Notes to the departments:** after each batch of answers, the Lead tells each affected department what changed for them.
3. **Joint tasks have one owner:** the engine is GM + Art; the feel of rev and shift is Systems + Sound + Coder. Helpers send their input to the owner through the Lead.
4. **Status line:** each department ends a turn with one line in `reports/board/status.json`: milestone / free lane / blocked by. The Lead shows it at the top of the board.
5. **Board order:** cards that block other work go on top, marked **Answer first**. Free-lane cards are marked **When you have time**.
6. **Pictures rule:** a card about looks needs pictures, or the Lead sends it back.
7. **Milestone check:** when all milestone tasks are in, the Coder makes a build and you play it. Your playtest notes start Milestone 2.

## What I do once you say yes
- Write the locked list.
- Re-order the board.
- Send each department its milestone task, free lane and the new rules (also added to `reports/Team - how we work.md`).
- Build the status strip and locked log on the board.
