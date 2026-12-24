# Check: UI-VEH-2, the engine shows its heat and fuel on the vehicle

**PASS.** The corrected page answers all my notes.

Checked at `78cc07bee`: the page and what changed. The sheet and the feeding picture I opened one step earlier, at `81d5d2282`.

- **The "F feed" key is gone** from the page, the sheet and the picture. He lays the log in by hand, as decided.
- The page, the sheet and the picture say what is not in the game: the firebox, fuel for the engine and the three signs.
- **My "send back" was late.** I checked `fb6eea2cc`, and the key had been gone from main since 15:17.

**Not proved:** the contrast numbers, and how it reads while the sled moves.

---

## Older check

### Check: UI-VEH-2, the engine shows its heat and fuel on the vehicle

**SEND BACK, for one thing: the feed key.** The rest holds.

Checked at `fb6eea2cc`: the page, the sheet, two of the four whole screens, and the vehicle code on `coder4/veh-2`.

1. **"Presses F, as at every fire" goes against a decision.** `fire-status-and-forecast`, 24 Dec: "no feed key, feeding stays by hand". The key "was an invention of the UI mock-up". The page has it in the text. The sheet has "F feed, as at every fire", and `2_feeding_1080p.png` shows the key.
2. **No line says that this key is not in the game.** The same file asks for that line. I found no key for fuel in `VehicleHost.cs`. There R sets the sled upright, T is the engine and E is getting on and off.
3. **The pictures at riding distance cannot tell 4 slots from 5.** The sheet says so. The page's list of cons does not.
4. **Page and sheet differ on three layers of logs.** The page says "I expect all of them gone". The sheet says "he sees nothing". It was not drawn.

**Your two questions:**
- **The camera is right.** 5.5 m back, 2 m up, 1.5 m more when towing, and the view 70 degrees, 10 wider at top speed. The 74 lies between.
- **The approved answers stand.** The sign shows only when a machine has noticed, and the engine with the red bar only when it is nearly broken. I know of the approval only as "yes to both questions".

**Holds up:** it answers his words "On the vehicle itself" and "where we refill the fuel". The additions are named. The whole screens I opened say MOCK-UP and what is not Art's. Cons come first.

**Not proved:** the contrast numbers, and how it reads while the sled moves.
