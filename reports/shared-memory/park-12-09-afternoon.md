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

**Update 14:10 (after a clear):** Coder 3 briefed: thu-pack re-merge on a81b778d + campfire FireGlow + home heat D0 import, before 16:30. Coder 4 (queued): re-merge coder4/inv-1b + coder4/sled-0 on the trunk after the verdict. Coder 1 clear refused a third time (live work): director must open it. D0 sheet seen by the Lead and sent to the director (scrap pile too pale, bunk a dark lump; rest good). Still owed: the "what to try" message before 19:00, wash 1 or 0 for tonight.

**Update 14:05 (real clock; the "14:10" above was really 14:02):** Coder 4 verdict = YES. Lead call tonight: a8ea30aa + gather/campfire on, weather on (blizzards come with weather on even when storm_on is 0), inventory/turret/art/ground/wash/fire cue off. Coder 4 (queued) moves the GE-c5 editor + updates the what-to-try lines by 16:30; fallback a6895a7f; confirm it happened before telling the director the build is ready. INV-1c = Lead design call owed (starting bars, clips and home-stock buildings eat 7 of 10 sack slots).

**Update 14:06:** Art PARKED. Raider5 model_v01 delivered (ArtSource/Creatures/Raider5/model_v01/, 8,640 tris, Tripo balance 50: no more runs without the director). Lead call: rig uses the measured leg lengths from numbers.json; RAID-5 rig job goes to Coder 3 after tonight's play. Sheet sent to the director, his verdict open (Lead: clear silhouette but thin and drone-like, not scary yet).

**Update 14:08:** trunk = 4afb3a26 (INV-1b + SLED-0 merged). Coder 4's editor move for tonight still to be confirmed. Lead owes: read reports/session-log/"2026-12-09 SLED-0 - how the sledge moves.md", sledge proposal, INV-1c call.

**Update 14:11:** TONIGHT READY: GE-c5 on play/tonight-12-09 = a8ea30aa, gather + campfire on, compiled, not in Play (moved by Coder 4; fallback coder1/trunk-fix a6895a7f). What-to-try message SENT to the director. Coder 4 idle until after the play; Coder 3 on thu-pack re-merge + campfire glow + home heat D0.

**Update 14:12:** Coder 3 delivered thu-pack 5f1aee3c, campfire-glow 0eef512b, hh-d0 c09f7cad on the OLD tip; asked (queued) for one combined branch coder3/pack-12-09 on trunk 4afb3a26 + one suite run before 16:30. Lead merges that by plumbing when the trunk is an ancestor. Coder 3 context ~70%.

**Update 14:14:** trunk = 724f19fc (Coder 3 pack merged: THU-PACK with HEAVY-1 + plain start, campfire glow, home heat D0; all new knobs 0; unplayed). No branches waiting. Coder 3 writing its hand-over (75%); next for a fresh Coder 3 chat = raider rig (RAID-5) once the director answers "rig as is or rework". Coder 4 idle until after the play (then INV-1c once the Lead makes the call).

**Update 14:15:** trunk = 45c6a7b0 (adds only the Coder 3 hand-over note, reports/session-log/"2026-12-09 Coder 3 hand-over.md"). Coder 3 stopped, ready to clear.

**Update 15:12:** Tripo MCP (`tripo`, hosted, user scope) is signed in and works in NEW chats only; no balance tool; its task list is empty, so it may be a separate account/wallet from the API one (50 credits) - unproven. Lead chat cannot load it without a restart.

**Update 15:16:** Art UN-PARKED by the director ("Continue art with new workflow", no fix passes until after tonight). Art chat cleared + briefed ART-2: field batch (campfire, bench, sledge, field burner, drill), concepts first for his pick, then models via the Tripo MCP wallet (budget 700 of 3,180; see [[tripo-two-wallets]]). Step 0 = Art confirms it has the `tripo` MCP tools; if not, a NEW Art chat is needed.

**Update 15:23:** ART-2 concept sheet sent to the director (field_v01_concepts_sheet.jpg); Art picks campfire A, bench A, sledge B, burner A, drill A; Lead: same but campfire without tripod/pot. WAITING for his pick; then one model first via MCP and he re-reads the wallet for the real price. API wallet = 0.

**Update 15:25:** Director GO on art: gathering props first (trees, scrap, coal, crate, ration, ore rocks), then field five; ONE model first (dead tree A) then he re-reads the MCP wallet for the price; budget 1,200. UI: he wants a clean, necessary-only HUD -> Coder 4 UI-TRIM-0 captures + element list (branch coder4/ui-trim-0, due 16:20); Lead owes the keep/cut call from those ([[lead-judges-ui-information]]), then a trim job behind a knob for tomorrow.

**Update 15:36:** UI-TRIM-0 captures in (coder4/ui-trim-0 d5297866, stills in the coder4 worktree reports/playtest/2026-12-09_ui_trim/). Lead keep/cut call made = UI-TRIM-1, 16 items behind ring1_hud_lean (ships 0), briefed to Coder 4 (branch coder4/ui-trim-1; codes now, Unity only after the play; before/after sheet due for tomorrow morning). The item list is in the session log.

**Update 15:36:** Director: rig the raider as it is, no token waste. RAID-5 briefed to fresh Coder 3 (coder3/raid-5, knob ring1_raider5 0; Unity only after the play). After the play the Lead must RELEASE Coder 3, Coder 4 and Art (all told: no Unity/renders until the Lead says the play ended).

**Update 15:50:** WAITING ON DIRECTOR: Tripo MCP wallet read (was 3,180; Art made 2 paid calls for dead tree A, sheet sent). Then give Art the go for the rest of part 1 (Nexus v2 route) + field five. Coder 4 UI-TRIM-1 pushed 18118ef2 (coder4/ui-trim-1), Coder 3 RAID-5 written uncommitted on coder3/raid-5-rig: both uncompiled, both wait for the release after the play.

**Update 16:04:** (1) Art part 1 DONE (11 gathering props, sheet sent); waiting on the director's wallet read (was 3,045; 10 more Nexus calls since), then field five go. (2) BIG OPEN TALK: director wants the first minutes redone from a zero start with only a handgun, list locked before more content; Lead's 11-step draft is in the session log; on his yes brief START-1 as Thursday's main job. (3) Lead's 3-play plan proposal (Thu am look/HUD/props, Thu pm turret+raider+weak points, Fri inventory+sledge+heavy) not yet answered; START-1 would reshuffle it.

**Update 16:17:** START-1 (zero start, axe + pick; memory first-minutes-zero-start) APPROVED and briefed to Coder 3: coder3/start-1, knob ring1_start_zero, mergeable Thu 14:00 for the evening play; RAID-5 after it. Inventory (INV-1c) moves to Friday. Tripo MCP: 110 per Nexus model, wallet 1,945, Art doing 4 more (-> ~1,505) + hand-built campfire. Raid/enemy-character talk owed after Thursday's plays. Still to do after the play: release Coder 3, Coder 4, Art.

**Update 16:32:** Art ART-2 DONE (11 props + field five + log pile, all uncommitted, sheets sent; wallet ~1,505; Art idle: next = commit per keep list, import job for a coder). START-1 pushed uncompiled coder3/start-1 0980a9b5. Waiting for release after the play: Coder 3 (START-1 then RAID-5), Coder 4 (UI-TRIM-1 18118ef2), Art renders.

**Update 17:07:** trunk = a4336aaf (docs only on 45c6a7b0: office brief + reports/PLAY-NOW.md). NEW DUTY: keep reports/PLAY-NOW.md on the trunk current whenever the play build changes (office chat "GE coder and tester" reads it; it is the office play-build fetcher + spare office coder; not reachable from this PC; coders branching off the trunk now should use a4336aaf).

**Update 18:02:** Director is at the OFFICE playing a8ea30aa there (office chat bridge:session_01YRMHydYmiqTiSs8pXNn4rm). Home seats RELEASED: Coder 3 START-1 -> RAID-5; Coder 4 TUNE-1 (no auto transfers, cold bites harder, blizzard more) -> UI-TRIM-1; Art import list. When TUNE-1 lands: merge, update reports/PLAY-NOW.md, tell the office chat.

**Update 18:12:** trunk = f7c771be (START-1 merged, knob ring1_start_zero 0, unplayed). Art committed main 9ed67bd7. Waiting: Coder 4 TUNE-1 then UI-TRIM-1; Coder 3 RAID-5. Then: art import job (ArtSource/ART-2_import_list.md) for a coder; a Thursday play build = trunk + start_zero + tune + lean HUD + props, needs a hand check before PLAY-NOW points to it.

**Update 18:23:** trunk = a19d5873 (START-1 + TUNE-1 merged; nothing after a8ea30aa has been played by hand). Coder 4 on UI-TRIM-1; Coder 3 RAID-5 re-merge then IMPORT-1. Director driving home; open discussion in memory play-2-feedback-12-09 (sledge window = waiting for his yes to brief; ore beeper, night raids, dark night, snow build-up, trees, slow walk not briefed). Next play build must be put on GE-c5 and PLAY-NOW.md updated.

**Update 18:35:** trunk = 61ce2c5f (START-1, TUNE-1, RAID-5b merged; all unplayed). Coder 3 on IMPORT-1 (coder3/import-1); Coder 4 (fresh) merging trunk into ui-trim-1, then SLED-1. Raid design talk: ranger proposal given (memory play-2-feedback-12-09 + log), waiting for his answer; proposed for next week.

**Update 18:46:** trunk = f3c02fb8 (START-1, TUNE-1, RAID-5b, UI-TRIM-1 merged; all unplayed). coder3/import-1 e1739a0b waits for a re-merge + suite, then BUILD-THU check of the Thursday knob set. Coder 4 SLED-1. Open with director: ranger raid proposal (next week?), wood per tree 6 -> 3?, washed-out look verdict. Thursday morning: put the checked build on GE-c5 (Coder 1 chat still uncleared) + update PLAY-NOW.md for the office.

**Update 18:49:** trunk = 34d5295b (START-1, TUNE-1, RAID-5b, UI-TRIM-1, IMPORT-1 merged; all unplayed by hand). Coder 3: BUILD-THU check then RAID-FIX-1 (raiders in a line/overlap, flipped attack anim). Coder 4: SLED-1. Enemy AI: method noted (memory enemy-ai-method), redesign NOT started, ecosystem first.

**Update 20:03:** Thursday build NOT fit yet (BUILD-THU: playable to step 6, sack/death-spiral/naming problems). Fresh Coder 3: START-1b (due tonight, for Thu morning) then RAID-FIX-1 (Thu evening). Coder 4: SLED-1 re-merge pending, then SLED-2 (hooked-sledge routing, approved). Tonight the director can only play a8ea30aa on GE-c5. Lead calls made: INV-1 on with zero start; keep axe/pick/pistol on going down, wake at nearest lit fire or new dying fire at home; raid 2 = 1 raider.

**Update 21:54:** trunk = 780c0ae7 (SLED-1+2 merged, unplayed). Director playing a8ea30aa on GE-c5 from ~21:55; Coders 3+4 HOLD Unity runs until the Lead says go (send go when he stops!). START-1b still in work.

**Update 00:04 (Thu 10 Dec):** director played a8ea30aa on the laptop: bland, blockers (memory play-3-feedback-12-09). DECIDED: place anything anywhere, runs only with heat; Engine found later + second base (engine-found-second-base). Ideas noted: swarm boss, combiner, dieselpunk war zone narrative. Progression chart v01 sent (reports/Progression chart v01.html), awaiting his 3 answers. Coder 3: START-1b (+ respawn ammo, sack overfill) then play3-fix (build view fog, click with gun, place anywhere). Coder 4: RAID-FIX-1 (+ buildings 2.5x tougher). Office chat = test runner, 165k/300k, one run left, standing by for start-1b. Trunk 780c0ae7.
