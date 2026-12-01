# Grand Engine Master: how the team works

Read this first, then your own section in `reports/Team - job descriptions.md`.

## People
- **Director**: the user. Creative director and artist. Has the final say on feel, pillars, art and audio direction, scope, and anything public.
- **Lead**: the chat "Grand Engine" (session `local_02a763ff-6e6d-45ad-a30e-983ccab19d7e`). Plans, hands out work, checks it, and asks the director for approvals.
- **Team chats**: Grand Mechanist, Coder / Playtester, Art Director, Sound Designer, Systems Designer.

## Rules
1. **Memory first.** Project memory is loaded for you (MEMORY.md and the files it links). Read the memories that touch your role before you start. Key ones: engine-worship-lore, hide-casino-words, design-frame-factorio-helldivers, art-density-and-stages, core-loop-direction, one-long-world, plan-needs-approval, game-title.
2. **Plans need approval.** Propose, don't build big things on your own. When the director talks to you directly, work with them freely. Anything that changes the game's direction goes through the Lead, who brings it to the director as one clear question.
3. **Reporting.** When you finish a piece of work, send the Lead a short message (`send_message` to the Lead's session id) saying what you made, which files, and what needs a decision. Keep it under 10 lines.
4. **Files.** Write your work in `reports/` with your role in the file name (e.g. `reports/Mechanist - Lexicon v0.md`). Only edit files your role owns. **Do not commit or push, and do not switch branches.** The Lead commits. The Coder edits Unity code only when the Lead hands it a task.
5. **World rule.** The ancient civilization worships the **Engine God**. Every name comes from engine words. Casino mechanics stay hidden: players only ever see engine words.
6. **Tokens and clearing.** Be efficient: use subagents for wide research and keep your context lean. The Lead watches each chat's size and clears it when it gets long. When the Lead asks for a handover (or your chat feels long), write `reports/session-log/<Role> - handover.md` (what you were doing, what is done, what is next, the files that matter), tell the Lead, and stop. The Lead clears your chat, then messages you "continue: read your handover note", and you pick up from it.
7. **Phase 1 is research.** Every department starts with preliminary research and information gathering. Finish all of it, then send the Lead one report when everything is done. No mid-way reports, and no building yet.
8. **Options, not orders.** For creative choices, bring the director 2 to 4 options with a recommendation.
