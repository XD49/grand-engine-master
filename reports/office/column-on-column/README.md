# COLUMN ON A COLUMN: plan page (no code before the yes)

Office Coder, 2 January 2027, second version. Read against office/beam-1. Drawing: [towers.svg](towers.svg).

**The rule**, approved by the director on 2 Jan ("B, the lower number"):
- A lone stack stands up to **4 m**.
- Tied in one direction it may reach **6 m**; tied in two directions (a box frame), **8 m**.
- A further piece needs the stack below it tied to a neighbouring column at that height, by a beam, a floor or a brace.

The 4, 6 and 8 are rows, and they replace 8/16/24 m.

**Correction for BUILD-SYSTEM-1:** no 8/16/24 m rows exist in the code or on that page. The nearest is `stack_max` in frame_reach.csv (8 m wood, 12 m plank, README line 220). Only the beam hold count reads it (FrameCount.cs:258); it never refuses a column. See Q5.

## 1. Towers and logs: what he builds, and what it costs
**Today no column stands on a column.** A column stands only on the earth or on a stone block (GridColumns.cs:17, 51-52).

**New, behind the switch:** a column may stand on a column's top. Costs (pieces.csv):
- 1 m column: 1 log. 2 m column: 2 logs.
- 2 m beam (2 squares): 2 logs. 1 m beam: 1 log.
- Brace: 1 log. Floor unit: 2 sticks.
- Squares are 1 m.

**The hammer's words when it refuses:**
- "this column needs a beam or brace to a neighbour first"
- "tied one way only: above 6 m it needs a tie the other way too"
- "8 m is the most a tower stands"

**Recipes, with 2 m columns and neighbours 1 square away (1 m beams). Add 1 log per beam at 2 squares.**

| Tower | Steps | Logs |
|---|---|---|
| **4 m**, lone | 2 columns | 4 |
| **6 m** (the "two braces = 6 m" case, on level ground) | Tower T 2 + 2 m; neighbour N 2 + 2 m; a beam T-N at 4 m; T's third column. | 6 (T) + 4 (N) + 1 = **11** |
| **8 m** | T, N1 (east) and N2 (north), each to 4 m; beams T-N1 and T-N2 at 4 m; then each to 6 m (each is tied one way at 4 m); beams T-N1 and T-N2 at 6 m; then T's fourth column. | 8 + 6 + 6 + 4 = **24** |
| **8 m box**, all four corners at 8 m | Each tower is tied both ways by its two neighbours. 4 towers, with 4 beams at each of 4 m and 6 m. | 32 + 8 = **40** |

## 2. What counts as tied
**Where the tie is looked for:**
- B (metres, my pick in Q3): at a joint of the stack no more than 2 m below the new piece's foot.
  - With 2 m columns that is the top of the column under it.
  - With a 1 m column under it, it is that top or the joint 1 m lower.
- A (pieces): only the top of the piece under it.

**What ties:**
- **Beam:** a beam (`!Brace`) at that joint's height with one end on this column and the other on a neighbouring column. GridBeamSet.cs:122 already makes this test, plus "the other end is a column". Its direction is the beam's axis.
- **Floor:** a floor at that height on this column's square whose hold reaches a neighbouring column at that height. Its direction is towards that neighbour. Floors keep no supports (GridFloor.cs:15-17), so this is worked out when asked.
- **Brace:** see Q1.
- **Two directions** means the grid's two axes. Two ties along the same axis count as one.

**The neighbour, one line each:**
- **A lone stack:** counts. A tie joins both, so both are then "tied one way".
- **Two towers tied only to each other:** both count, so each may reach 6 m. A box needs a second axis.
- **On a stone block:** counts if its top is at the tie's height (a beam only lies level).
- **Lower on a slope:** counts if its top reaches the tie's height; a shorter neighbour does not.
- **How far:** as far as the tie reaches: a beam is 1 or 2 squares (1-2 m); a wood floor reaches 1 square (`reach_flat`).
- **A wall between:** no. Walls do not join columns (GridColumns.cs:14), and a wall is not a tie.
- **A broken neighbour** (stage 3, not Blocking): does not count.

**Rows:** `grid.stack_lone_m` = 4, `grid.stack_one_way_m` = 6, `grid.stack_two_ways_m` = 8, in numbers.csv beside the other `grid.*` hammer rows (GridHammer.cs:31-55).

## 3. How it meets what is there
- **Aim.** Today a column is aimed only at a ground square (GridBuild.cs:725). With the switch on, a point on a column's top puts the ghost on that top: level +2, with no sink.
- **The check.** `ColumnOk` gets one branch, "on a column". It keeps every present check and adds the count from section 2. Under the switch off, nothing changes.
- **A beam's end on the top.** The tie beam lies on the very top where the next column goes. `BeamIn` today refuses a column through a beam. The new column must stand on the top **with** the beam end under it, as a floor or wall does on a column top. This is the riskiest line (weak point 1).
- **Beams, floors and walls** on an upper column's top work as on any column top (GridColumns.cs:13).

## 4. Later: taking away, and harm
**Taking away (first version, Q4):** nothing falls by his hand. The take is refused in words:
- "the column above needs this tie: take the column above first"
- "a column stands on it: take the top first"

**The fall version (built only after the director's yes):** it works like the beam-carrying column (ColumnWarn, GridFrameHold.cs:99-122).
- The first take warns; a second take within 5 s brings the untied pieces down from the top (`GridBeam.Fall`).
- Logs come back if he took it himself.

**Harm today (read in the code):**
- **Columns can be broken now.** A column is a wall piece. The swarm gnaws wall pieces (SwarmLife.cs:486), crushes them in a cascade (SwarmLife.cs:506) and smashes them in the breaker (SwarmBreaker.cs:211). The gun-play dummy gnaws too.
- When a piece breaks (stage 3), the build runs `Support` (GridBuild.cs:423). Beams no longer held fall, floors that lose their hold creak and fall, and wall pieces no longer held from the ground are smashed (the sag, GridBuild.cs:598-603).
- An upper column is held through the one under it (`Held`, GridBuild.cs:407-415). So **today's rule already smashes the pieces above a broken column**: they break where they stand, and no logs come back.
- **Floors have no health** (GridFloor has no Damage); they only fall when they lose their hold.
- **Beams and braces:** harm waits until 7 Jan. I found no fire harm to grid pieces.

## 5. Files, owners, switch, saves, co-op
- **Files:**
  - Home's GridColumns.cs (`ColumnOk`, one branch) and GridBuild.cs (the aim at line 725, the take refusal). Both only behind the switch, with few lines; none of home's locked lines.
  - A new Loop/Grid/GridStack.cs: the tie test and the height count.
  - The switch row in Frame/FrameSheetRows.cs, beside `grid.beam`.
- **Switch:** `grid.stack`, OFF, and it needs `grid.frame` on. It stays out of his play set until home gates a play build.
- **Saves:** no new save kind expected. An upper column is kind 4 with its level, steps and sink 0. The load rebuilds walls by square and level in the order they were set (GridSave.cs:68-76). The check proves a save and load; if a stacked column does not come back, I would add kind 8 and tell you first.
- **Co-op:** the tower state is worked out from the build's pieces. Nothing is kept per player, and there is no networking. Columns are known by square and level, which is the same after a load.

## 6. Checks, walk, weak points, tokens
**Checks:** a new office check, Loop/Editor/GridStackTools.cs, in the beam check's way. Its rows:
1. Switch off: refused, as today.
2. 4 m allowed; 6 m refused with the words.
3. A beam one way: 6 m allowed and 8 m refused. A beam the other way: 8 m allowed and 10 m refused.
4. A floor tie, and the brace as in Q1.
5. Two beams on one axis count as one way.
6. 1 m and 2 m mixed.
7. A neighbour lower on a slope, or behind a wall, does not count.
8. A needed take is refused.
9. The swarm breaks the lower column and the upper piece is smashed (today's sag).
10. Save and load keep the tower.
11. The aim on a top that carries a beam end.

Then the OFF gate and the beam gate once. Home walks it with the real mouse.

**Weak points:**
1. The new column standing on a top that carries the tie beam's end, and the aim on a top shared with a beam (the BEAM-WALK-3 kind of tie).
2. The floor tie is worked out, not stored.
3. What a brace ties (Q1).
4. Q5: `stack_max` against the new rows.
5. Downhill, the metres are counted from the column's own foot, so a sunk foot counts its full length.

**Tokens:** about half of BEAM-1: 130-190 game lines behind the switch, a 130-line check, one compile and 4-5 Unity runs. B (metres) costs about 10 lines more than A, not more runs.

## Questions (A/B, my pick first)
- **Q1, the brace.** **A)** a brace counts only through the beam it holds, so the beam does the tying. **Note: A narrows the approved rule, which names a brace as a tie of its own; under A a brace adds nothing a beam doesn't.** B) a brace whose foot is on this column's square counts as a tie along its direction, as the rule reads. I pick A for the first version, because today's brace runs from a foot to under a beam, never column to column (GridBeam.cs:12-13). B needs a new brace shape or reading.
- **Q2, which joints.** **A)** only the joints within 2 m below the new piece (as the director's words put it). B) every joint from 4 m up must be tied.
- **Q3, metres or pieces.** **B) metres from the column's own foot, 4/6/8 m, the tie within 2 m below the new piece** (the director's heights; about 10 lines more than A). A) count pieces: two 1 m columns make a 2 m stack that already counts as 2 levels.
- **Q4, taking away in the first version.** **A)** refuse the take with words, so nothing floats and nothing falls by his hand. B) allow it, leave the pieces above standing, and add the fall later.
- **Q5, stack_max.** **A)** the beam hold count keeps `stack_max`, and towers use only the new rows. B) the new rows replace `stack_max`.
- **Q6, harm breaks the lower column.** **A)** today's rule: the pieces above lose their hold and are smashed where they stand (the sag), with no new code. B) they stand in the air until the fall version. If harm breaks only a tie (a neighbour column), the tower still stands on its own column; in the first version it stays up, and the fall version decides later.
