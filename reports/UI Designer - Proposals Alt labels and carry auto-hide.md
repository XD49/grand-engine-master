# UI Designer: two proposals for the director (Alt labels, carry auto-hide)

UI Designer, 2026-12-02. These come from the HUD research (proposals 2 and 4). The Lead puts them on a card when the board has room. Each has one picture.

## 1. Hold Alt to see what is inside everything (proposal 2)
- **Picture:** `reports/board/img/UI Designer - Proposal Alt labels.png` (script `tools/ui-mockups/altlabels.py`).
- **The idea (Factorio's alt mode):** hold Alt, and every tray, basin, drill and inserter on screen shows a small world label.
  - Trays, basins and drills show what they hold and their cap.
  - Inserters show where they move things.
  - The building state icon rides at the front of the label.
  - Let go and the labels fade (0.15 s).
- **Why:**
  - The top-right tray plate stays at three rows.
  - Any detail is one key away, on the thing it describes.
- **Rules:**
  - It is a hold, not a toggle; a toggle can be an option in settings.
  - It is off in fight mode.
  - Labels never cover the player or the prompt band.
  - Labels are 20 px at 1080p on a haze plate.
- **Cost:**
  - Coder: one world-label pass, using the counts the buildings already have.
  - Art: none.
- **Draft card question:** "Hold Alt to show what is inside every building?"
  - **A.** Yes, hold Alt (recommended).
  - **B.** Yes, but as a toggle.
  - **C.** Not now.

## 2. Carry hides itself when nothing changed (proposal 4)
- **Picture:** `reports/board/img/UI Designer - Proposal Carry auto-hide.png` (script `tools/ui-mockups/carry.py`).
- **The idea (PS2-era Jak and Ratchet games):** the bottom-left carry plate shows only when it matters. Otherwise it is hidden.
- **When it shows:**
  - for 3 s after you pick up or drop, with the change (+6), then it fades over 0.3 s;
  - while you are at 80% of the cap or more, in amber; at the cap it reads FULL in white-heat;
  - while Power is below 100% or in a blackout (as today);
  - at a tray or basin with E;
  - while TAB is open;
  - always in the tutorial's first 3 steps.
- **Settings:** an "Always show carry" option.
- **This changes the locked HUD v1.** Corner 5 said "Carry always", so it needs the director's yes.
- **Cost:**
  - Coder: one timer and two thresholds.
  - Art: none.
- **Draft card question:** "Hide the carry number when it hasn't changed?"
  - **A.** Yes, auto-hide (recommended).
  - **B.** No, keep it always on.
