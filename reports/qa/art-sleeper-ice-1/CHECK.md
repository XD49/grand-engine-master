# Check: ART-SLEEPER-ICE-1, second read

**PASS.** All four notes are answered at `e9f1f5a72`.

- Con 5 now names the code line, and the sheet says "core in sight, he cannot take it yet".
- Con 2 gives the sides on which the far version fails at 100 m.
- Con 8 gives the size of the drift, 10.2 x 7.5 m.
- Con 6 already says that climbing by hand is not tested.

**Corrected, 24 Dec:** the four steps are approved, and the core may be taken only when the ice is fully off (`board-answers-12-24-afternoon`). So the first question is answered. Still open for the Lead: who writes the lines for the model swap?

---

## Older check

### Check: ART-SLEEPER-ICE-1, the thaw in four models and the far version

**PASS WITH NOTES.** Every number I measured again is the same. One question on the page already has an answer in the code, and it goes against the look.

Checked at `37a6afd61`: the page, the sheet, both fbx files, Art's walk test and far count run again, and `SwarmSleeper.cs` on `survival/env-1`. I ran no Unity.

1. **The look says "take the core" too early.** Con 5 says "if he may take it only at the end, the look and the rule do not agree". The code settles the "if": he can take it only when the thaw is complete (`SwarmSleeper.cs` line 249). The core looks out from the second stage, a quarter of the way in. The sheet writes "3 HALF: the core is free", which is wrong under that rule.
2. **"He" and "a machine" on the roof are walking only.** The page says so. The crash world lets him climb by hand, so "nobody gets up" is not shown. The commit title, "a low drift nobody walks up", is right as far as walking goes.
3. **The page does not say that at 100 m the far version fails from most sides.** The change is over the limit from all 16 sides in the first three stages, and from 12 of 16 in the last. This supports the 130 m on the page.
4. **The page does not say how big the new solids are.** The drift's solid is 10.2 x 7.5 m. The old code uses one box of 3.6 x 2.8 m. The place needs that much free, even ground.

**Holds up:**
- Walking: him 1.60 m before and 0.63 m now, a machine 2.68 m and 0.98 m. It stays the same when I allow slopes of 50 degrees instead of 42.
- Triangles: 1,600, 1,588, 1,574 and 1,517. Far 341 and 50. The core 96.
- Far version at 130 m: 2.3 at most, under the limit of 3 from all 16 sides in every stage. At 100 m: up to 10.5.
- The marks for core, fire and logs sit where the game expects the fire and the core.
- The body is 5.0 x 4.2 m and the game's "inside" test still has 3.2 x 2.4 m, as the page says. My older notes 2 and 3 on ART-SLEEPER-SITE-1 are answered.
- The stand-in was approved as "good enough for first play". The page names what changed on it.

**For the Lead:** who writes the few lines for the model swap, and may the core stay visible from the second stage although he cannot take it yet?

**Not proved:** a slope, climbing, jumping, and Unity. The page says all of them.
