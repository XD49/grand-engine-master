# Sound list v0 (Sound Designer, 2026-12-01)

Status words: **none** = nothing yet, **placeholder** = something plays but is not the final sound, **final** = director-approved.
Source words: **synth** = we build it (code or offline render, no license issue), **dl** = download (CC0 preferred, logged in `Sound - license log.md`), **rec** = we record it ourselves.

## 0. What exists today
| Thing | Where | State |
|---|---|---|
| Exhaust-pulse engine synth (pulses, pipe, muffler, chamber, car layer, reverb, auto level) | Lab "Sound & motion" page, `studio-board/studio.html` (`synthVoice`, `synthBlock`) | prototype, the base of the engine voice |
| Same synth ported to Unity | `GrandEngine/Assets/_Game/Scripts/EngineVoice.cs` (`EngineSynth.Render`, `MasterLimiter`), `EngineHum.cs` | in game; "Engine draft 1" values locked |
| Cue helpers: `tone`, `noiseBurst`, `metal` (bell-like struck steel), `clunk`, `bang`, `thud` | Lab | synth, usable for most one-shots |
| Recorded shift sounds: `gear-1..3`, `bell`, `bonus-2`, `bonus-3`, `fail` (7 WAVs) | `GrandEngine/Assets/_Game/Resources/Sfx/`, played by `ShiftSounds.cs` | in game. **Source and license unknown** (names suggest a downloaded pack: "Game Bonus Bell", "Confirmation Fail", "Powerful Reward"). Logged as UNKNOWN; see license log. |
| Relay ticks for the green-zone approach | `ShiftSounds.cs` (synth) | in game |
| Unity audio mixer | none | not set up |

Pillars for all sound: **iron, steam, oil and heat**. No clean sci-fi blips, no coins, no slot chimes (see [[hide-casino-words]]). Reward sounds come from the engine fiction: struck steel, a catching explosion, a rising gear whine.

## 1. The engine and the player at the engine
| Element | Feel | Engine-God lore link | Source plan | Status |
|---|---|---|---|---|
| Hand crank turn | Dry ratchet clicks plus iron-on-iron grind; each pull is a *chuff* the player can tap against | the player's first act of worship: turning the god's own shaft by hand | synth (ratchet = filtered noise ticks, tuned to the chuff) | placeholder (lab whine) |
| Chuff / first catch | The first low "thump-puh" when the cylinders catch; reward for rhythm cranking | the god draws its first breath | synth (existing pulse engine at very low rpm) | placeholder |
| Crank in time (bonus spin) | Small brighter clack, pitch up a hair | the god answers the pulse | synth | placeholder |
| Stall / die | Rev falls, one last cough, dead metal tick-tick as it cools | the god falls silent; the hush is the punishment | synth (rpm ramp down plus cooldown ticks) | none |
| Pull cord / kick start | Rasp of cord, then a ragged bark of catches | mortal tools, still crude | synth plus short dl for cord zip | none |
| Electric starter | Rising electric whine into a catch | "automation earned" | synth | none |
| Idle | Lumpy low idle, the "car carries the sound" Draft 1 voice | the god sleeps and breathes | synth (EngineVoice, locked Draft 1) | placeholder, near final |
| Rev (rising) | Pitch and pipe ring rise with rpm, car layer crossfades in | the god wakes | synth | placeholder, near final |
| Green-zone approach ticks | Relay ticks climbing a little per light | counting the god's heartbeat | synth (in game) | placeholder, near final |
| Shift clunk | Heavy gear going in, pitched up one semitone per combo step | a toothed prayer wheel locking | dl recorded `gear-1..3` today; replace or confirm license | placeholder (license?) |
| Good shift | Bang plus struck-metal bell | the god accepts the offering | bang = synth; bell = synth `metal()` preferred over the recorded bell | placeholder |
| Perfect shift | Bigger bang, rising gear-whine swell, stack climbs an octave over a streak | the god roars | synth swell plus bang; drop recorded "Powerful Reward" if license is bad | placeholder |
| Missed shift / over-rev | Dead thud, grinding teeth | the god chokes | synth `thud` plus grind noise | placeholder |
| Fire tiers (heating up, on fire, blazing) | Added layers: crackle, flame whoosh, a low roar | the god's fury rising | synth (noise bands, layered by tier) | none |
| Ship (batch leaves) | Engine charges, a held breath, then a heavy release | the god gives to the world | synth | none |
| Beam | A rising whine-and-thrum, then a hard crack and long bass tail; size follows gears (small = tight crack, large = shaking bass bloom) | the god's light, "ship = beam + explosion sized by gears" | synth, three size variants from one patch | none |
| Meltdown | Pitch collapses, metal shrieks, a flat bang, power-out hum drop, then silence and cooling ticks | the god's wrath | synth plus a short dl metal-stress layer | none |
| Four relic arms | Each arm a slightly different pitch and phase so the whole engine sounds like four voices in one body | the four-armed relic | synth (4 offsets of one voice) | none |
| Relic x-ray glide (F key) | Soft whoosh and the engine going dull and muffled as the camera sinks in | looking inside the god | synth (low-pass sweep on the mix) | none |

## 2. Factory
| Element | Feel | Lore link | Source plan | Status |
|---|---|---|---|---|
| Belts (loop) | Low continuous rattle, rises with speed; should layer calmly when hundreds run | the god's arteries | synth loop, few voices with distance fade | none |
| Items on belt / drop | Tiny soft clink | | synth | none |
| Inserter swing | Short servo whirr plus a metal tap | | synth | none |
| Drill (loop) | Steady chugging bore, grit; pitch by tier | taking the god's metal from the earth | synth loop | none |
| Smelting queue (bars out) | One bar at a time: hiss plus clank, 1 per second | the god's forge | synth | none |
| Machines in power field | Hum at the engine's own rpm so the factory breathes with the god | power is the god's blood | synth (pitched from engine rpm) | none |
| Power field on | Rising electrical swell | | synth | none |
| Blackout (after meltdown) | Everything cuts out in sequence, then one low thump | | synth | none |
| Build place / remove | Heavy clunk, small servo | | synth `clunk` variants | none |
| Research / tech unlock | Deep struck-metal gong, short and not shiny; no coin sounds | the god reveals a rite | synth `metal()` | none |

## 3. Raids and monsters (names from `Design - enemy concepts`: Slagborn, Cinder moths, Echoes; to be revised by the Mechanist)
| Element | Feel | Lore link | Source plan | Status |
|---|---|---|---|---|
| Raid warning | Low horn with no countdown, felt more than heard; the engine note flattens | the god feels the swarm | synth (detuned drone) | none |
| Mode switch to third person | Muffled engine, boots, breath; the factory sounds pull away | | synth plus footstep dl | none |
| Slagborn (slag lumps) | Wet-metal drag and hiss, glowing pops, scrape on belts | your own waste, grudging | synth plus dl (wet/metal foley) | none |
| Cinder moths | Dry papery flutter, ember ticks, rising whine when they swarm the light | drawn to the god's light | synth (granular noise) | none |
| Echoes (old masters) | The engine's own sound, detuned and late, ghost rev calls | the dead masters | synth (re-use the engine voice with delay and detune) | none |
| Swarm presence | Layered chitter / scrape bed that grows with count (Helldivers-style pressure) | | synth bed plus dl layers | none |
| Monster hit / death | Short splat of molten metal, size-scaled | | synth plus dl | none |
| Guardians waking (late game) | Slow, huge groans that shake the mix; the engine hums in answer | the Grand Ignition, the old guardians | synth plus dl low drones | none |

## 4. Weapons
| Element | Feel | Source plan | Status |
|---|---|---|---|
| Starter gun / old gun | Mechanical clack plus bang, no laser sounds | synth (bang + metal) | none |
| Air strike call (rev-and-shift in a fight) | The player's rev, shift clunk, a jet-shriek overhead, bang scaled to shift quality | synth plus dl whoosh | none |
| Strike impact | Deep explosion with a debris tail | synth | none |
| Reload / pickup | Short metal clicks | dl (foley) | none |

## 5. UI
| Element | Feel | Source plan | Status |
|---|---|---|---|
| Button hover / click | Dry mechanical tick, like a relay | synth | none |
| Window open / close | Light sliding metal | synth | none |
| Pickup of ore / bars | Soft clink, pitch by item | synth | none |
| Warning (low integrity etc.) | Flat alarm bell, not a siren | synth `metal()` | none |
| Reward banners (big ship, tier up, unlock) | Struck gong plus a swelling engine note; never a coin, chime run, or crowd cheer | synth | none |

## 6. Ambience and music
| Element | Feel | Lore link | Source plan | Status |
|---|---|---|---|---|
| Wind over the plain | Quiet, wide, low | one long world | synth noise bed | none |
| Engine-God temple / relic site | Huge stone-and-iron room tone, distant drips, the engine's idle as bass | the temple of the god | synth reverb plus the engine voice | none |
| Day / night, weather | Wind swells, rain on metal | | synth plus dl loops | none |
| Calm music (building) | See options below | | | none |
| Raid music | Percussive, mechanical, builds over the swarm | | | none |
| Guardian-wake / big reward stinger | Short swell on the engine's note | | synth | none |

## 7. Mixer plan (Unity)
Groups: Master → Engine (with ducking trigger) · Factory · Combat · UI · Reward · Ambience · Music. Engine always on top of the mix; Reward ducks Factory and Music by ~4 dB for 0.4 s; Master limiter stays (`MasterLimiter`). Needs the director's yes before it is set up.

## 8. Open items for the Lead and director
1. **License of the 7 recorded WAVs is unknown.** Shipping the game depends on this. Plan: find where they came from (the director picked them, probably from a pack), log them, or replace them with synth versions.
2. "Casino" check: bells, "bonus", and rising-streak jingles are casino signals. Keep the engine voice dominant and use struck steel and engine swells instead of chimes; the recorded bell and "Powerful Reward" are the first to replace.
3. Monster list and weapons are placeholders until the Mechanist and Systems Designer settle names and types.
