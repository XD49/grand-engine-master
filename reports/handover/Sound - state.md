# Sound: state (office PC)

Kept current after every work stretch, so the move back home (after 2026-12-04 15:00 UTC) is easy. Worktree `wt-sound`, branch `office-sound`; the Office Lead commits as `office/sound`. Sound reports to the Office Lead only.

**Last update:** 2026-12-02 (late). Listening page published (private Artifact): https://claude.ai/artifact/5YSVxXiicYh5otRZvScrGD (Part 1 = set A vs B reward pairs, loudness-matched; Part 2 = heat sound clips). Link sent to the Office Lead for the director. Waiting for the director's picks (the page has a 'Copy my answers' button). Coder log ask (mix lock) is ON HOLD: the director paused all home departments. Engine-brief audio examples on hold until the director has listened. World Book samples written (uncommitted): `reports/world-book/01 - The world in one page - Sound.md` and `reports/world-book/05a - Glowplug - Sound.md`. Rule 9 is lifted for the book only: I may message GM (local_5fa89177-4b61-4cae-a703-a59670819970) directly, copying the Office Lead.

**Listening page v5 (2026-12-02):** has a **Submit my answers** button that writes one document per submit to the artifact db collection `submissions` (fields `at`, `by`, `text`, `picks`, `notes`, `revisions[]`); read it with ArtifactData list. Every pair and every clip has an "Ask for a revision" option with its own note. Copy my answers is kept as a fallback. The Glowplug tell sizzle now climbs in 3 steps, synced with Art's heat collar.

**Director's order (2026-12-02 ~16:00Z): the World Book is everyone's only main job.** Reward A/B, heat and the Coder mix ask wait. Book files written (uncommitted, `reports/world-book/`): `08 - Sound.md` (the full chapter: rules, engine voice, machines, places, creatures, Driver, call-downs, screen sounds, 8 gaps), plus Sound parts `02` to `06`, all aligned to GM's landed chapters (office/gm b0c6ab4; 03 has the 1.6 s beam delay, bars one per forge tick, rebuild by faces; 06 is the sound-signature column GM will merge into ch6), plus the earlier `01` and `05a`. **Listening page v6:** Part 4 added (11 clips: Siphon x5, Knocker x4, nest, raid warning; `tools/sound/render_raiders.js`, CPU synth, seeded; submit doc gains `notes.raiders`, revisions part "Raiders"). Systems answered: Knocker charge tell 0.6 s agreed as PROPOSED but needs a Coder knob `fight_knocker_charge_tell_s` (waits for home); bars drop about 1-3/s, the 6/s cap is a safety cap only. GM: two beams (ship = long roar, Power Stroke = short bang), ch11 A9. 03/05/06/08 updated.

## Open tasks
| # | Task | Status | Files | Next step |
|---|---|---|---|---|
| 1 | Pick set A (recorded stock) or set B (our engine + steel) | Waiting on the director. Both are in the game (F8 = set, F7 = old/new mix) | `ArtSource/Sound/RewardSet-engine/`, `ArtSource/Sound/EngineSet/`, `ArtSource/Board/Sound/` | Listening page is up (Part 1); waiting for the picks. Then the pick goes into Locked through the Lead |
| 2 | Licence for the 7 stock files (gear-1/2/3, bell, bonus-2/3, fail) | UNKNOWN. The proof is on the director's laptop; the Office Lead is asking | `reports/Sound - license log.md`, `reports/sound-licenses/` | Log the proof, or replace. No gear clunk replacement exists yet (PROPOSED: make one, synth) |
| 3 | Engine heat sound | Built in Mechanic Lab v36 (commit 74fae63); nobody has heard it | `studio-board/studio.html`, `reports/Sound - Engine heat v0.md` | Clips are on the listening page (Part 2); waiting for the yes. The Unity port only after it |
| 4 | Lock the loudness mix | Round 3 is within about 2 dB of the ladder. ON HOLD: home departments paused | `reports/Sound - loudness offsets.md` | Ask written (round 3 trims: B Power Stroke -4 dB, A factory -3 dB; re-log with UI, running idle, factory cues in the raid, one stall). Check logs vs the ladder, lock if within 2 dB |
| 5 | Engine brief: 3 director questions (1 or 4 voices; room/distance; hear the ruin stages) | Waiting on the director | `reports/engine-brief/Sound - engine objectives.md` | On hold (Office Lead): audio examples only after the director has listened to Part 1-2 |
| 6 | Next A/B items: gun (10/s), splats, Glowplug tell, Knocker, raid tell + Blow-by, Power Stroke | Not started | `reports/Sound - Loop sound list.md` sections 2-4, 9 | After items 1 and 3 |
| 7 | World Book: sound parts of chapters 1-6 (joint with GM + Art; GM leads) and chapter 8 (Sound's own) | Plan approved with changes. Samples 01 and 05a written, all new parts marked PROPOSED | `reports/world-book/01 - The world in one page - Sound.md`, `reports/world-book/05a - Glowplug - Sound.md` | Samples committed (office/sound cfb3174). Glowplug synth clips are on the listening page, Part 3 (10 clips incl. flank dash and two tells 0.35 s apart, `tools/sound/render_glowplug.js`). 05a and 01 updated to GM's live knobs (5.5 m circle, 14 m/s dash, 2 pouncers 0.35 s apart, streak = visual only, first raid 10 Siphons + 3 Glowplugs, raid tell = wind hush + dust/frost + lanterns in the fog). Wait for the director's verdict, then the other chapters. Gaps listed at the end of each sample (for chapter 11) |
| 8 | For the Lead: work list rows #24, #25, #34 are out of date | Lead's file | `reports/Studio - Work list.md` | Lead updates them |

## Changes this stretch
- `reports/Sound - Loop sound list.md`: renamed to the locked names (Siphon, Glowplug, Knocker, Driver, Power Stroke, Blow-by). Gun is now 10 shots/s. The raid tell gets the Blow-by roar. 3 new Glowplug rows (pounce tell, leap/stuck, hit/dies) are my draft sound list, not locked.

## Files made this stretch
- `tools/sound/render_heat.js`: renders the Lab heat synth offline (cuts the code from `studio-board/studio.html` by markers, Draft 1 settings from `EngineVoice.cs`, seeded). Check: heat 0 render = Draft 1 exactly.
- `tools/sound/render_glowplug.js`: Glowplug mock-ups, pure synth on the CPU, seeded. Times come from the locked numbers (tell 0.5 s, air 0.5 s, stuck 1.5 s), set as constants at the top. 8 clips: shriek, circling, tell, pounce, hit_you, stuck, death, whole_beat (the whole_beat clip plays them at the game's relative levels). Each clip is gated to -20 dBFS RMS with peaks capped at -1 dBFS. Usage: `node tools/sound/render_glowplug.js <outdir>`.
- `tools/sound/match_ab.py`: loudness-matches set A / set B reward clips (gated RMS -20 dBFS, peak cap -1).
- Page source + MP3s: scratchpad only (not in the repo); rebuild with the two scripts + ffmpeg (128k MP3). Set A clips are licence-UNKNOWN stock, shown only on the private page for the director.

## Numbers and decisions not yet in a report
- Loudness ladder, ignition = 0 dB: running -14, idle -18, gun and enemies -8, Power Strokes up to +2, factory -18 (ducked 8 more in a fight), UI -14.
- Draft 1 is untouched: heat at 0 (or `heatLvl` 0) gives the same samples as before.
- Bug "engine sound only rises at 7-8 on the gauge" is with Coder 1.
- No WAV generator scripts exist for EngineSet or RewardSet-engine; the WAVs in the repo are the masters. New clips get scripts in `tools/sound/`.
- Office rules: nothing goes into `GrandEngine/Assets` (files go to the Office Lead); no GPU work; the game gets at most about 40% of the work weekly.
