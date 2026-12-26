# Check: SYS-BODIES-1, how many bodies lie on the ground (Systems)

**PASS WITH NOTES.** The curve, the hauler table and the 160 a night count right. Two sentences on the page go against its own count, and the Balance sheet still shows the old rule.

Checked at `10b735d80`, 27 December, park read to add 477. I ran `bodies.py` and `sums.py`, added four small runs of my own on the same functions, opened the picture, and read the tab "The dead". Lines are of `SYS-BODIES-1.md` unless named.

1. **"A good shot drops most of them 10 to 26 m out" is true only for the tier 1 siege.** (line 51) There 30 % lie within 10 m. In the tier 2 siege, the daughter and the long stand 69 to 70 % of a good shot's kills lie within 10 m, by the page's own table.
2. **The whole land fills up faster than the page says.** (line 102) It says three good tier 1 sieges a day leave 182 bodies. The page also says each sleeper comes back at a new place, and the hauler clears one place a night. So two places stay each day. Counted that way, about 1,200 bodies lie at 20 places after 10 days, and 3,600 at 60 places after 30. They are spread out, so this is no drawing limit. It is a gap, because the game must remember them all.
3. **One person can pass 160 a day at one place without camping at a daughter.** (line 101) The long stand gives 140 bodies with 17 magazines, at 1 hit in 2. With 20 magazines it gives 166. The director decided there is no cap on spare magazines (DECISIONS.md, `magazines-in-the-pack`). The 7 he carries is what lies at the crash, not a limit.
4. **800 and 400 are bodies in the picture, not bodies loaded.** (lines 10, 64, 72) CORPSE-COUNT-1 put all of them in the camera's view. The page adds up three battlefields if all are loaded. Whether they would be seen together is not said, so "403, over by 3" is a worst case of a worst case.
5. **The Balance sheet still says the opposite.** The tab "The dead" shows 384, "the count is not back yet", and "the oldest body goes first". The director reads that sheet. The two pages were changed and the sheet was not.
6. **The core's last blast is given as "up to", but the numbers are averages.** (line 53) In the same 60 runs the most is 13 in tier 1 and 34 in tier 2. The point about the hitch still stands.
7. **Tier 2 is counted with tier 1 health and gun.** The director's try-first rules are health x1.3 a tier and a gun step of x1.7 in tier 2 (`balance-tiers-coop-decisions.md`). The page does not say that they are left out.
8. **"A siege ends 30 s after the core is free. After that the waves stop."** (line 54) Decided: a raid ends only when he escapes or dies (`raid-never-ends-escape-gym.md`). The line should say that he has escaped by then.
9. **THE-DEAD-1 states the counts as fact.** (its lines 10 and 64) "The game can hold about 800 small machines, or 400 with final models." No final model was measured, only stand-ins, on a noisy PC. SYS-BODIES-1 says so and THE-DEAD-1 does not.

**Holds up**

- `bodies.py` takes the levels, wave sizes and waits straight from `sums.py`. The tier 1 siege gives 113 machines at 130 s plus one charger, which fits its 98 at 120 s.
- Every number in the tables of parts 1 to 5 matches the rerun.
- 3,900 to 7,500 rounds and 87 to 167 magazines are right.
- 160 a night is 8 minutes at 20. Both are Systems' stand-ins, and the page says so.
- The days on which the pile passes 343 and 686 are right.
- Land is dropped beyond 200 m in `WorldSettings.cs`.
- "Each player brings a full siege" is decided.
- Moving "the oldest goes first" to the last choice fits the decision that bodies stay.
- The picture agrees with the page.

**Not checked:** nothing was run in the game, by Systems or by me. The hit share, the big one's weight of 2 and the turrets stay guesses, as the page says.

**For the Lead**

- For one person nothing here blocks the plan of 800 or 400.
- The next measure Systems asks for is 400 mixed bodies with final models, on a quiet PC, during a raid. It needs your order.
