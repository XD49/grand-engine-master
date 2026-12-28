# Check: CLIMB-ROCK-1, the four notes answered

**PASS WITH NOTES.** See [the leg's check](../climb-leg-1/CHECK.md), made on the same commit `b4fe8e99c`.

- Note 1, the kept ledge is looked at again: done for a block (refused 20 of 20). A machine on the ledge is still not seen, because the check skips what he walks through.
- Note 2, the missing logs: they are in a folder that git ignores, so they are not in the commit.
- Notes 3 and 4, the pictures and the switch: the page now says both. Picture (c) shows him on his feet, his head out of the picture.
- The crag tries and the search were not run again; the page says so.

## Older check

# Check: CLIMB-ROCK-1, the jump's catch repaired (Coder 6)

**PASS WITH NOTES.** The repair does what the page says: same 27 places, 20 promised ledges, his own catch 1 before and 20 now.

Checked at `7dc823476` (`claude/coder6-freeclimb-0f9443`): the page, both logs line by line, the code change, the six catch pictures. I ran no Unity. Newest park note: add 201.

1. **The kept ledge is not checked again for room.** `TryKept` (`MixClimberWorld.cs`) asks only if the top is still at the same height, near enough and in front of him. The look in the air also asks if his body fits there (`LedgeFind.cs`, "blocked"), and that answer is now overruled. So a machine or a new block standing on the ledge would not stop him. The page says "only when it is still there" and lists a ledge taken away as untested, but not a ledge that is occupied.
2. **"The full climb gate PASSED on the same code" has no log.** The newest `reports/climb/gate_full.txt` is from `0f42ab284`, before this change. The two ANIM-2 logs are missing too, and the message says so; the page does not.
3. **The pictures do not show what the page says.** In the three (a) pictures I see no hand on the edge, and one arm hangs behind him. In the three (b) pictures he is still bent over with a hand on the ledge and his foot at the edge, not standing on it. They prove that he gets up there, not that the movement looks right. The page gives no number for how far the hands are from the edge.
4. **Small:** the repair is on by default (`catchKeep = true`), so it comes along with a merge. The page only says that a switch turns it off.

**Holds up:**
- 20 of 20 against 1 of 20. The seven places where he still misses are places where the ground's look promised nothing.
- In the crag gate that jump is missed 53 times in the old log and 0 times in the new one. Three other misses are left.
- Lumps 3 of 6 (1 before), find 3 of 6 from the front (4 before) and 4 of 6 from the left, top 0 of 12. All as written.
- The three red lines are the same three as before.

**Not proved:** a player's hand, a ledge that changes while he is in the air, and why the find's ledge went from 4 to 3.

## Older check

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
