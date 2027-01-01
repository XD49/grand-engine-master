# PH_ShepherdCrane_s0_v04: note for the Coder

**Motion only.** The model is v03 exactly: same 32 objects, names, tree, pivots, materials, textures and 6368 triangles. Everything in `PH_ShepherdCrane_s0_v03_NOTE.md` still holds, **except the clip frame table below**. The armour paint is still v03's olive: the faith colour is not chosen yet.

Director, 2 Jan: the Shepherd moves too fast and feels weightless; about half speed, the hammer too; the foot was too fast just before it lands.

## The new clip table (24 frames a second, 571 frames)

| Clip | v03 frames | v03 length | v04 frames | v04 length | Speed |
|---|---|---|---|---|---|
| Stand | 0-1 | | 0-1 | | same |
| Walk (v01's quick walk, a record only, do not use) | 2-60 | 2.4 s | 2-60 | 2.4 s | same |
| WindUp | 61-97 | 1.5 s | **61-133** | **3.0 s** | x0.5 |
| SwingPlant | 98-153 | 2.3 s | **134-251** | **4.9 s** | x0.47 overall |
| HammerLoop (first frame = last frame) | 154-202 | 2.0 s | **252-350** | **4.1 s** | x0.49 overall |
| ArmDead | 203-227 | 1.0 s | **351-399** | **2.0 s** | x0.5 |
| Crippled | 228-229 | | **400-401** | | same |
| WalkHeavy (first frame = last frame) | 230-314 | 3.5 s | **402-570** | **7.0 s** | x0.5 |

WalkHeavy: one cycle is still 1.8 m, so the machine must move at **0.257 m/s** (it was 0.51) or the feet slide.

## Impact frames (for camera shake, sound, snow bursts)

| Event | Frame |
|---|---|
| Left foot lands | 426 |
| Right foot lands | 510 |
| The body starts to sink | 0.10 s after each footfall (about 2 frames), deepest 0.34 s after |
| Staff at the top of the twirl, hangs | about 180 to 192 |
| **Staff hits the ground (the heaviest event)** | **202** |
| Weight hits the first time | 252 (first frame of HammerLoop) |
| Weight starts up | 263 |
| Weight starts down | 326 |
| Weight hits again | 350 (= 252, loop) |

The same numbers are in `reports/art/enemy-concept-1/work/crane_rig4.json` under `events`.

## What changed inside the clips

- **WalkHeavy.** The foot is lifted, carried forward, then HANGS over the place it will land for about 0.8 s, then falls in 0.45 s (the time a real fall from 0.5 m takes). The body does nothing for 0.10 s, then sinks over a quarter second and comes back slowly. The staff is jerked forward over 0.9 s after each footfall (it was 0.34 s).
- **SwingPlant.** The twirl is at half speed. The staff hangs at the top. Its fall takes 0.44 s (it was 0.12 s, faster than a real fall, which is why it felt weightless). The ring-out just after the hit is only slowed x0.67 so the hit stays sharp.
- **HammerLoop.** Haul up 2.6 s (was 1.2 s), fall 1.0 s (was 0.5 s).
- The pose between WalkHeavy's end and WindUp's start still pops: cross-fade about 16 frames (it was 8).

## Checked

- Rig check: every part lands where the pose says, error 0.00000 m.
- FBX read back in Blender: 32 objects, 6368 triangles, the rest pose is v03's exactly.
- Parts that graze during the clips: the same three pairs as v03 (Censer / Module_ArmDrive, Censer_Fire / Module_ArmDrive, Forearm / Plate_6_ShoulderGuard), none new.
- Not opened in Unity.
