# Sound: handover to the office PC (2026-12-02)

**Read first:**
- `reports/Team - how we work.md` (rules; rule 9 = report to the Lead only)
- `reports/Studio - Locked.md` (the sound rows, 2026-12-01) and `reports/Studio - Work list.md`
- `reports/Sound - Engine heat v0.md`, `reports/Sound - Engine and weapon spec v0.md`
- `reports/Sound - loudness offsets.md`, `reports/Sound - Test switch list.md`, `reports/Sound - Loop sound list.md`
- `reports/Sound - license log.md`
- There is no Sound session-log handover; this file is it.

**Rules:** don't commit, push or switch branches; the Lead commits. Edit only Sound files. Update the `sound` line in `reports/board/status.json` every turn. Player text uses engine and world words only. Nothing in sound should feel like a casino.

## 1. Open Sound tasks

| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| #24 / #25 | Set A (recorded stock) or set B (our engine and steel) | **Waiting on the director.** Both are in the game: F8 switches the set, F7 old or new mix. | `ArtSource/Sound/RewardSet-engine/`, `ArtSource/Sound/EngineSet/`, `GrandEngine/Assets/_Game/Resources/Sfx/` and `Sfx_engine/`, board clips in `ArtSource/Board/Sound/` | The director picks a set (or mixes them per sound). The pick goes into Locked.md through the Lead. The old bells are kept either way until the director says otherwise. |
| licence | Licence file for the 7 stock sounds | **Open: 7 rows UNKNOWN** (gear-1/2/3, bell, bonus-2, bonus-3, fail). | `reports/Sound - license log.md`; proof goes in `reports/sound-licenses/` | Site name plus a licence certificate or account project record per file, rows set to OK. Otherwise register the items for this project, or replace them with our own sounds (set B has bell, bonus-2, bonus-3 and fail; **no gear clunk replacement exists yet**). Needed before any public build. |
| heat | Engine heat sound | **Built in Mechanic Lab v36 (commit 74fae63). The director has not heard it, and nobody else has listened to it either.** | `studio-board/studio.html` (Sound & motion page: Heat card, "Heat sound" sliders on Tune); `reports/Sound - Engine heat v0.md` | The director hears it and says yes (a saved version with other sliders wins). Then the Coder ports it into `EngineVoice.cs` per the spec. Not before. |
| mix | Lock the loudness mix | Round 3 offsets applied (bc2cba6); mix is within about 2 dB of the approved ladder. | `reports/Sound - loudness offsets.md` | Lock after UI sounds are in the log script. Not yet verified: UI, idle at -30, factory ducking in a fight, cold cue, drill loop. |
| later | Next A/B items: gun shot, hit and death splats, Brute groan, raid tell, strike | Not started as A/B items (gun, splats and mining clips exist in EngineSet). | Test switch list section 4; Loop sound list section 9 (build order) | Each can be switched in the game and the director has picked. |
| engine brief | 3 open director questions: one voice or four arm voices; same sound inside the factory and at the walls; hear the ruin stages in the first minutes | Waiting on the director. | `reports/engine-brief/Sound - engine objectives.md` | Answers recorded; engine objectives page updated through the Lead. |
| for the Lead | Work list rows #24, #25 (and #34, the A/B switch) look out of date | Work list is the Lead's file. | `reports/Studio - Work list.md` | Rows updated. |

## 2. Numbers and decisions not yet in a report
- **Locked (Locked.md):** reward sounds are engine and steel only, tried in the game first, old bells kept. Loudness rule approved. Heat pitch plus start rumble approved (Playtest 1 batch 2).
- **Loudness ladder (ignition = 0 dB):** running about -14, idle about -18, gun and enemies -8, strikes up to +2, factory -18 (ducked 8 more in a fight), UI -14.
- **Draft 1 is untouched:** don't change its sounds, keys or rev curve. Heat at 0, or `heatLvl` 0, gives the same samples as before (offline render, difference 0).
- **Final heat gains in the Lab** match the spec table: steam 0.22, ticks 0.17, knock 0.9. At maximum sliders the sum reaches about +11 dBFS into the limiter, so keep the limiter.
- **Heat build speed in the Lab toy:** red came after about 4 shifts with over-revs in a browser test. About 8 good shifts in an 8-gear burn is an estimate, not tested. It is not a game rule.
- **Engine sound only rising at 7-8 on the gauge** (rev playtest 1) is routed to Coder 1. Sound helps if asked.
- **Lab local test:** served with `python -m http.server` from `studio-board/`; "Â·" locally is only the missing charset tag.

## 3. What stays on the home PC
- **Stock-sound licence file:** the director said (2026-12-01) it is on their laptop; the Locked.md note says to check on Playtester PC1. Not in the repo.
- **Download pack `all_sound.zip`** (downloaded 2026-11-24): proves where the files came from, not the licence. It looks like Envato Elements (inference, unconfirmed). It is not in the repo.
- **WAV generator scripts for EngineSet and RewardSet-engine:** I found none in `tools/` or `ArtSource/`. Assume the clips can't be regenerated as they are; the WAVs in the repo are the masters. New clips need new scripts (put them in `tools/sound/`).
- **Offline heat test scripts** (`render.js`, `patch.py`, `heat_strip.wav`) are only in this chat's temp folder on the home PC and may be cleared. Method: cut the synth code out of `studio.html`, run it in Node with a seeded random, compare old and new samples, measure RMS and peak.
- **Listening** needs speakers or headphones on whichever PC; the Lab and the game both play on any PC.
- **Unity and the Unity editor belong to the Coder.** Sound sends specs and WAVs through the Lead and never edits `GrandEngine/Assets`.
- **Lab publishing and the board database** are the Lead's, on the home PC. Sound edits `studio-board/studio.html` only when asked and tells the Lead to publish.
