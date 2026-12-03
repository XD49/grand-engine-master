# GM: tutorial step 7 reword (Systems flag S1)
**GM, 2026-12-03.** Everything here is PROPOSED; UI owns the on-screen text and where it shows. The source is `wt-systems/reports/explore/Systems - First hour pacing sheet.md` §2, S1 and the "mention cold once" note.

## The problem
- Step 7 today reads "Feed it again before it cools" (playtest logs, 2026-12-02).
- "Before it cools" tells a new player to hurry. With heat carry-over, an instant re-ignite starts the rev at about 72, just under the red. So at 2-3 minutes the line points the player at a 25 s meltdown before they know what heat is.

## Step 7: the new line
| Pick | Line | Why |
|---|---|---|
| ★ | **"Feed it again. Keep the needle out of the red."** | It drops the hurry. It teaches the Lectern's red zone (Locked dial) at the first moment it matters: the needle and the red are the Burnout's warning. Engine words, no number |
| 2 | "Feed it again while it runs." | Systems' example. It's calm, but it says nothing about the red |
| 3 | "Feed it again, then rev with care." | Soft, but "with care" is vague for a first-time player |

## The cold line (shown once)
- ★ **"Keep it fed. A cold engine runs your machines at half speed."**
  - This is the A1 rule: half-speed factory when the engine goes cold. It's a warning, not a fail.
  - Best place: the first time the strip shows "cooling", or as the hint during the drill steps (8-11). That is UI's call.
  - Word rule: the engine "goes cold"; it isn't "the Stall" (that's the cracked, mythic word). The gap in ch11 about the cold word stays open.

## Rules checked
- Sentence case, no "!", no numbers, no casino words. "Needle" and "red" are already Lectern words (ch3, Locked v02).
- Both lines fit with Systems' knob `carry_frac_first_ships`. The text is safe with or without it.

## Gap found (not fixed)
- Tutorial step 2 reads "Fill the fuel and ore basins", but the Locked on-screen word is **"tray"** (ch3 card 1: "On screen: tray"). "The Intake Basins" is also still on a names card waiting for the director. Flag to UI/Home Coder: once the card is answered, step 2 should use the decided word.
