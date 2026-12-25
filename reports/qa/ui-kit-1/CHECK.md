# Check: UI-KIT-1, the build menu and the F12 test panel

**PASS WITH NOTES.** All of the order is on the two layouts, and the pages say what the game does not have. A few limits are missing from the page.

Checked at `6a817a142` on main, 26 Dec: the page and all four pictures. Code read at `fbb1c412a`, piece sizes in `TwoSides/v03/stats.json`. No Unity run.

**The test panel**

1. **If the panel takes the place of the test text, the text has no home.** About 30 places in the code ask the F12 switch before they show test text. The fire's words are kept behind F12 by the Lead's ruling (add 181), and so are the Alt test keys (add 168). The page asks for the Lead's word on F12, but does not say what turns those on afterwards.
2. **"One of the four tiers of the world" stands as a fact.** The UI Designer's message calls it their own reading. The page should say so too. The Lead's order says "which place's enemies come".
3. **Typing a seed uses the number keys, which also pick from the item bar.** The page does not say that the bar must ignore them meanwhile.

**The build menu**

4. **The height of the concrete pieces is missing from the open list.** The page names only the width. The short concrete wall is 3 m high, the pier and the doorway are 4 m. The steel wall is 2 m. Whether the build system takes pieces this high is already open with the Lead.
5. **The item bar change is a change to something the director approved.** The page says so and calls it a proposal. It needs the director's yes.
6. **Three materials are shown open at once, two with "?" as price.** The page says both. On picture 1 the "?" is explained. Not on it: when steel and concrete open is not decided.

**Holds up:**
- In the build B steps through the pieces, left click sets, right click takes back, R turns the stair. A wood wall costs 3 sticks (`GridBuild.cs` 49, 143 to 153).
- The combined world has no building code in use.
- The ten refused seeds are the same as in `CrashWatchRig.cs` 202.
- Stop: no new wave. The living machines go for where he was last, and leftovers leave after a time with nobody in reach (`RaidClock.cs`).
- Both 1080p pictures say "MOCK-UP, not a game screen" and name what is not in the build. The ghost off the crosshair is written on picture 1.
- The older decision "wood first, stone later, steel late" is named, with concrete against stone left open.

**Not checked:** the wheel clash was read in the code only: `HoldRig.cs` turns a held piece with it, and `Dig2Rig.cs` uses it for two test tools.

**For the Lead:**
- What F12 does with the old test text and the Alt keys once the panel exists.
- "Enemies of": the four tiers, or single places.
- The director's yes on the bar turning into the build menu.
