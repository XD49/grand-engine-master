---
name: team-agents-proposal
description: "Proposed 2026-12-01: specialist subagents (engine expert, 3D/Blender, Unity coder, sound) as .claude/agents files; waiting on the director's yes"
metadata:
  type: project
---

On 2026-12-01 the director asked for "team members": an engine master who knows real engines and wants accuracy, a 3D modeler, a coder, a sound designer.

Claude proposed (not built, see [[plan-needs-approval]]): project subagents in `.claude/agents/`:
- **engine-master**: reviews any engine part (strokes, firing order, crank/rod geometry, sounds of revs) for real-world accuracy; read-only reviewer; can veto "fake" mechanics.
- **blender-artist**: headless Blender scripts, export/import, naming (Mouth_S_n, Pin_n), [[ps2-art-style]] checks; does not model hero pieces (the director does).
- **unity-coder**: C#/URP/unity-pipeline work, tests, bot runs.
- **sound-designer**: engine voice, hum, shift clunks; procedural audio in code (no sample library yet).
- Claude stays lead: plans, hands off, checks results, talks to the director.

Waiting on: the director's yes, and whether they want each as a separate chat session (they can talk to it directly) or only as helpers Claude calls.

**Draft 4 (2026-12-01):** 6 roles: Lead (good-game research + charter, overview, token pacing), Grand Mechanist (was "Grand Engine Master"; engine truth + Engine-God lore + Lexicon), Coder/Playtester, Art Director (density budgets, staged modeling), Sound Designer, Systems Designer (Factorio + Helldivers research). Full text: reports/Team - job descriptions.md. Still open: A (own chats, recommended) or B (helpers only).

**Built 2026-12-01 (director chose A, own chats):** the team chats were started on 2026-12-01 in the project folder (shared checkout; they write in reports/, never commit; the Lead commits). Rules: reports/Team - how we work.md.
- Grand Mechanist (GM) local_da4827fa-d4bb-4367-b7aa-0c4c1fc1ffd1
- Systems Designer local_fd4b7aa4-48f6-485d-97bb-cb66bdf764df
- Art Director local_860ddac3-c761-41b2-adf9-da21dcd38c18
- Sound Designer local_4d629469-8787-4f3c-9f02-970fad4bcdb2 (sonnet)
- Coder / Playtester local_34151e61-5289-4f54-851c-2bd3ada03a46
- Level Designer local_38b1b103-2777-461a-93c7-1b313f6a40d8 (approved 2026-12-02; owns map, ore placement, start area, raid routes)
- UI Designer local_88d3cb88-ac8c-438d-89b9-9296dd6318b3 (approved 2026-12-02; owns everything the player reads: info diet + debug mode, text hierarchy, HUD, UI juice for reward moments; took Art's UI duty)
- Power Guard local_a5ab43b4-30f3-4a59-b2eb-9b9ea9eb5a8b (machine-wide, not the team)
First jobs: Lexicon v0 + lore outline + relic accuracy; Factorio/Helldivers study + decision log; Style Guide v0 with densities + asset audit; sound list v0 + direction options; state-of-build + playtest checklist. The Lead's own next job: Good Game research + charter.
**Director 2026-12-01:** the Lead also clears every department's chat. Routine: check its size with get_usage(session_id). When it is long, ask for reports/session-log/<Role> - handover.md; once it is idle, clear_session(its id), then SendMessage "continue: read your handover note". Phase 1 = every department does preliminary research and sends ONE report when all of it is done. The Lead then summarises for the director.
