---
name: park-12-09-morning
description: "READ FIRST after a clear - state at 05:40 Wed 9 Dec 2026, director asleep, Play 1 about 17:00; ring 1 tip, held branches, coder jobs, open asks"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-08T22:37:05.598Z
---

State at 05:40 Wed 9 Dec 2026. Director asleep since about 03:30-04:00. Play 1 is this evening, about 17:00. See [[play-twice-a-day-9-11-dec]], [[coder1-ring1-jobs]], [[camera-reference-squad-shooter]].

**Trunk for the play:** `explore/frontier-ring1` tip **8c6a3416** (main is docs/log only, tip a2853146). The tip has NOT had a full suite run; the last green run was 381/0/1 on Coder 1's play-0 branch before my last two small commits (hurt edge 0.8, knob dedupe).

**In the build:** HARD-1, SAVE-1 (sleep at bunk = save), FEEL-1/1b/1c, STORM-1 (switched off, `ring1_storm_on` 0, Lead call), EXP-2/3 explore bench, CAM-SCROLL (new framing + scroll to build view), RAID-4 (smart targets, armour plates), PLAY-0 fixes. The director's one page: `reports/playtest/2026-12-09 Play 1 - what to try.md` on the ring 1 branch.

**Coders:**
- Coder 1 `local_34151e61-5289-4f54-851c-2bd3ada03a46` (worktree `D:/Game Dev/GE-c5/GrandEngine`, has Play mode): PLAY-0b, branch `coder1/play-0b`, due 14:00. Told at 05:36 to branch from 8c6a3416 and run the suite first. On hand-in: read diff, merge, dedupe check, log, send stills, tell the director the build is ready.
- Coder 3 `local_67ae5f01-1d09-4f34-944e-c2534c75b51e` (worktree `D:/Game Dev/GE-raider`, batch mode only, Remote Control on so it cannot be cleared): THU-PACK, branch `coder3/thu-pack`, due Thu 08:00. Merge only after tonight's play.

**Held, not merged until after Play 1:** `coder3/base-0` 01b6bcd4 (plain start, `ring1_start_plain` 0) and `coder3/heavy-1` 0cb8f25d (`ring1_heavy_on` 0).

**Merge gotcha:** `knobs.csv` has `merge=union`; every re-merge can double rows. After each merge run `cut -d, -f1 GrandEngine/Assets/_Game/Resources/Data/knobs.csv | sort | uniq -d` and remove doubles.

**Not verified:** suite on the tip; red edge at 0.8 in Play; raider turn brake in Play; all sound loudness; camera feel with a real mouse; explore bench never played; white square by the player's shoulder (Coder 3 has it).

**Open asks for the director:** aim view (Lead pick C); character look; raider steel colour; storm on or off; fog length; plain-start numbers; heavy hp; gun model + aim pose not started; world generation design not started.

**Rules to keep:** read the clock with `date +%H:%M`, never guess a time. Never stop; keep both coders fed. Log every event in `reports/session-log/2026-12-05-home-check-up.md`.
