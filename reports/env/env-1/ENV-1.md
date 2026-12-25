# ENV-1: ice and water playground

Coder (raider), 24 Dec 2026. Branch `survival/env-1`. Scene: `Survival_IcePlay`. Plan: SYS-ENV-1, section 7a.
Every number here is in the files in [gates/](gates/). The bots look only for bugs. They do not say if it is fun.

## Gaps first

1. **He has no shovel to use.** The shovel opens ice in the code, and a bot test proves it. But this version of the game gives him no shovel: he owns only the axe. The first shovel he gets will work on ice.
2. **His pack has no weight yet.** The ice uses a slider that pretends. So "cross empty, then full" is a slider move, not a real load.
3. **The weights add up over 8 m. The first plan said 2 m.** The director approved 8 m on 24 Dec (SYS-ENV-1, line 5). It stays a start value.
4. **Machines do not always break the ice.** The last full run broke it in 8 of 8 crossings, the one before in 7 of 8, and two long runs in 31 of 32 each. The misses are all when he walks over it in front of them.
5. **Slow frames.** The whole game sometimes stops for 0.1 to 0.4 s in the editor. It is not the ice. I have not proved what it is. See below.
6. **Holes freeze over and are saved in this playground only.** The one world has no breaking ice yet, so neither works there. See "Holes freeze over again".
7. **The pictures show the old body and the old screen text.** They are test pictures for us. Do not show them to the director as the game.
8. **All sounds are stand-ins.** Wading and climbing out have none of their own. The list for Sound is `reports/loop/ENV-1_sound_list.md`.
9. **A breaker that charges over the river ice does not break it.** At 12 m/s it is across before the 1.2 s from crack to break are over. A walking breaker does break it.

## The three things the plan asked the bot

| Question | Answer | File |
|---|---|---|
| Is he ever stuck under the ice? | No. 48 holes, out of each by holding W only. 0 stuck | `ice_gate.txt`, line 3 |
| Does a machine walk on open water? | No. 0 seen alive in open water, every machine, every frame. In the full run 8 crossings, in the long runs 32 each | `ice_gate.txt`, line 4 |
| Frame time with 20 machines on cracking ice? | See the table | `ice_gate.txt`, line 4 |

| Milliseconds a frame, in the editor on the home PC | Middle | 99 of 100 under | Worst |
|---|---|---|---|
| The ice | 0.04 | 0.38 | 5.6 |
| The swarm | not taken | not taken | 3.6 |
| The whole game | 9.2 | 15.4 (95 of 100) | 446, not the ice |

## The weight patch: 8 m, not 2 m

- **Why it changed:** 20 machines walk spread out. River ice of 15 cm holds 13 of them and breaks under 14. 14 never stood on one 6 m patch.
- **Measured:** at 6 m it broke in 0 of 8 crossings. At 8 m it broke in 8 of 8 in that run (`patch_6m_against_8m.txt`).
- **That run ends "GATE FAILED":** he was stuck in one hole, and in line 5 a breaker did not get through. Only its 6 m and 8 m counts are used here. The final gate is clean: 48 holes, nobody stuck, 8 of 8 broke.
- **It is a start value.** The slider "Weights add up across, m" goes from 2 to 12.
- **SYS-ENV-1 now says 8 m**, approved by the director on 24 Dec.

## The breaker on a slope (the fix in 37a1c3e91)

- **Before:** at 8 of 8 places on a side slope it crashed into the bare ground at once, after 0.0 m.
- **After:** at 8 of 8 places it ran.
- **The bar is low.** The check passes at 0.5 m of charge. The measured runs are 3.0 to 3.1 m, because the check stops there. It does not show a full 34 m charge on a slope.

## New since the check

| What | Result |
|---|---|
| **Thin trees** | A trunk under 15 cm goes down and the breaker charges on (9 and 14 cm tested). A thicker one stops it (16 and 32 cm tested). A thin tree leaves its wood |
| **Creaks at night** | The lines are wider and longer. They flash at each creak, then stay faintly lit. Picture: `reports/loop/ice_12_creak.png` |
| **Shovel** | Snow comes off first. On bare ice it opens a hole as wide as the axe's |
| **River mouth** | He walks in and stands in deep water. Picture: `reports/loop/ice_07_mouth.png` |

**Seen on the way, not changed:** a breaker stunned at a thick tree does not back off. If he stays behind the tree, it charges and crashes again from the same spot, 3 times in 25 s.

## Holes freeze over again, and are saved

Gaps first:
- **The hole stays open to the eye all night.** The ice is under 5 cm until dawn, so it closes in one step at the end of the night.
- **The save was tested over two Plays in the editor.** The second Play loads the holes the first one saved, 37 of 37 points. It was not tested by closing the whole program.
- **The holes do not load by themselves.** He, or a test, presses "Load the holes". The one world's own save must call it later.
- **Not tested: a log or a dead machine in the hole.** The ice closes over it. He would have to chop the ice to get the log.
- **A hole made after dusk is not shut at dawn.** 30 s into the night: 4.8 cm at dawn. At midnight: 2.5 cm. It stays open all the next day and shuts in the second night. Systems accepts this (SYS-ENV-1, rule 6).
- **Ice grows at night only, at an even speed.** By day it keeps its thickness, also at -12 degrees. Systems confirmed it: a hole he opens by day must still be open when the night's fight starts. It is a start value.
- **The gate does not walk him across one-night ice.** With no pack he only stands on it for 3 s, and it holds.

| Rule | Seen in the gate |
|---|---|
| A hole by day | Still open after a whole day, 0 cm |
| After one night | 5 cm. With no pack he stands on it for 3 s and it holds. With a full pack he goes through |
| After two nights | River ice that was 15 cm: 10 cm |
| After three nights | The same thickness as before the hole, at every point |
| He stands in the hole | The water stays open 2.5 m round him. 8 holes, two nights each, out of each by holding W |
| A fire on the ice | It keeps its ice thin while it burns. When it is out, the ice grows back |
| Saved and loaded by day | The same holes, to the point. They go on freezing after the load |
| Saved and loaded in the night | At 19, 47 and 95% of a night: 5.02 cm at dawn, shut, the same as with no save |
| Cost | 24 holes closing in one night: slowest frame of the ice 1.3 to 4.8 ms |

- **The look:** one night's ice is a dark patch in the paler ice. So he can see where it is thin. Pictures: `reports/loop/ice_night_0_hole.png`, `ice_night_1_skin.png`, and after a load `ice_night_2_loaded.png`.
- **The save** uses the world's own format, which already has a place for ice. The format did not change.
- **On the panel:** "Skip a night", "Save the holes", "Load the holes", a switch, and the number of nights.
- **A real fault, found after the Checker's note: a save in the night lost ice.** The ice grows in ten steps a night. The part of a step not yet given to the ice was not in the save. So one save cost up to a tenth of a night, and the hole was open at dawn.
  - Before the fix: saved at 19, 47 and 95% of the night, 4.55, 4.65 and 4.76 cm at dawn, open (`ice_night_save_before_fix_red.txt`).
  - Now that part goes into the ice first, then it saves. All three are 5.02 cm and shut (`ice_night.txt`).
- **Two red runs were the test's fault:** it moved him while he was still climbing, and see the next point. They are kept in `gates/`.
- **The red line "a fire thinned 15 cm to 11" was the test's fault.** The limit is still 11.
  - The fire melts evenly, but the ice itself follows in steps of 1 cm.
  - The test read the ice when the fire's own count passed 10.0, which is the edge of a step. So it read 10 or 11, by the frame.
  - Read at the edge, five runs: 10, 10 (green), 11, 11, 11 (red). The red ones came with the save fix and without it.
  - Read in the middle of a step: 10.00 cm by the ice, 9.49 by the fire's count. The test now also checks that the two are never more than 1 cm apart. Two runs so far, both 10.00.
- **The last night run also had the cheaper ground redraw in it** (SNOW-GROUND-1, way A). It passed the same.
- **Run again after freezing was added, before the save fix:** the ice gate (48 holes, 0 stuck, 0 of 5,760 frames over 50 ms), two Plays, and the fire (through 15 cm in 13.8 min). All passed.

## The slow frames

**The ice's own worst frame (it was 8.6 ms).** It is a big hole opening: the floating slabs, 15 or more machines dying at once, and the picture of the ice being sent to the graphics card.
- The slabs now come up over a few frames, and only the changed part of the picture is sent.
- The first crack of a Play also read its sound from the disk (5 to 8 ms). It is now read at the start.
- **Now:** 5.8, 7.1 and 5.6 ms in three full runs. Before the slab change, two long runs had 20 and 12 ms. Long runs meet more bad moments, so the gain is likely, not proved.

**The one frame of 414 ms.** It is still there: others of up to 446 ms came in later runs. The cause is not proved. Coder 4 has one of 437.9 ms with 375.9 ms counted as snow work; it is not known if it is the same.

**Before any ice still is sent on,** write on the picture: old body, old screen text, not the game.
- In all of them the ice and the swarm together took under 2 ms.
- In one, physics took 322 ms. In most, no single part was named.
- They come and go. Three full runs on almost the same code had 12, 0 and 13 frames over 50 ms.
- **What I think:** other programs on this PC took the processor. Four other Unity or Blender processes were open when I looked. A run on a quiet PC would settle it.

**The "New ice" button takes about 0.1 s.** It repaints the whole pond. It is a test button only, so I left it.

## One red line seen once

In an earlier life run today, one shot of 32 passed through a machine 66 m away (`life_earlier_run_1_red.txt`, line 2c). The two final life runs are clean. It is not from this work as far as I can tell, and I have not traced it.
