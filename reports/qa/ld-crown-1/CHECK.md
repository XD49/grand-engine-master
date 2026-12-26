# Check: LD-CROWN-1, the new top (Level Designer)

**Notes read again at `3c881278c`, 26 Dec: all five are settled.** I ran `crown_draw.py measure`: it prints the two tables on the page, and the grid results are the same as mine. What stays open is said on the page: on the land as it is (9.8 m) the band does not close the top, and dip B is open at 62 degrees.

**PASS WITH NOTES.** The pictures and the open question are honest, and the Decided marks match the director's answers. The cliff band closes the top only on the fine grid it was tested on.

Checked at `0b60e1036`, 26 Dec, park read to add 402: the page, both pictures (opened), `crown_draw.py`, the marks on the four pages. I ran the band again on the two stored seed 1 lands, with my own walk test. Nothing was run in the game.

1. **"With the band they cannot" holds only on a 2.45 m grid.** The land keeps one height per 9.8 m (LD-HANDOVER-1, line 40).
   - On the 9.8 m grid bare hands get through again. With the deep dip it is open in all 16 ways of laying the grid. With dip B it is open in 12 of 16.
   - On a 4.9 m grid it is open in 1 of 4, with either dip.
   - So the band cannot be put into the 12 km land as it is drawn. The page does not say this.
2. **With dip B there is almost no room to spare.** At 60 degrees the top is closed. At 62 degrees it is open, on the same fine grid. The game's bare-hand limit is exactly 60 (`FreeClimbSettings.cs` line 73). The deep dip stays closed at 65.
   - So "the band is the same for both" is true of the recipe, not of how well it closes.
3. **I could not repeat the height numbers.** The page says 44 m in the middle case, with under 35 m and over 80 m for the outer quarters.
   - Inside the blue band I get 33 m, with 25 and 46 m. Counting all steep rock within 40 m of the band's foot I get 61 m, with 35 and 110 m.
   - I found no direction without rock over 60 degrees. The page says there are some.
   - The page does not say how it measured, and the tool in the repo does not print these numbers.
4. **The pictures do not say that the band is only drawn in.** They say "not a picture from the game". The page says no land has the band. The picture alone, as sent to the director, does not.
5. **Two pages still say six daughters in each tier.** The director opened that again on 26 December (park add 399).
   - `ld-daughters-24/README.md` line 5 gives "six in each tier" as decided.
   - `ld-handover-1/README.md` line 319 has it as a test.
   - `foundry-rules-1` says nothing is built again without a new order. A new count of the split is now ordered.

**Holds up:**
- Bare hands reach the top before the band, on both lands.
- The top stays 1,042 m over the start. The crown is 293 m across with dip B and 288 m with the deep dip.
- The two answers do disagree. 03:40: "I like the last version more". The card later: yes to all four, with dip B. It is rightly left open.
- The Decided marks on lines 4, 8, 11, 15, 20 and 24 match park add 368. The mast-line-only part is rightly still the Lead's.
- "One band of cliff" and the names and split "as a first split" were on the card he said yes to.

**Not checked:** seeds 2 to 50, the 40 to 55 m band that was dropped, and whether the game would lay finer ground over the band.

**LD-DAUGHTERS-24 is already checked:** PASS WITH NOTES, `reports/qa/ld-daughters-24/CHECK.md`, main `dbcf6f1d0`.
