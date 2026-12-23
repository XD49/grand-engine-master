# SND-WATCH-1: what the Watcher sounds like

Sound Designer, 24 Dec 2026. 27 clips and 3 demos in `ArtSource/Sound/snd_watch_1/` (mono, 44.1 kHz, 16-bit WAV). Nothing is wired.
Code read: `WatchGaze/GazeRig.cs` at `58383656a`. Rules read: SYS-WATCH-1 version 6.

## Listen to these three first

Each demo is the whole chain in 47 seconds: the scout's call, 1.5 s of silence, the lock, the tone at 60, 75 and 90, the loss, the search, the release. In the game the silence is longer: the gaze turns for up to 5 s and settles for 5 s.

| Demo | Made of | Character |
|---|---|---|
| `demo_a_whole_chain` | A steel stair rail played with a bow | Rough, wide, the least like music |
| `demo_b_whole_chain` | A temple bell, a tam-tam, a bowed cymbal | Clear and cold. The steps are easiest to hear |
| `demo_c_whole_chain` | A person blowing a 3 m pipe in an empty room | Closest to a voice, the lowest |

**My pick is A.** By meter it is the only one with much sound above 1000 Hz at wanted 75 and up, so wind hides it least. It is also the hardest to hum, and a tune would kill the dread. B is second.
**Pick one family for the Watcher. Do not mix them:** it is one thing, so it has one voice. The three scouts' calls can be mixed freely.

## Cons first

- **Nobody has listened to these.** I cut and checked them by meter and spectrogram only. Please hear the demos before a Coder starts.
- **A held tone can tire him.** Wanted can stay up for 100 s. Start quiet (volume 0.35) and let the steps do the work.
- **Family C is close to a ship's horn.** The stand-in today is a train horn, so C changes the least.
- **Low sound is weak on laptop speakers.** I cut the deepest part so that A and B keep most of their sound above 200 Hz. C keeps about two thirds below it.
- **Two calls are close relatives.** Calls 1 and 2 are both bowed metal. Call 3, a door hinge, is the different one.
- Sources are Freesound's preview mp3s, not the original files (those need a login).
- **This replaces my SND-NIGHT-1 advice** to keep the Watcher silent. That advice came before sound had to carry the danger. The rule "no footsteps for the Watcher" still holds.

## The clips

All Watcher sounds are 2D: they come from everywhere. The scout's call is 3D, at the scout.

| # | State | Files | Length | Type | What he learns | Start volume | Priority |
|---|---|---|---|---|---|---|---|
| 1 | **Lock-on** | `watch_lock_01` (A), `02` (B), `03` (C) | 4.5 s | one-shot | It has me | 1.0 | **highest** |
| 2 | **Held tone** | `watch_hold_a_1..4`, `b_1..4`, `c_1..4` | 8 s | **loop** | It still sees me, and how bad it is | 0.35 to 0.55 | high |
| 3a | **Lost me** | `watch_lose_01..03` (A, B, C) | 3.2 s | one-shot | Now: run for cover | 0.7 | high |
| 3b | **Searching** | `watch_search_a`, `b`, `c` | 12 s | **loop** | It is still looking. Stay hidden | 0.4 | medium |
| 4 | **Free** | `watch_free_01..03` (A, B, C) | 6.7 s | one-shot | It let go | 0.8 | high |
| 5 | **A scout finds him** | `scout_call_01..03` | 8.0 s | one-shot | Who is calling, where, and how long I have | 1.0 | **highest** |

- **Lock-on** is a blow, not a horn: a steel cage hit with a hammer, and a big struck or blown body under it. The held tone is already inside its tail, so the loop can fade in under it.
- **Held tone** climbs three semitones at each step. Each step is also rougher and brighter, so it reads even to someone who cannot hear pitch well.
- **Lost me** is the same tone breaking up and sliding down.
- **Searching** is the same voice, much lower. It drifts and never settles, with a far groan passing twice.
- **Free** sinks away, with one soft far stroke, then nothing. The silence after it is the reward: leave 5 s without music or new sounds.
- **Scout's call** opens with a hard metal strike as the lamp turns on him, climbs for 8 s, beats faster and faster, and is cut dead. That cut is the moment he is found.

## Wiring notes for the Coder

| When in `GazeRig` | Do |
|---|---|
| `OnLocked` | Play `watch_lock` about 0.8 s later, so it lands with the pool (`narrowS` is 1 s). Fade the hold loop in over 1.5 s |
| Locked again after a loss | The same, at volume 0.8 |
| `State == Locked` | Hold 1 below wanted 60, hold 2 from 60, hold 3 from 75, hold 4 from 90. Crossfade over 1 s. Step down only when 3 under the line |
| Seen poorly | Keep the hold loop, set its pitch to 0.94 and let its volume waver by a third |
| `OnLostHim` | Fade the hold loop out in 0.2 s, play `watch_lose` |
| `Lost`, `Searching` | Fade the search loop in over 2 s. Pitch from 1.0 at wanted 60 down to 0.85 at 0, so he hears it giving up |
| `OnBlinded` | Cut the hold loop at once and play `watch_lose` at pitch 1.15. Search loop at half volume until it sees again |
| `OnFreed` | Fade every loop out in 0.5 s, play `watch_free` |
| Scout starts its call | Play `scout_call` at the scout. Out of sight, shot or flashed: fade it out in 0.1 s |

- **`Sfx.Play` picks at random among `_01.._09`.** So copy only the chosen family's lock, lose and free files into the game, or give them their own names.
- **`Sfx` fades a 3D sound out at 45 m.** A scout calls from up to 40 m, so its call would be almost silent there. Give it its own source with a reach of about 150 m.
- `Sfx` one-shots shift pitch by up to 6%. Play `watch_lock`, `watch_lose` and `watch_free` without that, or they go out of tune with the loop.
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
