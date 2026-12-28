# Check: OFFICE-RETEST-5, the short list on 3c907c0f7 (seed 1, two runs)

**PASS WITH NOTES.** Every number on the page matches the run lines, and nothing in these two runs blocks a first play; two proofs are weaker than the page words them.

Checked at `office/retest-5` `dd6170f55` (tests `cf07312a2`, `685fd9fce`): the page, both runs' lines, the test, the game code at `3c907c0f7`, and all 19 stills on contact sheets.

1. **Three of the four "dead keys" in section 7 prove nothing.** F5 and F9 do nothing without Alt while he is alive either (`OneRig.cs` 170, 188 and 189; `ViewOptions.cs` 13). R without Alt is not a restart key; it is the reload key, and the matches were selected. Only W is a real test there: 1.55 and 1.79 m in a second alive, 0.01 m in the fall.
2. **Other input in the fall was not tested in these runs, and the page does not say so.** The lines show no mouse button, mouse move or wheel sent in any fall. The rule is all input dead from the moment he starts to fall (park add 316).
3. **"The prints show faintly" holds for one still of four.** Run 1 after pass 2 shows separate prints. Both stills of run 2 show no trail I can see, and run 1 after pass 1 shows no clear line. "Deeper on the second pass" rests on the measured depths alone, and those are clear in both runs.
4. **No still says what was forced.** The rule is that anything forced is written on the still. Warmth and health held at 100, the axe given, the machine made and all machines held still are on the page, but not on the pictures or in run 2's `stills.txt`.
5. **The fall save's load costs about one second in one frame, and the page leaves it out.** The game logged 1018 ms and 1032 ms (SWARM-SPIKE, just after the load in the fall). The black then comes 0.7 s later than in the other deaths (5.92 and 5.93 s against 5.21 to 5.23 s).
6. **"With the crosshair on its end" is loose for the thin tree.** It was 5.3 to 8.7 degrees off, and the log says "on the crosshair False". The refusal itself does not depend on this.

Holds up:
- **The Office's reading of the save is right.** The debug save holds the ground, place, view, weather, wind, time scale, fire and clock (`OneRig.cs` from 195, `OneSave.cs`). It holds no warmth, health, pack or dying state. So a load leaves him with what he has at that moment, and a load in a fall lets the fall go on.
- **The rifle:** none of the six stills has an F prompt, only the word RIFLE. F took it from 100 degrees away in both runs.
- **The thin tree:** the prompt is drawn at 1.09 m and F refuses, in both runs. The cause is in the code: the HUD asks `CanTake` (`WorldHud.cs`), and the 0.95 m reach is tested only in the take (`WoodFireRig.cs` 34 and 380).
- **The axe:** 0 to 1 blow on a real tree in run 2; the machine went from 20 to -10 health in both runs. Run 1's tree is rightly called not valid.
- **The trail:** 5.8 then 7.8 cm, and 4.6 then 6.7 cm.
- **Alt+F5, Alt+F9 and Alt+R** all work in a fall, and he woke alive each time.

Not checked: the logs outside the two run files; the two newer page commits on the branch (`1641c4c7f`, `c9031679e`).

For the Lead:
- This is seed 1 only.
- It does not cover the axe mend you ordered (a machine in the swing with wood farther off). That still has to be shown on the play commit.
