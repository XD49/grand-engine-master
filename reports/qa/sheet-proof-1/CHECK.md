# Check: SHEET-PROOF-1, is the balance file read, and did the join change the patrol (raider coder)

**PASS WITH NOTES. The file is read, and a missing or broken file now shows on the screen. No code cause for a changed patrol is found, but the page explains the leaning figure wrongly.**

Checked at `f103eca05` (`survival/sheet-proof-1`, cut from `6b1f8b485`), 27 December, park read to add 491. I read the page, the code change, the gate files, the loader lines and the join's own change to the game code. I counted the six traces again and opened all three stills. I ran no Unity.

1. **The time from the tree to his death does not start "when the bot gets to the tree".**
   - He stands at the tree from 275 to 281 s in all six runs. The clock starts when the tree is down and he picks up wood, at 322 to 337 s.
   - By then the machines have known of him for 17 to 50 s. They had bitten him 1, 0 and 4 times before the join, and 0, 7 and 3 times on it.
   - Join run 2 shows it. He has 3.5 health left when he takes the tree, so he dies 1.8 s later.
   - So the figure is mostly the health he has left at that moment. The machines are part of it. "I do not read it as machine behaviour" is not shown by it.
2. **The lean itself is weak.** For the nine values on the page, chance alone gives a lean this strong, one way or the other, about one time in five. Three of the nine come from earlier runs, which I did not open again.
3. **Two more figures lean, and the page does not say so.**
   - First bite to death: 28.6, 40.2 and 29.7 s before; 22.9, 24.9 and 23.5 s on the join. All three are shorter.
   - The patrol's pace, from the page's own numbers: 1.47, 1.48 and 1.58 m/s before; 1.60, 1.57 and 1.62 on the join.
   - Three runs a build cannot settle either one. The pace stays inside the game's own random draw (0.92 to 1.08 of his walk).
4. **One range is wrong.** "2.6 to 15.2 m within a build" should be 1.5 to 15.2. `compare.txt` has join 1 and join 3 at 1.5 m.
5. **Kills are left out of the table.** Before the join he shot 0, 0 and 1 machines; on it 2, 1 and 1. That changes how long he fells and how many still bite.
6. **The red band is not on the play branch.** Until it is, a missing or broken file is silent there unless F12 is open. The page says so.

**Holds up**

- Seeds 1 and 2 pass with the file, before and after the mend: 20 and 21 lines ok, none red.
- `swarm.health` 20 to 40 in the file takes a machine from 2 hits to 4, on patrol and in the raid. So the file does reach the game.
- The file is back. I get the same md5, and the branch does not change it.
- All 101 numbers are the same with the file and without it.
- The band is drawn in all four bad cases with F12 closed, and not with a good file. Two of the four have a still. The gate checks it.
- The code can also refuse a file it cannot read, for example one locked by another program. That path leads to the same band. It was not run.
- The join changed no line that moves a machine, picks its target, or sets its bite or reach. In those files it hands over numbers and reads them out. The water part changes the player and the ground's water reading.
- His own pace on the way is the same on both builds, 1.30 m/s in five runs and 1.24 in join run 2.
- The table's times, places, causes and deaths match the traces.

**Not proved:** a built game; that the patrol is exactly as before. "0 exceptions" and the logged 2.00 to 2.35 m/s have no file here.

**For the Lead**

- The band can go to the play branch. It changes one game file, `CrashWatchSheet.cs`. Run cw41 once on the merged commit.
- On the patrol: the numbers are equal and no moving code changed. I see no bug to chase, and I ask for no more walks.
