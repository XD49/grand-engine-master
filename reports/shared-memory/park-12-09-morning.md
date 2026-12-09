---
name: park-12-09-morning
description: "READ FIRST after a clear - state at 09:30 Wed 9 Dec 2026, director asleep, Play 1 about 17:00; ring 1 tip, held branch, coder jobs, open asks"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-09T03:10:32.169Z
---

State at 09:30 Wed 9 Dec 2026. Director asleep since about 03:30-04:00. Play 1 is this evening, about 17:00. See [[play-twice-a-day-9-11-dec]], [[coder1-ring1-jobs]], [[camera-reference-squad-shooter]].

**Trunk for the play:** `explore/frontier-ring1` tip **959a6281** (main is docs/log only). The merged tip has NOT had a full suite run; Coder 1's FUN-1e starts with one. Last green runs were on the coders' own branches (405/0/1 FUN-1d, 403/0/1 EXP-8).

**In the build since 05:40:** PLAY-0b/0c, FUN-1 (raider breaks into pieces, sparks, flinch, far call), FUN-1b (kill scrap 2, raids grow, camera fixes), FUN-1c (raids 1,2,2,2; raiders split targets), FUN-1d (wake at 50 hp, bunk heal 0.5 in a 4.5 m ring, "J: make a clip" hint, breath puff fix), explore bench EXP-4..8 (fog, landmarks, colossus, cold, coal-fed braziers, hunter, ice, lake on every seed). One raider kills in 4.35 s; stepping back on the 0.3 s rear-back makes the bite miss. Raid 1 with a 0.25 s reaction bot: 0 deaths in 5; raid 2: deaths 1,1,0. The director's one page: `reports/playtest/2026-12-09 Play 1 - what to try.md` on the ring 1 branch.

**Coders:**
- Coder 1 `local_34151e61-5289-4f54-851c-2bd3ada03a46` (worktree `D:/Game Dev/GE-c5/GrandEngine`, has Play mode): FUN-1e, branch `coder1/fun-1e` from 9833a4c4, due 13:00, the LAST change before the play, then I freeze the build. Items: gun hits a model-sized box (point-blank misses), eye flare + sound on the bite tell, readable raider edge in the dark (`ring1_enemy_min_lit`), suite on the merged tip, dry run 7 (full 20 min), final page, leave the editor ready. On hand-in: read diff, merge, dupe + CR checks, log, send stills, tell the director the build and page.
- Coder 3 `local_67ae5f01-1d09-4f34-944e-c2534c75b51e` (worktree `D:/Game Dev/GE-raider`, batch mode only, Remote Control on so it cannot be cleared): LOOK-1, branch `coder3/look-1` from 959a6281, due 14:30, behind knob `ring1_look_v2` (ships 0): horizon fade, snow takes point lights, distance fog on real objects. I judge the stills before switching it on. NO Unity runs from 16:30 until I tell it the play is over.

**Update 10:10:** trunk tip **2d6c3a57** (suite 415/0/1), director may play it this morning. Coder 3 now on Opus (director's yes: Fable meter 34% vs all models 23%; coders move off Fable, Lead stays). Coder 1: TUR-0 report then turret TUR-1 ([[base-defence-turret-ladder]]). Coder 2 (PC1, by mail): WEAK-1 weak-point rule, branch coder2/weak-1, due Thu 10:00. Coder 3: look-1b fixes, WX-0 weather still sheet (director's white day / blizzard idea, photos in ArtSource/Reference/Weather/), TERR-1 on coder3/terr-1-scratch f77ba672 waits for the post-play tip. Art seat `local_996a856d-0055-4774-a566-b2ebbf8b93f2` (Opus): ART-1 pistol, turret + wreck, building queue; it does not commit.

**Held, merge only after Play 1:** `coder3/thu-pack` 94e8c869 (plain start `ring1_start_plain` 0, heavy `ring1_heavy_on` 0).

**Merge gotcha:** `knobs.csv` has `merge=union`. After each merge check doubles (`git cat-file blob HEAD:$K | cut -d, -f1 | sort | uniq -d`) and carriage returns (`| tr -cd '\r' | wc -c` must be 0).

**Waiting on the director:** start Coder 3 on steps 1-3 of `reports/Coder 3 - real game on the explore world.md` (ground function, Engineer on terrain, 10-14 h)? Lead recommends yes after the play. Scale check done: heat is free in an empty world, raiders do not scale (200 = 5 ms a step), ground at 3 km is fine. Other asks: aim view (Lead pick C); character look; raider steel colour; storm on or off; fog length; plain-start numbers, wake coal 2 or 3; heavy hp; raid size 2 or 3; gun model; building on slopes.

**Not verified:** suite on the tip; all sound loudness; camera and gun-out run with a real mouse; explore bench never played by a person; a full 20-minute run with the FUN-1d changes.

**Rules to keep:** read the clock with `date +%H:%M`, never guess a time. Never stop; keep both coders fed. Log every event in `reports/session-log/2026-12-05-home-check-up.md`.

**Update 12-09 ~13:00 (after a compaction):** ring 1 trunk tip b62c6e04 (LOOK-1b + WX-1 merged, weather behind `ring1_weather_on` 0). Director plays ~19:00. Waiting: Coder 1 PLAY-2 (17:00) then GATHER-1; Coder 4 TUR-1 (Thu 12:00); Coder 2 WEAK-1 (Thu 10:00); Art batch 1 models (go given) then pick-up props after his look; Coder 3 TERR-1 + sleep-night. Open Sheet cards: ge:inv-sack-rule, ge:fight-what-first, ge:art-turret-v01d. coder3/thu-pack still unmerged.

**Update 12:51 Wed 9 Dec (after a compaction):** ring 1 trunk explore/frontier-ring1 = 1691093a (PLAY-2 merged, knobs 1; weather, look v2, sleep night/factory, turret ship 0; the ApplySleep conflict was resolved by the Lead without a compile). Waiting on: Coder 1 = compile + suite + three play checks on the trunk, knob set for tonight, editor ready by 18:30, then GATHER-1 + campfire (9.5 h); Coder 3 = ART-IN-1 (5.5 h, uses newest b/c art versions, driver must accept needle / HH_Fuel_1..5 slots / HH_Coal), then re-merge trunk into coder3/terr-1; Coder 4 = INV-1 revised (hand vs bench flag, bench_r1 = 6 scrap + 2 wood, big machines onto the sledge, 4 slots), Thu 16:00; Coder 2 = WEAK-1 Thu 10:00 (tell: turret hits exempt); Art order = home heat v01c (vent slots or coal window, dial rejected), bunk, pick, scrap pile, raider round 2 sheet (A1 ring, A3 ember, B1 lean wolf, B2 war wolf), set sheet, pick-ups. Open with the director: raider pick after round 2; sledge feel (SLED-1) needs his answers; fight card ge:fight-what-first; campfire crafting question. Art files still uncommitted. Not merged: coder3/thu-pack, coder3/terr-1.
