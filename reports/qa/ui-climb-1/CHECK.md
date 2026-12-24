# Check: UI-CLIMB-1, foot and far views redone (third check)

**PASS WITH NOTES.** The pictures show what the page says, and the bad news about the night is said openly.

Checked at `9ad89ba80`: the page, the sheet, pictures 2 to 8, the stills and `ui_climb_2_render.py`. I did not render them again.

1. **The wall stands alone.** Every far picture shows one short piece of cliff with the notch in the middle, and the camera points almost at it. In the game the line runs on past both sides. The page says nobody who does not know the way has looked. It does not say that the wall is only a short piece.
2. **Pictures 6 and 8 do not say that the notch is not built.** Picture 7 does. The twice as big notch is only Art's shape test. Seen alone, 6 and 8 look like today's kit.
3. **The night at 25 m is as bad as the page says.** In `foot25_night.jpg` I can find only a faint heap, no steps and no notch. That still is on the sheet only.
4. **Your pixel numbers differ a little from Art's.** At 120 m the page has 13 and 23, Art has 12 and 23. Your camera stands behind him, so this is no fault. One line saying so would stop the question.

Holds up:
- By day the claim is on the safe side. The pictures put the cliff foot at the height of the crash. The real cliffs seen from the crash stand 14 to 41 m higher, where the fog is thinner.
- Notch, white steps and heap lie on one line at 13 m and at 26 m.

**For the Lead:** two questions stay open with the director: marker or none, and whether the hand way gets a light at night.

---

## Older check: UI-CLIMB-1, the screen while he climbs

## Second check, `50c01d104`

**PASS.** All six notes are answered. I read the page and the changed sheet texts, and opened `5_fell_1080p.png`.

- The empty glass stays while he falls and on the ground, with the white mark at 30. The mark is named as a proposal.
- Resting on the wall, 15 in loose snow, the shake at 0.22, the faint view from 150 m and "only way A" are all on the page.

Still the director's: marker or no marker at the hand way.

## First check

**PASS WITH NOTES.** The numbers you asked about are right. One rule goes against a decision: the glass must not go away when it is empty.

Checked at `95b9a9cdd`: the page, the sheet, the five whole screens and the scripts. I compared the numbers with the game's settings on Coder 6's branch (`dfbef6fb5`). I ran no Unity.

1. **"Empty: the glass is gone at once" goes against a decision of 24 Dec.** "The stamina glass shows on the ground too" (DECISIONS line 23, SYS-STATE-1 section 6).
   - After the fall his stamina is empty and he is out of breath until 30. The glass is then the only thing that tells him, because the sign was cut.
   - UI-SIGNS-1 draws that glass, with a white mark at 30.
   - So `5_fell_1080p.png` and the sheet part "he lets go" should show it. The page should say if it hides while he is in the air.
2. **The table leaves out that he can rest on the wall.** On a face of 42-60 degrees the game gives back 1.5 stamina a second when he holds still (`handsRestRegen` 0.3 times 5), without the 2 s wait. Over 500 he gets nothing. So the glass also fills on the hand way itself, and "the glass that fills" does not only mean a shelf.
3. **A 4 m fall costs 30 only on hard ground or thin snow.** Loose snow deeper than 0.3 m halves it, so 15 (`FallRules`, softShare 0.5). The picture is called "He hits the snow".
4. **The first con leans on a sign that was turned down.** "The shaking arms must say it first." The director found the shake too much on 23 Dec, and their own setting is now 0.22 of full strength. Nobody has shown that a player notices it. The page should say so.
5. **How the way looks from far is not on the page.** It is shown from 13 and 26 m only. At 150 m it is still faint: 5.6 grey steps from the rock beside it (my ART-CLIFF-1d check). That matters for "no marker".
6. **Only way A is drawn.** Way B has a different shape. The page does not say it.

Your three questions:
- **The table's numbers: right.** 50, 30 and 14 are the game's warning steps. A rest gives 5 a second after 2 s. A 4 m fall costs 30, with note 3.
- **The proposals are named as proposals** on the sheet: 75, 50 and 28, and "gear halves it". They follow from SYS-CLIMB-1 (costs of 25, 50 and 72). 87 is the game today. The page itself names only the gear.
- **No marker breaks no decision.** I found none for or against a marker at a hand way. It is an open choice for the director, and the page rightly calls it "my pick".

Holds up:
- The glass instead of the thin line 1A is right. The director replaced it on 23 Dec (DECISIONS line 46). The Lead's order was old there.
- Red under 30 agrees with the game's own warning.
- The strip against the rock: I measured the same 1.7, 1.5 and 1.5.
- The whole screens say "MOCK-UP, not a game screen", and say what is Blender and what is cut out.

For the Lead:
- Marker or no marker at the first hand way is the director's choice. The page gives three ways.
- The cliff lines are not decided. The page does not say it.

Not proved: whether a player sees the glass while looking up. Nothing here was played.
