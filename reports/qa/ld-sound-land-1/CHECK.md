# Check: LD-SOUND-LAND-1, mended lands (Level Designer)

**PASS WITH NOTES.** The dry holes, home's hollows and the cut coast are gone on all 50 lands by my own count. My five notes are worked in.

Checked at `2ef30f6c1`, 26 Dec, park read to add 397.

1. **"A mended land is a little different" is too small.** About 14 % of the middle land moved by more than 1 m, 31 % on seed 9. Seeds that had no plug changed as much. Details: [LD-DAUGHTERS-24](../ld-daughters-24/CHECK.md), findings 3 and 4.

**Not tested:** the mended land on Mono, two PCs, a built game.

---

## Older check

### Check: LD-SOUND-LAND-1, does the 12 km land drain, fit its grid and repeat (Level Designer)

**PASS WITH NOTES.** The three faults are real and my own count finds the same numbers. The named cause of the .NET and Mono difference is not proved, and one run that bears on it is missing from the page.

Checked at `dd25a89fa`, 26 Dec, park read to add 349. I recounted the hollows, coast and rivers on the 50 stored lands with my own script. I compared the stored .NET and Mono lands, and opened all five pictures.

1. **The cause in part c is worked out, not tested.** `README.md` says "here my break is one thing: float steps that are not cast back". `ld-handover-1/README.md` section 8 calls the missing casts "the first cause to mend". No run added the casts and compared again. What is shown: the sine group is not the cause, and the game's land, which has the casts, matches.
2. **A third Mono run was made and left out.** The Level Designer also ran Mono with `-O=float32` on seeds 1 to 3. The lands came out byte for byte as without it, so they still differ from .NET. It neither proves nor rules out the casts. A reader who is told the cause should know it was tried.
3. **The outlet cell lies on the land on 25 seeds, not 24.** Seed 34 has it there too, but no hole. The page and the build spec (line 65) both say 24. So an outlet on the land does not always make a hole.
4. **The hole sizes include lakes the generator already has.** The 118 ha of seed 17 is 102 ha of dry ground. On seed 39 it is 39 of 110 ha, on seed 48 it is 28 of 66 ha. The page calls the whole area a dry hole.
5. **113 of 400 is the widest reading of "a river through the square".** It counts a touch anywhere in the 49 m. Within one cell of the middle (29 m) it is 88. In the middle cell itself it is 41. The page says some only touch a corner, but not how many.

**Holds up:**
- 22 holes at river mouths and a trace on seeds 14 and 23. The depths match to 0.1 m.
- 19 homes with a hollow, 18 over 1 m, 13 over 2 m, starting 75 to 136 m from home, with the same depths and areas on every seed.
- No hollow with any other cause.
- Still Lake's daughter stands in the hole on seeds 3 and 7. The rail crosses it on 3, 7 and 10, the masts on 3 and 7.
- 113 squares, with the same split over the places.
- The coast keeps 2 cells from the grid on all 50 seeds. The uncut coast passes 187 of 200 sides, by 22 cells (216 m) at most. The two larger grid sizes are right by arithmetic.
- Mono against .NET: 931,442, 598,903 and 664,062 cells differ, by 7.5, 6.5 and 1.5 m at most. The game's fingerprints for seeds 1 to 5 are the same, on the same `ValleyNet.cs` as `3c907c0f7`.
- The game's `AllDrain` counts the outlet as drained, as the page says.
- The first line says this is not the game's land.

**LD-HANDOVER-1 read again at `44b735470`:** notes 1, 3, 4 and 5 of my older check are mended. The direction formula is the tool's. Note 2 waits for the Lead.

**Not checked:** the length of straight coast by the page's own rule (my rougher count gives 3.3 to 7.0 km against 2.9 to 6.6), the hectares lost in ways 1 and 3, the 44,000 m³, the placement table in section 8, and the two new counts of the mother's wall on the foundry page.

**For the rebuild the Lead ordered (add 349):** nothing is mended yet, so all 50 lands need the same three counts again. A larger grid also shifts the noise unless the code counts from the middle, as the page says.
