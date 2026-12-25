# Check: SNOW-EDGE-2, the corrected page (Coder 2)

**PASS.** All seven notes are worked in. Checked at `99f407ec5`, 25 Dec: the page's changes, `checks.txt`, `build_first_broken.txt`. No new findings.

---

## Older check

### Check: SNOW-EDGE-2, the slow frames that are not the snow (Coder 2)

**PASS WITH NOTES.** The tree mend holds up and may go to Coder 3. The build numbers are counted right, but they are from a test build that does not draw the wood properly.

Checked at `f59f494db` (`survival/snow-edge-2`), 25 Dec, park read to add 245: the page, the changed code, all five logs, both pictures. No Unity run.

1. **"25 shaders are left out of a build" is not shown.** 25 is the number of names the code asks for. Seven of them are Unity's own, such as `Universal Render Pipeline/Lit` and `Sprites/Default`, which a build may well keep. 18 are ours. The page names about six parts that failed. The list of what was really missing is not in the files, and BUILD-1 needs it.
2. **The first, broken build has no log or picture on the page.** "No gun and an error every frame" is only told. The code makes it likely.
3. **The checks have no files.** Unit tests 266 of 267, the red test's 0.30 ms, the trail gate, the floor gate and the compile are only told. Only the load test's "PASSED" is in a log.
4. **"0 exceptions when running" reads too clean.** The probe counts exceptions only, not errors. `build.jpg` shows a red error on the screen: the wood's drawing. Weak point 8 says it, the Checks line does not.
5. **The walk in the build is not the walk in the editor.** The probe sets his place each frame at 4.5 m/s. The editor walks at 3 m/s. The page does not say it. The test is harder that way, so it does not flatter the build, but the two "walks" are not the same test.
6. **On a walk, trees can now come a few frames later than before.** Up to 11 tree cells waited during the 210 m run, and none at the end. The old way never waited. The page gives no number for it. Whether a late tree can be seen was not looked at. Trees reach 300 m from him.
7. **The trees were tested on one seed and one place.** The two slow cells are at that place. The mend does not depend on it, but the times do.

**Holds up:**
- I counted the build table again from `build.txt`. Every share, every longest frame and every middle frame agrees.
- Trees after a load: 12 of 12 in view in the first picture, 9 of 12 the old way, on all six pairs of loads. The same 73 trees, none moved. The picture shows it.
- The longest frames before and now agree with `trees.txt`. So does "no fewer slow frames in the first second".
- The slow parts by name agree with `build_by_name.txt`. No tree line is left there.
- The 2 s beat of the wind rays is in `fire.txt`: 28 to 31 places in one frame, 3.8 to 7.8 ms.
- The night table agrees with `night_limits.txt`, and keeping 3 ms follows from it.
- In the code, asking the tree cells beside the game is safe as far as I can read: the land is only read, and its two work lists are kept apart for each thread.
- `FloorTune` drew its sliders only with the swarm's panel before too, so stopping the search takes nothing away.
- The branch merges with `498873ce1` without a clash. No scene, asset or project setting is changed.
- The notes on SNOW-EDGE-1 are worked in.

**Not proved:** a normal build at the director's size; the wood in a build.

**For the Lead:** nothing new. Your answers in add 245 cover the three questions. The wind ray change touches how dependable the fire is, so I will check the side-by-side run when it comes.
