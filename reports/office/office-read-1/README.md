# OFFICE-READ-1: six unread branches, read against the play branch
Play branch: `survival/sleeper-1` at 3ef998a2c. By reading only. Nothing was compiled or run.

| # | Branch | Merges clean? | Touches something locked? | Verdict |
|---|---|---|---|---|
| 1 | crib-1 (dad29be84) | yes | none found | **MERGE** |
| 2 | craft-slice-1 (8ac2f858c) | yes | not wood, fire or cold. It replaces the old bench and raises the clothes price; he said "approve" to the slice, not to the numbers | **MERGE AFTER** F is tried by hand on seed 2 and he is told the new prices |
| 3 | roof-1 (6eb9fa995) | **NO**, 1 file | **YES**, how long the hull fire lasts. But he ordered the roof himself (26 Dec) | **MERGE AFTER** the conflict is solved, the last mend is run, and one night is measured on today's play branch |
| 4 | cam-tight-1 (6e76af571) | yes | camera, item 18, still "let me try first". Also the climb camera, item 20 | **NEEDS THE DIRECTOR'S WORDS** |
| 5 | fire-words-1 (0416a8b41) | yes | **YES: how logs lie and roll, at every fire. No switch** | **NEEDS THE DIRECTOR'S WORDS** |
| 6 | log-side-1 (670f0bc33) | yes | **YES: the same, and one step more** | **NEEDS THE DIRECTOR'S WORDS** (same question as 5) |

**The most important finding.** fire-words-1 sounds like words only. It is not. Two of its commits (b153983fe, 1ab3a149e) change how every log turns when it wakes.
Logs roll and creep less with them. He locked "free wood feel right now" on 28 Dec, after playing 87674aa49. These commits were written on 26 Dec, before the lock.
They are not on the play branch, so what he liked is the wood WITHOUT them.

**Merge trap.** crib-1 conflicts with fire-words-1 and with log-side-1 in `WoodBodies.cs`. Each is clean against the play branch alone, but not one after the other.

File names below are under `GrandEngine/Assets/_Survival/`. "(branch)" or "(play)" says which version the line number belongs to.
"Report:" = its own words, shortened. "My reading:" = what I see in the code.

## The shared build piece (BUILD-1), in branches crib, fire-words, log-side and roof
All four hold it up to 7b757e767. Judged once, here. Whichever merges first brings it in.

- It makes a built game (not the editor) start the sleeper world. `Loop/BuildStart.cs` is not compiled in the editor.
- `Camp/PlayLog.cs:37` (branch): another log folder, in a build only.
- `WatchBeam/WatchBeamRig.cs:214` (branch): a filter so wood is not drawn into the light passes. Report: 0 of 2,073,600 pixels changed.
- ProjectSettings: fog and instancing shader variants are kept in a build. Survival_Loop is now first in the scene list, Survival_Fire2 is off.
- **Fits the play branch today?** My reading: yes. Its four start switches are the same four that `SleeperStart` has on the play branch.
- **Locked: none found.** I read every runtime hunk.
- Weak. Report: one seed, one route, one laptop, a bot played it, no save was loaded in a build. My reading: it was built at 498873ce1. No build was made from today's play branch.

## 1. crib-1: MERGE
**Merge:** clean. Conflicts later with fire-words-1 and log-side-1 (`WoodBodies.cs`, the line that sets a log's weight).  
**What changes for the player:** nothing.
- Runtime: `FireScene/WoodBodies.cs:48` (branch) turns two fixed numbers into named ones with the SAME values (0.02 kg, 0.5 m/s). Used at :109, :117, :227.
- `WoodBodies.cs:296` (branch): a new question, "how deep is this log inside another". The game never asks it.
- `FireScene/WoodRise.cs` is new and only the tests use it.

**Locked check: none found.** An earlier try to limit how hard logs push apart (2fcfc7797) was taken back in the same branch (58c9fa8b0).  
**Weak points**
- Report: seed 4 is "NOT green yet", it waits for the Checker. Seeds 2 and 4 each have one named exception. The old known pop is still red on seeds 1 to 3. Why two branches seesaw is open.
- My reading: the tests ran on the wood from before FREE-WOOD-1/2. Their results say nothing about the wood he likes now. Run them again after the merge.

## 2. craft-slice-1: MERGE AFTER F is tried by hand on seed 2, and he knows the prices
**Merge:** clean. It sits right on 3ef998a2c.  
**What the player gets** (runtime)
- Scrap metal, cloth and powder tins lie round the wreck. F takes one, a held F takes all near. Big plates break with the axe.
- He builds the bench by hand from 6 metal, only near one fixed spot in the hull. A left click opens a list: warm clothes, rifle ammo.
- New file `CrashWatch/CraftSlice.cs`. Small hooks in eight other code files.

**What it takes away** (my reading)
- The old bench: a ghost offered in the open near where he wakes, filled with sticks. In the crash world BENCH now always goes to the new one (`Loop/LoopCraft.cs:227`, branch).
- The help that went with it: the cloth on the ghost, on the tree, and the trail (`CrashWatch/ClothesTeach.cs:40`, branch). The cloth marks on the dead stay.

**Locked check**
- Wood, fire, cold, climbing, aiming, machines: no rule changed. None found.
- **Clothes cost more:** `clothes.cloth` 3 -> 4 in `numbers.csv:65` (branch), plus 2 metal (`craft.clothes_metal`), plus 6 metal for the bench. He gets warm later. Commit bb144043e and after. The Lead's log on main says he answered "approve" to the slice (entry 617, 28 Dec). It also says the three questions, clothes cost among them, were NOT answered.
- "Wake at the hull + axe + bench" is on his approved list (item 6). This slice changes which bench and how it is made. That is inside what he approved, but he has not played it.
- One F rule (item 16): it follows the rule. It asks `CoreOwns`, and it signs in to `FKey.CrossHas` (`CraftSlice.cs:80-81`, branch). My reading: scrap within about 35 cm of the crosshair wins the F over wood lying beside it.

**Switch:** `craft.on` in numbers.csv, **default 1 = on** (`CrashWatchSettings.cs:119` craftOn, branch).
**The switch is not complete.** With `craft.on` 0 the clothes still cost 4 cloth, not 3. The tooltip says "the play build as before it". To go back fully, set `clothes.cloth` to 3 as well.

**The two known open faults**
- **F on seed 2.** The facts file says 4 FAILED on seed 2; seeds 1 and 3 PASS (`facts31fix1_seed2.txt`, lines 12-34 and 81). My reading: this looks more like the test than the game. For three frames the piece was aimed at, the core did not own F, and the log says "key seen False". So the pressed key never reached the game's keyboard. This is a guess from the log, not proved. One real press of F on seed 2 settles it. On seed 2 the walk to the bench also failed: his feet ended 30 cm above the bench's foot.
- **Q tosses the piece.** This branch does not cause it. It changes nothing in the hold or wood code. The Lead's log (entry 637) says a piece lifts 93 to 95 cm in 0.3 s even with no bench near. In the play branch `Hold/HoldRig.cs` `LetGo` (from :418) tosses toward the crosshair, or keeps the hand's swing, by design. It is locked wood. Leave it.

**Weak points**
- Facts: the click that opens the list was never proved (the gate opened it itself). Time, weather and warmth were forced.
- Facts: wood let go over the bench mostly does not stay on it.
- My reading: loose pieces are drawn at a fixed height. New snow can cover them, and they do not sink when snow melts.
- My reading: there is no report page, only three fact files.

## 3. roof-1: MERGE AFTER the conflict, one run, and one night
**Merge:** NOT clean. One file: `FireScene/WoodFireRig.cs`, two neighbouring lines in `Setup()` (:168-169 at the base, :170-171 on the branch).
- The play branch changed the line that makes the wood bodies (solid hull floor `FloorOver`, and the snow height).
- roof-1 changed the line just above it (makes the roof and hands it to the fire).
- Both are wanted. Keep **the play branch's bodies line** and **roof-1's fire line**. Taking roof-1's side whole would bring back the old bodies line, and the hull floor would stop being solid for wood.

**Shares with fire-words-1:** everything up to 18195f1d7: BUILD-1 and the early fire words.
It does **not** hold the two log commits (b153983fe, 1ab3a149e). So roof-1 does not change how wood lies or rolls. Its `WoodBodies.cs` is not changed at all.  
**What the player feels** (runtime)
- Falling snow no longer cools a fire under a roof (`Fire/WoodFire.cs:238` and :381, branch; commit 73497a943).
- Stored wood under a roof gathers no snow (f1b1ce3f8).
- No snow falls on ground under a roof (`Core/DriftRules.cs:223`, `Snow/SnowField.cs:171`, `GroundRoof` in `FireScene/GridWoodSnow.cs:156`; commit 28f32231b and after).
- "Roof" = hull, wrecks, sleepers, rock, wood he has built.
- Wind, cold, drying and burn speed: not touched.
- The early fire words come along. They show only behind F12.

**Locked check: YES, one, but by his own order.**
- The hull fire lasts longer. Report: two branches flamed to about 407 s without the roof, and to 453-565 s with it. The snow took about 7 % of its heat in a blizzard, now 0.
- Any other wreck fire that has something overhead also lasts longer. The wreck fires and the night are locked since 28 Dec.
- His words: "Agree. Hull count as roof", "that is how roof work everywhere", "easier night is okay" (26 Dec). They cover this change.
- But they came BEFORE the hull fire got thicker start wood (28 Dec, PLAY-FIX-6). Both together were never measured.

**Switch: none** in the settings. By code: set `W.Overhead` and `W.OverheadStored` to null and leave out the `GroundRoof.Tick` call (`WoodFireRig.cs:245`, branch).  
**Does it still fit the play branch?** My reading: yes.
- The play branch hides falling flakes under a roof (`CrashWatchRig.cs:1202`, play). That is only the look. roof-1 is the rule. They do not do the same job twice.
- `quickLookup` and `windNearHeat` are other lines of `WoodFire.cs`, and their meaning is not changed.

**Weak points**
- Report: the last mend (6eb9fa995, a long jump keeps the roof's memory) is **compiled, not run**.
- Report: the ground part goes over the 2.5 ms frame limit: 3.7 and 4.3 ms worst, and 11 to 16 ms in one frame after a jump of 300 m.
- Report: almost no snow fell in the ground walk (0.07 cm), so only the tests show that part.
- Report: the ground part can be left out of a merge. My reading: if frame time matters, hold that half back and take only the fire and stored-wood half.
- My reading: snow that already lies under the hull stays there. He may expect it to be gone.

## 4. cam-tight-1: NEEDS THE DIRECTOR'S WORDS
**Merge:** clean. Both runtime files are unchanged on the play branch since the base 122b0f749. So the meaning still fits.  
**What the player feels** (`Core/FollowCameraClip.cs`, all on the branch)
- Under ANY roof the camera comes closer and lower, and the view tips down: `roomAnyRoof` :60, used at :372. In the play branch this happens only as far as a wall cuts the camera arm.
- The camera stays under the roof and changes shoulder by itself: `roomKeepIn` :61, choice at :351-365.
- With a wall right behind him it goes to a close view over the shoulder: `roomSlotArmM` :91, :385-407.
- The camera no longer bumps on the unseen capsule round his body: `KeepOut` :146-147, commit 385a1a218. This works everywhere, also in the open and on climbs.
- `FreeClimberMore.cs`: a test switch only, no change by default.

**Locked check**
- **Item 18, camera: "let me try first".** This branch changes it in and near the hull, where he wakes.
- **Aiming (item 19, approved):** the shoulder change and the lower view change the aim picture under a roof. The aim rule itself is not changed.
- **Climb details (item 20, "approve for now"):** the capsule mend also changes the camera on climbs. Report: less jolt.
- What he has already said. 27 Dec: "Yes fix camera in tight space". The Lead's log (entry 553, 27 Dec) says he approved the card with both picks, "use the mended camera" and view A. That was from pictures. The next day, on the list of 22, he said about the camera: "let me try first".

**Switch:** `roomOn` :59, default **on**. But it also turns off the older room rule he has now.
To get today's play camera: `roomAnyRoof` off, `roomKeepIn` off, `roomSlotArmM` 0. Report: that this is exactly equal to the play camera was not proved. The capsule mend stays on even then (`KeepOutIsWorld` :145 is for tests).  
**Weak points**
- Report: "Nobody has looked at this in play." Stills only, one run each.
- Report: the doorway is only half mended. The camera is nearer than 1.0 m for 0.90 to 1.36 s on all 8 walks.
- Report: on walks it is worse than the play camera in places: 11 shoulder changes against 0, and nearer for longer on 5 of 8.
- Report: standing still it is better: 22 of 56 turns red against 38; in the hull 9 of 32 against 20.
- My reading: `RoomHold` (:311) is meant to switch the keep-in part off for special cases. No code in the branch sets it.
- My reading: an earlier form of this camera was merged and taken out again on 26 Dec (809d9662a, b12c5e765).

**The one question for him:** "You approved the tight-space camera from pictures on 27 December, and on the 28th you said 'let me try first' about the camera. Shall I put the new one in now, so that your try is on it: closer and lower under a roof, changing shoulder by itself?"

## 5. fire-words-1: NEEDS THE DIRECTOR'S WORDS
**Merge:** clean as text. In meaning it brings back a rule about how wood turns.  
**What the player feels**
- **Words at the fire:** nothing in normal play. They show only behind F12 (`FireScene/WoodFireLast.cs:299`, branch).
- **Wood: yes, he can feel it.** See the locked check.
- `NightScene.cs:191-211` (branch): the fire's count can now ask what wind and snow come tonight. It only reads. It changes no weather.

**Locked check: FOUND. `FireScene/WoodBodies.cs`, no switch.**

| Where (branch) | Commit | Play branch now | What it does |
|---|---|---|---|
| :153, used at :162 and :353 | b153983fe | :156 and :347, `FromToRotation(Vector3.up, axis)` | A log woken by the fire keeps the side it lies on. Today it is set on an edge and tips over |
| :155, used at :115 | 1ab3a149e | no such line | Every new wood body is turned onto a flat side first, by up to 22.5 degrees |

- Report: burning logs went 38 cm (middle) and 62 cm (most) before, and 8 and 18 cm after. The highest tip in a pile grew from 6.2 to 12.0 cm.
- So logs creep and roll much less while a fire burns. Logs dropped or fed still fall as free bodies. Nothing is held or placed.
- Against it: "free wood feel right now" (28 Dec, LOCKED). And FREE-WOOD-1: "no placing, turning, easing or holding of fed pieces". The second commit IS a turn.
- For it: the edge is a fault of the code, not real rolling. But a rule from him says such a finding goes to him first.

**The words alone can be split off.** My reading: leave out b153983fe and 1ab3a149e, and the `WoodBodies.cs` part is gone. Their tests would then be red, and the counts would be less right.  
**Does the rest fit the play branch?** My reading: yes.
- `RuleAt` (branch :200) copies the wind rule of `MildWeather`. The play branch mended how that wind is applied (:179, WARMTH-SWING-1), not the wanted wind. The copy still says the right wind, except in the few seconds when one weather blends into the next.
- But it is a second copy of one rule. If someone changes `MildWeather`, the words will be wrong with no error.

**Weak points**
- Report: "nothing of it enters the play build before the director's first play". Five gates are red.
- Report: the safety share 0.92 is a stand-in and must be fitted again after the log mend.
- Report: 236 of 245 tests pass. The slope tests are red: a log creeps up to 2 cm at each new body plus wake. log-side-1 mends that.
- Report: the frame limit of 2.5 ms is broken; the longest single step was 8.6 to 10.3 ms. My reading: only with F12 on.
- Report: 1ab3a149e was not read by the Checker.

**The one question for him** (also for branch 6): "When the sticks under a log burn away, the log now tips and creeps by itself, often 40 cm or more over a fire's life. You said the wood feels right now. Keep that, or shall a log stay on the side it lies on and move much less? Dropping and feeding stay free in both."

## 6. log-side-1: NEEDS THE DIRECTOR'S WORDS
**Merge:** clean. It holds ALL of fire-words-1, so that verdict comes with it. It cannot go in without it.  
**What it adds** (runtime)
- Each log remembers the side it lies on (`Fire/WoodFire.cs:51`, branch).
- A log's body made new starts on that side, not on a level flat (`WoodBodies.cs:115` and :157-160, branch; commit c5e4a7123).
- The side is saved (`FireScene/WoodFireFreeze.cs:147`, read at :168, branch).

**Player feels:** after a load, or when he walks away and comes back, logs on a slope or on other logs stay where they were. Report: 10 degree slope, 8.5 to 9.4 cm before, at most 0.1 cm after.  
**Locked check: FOUND, the same as branch 5.** `WoodBodies.cs:153`, `:170`, `:361` (branch) are the fire-words change. `:115` and `:157` replace the turn onto a flat. No switch.
My reading: this added step is milder than branch 5's own. It puts a log back as it lay, instead of turning it.  
**Saves:** my reading: safe both ways. The format number is unchanged and the new numbers stand at the very end. An old save reads as "side not known". Report: tested both ways.
**Weak points**
- Report: 260 of 260 tests pass, but the 33.75 degree fire only just (9 cm, limit 10). Two other fires of that test moved more than before; why was not looked at.
- Report: the save in the game held cold wood only. No fire was burning in it. No older save file was tried.
- Report: run in the wood scene, not in Survival_Loop. The play branch's solid hull floor was not part of it.

**Verdict:** if he says yes to the question in 5, take log-side-1 and not fire-words-1 alone. If he says no, take neither as it is.

## If you want an order
1. crib-1. 2. craft-slice-1, after the F try. 3. roof-1, after the conflict and one night.
4. cam-tight-1 and 5. log-side-1 (with fire-words-1 inside) only after his answers. log-side-1 then conflicts with crib-1 in one line of `WoodBodies.cs`.

## Weak points of this page
- **Nothing was compiled or run.** All by reading code, reports and `git merge-tree`. "Fits" means I saw nothing that breaks.
- The numbers marked "Report" are the branches' own. I did not check them against the raw logs, except the craft facts files.
- The log distances in branch 5 were measured on the wood from BEFORE FREE-WOOD-1/2. On today's play branch the difference may be bigger or smaller.
- That he approved the craft slice and the camera card comes from the Lead's log on main (`park-12-12-early.md`), not from his own message.
- That seed 2's F fault lies in the test and not in the game is my guess from one log line.
- I did not read the long fact files, stills, materials or .meta files. Test and gate code I only skimmed.
- I did not check any of the six against `crash-rebuild-1` or `land-keep-1`, where new work goes on.
- Pairs were tested for text conflicts two at a time only, not all six together.

## Checked by the Office Lead
Read in the diffs myself: crib-1's `WoodBodies.cs` hunks (same values as play: 0.02 kg and 0.5 m/s, so no change), both log commits in fire-words-1 (they do change how a log lies, no switch), and the changed rows of craft-slice-1 in `numbers.csv`. Log entry 553 (camera approved from pictures) read too. The rest was read by a helper only.
