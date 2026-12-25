# Check: LD-GIANT-5, saddle, start and tier borders (Level Designer)

**SEND BACK, for one claim.** Tier borders still run as one even curve for more than 400 m, on 50 of 50 seeds. The crown, saddle, start and straight-line rules hold.

Checked at `7e5cc7a9a`, park read to add 259. I counted again from the tool's own 50 finished maps, with my own code. I opened all three pictures. The land is the 12 km land in the LD tools, not the game's land.

1. **"The longest evenly curved run is 390 m" is wrong.** By the page's own words, "within 10 m of a circle's arc", I find 493 to 767 m. The middle seed has 602 m. The longest is on seed 35. I used the tool's own limits too: a circle of 300 m or wider, turning less than half way round.

![Three pieces with their circle](arc_pieces.png)

2. **Why the tool misses them.** `curve()` in `border_straight.py` tries one averaged circle for each piece. That is not the circle that lies closest. On seed 7 its circle is 12.3 m off, so the tool refuses the piece. Another circle stays within 9.7 m over 653 m. The tool also gives up on a starting point if the first 300 m fail.
3. **The bending uses the same measure, so it could not see them.** The page's author warned of this. My counts step along the border, so they are lower limits.
4. **The page does not say that circles under 300 m are left out.** That limit stands only in the code.
5. **The test of a third sub-biome in tier 4 has no file on main.** "One patch over 64 ha in 12 seeds, at 66 ha" cannot be checked from the page. Add 254 already says yes to it.
6. **B is shown on three seeds only.** The page says the 50 seeds are still to be counted. Add 254 chose B, so the saddle numbers here will not stay.

**Holds up, by my own count:**
- Straight tier borders: 390 m at most on 50 seeds.
- The top is tier 4 and Dark crown on 50 of 50 seeds. Tier 4 is 10.6 to 16.4 km².
- The lowest saddle is 55 %, seed 48. None is under half. My measure differs from the page's by 2 points at most.
- Boss 4 is 5.0 to 8.6 km, middle 6.5 km, always on foot.
- Patches over 64 ha: 10 a seed, 6.4 of them in tier 4, 518 ha at worst. The page says plainly that this order is not met.
- The cost of the borders: land changed, made harder, made easier and too low agree on the five seeds I ran (1, 7, 20, 34, 48).
- `starts.json` has all 50 seeds, 15 to 36 %. I read these and did not count the view again.
- My five notes on LD-GIANT-4 are worked in.

**Not checked:** the light's share, "no better than chance" for the cuts, and that the tower is under 4.5 km on foot.

**For the Lead:** add 254 accepted "<390 m runs". That is true for straight runs only. LD-GIANT-6 changes tier 4 and the crown anyway, so the repair can go into it.
