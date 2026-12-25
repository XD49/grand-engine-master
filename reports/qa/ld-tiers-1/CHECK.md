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
