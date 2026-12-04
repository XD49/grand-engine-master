# Sound: handoff to home (2026-12-04)
From office Sound (worktree `wt-sound`, branch `office-sound`, committed as office/sound) to the home Lead. The full task history is in `reports/handover/Sound - state.md` (rows 1-17). This file is the short version.

## 1. State
The M1 re-point (road map da6417f) is mostly done. The decided raider redo is cut into 12 game files plus the tells. The Coder has a swap list (it includes a real bug: the build still plays the old 1.9 m Knocker tell) and a 1:1 port spec for the locked heat tone. Listening page v15 is live and waiting for the director's picks on the gun, the hits, the Glowplug death and the build sounds; the four first-hour drafts are still open on it too. When those picks come in, the only M1 Sound job left is to cut the game files from the picked takes. Nothing is in `GrandEngine/Assets`: every file waits in `ArtSource/Sound/` for the Coder to copy. Uncommitted files: none.

## 2. M1 work
**Done**
| Item | Commit | Path |
|---|---|---|
| Raid warning v2 game file and play rule (DECIDED) | 8caae3f3 | `ArtSource/Sound/RaiderSet/raid_warning.wav` + README |
| 12 raider game files (DECIDED redo): Siphon move loop/steal/strike/death x2, Knocker steps x3/charge hit/wall break/death, Glowplug pounce | c894f283 | `ArtSource/Sound/RaiderSet/`, `tools/sound/render_raider_game.py` |
| Tells: `knocker_charge_tell_v2`, `glowplug_tell_v2`, `glowplug_tell_b_v2` | 57856a94 and earlier | `ArtSource/Sound/RaiderSet/` |
| Coder swap list (Knocker tell bug, Glowplug tell not wired, clip table and volumes) | c894f283 | `reports/Sound - Coder swap list M1.md` |
| Heat tone port spec (LOCKED tone, per-block and per-sample code) | c894f283 | `reports/Sound - Heat tone port spec.md` |
| M1 gap list vs coder1/sim-split 1a6a920 | 36e9d2e1 | `reports/Sound - M1 gap list.md` |
| Brief 10 world-scale check | 0d7ad6de | `reports/Sound - World-scale rules check.md` |
| Seizer death v2 game file (DECIDED) | ee9f2583 | `ArtSource/Sound/SeizerSet/seizer_death_v2.wav` |

**Half-done: waiting on the director**
- **Listening v15** (live, version 16): https://claude.ai/artifact/5YSVxXiicYh5otRZvScrGD. Source: `studio-board/listening/sound-listen.html` (3aeb768e). It has Parts 1-4 (the gun, the hits, the Glowplug death, build place/deny/remove), with A/B takes from `tools/sound/render_m1_picks.py`.
- **First-hour drafts** (crank ratchet, breach, mended, stage step): v15 Part 5, still unanswered. Commit 81e3a996, `tools/sound/render_first_hour.py`, `reports/explore/Sound - First hour beats.md`.

**Next**
1. Read the v15 answers (section 6). Cut the game files from the picked takes; the one-shot functions (`shot`, `empty_click`, `ping`, `thud`, `glow_death`, `place`, `deny`, `remove`) are in `render_m1_picks.py`. Write them mono, 44.1 kHz, -1 dBFS peak, with a README row each.
2. Update section 4 of the swap list (gun, hits, Glowplug death, build), then send it to the Coder.
3. The Coder: fix the Knocker tell, wire the Glowplug tells and the raider clips, and port the heat tone.

## 3. NOT-M1 work to keep
| Item | Status | Commit / path | Director's words |
|---|---|---|---|
| Engine heat tone (C turns into B at 70%, half range) | **LOCKED** | 02c3e1bd; Lab `studio-board/studio.html` preset heatSq 1, mode 4, range 0.5, X 0.7 | "Late (70%)", "I like C" |
| Engine heat layers (steam, ticks, rattle, knock, flinch, near-red push) | Built in the Lab; the tone part is locked | `reports/Sound - Engine heat v0.md`, `tools/sound/render_heat.js` | Round 2: "more intense and higher pitch" |
| Shift cue -4 dB (`snd_shift_cue_db`) | **LOCKED** | 876c0a44 | Picked option (a) |
| Reward cues set A (stock) vs set B (our engine + steel) | Picks known (shift A, perfect A, missed B); A vs B overall still open | `ArtSource/Sound/RewardSet-engine/`, `EngineSet/` | Missed shift: B |
| Raider redo (realistic, heavy) | **DECIDED** | 6c98f2cb, b69f0e27 | "New is right, keep it" |
| Seizer set (steps, seize, firebox, hit) | Right idea; death **DECIDED** | 53752477, ee9f2583; `tools/sound/render_seizer_places.py` | "Right idea"; "Yes, keep the new one" |
| Three places (frost line, inside the Cold Smoke, boiling river) | **DECIDED** | 53752477 | "All right, keep going" |
| Seizer MIX tail: ramp break A, tail sweep A | **DECIDED** (round 7) | a4e1141d; `reports/explore/Sound - Seizer MIX tail sounds.md` | picks A, A |
| D1 filler cues (Snatch, Cold Snap, Spilled Hauler); compass ping A | Kept; ping A **DECIDED** | 2cd8cf68; `tools/sound/render_d1_cues.py` | "only the compass sound.. too bright.." (fixed) |
| Seizer arc / Deadblock arc cues | **Parked** (ON HOLD) | f548a1ee; `reports/explore/Sound - Seizer arc cues.md` | Spec only, no clips |
| The rite by ear (lever box click, dial stone hum), shrine sound | PROPOSED | `reports/world-book/03 - The Grand Engine - Sound.md`, `04 - Places - Sound.md` | none yet |
| World Book Sound parts 01-06 and ch 8 | PROPOSED (GM's chapters lead) | `reports/world-book/*Sound*.md` | none yet |
| Engine brief: 1 or 4 voices, room/distance, ruin stages | Waiting on the director | `reports/engine-brief/Sound - engine objectives.md` | none yet |

## 4. Locked decisions and rules
- **Loudness ladder** (ignition 0 dB): running -14, idle -18, gun and enemies -8, Power Stroke up to +2, factory -18 (8 dB more ducked in a fight), UI -14. Source: `reports/Sound - loudness offsets.md`.
- **Attack tells:** Knocker 0.6 s with 3 knocks (C4 locked); Glowplug 0.5 s with the dodge click at 0.5. While a tell plays, the gun and enemies dip 4 dB. There is no HUD flare (director), so the tells are the only warning. The 3D rule is in ch 8 §1 and the RaiderSet README.
- **Raids:** no horn, siren or countdown (Locked). No chimes or fanfares anywhere; a refused build is a dull knock, never a buzz.
- **Size ladder B** (director): Knocker about 5 m, Glowplug about 3 m, Seizer 8-10 m. Bigger means lower, heavier and slower.
- **Words in player text:** "the Master", "warm ground", the engine "goes cold", "smoke" (never "fog"). Anything new is PROPOSED.
- **Office rules:** nothing in `GrandEngine/Assets`; no GPU; game work about 40% of the week max; new downloads need a yes.
- **Licences:** `reports/Sound - license log.md` (CC0 preferred). Freesound CC0 and Sonniss GDC 2017 Part 3 are logged; the proof is in `reports/sound-licenses/`. Raw Sonniss files never go into the repo or a build, only our processed mixes. **The 7 stock files (gear-1/2/3, bell, bonus-2/3, fail) are licence UNKNOWN**: don't use bell.wav.
- **World rules (brief 10):** sounds come from sim events; idle machines are silent; no 3D sound past the active zone; every mix decision is per player.

## 5. Open questions for home
1. The v15 picks and the first-hour verdicts (once the director answers).
2. Reward set A vs B overall, and licence proof for the 7 stock files (if A wins, they need proof or replacing).
3. Brief 10 asks: the active-zone radius name (Systems/Coder); the far-raid HUD report cue (UI + Sound, PROPOSED).
4. The animal layer vs GM's no-animal rule (the raiders use a hidden breath layer only).
5. The Seizer arc cues: un-park only with the director's yes and a token estimate.

Uncommitted files: none (checked with `git status` before this commit).

## 6. Tools and scripts (`tools/sound/`)
- **Python:** `render_raiders_v2.py` (R), `render_seizer_places.py` (S), `render_raider_game.py`, `render_m1_picks.py`, `render_first_hour.py`, `render_d1_cues.py`, `render_seizer_mix.py`, `render_wb_cards.py`, `match_ab.py`.
  - Usage: `python <script> <rsrc> <out>`. `rsrc` is the decoded source folder, rebuilt from the licence-log sources (see R's header).
  - Set `R.rng` per clip for repeatable renders. Never overwrite: bump the version and check the file exists first.
- **Node:** `render_heat.js studio-board/studio.html <out> --round6` (the heat reference), `render_raiders.js`, `render_glowplug.js` (old synth).
- **Page clips:** gated RMS -20 dBFS, peaks ≤ -1, hp 30 Hz. MP3: `ffmpeg -i in.wav -codec:a libmp3lame -q:a 2 out.mp3`. Copies go to `studio-board/listening/audio/` and `studio-board/snd/`.
- **Listening answers:** the page's Submit button writes one doc per submit to the artifact db collection `submissions` (`at`, `by`, `text`, `picks`, `notes`, `revisions[]`). Read it with the claude-artifacts `db_query` (slug 5YSVxXiicYh5otRZvScrGD, orderBy `-at`). v15 pick keys: `gun`, `hits`, `gd`, `bld`, plus the `fh*` first-hour keys. A new page version is built from the old one by a patch script, then republished by the Lead.

## 7. Everything made or decided in the office (12-02 to 12-04)
The office started on 12-02. The last home Sound commits were 74fae631 (heat in Lab v36) and 796e6616. Status words: LOCKED/DECIDED (the director said yes), PROPOSED (nobody has decided), PARKED (on hold), DONE (a doc or tool, nothing to decide). In paths, "RS" means `ArtSource/Sound/RaiderSet/`, "SS" means `ArtSource/Sound/SeizerSet/` and "WB" means `reports/world-book/`.

| Date | Commit | Item | Path | Status |
|---|---|---|---|---|
| 12-02 | (artifact only) | Listening page v1-v8: reward A vs B pairs, heat clips, Glowplug and raider synth. Source committed from v9 | https://claude.ai/artifact/5YSVxXiicYh5otRZvScrGD | The director's answers 12-02: good shift A, perfect v1 A, perfect v2 A, missed shift B; synth raiders/Glowplug "too comic", "want more realistic dangerous sound" |
| 12-02 | c32c60ff | Loop sound list renamed to the locked names; gun 10/s; A/B loudness match; heat render tool | `reports/Sound - Loop sound list.md`, `tools/sound/match_ab.py`, `render_heat.js` | DONE |
| 12-02 | cfb31746, cb941e6f, c7837b3f | World Book samples: ch 1 and the Glowplug; Glowplug tell climbs in 3 steps with Art's heat collar | WB `01`, `05a`, `tools/sound/render_glowplug.js` | PROPOSED |
| 12-02 | 7228d583 | Glowplug synth clip renderer (superseded by the realistic redo) | `tools/sound/render_glowplug.js` | Replaced by the redo |
| 12-02 | 7a3c2246, aa16e25a, cf2d22a6 | World Book ch 8 (Sound) plus Sound parts 02-06, aligned to GM's chapters; 8 gaps; synth raider tool | WB `02`-`06`, `08 - Sound.md`, `tools/sound/render_raiders.js` | PROPOSED |
| 12-02 | 1f38a712, 956d6646 | Knocker charge tell game file: 0.6 s, 3 knocks (C4); louder, with an iron tak | RS `knocker_charge_tell.wav` | C4 LOCKED; file superseded by v2 |
| 12-02 | 956d6646 | Tells-duck rule: the gun and enemies dip 4 dB under any tell (because there is no HUD flare) | WB `08` §1, RS README | PROPOSED (used in every tell since) |
| 12-02 | 1213231c | 3D rule for attack tells (on the attacker, full level to 15 m, low-pass from behind) | WB `08` §1, RS README | PROPOSED |
| 12-02 | c06cab15 | Glowplug tell game files a + b (+3 st) | RS `glowplug_tell.wav`, `_b.wav` | Superseded by v2 |
| 12-02 | 8b6bc42a, 84dd8359 | Size-to-sound rule (size ladder B); 5 m Knocker re-pitch (tell plus 3 steps); 1.9 m tell kept for A/B | WB `08` §5.7-5.9, RS `knocker_charge_tell_1p9m.wav`, `knocker_step_01-03` | Size B DECIDED; files superseded by v2 |
| 12-02 | 876c0a44 | Shift cue level `snd_shift_cue_db` = -4 | `reports/Sound - loudness offsets.md` (state) | LOCKED |
| 12-03 | aa881d2d | Heat near red round 2: `heatPush` (+4.5 st to shift), grit, clatter, roar | `studio-board/studio.html`, `render_heat.js` | Kept under the locked tone |
| 12-03 | 80b71698 | Freesound CC0 fetch list; licence log rows; ch 8 breath-layer line | `reports/Sound - Freesound fetch list.md`, `license log.md` | DONE |
| 12-03 | 06d071fd, 7f44dce4, 8ef5ebb2, 30212549 | Heat carry-over answer: point 8, cooling cues, timeline on Systems' times, Art's 10 s mouth spacing | `reports/explore/Sound - Heat carry-over.md` | PROPOSED |
| 12-03 | 6c98f2cb, 30691280 | Raider redo v2 (Freesound CC0 + Sonniss GDC 2017, hidden breath layer); listening v9 | `tools/sound/render_raiders_v2.py`, `studio-board/listening/sound-listen.html` | DECIDED: "New is right, keep it" |
| 12-03 | b69f0e27 | Tells v2 game files; heat round 3 (A/B/C); listening v10 | RS `knocker_charge_tell_v2.wav`, `glowplug_tell_v2.wav` | Tells DECIDED; round 3: no pick |
| 12-03 | f9f9812f | Shift cue at -4 clears heat round 3 (+10 to +12 dB) | state row 3 | DONE (checked again each round) |
| 12-03 | 53752477 | Heat round 4 (rising distorted square); Seizer set; 3 places; listening v11 | `render_heat.js`, `tools/sound/render_seizer_places.py` | Seizer "right idea"; places DECIDED: "All right, keep going" |
| 12-03 | e8915d94, 11d0fc93 | Heat round 5 (half range, knob `heatSqRange`); Seizer death redo; listening v12 | `render_heat.js`, `render_seizer_places.py` | Round 5: "start of as C and end as B" |
| 12-03 | 2cd8cf68 | D1 filler cues: Snatch, Cold Snap, Spilled Hauler, compass ping | `reports/explore/Sound - Dead spot D1 cues.md`, `tools/sound/render_d1_cues.py` | Kept ("Some right") |
| 12-03 | ee9f2583 | Heat round 6 (C into B at 40/55/70%); Seizer death v2 game file; listening v13 | SS `seizer_death_v2.wav` | Death DECIDED: "Yes, keep the new one" |
| 12-03 | 57856a94 | WB ch5 card 9 montage clip; `glowplug_tell_b_v2` | `tools/sound/render_wb_cards.py`, RS `glowplug_tell_b_v2.wav` | DONE |
| 12-03 | a4e1141d | Seizer MIX tail: tell, swing, ramp break (A/B) | `reports/explore/Sound - Seizer MIX tail sounds.md`, SS `seizer_*_A/B.wav` | Ramp break A, tail sweep A DECIDED (round 7) |
| 12-03 | 7cb8a838 | Ch 8 word fixes (Master, warm ground, goes cold) | WB `08 - Sound.md` | DONE |
| 12-03 | 02c3e1bd | Heat tone LOCKED (C into B at 70%, half range); compass ping redo; listening v14 | `reports/Sound - Engine heat v0.md`, `render_d1_cues.py` | Heat LOCKED; ping A DECIDED (round 7) |
| 12-03 | c5f95ae7, 81e3a996 | First-hour beats for Systems; 4 drafts (crank ratchet, breach, mended, stage step) | `reports/explore/Sound - First hour beats.md`, `tools/sound/render_first_hour.py` | Waiting (v15 Part 5) |
| 12-03 | 8caae3f3 | Raid warning v2 game file and play rule | RS `raid_warning.wav` + README | DECIDED |
| 12-03 | f10c51e3 | Sonniss licence proof saved; v2 source rows say "in the game" | `reports/sound-licenses/` | DONE |
| 12-03 | f548a1ee, 94576d6f | Seizer arc cues (spec only) | `reports/explore/Sound - Seizer arc cues.md` | PARKED |
| 12-04 | 36e9d2e1 | M1 gap list | `reports/Sound - M1 gap list.md` | DONE |
| 12-04 | c894f283 | M1 raider game files (12), Coder swap list, heat tone port spec | RS, `reports/Sound - Coder swap list M1.md`, `Heat tone port spec.md` | Files DECIDED; Coder to wire |
| 12-04 | 3aeb768e | Listening v15 (the gun, hits, Glowplug death, build) | `studio-board/listening/sound-listen.html`, `tools/sound/render_m1_picks.py` | Waiting for picks |
| 12-04 | 0d7ad6de | Brief 10 world-scale rules check | `reports/Sound - World-scale rules check.md` | DONE |

The state file `reports/handover/Sound - state.md` was updated in most of these commits.

## 8. World rules check
Checked against brief 10: this handoff adds no new sound. Every file listed plays on a sim event near a listener, with no per-item or per-tick sound and nothing heard past the active zone, and the per-player mix rules in section 4 apply to all of them.
