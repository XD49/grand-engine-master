# Check: CLIMB-ROCK-1, two small page notes (Coder 6)

**PASS.** Both notes are repaired.

Checked at `ffc1f0686` on `claude/coder6-freeclimb-0f9443`: the page only; no code changed. I ran no Unity.

1. The two good tries that read "caught in the air 0" are explained: that number counts only the jump's own catch. So that catch worked 1 time in 20. `gate_catch.txt` agrees: three tries say UP, and one of them reads 1. Which other start got him up is not measured, and the page says so.
2. "Up to 0.3 m closer" is now "up to 0.44 m closer".

**For the Lead:** the open question stays: who repairs the catch.

## Older check

# Check: CLIMB-ROCK-1, the repairs

**PASS WITH NOTES.** My three notes on the page are answered, and the missed catch has a tested cause. The fault itself is not repaired, and the page says so.

Checked at `f6cd406a2` on `claude/coder6-freeclimb-0f9443`: the page, `gate_catch.txt` and the new test. I ran no Unity. Newest park note: add 171.

1. **Two of the three good catches read "caught in the air 0" in the file.** The third reads 1. The page does not explain it. Either the counter misses catches, or he got up in another way.
2. **"Up to 0.3 m closer" is a little low.** One miss goes 0.44 m in.

**Holds up:**
- I counted the file again: the ground read gave a good ledge 20 times. He got up 3 times.
- All 17 misses end on "steep slope", some after "blocked" or "too thin".
- The log's last line says 3 of 27, because 7 of the jumps had no good ledge from the ground. The page's 3 of 20 is the right count.
- The page has 53 missed and 7 made, 9.7 m, and the camera in the rock and snow.
- The repair it names is marked as not built and not tested.

**For the Lead:** who repairs the catch? Coder 6 has found the place and waits for a word. The small steps at the foot are still open too.

**Not proved:** that this is the cause at other ledges. The test covers one ledge on one crag.

## Older check

# Check: CLIMB-ROCK-1, Art's crag with bare hands

**PASS WITH NOTES.** The numbers agree with the gate files, and the bad news comes first. The most common failure is missing from the page.

Checked at `0f42ab284` on `claude/coder6-freeclimb-0f9443`: the page, `gate.txt`, `gate_search.txt`, the end of `gate_full.txt`, four of the seven pictures and three of the 18 sheets. I ran no Unity. Newest park note: add 166.

1. **The page leaves out the failure that happens most.** On the lumps he missed one step 53 times in six tries: from 3.3 m up, a ledge about 2.25 m higher, "the jump, then the catch". It worked 7 times. That is why the lumps go badly, more than the 7.1 m place the page names. The finder says he can do this step, so either the finder or the catch is wrong.
2. **"Reached the top of the lumps" means within 1 m.** The one good try ended at 9.7 m, not 10.2 m (`gate.txt`: "within 1 m of the highest place"). The page says "the lumps' top (10.2 m) is reached in 1 of 6".
3. **The camera goes into the rock, and the page does not say so.** In `crag_front_4` the second picture looks from inside or under the snow and rock. In `crag_front_6` half of the second picture is black.
4. **The two times he was stuck low are long.** He was held 41 times in 185 s and 41 times in 208 s. A player would meet this at the foot, before any real climbing.
5. **It is a playground, not the game's land.** Art's slope was rebuilt there. The result is for this one crag.

Holds up:
- The find's ledge 4 of 6 and 4 of 6, the top 0 of 12, and 29 of Art's 41 ledges.
- The four failed tries for the find are all "stuck", none a fall.
- Stamina stayed at 100 in all 18 tries.
- The full climb gate passed with nine named faults. It ran on `57de23adb`, and the later commit changes only the playground and the test.
- The page says that the earlier, better numbers were wrong.

What it means for other pages: Art's ledge count says a ledge can be reached when the game cannot reach it in 12 of 41 cases. The ledge tables in ART-CLIFF-REAL-1 and 2 are "on paper", as they say, and should not be used as proof that a find can be reached.

For the Lead:
- **Who repairs the small steps and the missed catch, and before what?** Loot lies on cliffs by the director's decision, so a find he reaches in 4 of 6 tries matters.
- **Is a crag whose top cannot be reached with bare hands wanted?** The decision of 22 Dec is that gear opens higher climbs, so this may be right. It is his to say.

Not proved: a person at the keys; any try with climbing gear; the resting-ledge rule.
