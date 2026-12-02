# Sound license log

Every sound or music file that is not made by us goes here **before** it is used in the game. Synthesised sounds are ours and do not need a row; list the generator in the sound list instead. CC0 preferred. Attribution-required (CC-BY) is allowed only if the credit is added to the game's credits screen. No NonCommercial or NoDerivatives licenses: the game is for sale.

## How to fill a row
| Column | What goes in |
|---|---|
| ID | Short unique id, matches the file name |
| File | Path in the project |
| Used for | Sound-list element |
| Source | Site and page URL where it was downloaded |
| Author | Creator name |
| License | CC0, CC-BY 4.0, purchase license, etc., with the license URL |
| Credit needed | Yes (exact text) / No |
| Date | Date downloaded (YYYY-MM-DD) |
| Edits | What we changed (trim, pitch, layer) |
| Proof | Screenshot or saved page / receipt path in `reports/sound-licenses/` |
| Status | OK / UNKNOWN / REMOVE |

## Log
| ID | File | Used for | Source | Author | License | Credit needed | Date | Edits | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| gear-1 | `GrandEngine/Assets/_Game/Resources/Sfx/gear-1.wav` | shift clunk | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 (added to project) | none known | none | UNKNOWN |
| gear-2 | `.../Sfx/gear-2.wav` | shift clunk | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 | none known | none | UNKNOWN |
| gear-3 | `.../Sfx/gear-3.wav` | shift clunk | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 | none known | none | UNKNOWN |
| bell | `.../Sfx/bell.wav` | good shift ("Game Bonus Bell") | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 | none known | none | UNKNOWN |
| bonus-2 | `.../Sfx/bonus-2.wav` | perfect shift ("Powerful Reward") | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 | none known | none | UNKNOWN |
| bonus-3 | `.../Sfx/bonus-3.wav` | perfect shift ("Powerful Reward") | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 | none known | none | UNKNOWN |
| fail | `.../Sfx/fail.wav` | missed shift ("Confirmation Fail") | UNKNOWN | UNKNOWN | UNKNOWN | UNKNOWN | 2026-11-30 | none known | none | UNKNOWN |

Director, 2026-12-01: all sounds now in the project are stock effects; the licence file is on the director's laptop. Log it here when it arrives (source, licence text, proof), then change the 7 rows to OK or REMOVE.

The 7 rows above were added to the game before this log existed. Their origin must be found (ask the director where they were downloaded) or they get replaced with synth sounds before any public build.


## Download pack checked 2026-12-01 (`all_sound.zip`, from the director)
The director supplied the zip they downloaded on 2026-11-24 (10 inner zips, no licence text, no readme, no PDF). File names carry a `-YYYY-MM-DD-HH-MM-SS-utc` stamp, which looks like an **Envato Elements** download (my inference, not confirmed: the files do not name the site). One WAV carries the tag "Logic Pro X, 2017-06-14", so it was made by a third-party author. The game files appear to be trimmed mono copies of these (matched by name and length).

| Original file | Pack file name | In the game as | Used? |
|---|---|---|---|
| Car gear shift 62086 / 62089 / 62098 (BW = Blastwave-style numbering) | `CarGearShift_BW.62086/62089/62098.wav` | gear-1, gear-2, gear-3 | yes |
| Game Bonus Bell | `Game Bonus Bell.wav/.mp3` | bell | yes (set A) |
| Powerful Reward 1 / 2 | `Powerful Reward 1/2.wav/.mp3` | bonus-2, bonus-3 | yes (set A) |
| Confirmation Fail | `Confirmation Fail.wav` | fail | yes |
| Bonus Reward, Money Reward 1/2, Phone Notification Interface, Explosion 1-5 | as named | not in the game | no |

**What the check found:** the zip proves where the files came from but NOT their licence. A licence is a separate document or an account record. If these came from Envato Elements, the licence is per project and only holds for items that were registered to a project at download time, and it is shown as a licence certificate in the director's Envato account (download history). Nothing in the files lets me confirm that.
**What is needed to turn the 7 rows to OK:** the site name, and for each of the 7 items a licence certificate or the account's project record (screenshot or PDF) saved in `reports/sound-licenses/`. If the items were never registered, register them for this project now, or replace them with our own sounds (set B).
**Not-in-game files** (Money Reward, Bonus Reward, Phone Notification, Explosions): do not import. Money Reward and the bell sounds are casino-like anyway.

## Trusted sources (to check each file, not blanket approval)
- Freesound.org: filter by CC0; per-file license is on the sound's page.
- OpenGameArt.org: check each asset; many are CC-BY or GPL.
- Kenney.nl, Sonniss GDC bundles: license terms apply per pack, save the license text.
- Avoid: Zapsplat free tier (attribution and platform restrictions), YouTube rips, anything without a clear license.
| fs-knk-01 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker step: heavy iron footfall | https://freesound.org/people/AudioPapkin/sounds/813053/ | AudioPapkin | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-02 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker knock body, wall break | https://freesound.org/people/AudioPapkin/sounds/814881/ | AudioPapkin | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-03 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker knock and hit (long metal impacts) | https://freesound.org/people/Nox_Sound/sounds/569555/ | Nox_Sound | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-04 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker charge-tell knocks, hit | https://freesound.org/people/bassimat/sounds/833566/ | bassimat | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-05 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker iron tak (bright edge) | https://freesound.org/people/ani_music/sounds/244983/ | ani_music | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-06 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker hit, Seizer step later | https://freesound.org/people/AudioPapkin/sounds/430977/ | AudioPapkin | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-07 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker walk rhythm, nest missing beats | https://freesound.org/people/craigsmith/sounds/675725/ | craigsmith | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-08 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker walk rhythm, half-health ragged knock | https://freesound.org/people/jlstaples/sounds/535073/ | jlstaples | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-09 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker wall break, death (steel bending) | https://freesound.org/people/craigsmith/sounds/675486/ | craigsmith | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-10 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker hit, death | https://freesound.org/people/Werra/sounds/244394/ | Werra | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-11 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker wind-up and piston ram (hydraulic) | https://freesound.org/people/SoundsofTheMachine/sounds/790822/ | SoundsofTheMachine | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-knk-12 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Knocker wind-up hiss, seize grind | https://freesound.org/people/peridactyloptrix/sounds/221925/ | peridactyloptrix | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-gen-01 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Debris tail on heavy steps, deaths | https://freesound.org/people/SamsterBirdies/sounds/587443/ | SamsterBirdies | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-gen-02 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Debris tail, wall break | https://freesound.org/people/craigsmith/sounds/675728/ | craigsmith | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-gen-03 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Scrap rattle on all raiders | https://freesound.org/people/kyles/sounds/453383/ | kyles | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-gen-04 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Grinding metal accents (death, seize) | https://freesound.org/people/magnuswaker/sounds/530075/ | magnuswaker | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-01 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon steal: gurgle | https://freesound.org/people/brittmosel/sounds/529300/ | brittmosel | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-02 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon steal: suck | https://freesound.org/people/Mafon2/sounds/414694/ | Mafon2 | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-03 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon steal: wet suck through the hose | https://freesound.org/people/kmyers1316/sounds/344593/ | kmyers1316 | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-04 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon steal: pump body; nest churning | https://freesound.org/people/qubodup/sounds/189314/ | qubodup | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-05 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon death gush; nest gurgle | https://freesound.org/people/spookymodem/sounds/202094/ | spookymodem | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-06 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon lantern rattle | https://freesound.org/people/RutgerMuller/sounds/104363/ | RutgerMuller | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-sip-07 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Siphon lantern rattle, swarm shimmer | https://freesound.org/people/LampEight/sounds/259671/ | LampEight | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-gen-05 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Pressure hiss: Siphon strike spray, Knocker death hiss | https://freesound.org/people/brunoboselli/sounds/457294/ | brunoboselli | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-gen-06 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Steam hiss: nest, Knocker wind-up | https://freesound.org/people/sniperous/sounds/365071/ | sniperous | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-glw-01 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Glowplug body roar, tell bed | https://freesound.org/people/kyles/sounds/453408/ | kyles | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-glw-02 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Glowplug sizzle, death spark streak | https://freesound.org/people/weaveofkev/sounds/396240/ | weaveofkev | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-glw-03 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Glowplug pounce crack, dash whoosh | https://freesound.org/people/magnuswaker/sounds/592572/ | magnuswaker | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-glw-04 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Glowplug dash, Seizer firebox later | https://freesound.org/people/SamsterBirdies/sounds/490166/ | SamsterBirdies | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-brt-01 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Hidden breath layer (pitched down, inside the metal) | https://freesound.org/people/craigsmith/sounds/437111/ | craigsmith | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-brt-02 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Hidden breath layer (Siphon, low and wet) | https://freesound.org/people/tompallant/sounds/257858/ | tompallant | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-brt-03 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Hidden breath layer (Glowplug tell inhale) | https://freesound.org/people/NearTheAtmoshphere/sounds/676477/ | NearTheAtmoshphere | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-brt-04 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Hidden breath layer (Knocker, very low; never an open growl) | https://freesound.org/people/Nivatius/sounds/519599/ | Nivatius | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-brt-05 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Hidden breath layer (Knocker charge build) | https://freesound.org/people/metaepitome/sounds/275388/ | metaepitome | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-nst-01 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Nest stolen engine (cut to missing beats) | https://freesound.org/people/ibirdfilm/sounds/128160/ | ibirdfilm | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-nst-02 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Nest stolen engine, Knocker idle | https://freesound.org/people/videog/sounds/149193/ | videog | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |
| fs-nst-03 | (not downloaded yet; will be in `_downloads/freesound-raiders/`, outside the repo) | Nest fire, Seizer firebox later | https://freesound.org/people/iankath/sounds/173991/ | iankath | CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/), seen on the page 2026-12-03 | No | pending | none yet | to save at download | PENDING |

Rows marked PENDING (2026-12-03): Freesound CC0 picks for the raider redo, not downloaded yet (a person fetches them; list: `reports/Sound - Freesound fetch list.md`). They become OK once the file is in, the page licence is saved as proof, and the edits are filled in.
