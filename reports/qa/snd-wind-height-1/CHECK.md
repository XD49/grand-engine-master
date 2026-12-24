# Check: SND-WIND-HEIGHT-1 version 2, the wind grows as he climbs

**PASS.** All five notes are in. The two new files are as measured.

Checked at `b31852a96`, against SYS-COLD-GATE-1 and `LoopSfx.cs` on `survival/sleeper-1`. I did not listen.

- **The starting coat is still at the crash.** With 1.6 and a wind of 1.2 m/s, both cloth loops are at 0.
- **The night is covered.** The three new wind loops fade out as the blizzard loop comes in, with the game's own `blizIn`. The page says that the cloth then no longer tells him about height.
- **Shelter counts once.** The wind loops use the open wind and are turned down by `Quiet`. The cloth uses the wind at his body.
- **The old loop is replaced,** not doubled.
- **The page says that the height curve and the clothes rule are not in the game.**
- `cloth_flap_loop_01`: peak 0.70, loudness 0.146, jump 0.067, as on the page. The demo is 94.7 s long and not clipped.

**For the Lead:** does the howl from the cliff still play on normal days?

**Not proved:** how it sounds, that he understands the coat as a warning, and the "3.3 times louder" of version 1, which I did not measure.

---

## Older check

### Check: SND-WIND-HEIGHT-1, the wind grows as he climbs

**SEND BACK, for one number in the wiring.** Every wind number agrees with SYS-COLD-GATE-1 version 2. The rule for the starting coat does the opposite of what it says.

Checked at `305b931fe`, against SYS-COLD-GATE-1 version 2 and `LoopSfx.cs` on `survival/sleeper-1`. I did not listen.

1. **With 1.2 the starting coat is not still at the crash.** The wind there is 1.2 m/s, so `w - k` is 0. By the table on the page the cloth then lifts at 75% and flaps at 5%. It is still only from `k` = 1.6 upwards.
2. **The night is missing.** In the night the game's open wind reaches 6 m/s. Then blow, hiss and cloth are all at their top at the crash itself, whenever he stands outside. The page only covers the day. It may be right by the rule, but then the cloth no longer tells him about height.
3. **What happens to the two wind loops of today is only half said.** `wind_calm` "can" replace `wind_light_loop`. `wind_blizzard_loop` and the night's rise are not named. Do they play on top?
4. **The shelter can count twice.** Here `w` already has the shelter in it. `LoopSfx` also turns the wind down by `WindShelter.Quiet`. The page should say which one stays.
5. **It needs rules that are not in the game yet:** the height curve and what clothes keep out. SYS-COLD-GATE-1 says so, this page does not.

**Holds up:** 1.3, 1.6, 2.0, 2.4 and 2.9 m/s at their heights. 34 m as the point where the wind gets through made clothes. 15, 6.7 and 3.5 minutes to live. No edge and no step is left, as ordered. Files are as measured. UI-WIND-1 does still speak of the edge.

**For the Lead:** the page asks you if the howl from the cliff goes on normal days.

**Not proved:** how it sounds, and that he understands the coat as a warning.
