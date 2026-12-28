# Check: ART-CLIFF-4, the cliff kit for the game

**PASS WITH NOTES.** The solid shapes work. Take the files from `a93ac5330` or later. In the first push the snow could turn to bare rock.

Checked at `16d229faa` and `a93ac5330`: the page, the sheet, the three board pictures and all 44 files. I read the solid shapes back and ran `check8`, `check5`, `check2` and `check6` again, with every top wearing its snow cap. I added tests of my own. Not run in Unity.

1. **The first push had wrong snow marks. Art has fixed it.** By the shader's rule, 20-23 m2 of each hand-way cap could draw as grey rock, and 1-7 m2 of every other snow piece. At `a93ac5330` it is 0 on all 14. The shapes did not change, so my climb tests hold for both.
2. **Rule 10 is needed, and now there is proof.** Way A's top piece (A3) over way B's middle piece (B2) cannot be climbed at 2.9 m of reach. He stops at 14.4 m. At 3.2 m all six mixes work. The page says the new way B "is not tested mixed". Write "never mix" with this reason.
3. **"The surface moves 7 cm at most" is not right for five pieces.** The solid is up to 19 cm from the drawn rock on Hand_A2, 14 cm on In_Row1, 12 cm on Ledge_4b, 10 cm on Ledge_2 and 8 cm on Hand_A1. It is only one or two points on each, and the climb tests pass.
4. **Rule 12: Ledge_4b opens at about 0.8 m of snow, not 0.9 m,** at 3.2 m of reach. He gets onto the ledge and no further. Ledge_6 still holds with 2 m of snow.

Answers to what Art did not test:
- **A drift does not help him up an end piece.** I tested row 1 on flat ground, both ends, beside a plain wall, Ledge_4b and Ledge_6. The highest he gets is 1.8 m, on the drift itself. Drifts on the banks of rows 2 and 3 are not tested.
- **Ledge_4 and Ledge_2 right beside a hand way are safe** in rows 2 and 3.
- **Snow caps open no way up** on any straight wall, corner or end.
- If the ground buries a hand way by up to 1.5 m, he can still climb it. Rule 21 is the safe side.

Holds up:
- 44 files, each with its drawn mesh and its `COL_` mesh. All sides meet, worst gap 0.000 m.
- The triangle and pixel numbers match. The inner corner for row 3 is 53 px per metre, under our 64, and the page says so.
- The three board pictures say "Blender mock-up, not the game".
- **ART-BANK-1's snow marks are fixed too** (`a93ac5330`). By the same rule I find 0 m2 at risk on all 23 drifts. Its page now gives the 2.1 m width and the three places Coder 3 must check, and its pictures are labelled.

For the Lead:
- Still open: about 6 million triangles for the whole line, and there is no far version yet.
- The way up beside the cliff is open until the ground blocks it.

Not proved, and the page says so: Unity, our own ground, the snow shader, his jump, the game's ledge finder.
