# Check: LD-PLAY-MAP-1, corrected map

**PASS.** My notes are in.

Checked at `be1b9d1ad`: the page and `play_map_seed1.png`.

- The untested ice is weak point 2, and the map says "Cross the creek on the ice".
- The key now says "Dead tree (cutting not tested)".
- The weak points come first.
- The first line and the map name seed 1 and today's land.

**Not proved:** the walk, the wood and the fight. The page says that the minutes, the ice and the cutting are not tested.

---

## Older check

### Check: LD-PLAY-MAP-1, the map for the first sleeper play

**PASS WITH NOTES.** The first line names today's land and seed 1. The numbers fit the data.

Checked at `8b79cc756`: the page, the map, `raid2.json`, and Coder 3's step 2 page (`f2d7f570d`). I did not run `play_map.py` and ran no Unity.

1. **The way crosses ice, and the page does not say that this is untested.** Coder 3's step 2 page, gap 10: "Walking on the ice is not tested." The page names only the open water.
2. **The map says "Dead tree he can cut".** Weak point 4 says that cutting is not tested. The map does not.
3. **"About 5 minutes" is a guess, and the page says so.** 425 m at 1.7 m/s is 4.2 minutes on flat ground. The rest is for the hill and the snow.
4. **Form: the weak points come after the answer.** They should come first.

**Holds up:**
- 10 trees within 100 m, 16 within 150 m, the nearest at 27 m.
- Place 1 is 361 m from the crash in a straight line. Coder 3's step 2 has the same place, 20 m east and 360 m north.
- The machines start 40 to 55 m out, as in the game.
- The Watcher sees the place in Coder 3's run.
- It is a map for one play, not a rule for the generator.

**Not proved:** the walk, the wood and the fight. The page says the first two.
