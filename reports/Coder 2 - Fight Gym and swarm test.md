# Coder 2 - Fight Gym and swarm test

Coder 2, Sat 5 Dec 2026. Branch `coder2/fight-gym` (rebased on main 188fc1b5, so it includes Coder 1's E1/E2). The brief is `reports/handover/Lead - brief Coder 2 Sat Fight Gym.md`.

## The answer
**300 Swarmlings hold 60 fps with lots of room: 167 fps (6.0 ms a frame) on PC1, in the editor, in third person, with shadows on. 500 gave 138 fps, and 1000 still gave 95 fps.** The plain-data raider sim works, and a GPU-instanced crowd costs almost nothing to draw. Growth is in the sim (neighbour checks), not in drawing. My recommendation is that the plain-data raider sim joins recode part 2.

## Numbers (PC1, Unity editor, Game view 1920x888, shadows on, god mode, nobody firing)
Each count: spawn in an arc 20 m ahead, 3 s settle (they reach the Driver and crowd round him), then 5 s of frames.

| Swarmlings | fps | avg ms | p95 ms | worst ms | swarm sim ms | GC B/frame (whole scene) |
|---|---|---|---|---|---|---|
| 0 | 204 | 4.9 | 6.0 | 14.3 | 0.00 | 12,917 |
| 100 | 195 | 5.1 | 6.2 | 16.6 | 0.23 | 13,147 |
| **300** | **167** | **6.0** | **7.2** | 15.5 | **1.00** | 13,556 |
| 500 | 138 | 7.2 | 8.5 | 10.9 | 2.04 | 14,275 |
| 1000 | 95 | 10.6 | 12.3 | 15.0 | 5.30 | 15,425 |
| 2000 (first run) | 46 | 21.8 | 25.4 | 37.0 | 15.9 | - |

The 60 fps budget is 16.7 ms. 300 uses 6.0 ms, and the swarm part of that is about 1.1 ms (the sim plus drawing over the empty scene).

**For comparison: today's raiders (GameObject Siphons, one MonoBehaviour, a collider and about 9 renderers each), same arena:** 100 = 139 fps (7.2 ms), 300 = 98 fps (10.2 ms), 500 = 83 fps (12.1 ms). That isn't the same test: Siphons think every ~0.3 s and spread out over the map, while Swarmlings all chase you every frame and crowd. Per raider, though, a Swarmling costs about a quarter of a Siphon.

## What limits it
1. **The swarm sim, on the main thread, about 2-5 µs per Swarmling once they crowd.** The cost grows faster than the count (1.0 ms at 300, 5.3 ms at 1000, 15.9 ms at 2000) because a tight crowd has more neighbours per cell. The fix, if we need more than ~1000: move the tick into a Burst job (the data is already flat arrays). I'd expect 5-10x, but I haven't measured it.
2. **Drawing is cheap.** 500 capsules come to one draw call per 1023, and shadows on add little. At 300 the frame is 6.0 ms against 4.9 ms empty, with 1.0 ms of that being the sim.
3. **GC: the swarm allocates about 0-2 KB a frame, against ~13 KB a frame for the rest of the scene.** That 13 KB is the editor plus OnGUI (the HUD and my Gym panel build GUIStyles every frame). There were 0-2 gen-0 collections per 5 s sample. The swarm code itself allocates nothing per frame: preallocated arrays, a struct RenderParams. The small rise with count is most likely knob lookups. It doesn't matter at this size.
4. **This was the editor on PC1.** A player build runs faster. If the director's play PC isn't PC1, re-run the benchmark there: F1 > Fight Gym, F4, then "Benchmark".

## How the swarm works (Swarm.cs)
- **No GameObject, collider or MonoBehaviour per Swarmling.** Flat arrays hold pos, vel, hp, bite timer, hit flash and a gait phase. One `SwarmRunner` ticks and draws them all.
- **Movement:** steer to the player (`Gleaner.Target`, the co-op hook), keep apart through a 1.5 m uniform grid (3x3 cells), stop at reach and bite (`fight_swarm_hit` 3 per 0.8 s).
- **The gun:** `Fight.Shoot` tests a ray against Swarmling spheres (O(n), 10 shots a s; trivial) and takes whichever is nearer, a Swarmling or a physics hit. Damage, falloff, the hit marker and the sound are the same as for other raiders.
- **Drawing:** `Graphics.RenderMeshInstanced` with a capsule, a body material and a flash material (for hits).
- **Knobs:** the fight_swarm_* defaults are in code, with no rows added: speed 5.5, hp 1, hit 3, hit_gap_s 0.8, radius_m 0.4, reach_m 1.1, shadows 1. I'll add knobs.csv rows when the director tunes them.

## The Fight Gym (F1 > "Fight Gym (raiders + swarm)")
- **The map:** a flat 240 m grey arena. The engine stands in the middle (the HUD and the Driver lean on it), and the Driver starts 45 m south of it, looking south, gun out. Posts mark 5 / 12 / 25 / 40 m. There are no raids (`Fight.Quiet`).
- **F4 opens the panel** (the mouse is free while it's open):
  - **Raider pen:** Siphon / Glowplug / Knocker x 1 / 5 / 20, at 12 or 25 m ahead.
  - **Swarm arena:** +50 / +100 / +300 / +500, Clear, and "Benchmark 100/300/500".
  - **Toggles:** god mode (on by default), endless ammo, slow 0.3x.
  - **Rate this fight:** 1-5 (too easy ... too hard) plus a note. Save writes `fight_rating` to telemetry with the fight's seconds, kills, shots, damage taken and hits taken.
- **The meter** (bottom right, always on) shows fps, avg/worst ms, swarm count and sim ms, and GC per frame.
- **Screenshot:** `reports/playtest/2026-12-05_swarm300.png` (300 charging).

## Not checked
- **No human has clicked through the panel yet.** I drove the spawning, the benchmark and the screenshot from scripts, so the pen buttons, the toggles and the rating save have only been checked as code.

## Not done yet (next steps)
- **F1 Firing range:** still and moving dummies with health shown, and switching guns and ammo. Gun switching waits on E3g.
- **F4 Raid replay** (a walled base plus turrets).
- **Caller and the ranged raider:** they don't exist yet.
- **The LD's grey-box layout (rule 17):** the arena is my placeholder.
- **A live tuning panel** for the fight_* knobs.
- **Swarmling look:** placeholder capsules that crowd into one mass. Spacing and shape are feel work for the director.
- **The Swarmling's attack and tells:** today it's a plain contact bite, with no tell, no loot and no breach.

## Files
- **New:** `Swarm.cs`, `FightGym.cs`.
- **Fight.cs (mine):** `Quiet`, the swarm in `Shoot`, and the look gate for the panel.
- **TestMapsMenu.cs:** the enum entry, the button and the Load branch. It isn't on the brief's don't-touch list, but it's Coder 1's F1 menu, so I'm flagging it.
- **Tests:** 49 passed, 1 skipped, on the rebased branch.
