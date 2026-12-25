# Check: LD-GIANT-6 third version, the summit and eight boss places

**PASS.** Both claims I sent back are mended, and they hold by my own count on all 50 seeds.

Checked at `ab85ba19d`, park read to add 314. I counted again from the tool's 50 finished maps with my own path search, and opened all five pictures. The land is the 12 km land in the LD tools, not the game's land.

**The points I sent back:**
1. **He can walk in the places: closed.** The least is 60.2 %, in one piece with the middle in it. 45 of 400 are under 75 % by my count. The page says 43, because it rounds first.
2. **The walk to the summit: closed.** It is now counted on every seed, by hands and on foot. No place off the path is nearer than 1.11 km to any walk.
3. **"On the way out": closed.** The page says that it is only an order of walks, with the counts.
4. **The closed cliff band: closed.** Question 1 now tells the director that it would be an exception to two of his answers.
5. **Middle to middle: closed.** The page gives both distances, 1.52 km and 0.97 km.

**Holds up:** every table number matches `eight.json`, `sight.json` and `dip.json`. The weak points give the bad numbers openly.

**Not checked:** I did not count the views again, and I did not test the claim that the land is the LD-GIANT-4 land byte for byte.

**For the Lead:** this passes the version at `ab85ba19d` only. The rebuild on your picks (add 314) moves places, so it needs a new count.

---

## Older check

### Check: LD-GIANT-6, the summit and eight boss places (Level Designer)

**SEND BACK, for two claims.** Some boss places are cliffs he cannot walk in. And the distance from the walk to the summit was not counted on 35 of 50 seeds. The rest of the count holds.

Checked at `a4a77132a`, park read to add 278. I counted again from the tool's own 50 finished maps and walk fields, and opened all five pictures. The land is the 12 km land in the LD tools, not the game's land.

1. **"He can walk to all eight, no climb is needed" is true for one spot only, not for the place.** On three seeds he can walk in 2 % or less of Wind Gap: seeds 13, 33 and 37. About half of it is ground he cannot reach at all, even with bare hands. In all, 14 of 400 places are less than half walkable, on 13 seeds: 3 Wind Gaps, 8 Long Spurs and 3 White Tables. The page does not say it.

![Three places](place_walk.png)

2. **Why.** `eight.py` asks for walkable ground at the one spot (`W` in `pick8`). `grow()` then fills 15 ha without asking if he can stand there. So the spot can lie on a strip about 10 m wide.
3. **"Off the path means 1 km or more from every walk ... and to the summit" is wrong on 8 seeds.** Place 8 is 31 to 666 m from the walk to the summit on seeds 8, 10, 19, 30, 32 and 44. Place 6 is 326 m from it on seed 33 and 641 m on seed 37.
4. **Why.** The tool looks for walkable ground within 260 m of the summit (`rim<=260`). On 35 seeds there is none, and then it leaves the walk to the summit out without a message. So "all the placing rules hold" on 50 of 50 is not so.
5. **"On the way out" only means the order of the walks.** The page does not say so. Place 5 is over 1 km from the walk to the summit on 49 seeds, and place 7 on 48. Place 3 is over 1 km from the walk to place 5 on 36 seeds. The page calls the same distance "off the path" for the other four.
6. **Question 1, answer A, goes against two answers of the director, and the page does not say it.** "Every cliff keeps at least one path walkable barefoot" is his rule (`radar-and-charger-answers-12-25`). On 24 Dec he turned down closed cliff lines as a gate: "Cold is the main thing" (`cliffs-free-loot-on-cliffs`). He may make the summit an exception, but the question must tell him that it is one.
7. **Small: "1.5 km apart" is from middle to middle.** From edge to edge the nearest pair is 0.94 km apart.

**Holds up, by my own count:**
- Every table number matches `eight.json`. All 400 spots lie in the right tier.
- Middle to middle, the two of one tier are 1,525 m apart at least (seed 6, tier 4).
- Each walk on the way out is 1.50 times the last or more.
- Never more than two in one sixth. Five sixths are used on 41 seeds, six on 9.
- The summit is 4.9 to 8.2 ha, in tier 4 all round, and bare hands reach the top on 50 of 50.
- Weak points 2, 5, 7 and 8 are counted right.
- The saddles in `saddle.json` are 35 to 49 %.

**Not checked:** the views from 500 m and the saddle heights themselves. I only read those numbers.

**For the Lead:** add 276 takes the closed cliff band as the pick for the summit. Point 6 is about that question to the director.
