# Session log 2026-12-01: Approval Board + Grand Engine redesign

## Done
- Approval Board (phone): https://claude.ai/artifact/AvbqHcKtgsFCEREF2atYXv, source `studio-board/approval-board.html` (version 6).
  - Tabs: Waiting / Sent back / Decided / All. Buttons: Approve, Revise (needs a note), Hold, Change answer.
  - Cards have a summary, "Read more" (paragraphs + table), examples under each option, and picture galleries (`img/<name>.jpg` published as page files; tap for full screen).
  - Card format for departments: `reports/board/README.md`; each department writes `reports/board/<dept>.json`.
- Role 1 renamed **Grand Mechanist (GM)**.
- The director decided: hm-style = ab, hm-renames = all, sys-veins = never.
- The director asked for a **Grand Engine redesign**: requirements first (`reports/Engine - requirements v0.md`), then grey-box options from GM + Art.
- Art delivered 4 relic grey-box options (v02 renders in `ArtSource/Relic/`, shrunk copies in `studio-board/img/`). They are on the board as card **eng-relic-option**: front / throne (recommended if the god is the Great Flywheel) / spire / iron. **eng-code-notes** (collider fix, yes/wall) is on the board too.
- Commit 1f3eca6 (branch night/engine-draft1-unity, pushed): all department reports, board files and art.

## Waiting on the director
- eng-relic-option: pick a Grand Engine grey box.
- eng-code-notes: yes / wall.
- The other open cards on the board: god name (GM reworked it after the director's note), edge zone (revised: "Ancient exhaust" options plus lore), Systems rules cards, Sound direction, Coder and Art cards.
- **Phase 1 of the board plan** (`reports/Lead - Approval Board plan.md`) is not built. It waits for the director's yes.

## Next for the Lead
- Read the board answers (ArtifactData query collection `decisions`) and relay each to its department.
- Revised cards: send the note to the department, reload its JSON, set the status back to open.
- After the engine pick: send the Coder a build task with the GM/Art code notes:
  - visual deck 1.4 m vs collider 3 m (invisible wall);
  - the x-ray cuts only Block;
  - crank direction per arm;
  - 45° phasing;
  - 8 mouths.
- Give the Coder the decided renames as code changes: Siphon, Crude, Driver, Slag shards, Plug/Cam/Crown keys, Yield cams.
- Loader helper: the scratchpad `load.py` may be gone after a reboot. To rebuild it: read the dept JSON, then ArtifactData `set` / `update` on `decisions/<id>` with dept, order and status open.

## Later on 2026-12-01 (after compaction)
- Locked: culture A+B+C; Loop v3 with the nest; raids come from engine shipping; nest = Warm Crater (crater fuel later; the nest teaches the airstrike = Power Stroke); side order is the player's choice (1-3-4-2 easter egg parked); concept art stays PS2, not too real.
- Board cards added: gm-lore, sys-pressure, sys-calldowns (replaced sys-nest), art-concept, art-first-look (PS1 option removed), art-ps2-calib, snd-rule-audio.
- Waiting on the director: the ComfyUI still-image model download (8-15 GB) and every open card.
- Build A is feature-complete with retunes 1 and 2 (7d659cc). The Coder is running R1b (2:20 h, 2 seeds, about 2 h real time). After that come R11-R13, then the Lead makes the first Playtest card (#11).
- Art is idle: next is the first-look v02 at the chosen PS2 level, after the calibration answer. GM: loop-names card waits on the god name (call-down names in 5b). Sound: #9 placeholders with the Coder after Build A.

## Board answers round 3 (2026-12-01, evening)
The director answered every card. All are locked in `Studio - Locked.md`; new tasks #20–#25 are in the Work list.
- Locked: lore v0 (god = Grand Engine, player = Grand Engine Master, base = Waking Engine; hm-god-name closed), casino words with the rename pass, pressure = surges and rests that grow, second call-down late tier 2, concept method = mix, first look OK + model download OK, colour plan OK.
- Revise: PS2 calibration (B for concept only; in-game textures from real photos, the PS2-era way), palette (day and night sky), sound rule (engine loud only at ignition), bells (needs audio mockups).
- New: wall redesign for third person (Systems #20), environment world-building, with cold liked and desert only if intentional (GM #22), edge-zone name options in GM's names card.
- Licence file: asked "Playtester (PC1)" (Remote Control) for the stock SFX licence; no reply channel, so check with the director if nothing arrives.
- Still open: eng-relic-option, eng-code-notes. R1b seed 2 is still pending from the Coder.

## Board answers round 4
Director answered all open cards. Locked rows added for: gm-who-is-who (many God Engines; Runaway needs new name), eng-relic-option (option 2 Flywheel Throne + fill the area around the towers, #26), eng-code-notes (plan all four), gm-edge-name (revise), gm-environment (cold; phase-0 cold question; before/after art direction #27), art-first-look (A; exploration interest), gm-loop-names (names = lore + function + art together), art-ps2-calib (too clean, add wear/decals), art-palette (5th darker night, flashlight, enemy lights; Coder feasibility #28), sys-wall (unlock-tied functions, Factorio-weak walls), snd-bells (yes, try in game first, keep old), snd-rule-audio (needs audio demo). All five departments messaged.

## Board answers round 5
Locked: palette v2 (5 states), edge = Cold Smoke, names batch 1, God Engine reveal R1+R2 (Sleeper liked, explain more), sound rule approved (needs an in-game A/B space; licence asked of Playtester PC1). Revise: PS2 calib (grime floats), throne surround (pyramid with 4 corner towers; glow-from-below not working), Fall name ("The Great ..." but not Stall), wall (one Factorio-like 4 m wall, all break in; walkable wall later). Director playtests Build A on PC1.

## Playtest 1 fixes (in flight)
- Coder diagnosis committed (2736d9c). Fixing now: 5 Space off during a burn (bot to Q/E), 6 F ignite range for the relic, 11 louder gun/mining, 12 shake re-enabled. 8 engine edge waits for the size change.
- Waiting on the director: next batch (10 heat pitch 2-3 h, 12 glow 1-2 h, 7 needle 2 h); push the raw PC1 log yes/no; stock sound site for the licence.
- When the Coder reports: commit, push, tell the director PC1 can `git pull origin night/engine-draft1-unity`.

## Working plan approved + board round 6
- Director approved the working plan (lock, then build; tracks first-10 → engine → fight feel; parked list; max 5 answer-first cards). Team rules 14–16; work list #30–#34.
- Answers: sys-first10 revise (tutorial; Factorio first 10–30 min study first), eng-scale 1.5x, eng-bar-mechanism M1 (one per side), eng-throne-pyramid revise toward P1 (ruin to rebuilt, lore, wheel clear of wall), gm-fall-name The Great Burnout, gm-kill-reward revise (weaker enemy?), art-ps2-calib approved, try on other models.
- Relayed to all 5 departments. Coder: heat pitch + needle, then wall v3 + sound A/B switch.

## Late 2026-12-01: fixes landed, hunter direction, 5 cards up (handover point)
- Landed and pushed: batch 2 (heat pitch + start rumble, needle curve via RevCurve.cs, temporary glow kept; proper heat hook = #35 with the engine build), Sfx cues fix (gun, pick, hits, alarm were silenced since 9fdc973), wall v3 (6142529), #25 sound switch F8/F7 (03ada6c), rename batch 1 on screen (0858034: Siphon, Knocker, Cold Smoke, Pry bar, Power Stroke).
- Director direction: raids must overwhelm like Helldivers; two enemy kinds (stealer + killer); a good first raid before the Knocker. Systems wrote `reports/Systems - First raid fight.md` (hunter 8 hp, 6 m/s, pounce 12 dmg after 0.5 s tell, player dash 3 m) → card sys-first-raid (board v51).
- Board v51 has 5 answer-first cards (the max): eng-design-v1 (locks the engine; most important), sys-first-raid, sys-factorio-study, gm-kill-reward v2, art-ps2-try. When answered: lock rows, relay, then the Coder builds engine v1 (+#35, scale 1.5, Casting Wheel) and the hunter (#36).
- Coder now: wall gather fix (Systems Wall v3.md, 596dbce: one breach tile per wave, wall_chew_max 6, wall_gather_m 6, wall_hp 60, first hole 8–10 s, fallback 25). Then answer the hunter/dash sizing questions (Gleaner state vs new class).
- Rev speed flag for the director after PC1 play: rev to green ~2.1 s gear 1, ~4.2 s gear 8; knob DraftOne.RevSpeed.
- Waiting on the director: the 5 cards; push the raw PC1 log yes/no; the stock sound site (licence); rev feel. Not yet told: rename batch 1 is in (PC1 can pull).
- Sound: eng_ignite_rumble.wav + eng_cold_cough.wav, F7 offsets by ear, gun/hit clips. GM: hunter name + lore after the card. Art: hunter art later.
