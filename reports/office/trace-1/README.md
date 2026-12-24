# OFFICE-TRACE-1: where the Watcher's second lock lands in cw24 seed 7, and why

- Build: survival/sleeper-1 @ 923aeb373. This branch (office/trace-1) adds print-only edits to `CwProbeGaze.cs` and `CwProbeRocks.cs`. No game code was changed.
- Unity 6000.6.10f1 in batchmode, with graphics (NVIDIA GeForce RTX 3070). Runs: cw24 seeds 7, 13 and 2, then cw28 seed 3.
- Tags: **[read]** = from a log line or a code line, quoted with its file and line. **[guess]** = my reading.

## Weak points first

1. **The prints did not change the outcome.** The pass/fail lines match the GATES-2 graphics runs: 5 / 3 / 1 FAILED on seeds 7 / 13 / 2, the same checks failing in each. **[read]** `runlogs/summary.txt`.
   - One number differs: seed 7's measured distance is 1153.24 m here and was 1180.09 m in GATES-2. It is the wandering light's position at that moment, so it moves from run to run (see below).
2. **The sight trace copies the game's own check.** It uses the same test points (1.6 m and 0.9 m standing), the same rays (400.4 m toward the eye, then the 12 m back line), the same mask (`~0`, triggers ignored), and then the far-land check `CrashWatchRig.Sight`. **[read]** `GazeRig.cs:102-112`.
   - Difference: the game uses `RaycastNonAlloc` with 16 slots, and the trace uses `RaycastAll` sorted by distance, then reports the nearest hit that counts.
   - It stops at the first free point, as the game does, so a free 1.6 m point means the 0.9 m point is not printed.
3. **The Watcher's body position is read by reflection** from the private `watcherRoot` field, from the probe side only. The eye is `CrashWatchRig.EyeAt`.
4. **Compass:** +z is taken as north. The game has no compass of its own.
5. **Not traced:** why the light's strength reads 0.00 while it is Lost on seed 7. My code reading is under the seed 7 findings, item 4 **[guess]**. The light rig's `Blocked` value was not printed, because adding it would mean another print in a second file.

## Seed 7: there is no second lock. The 1153 m is the wandering light

1. **It locks once and never again.**
   - **[read]** probe line `told: found 2, locked 1, lost him 1, freed 2, blinded 0`.
   - **[read]** trace at the check: `state Wandering ... locks 1; wanted 0.0; found False`.
2. **The timeline.** **[read]** The game's own `WATCHGAZE` lines (GazeRig.cs:67):
   - `Locked -> Lost at 68.37 s`
   - `Lost -> Searching at 73.38 s`
   - `Searching -> Returning at 109.28 s (wanted 0 ...)`
   - `Returning -> Wandering at 111.30 s`

   The check measured at 119.40 s, 51.03 s after the loss and 105.6 s after the only lock.
3. **What the check measured** (the trace when "the second-lock check measures"):
   - **[read]** The light spot is at (97.68, 23.38, -1399.52), and the slow search lands at (97.51, 23.58, -1398.78), the same place. In the Wandering state the game sets `LandAt = Host.WanderAt` (GazeRig.cs:136), and for the crash world that is `cw.SwingLandAt` (GazeHosts.cs:32).
   - **[read]** It lands **1153.24 m from his feet, to the S (179°)**, on "no collider within 60 m": the far land, with no ground collider there.

   **The idea in the brief holds.** The Watcher dropped him, wanted ran down to 0, and it went back to its slow swing. The "second lock lands" line measures the wandering light. The "(state Wandering, something solid came between)" part is the old `LostBy` text left over from the first loss. The probe prints it whenever the state is not Locked (CwProbeGaze.cs, the check line).
4. **Why it never locked again: a cover rock hides him the whole time.**
   - **[read]** At the loss, and again 4 s later and at the check, both test points are `BLOCKED near ... 'CoverRock_B' [Crash site (LD grey box CrashSite_v02)/CW cover rocks/CoverRock_B] layer Default (MeshCollider)`.
     - At the loss: hit (73.86, -13.21, -246.24), 2992.5 m from the eye.
     - His feet were at (75.05, -15.31, -246.29), so the rock face was about 1.2 m from his head on the eye's side.
   - **[read]** The sprint ran **1.81 m/s against the light's 2.3**. GATES-2 has the same line: `a sprint (1.81 m a second against its 2.3) left the light after 31.8 s (something solid came between)`. He never outran the light. He ran 57 m and stopped right behind CoverRock_B, which broke the line of sight.
   - **[read]** The probe stops pressing keys when the light leaves him, so he stays there. The check then asks "he stood in the open", but he is not in the open: line free stays `False` in every trace after the loss.
   - **[read]** A new lock from the search needs `LineFree` (GazeRig.cs:157). Without it, wanted falls at `fallNot` until 0, and the Watcher frees him (GazeRig.cs:173-174).
   - **[guess]** The probe picks its open run direction from the wake spot, testing 60 m of free sight. On seed 7 he is slower than the light (snow or slope), so he is still running past the 60 m tested when it loses him, and CoverRock_B stands there. The cause is the probe's own course, not the gaze code.
5. **The 4 s red on seed 7** ("strength 0.00, share 0.00" while Lost):
   - **[read]** The trace at 4 s shows `state Lost ... narrow 1.00`, so the gaze still draws the pool.
   - **[read]** The light rig itself zeroes it: `strength = asked * clear` (WatchBeamRig.cs:162). `clear` falls to 0 while `Blocked` (WatchBeamRig.cs:69-71), that is, while his head and chest are shut from the eye and the pool is within its width of him.
   - **[guess]** He is behind CoverRock_B with the pool 0.33 m from his feet, so `Blocked` is true. This is the rule "the light goes out behind walls, rock, roofs" doing its job (WatchBeamRig.cs:274).
6. **The flash reds that follow** (blind 0.3 s, then a 40.3 s relock): **[guess]** These follow from the state being Wandering. `Blind()` is refused while Wandering (GazeRig.cs:84). They are not separate faults.

## Seed 13: the second lock is made 0.25 s after the loss, on the lost spot, without counting

- **[read]** `Locked -> Lost at 44.95 s`, lost by "something solid came between". Both test points are blocked by `'dead tree 43 m' [Terrain1b/Ruler trees/Ruler trees (Night1 spacing)/dead tree 43 m] layer Default (CapsuleCollider)`, hit (20.78, -14.57, -39.13), 2997.5 m from the eye. His feet were at (8.48, -22.06, -47.82), so the tree was about 18 m from him.
- **[read]** `Lost -> Locked at 45.20 s`. At that moment the spot is 5.40 m from his feet, to the S (180°), on `Chunk 8,8 ground`, and the 1.60 m point is free again. He had drifted 0.23 m as the sprint stopped.
- **[read]** That re-lock is the "he stepped back into it" path (GazeRig.cs:151). It does not add to `Locks` and does not add `lockAdds` to wanted, unlike `Lock(true)` (GazeRig.cs:206). The trace shows `locks 1` at "lock 2 is made".
- This explains all 3 reds: it never waits the 5 s or opens, it never searches (19.0 s = the probe's 4 s + 15 s timeout), `g.Locks == 2` is false, and wanted does not rise by 10.
- **[read]** At the check, the spot is 0.00 m from his feet and the state is Locked, so that check passes.
- **[guess]** The tree trunk clipped the line for a moment while he moved, and the line cleared as soon as he stopped. The probe expects a full Lost → Searching → relock.

## Seed 2: a normal second lock

- **[read]** He was lost by leaving the pool at 60.02 s, then `Lost -> Searching 65.03`, then `Searching -> Locked 68.03`.
- The lock was made with the wide light's spot 29.35 m SE of him on `Chunk 9,8 ground`. It narrowed onto him, and at the check it lands 0.00 m from his feet.
- Its one red is the flash relock timing: 19.5 s against 18 ±1 s. The third lock needed 4.43 s of search instead of `relockS` 3 s (`Lost -> Searching 85.05`, `-> Locked 89.48`). The wide spot was 73.34 m from him when it locked. **[guess]** The search had to come within reach first.

## cw28 seed 3, CoverRock_Low_B, seen from the Watcher (the extra item)

- **[read]** The gaze's sight check aims at **1.60 m and 0.90 m** over his feet when standing (GazeRig.cs:102). The light rig's own blocker aims at 1.7 m and 1.1 m (WatchBeamRig.cs:66).
- **[read]** At the hiding place the gate picked, his feet are at (52.92, 20.50, -349.44), with the eye 2811 m off. The trace prints `point 1.60 m (standing): free`. The game's own check sees his head point, which is why it locks behind the rock. The 0.9 m point is not tested, because the first free point ends the check.
- **Stills** (`stills/`):
  - `..._TRACE_eye_line_30m_zoom.png` and `..._eye_line_30m.png`: the camera sits on the eye's own line, 30 m from him, with his body painted magenta.
  - **What shows** **[read, from the image]**: the top of his head above the right stone's top edge, plus a strip of his body from the shoulder down to the feet past the stone's right end.
  - So the "small dark bump" on the right stone's top edge in the noon still is **his head**.
  - Magenta pixel counts: 6026 in the zoom, 1523 in the 5 m view.
  - `..._TRACE_from_the_eye.png`: from the real eye, 2810 m off, the fog of the world as it is. 0 magenta pixels show: at that range the fog hides him in the drawn picture, even though the sight check (a ray, with no fog) sees him.
- **[guess]** The gate chose its hiding place on the edge of the 8.3 m2 hidden patch, and the head point already clears the stone's end there. The grid tests feet at `GroundY` (20.46). He stands 4 cm higher (20.50), which may be enough to tip an edge cell.

## Files

- `runlogs/`: the trace runs, trimmed to `CWPROBE`, `WATCHGAZE` state changes and `Renderer` lines. User paths and licence lines were removed, and the files were scanned for e-mail, key and password text.
- `stills/`: the three TRACE stills and the GATES-style noon watcher-side still.
- The probe edits are in this commit: `CwProbeGaze.cs` (`Trace24`, `TrSight` and hooks) and `CwProbeRocks.cs` (the Low_B eye stills).
