# UI Designer: Normal-play HUD after v01 (6 Dec, Lead call 15)
**What it shows:** before/after pairs on the real 6 Dec captures, in today's flat look (the painted look comes later), with no rev gauge (that waits on the board card). Script: `tools/ui-mockups/audit_after_v01.py`.

**How the AFTER frames were made:** the old HUD parts are painted out with a smooth fill. The soft smears where the old parts were (for example the old rev panel over the Master in frame 2) are that fill, not the game.

## Files (`reports/explore/ui/`)
- **Sheet:** `UI - Normal HUD after v01 - sheet.png` (all pairs + the alert strip)
- **Pairs:**
  - `- 1 walking pair.png`
  - `- 2 lit walking pair.png`
  - `- 3 raid pair.png`
  - `- 4a stall pair.png`
  - `- 4b crank pair.png`
- **After frames alone:** `- 1 walking after.png`, `- 2 lit walking after.png`, `- 3 raid after.png`, `- 4a stall after.png`, `- 4b crank after.png`
- **Alert strip:** `- 2 starving alert.png` (the ring: normal / coal low / ore low / coal out)

## What each AFTER frame shows
| Screen | Capture | On screen after |
|---|---|---|
| 1 Walking, cold | ui_1_walk | Ring "COLD" (no sub word), hotbar, "Stage 2" + thin bar + "2,000". The lab hint has faded (once-hint) |
| 2 Lit, walking | ui_6_lit_walk_away, as after the fix | Ring = hot time "4:53" + arc, hotbar (copied 1:1 from ui_1; it comes back with the fix), quiet objective. The rev gauge, SmeltLine, trays plate and "+30" are gone |
| 2+ Starving alert | crops of frame 2 | One icon on the ring, no words. Coal or ore **low**: amber, pulses. **Out**: red (the engine goes cold), pulses |
| 3 Raid | ui_8_raid_later (after the first raid, so no key hint) | Crosshair, one plate with 10 health cells + ammo "45 /225", small ring with the hot time. The SmeltLine, key hint and the words "HEALTH" / "carry 0" are gone |
| 4a Stall | ui_9_stall | Flash "ENGINE STALLED" (2 words), an empty spin bar with 6 pips, "F Crank", ring "COLD". The trays plate, sentences and POWER x0.5 are gone; CARRY 0 auto-hides |
| 4b Crank | ui_10_crank | The spin bar a quarter full, 2 of 6 pips lit, "F Crank" |

**Not drawn**, because there is no capture (not invented): the threat arrow, raider hits, break-in and Power Stroke.

**Words on screen, before → after:**
- walk: 40 → 3
- lit walk: 25 → 3
- raid: 30 → 2
- stall: 45 → 6
- crank: 40 → 4

## Checked against locks (`reports/Studio - Locked.md`)
**Kept:**
- **ui-hud-v1 A / -final:** four corners; the hotbar as low as possible and unchanged (ui-hotbar-icons-m1 A).
- **ui-carry-autohide:** CARRY hides when it isn't changing.
- **C4:** a key cap + one verb ("F Crank").
- **#41:** no raid banner.
- **rev-gauge-hud:** no gauge off the lever.
- **Accent #F2B226:** on the objective tick and bar.
- **No casino words:** "BASE 60%", "+30", "score" and "bonus" are all gone.

**Locks and live features this bends (for one director card):**
1. **Trays plate** (FUEL / ORE / BARS / STAGE, top right, always on in the HUD v1 card) → on demand (hold Alt, or the engine window). Its STAGE bar moves into the objective line.
2. **SmeltLine** (smelter v02, centre of the screen; not a lock row, but live since 12-05) → gone from the centre. Its hot time moves onto the engine ring; the rate, ore and coal go on demand. The hot time is the timer in the final push design, so the GM and Systems should hear that it now lives on the ring.
3. **Engine ring content** (HUD v1 card: word + sub word) → one word when cold, the hot time when lit, plus the new starving icon. The Noise dots are unchanged.
4. **Objective line** (HUD v1 card: the full sentence "Wake engine stage 2: smelt 2,000 bars") → "Stage 2" + a thin bar + "2,000".
5. **Bottom-left plate in a fight** (HUD v1: "HEALTH" + number + "carry") → cells + ammo, no words.
6. **POWER x0.5** (part of the HUD v1 bottom-left plate) → cut; it becomes a once-hint (the COLD ring already says it).
7. **Red for "coal / ore out"** on the starving alert. I count it as danger (the engine goes cold), so it fits "red = danger only". The director may prefer amber for both; please flag it on the card.
8. **Crank text** (the hand-crank progression wording) → the spin bar + pips + "F Crank". The tip "tap with the chuff" becomes a once-hint.

## Approved 6 Dec (lead-hud-less-info: yes, build it): engine ring colour states for Coder 1
| Engine state | Ring colour | Content |
|---|---|---|
| Normal (lit, running) | Yellow (accent #F2B226 arc, text #F0C878) | hot time + arc |
| Bonus phase (final push: revved into the red for the multiplier) | **Red** (#DC3C2D arc + text) | bonus time left + arc |
| Gone cold | **Ice**: blue #78B4EB with a white #F0F6FF rim/frost edge | one word "COLD" |

**Priority when two are true:** bonus red > cold ice > normal yellow. The starving icon sits on top of any of these.

**My reading of "bonus phase reads red first, yellow in normal":** when the bonus phase starts, the ring turns red at once and stays red while it lasts, then goes back to yellow. This is the director's own exception to "red = danger only"; the Lead confirms it with him.
