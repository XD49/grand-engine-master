# Check: ART-CLIFF-3, the cliff in a snow hillside

**PASS WITH NOTES, second look, at `1f234039d`.** Only the sheet changed: it now says nothing may stand on a Top piece. Art pushed this before reading my notes below, so all six are still open.

I ran my snow and neighbour tests again with Art's stricter floor rule. The results are the same: Ledge_4b is reached from about 0.9 m of snow, and from the cone of a hand way with no snow.

---

## Older check: ART-CLIFF-3, the cliff in a snow hillside

**PASS WITH NOTES.** The pieces hold in the test. The new lowest ledge is much easier to reach once snow lies, and the page does not say so.

Checked at `3d78c73a9`: the page, the sheet, both board pictures, the models and `check6.py`, run again in Blender. I added tests with snow and with a hand way beside the ledge. Not run in Unity.

1. **Ledge_4b can be reached from about 0.9 m of snow.** Its floor is 4.2 m up, and bare hands reach 3.2 m. The old Ledge_6 at 5.6 m still held with 2 m of snow in the same test. He gets onto the ledge and no further: I found no way on to the top. The page only says that snow is left out.
2. **It breaks a rule in LD-CLIFF-2.** Line 43 there allows the bottom row to be buried by up to 2 m, because the first ledge is 5.6 m up. With Ledge_4b that is about 0.9 m, snow included. One of the two pages must change.
3. **Right beside a hand way he steps from the cone onto Ledge_4b, with no snow at all.** This holds for way A and way B. The page has no rule against it. LD-CLIFF-2 line 44 asks for two plain pieces on each side of a hand way. The demo line in both board pictures has only one between the way and the ledge.
4. **The board pictures do not say what they are.** The hillside is a mock-up, and `hill_day_line48_60deg.png` and `hill_night_line48_60deg.png` carry no words. Write "Blender mock-up, not the game" on them.
5. **60 degrees is not our game's view.** It is 70. See ART-CLIFF-1c, note 1.
6. **He may walk up beside the cliff,** as the page says. Then the cliff stops nobody there. Our ground must solve this, not Art's pieces.

Holds up:
- 0 holds off the ledges in every wall of `check6.py`, both ends from four turns included.
- All 34 joining sides meet, worst gap 0.0000 m.
- Ledge_4b is 5.9 m wide and 3.3 m deep, as the page says.
- The new tops beside a hand way open no other way up.

Not proved, and the page says so: Unity, our own ground, curved lines, lying snow, his jump, the game's ledge finder.
