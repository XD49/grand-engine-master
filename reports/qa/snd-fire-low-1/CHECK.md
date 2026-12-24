# Check: SND-FIRE-LOW-1, a dying fire he can hear

**SEND BACK, for the wiring only.** The two loops are as measured. But as written, a dead fire can go on sounding, and wood in the open sounds dying from the start.

Checked at `64f6b4a6a`, against SYS-COAL-2 version 6 and `LoopSfx.cs` on `survival/sleeper-1`. I did not listen.

1. **Nothing turns the dying loop off.** At 0 minutes left its volume is at its highest, 0.6. Step 4 says that it does not follow the heat. So by these rules it goes on after the fire is out. He would hear a fire that does not warm him.
2. **3 minutes for wood fails in the open night wind.** There two logs burn 3 minutes in all (SYS-COAL-2, section 1). So the fire sounds dying from the moment he lights it. That is the page's own first doubt, in another place.

| Two logs | Burn | Share of it that sounds dying |
|---|---|---|
| Still air | 7 min | 43% |
| Tight as the crashed hull | about 6 min | half |
| Open night wind | 3 min | all of it |

3. **Step 7 names the wrong moment.** When the last flame goes out, the game plays `FireEmbers`. `FireDies` comes later, when the glow is gone too (`LoopFeedback.cs:99` and `:100`). The page does not say what he hears in between.
4. **Coal and wood together have no rule.** Coal needs a burning wood fire to catch. So every coal fire starts as both, and the page does not say if 10 or 3 counts.

**Your question on version 6:** the burning times did not change from version 5. Only the wind rule of the count did. The number of minutes left is there to use, and it counts to the last flame.

**Holds up:** 12 dB less than the full fire (I get 7 to 11 in the demo), 5 dB under the blizzard in the middle range, 4.4 s for the old loop, no jump at the loops. The example at 05:30 is right.

**Not proved:** how it sounds, and the share of the blizzard that the hull keeps out.
