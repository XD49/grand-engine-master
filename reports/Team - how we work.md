# Grand Engine Master: how the team works

Read this first, then your own section in `reports/Team - job descriptions.md`.

## People
- **Director**: the user. Creative director and artist. Has the final say on feel, pillars, art and audio direction, scope, and anything public.
- **Lead**: the chat "Grand Engine" (session `local_02a763ff-6e6d-45ad-a30e-983ccab19d7e`). Plans, hands out work, checks it, and asks the director for approvals.
- **Team chats**: Grand Mechanist, Coder / Playtester, Art Director, Sound Designer, Systems Designer, Level Designer (from 2026-12-02), UI Designer (from 2026-12-02).

## Rules
1. **Memory first.** Project memory is loaded for you (MEMORY.md and the files it links). Read the memories that touch your role before you start. Key ones: engine-worship-lore, hide-casino-words, design-frame-factorio-helldivers, art-density-and-stages, core-loop-direction, one-long-world, plan-needs-approval, game-title.
2. **Plans need approval.** Propose, don't build big things on your own. When the director talks to you directly, work with them freely. Anything that changes the game's direction goes through the Lead, who brings it to the director as one clear question.
3. **Reporting.** When you finish a piece of work, send the Lead a short message (`send_message` to the Lead's session id) saying what you made, which files, and what needs a decision. Keep it under 10 lines.
4. **Files.** Write your work in `reports/` with your role in the file name (e.g. `reports/Mechanist - Lexicon v0.md`). Only edit files your role owns. **Do not commit or push, and do not switch branches.** The Lead commits. The Coder edits Unity code only when the Lead hands it a task.
5. **World rule.** The ancient civilization worships the **Engine God**. Every name comes from engine words. Casino mechanics stay hidden: players only ever see engine words.
6. **Tokens and clearing.** Be efficient: use subagents for wide research and keep your context lean. The Lead watches each chat's size and clears it when it gets long. When the Lead asks for a handover (or your chat feels long), write `reports/session-log/<Role> - handover.md` (what you were doing, what is done, what is next, the files that matter), tell the Lead, and stop. The Lead clears your chat, then messages you "continue: read your handover note", and you pick up from it.
7. **Phase 1 research is done** (2026-12-01). We are now in **Milestone 1** (see below).
8. **Options, not orders.** For creative choices, bring the director 2 to 4 options with a recommendation.
9. **No cross-department talk by default** (director, 2026-12-02; it eats tokens). Do your own task and report to the Lead only. Don't message other departments, and don't ask for or run multi-department reviews. Two exceptions: the director asks for it, or the design changes gameplay a lot (like the engine). The Lead decides which case it is. Plain hand-offs (e.g. Art's file → the Coder imports it) go through the Lead.
10. **English only** (director, 2026-12-05, every Claude on every account). The director may type or dictate in Thai. Understand it, but always answer in English, never in Thai.

## Milestone 1: First Playable Loop (from 2026-12-01)
The goal is a polished loop that is fun to play: build the factory, feed the engine, defend the base from raids in third person, repair, upgrade, repeat. The full plan is in `reports/Lead - Team working plan.md`.
9. **Loop work first.** Work on your own list only when your loop work is done or blocked. Free-lane work never jumps ahead of the loop.
10. **Foundation rules can come anytime.** Questions that set rules for the whole game can go to the board at any time, marked `Rule:` in the title, because they hold for the rest of the project. Examples: pixels or vertices per metre, LODs, texture sizes, palette and readability, sound loudness, formats and licences, naming style, folder layout. Once locked, everyone follows them.
11. **One shared list, so nobody does work twice.** Before starting any task, read `reports/Studio - Locked.md` (what's decided) and `reports/Studio - Work list.md` (who is doing what).
    - If your task isn't on the work list, ask the Lead to add it before you start. Never start a task another department already owns.
    - If you need something from another department, ask the Lead; don't build your own version.
12. **Status line.** At the end of each turn, update your line in `reports/board/status.json` with what you're working on, what you're waiting on, and what you're blocked by.
13. **Pictures on cards.** A card about how something looks or sounds must show it: mockups, renders, swatches, or clips.
14. **Lock, then build** (director, 2026-12-01). A design goes card → the director's yes → `Studio - Locked.md` → build → playtest. The Coder builds only from locked rows; if a design is still open, the Coder works on another track. Small bug fixes that change no design can go in with the director's OK.
15. **Tracks** (in this order): 1 first 10 minutes, 2 the engine, 3 fight feel. Work on your track's tasks first. Parked until the loop is fun: God Engine reveal details, sky/night/flashlight, land before/after, lore names not on screen, music. No new cards on parked items unless the director asks.
16. **At most 5 "answer first" cards** on the board at a time. The Lead chooses which.
17. **3D comes from the Level Designer and Art, never from code** (director, 2026-12-02). Every visible layout piece (engine faces, trays, stairs, walls, the Gasket, build markers), even a stage 0 grey box, is modelled in Blender by the Level Designer (layout) or Art, because they agreed the shape with the director. The Coder imports their FBX from `GrandEngine/Assets/_Game/Art/Layout/` and owns only logic and colliders; a code box is allowed only as a logged PLACEHOLDER until the model arrives. **Before a model goes on a card,** Systems checks it against the mechanic (belts, inserters, reach, hand feeding, bot routes) with a quick read from the GM and Art.

## Questions for the director go through your Lead (12-04, the director's 'Yes' to the PA ~17:15)
- Don't ask the director in your own chat. Send the question to your Lead (home or office): the choice, the options, your pick, the deadline.
- The Lead sends it to the PA, the PA brings one list to the director, and the answer comes back PA -> Lead -> you as a relayed yes (his exact words + the time). Act on it as his word, for internal work.
- Outside actions still need his own yes: money or paid credits beyond budget, deleting, settings, passwords.
