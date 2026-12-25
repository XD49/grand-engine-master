# Check: LD-TIERS-1, the fixes

**PASS.** All my notes on parts 1 to 9 are closed.

Checked at `4677bdbbf`: the page, `numbers.json`, the changed scripts and `gates_seed1.png`. Newest park note: add 232.

- The guardian table now has the numbers I found: 70 % and 91 % on seed 1, 35 % and 100 % on seed 2, 7.5 % (written as 8) and 1.2 % on seed 4.
- The table matches `numbers.json`, except the two seed 4 numbers. Those are mine, and the page says so.
- The walking times use 2.18 m a second and are right: 12, 23 and 34 minutes for the middle steps.
- The page says the top is not tier 4 on 6 of 20 seeds, and names them.
- It says the peak will be replaced by the massif, stamina is not counted, and 60° is the decided limit.
- It says that fewer ways up would reopen the decision of 24 Dec.
- The old LD-MAP8-1 line about hands reaching the top is corrected.

Not proved: I did not run `gate_pool.py` or the 120 m run. The page itself says its search is not a proof.

For the Lead: every number for tiers 4 to 8 is for the old peak. They must be counted again if the massif is taken.

## Older check

# Check: LD-TIERS-1, parts 8 and 9: height crossed with distance

**PASS WITH NOTES.** The counts are right and the main answer holds: with gentle or middle steps every tier exists on all 20 seeds. Two things need fixing: on six seeds the top of the mountain is not tier 4, and the walking times are too short.

Checked at `f4f5da141`: parts 8 and 9, `numbers_8_9.json`, the three scripts and the three maps. I counted the tiers again with my own code, from the Level Designer's height and distance files, for all 20 seeds and all five sets of steps. Newest park note: add 231.

1. **On 6 of 20 seeds the top of the mountain is not tier 4, and the page does not say so.** This is rule AND with the middle steps. The walk to the top counts as 2.9 to 3.8 km there, under the 4.5 km step. The top is tier 3 on seeds 2, 3, 8, 10 and 11, and tier 2 on seed 6. The largest tier 4 patch is still on the same mountain, lower down, 14 to 141 m from the top at its nearest.
2. **The walking times use the wrong speed.** The page says 2.6 m a second is "the game's walking speed". On `survival/sleeper-1` it is 1.5 x 1.45 = 2.18 (`MoveSettings.asset` lines 164 and 89, used in `MoveBody.cs:112`), and `Survival_Loop.unity` loads that file. The 2.6 is the older setting. So 10, 19 and 29 minutes become about 11, 23 and 34. The page calls its times the best case, and they are not.
3. **The mountain will change.** Decided 25 Dec: the giant becomes a massif with a wide, high base (`giant-is-a-massif`). Every tier 4 number here is for the single peak. The page needs one line saying so.
4. **The limits of the sight count are only in the message, not on the page.** It uses 1,500 places, up to 60 points on the patch, and a check about every 8 m.
5. **Part 9 goes a, b, c, e.** There is no d, and no word on why.
6. **My notes on parts 1 to 7 are still open.** See the older check below. The gate table is the main one.

Holds up:

- No difference in any share, patch count or largest patch: 400 tier rows against `numbers_8_9.json`.
- Every tier exists on all 20 seeds with the gentle, middle and near straight-line steps. Seed 3 has no tier 4 with the steep steps.
- The largest tier 4 patch is on the Watcher's mountain on all 20 seeds. I checked that its ground joins the top without going under 286 m. The direction is within 4.4°.
- He cannot skip a tier. On all 20 seeds no ground of tier 1 touches tier 3 or 4, and no ground of tier 2 touches tier 4.
- Using hands anywhere on the way, not only at the end, changes tier 4 by about 0.2 points of the land at most. So the way distance is measured does not decide the result.
- The chance numbers are right: 0.2 %, 2 %, 12 % and 38 %.

Not proved: the sight shares. I compared them with `numbers_8_9.json` but did not run them again.

For the Lead: the answer "steady with gentle steps" can stand. The near straight-line steps (1, 1.8 and 2.5 km) put the top in tier 4 on all 20 seeds, since it is 2.9 km away or more. If a boss biome is to sit at the top of the mountain, note 1 matters: with walking distance and the middle steps, the top falls in a lower tier on about one seed in three.

## Older check

# Check: LD-TIERS-1, the 8 km land cut into 8 tiers

**PASS WITH NOTES.** The main answer holds: tiers 2 and 3 are open and nothing can shut them. The gate table for tiers 4 to 7 is wrong in places, and the distance half of the order is not on the page.

Checked at `c55a98b9f`: the page, `numbers.json`, both scripts and all four pictures. I ran my own search on the Level Designer's height files: every place on a 24 m net, 60 m across, on the full 4 m land. On foot I did seeds 1, 3 and 5. With hands I did seeds 1, 2 and 4. Newest park note: add 230.

1. **The gate search leaves out the places lower down, so the table is too low.** `gates()` in `tiers.py` only tries places from 60 m below a tier's lower edge. A place further down can shut more of that tier. All of these are with hands, 60 m across:

   | Seed, tier | Page says | Found | Where (metres east, north of the crash; height) |
   |---|---|---|---|
   | 1, tier 6 | 5 % | **70 %** | the page's own tier 5 place (2359, -455; 356 m) |
   | 1, tier 7 | 36 % | **91 %** | the same place |
   | 2, tier 5 | 28 % | **35 %** | (-2948, 1425; 366 m) |
   | 2, tier 6 | 90 % | **100 %** | (-2512, 1405; 383 m) |
   | 4, tier 4 | 0 % | **7.5 %** | (-2034, 1187; 117 m) |
   | 4, tier 3 | 0 % | **1.2 %** | the same place |

2. **"A bigger guardian helps only high up" does not follow.** The page gives 70 % of tier 6 as the gain from 120 m across. A place 60 m across already shuts 70 %.
3. **"No place shuts off even 1 %" of tiers 2 and 3, "on all five seeds", is not quite true.** Seed 4 has 1.2 % of tier 3 with hands. The conclusion does not change. In my runs nothing shuts more than 0.2 % of tier 2, or more than 0.6 % of tier 3 on foot.
4. **Weak point 6 goes against a decision.** Decided 22 Dec: "Bare hands climb to 60 degrees. Gear is needed above that." (`free-climb-by-gear`). The climbing code on `survival/sleeper-1` has it too (`bareTo = 60`, `FreeClimbSettings.cs:73`). The 50° is only where walking stops. So 60° is not "kind", and "tiers 6 to 8 are shut on every seed" is not today's rule.
5. **The distance rings are not on the page, and it does not say they are owed.** Add 230 orders "height bands, distance rings, gate places". `two-tracks-up-and-out` says the page counts land per height band and distance ring. Unfinished files for it lie in the folder (`cross.py`), so it seems to be on its way.
6. **"The land is changed to have fewer ways up" touches a decision.** Decided 24 Dec: "No closed cliff line, no gates and no hand ways planned into the land." The page should say that this choice would reopen it.
7. **Stamina is not counted, and the page does not say so.** "Reached with hands" is by slope only. Climbing costs stamina in the game, and an empty bar means a fall.
8. **Not everything can be repeated from the repo.** The page does not say how the height files are made. The 50° heights and the 120 m run are not in `numbers.json`, and the 50° script is not in the repo. I repeated the 50° heights: 414, 383, 390, 429 and 394 m, so 383 to 429 m is right.
9. **`LD-MAP8-1` still says hands reach the top on seeds 2, 3 and 4.** Those numbers were mine, on the coarse 9.8 m land, and they were wrong. That page needs one line.

Holds up:

- The first line says the land is not in the game yet.
- The seed 1 and seed 2-to-5 tables match `numbers.json`, and the pictures match the seed 1 numbers.
- Highest on foot (368, 382 and 390 m on seeds 1, 3 and 5) and with hands (647 and 531 m on seeds 1 and 2) came out the same in my run.
- The 59 % place is real: 58.8 %. The best place in my search shuts 61 %, on the same way up.
- The best place for tier 4 on foot is 11 %, the same as mine.
- **The cooling is proved.** `Survival_Loop.unity` on `survival/sleeper-1` loads `OneSnowSettings.asset`, and that has `coolPerM: 0.06`.

Not proved: tiers with hands on seeds 3 and 5, and on foot on seeds 2 and 4, by my search. I did not repeat the 120 m run.

For the Lead: the answer to the director can stand on tiers 2 and 3. Do not quote the tier 6 and 7 gate shares before the table is redone.
