---
name: context-handoff
description: "Procedure the director set: when the chat gets long, save state to memory and tell them to clear, instead of running on into compaction"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-12-03T05:53:53.972Z
---

When the conversation gets long, Claude saves the state into memory and tells the director it's safe to clear. The director then clears and starts fresh.

**Why:** the director (2026-12-01) noticed the chat "starting to lose memory" after an automatic compaction. Compacted summaries drop detail; memory files don't.

**How to apply:**
- **Triggers:**
  - The first time a compaction summary appears in a session.
  - Otherwise, after a long stretch of heavy work: many big tool outputs, renders, or several finished tasks.
  - Raise it at the end of a task, never in the middle of one.
- **Steps:**
  1. Finish or park the current step. Commit and push work on the branch.
  2. Update the project memory for the work in flight, e.g. [[relic-build-state]]. Cover files, commits, facts learned, and what's open or waiting on the director. Fix any memory that's now wrong.
  3. Update the MEMORY.md index lines.
  4. Tell the director in a few lines what was saved, and that it's safe to clear.
  5. Give them a one-line prompt to start the next session with, e.g. "Read memory, continue the relic work".
- **In a fresh session:** read MEMORY.md and the relevant memories before acting. Check that the files and commits they name still exist.

**Automated (2026-12-01, director asked "always record the chat and clear before auto compact"):**
- Hooks in `D:/Game Dev/Dopamine Factory/.claude/settings.local.json` (gitignored):
  - PreCompact runs `tools/hooks/save-chat.sh`, which copies the full chat transcript into `chat-log/` (gitignored) before any compaction.
  - SessionStart (after compact) runs `tools/hooks/after-compact.sh`, which tells Claude to re-read memory and do this handoff at once.
- Claude can't stop auto-compaction from firing itself; so do the handoff early (well before the context is full), not only after the first compaction.
- Old chats: `chat-log/*.jsonl` (and `~/.claude/projects/D--Game-Dev-Dopamine-Factory/*.jsonl`) hold every message verbatim; grep them when memory lacks a detail.

**Routine the director chose (2026-12-01, replaces the earlier new-chat idea): the lead SELF-CLEARS and is woken, like the old Detective Disaster "Lead (PC2)" (see ~/.claude/projects/D--Game-Dev/memory/lead-self-clear-wake.md).**
This lead chat: `local_02a763ff-6e6d-45ad-a30e-983ccab19d7e` ("Dopamine Factory", Remote Control on). One chat, one link, so the director's phone stays on it.
1. At the end of a task once the chat is long (never mid-task): commit + push.
2. Write `reports/session-log/YYYY-MM-DD-<topic>.md` (done, decisions and why, open items, waiting on director); commit it. Update memory facts + MEMORY.md.
3. Arm the wake: `update_scheduled_task` taskId `grand-engine-wake`, fireAt = now + 3 min (`(Get-Date).AddMinutes(3).ToString("yyyy-MM-ddTHH:mm:00+07:00")`). It runs on Haiku and SendMessages this chat "continue: ... read MEMORY.md, context-handoff, newest session log". No board-sync backup exists here; if the wake fails, the director types "continue".
4. Tell the director in one line that I'm clearing and will wake in ~3 min.
5. LAST call of the turn: `clear_session` with session_id "self".
After waking: read memory + newest session log, check named files/commits exist, carry on.
- Team (later): department chats the lead starts itself (start_session "user_asked", "fresh"), restarted fresh when long, never asked to clear themselves. Job descriptions are still to be agreed with the director; see [[team-agents-proposal]].
- Never touch other projects' chats or tasks (Crypto Bot, Tan Kudt, Hollowmere, Mind Memory Capsule, Lead (PC2), update-bot-dashboard).
- Permissions are the director's to add (Claude must not edit its own permissions). Needed: clear_session, update_scheduled_task.

**Shared memory (director 2026-12-03, "Yes"):**
- Every time I write or change a memory, run `bash tools/studio/sync-memory.sh`, then commit and push `reports/shared-memory/`.
- It flows one way (home → git). The office reads it and mails corrections instead of editing it.
- E-mail addresses get stripped. Never put secrets in memory.

**On every resume (2026-12-02):** restart the studio mailbox watcher as a background Bash job: `powershell -ExecutionPolicy Bypass -File "D:/Game Dev/Dopamine Factory/tools/studio/inbox-watch.ps1" -Me home -UntilNew` (see [[office-pc-work-account]]).

**Chat backups moved (2026-12-13, director's yes):** `chat-log/` in the repo is now a junction to `C:\Users\User\GrandEngine-chat-log` (33 GB had filled drive D). The hook script is unchanged and still writes to the old path. Never delete through the link without asking.
