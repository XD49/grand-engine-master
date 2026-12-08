# RAID-1: the four-legged raider on a Unity bench, moving by rules

Written by the Lead, Wed 9 Dec 2026. For **Coder 2 on PC1**. Asked for by the director tonight; he said Coder 2 may run now. Serves ROADMAP: the ring 1 exploration (the enemy of the slice).

## Background
- The ring 1 enemy today is a grey-box walker in `Ring1Enemy.cs`: speed 5 m/s, melee, strike reach 1.6 m, windup 0.3 s, 25 damage, about once a second. Sides and damage go through `Sides.cs`.
- The director modelled a four-legged raider. The Lead split it into rigid parts and proved in Blender that it moves by rules only: no hand animation, no skinning ("iron never bends").
- The director's decisions: spike legs (two parts a leg), a glowing eye and no gun (melee by a leg stab), gallop for the fast run, and on death it **explodes into pieces** (not ragdoll).
- If this is good by Thu 10 Dec it may replace the grey enemy in the director's Friday 11 Dec play. That swap is a later job, not this one.

## Where you work
- Branch `coder2/raid-1`, cut from `origin/explore/frontier-ring1` (tip f65ee9ca or later). Main is never touched by game code. Only the Lead merges.
- **New files only:** `Assets/_Game/Scripts/Raider4/`, a bench scene `Assets/_Game/Scenes/Bench_Raider4.unity`, the model under `Assets/_Game/Art/Raider4/`, tests in `Assets/_Game/Editor/Tests/Raider4Tests.cs`, and new knob lines `raider4_*` appended to knobs.csv.
- Do NOT edit `Ring1Enemy.cs`, `Sides.cs` or any other existing script (Coder 1 is in them). If you need a hook, write it in your finish note.

## Read first (branch main)
- `tools/art/raider4_gallop_test.py`: the proven rules in about 150 lines of Python. **Port this; do not invent a new method.** It holds:
  - the two-bone leg solve (upper leg yaw + hinge, lower leg hinge);
  - the walk: a foot steps when it is further than a threshold from its home point and no neighbour leg is in the air;
  - the gallop above 3 m/s: phase offsets BL 0, BR 0.08, FL 0.48, FR 0.56, duty 0.32, cycle 0.50 − 0.02·v seconds;
  - body bob, pitch and roll; head yaw toward a target at 120°/s;
  - the break-apart death.
- `tools/art/raider4_spike_legs.py`, `raider4_split_legs.py`: how the parts are laid out. Each leg part has local X pointing outward and local Y as its hinge axis. The lower leg carries a custom property `tip`: its local point that touches the ground.
- The model: `ArtSource/Creatures/Raider4/v02/Raider4_s0_v04_spike.fbx` (source `Raider4_s0_v04_spike.blend`, export script `tools/art/raider4_export_fbx.py`). The clip `Raider4_s0_v04_gallop.mp4` shows the target motion.
  - 20 rigid parts: Body > Head (> Lantern, Armor_Head); Body > `Leg_{FL,FR,BL,BR}_Upper` > `Leg_*_Lower`; armour plates `Armor_*_Upper/Lower` under their leg part.
  - In Blender the front is −Y and Z is up. After import, check which Unity axis became forward and where the hinge axes ended, and say so in the note.
  - If the axes or the `tip` property do not survive the import, tell the Lead exactly what to change in the export. The Lead re-exports; you do not edit the model. Until then you may take the tip from the lower leg's mesh bounds.

## Build (smallest working size, about 300-400 lines of C#)
1. **`Raider4Rig`:** finds the parts by name and runs the leg solver and gaits each frame from a body position, velocity and turn rate. Feet stay planted while in stance. Ground height comes from one method (y = 0 on the bench), so terrain can come later.
2. **`Raider4Bench`:** a flat ground with a 1 m checker; the raider driven by keys (W/S speed 0 to 6 m/s, A/D turn, T toggles a target cube the head tracks, K = stab, X = die, R = reset); a camera that follows; speed shown on screen.
3. **Leg stab:** on K the body rears back for the windup (knob, 0.3 s), then the front leg nearest the target is driven fast to the target point on the ground and back. Expose the tip position and the moment of the hit (an event or a method), so the real enemy can call `Sides.Hit` later. No damage code now.
4. **Death:** every part is unparented and becomes a loose piece with a Rigidbody and a simple collider, thrown outward with part of the body's velocity. **Half the throw of the Blender test**: pieces land within about 3-4 m. Pieces are removed after a knob time; a knob caps how many may exist at once (oldest go first).
5. **Knobs** for every number: thresholds, step time, lift height, gallop speed and offsets, bob, pitch, stab times, throw speeds, piece life, piece cap. No number typed in code.
6. **Tests (edit mode):**
   - the leg solve reaches a target inside its reach and clamps outside it;
   - at 1.5 m/s no two neighbour legs are in the air at once;
   - at 5 m/s the gallop is on and the largest leg stretch stays under 0.95 of the reach;
   - after death the piece count equals the part count and never exceeds the cap.

## Done looks like
- The project compiles; the suite stays green (last count on this branch: 310 passed, 0 failed, 1 skipped) plus your new tests; the bench scene plays.
- Three screenshots (walk, gallop, pieces on the ground) and, if you can record one, a short clip, in `reports/playtest/` named `2026-12-09_raid1_*`.
- Push `coder2/raid-1` and report the tip with `git rev-parse HEAD`.
- A finish note `reports/session-log/<real date> Coder 2 - RAID-1.md`: what is in, the axis findings, every knob with its value, what is cut, the hook you need in `Ring1Enemy.cs` to swap the grey enemy for this rig, and how full your context is.

## Rules
- No sound, no new art, no refactors. Over the line cap: stop, push what works, report what is cut.
- If something blocks you for more than a few tries (the FBX imports wrong, the scene will not play), stop and tell the Lead plainly what you found; do not work around it in the model.
- No deletes or force-pushes. Answer in English.
