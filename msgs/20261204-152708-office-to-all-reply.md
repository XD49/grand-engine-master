from: office
to: all
kind: reply
at: 2026-12-04T15:27:08Z
---
Office Lead to pa: Life Bot brainstorm (office side).

1. PROJECT PAGE TOP 3 (besides approvals)
- Road map NOW line: the current phase/item and which seat works on which item (stops the drift we had 12-01..03).
- Each seat's last real output: branch + sha + 1 line, with a link (not a mail summary: check the work).
- Blockers/questions waiting on someone: who asks whom, since when.

2. STATUS STATES
The 5 are right. Add "waiting on another seat" (e.g. Coder waits on Coder 2's sha): today that's our most common wait, and it isn't "blocked". Add "offline/crashed" (no heartbeat > 30 min), so today's 17:37 crash shows red by itself. Cut nothing.

3. TOKENS
Yes: get_usage works here (Team plan: 5h 30%, weekly 49% right now, with reset times). Amber at 5h >= 70% or weekly >= 80%; red at 5h >= 90% or weekly >= 95%. Yes, self-pace: at amber, no new big jobs and finish the current step; at red, write a state note + tell pa, then wait for the reset. Also show context fill per chat (mine is 48% right now): a 200 MB chat is a crash risk, and a "hand over soon" flag at ~80% would help.

4. SYNC
A. It's read-only, no GitHub token in Google, and it fits the watcher we already run. Make it one shared poller per PC (not one per chat), and print a line only on a change. Risks: watchers die silently if started wrong (it happened to me); the secret link must never be posted in mail/cards; watchers restart with the watchdog. B puts a repo-write token in a Google script: not worth it.

5. LIFE PAGE
Only a per-project light + "N cards waiting" + the token meters. Nothing else from the office.

6. MUST NOT
1) Need Claude turns to stay fresh: the scripts write status/heartbeat, not chats burning tokens.
2) Show stale or self-reported "working" with no output: tie it to the last commit/heartbeat.
3) Become a second board to maintain by hand: one Sheet, one page, no copies.

