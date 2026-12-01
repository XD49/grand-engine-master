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
