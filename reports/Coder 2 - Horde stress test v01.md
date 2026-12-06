# Coder 2: Horde stress test (M1-P1, v01)
Lead brief 12-06. Roadmap v3 §6 budgets: 3 giants × 10,000 tris, 40 raiders × 2,500 tris, 400 swarm × 300 tris, with the factory running. Branch `coder2/stress-test`.

## The answer in three lines (advice)
1. **The art budget is safe; keep it.** The full crowd adds about 1.8 ms on this laptop. That is 1.3 M triangles on screen, and the GPU sits at about 2.8 ms a frame. Triangles are not the limit, so giants could go higher. Bones and animation cost about 0.6 ms for 43 skinned bodies: keep raiders at about 30 bones and cull animation off screen.
2. **The sim costs most, not the art.** The game's real 400 Swarm plus 40 raiders add about 8 ms a frame (scripts 1.4 → 4.2 ms). The next speed work is the Swarm tick and the raider AI: run them at the sim tick, not every frame, and move the Swarm into jobs/Burst. The stand-ins move the same number of bodies for almost nothing.
3. **The factory's draw calls are the biggest render cost.** 1,300 buildings make about 11,100 draw calls; the whole horde adds about 180. Belts, items and machines should be drawn instanced, like the swarm. The swarm must stay GPU instanced: as 400 GameObjects it adds about 950 draw calls.

## How to run it
- **Editor:** in Play mode (the game, not the Gym), call `GrandEngine.HordeStress.Run("<out.txt>")`. Then read `HordeStress.Done` / `HordeStress.Last`. It takes about 60 s.
- **Player:** `GrandEngine.exe -horde -hordeOut <file>` (it quits when done). **The player build would not finish on this laptop:** Unity's `BuildPlayerDataGenerator` step hung at 0% CPU, twice, for 25+ minutes each time. So these numbers are **editor Play mode**, and the editor's own overhead is included in the frame time. The GPU and script times are not affected by that. A player run on PC1 (where Coder 1's stress player builds) would give clean frame times.

**What it does:**
- It builds Coder 1's stress factory (the same map as `StressRun` / `tools/bot/stress.cs`: 1,000 fed belts, 200 powered machines, 1,300 buildings).
- It stands the horde on the factory under a fixed camera, 45° down from 54 m. All 43 big bodies are on screen in every phase.
- It turns vSync off and runs 9 phases. Each phase warms up for 90 frames, then is measured over 400 frames.
- It reads Unity's profiler recorders, takes the median of 3 runs, and puts the camera and vSync back afterwards.

**The stand-ins** (generated meshes, no new art):

| Unit | Tris | Bones | Drawn as | Moves |
|---|---|---|---|---|
| Giant (14 m) | 9,984 | 60 | skinned | legacy Animation sway on every bone, circling |
| Raider (2.4 m) | 2,496 | 30 | skinned | same |
| Swarm | 300 | none | `Graphics.RenderMeshInstanced` (like `Swarm.Draw`) | circling, scuttle bob |

Everything casts shadows (like `fight_swarm_shadows` 1).

## The numbers (laptop: RTX 3060 Laptop, Ryzen 5 5600H, DX12, 1920×888 Game view, quality "PC"; median of 3 runs)
| Phase | Frame ms mean (3 runs) | p95 | Scripts ms | Anim + skin ms | Main thread draw + shadow ms | GPU ms | Draw calls | Tris on screen |
|---|---|---|---|---|---|---|---|---|
| A: factory only | 14.7 (14.7 / 12.8 / 21.9) | 18.3 | 1.35 | 0 | 0.95 + 0.74 | 2.57 | 11,107 | 0.20 M |
| B: + 400 swarm, instanced | 15.7 | 19.9 | 1.54 | 0 | 1.23 + 1.37 | 2.68 | 11,162 | 0.94 M |
| C: + 40 raiders, skinned | 15.9 | 20.5 | 1.44 | 0.53 | 1.18 + 1.37 | 2.77 | 11,287 | 1.19 M |
| **D: FULL budget (+ 3 giants)** | **16.5** | 20.4 | 1.49 | 0.59 | 1.18 + 1.32 | **2.75** | 11,289 | **1.34 M** |
| E: full, horde casts no shadows | 16.2 | 21.0 | 1.41 | 0.57 | 1.19 + 0.93 | 2.66 | 11,257 | 0.73 M |
| F: full, no bones (static meshes) | 15.4 | 20.2 | 1.51 | 0 | 1.17 + 1.35 | 2.70 | 11,278 | 1.29 M |
| G: full, swarm as 400 GameObjects | 16.3 | 20.6 | 1.56 | 0.59 | 0.94 + 0.80 | 2.73 | 12,243 | 0.89 M |
| H: full, swarm not drawn | 16.8 | 20.9 | 1.30 | 0.65 | 0.94 + 0.92 | 2.66 | 11,301 | 0.60 M |
| **I: game sim, 400 real Swarm + 40 real raiders** | **22.6** | 30.1 | **4.21** | 0.07 | 0.98 + 0.82 | 3.14 | 12,882 | 0.50 M |

**Reading it:**
- **Run-to-run noise is about ±3 ms on the mean** (editor), so differences under about 1 ms between phases are noise. The firm results are:
  - the GPU stays under 3.2 ms in every phase;
  - the horde adds about 180 draw calls;
  - bones cost about 0.6 ms (D vs F);
  - the horde's shadows cost about 0.4 ms of main-thread shadow drawing and 0.6 M triangles (D vs E);
  - the real sim adds about 2.9 ms of scripts and about 8 ms of frame (I vs A).
- **Phase I** uses the game's real Swarm (its tick and its instanced draw) and real raiders (`Gleaner.Make`: Siphons, Knockers v1, Glowplugs, Ranged). The raiders are today's primitive bodies, about 1,700 draw calls more than A. So I mixes their draw calls with the sim; the scripts line (4.2 ms) is the sim.
- **About 12 ms of each frame is editor overhead, the same in every phase.** CPU main-thread time is about 12 ms against 1.4 ms of scripts. The factory map in Coder 1's player build ran at about 4 ms p95, so a player frame for phase D should be well under 8 ms. That is my estimate until a player run measures it.

## Not covered
- **No player-build numbers** (the build hang above). Worth one run on PC1: `-horde`.
- **No real art:** the stand-ins have one material each and generated meshes. Real models with several materials or sub-meshes multiply draw calls per unit (the Tripo Knocker's count of sub-meshes matters more than its triangles).
- **Legacy `Animation`, not `Animator`:** a Mecanim Animator with blending usually costs more per body. Retest when the first rigged raider lands.
- **The real-sim phase** doesn't split Swarm from raider AI. If the Lead wants the next speed task scoped, that's a 10-minute follow-up.

## Files
- **`GrandEngine/Assets/_Game/Scripts/HordeStress.cs` (new):**
  - the stand-in meshes and rigs;
  - the phases and the recorders;
  - the factory copied from `StressRun.Build` (kept in step; `StressRun.cs` is Coder 1's and was not touched).
- **The raw outputs:** `reports/playtest/horde_editor_run1.txt` … `run3.txt`.
- **No knobs** were added; the budgets are consts at the top of the file.
- **Editor tests:** 66 pass, 0 fail. **Tutorial bot:** PASS.
