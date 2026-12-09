---
name: park-12-09-afternoon
description: READ FIRST after a clear - state at ~14:00 Wed 9 Dec 2026 - ring 1 trunk 6141883b, tonight's play 19:00, who does what, open asks, token worry
metadata:
  type: project
---

State when the Lead chat was parked, about 14:00 Wed 9 Dec 2026 (read the real clock, `date +%H:%M`). Supersedes [[park-12-09-morning]]. Event log: `reports/session-log/2026-12-05-home-check-up.md` (tail it first).

**Tokens (director's worry, 13:55):** weekly all 32%, Fable 41%, reset Fri 11 Dec 22:00. He fears the Lead runs out first. Rule: coders first, Art parks after the raider model, Lead relays little: short answers, forward only finished results, no sheet-by-sheet commentary. See [[lead-token-management]].

**Trunk** `explore/frontier-ring1` = a81b778d: LOOK-3 wash (ring1_look_wash 0; stills sent to the director 14:00, his verdict open; Coder 3 suggests wash 1 tonight, Lead undecided until Coder 4 verdict), PLAY-2, turret, weather/sleep, INV-1, ART-IN-1/2, TERR-1, GATHER-1 (ring1_gather_on, ring1_campfire_on = 0), WX-2 (wx_fire_cue_on 0, wx_wake_light 0). Merge only by plumbing (commit-tree) when the trunk is an ancestor; the coder merges trunk + compiles + runs the suite first. Never switch the main checkout (Art works in it).

**Tonight 19:00 (director plays on Coder 1's GUI editor, GE-c5):** editor is PARKED on a6895a7f (coder1/trunk-fix): compiled, not in Play, save deleted, knobs set (PLAY-2 knobs + weather, look_v2, sleep_night, sleep_factory = 1; storm, turret, inv off). That is the fallback and is ready. Candidate upgrade: trunk + gather/campfire on, only if Coder 4's TONIGHT-CHECK verdict (due 15:45) says yes; then someone on Coder 1's seat must move the editor and update the five what-to-try lines in `reports/session-log/2026-12-09 PLAY-2.md`. No batch Unity 16:30 to end of play. Lead owes the director a short "what to try" message before 19:00.

**Seats** (send_message by id): Coder 1 `local_34151e61-...` at ~88% context, asked to be cleared; clear refused twice (live work / Remote Control) - retry, or ask the director to open it. Coder 3 `local_67ae5f01-...` fresh chat, WX-2 + LOOK-3 done and merged, idle at ~55% context, next = campfire FireGlow one-liner + look tuning on the director's word (target = `reports/explore/world/frontier_v01/04_blizzard.jpg`; knob ring1_look_wash 0; also the light rectangle above the chimney and the bunk atlas swap; campfire needs FireGlow one-liner in CampfireView). Coder 4 `local_e2f477c5-...` TONIGHT-CHECK, then INV-1b push + SLED-0 report. Art `local_996a856d-...` raider model R3 waist ring (director's go, ~100 of 160 Tripo credits, cap 110, workflow D0), then PARKS; four-model D0 batch deferred; home heat D0 export only if under 15 min. Coder 2 on PC1: WEAK-1 due Thu 10:00 (turret hits exempt).

**Decided today:** art workflow D0 approved (see [[ps2-art-style]]); washed-out look, target = frozen-world mood pictures ([[washed-out-look]]); vents + chimney smoke on home heat ([[no-comic-gauges]]); raider = waist ring-saw tick R3 ([[raider4-walker-decisions]]).

**Open with the director:** fight card `ge:fight-what-first` (Sheet row 36); sledge questions + Lead's sledge proposal after SLED-0; does the campfire craft things; Tripo MCP balance (API wallet 160; MCP not loaded in the Lead chat, asked Art).

**Lead to-do:** merge coder3/thu-pack (needs re-merge on trunk), coder4/inv-1b; commit Art files per the keep list (never `git add .tripo/`); update this file after the play.

**Update 14:05:** Art finished the D0 base set (no credits): home heat `ArtSource/Buildings/HomeHeat/d0_512/deliver/` (same node names as v01c, ready for Coder 3 to import), hopper/bunk d0_512, pick/scrap pile d0_256; sheet `ArtSource/Buildings/_batch1/d0_sheet/D0_base_set_sheet.jpg` NOT yet looked at by the Lead or sent to the director. Art's flags: scrap pile plates read as pale clay (need steel sampled from Tripo), bunk canvas dark grey and lumpy; hopper, pick, home heat good. Workflow half-page is in `reports/session-log/2026-12-09 ART-1.md`. Art's next and last job: the raider model, then park.
