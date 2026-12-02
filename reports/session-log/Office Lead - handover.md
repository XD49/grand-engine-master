# Office Lead: handover (read this first after a clear)

Updated 2026-12-02 ~15:45 UTC. Full history: `Office Lead - log.md` (same folder). Memory: office-lead-role, office-token-gpu-rule.

## First thing after a clear
1. Start the mail watcher (Bash, run_in_background): `powershell -ExecutionPolicy Bypass -File "D:/Game Dev/Grand Engine Master/grand-engine/tools/studio/inbox-watch.ps1" -Me office -UntilNew`. When it wakes you: `git show origin/inbox:msgs/<name>`, act, start it again.
2. `ListAgents` to see the office sessions.

## Office sessions (Claude Desktop, same machine; message with SendMessage to the id)
| Dept | Session id | Worktree | State |
|---|---|---|---|
| Systems | local_2c4f891c-3607-4a15-80ef-01f06079c27d | wt-systems (office-systems) | check passed; waits for PC1 bot logs |
| Sound | local_6b970644-3e12-4602-8e71-bc6ce139abe4 | wt-sound | check passed; writing state file + plan |
| UI | local_7466d9da-3e53-438a-b1b1-48d20ef21ac1 | wt-ui | check passed; state file + plan (hotbar icons card first) |
| GM | local_5fa89177-4b61-4cae-a703-a59670819970 | wt-gm | check passed; state file + plan (Lexicon catch-up first) |
| Art (2D + 3D) | local_d3c1a941-4b4c-4d24-9b0b-138f557add92 | wt-art | started 15:50Z; same-page check next |
Worktrees are in `D:\Game Dev\Grand Engine Master\`. Departments leave files uncommitted; **I commit and push `office/<dept>`** (brief 5: only a Lead commits). Systems already pushed office/systems up to 78753ea itself, before that rule.

## Rules in force
- Home account first; office = overflow until the home weekly reset (2026-12-04 15:00 UTC), then the departments move back. State files `reports/handover/<Dept> - state.md` must stay current.
- Game ≤ ~40% of the work weekly (director OK). XD49 Studio Lead session comes first: ask it before heavy jobs and ANY GPU use. No Blender/ComfyUI while the director is at the office.
- Every report to the Home Lead carries the work weekly % + reset (get_usage). 22% at 15:45 UTC, resets 2026-12-03 02:00 UTC.
- I can only START sessions on the director's own words; otherwise propose cards (max 3 per turn).

## DIRECTOR ORDER 2026-12-02 ~16:00Z
- Everyone works on the World Book only (GM lore, Art look + Blender/ComfyUI workflow, Sound, UI, Systems cross-check + ch 10). Everything else paused.

## Waiting on the director
- Art card: propose now? (brief 5 change: Art does 2D and 3D at the office).
- Bar pile on the P2 shelf (Systems): bars stay until picked, cap 14 per zone, extras hidden + counted. Sketch first, or build?
- Sound: set A vs B pick; listen to the heat sound (Lab v36); stock licence proof is on the director's laptop.
- UI: font downloads (Barlow Condensed / Big Shoulders) need an OK.
- World Book plan v0 (`Office Lead - World Book plan v0.md`) is with the Home Lead for a card.

## Waiting on home
- Combined PC1 bot plan (Systems) goes out after Coder 1's plans 4+5.
- Asked: fix the GM handover's edge name (it's the Cold Smoke) and close #33 + the edge part of #7.

## Rule from 2026-12-02 15:50Z
- The director talks to the Office Lead directly. Mail home ONLY for home-side needs (merges, Coder work, home PC jobs); no routine reports. Later the Home Lead becomes the centre again.

## World Book progress (update as chapters land) — 16:05Z
- Token cap lifted by the director until 2026-12-03 02:00 UTC (use up to 100% of the weekly). GPU window for Art until 08:00 UTC 3 Dec (XD49 rules: one job at a time, close apps, "GPU free", stop on "PAUSE GPU", never D:\XD49\).
- Flow: GM writes ch N in wt-gm → I commit office/gm → message Art/Sound (write "NN - ... - Art.md"/"- Sound.md" in their worktree), UI + Systems cross-check → I commit each office/<dept>. Art notes back to GM go through me.
- Done: ch 1 + 05a samples (all layers), ch 2 (office/gm 4f444df), ch 3 (f60819d), ch 10 v0 (office/systems 145ed2c). GM on ch 4. Art on ch 7 + Blender/ComfyUI workflow; Sound ch 8; UI ch 9.
- Listening page v5 (Submit → ArtifactData collection `submissions` on https://claude.ai/code/artifact/24c85374-2147-4370-826e-776cf6ddde7e). Office board: home wrote a how-to (commit b54bfac on night branch); build held by the director's World Book order.
- Don't let departments rebase/push their own branches; if a push is rejected, merge origin/office/<dept> (no force push).
