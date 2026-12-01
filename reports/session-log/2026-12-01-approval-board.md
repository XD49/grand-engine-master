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
