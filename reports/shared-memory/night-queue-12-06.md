---
name: night-queue-12-06
description: "Lead's work queue after the Sun 6 Dec ~02:30 self-clear: what is approved, what is running, what to do next, what goes on the Approval Board"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-05T19:04:45.561Z
---

**State at Sun 6 Dec ~02:30 (real clock). The director went to sleep; back ~10:30; decision batch 13:00-13:30; home PC paused 15:00 to ~22:00 (30-min warning at 14:30).**

**Approved by the director at ~02:25 ("yes all three"):**
1. Coder time for a fight-feel test in the Fight Gym (~1 day): the "Push drill" + horde mix. Spec: reports/explore/Systems - Final push v02 (director's design).md section 5, and the mixed wave (swarm, 2 Kindlers, 1 Knocker, 1 Whistle). Fight work belongs to Coder 2 (PC1 laptop, branch coder2/fight, see [[coder-split-and-merge-check]]); brief it with a short written brief naming the roadmap item. NOT briefed yet.
2. Review, test and merge the two waiting coder branches: knocker-v2 (363c104f) and c4-d3 (a10b0336), then send Coder 1 the knockdown line. NOT done yet.
3. The Lead may self-clear.

**Docs on main (all committed):**
- reports/explore/GM - Storyline v07 (roadmap).md = THE spine (stands alone; section 0 lists decisions + 13 Lead calls; storyboard list marked KEEP/REDRAW/CUT/NEW). A consistency review by a subagent was running at clear time; if no fixes were sent to the GM, re-run a quick check for leftovers (brother, people, old names, "12 pushes").
- reports/explore/GM - Enemy bible v01.md (the Rite, roster, World Engine ending section 7, fully alone section 8).
- reports/explore/Systems - Enemy roles v01.md; reports/explore/Systems - Final push v02 (director's design).md.
- Art: reports/explore/enemies/en_v02_sheet_01-04.png (accepted direction); reports/explore/storyboard/ (batch 1, old story).

**Queue, in order (none waits on the director):**
1. Finish the v07 review; send the GM the fixes; commit.
2. Systems: match its docs to v07 (was told by the GM); commit when it reports.
3. Art Director: redraw the storyboard frames v07 marks REDRAW / NEW (15 + 6), fewest Codex pages; then a Witness/Governor picture.
4. The two merges (item 2 above), with tests and a review first.
5. Brief Coder 2 on the Gym drill.
6. Coder 1: re-cost v07 (short section in its buildability report).
7. Approval Board cards for the 13:00 slot (see [[approval-board]]; mockups required): (a) Founder body: tall boiler on four legs (line-up) vs clawed hulk with a hanging crucible (duty frame), Lead lean = the clawed hulk; (b) roadmap v07 as the spine: approve; (c) the 13 Lead calls: overrule any; (d) Swarf name keep or change.
8. Mail the PA: decided / running / waits (rule 1), and ask the schedule again before each block.
9. At 14:30: commit everything, park all chats, hand laptop jobs to Playtester + Coder 2, leave the home PC clean.

**Tokens at 02:00:** weekly 27%, Fable 5%, reset Fri 11 Dec ~22:00. Under pace; fine to run the queue. Keep at most 4 chats busy.

Related: [[roadmap-is-the-spine]], [[enemy-redo]], [[final-push-and-ending]], [[master-is-alone]], [[week-plan-5-11-dec]].

**UPDATE later that night (after a compaction; main at b1e3bc30):**
- Director decided in chat: **Founder = B (clawed hulk)**, **Swarf name kept**, **coders may start Side 1 gaps** when the M1 queue runs dry (Lead briefs + reviews each).
- Approval Board cards (dept lead): OPEN = lead-witness-silhouette (A Flyball / B Cowl / C Gauge, lean A), lead-v07-spine, lead-calls-12-06. The director asked whether the Lead watches the board: answered YES, so read `decisions` (filter status/dept, not the whole collection) after each job and on every wake, and act on answers without being told.
- Board facts: the artifact is PUBLIC, so every db_write / publish_files needs shared_live "public" (+ artifact_title "Grand Engine Approval Board" for files); slug 505e2251-7147-48c8-97df-95f5e27e7f05.
- Storyboard v07 v02 (64 frames) accepted; Witness directions in reports/explore/witness/.
- Coder 2 briefed on the Push drill (branch coder2/push-drill from 363c104f; re-cost reply expected; delivery over Remote Control not confirmed).
- Merges: read-only reviews of knocker-v2 363c104f and c4-d3 a10b0336 were started; tests + merge still to do.
- Still waiting: UI look comparison (Instruments vs Carved), Level Designer map v03, Sound and Systems reports (their files sit uncommitted).

**UPDATE ~02:55:** the v07 review is done (ready with small fixes; 8 fixes sent to the GM: Graphite by Home, Old Knocker timing, wording, F4 title, frames for E1/E3/F6, lamp-out timing, clock note, old names in the bible and Final push v02). The director said the queue is too small ("2 weeks of work gets done in 2 days") and asked what more the Lead can do for fun and playtesting. Added jobs, all briefed: Art Director = storyboard REDRAW/NEW frames from v07 + a Founder A/B comparison image; Sound = reports/explore/Sound - Enemy family and final push v01.md; UI = final push HUD + navigation mockups into reports/explore/ui/; Level Designer = world map v03 (the map reads as one engine from above) + the final-push arena into reports/explore/level/. Lead offers on playtesting (told to the director): a numbers simulation of the final push before code, a Helldivers reference study, reading PC1 bot logs for a fun diagnosis, watching recorded play clips with the watch-video skill, and a juice audit of the fight code. Asked the director: may coders start Side 1 gaps when the M1 queue runs dry (check the log for the answer).

**UPDATE 02:49 Sun 6 Dec (after a second compaction; main at ded9134a):**
- Merged: knocker-v2 as 4fb06a00 (reviewed + PC1 QA). NOT merged: c4-d3 (3 fixes in reports/Lead - c4-d3 review (fixes for Coder 1).md; Coder 1 chat offline) and coder2/push-drill 43b827ac (needs PC1 QA; PC1 needs the director's own yes on the laptop).
- Board (dept lead): OPEN lead-v07-spine, lead-calls-12-06. DECIDED: witness = E2 eyes on the original upright Flyball (blend closer in the real model), UI look v03 style yes. Withdrawn: lead-ui-rev-on-box. Board base_version 1796499740-1d96; never call list_files on it (token cost).
- UI: style approved, layout must be redone on the REAL locked REV section view (see [[check-locks-before-presenting]]); Lead call 14 = revving screen keeps rev gauge, heat, bars-if-shipped, fuel left (see [[lead-judges-ui-information]]). UI Designer queue: redo the revving frame (heat as own dial + combined), then list what is on every other real capture for the Lead's keep/cut call. Check its frames against Studio - Locked.md before the director sees them.
- Open question to the director: is reports/playtest/2026-12-04_08-03_third_8_rev_view.png the right revving view; get a fresh capture from Coder 1 when it is back.
- Not done: review of the Sound and Level reports (committed), mail to the PA (decided / running / waits + schedule), mailbox watcher restart.
- Tokens: director said watch them; no subagents tonight.
- UPDATE 03:0x: board card lead-rev-gauge-place OPEN (rev gauge placement A-E, Lead pick A); board base_version now 1796500788-5492. Coder 1 IS reachable (local_34151e61-5289-4f54-851c-2bd3ada03a46, use send_message by id); fresh REV captures in reports/playtest/2026-12-06_02-52_rev_view_*.png. UI Information audit v01 committed, not yet reviewed by the Lead. Open lead cards: 3 (v07 spine, Lead calls, rev gauge place).
- UPDATE 03:10: board card lead-hud-less-info OPEN (normal HUD before/after, Lead call 15; bends trays-plate + SmeltLine locks, no code until his yes); board base_version 1796501410-cd69; open lead cards 4 (max 5). Coder 1: AtLever HUD fix approved (bug), c4-d3 fixes done pending bot 20 + Lead merge check.
- UPDATE 03:18: c4-d3 MERGED as dabaef50 (PC1 QA still owed for this merge). Coder 1 next: knockdown line (Engineer.cs). Push drill 43b827ac still waits for PC1 QA.
