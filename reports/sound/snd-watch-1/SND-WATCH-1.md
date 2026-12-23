# SND-WATCH-1: what the Watcher sounds like

Sound Designer, 24 Dec 2026. 30 clips and 3 demos in `ArtSource/Sound/snd_watch_1/` (mono, 44.1 kHz, 16-bit WAV). Nothing is wired.
**Version 2, after the Checker's note.** All 27 clips had a repeated scrap of up to 23 ms at the end, which made most loops jump once a round. It is cut off. Held loops are now exactly 8.000 s and search loops exactly 12.000 s. Cause and other files: `reports/sound/snd-tail-1/SND-TAIL-1.md`.

Code read: `WatchGaze/GazeRig.cs` at `58383656a`. Rules read: SYS-WATCH-1 version 6.

## Listen to these three first

Each demo is the whole chain in 47 seconds: the scout's call, 1.5 s of silence, the lock, the tone at 60, 75 and 90, the loss, the search, the release. In the game the silence is longer: the gaze turns for up to 5 s and settles for 5 s.

| Demo | Made of | Character |
|---|---|---|
| `demo_a_whole_chain` | A steel stair rail played with a bow. Its release alone uses a temple bell | Rough, wide, the least like music |
| `demo_b_whole_chain` | A temple bell, a tam-tam, a bowed cymbal | Clear and cold. The steps are easiest to hear |
| `demo_c_whole_chain` | A person blowing a 3 m pipe in an empty room | Closest to a voice, the lowest |

**Decided 24 Dec: family A.** The director approved it on the board. He heard the first demos, before the scrap at the end was cut off.

**My pick was A.** By meter it is the only one with much sound above 1000 Hz at wanted 75 and up, so wind hides it least. It is also the hardest to hum, and a tune would kill the dread. B is second.
**Pick one family for the Watcher. Do not mix them:** it is one thing, so it has one voice. The three scouts' calls can be mixed freely.

## Cons first

- **Nobody has listened to these.** I cut and checked them by meter and spectrogram only. Please hear the demos before a Coder starts.
- **A held tone can tire him.** Wanted can stay up for 100 s. Start quiet (volume 0.35) and let the steps do the work.
- **Family C is close to a ship's horn.** The stand-in today is a train horn, so C changes the least.
- **Low sound is weak on laptop speakers.** The held tone of A and B is mostly above 200 Hz; C has about two thirds below it. The search and the release are mostly below 200 Hz in all three families (62% to 92%), and so is "lost me" in B and C. On a laptop those will be faint.
- **The held tone in A and B is not low.** SYS-WATCH-1 asks for a held low tone. The strongest note, from step 1 to step 4, runs from 283 to 476 Hz in A, 215 to 362 in B and 113 to 197 in C. Only C is truly low. I kept A higher so the wind does not hide it. If low matters more than being heard, C is the one that fits the rule.
- **Two calls are close relatives.** Calls 1 and 2 are both bowed metal. Call 3, a door hinge, is the different one.
- Sources are Freesound's preview mp3s, not the original files (those need a login).
- **This replaces my SND-NIGHT-1 advice** to keep the Watcher silent. That advice came before sound had to carry the danger. The rule "no footsteps for the Watcher" still holds.

## The clips

All Watcher sounds are 2D: they come from everywhere. The scout's call is 3D, at the scout.

| # | State | Files | Length | Type | What he learns | Start volume | Priority |
|---|---|---|---|---|---|---|---|
| 1 | **Lock-on** | `watch_lock_01` (A), `02` (B), `03` (C) | 4.5 s | one-shot | It has me | 1.0 | **highest** |
| 2 | **Held tone** | `watch_hold_a_1..4`, `b_1..4`, `c_1..4` | 8 s | **loop** | It still sees me, and how bad it is | 0.35 to 0.55 | high |
| 1b | **Found behind cover** | `watch_found_01..03` (A, B, C) | 3.6 s | one-shot | It has come here, but it does not see me | 0.7 | high |
| 3a | **Lost me** | `watch_lose_01..03` (A, B, C) | 3.2 s | one-shot | Now: run for cover | 0.7 | high |
| 3b | **Searching** | `watch_search_a`, `b`, `c` | 12 s | **loop** | It is still looking. Stay hidden | 0.4 | medium |
| 4 | **Free** | `watch_free_01..03` (A, B, C) | 6.7 s | one-shot | It let go | 0.8 | high |
| 5 | **A scout finds him** | `scout_call_01..03` | 8.0 s | one-shot | Who is calling, where, and how long I have | 1.0 | **highest** |

- **Lock-on** is a blow, not a horn: a steel cage hit with a hammer, and a big struck or blown body under it. The held tone is already inside its tail, so the loop can fade in under it.
- **Found behind cover** is a dull far blow. The voice leans in, does not take hold, and sinks. It is not in the demos.
- **Held tone** climbs three semitones at each step. Each step is also rougher and brighter, so it reads even to someone who cannot hear pitch well.
- **Lost me** is the same tone breaking up and sliding down.
- **Searching** is the same voice, much lower. It drifts and never settles, with a far groan passing twice.
- **Free** sinks away, with one soft far stroke, then nothing. The silence after it is the reward: leave 5 s without music or new sounds.
- **Scout's call** opens with a hard metal strike as the lamp turns on him, climbs for 8 s, beats faster and faster, and is cut dead. The cut means the call has got through. The gaze then turns (up to 5 s) and settles (5 s), and only then is he found.

## Wiring notes for the Coder

**All waiting and limit times here (0.8 s, 1.5 s, 4 s, 6 s and the fades) are my proposals.** Nobody has heard or tried them.

| When in `GazeRig` | Do |
|---|---|
| `OnFound`, and it goes to `Searching` | He is behind cover, so there is no `OnLocked`. Play `watch_found` once, then fade the search loop in over 2 s. He hears that it has come, not that it has him |
| `OnFound`, and it locks | Nothing. `OnLocked` comes in the same moment and has the sound |
| `OnLocked`, wide light | Play `watch_lock` about 0.8 s later, so it lands with the pool (`narrowS` is 1 s). Fade the hold loop in over 1.5 s |
| `OnLocked`, light already small (he stepped back in: `Narrow` is near 1) | No wait. Fade the hold loop back in over 0.2 s. Play `watch_lock` at volume 0.8 only if the last one was 6 s ago or more |
| Lock and loss in quick turns | Play `watch_lose` only if the hold loop has run for 1.5 s, and never twice within 4 s. Otherwise only fade the loops |
| `State == Locked` | Hold 1 below wanted 60, hold 2 from 60, hold 3 from 75, hold 4 from 90. Crossfade over 1 s. Step down only when 3 under the line |
| Seen poorly | Keep the hold loop, set its pitch to 0.94 and let its volume waver by a third |
| `OnLostHim` | Fade the hold loop out in 0.2 s, play `watch_lose` (with the limits above) |
| `Lost`, `Searching` | Fade the search loop in over 2 s. Pitch from 1.0 at wanted 60 down to 0.85 at 0, so he hears it giving up |
| `OnBlinded` while the hold loop plays | Cut the hold loop at once and play `watch_lose` at pitch 1.15. Search loop at half volume until it sees again |
| `OnBlinded` while it turns, holds or searches | No `watch_lose`: it never had him. If the search loop plays, drop it to half volume until it sees again |
| A `watch_lock` still waiting its 0.8 s when he is lost or it is blinded | Cancel it |
| `OnFreed` | Fade every loop out in 0.5 s, play `watch_free` |
| Scout starts its call | Play `scout_call` at the scout. Out of sight, shot or flashed: fade it out in 0.1 s |

- **`Sfx.Play` picks at random among `_01.._09`.** So copy only the chosen family's lock, lose and free files into the game, or give them their own names.
- **`Sfx` fades a 3D sound out at 45 m.** A scout calls from up to 40 m, so its call would be almost silent there. Give it its own source with a reach of about 150 m.
- `Sfx` one-shots shift pitch by up to 6%. Play `watch_lock`, `watch_found`, `watch_lose` and `watch_free` without that (a code change: `Sfx.Shot` has no way to turn it off today), or they go out of tune with the loop.
- Wind down by a third while he is locked helps the tone more than turning the tone up. It suits the dimming too.
- By meter at volume 0.4, the held tone of A at wanted 60 is over our blizzard loop between 200 and 2000 Hz, by 2 to 6 dB. In light wind all three are clear.

## Sources and licences

Every page was checked on 24 Dec 2026 and says **Creative Commons 0**. Free, nothing generated. All are recordings that I cut, slowed, filtered and layered.

| Source | Author | Used in |
|---|---|---|
| https://freesound.org/s/197302/ "Bowed Stairwell" | dpren | `watch_lock_01`, all of A, `scout_call_01`, and under calls 2 and 3 |
| https://freesound.org/s/870786/ "Metal Cage Hit with Hammer, Long Reverb" | CHallSmith | all `watch_lock`, the strike in all `scout_call` |
| https://freesound.org/s/397352/ "Montbell (Bonshō) von Japan" | Vurca | `watch_lock_02`, `watch_free_01` |
| https://freesound.org/s/634870/ "tamtamhit1" | collinb1000 | `watch_lock_02`, `watch_free_02` |
| https://freesound.org/s/215571/ "Bowed Cymbal 1 - Low" (its page says "sampled and processed" from a real cymbal) | bendavisdrumguy | `watch_lock_02`, all of B |
| https://freesound.org/s/507472/ "Great echoing foghorn" (a blown PVC pipe) | Danjocross | `watch_lock_03`, all of C |
| https://freesound.org/s/870790/ "Metal Distress, Barbed Wire in Windstorm" | CHallSmith | the grit in `watch_hold` 2, 3 and 4 |
| https://freesound.org/s/533273/ "Bowed music stand" | michael_lester1 | the groans in `watch_search`, `scout_call_02` |
| https://freesound.org/s/530126/ "Ungreased Door Hinges Creak" | FullMetalJedi | `scout_call_03` |

Rejected: 414121 (a software instrument, not a recording), 499526 and 266414 (already processed).

## Measurements

Taken from the files as they are now. Not heard, only measured. "Gap at the loop" is the step from the last sample to the first, as a part of full scale; under 0.05 there should be no click.

| File | Seconds | Peak | RMS | Below 200 Hz | Above 1 kHz | Strongest note | Gap at the loop |
|---|---|---|---|---|---|---|---|
| `scout_call_01` | 8.000 | 0.65 | 0.125 | 5% | 19% | 380 Hz | - |
| `scout_call_02` | 8.000 | 0.65 | 0.143 | 16% | 3% | 215 Hz | - |
| `scout_call_03` | 8.000 | 0.65 | 0.070 | 9% | 19% | 380 Hz | - |
| `watch_found_01` | 3.600 | 0.55 | 0.139 | 27% | 10% | 361 Hz | - |
| `watch_found_02` | 3.600 | 0.55 | 0.170 | 21% | 0% | 225 Hz | - |
| `watch_found_03` | 3.600 | 0.55 | 0.155 | 67% | 0% | 85 Hz | - |
| `watch_free_01` | 6.700 | 0.45 | 0.069 | 63% | 0% | 76 Hz | - |
| `watch_free_02` | 6.700 | 0.45 | 0.108 | 79% | 0% | 129 Hz | - |
| `watch_free_03` | 6.700 | 0.45 | 0.106 | 88% | 0% | 69 Hz | - |
| `watch_hold_a_1` | 8.000 | 0.50 | 0.165 | 24% | 0% | 283 Hz | 0.004 |
| `watch_hold_a_2` | 8.000 | 0.50 | 0.188 | 23% | 4% | 337 Hz | 0.031 |
| `watch_hold_a_3` | 8.000 | 0.50 | 0.208 | 25% | 7% | 400 Hz | 0.008 |
| `watch_hold_a_4` | 8.000 | 0.50 | 0.221 | 24% | 13% | 476 Hz | 0.014 |
| `watch_hold_b_1` | 8.000 | 0.50 | 0.205 | 8% | 0% | 215 Hz | 0.006 |
| `watch_hold_b_2` | 8.000 | 0.50 | 0.231 | 7% | 0% | 256 Hz | 0.013 |
| `watch_hold_b_3` | 8.000 | 0.50 | 0.245 | 8% | 0% | 304 Hz | 0.001 |
| `watch_hold_b_4` | 8.000 | 0.50 | 0.252 | 7% | 0% | 362 Hz | 0.010 |
| `watch_hold_c_1` | 8.000 | 0.50 | 0.198 | 65% | 0% | 113 Hz | 0.011 |
| `watch_hold_c_2` | 8.000 | 0.50 | 0.194 | 66% | 1% | 135 Hz | 0.007 |
| `watch_hold_c_3` | 8.000 | 0.50 | 0.215 | 72% | 1% | 161 Hz | 0.017 |
| `watch_hold_c_4` | 8.000 | 0.50 | 0.240 | 62% | 2% | 197 Hz | 0.009 |
| `watch_lock_01` | 4.500 | 0.71 | 0.116 | 36% | 8% | 410 Hz | - |
| `watch_lock_02` | 4.500 | 0.71 | 0.104 | 15% | 0% | 256 Hz | - |
| `watch_lock_03` | 4.500 | 0.71 | 0.109 | 66% | 0% | 99 Hz | - |
| `watch_lose_01` | 3.200 | 0.60 | 0.105 | 38% | 9% | 48 Hz | - |
| `watch_lose_02` | 3.200 | 0.60 | 0.152 | 72% | 0% | 190 Hz | - |
| `watch_lose_03` | 3.200 | 0.60 | 0.134 | 82% | 0% | 93 Hz | - |
| `watch_search_a` | 12.000 | 0.45 | 0.143 | 62% | 0% | 169 Hz | 0.012 |
| `watch_search_b` | 12.000 | 0.45 | 0.154 | 92% | 0% | 129 Hz | 0.004 |
| `watch_search_c` | 12.000 | 0.45 | 0.139 | 67% | 0% | 68 Hz | 0.004 |
