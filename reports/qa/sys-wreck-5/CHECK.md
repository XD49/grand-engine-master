# Check: SYS-WRECK-5 version 3, time to turn back above the cliff

**PASS WITH NOTES.** My five notes on the first version are answered. The new worlds and the walk home give the same results in my own sums.

Checked at `bf1869012`: the page and all its sums. I ran `all15.py` and `home15.py` again: the same. Nothing was played.

1. **The climb is not "only 10 to 15 m high" on the new worlds** (weak point 7). In `all15_out.txt` it goes from 4.5 m on seed 21 to 20.4 m on seeds 29 and 37.
2. **On seed 5 the bend also comes on the climb,** 30 seconds before the top on a normal day. The page says this of the old seed 2 only.

**Holds up:**
- In the suit all 180 walks live with full health. Without it he lives on seeds 6 and 29 only.
- Turning at the shiver he gets home on all 15 worlds. I get 66 to 75 health, at 1.2 and 2 m/s. 30% slower he dies on seed 5 at 2 m/s, on the low way.
- A man 20% faster, or 25%, reaches the wreck without the suit on the same four worlds: 4, 6, 29 and 40. So "only the four must change" holds.
- Seven worlds have a wreck nearer than 5 minutes: 4, 6, 8, 20, 29, 37 and 40.

**For the Lead:**
- The wreck's distance now rests on one unknown: how fast he can really go with running and stamina. Systems asks a Coder for it.
- The Level Designer must move four wrecks. LD-ABOVE-2 does not know this rule.

**Not proved:** whether a player understands the signs.

---

## Older check: SYS-WRECK-5, time to turn back above the cliff

**PASS WITH NOTES.** Turning back at the first shiver does save him above the cliff. But he then walks the whole way home with empty warmth, and the page stops counting at the foot of the climb.

Checked at `b583b4e83`: the page, the sheet and the sums. I ran `grow.py`, `pick.py` and `last.py` again: all the same. The other numbers are my own sums with your rules. Nothing was played.

1. **"His lowest health is 75" is true at the foot of the climb only** (line 51).
   - I counted on to the crash. At plan speed he comes home with 67 to 73 health.
   - His warmth stays at 0 the whole low way, about 2.5 minutes on seeds 1 and 3 and 7 minutes on seed 2. In made clothes it feels like 0 to -1.6 there, so nothing warms him.
   - So the dark edges, the heartbeat and the gasps go on until he is at a fire. The page does not say it.
   - A man 30% slower on seed 2 lives past the cliff but dies on the low way. Night has fallen on him by then.
2. **On seed 2 he bends before the top, not at the top** (line 45, and the sheet).
   - Warmth 70 comes 28 seconds before the top on a normal day, 74 seconds before it on a 2 m/s day. That is during the climb. The sum cuts it to 0.
   - So the bend would have to show while he climbs. The page does not say what happens then.
3. **"Always lives" was counted at plan speed only.** I added 15% faster, 30% slower and 1.5 m/s of wind. Past the cliff he lives in all of them, if he turns 5 seconds after the shiver.
   - The 30% slower man on seed 2 at 2 m/s shivers 62 seconds before the top. He has 25 seconds past it.
4. **A man 20% faster than the plan still reaches the seed 3 wreck without the suit,** with 18 health. The page tests 15%. The plan's speed there is 1.54 m/s. I did not check how fast he can really go in the game.
5. **The bad day is not on this page.** It is in `pick_out.txt`: with 3 m/s that grows over 40 m he still dies on all three seeds, in the suit. His last moment to turn becomes 105, 80 and 110 seconds.

**Your three questions:**
- **The shiver:** holds, see notes 1 and 3.
- **The distance:** 1.63 m/s is the low way's speed. Past the top the plan's own speed is 1.37, 1.57 and 1.54 m/s. With those, nothing changes by more than 5 seconds: 90, 70 and 90. All 36 suit walks still live, none without it.
- **The rifle:** right, see the check of SYS-FINDS-2.

**Also holds up:**
- The frost at 83, the shiver at 45 and the slower legs under 60 health are the game's numbers (`LoopNight.asset`, `ColdBody.cs`).
- The way home after the night at 1.7 m/s, which you had not counted: he lives on all three seeds with full warmth, also 30% slower at 2 m/s.

**Not proved:** seeds 4 to 6. Whether a player understands the signs.
