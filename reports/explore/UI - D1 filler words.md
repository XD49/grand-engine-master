# UI: player words for the three D1 fillers (explore, PROPOSED)
**UI Designer**, 2026-12-03. For Systems' card `of-sys-d1-fillers` (office/systems `reports/explore/Systems - Dead spot D1 fillers.md`). GM checked them on 2026-12-03 and changed "fog" to "smoke". Nothing here is locked; it waits for the director's answer on the card.

## The rule for all three
- **One line, shown once,** in the **tutorial hint slot** (HUD v1 piece 1c), under the objective.
  - Timing: 1.5 s + 0.3 s per word, at least 3 s.
  - Each line also goes into the codex log.
- **Never during a fight or a rev.** If `Fight.On` or `RevGauge.Shown` is true, the line waits until both are false. This is the same rule as the cold line in spec §11B.
- **What the slot never does:**
  - it never takes over the objective line: the objective stays "Wake the next stage";
  - it never uses the prompt band;
  - it never flashes in the middle of the screen;
  - it never uses an L0 moment word.
- **Style:**
  - sentence case;
  - no "!", no numbers and no timer;
  - no casino or luck words;
  - red only where there is danger (none of these three).
- **The world tells it first:** the stolen sacks, the frost creeping in, the groan and compass ping. The line names what the player is already seeing.

## The three lines
| # | Event | Systems draft | **UI final (pick)** | Words | When it shows |
|---|---|---|---|---|---|
| 1 | The Snatch (~16 min) | "Bars taken. Follow the trail?" | **"Siphons took bars. Their trail leads into the smoke."** | 8 → 3.9 s | when the Snatch raid ends (`Fight.On` false), if at least 1 bar was dropped on the trail. If none was dropped, nothing shows |
| 2 | The Cold Snap (~20 min) | "The cold bites. Keep shipping." | **"The cold bites. Keep it fed."** | 6 → 3.3 s | at the start of the Snap. If a raid is on, it shows when the raid ends, but only while the Snap is still running |
| 3 | The Spilled Hauler (~24 min) | "A spill, out past the edge" | **"A spill, out in the frost. Gears and copper."** | 8 → 3.9 s | when the hauler spawns, together with the groan and the compass ping |

## Why these words
1. **The Snatch**
   - **A statement, not a question.** Following the trail is optional, so the line tells the player what's there and lets them choose. A "?" on the HUD reads like a dialogue choice, which we don't have.
   - **"Siphons"** names the thief, which the Log already shows after the first raid. "Bars" is the locked tray word (BARS).
   - **"Into the smoke"** points where the nest will be, with no map mark. (GM: raiders come out of the Cold Smoke, Locked ch5; "fog" is only a weather and look word.)
2. **The Cold Snap**
   - **"Keep it fed"** repeats the cold line (spec §11B, "Keep it fed. A cold engine…") and the tutorial's "Feed it again". The player gets one verb for the engine, and "shipping" isn't a word on screen yet.
   - "The cold bites" is Systems' words and it's engine-plain, so it stays.
   - **No "cold snap" name, no countdown and no new widget.** The strip just drains faster, and the frost and the needle show the rest.
3. **The Spilled Hauler**
   - **"The edge"** is our design word; the player sees **frost**, so "out in the frost" names what's visible.
   - **"Gears and copper"** tells the player why it's worth the trip (research is waiting on these). It names the material with no number, and it doesn't say "loot" or "treasure".
   - **The world label stays "Spill"** (the Alt labels, spec §8A), as Systems asked.
   - **No danger word about strays.** The strays are the world's own tell. The hint doesn't warn, so red stays unused.

## Other wording (not picked)
1. "Bars stolen. The trail leads out." (shorter, but "out" is vague).
2. "The cold bites. Feed it." (sharper, but it reads like a command at a moment that isn't urgent).
3. "Spill past the frost line." ("frost line" is a design word, and "Gears and copper" is the reason to go).

## Open
1. GM checked all three (2026-12-03). "Siphons", "frost", "copper" and "spill" are OK, and "fog" is now "smoke".
2. If the director prefers no hint for the Snatch (the world trail alone), line 1 drops and the other two stay.
