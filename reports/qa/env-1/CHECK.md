# Check: ENV-1 ice playground and the breaker fix

**SEND BACK for the report only.** The code may well be right. No report and no gate result is saved, so none of its claims can be checked.

Checked: `6b3bccac1` and `37a1c3e91` on `survival/env-1`: commit texts, the ice code and settings, the breaker change, and all 18 stills. Compared with the approved SYS-ENV-1. Nothing was run.

1. **The claims have no file behind them.**
   - "8 of 8 crashed before, 8 of 8 run now", "Life check 2" and "8 m broke 8 of 8" stand only in commit texts and a tooltip.
   - I found no ENV-1 gate file in `reports/` on the branch.
   - The plan asked the bot for three things: nobody stuck under ice, no machine on open water, frame time with 20 machines. No answer is saved.
2. **The shovel does not open ice.**
   - Decided: "Axe and shovel break it" (SYS-ENV-1 line 60). Piece e, needed for the first play.
   - The code has the axe and the blast. I found no shovel call on ice. It is not said.
3. **The weight patch is 8 m wide. The approved page says 2 m.**
   - 2 was a start value, so it may move. The commit gives the reason: 6 m never broke.
   - He has not been told, and SYS-ENV-1 still says 2 m and "14 bodies on one patch".
4. **"8 of 8 run now" is a low bar.**
   - The check counts 0.5 m of charge as "ran". It passes with 4 places found, not 8.
   - A crash after 0.5 m also passes. The run lengths are in the log, which is not saved.
5. **His pack does not weigh on the ice by itself.** It is a slider, and the panel says so. The plan's first test is "empty, then full". The commit does not mention it.
6. **The stills are not in the approved look, and are not marked.**
   - Old mannequin, old text HUD with "feels like", key list on screen. All 18 `ice_*.png`.
   - By the new rule they cannot go to him as the game.
7. **The fall into deep water at the river mouth has no still.** It is the second of the four things the plan has him do.

Matches: 3.5 x cm x cm, edge 6, middle 30, river 15 cm, silent to 90 %, creak to 100 %, 1.2 s, landing counts double, all body weights, camp fire opens river ice in 15 minutes, falling in does not kill by itself. Night refreezing is not built; the plan lets it wait.
