# Sound: state (office PC)

Kept current after every work stretch, so the move back home (after 2026-12-04 15:00 UTC) is easy. Worktree `wt-sound`, branch `office-sound`; the Office Lead commits as `office/sound`. Sound reports to the Office Lead only.

**Last update:** 2026-12-02. Listening page published (private Artifact): https://claude.ai/artifact/5YSVxXiicYh5otRZvScrGD (Part 1 = set A vs B reward pairs, loudness-matched; Part 2 = heat sound clips). Link sent to the Office Lead for the director. Waiting for the director's picks (the page has a 'Copy my answers' button). Coder log ask (mix lock) sent to the Office Lead to forward home. Engine-brief audio examples on hold until the director has listened.

## Open tasks
| # | Task | Status | Files | Next step |
|---|---|---|---|---|
| 1 | Pick set A (recorded stock) or set B (our engine + steel) | Waiting on the director. Both are in the game (F8 = set, F7 = old/new mix) | `ArtSource/Sound/RewardSet-engine/`, `ArtSource/Sound/EngineSet/`, `ArtSource/Board/Sound/` | Listening page is up (Part 1); waiting for the picks. Then the pick goes into Locked through the Lead |
| 2 | Licence for the 7 stock files (gear-1/2/3, bell, bonus-2/3, fail) | UNKNOWN. The proof is on the director's laptop; the Office Lead is asking | `reports/Sound - license log.md`, `reports/sound-licenses/` | Log the proof, or replace. No gear clunk replacement exists yet (PROPOSED: make one, synth) |
| 3 | Engine heat sound | Built in Mechanic Lab v36 (commit 74fae63); nobody has heard it | `studio-board/studio.html`, `reports/Sound - Engine heat v0.md` | Clips are on the listening page (Part 2); waiting for the yes. The Unity port only after it |
| 4 | Lock the loudness mix | Round 3 is within about 2 dB of the ladder | `reports/Sound - loudness offsets.md` | Ask sent (round 3 trims: B Power Stroke -4 dB, A factory -3 dB; re-log with UI, running idle, factory cues in the raid, one stall). Check logs vs the ladder, lock if within 2 dB |
| 5 | Engine brief: 3 director questions (1 or 4 voices; room/distance; hear the ruin stages) | Waiting on the director | `reports/engine-brief/Sound - engine objectives.md` | On hold (Office Lead): audio examples only after the director has listened to Part 1-2 |
| 6 | Next A/B items: gun (10/s), splats, Glowplug tell, Knocker, raid tell + Blow-by, Power Stroke | Not started | `reports/Sound - Loop sound list.md` sections 2-4, 9 | After items 1 and 3 |
| 7 | World Book: the Sound chapter | Waits for the director's yes on the book plan | `reports/world-book/` (later) | none yet |
| 8 | For the Lead: work list rows #24, #25, #34 are out of date | Lead's file | `reports/Studio - Work list.md` | Lead updates them |

## Changes this stretch
- `reports/Sound - Loop sound list.md`: renamed to the locked names (Siphon, Glowplug, Knocker, Driver, Power Stroke, Blow-by). Gun is now 10 shots/s. The raid tell gets the Blow-by roar. 3 new Glowplug rows (pounce tell, leap/stuck, hit/dies) are my draft sound list, not locked.

## Files made this stretch
- `tools/sound/render_heat.js`: renders the Lab heat synth offline (cuts the code from `studio-board/studio.html` by markers, Draft 1 settings from `EngineVoice.cs`, seeded). Check: heat 0 render = Draft 1 exactly.
- `tools/sound/match_ab.py`: loudness-matches set A / set B reward clips (gated RMS -20 dBFS, peak cap -1).
- Page source + MP3s: scratchpad only (not in the repo); rebuild with the two scripts + ffmpeg (128k MP3). Set A clips are licence-UNKNOWN stock, shown only on the private page for the director.

## Numbers and decisions not yet in a report
- Loudness ladder, ignition = 0 dB: running -14, idle -18, gun and enemies -8, Power Strokes up to +2, factory -18 (ducked 8 more in a fight), UI -14.
- Draft 1 is untouched: heat at 0 (or `heatLvl` 0) gives the same samples as before.
- Bug "engine sound only rises at 7-8 on the gauge" is with Coder 1.
- No WAV generator scripts exist for EngineSet or RewardSet-engine; the WAVs in the repo are the masters. New clips get scripts in `tools/sound/`.
- Office rules: nothing goes into `GrandEngine/Assets` (files go to the Office Lead); no GPU work; the game gets at most about 40% of the work weekly.
