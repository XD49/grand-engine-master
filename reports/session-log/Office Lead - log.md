# Office Lead: session log (office PC)

Newest at the bottom.

## 2026-12-02: set up
- Cloned XD49/grand-engine into `D:\Game Dev\Grand Engine Master\grand-engine`, on `night/engine-draft1-unity`.
- Read: Team - how we work, Team - job descriptions, Studio - Locked, Lead - Team working plan.
- What I understood:
  - Director decides; the Lead plans, relays and asks one clear question at a time. Plans need the director's yes; lock, then build.
  - Milestone 1 = a fun first playable loop (build factory, feed engine, defend raids in third person). Track order: first 10 minutes, the engine, fight feel. Parked: God Engine reveal, sky/night, land before/after, off-screen lore, music.
  - Engine words only for players; no casino words. Looks need pictures. 3D layout comes from LD/Art in Blender, never from code. Blender renders Eevee + ray tracing.
  - Check `Studio - Locked.md` and `Studio - Work list.md` before any task; one owner per task; no cross-department talk by default.
  - Office team: own branches `office/<topic>`, never push to the night branch; Home Lead reviews and merges.
- Board test: **failed to connect.** ArtifactData on the Approval Board returns "this Artifact is in another of the user's organizations"; this session's account can't read or write it. Inbox reply, doorbell, "read" mark and the depts row are not done.
- Waiting on the director.

## 2026-12-02: git mailbox
- Director switched the Home Lead link to the git mailbox (branch `inbox`, `msgs/`, scripts in `tools/studio/`). The board is not mine to touch.
- Read the welcome brief (msgs/20261202-143637-home-to-office-brief.md); test 1 reply sent: msgs/20261202-145139-office-to-home-reply.md.
- Watcher running (`inbox-watch.ps1 -Me office -UntilNew`). Waiting for the director to name departments.
- Brief 2 (msgs/20261202-145652-home-to-office-brief.md): spec check + dept plan + token rule with the XD49 studio lead. Spec report sent (msgs/20261202-145850-office-to-home-report.md): i7-13700, 64 GB, RTX 3070 8 GB, Blender 5.1.2/5.0.1, ComfyUI Desktop with 8 models on D:. Eevee test render, ComfyUI start and contacting the XD49 lead wait for the director's OK. Dept plan proposed to the director in chat.
- Director: "Yes, all three". Eevee+RT cube 256 px OK in 0.8 s. ComfyUI starts, web page on :8000 after ~15 s, closed again. Asked the XD49 Studio Lead (same account) to agree the token rule: it passed the 40% cap to the director, and asks me to check with it before any heavy job and ANY GPU use, and pause when it says. Plan in `Office Lead - dept plan v0.md`; copy + results mailed to home (151158, 151205).
- Director: "40% is fine" (weekly cap for game work). Told the XD49 lead and the Home Lead.
- Director: start Systems and GM. Asked the Home Lead which tasks move (one owner per task) before starting the chats.
- Brief 3 (msgs/20261202-151903): Systems and GM move in full; home chats closed (kept). Systems handover committed; GM handover pending. Each dept keeps `reports/handover/<Dept> - state.md`. Proposed the office Systems session (card task_2a45b1f9) for the director to start; GM waits for its handover mail.
- Brief 4 (msgs/20261202-152114): home account first, office is overflow; depts move back home after the home weekly reset (2026-12-04 15:00 UTC). Every report to home carries the work weekly % + reset time. Sent: 21% used, resets 2026-12-03 02:00 UTC.
- Office Systems started (local_2c4f891c, state on office/systems ea213b0). Go given: REV beat check → combined PC1 bot plan (surge ramp 0.03 and 0.05 both as variants) → v08 bar drop check. Asked home to close work list #20/#30/#42.
- GM handover in (commit 90f0894, msgs/20261202-152438). Proposed office GM session (card task_8982d521); first jobs Lexicon catch-up, then the edge-name card.
- Systems steps 1-3 done (office/systems c5424ed): ship_beam_delay_s keep 1.6; PC1 bot plan (10-13 runs) mailed to home; v08 bar drop passes. Open for the director: bars stay on the P2 shelf until picked (cap 14 per zone, extras hidden + counted)? Systems now waits for PC1 logs.
- Brief 5 (`reports/handover/Office brief 5 - all design depts + World Book.md`): GM, Systems, Sound, UI, Art (2D) all at the office; each dept passes a same-page check (≤10 lines on what's locked/open, I check vs Studio - Locked) before work; only a Lead commits (depts leave files uncommitted in `wt-<dept>`, I push `office/<dept>`). Proposed GM (task_f26e9274), Sound (task_d8129824), UI (task_fb9a07b9); Art next. Told Systems. World Book plan v0 written (`Office Lead - World Book plan v0.md`) and mailed to home for the card.
- Brief 5 change (msgs/20261202-153853): office Art covers 2D AND 3D now (Blender, LODs, FBX); GPU only after the XD49 lead clears it, no heavy programs while the director is at the office, Eevee only, keep all versions, models to the Coder through me. Art card still to propose.
- Systems same-page check passed with 2 fixes: Warm Crater fuel = "later phase" (late tier 2 is the second call-down); #20/#30/#42 already closed.
- Sound started (local_6b970644, wt-sound). Same-page check passed; told to rename Gleaner/Brute/Diver to locked names. Open for the director: set A vs B pick, heat sound listen (Lab v36), stock licence proof on the laptop.
- UI started (local_7466d9da, wt-ui). Same-page check passed; the "Rack + Combo arm out of the M1 hotbar" idea goes on the card as a question. Next: state file + plan (hotbar icons card first). Fonts: no download until the director OKs.
- GM started (local_5fa89177, wt-gm); check passed (edge = Cold Smoke, the handover was stale). Go given: GM Lexicon catch-up (text only); UI hotbar icons card (A/B + Rack/Combo question); Sound A/B + heat listening page (private Artifact), item 3 held. Fonts asked: Barlow Condensed + Big Shoulders Display, both SIL OFL. World Book plan is on the board as card lead-world-book-plan-v0; book held until the director answers.
- Sound's Coder log ask forwarded home. UI card ui-hotbar-icons-m1 committed + pushed (office/ui e64f2e9) and sent home to post.
- GM Lexicon catch-up committed (office/gm e415d35), sent home. Home fixed the GM handover (edge = Cold Smoke) and closed #33. GM next: names batch 2 card for the 6 DRAFT names in use.
