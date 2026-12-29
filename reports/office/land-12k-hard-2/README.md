# LAND-12K-HARD-2: hard review of the LAND-12K-1 plan and the crash-on-12-km numbers

Side session of the Office Lead, 29 Dec 2026, office PC (i7-13700, 64 GB).
Reviewed: `origin/survival/land-12k-1` at **9e72aba0c**. Today's land = trunk **aacd8391e**.
Review only. Nothing mended, nothing merged. This branch adds only this folder.

## Verdict

**Go on after these named changes.** Nothing here has to stop Coder 4 today.
With `land12k` OFF the land is exactly today's. The crash numbers I could recompute are right.
What is missing is proof, not land: the crash rule has never run on the branch's own code with the real models, and the seeds tested do not hold the hardest land.

Named changes, in order:

1. **Run the real crash layout on the branch head, in Unity, with the Hauler models**, on seeds 1 to 12 and on **5, 19, 24, 31, 40** by name. Add seed **28** (start circle) and seeds **21, 85, 91** (two nets). Only the home PC can do this.
2. **Land Coder 3's rule on the new repository first**, then rerun the "OFF is today's land" gate. His rule lives on a commit of the old repository that must not be pushed, and it edits five land files.
3. **Decide the fixed places before stage 3 is called playable**: the refused-seed list and the sleeper list are made for today's land.
4. **Say in the plan what the black costs after a code change**: the kept net is thrown away at every compile.
5. **Put `keepNetOnDisk` behind OFF for today's land**, or get the director's yes: it is new behaviour in the played game.
6. **Rerun the OFF gate in Unity after every commit that touches a land file.** Coder 4's own proof (`proof/gate_off_is_trunk.txt`) is 27 commits old.

## Findings, ranked by harm to the director's play

### 1. The black at a first start is still about 15 s longer, and "first start" comes back often
- Coder 4's numbers (home PC): 12 km 35.6 s at a first start, 26.4 s at a second; today 20.5 s and 19.4 s.
- The kept net's key holds the compiled code's own id (`NetKeep.cs:33`). Every script compile gives a new id. So in the editor each pull or code change makes the next start a first start again. *Read, not run.*
- A seed whose first net finds no start place makes a whole second net. On seeds 1 to 100 a start was found on all 100, but **seeds 21, 85 and 91 made two nets**. One 12 km net took 9.3 to 9.5 s in Unity here, and 15 to 19 s in Coder 4's home runs. *Run, .NET; the net is the same in Unity.*
- Against my job 1 forecast: cut 1 forecast 6 to 8 s, measured 8.8 s. Cut 2 forecast 10 s, measured 9.2 s, but only from the second start. My forecast was for a net that leaves the black on every start; the disk form does not do that.

### 2. The crash on 12 km is not proven on the code that will ship
- Coder 3's table was made at **00cd88985**, on older land code. Coder 4 did not run it again and says so.
- I checked the land instead: **the land is the same at both commits** on seeds 1 to 12, both lands, all 9 sums. *Run, .NET.* So the table is not stale for that reason.
- The rule itself is not on `survival/land-12k-1`. It merges without conflict (I tried the merge in memory only), and changes 21 game files, among them `TerrainGen.cs`, `LandStamps.cs`, `GroundWindow.cs`, `GroundChunks.cs`, `GroundData.cs`.
- The plan's contract says Coder 3 works through `LandStamps.Makers` and Coder 4 owns the land. His change edits land files, so the OFF gate must run again after it lands.

### 3. The seeds tested do not hold the hardest land
Ring 70 to 200 m from the start centre, where the crash may lie. *Run, .NET, seeds 1 to 40.*

| Seed | Water | Over 25° | Land against the start centre |
|---|---|---|---|
| 5 (worst of 1 to 12) | 13 % | 17 % | −33 to +56 m |
| 19 | 19 % | 7 % | −28 to +21 m |
| 24 | 0 % | **39 %** | −7 to **+104 m** |
| 31 | 0 % | **32 %** | **−67** to +32 m |
| 40 | 18 % | 18 % | −6 to +88 m |

**Does the crash still find a place on 24, 31, 19 and 40? I could not run the layout rule.**
It takes each piece's size from the Hauler models, and Unity reports "NO facts" for all five pieces on this PC.

A stand-in of my own, which is **not** the rule: a place passes when, within 20 m, at most 10 % of the land is over 25°, the height range is at most 9 m, and no water lies within 30 m. I set it so all 12 of Coder 3's wake places pass.

| Seed | Places passing, of 1112 | Directions with a place, of 12 |
|---|---|---|
| 5 (the real rule placed it) | 125 (11 %) | 10 |
| 40 | 186 (17 %) | 10 |
| 31 | 190 (17 %) | 12 |
| 19 | 382 (34 %) | 12 |
| 24 | 393 (35 %) | 12 |
| best of 40 (seed 26) | 804 (72 %) | 12 |

By the stand-in, seed 5 is the hardest of the 40 and the real rule did place it. That points to "yes" for 24, 31, 19 and 40. It is not proof: the stand-in knows nothing of the pieces' length, the slide line or the fires.

**For home to run with the real rule: seeds 5, 19, 24, 31, 40.**

### 4. Where the crash doesn't fit well, seed by seed
Coder 3's numbers, with mine where I could check.
- **Seeds 4, 5, 7, 9: he wakes in a hollow.** The home circle lies 32.8, 28.4, 28.9 and 22.2 m above his place, 142 to 175 m away. All four heights fit my recomputation to 0.2 m.
- **Seeds 4, 9, 11: the pieces span 24.8, 23.1 and 21.6 m of height.**
- **Seed 5: steepest piece 24.6° against a limit of 25°.** The rule checks slope only at each piece's centre (`OffFlat`). Within 20 m of his place 7.4 % of the land is over 25°, steepest 29.5°.
- **Seed 7: a third of the land within 75 m of his place is water** (32 %). His fires reach 73 m. Coder 3 reports no fire in water.
- **Seed 1: 26 % of the land within 75 m of his place is over 25°**, 10 % is water.
- **Water margin holds.** Nearest water to the crash outline is 11.5 m on seed 1 against a rule of 10 m. From the wake place itself I measure 33 m or more on every seed.
- "Water 99.0 m" in the table is a cap, not a distance. Coder 4 says so.

### 5. Fixed places are still today's, and none is mended
From `FIXED_PLACES.md`, which is read from code and not run. I checked the two that change what he sees.
- **`BadCrashSeeds` (`CrashWatchRig.cs:202`) is today's list** (8, 12, 20, 21, 25, 26, 30, 35, 38, 40). With the crash on, seeds 8 and 12 give seed 1's world, also on the 12 km land. *Read.*
- **`first_sleepers.txt` is counted on today's land.** The game's own start gave 0 sleepers on seed 5. Coder 4's 12 km forest start logs one error: "no place found for sleeper 2".
- The Watcher's mountain: its peak lies 2771 to 3316 m from the start on seeds 1 to 12, inside the 4000 m search. My peaks match Coder 3's on all 12.

### 6. The wind is not a reading on the 12 km land
`CrashLayout.WindTowardDeg` picks the best walkable run out of 36 bearings. Round a level circle many bearings tie, and the first one wins.
- 12 km: tied on **40 of 40 seeds**. "Wind toward 180" on **18 of 40**. *Run, .NET; matches Coder 3's wind on all 12 seeds.*
- Today's land: tied on 10 of 12 seeds too. This is how the played game is today, so it is not to be changed without the director.
- The crash's direction follows this wind. On the 12 km land nearly half the seeds get the same one.

### 7. `keepNetOnDisk` is ON for today's played game
- New behaviour without an OFF switch: a file in `Library/GE-net`, 4.6 MB for today's land, 35.9 MB for 12 km, the newest 4 kept.
- The land does not change: **net read from the disk gives the same 9 sums as net made**, 32 of 32 rows, seeds 1 to 8, both lands. *Run, Unity.*
- Coder 4's own gate for this ran before the commit that turned the setting on.

### 8. Start circle: one seed fails Coder 4's own rule
- Dry on all 40 seeds. Height range 5.6 m at most (seed 1).
- **Seed 28: 84.7 % under 10°**, steepest 23.8°. The gate asks for nine tenths. Seeds 1 to 8 pass, as Coder 4 says.

### 9. Saves, kept land, map, homes, machines
The plan says nothing about them.
- **Saves:** the played game has no save of the land that I could find. `WorldSave` belongs to the older world scenes. *Searched, not exhaustive.* Nothing breaks today. The plan should state the rule now: a save holds the land switch and the land code's identity, because a place on one land means nothing on the other.
- **Kept land (Alt+R, death):** its key holds the whole settings text, so switching `land12k` makes a new land. Safe. *Read.*
- **Map, homes, machines:** I found none in the played game. *Searched, not exhaustive.*
- **Start place** moves from (8, −130) to (0, 0). Everything that asks `StartPlaceM` follows. The items in `FIXED_PLACES.md` do not.
- **Water** stops at the detailed map, about 2.8 km from home, until stage 7. Stated by Coder 4; not checked.
- **Forest:** not checked beyond counting the gates (314 pass, 0 fail).

### 10. Order of work
- Stage 6 (tiers) has begun while stage 3's gate ("all sites found; the first-night numbers against today's") is open. The crash, sleepers and patrol on 8 seeds are the director's first minutes; tiers are far land.
- Stage 5 (laptop) comes after the forest. The black time is the known weak point and should be measured on the laptop before more is added to a start.

## Proven or only stated

| Claim | Status |
|---|---|
| `land12k` OFF is today's land, seeds 1 to 8 | **Proven by my own run**, Unity, 8 of 8, 9 sums. ON differs on 8 of 8 |
| Land unchanged since my job 1 commit | Proven, 16 of 16 Unity rows |
| Land the same at Coder 3's commit and the head | Proven in .NET, seeds 1 to 12. Not run in Unity at his commit |
| Slope tables, seeds 1 to 12 | Proven for the shares: within 1.1 points on the 12 km land and 2.1 on today's, counted as shares of dry land as Coder 4 does. **Height range: mine is larger by up to 6.6 m** (12 km seed 2, 200 m circle: 69.6 m against 63 m) |
| Wake place heights, Watcher peaks, wind | Proven, 12 of 12 |
| Slope under pieces, height span, dry walk, fires, sleepers | **Only stated.** Needs the Hauler models |
| Layout on the branch head | **Only stated** |
| Start circle level and dry | Proven on 39 of 40 seeds; seed 28 fails |
| Fixed places list | Only stated: read from code |
| Start times | Coder 4's, home PC. Not measured again here |
| .NET and Mono give one net | Proven (job 1, and again here). The ground on top still differs between them on every seed, as the plan admits |

## What could not run because of the Hauler files
- `CrashLayout.Make`, so every piece-level number: slope under the pieces, height span, water nearest the outline, dry walk, fires, shelf.
- Coder 3's compare tool `CwLandCompare`.
- The game's own start with the crash on.

## What was run
- **Unity 6000.6.10f1, batch, `-nographics`, under the shared lock**, no other Unity running:
  - head, seeds 1 to 12, both lands: `out/sums_unity_9e72aba0c.txt`
  - trunk aacd8391e, seeds 1 to 8: `out/sums_unity_trunk_aacd8391e.txt`
  - kept net, seeds 1 to 8, both lands, made then read: `out/sums_unity_kept_net_9e72aba0c.txt`
  - check script: `src/FableLandCheck.cs.txt` (copied in for the run, removed after, never committed into the game)
- **.NET, the game's own land code compiled outside Unity** against Unity's real core library:
  - sums at 9e72aba0c and 00cd88985: `out/sums_net8_*.txt`
  - slopes, ring, peak, wake place: `src/crash.cs`, `out/crash_*.txt`
  - wind and land round the wake place: `src/crash2.cs`, `out/wind_wake_*.txt`
  - start search, seeds 1 to 100: `src/tries.cs`, `out/start_search_12km_seeds_1_100.txt`
  - stand-in places: `src/proxy.cs`, `out/standin_places_12km_seeds_1_40.txt`

## Weak points of this review
- .NET and Unity differ in the ground by millimetres to centimetres (job 1). Slopes and shares are not touched by that; a water or dry point at an edge can flip.
- The wake places are known only to the whole metre and degree of Coder 3's text.
- My sums use the bare land without forest and without crash stamps.
- The stand-in in finding 3 is mine and tuned on 12 places.
- The times in the start-search file are not start times: four runs shared the PC.
- Not tested: forest, tiers, water sheets, the game's own start, anything on a laptop, any player build.
- The merge of Coder 3's rule was tried in memory only; nothing was built from it.

---

## Added 29 Dec 2026, 14:25: second reading on 81a55e978 (asked for by home)

Run in Unity 6000.6.10f1, batch, no graphics, under the shared lock (14:16 to 14:23), on `survival/land-12k-1` at **81a55e978**. This is my own check (`src/FableLandCheck.cs.txt`), not Coder 4's proof file; I did not read or copy its numbers.

| Check | Result |
|---|---|
| `land12k` OFF at 81a55e978 = trunk aacd8391e, seeds 1 to 8, my 9 sums and the spawn place | **PASS, 8 of 8 seeds, all 9 sums equal** (`out/sums_unity_81a55e978.txt` against `out/sums_unity_trunk_aacd8391e.txt`) |
| ON changes the land (asked: seeds 1 and 2; run: seeds 1 to 8) | **PASS**, 9 of 9 sums differ on every seed |
| `keepNetOnDisk` works only for the 12 km land, in the code | **Yes.** `TerrainOne.cs:154`: `NetKeep.On = keepNet && settings.shape.valley.land12k && !have;` It is the only place that turns the keep on, and `NetKeep.Get` makes the net without a file when it is off. The field's own text now says the same. Its default is still on. |
| An OFF run writes no new file in `Library/GE-net` | **PASS.** The folder was the same 4 files (name, size, time) before the checksum run, after it, and after a real start of today's land on seed 1 (Coder 4's start probe, quick). The start's own line: "its river net made, not kept". |
| The same check can fail: a real ON start, seed 1 | It wrote `net_1_ecd2c5f6e6ae782b.bin` (35.9 MB) at 14:22. So the listing does show a new file when one is written. |

Rows are in `out/kept_net_starts_81a55e978.txt`.

**Finding 2 is partly out of date.** Its first lines say the crash rule is not on `survival/land-12k-1`. The crash rule has since been merged into the branch (crash-rebuild-clean, 12:31). What stays true: I have not run the merged rule on the 12 km land, and it cannot run on this PC without the Hauler files. The seeds to run at home are unchanged.

Weak points of this reading:
- The 4 files in `Library/GE-net` before the run were left by my own kept-net test at 13:00. The ON start removed the oldest of them (`net_7_2a19832a260f9ac0.bin`), so the keep seems to hold 4 files at most. I did not check that limit in the code.
- The real starts were seed 1 only, in batch with no picture, with the quick option. Both ended with exit 0 and no error.
- My checksum run sets the switch itself and does not go through `TerrainOne`, so only the two real starts test line 154.
- The start probe printed "Unity programs on the PC now: 2" in both starts. My batch waited until no Unity.exe was running and held the lock; I did not find out what the second one was.
