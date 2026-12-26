# Check: LD-DENSITY-1, round two: the corrected walks and the spread landmarks (Level Designer)

**PASS WITH NOTES.** The walk numbers now hold. I counted them again from the stored walks with my own code. But the page does not say that the walk up gained nothing, and it does not compare itself with the director's own number for how often something is in sight.

Checked at `fab109ff1`, 27 Dec, park read to add 462. I opened all four pictures. I used the stored runs behind the page; I did not build the lands again. Study land, not the game.

1. **The walk up did not get better.** For the 49 walks up, the middle longest stretch with nothing is 19.3 minutes before, 20.9 when things are moved, and 19.3 with the 12 wrecks. 41 % of them still have more than 20 minutes. The whole gain is on the five walks outward: 25.4 to 15.0 minutes. The page gives only the two kinds together.
2. **One walk went from 5 to 49 minutes.** It is the walk up on seed 36. The page gives the 49 but not the 5. Ten walks lose more than 10 minutes, and five of the seven worst are walks up.
3. **More wrecks do not mend the worst walk.** With 48 wrecks it is still 49 minutes. Walks with more than 20 minutes of nothing go 30, 19, 15, 11 % for 12, 24, 36 and 48 wrecks. The table under pick 3 shows only the middle walk.
4. **A decided number is missing.** "Something he can explore is in sight about 60 to 70% of the time, and there is empty nature too" (DECISIONS.md, from beat-rule-and-terrain-v2-12-14). By my count he is within 400 m of a landmark for 15 % of a walk before and 34 % after. That is not the same as in sight, and small things are not in it. The page should say how the two fit.
5. **Moving alone made 55 of 294 walks worse and 128 better.** The page gives only the end result, 28 worse.
6. **"Within 400 m" is measured from a daughter's middle.** That is about 275 m from her wall. The page says "from her wall" for pairs only. Measured from the wall, the middle stretch after is 14 minutes, not 16.
7. **"Within 150 m, so also seen in fog" is too low for daughters,** for the same reason: he would stand about 25 m from her wall. For the fog row the Lead ordered, my rough count with 135 m from the wall: the middle stretch is 38 minutes before, which is the whole walk, and 27 after. 27 % of walks then pass nothing.
8. **The walk strip is average for 24 only.** With 16 it shows 0 %, where the average is 21 %. With 32 it shows 54 %, where the average is 38 %. So the picture makes the difference look bigger than the table does.
9. **"The full count is clean" is a little wide.** The test lets a walk move up to 100 m in 10 m of walking. Five spots still go too fast, the worst 192 m in 23 seconds (seed 48, out 1). By my reckoning that is about a minute at most, so no table changes.

## Holds up

- The stored runs are the ones on the page: 98 of 98.
- Longest stretch 24, 20, 16 minutes. Over 20 minutes: 63, 50, 30 %. My own rougher count gives 24.5, 20.3, 15.7 and 64, 51, 30 %.
- 12 running, 6 crippled, 6 dead on all 49 seeds, at 6.1, 5.7 and 3.3 km. The nearest daughter is The Cut and runs on every seed.
- The rows I compared of the two spread tables and the 16, 24, 32 table match numbers.json.
- My notes on the first version are mended: the order of the states, the rail rule, the boss, the split, Valheim, "ridges hide her".

## Not checked

The free sight, the patrol table on the walks beyond its summary, the wreck places on the ground, "43 of the 49 do better", and the page's Valheim and Factorio lines again.

---

## Older check

### Check: LD-DENSITY-1, 16, 24 or 32 daughters and the other landmarks

**CORRECTION, 26 Dec: my pass no longer covers any number "on a walk".** The Level Designer found the fault and I confirmed it. In `density_count.py` line 18, a cell that needs the hands gets time 0, so the walk jumps. In the stored runs behind the page at least 154 of 294 walks jump. My check missed this. I compared the page with the tool's output and did not test the walk itself.

- **Do not use:** the walk strip; lines 23, 34, 36 and 37 of the page (share of a walk inside a circle, walks that never enter one, one in view); the time from one circle to the next; the fog and night sight on a walk; the table "How the walk changes" (lines 126 to 131), because `density_layers.py` uses the same walks; and the walk reasons in the picks (lines 135 and 137).
- **Still stands:** the places, the km² per daughter, the share of land inside a circle, and the walk to the nearest other daughter (14.5, 12.9, 12.2 min), which comes from another function.
- **In my own text below:** note 8 and "share of a walk 17 and 28 %" fall away.
- A corrected page is coming. I will read it as a new delivery.

**PASS WITH NOTES.** The tables and the pictures match the numbers. The rules for the three states do not agree with Systems' page of the same day, and that needs one ruling before anyone builds on either.

Checked at `92106eb5e`, 26 December 2026, park read to add 443. I read four of the five tools (not the drawing one), opened all three pictures, and counted again from numbers.json and the Level Designer's stored runs. I did not run the land tools again.

## Findings

1. **Which daughters are dead is the opposite on the two pages.** Line 96: the farther from the mother, the worse she is fed. SYS-LANDMARKS-1 line 61: in tiers 1 and 2 the ones nearest to the mother are dead. In the stored runs, tiers 1 and 2, the average walk to the mother is 3.3 km for a running one, 5.6 km for a crippled one and 7.0 km for a dead one. Neither order is decided. The approved brief says "works sleep near and run at the rim", which fits Systems' order better.
2. **A rebel base over a daughter means two things.** Line 107 puts four bases over running daughters. All 196 in the runs stand 350 to 600 m from one. SYS-LANDMARKS-1 line 60 says a daughter with a base less than 800 m away is struck, so crippled, unless she is the one picked to run. The two rules together would not give 12 running, 6 crippled and 6 dead.
3. **The page leaves out a rule about rails.** In `density_layers.py`, daughters without a rail line are put last, so they are the first to be dead. In the runs 16 of the 34 without rail are dead, 18 run and none is crippled. SYS-LANDMARKS-1 line 59 calls such a daughter starved, so crippled. Line 96 names only the distance.
4. **Some daughters run without a rail line, and the page does not say so.** I count 18 on 49 lands. 12 of them are the only one of their type. The other 6 run although another of their type has a rail, because "the first he can reach" is picked without looking at rails. Systems picks one with a rail first.
5. **Line 81 says "each daughter holds a boss".** With three states that is open. SYS-LANDMARKS-1 question 2 asks the director if only a running one has a boss.
6. **Pick 4 speaks of a third daughter in tiers 3 and 4.** The split 14/6/2/2 is decided (park add 441). The line should say that this would change his decision.
7. **"Ridges hide her, not the distance" (line 67) holds only inside the table.** The page's own rule of 15 screen lines ends day sight of a 41 m stack at about 2.1 km. The numbers go from 6 % at 2000 m to 0 % at 2250 m.
8. **The walk in the strip is the one with the most patrol ground of the six on seed 29,** for 24 daughters. Line 23 says only "more than the average walk".
9. **Two small lines on Valheim.** One of its boss places has no least distance in the source, so "2000 to 3000 m at the least" is true for five of six. Draugr villages are 256 m, not 250.

## For Systems

The rail count at 35 degrees, which SYS-LANDMARKS-1 line 67 asks for, already lies in the stored runs. On seeds 2 to 50, 34 of 1,176 daughters have no rail: 15, 7, 7 and 5 by tier. 12 of them are the only one of their type, on 10 lands: seeds 3, 5, 7, 11, 20, 21, 25, 26, 39 and 42. The page does not print this.

## Holds up

- Every row of the 16, 24, 32 table, the tier table, the sight table and the layer tables that I compared matches numbers.json.
- The numbers for 32 come from 23 easier lands, but that does not bend the comparison. On the same 23 lands, 16 and 24 give nearly the same as on all 49: circle land 26 and 39 %, share of a walk 17 and 28 %.
- "No side is emptier than another" has no number on the page, but it holds. The eight directions hold 135 to 161 daughters each.
- About 10 of 12 close pairs come from the pulling rules, and 2 have a natural landmark.
- 2.18 m/s is the game's walking speed from an earlier check.
- The Factorio figure of 115 m follows from the generator file, if bases lie at random. The page says it is its own calculation.
- It says that it is study land, names seed 1, and marks its guesses.

## Not checked

- The land, the walks and the free sight were not worked out again. I read how the tools do it.
- Nobody has walked it.
- The Lead has already ordered a second round with half of the nests and bases in the empty parts (add 443). This check does not cover it.
