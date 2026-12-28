# LAND-12K-HARD-1: why the land differs between .NET and Mono, and where the first start goes

Side session of the Office Lead, office PC, 29 Dec 2026. Order: home Lead, `msgs/20261228-212134-home-to-office-order.md`.

**Base of this branch: `survival/land-12k-1` 443c79813**, not aacd8391e. The 12 km land code is only on
443c79813 (it contains aacd8391e), so the patch sits on top of that commit. The Office Lead agreed.
Nothing here is merged anywhere. Coder 4 takes what is wanted.

PC for every number that says "run": office PC, Intel i7-13700 (24 threads), 64 GB, Windows 11,
Unity 6000.6.10f1 in batch with `-nographics`, editor, Mono. No game window, no GPU.

## 1. Weak points first

1. **The mend is not free.** One height sample costs about 30 to 50 % more on Mono when every step is
   rounded. In one timed start each: today's land 7.5 s -> 9.1 s of land work (+1.5 s), the 12 km land
   25.4 s -> 30.5 s (+5.1 s). Most of that is in two places that sample heights a million times (the water
   sheets and the 4 m height grid). One run each, so take it as "about". Cut 1 below removes most of it.
2. **"Bit-identical" is proven for four runtimes on ONE PC**: .NET 8, Unity's Mono outside Unity (three
   JIT settings), the Unity editor in Release mode, the Unity editor in Debug mode (2 seeds only).
   **Not tested: a built player (Mono or IL2CPP), another PC, another CPU maker, another OS.** The sin,
   cos, atan2, exp and pow calls come from the system's C library. They agreed here. On another machine
   they may not, and no rounding can mend that; only own tables or own polynomials can (see 2.6).
3. **Today's land moves if the mend is switched on.** Up to 2.9 cm at a handful of points per seed, less
   than 0.1 mm at almost all others; start place and sub-biome grid stay the same on seeds 1 to 8 with
   land12k OFF. So the mend is behind a switch that is OFF (the define `LAND_STRICT`). With the switch off
   the land is today's on seeds 1 to 8: run in Unity, see 2.5.
4. **But "today's land" is already not one land.** The Unity editor in Release mode, the editor in Debug
   mode and .NET each make a slightly different ground from today's code (run, 2.2). A built player was
   not tested and may be a fourth. What the director played is the editor's Release land.
5. The start times were taken with the Unity lock held, no other Unity running (checked before each
   start). Other sessions on this PC may still have used some CPU. Two plain runs each, close together;
   one mended run each.
6. **The starts were measured with crashRebuild OFF (its default; no asset sets it) and without the real
   Hauler files.** The 22 Hauler files (`CrashWatch/Resources/CrashWatch/Hauler`, .fbx and `tex/*.png`)
   are 130-byte LFS placeholders in this worktree; the real ones are neither on this PC nor on the
   server. Unity "imports" the placeholders once, when the editor opens the project, before the press;
   BLACK counts from the press, so the import is not in the numbers. With crashRebuild off the hauler
   pieces are not laid. So: the land rows are not touched; the "after the land" rows are the old crash
   site's, and a start with crashRebuild ON and the real models was not measured and will be longer
   there. The land sums do not read these files. No file Unity wrote for them is committed.
7. Coder 4's start probe ends with a crash in every run here ("Crash!!!" at `Land12kStart.Still`,
   `Camera.Render`), after the BLACK line and the PASS lines are written. It is the still pictures with
   `-nographics`. The numbers are from before that. Not mended (not this job).
8. `World/Noise.cs` is shared: `WorldGen.cs` and `WorldMeshes.cs` use it too. With `LAND_STRICT` on they
   get the rounded noise as well. Not tested what that moves there.
9. Not rounded on purpose: `Core/GroundData.cs` (live snow, other namespace), the Burst jobs in
   `NetJobs.cs` (they are strict already; Coder 4's gate compares them on 3 seeds), `WaterSurfaces.cs`,
   `TerrainOne.cs`, `LandStamps.Fill` is rounded but not inside any of my sums.
10. The first mended Unity pass ran twice by my mistake (two starts close together, both wrote the same
    32 rows). The Office Lead also saw one of my checksum runs overlap the Coder's gate at 06:39. Sums do
    not care; no timed start is from those runs.
11. The cuts in part 3 are forecasts from the measured phases. None of them is built.

## 2. Part A: the cause

### 2.1 The cause (run)

It is not one line. It is one rule, in about 1,900 places.

Mono computes float sums in double and rounds to float only when a value is stored to memory, cast with
`(float)`, or passed through a call that is not inlined. .NET rounds after every step. So

    float h = a * b + c * d;      // .NET: 3 roundings.  Mono: 1 rounding, and which one depends on inlining

gives two answers that differ in the last bit, and the land code then feeds that bit through thresholds
(`if (d < w)`), `Floor`, and min/max picks, where it sometimes grows to millimetres or centimetres.

The river net (`ValleyNet`) was hand-rounded already (PARITY-1, then Coder 4). **Its arrays are the same
on every runtime, in every run here.** What is not rounded is the map on top of the net:
`ValleyMap.cs`, `ValleyMapNet.cs`, `TerrainGen.cs`, `LandStamps.cs`, `DeadForest.cs`, `World/Noise.cs`,
and UnityEngine's own helpers that hold more than one step: `Mathf.Lerp`, `InverseLerp`, `SmoothStep`,
`Repeat`, `Vector2.Dot`, `Lerp`, `magnitude`, `sqrMagnitude`, `normalized`, `Vector3.normalized`,
`Rect.xMax`, `yMax`, `Contains`.

Why Coder 4's proof did not see it: `ValleyNet.Fingerprint()` covers only the net's height array. The
ground the player stands on comes after it.

Counted by the tool (run): 1,636 float steps, 69 `op=`, 192 helper calls in the 7 files.

### 2.2 How big, and where (run)

Same seed, same code, plain (today's code), seed 1, sum of the 1 m ground 1024 m round the start:

| runtime | land12k OFF | land12k ON |
|---|---|---|
| .NET 8 | 14386245948248980486 | 10955425120035458234 |
| Unity editor, Release | 15528931142497833658 | 15778641670067078457 |
| Unity editor, Debug | 10732155205069141529 | 7130913889543532172 |
| Mono outside Unity | 10671685904348130456 | differs too |
| Mono, inlining off | 4772045185541563187 | differs too |

So **today's land has it too**. FAIL for plain code on all 8 seeds, both lands. The net sums are equal in
every row.

Unity editor (Release, plain) against .NET, point by point, all 8 seeds (`unity/sizes.txt`):

- Today's land: 68 to 88 % of the near ground points differ. Nearly all by less than 0.1 mm. Largest per
  seed 0.5 mm to 29 mm (seed 4, 458 m east and 405 m south of the start). Far land: about 70 % differ,
  largest 0.3 to 4 mm.
- 12 km land: 17 to 34 % of the near points differ, largest 0.9 mm to 51 mm (seed 2, 46 m west and 404 m
  south of the start). Far land: about 2 % differ, largest 45 mm (seed 1).
- Water: on seeds 4 and 7 (today's land) and 5 and 6 (12 km) **one or two points are water on one
  runtime and dry on the other**. It is the shore line moving by one point.
- Sub-biome grid: equal everywhere, except **12 km seeds 1 and 7**, where the Unity editor draws a
  different sub-biome grid than .NET from the same seed.
- Start place and tries: the same on all 8 seeds, both lands.

The big points sit where a threshold flips: a bank edge, a shore, a cross cut's rim.

### 2.3 The smallest mend (run)

Round every float step in those 7 files, by tool, not by hand:

- `tools/land-strict/rw.cs`: reads the C# with Unity's own Roslyn, wraps every float `+ - * / %` in
  `(float)( )`, rewrites `a op= b`, and swaps the UnityEngine helpers above for own ones in
  `Terrain/SM.cs` that do the same steps, rounded. It names every UnityEngine helper it does not know
  as "NOT ROUNDED", so new code cannot slip through.
- `tools/land-strict/mend.sh` writes the rounded twin of each file, `mend.sh --check` exits 0 only when
  every twin is up to date and nothing is left to round. Use `--check` as a gate step. It needs only the
  Unity install, no download.

Result, mended code (run): **all 9 sums equal .NET's on every runtime tried, 96 of 96 rows**
(8 seeds x 2 lands x: .NET, Mono, Mono inlining off, Mono all optimisations, Unity editor Release twice),
plus Unity editor Debug on seeds 1 and 2. And the mended land **is** the .NET land of the plain code: the
mend changes nothing on .NET. Full table: `unity/checksums.txt`.

### 2.4 Checksums per runtime, seeds 1 to 8 (run)

Sum of the 1 m ground round the start (`mapNear`). "plain Unity" is the editor in Release mode. The mended
code gives the .NET column on every runtime. All 9 sums per row: `unity/checksums.txt`.

**today's land (land12k OFF)**

| seed | .NET plain = every runtime mended | plain Unity editor | plain Mono outside Unity | mended Unity = .NET |
|---|---|---|---|---|
| 1 | 14386245948248980486 | 15528931142497833658 | 10671685904348130456 | yes |
| 2 | 17179258707367843710 | 4163217237820785166 | 3914240033530665269 | yes |
| 3 | 15399215449392383834 | 18171002328498910926 | 3850982486652648592 | yes |
| 4 | 9874003633091456520 | 6256438791100321341 | 6757353985639639871 | yes |
| 5 | 6358721969244001843 | 12713221241487238921 | 6896117400101715620 | yes |
| 6 | 15243362451686639219 | 5107530171427370823 | 7132615425438049309 | yes |
| 7 | 2105958149061365486 | 18070270813057829762 | 4916076508901719937 | yes |
| 8 | 8062113346918641940 | 6330303818542445379 | 6993831636478256162 | yes |

**12 km land (land12k ON)**

| seed | .NET plain = every runtime mended | plain Unity editor | plain Mono outside Unity | mended Unity = .NET |
|---|---|---|---|---|
| 1 | 10955425120035458234 | 15778641670067078457 | 6869241218383663460 | yes |
| 2 | 8799758079641556105 | 14879290215763762156 | 16101806849868081328 | yes |
| 3 | 6709588273244964375 | 8856618754555449914 | 1931821183112902497 | yes |
| 4 | 6607878680763926052 | 5463754497064955674 | 354123455622672255 | yes |
| 5 | 12861659369194607406 | 16747165491496776966 | 3524512524532845663 | yes |
| 6 | 12484199900907504988 | 9972764783636053051 | 9855487935377511689 | yes |
| 7 | 2826393843005279479 | 12387517859590083537 | 9544766725580068437 | yes |
| 8 | 16537033825205353710 | 1427689215121105505 | 5729576678178805662 | yes |

### 2.5 How it is delivered: a switch that is OFF (run)

- Each of the 7 files now starts with `#if !LAND_STRICT` and ends with `#endif`. Nothing else in them is
  changed.
- Beside each lies `<name>.Strict.cs`, made by the tool, starting with `#if LAND_STRICT`.
- `Terrain/SM.cs` is new and always compiled; nothing calls it while the switch is off.
- The switch is the scripting define `LAND_STRICT`. It is not set anywhere. To set it for a test without
  touching project settings: a file `csc.rsp` with the line `-define:LAND_STRICT` beside
  `GE.Survival.Terrain.asmdef` and one beside `GE.Survival.World.asmdef`.

Run in the Unity editor (Release), this branch as committed, 8 seeds, both lands, all 9 sums:

- **Define off: PASS, 16 of 16 rows equal the plain code's rows** from before the patch. So with the
  switch off, and with land12k OFF, the land is exactly today's on seeds 1 to 8 (and the 12 km land is
  exactly Coder 4's). `unity/hash_twin_define_off.txt` against `unity/hash_plain.txt`.
- **Define on: PASS, 16 of 16 rows equal .NET's** (the mended rows). `unity/hash_twin_define_on.txt`.

### 2.6 Cost, and what else would be cheap (run and forecast)

- Run: time per land. Net + map build: no clear change (12 km 18.6 s plain, 17.7 s mended, mean of 8
  seeds, untimed passes). One height sample in the Unity editor: 5.6 -> 7.2 microseconds on the 12 km
  land, 4.4 -> 5.5 on today's. In a whole start: weak point 1.
- Forecast, not run: the cost falls where the samples go. Cut 1 (water sheets) alone takes back about
  3 of the 5 seconds.
- Forecast, not run: moving the height sample itself into Burst with `FloatMode.Strict` gives the same
  rounding for nothing and is faster than Mono. That is a rewrite of `HeightM`, not a patch.
- Only read: fixed-point or tables are not needed for .NET against Mono on one PC. They would be needed
  only if another CPU or OS gives another sin/cos/exp/pow (weak point 2). The land code calls those
  through `Mathf` and `System.Math`; a table for each would be the mend, and it would change every land.
- If the rounded land is wanted only for the 12 km land: not possible as a small patch. Old and new land
  run through the same methods (`TerrainGen.Valley` is one `ValleyMap`).

## 3. Part B: the first start

### 3.1 Where the time goes (run)

Coder 4's probe (`Land12kStart`), seed 1, from the press to the picture ("BLACK"). Two plain runs each.

| | today's land | 12 km land |
|---|---|---|
| BLACK, run 1 / run 2 | 23.4 s / 21.3 s | 42.8 s / 42.3 s |
| land rebuild done at | 7.8 s / 7.7 s | 25.8 s / 25.5 s |
| after the land (crash wreck, plugs, lift) | 15.6 s / 13.6 s | 17.0 s / 16.8 s |

Home PC, only read from Coder 4's logs: today 21.3 s, 12 km 43.6 s. The office PC gives the same picture.

Inside the land rebuild, my own marks (temporary `TM.Mark` lines, not in this branch), milliseconds,
mean of the two plain runs (`unity/phases_unity.txt` has every run):

| stage | today | 12 km | more |
|---|---|---|---|
| **water sheets** (`WaterSurfaces.Build`) | 1,548 | **8,700** | **+7,150** |
| net: 40 cutting steps (Burst jobs) | 1,030 | 5,104 | +4,070 |
| map: height grid 4 m (all cores) | 700 | 2,482 | +1,780 |
| net: glacier | 589 | 2,169 | +1,580 |
| net: find start | 28 | 930 | +900 |
| map: before the carve grids | 310 | 1,114 | +800 |
| net: setup (edge, trunk, jitter, uplift noise) | 63 | 831 | +770 |
| net: route, graph, soften, fill, lakes | 102 | 758 | +660 |
| net: massif form | 1 | 483 | +480 |
| map: cross cuts | 43 | 488 | +450 |
| map: lines, carve grids, spawn, shelter | 280 | 610 | +330 |
| far land | 735 | 869 | +130 |
| ground window (0.5 m points) | 693 | 532 | -160 |
| window shift, kept copy | 1,110 | 0 | -1,110 |
| near ground chunks | 246 | 225 | 0 |
| **all marks** | **7,515** | **25,397** | **+17,880** |

The gap to close is 20.2 s (42.6 against 22.4). 17.9 s of it is in the table. The other 1.4 to 3.2 s is
after the land.

**The biggest single piece was not in anyone's list: the water sheets, 8.7 s.** `WaterSurfaces.Build`
asks the water level at every metre of every water body's box, on one thread: 1.18 million points on the
12 km land (18 bodies), 94 thousand on today's (2 bodies). Counted outside Unity, seed 1 (run,
`rig/progw.cs`). Only 0.49 million of the points are wet.

### 3.2 Cuts, by gain per risk

Forecasts from the table above. None is built. "Numbers" = does the land's height or water change.

| # | cut | forecast | risk | numbers |
|---|---|---|---|---|
| 1 | Water sheets: sample the rows on all cores, and build first only the bodies near the start (the rest in the frames after the picture) | -6 s with cores only, about -8 s with both | low to medium: `WaterLevel` must first be read for shared scratch buffers; the height sample beside it already runs on all cores | no |
| 2 | Water sheets at 2 m where far from the start | part of cut 1's gain by another road | low, but the far shore line is coarser to the eye | no (picture only) |
| 3 | Build the net before the press: at the menu, as soon as the seed is known, on a worker thread | -10 s of black on a first start, if the menu is open that long | medium: the start must wait for it if the press comes early; the Burst jobs must be allowed off the main thread | no |
| 4 | Keep the finished net on disk per seed and code version (about 27 MB) | -10 s, but only from the second start of a seed | medium: a stale file after a code change makes another land; the key must hold the code version. With Part A's sums the file can be checked | no |
| 5 | Net parts still plain C#: glacier, find start, setup, massif, route and fill (5.2 s together) into Burst jobs or onto cores | -2.5 to -3.5 s | medium: these are the hand-rounded parts; each needs the net sums again | **yes, must be checked: run Part A's sums** |
| 6 | "Before the carve grids" and the cross cuts (1.6 s): on cores | -1 s | medium | **check with Part A's sums** |
| 7 | 4 m height grid: only the 2 km round the start first, the rest in the frames after | -1.5 s | medium to high: sub-biomes, shelter and percentages read the whole grid; who reads it early must be found first | no, if each cell is still the same sample |
| 8 | Far land coarse first, refined later | -0.5 s at most (far land is 0.9 s in all) | low | no (picture only) |
| 9 | Smaller first ring | **nothing to win**: ring 0.2 s, ground window 0.5 s | | |
| 10 | Coarser net first, fine net later | up to -8 s | high | **yes: the rivers move, the land is another land. Not advised** |
| 11 | Coder 2's kept land (in the crash branch, switched off) | read only: it keeps the land in memory, so it helps a restart, not a first start | | no |

Can the target be met (first start no longer than today's 22.4 s)?

- Cuts 1, 5, 6 together: about 42.6 -> 30 s. Not enough.
- With cut 3 (net at the menu) or cut 4 (kept net): about 20 to 22 s. **The target is reachable only if
  the net leaves the black.** Honest margin: within a second or two of today's, either side.
- With `LAND_STRICT` on, add about 2 s after cut 1 (5 s without it).

Not part of the land, but the largest pot of all: 14 to 17 s after the land on both lands (crash wreck
`LayCrash` 1.4 s, `LayPlugs` 3.4 to 4.3 s, lift work 2.2 to 2.6 s, the rest not marked). The 12 km start
is 1.4 to 3.2 s slower there too. Only read: the 12 km log has "SLEEPER-1 seed 1: no place found for
sleeper 2"; a search that fails late may be that time. Follow-up for whoever owns the crash wreck.

## 4. Run, and only read

**Run on this PC**

- Sums outside Unity, 8 seeds, both lands, plain and mended: .NET 8, Mono, Mono `-O=-inline`, Mono
  `-O=all` (`rig/off9.log`, `rig/on9.log`). The rig compiles the game's own files with Unity's
  `UnityEngine.CoreModule.dll`.
- Sums in the Unity editor, 8 seeds, both lands: plain (twice), mended (twice), Debug mode plain and
  mended on seeds 1 and 2 (`unity/hash_*.txt`).
- The twin form in Unity with the define off and on: 2.5.
- Point by point sizes, Unity plain against .NET, 8 seeds (`unity/sizes.txt`).
- Six timed starts under the Unity lock: today and 12 km, plain twice, mended once
  (`unity/start_*`, `unity/phases_unity.txt`).
- Phase split outside Unity (`rig/phases_rig.txt`), water sheet point count (`rig/progw.cs`).
- `tools/land-strict/mend.sh --check`: PASS; with one sign changed in a plain file: FAIL, as it should.

**Only read**

- Coder 4's home PC start logs and LAND-12K-1 pages, the cost study e3b94b668.
- `NetJobs.cs` (the Burst jobs), `WaterSurfaces.cs`, `TerrainOne.Rebuild`, Coder 2's kept land.
- Everything in part 3.2.

**Not tested**

- A built player, Mono or IL2CPP. Another PC, CPU or OS.
- A game played on the mended land: no play mode run, no gate run, no bot.
- What `LAND_STRICT` does to `WorldGen` and `WorldMeshes` through `Noise.cs`.
- Burst jobs against plain C# beyond Coder 4's own gate.

## 5. Files

- `GrandEngine/Assets/_Survival/Terrain/`: 6 plain files wrapped in `#if !LAND_STRICT`, their 6
  `.Strict.cs` twins, `SM.cs`. `World/Noise.cs` wrapped, `Noise.Strict.cs`.
- `tools/land-strict/`: `rw.cs` (the tool), `mend.sh`, `stub.cs` (small stand-ins for the Unity types outside CoreModule, so the tool can
  compile the land code alone).
- `reports/office/land-12k-hard-1/unity/`: `FableLandCheck.cs` (the editor check that prints the 9 sums;
  copy it to `Terrain/Editor/` to run it, it is not in the project), sums, sizes, start logs, scripts.
- `reports/office/land-12k-hard-1/rig/`: the outside-Unity rig and its logs.
