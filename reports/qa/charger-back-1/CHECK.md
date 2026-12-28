# Check: CHARGER-BACK-1, the repairs (Coder 4)

**PASS.** All five notes are repaired on the page, and the run that did not end is explained.

Checked at `1eeb48a66` on `coder4/charger-back-1`: the page change, the code change, `gate_trace_close_loop.txt`. I ran no Unity. Newest park note: add 183.

1. **It is not a stuck body.** In the trace his body is free between the hits (`Busy False`, `walker on True`), the gun holds 45 of 45, and no dive is refused.
2. **It is a loop at close range.** After a hit he stands 5.5 to 5.9 m from the charger. It winds up there, and the dive that starts with the charge is too late. 16 hits in 17 charges.
3. **He never fired in the loop because this bot shoots only at the back,** and the front was towards him.
4. The code change is trace lines in the gate only, off unless `SWARM_GATE_TRACE` is set. No game code changed.

**One small limit, and the page says it:** the log holds 12 of the 16 new runs. The other 4 have no log.

**For the Lead:** new weak point 7 is about the charger as it is in the game today, not about the switch. Close to it, a dive at the start of the charge does not save him. A player with 100 health dies at the third hit. The bot never tried to walk away or to dive earlier, so how hard this is for a person is not known. The director should know it before he plays.

**Not proved:** the same as before (a raid, the sleeper world, the new HUD, a real player's health and stamina).

## Older check

# Check: CHARGER-BACK-1, the charger's weak point at its back (Coder 4)

**PASS WITH NOTES.** The switch does what was ordered, and every time in the tables is in the log. Five lines on the page need a repair before the director reads it. No new run is needed for them.

Checked at `c852aac78` on `coder4/charger-back-1`: the page, both logs, the whole code change, all 10 pictures. I ran no Unity. Newest park note: add 179.

1. **The front does not kill it for a real player who just stands there.** Weak point 6 says "The front can still kill it". The bot was hit 5 or 6 times in the four plain-switch runs, 45 health each time, with health held full. He has 100 health. By those numbers the third hit kills him, before the 125 rounds are done. The page should say so, because it answers the director's own point: the back must "force us to successfully dodge it first" (`radar-and-charger-answers-12-25`).
2. **The row "Dodges in the open" is not a fair picture of the charger as built.** That bot fires only at the back in all three settings (`SwarmGateChargerBack.cs`, `canFire`). As built the weak point is in front, so it had 0 vent hits and needed 45 to 52 s. Nobody plays it that way. The fair pair is: as built, from the front, 1.4 to 7.7 s; at the back, after dodges, 11 to 23 s. Say it under the table.
3. **Stamina was filled before every dive, and neither the page nor the stills say so.** The code calls `body.ResetStamina()` at the start of each run and at each dive. The page and the black line on the pictures name only health, warmth and magazines. With the plain switch the bot needs 2 to 4 dodges, so whether he has the breath for them is not tested. Add it to the page's line above the stills.
4. **The run that did not end is not a single case, and its cause is not known.** The page says one run. The void log has the same thing in both of its runs: 45 rounds, health 64 and 66, 84 s. So 3 of 4 runs of "as built, rock" stopped like this. The page says the bot "stopped reloading". The log does not show that. It shows that he fired 45 rounds and was then hit on 16 of 17 charges, so he had stopped dodging too. It may be the bot. It may also be the player's body stuck in a move, and that would be a fault in the game. Correct the line, and trace it before the merge.
5. **"The switch also works in the sleeper world once it is merged" is not proved.** It was never run there. Write "should work, not tried".

**Small:**
- The branch starts from `eb6c80a9f`. `survival/sleeper-1` is now at `4488e786a`, with the new HUD. The two join without conflict (tried with git only). Nothing was run on them together.
- The "by night" stills show 18:40 to 18:41, dusk, on the clock.
- The times count from the bot's first round. From the first wind-up the back takes 15.7 to 27.7 s, and the third setting 5.2 to 6.1 s.

**Holds up:**
- Ordered in add 174: at the back, behind a switch, on the bench, with a bot proof. All four are there.
- The switch is off at every start of Play. Before F12 the keys do nothing (gate line B0).
- With the setting "front" the vent sits at the same place as before, and the same states open it. The bot saw the same wind-up, charge and stop in all three settings.
- 8 % of a shot, 100 health, 125 rounds, 5 open hits, 45 health a hit, 2.2 s stop: all in the code and the log.
- The pictures show what their captions say. The page's own weak points 1 to 5 are true in them.
- The third setting was not ordered. The page says so.

**For the Lead:**
- The page is honest that in the plain setting a clean dodge gives no shot: the weak point is shut in the charge and in the stop after it. His shot comes at the next wind-up. The director's words are "dodge it first and shoot it from the back". Which of the two back settings he means is his to say when he plays.
- Tell him before he plays that there is hardly any warning from the front by day (stills 1a and 1b).

**Not proved:** more than one charger, a raid round him, other ground than flat, a real player's health and stamina, the old charger checks (D1 to D4, M5).
