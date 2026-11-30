# Relic engine: sizes and rigging guide

This guide goes with `ArtSource/_RelicReference/GrandEngine_RelicReference.blend`. To rebuild that file, run `tools/blender/make_relic_reference.py`.

You model the relic. The game code moves it. No armature is needed: the code drives plain objects, so the names and pivots below are the whole contract.

## 1. Sizes (taken from the game code)

| Thing | Size | Where it comes from |
|---|---|---|
| 1 tile | 1 × 1 m. Tile centres sit on whole numbers, so the centre tile spans -0.5..+0.5. | `Grid.ToWorld` |
| Engine square | 31 × 31 tiles = 31 × 31 m, from -15.5 to +15.5 on both axes. The orange ring in the file is the outermost tile row inside it. | `EngineCore.R = 15`, `Half = 15.5` |
| Belt | 0.92 m wide × 1 m long × 0.12 m tall, sitting on the ground (top at 0.12 m) | `BeltTile.Make` |
| Items on a belt | About 0.3 m cubes, spaced 0.34 m apart | `Deposit.Gap` |
| Player | Capsule 1.8 m tall, radius 0.35 (0.7 m wide). The helmet top is at about 1.62 m. The player can climb a 0.35 m step. | `Engineer.cs` |
| Reach | The player can use the engine from up to 1.6 m outside its edge | `EngineCore.InReach` |

**Sides:** the file matches the game.

| Side | Blender | Unity | Opens |
|---|---|---|---|
| North (0) | +Y | +Z | 2nd |
| East (1) | +X | +X | 3rd |
| South (2) | -Y | -Z | 1st |
| West (3) | -X | -X | 4th |

### Pipe mouths and belts

A belt feeds a side when it stands on the first tile row outside the square: row ±16, or column ±16. Its last tile ends exactly on the square's edge line (±15.5).

To make a mouth that a belt runs into:

- **Centre each mouth on a tile column**, i.e. a whole-number X for the N and S sides, or a whole-number Y for E and W. Then a belt lines up with it with no offset.
- **Make the opening at least 1.0 m wide and 1.2 m tall, with its floor at 0 to 0.12 m.** The file has a wire box `MouthGuide_min_1.0w_x_1.2h` at (-6, -15.5) showing this. Anything narrower clips the belt edges; anything shorter clips the items.
- **Leave at least one empty tile column between two mouths** so two belts can sit side by side. Adjacent columns also work: belts are 0.92 m wide on 1 m tiles.
- **The mouth can sit inside the square** (on row ±15, the orange ring). The belt then pokes into it by up to 1 m. Code treats any belt on row ±16 as feeding that side, so you're free to choose how deep it looks.
- **Name each mouth `Mouth_<side>_<n>`** (for example `Mouth_S_1`), with its origin at the centre of the opening floor and +Y pointing out of the square. Code will read their positions, so you can move them later without code changes.

## 2. What the code moves

Each of the four engines is a straight 4: one row of four cylinders standing **vertical** above the crank. So each engine has one crank, four pistons, four rods, one flywheel and four stacks with fire. Name each engine by side, `Engine_S`, `Engine_N`, `Engine_E` and `Engine_W`, and put the parts inside it:

```
Engine_S                (empty; origin anywhere, usually the arm's centre on the ground)
├─ Block_S              static: casing, heads, bellhousing, pipes (anything that doesn't move)
├─ Crank_S              spins about its own local Y axis
│  ├─ Pin_S_1 … Pin_S_4 empties at each crank pin centre, children of the crank
│  └─ Flywheel_S        child of the crank (spins with it), or a separate object on the same axis
├─ Piston_S_1 … 4       origin on the wrist pin; slides straight up and down its cylinder
├─ Rod_S_1 … 4          origin on the crank pin; local +Z points along the rod to the wrist pin
├─ Flame_S_1 … 4        empty at each stack's lip, +Z (Blender) pointing out of the stack
│  └─ FlameMesh_…       the fire itself, child of the empty
└─ Cut_S                the section-cut casing, near half removed (see section 4)
```

Numbering: cylinder 1 is nearest the centre pit, cylinder 4 nearest the bellhousing.

### Pivots: the part that matters

1. **Crank:** set the origin on the crank axis and apply rotation and scale (Ctrl+A → Rotation & Scale), so the object's local Y is the crank axis. Code only ever sets the angle about local Y.
   - Model the crank so its local Y points from the bellhousing toward the pit. This can be any direction in the world; just apply the rotation afterwards.
2. **Pins:** place one empty at the centre of each crank pin (the offset journal the rod hangs on), then parent it to the crank. Keep the offset from the crank axis to the pin's centre the same for all four; this is the throw. The example file uses 0.5 m. The pins of cylinders 1 and 4 point the same way, and the pins of 2 and 3 point the opposite way (0°, 180°, 180°, 0°), as on a real straight 4. So pistons 1 and 4 rise together while 2 and 3 fall.
3. **Pistons:** set each piston's origin on the wrist pin (where the rod's small end attaches), with the piston anywhere in its bore. The bore stands vertical, straight above the crank axis, so **the origin must sit directly above the crank axis**. Code reads the line from the crank axis up to this origin as the cylinder's axis, and only moves the piston along it.
4. **Rods:** set the origin at the centre of the big end (on the crank pin), with the rod modelled along local +Z and its length to the wrist pin as a custom property `rod_length` on the crank (1.6 m in the example). Code places the rod on its pin and aims +Z at the wrist pin.
5. **Flywheel:** set its origin on the crank axis. Parenting it to the crank is simplest.
6. **Flames:** use an empty at the stack lip with Blender +Z pointing out of the stack. The fire mesh is a child of it, modelled at full size (the biggest fire you'd ever want). Code scales the empty from 0 up to 1, so the fire grows out of the lip.

Check: the rod must be longer than the throw. The usual ratio is rod = 3 to 3.5 × throw.

### Try it in Blender

The file's `RIG_EXAMPLE` collection is a small working straight-4 rig. It has wire guides (`Bore_<n>_guide`) showing where each cylinder wall goes, and it's built off to the east so it never overlaps your model. Open the Text Editor, pick `rig_preview.py`, press **Run Script**, then play the timeline (Space). It uses the same maths the game will use. If you name your own parts the same way (`Crank`, `Pin_<n>`, `Piston_<n>`, `Rod_<n>`, `Flame_<n>`), the script drives your model too. That's the quickest way to test your pivots before export.

## 3. How the code will drive it

This is my side; it's here so you know what each name feeds.

- **Crank angle:** each frame, `angle += speed × dt`, where speed comes from the engine's rev. It runs slow at idle, fast at the top, and drops to zero when the side stalls. The flywheel turns with it.
- **Pistons:** for each piston, take its pin's position, project it onto the bore line, and slide the piston to the point that is exactly `rod_length` from the pin. This is the standard slider-crank, solved exactly, so it never stretches.
- **Rods:** placed on their pin, aimed at their piston.
- **Fire:** each cylinder fires as its piston passes the top, in the straight-4 order 1-3-4-2. The flame empty is scaled up quickly, then shrinks.
  - Fire size and colour come from rev, so idle gives small puffs.
  - The fire tier (from the shift streak, 0 to 4) adds height and changes colour. At the top tier every stack burns at once.
- **Ship moment:** at the hold before the beam fires, the crank spins up hard and all 16 stacks fire together.

Shaking, glow and sound are added by code, so you don't need to model them.

## 4. The section cut (F view)

Code can't cut meshes at runtime cheaply, so the cut view is a swap. When F glides the camera in, the near half of the casing hides and a pre-cut version appears in its place.

- **`Block_S`** is the normal engine.
- **`Cut_S`** is a copy of the casing, already sliced through the cylinder centres on a vertical plane along the row, with the half nearest the camera removed. Cap the cut faces with a separate material named `cut_hatch`, which I'll give a hatched texture.
- The pistons, rods and crank are the same moving objects in both views. Don't duplicate them.
- With vertical cylinders the camera can look at the cut almost straight from the side. A Boolean Difference with a big box does it. Apply the modifier before export.

Name the near-half parts so code knows which to hide: anything under `Block_S` named `*_Near` hides when the cut shows.

## 5. Export to Unity

Tested on 2026-12-01 with your south arm: it imports at the right size, and `RelicRig` drives it.

- **Export settings** (File → Export → FBX):
  - Selected objects only; Object Types: Empty and Mesh. Turn any curves (pipes) into meshes first, with Object → Convert → Mesh.
  - Apply Scalings: **FBX All**.
  - Forward: **-Z Forward**. Up: **Y Up**.
  - Apply Transform: **off**. This is the default, and it's what was tested.
  - Leave "Add Leaf Bones" and "Bake Animation" off.
- **Parent everything to one empty** named after the arm, like `RelicArm_S`, sitting at the world origin. Then the arm lands in Unity exactly where you modelled it on the 31 m square.
- **Unity turns a Blender model 180° around the vertical axis.** The code turns it back when it places the arm, so model each side where it really is (south at Blender -Y) and don't rotate anything to compensate.
- **Export with the crank at rest:** rotation 0, pistons sitting on their rods, flames at full size (scale 1).
  - The code measures the rod length, throw and bore lines from this pose, so `rod_length` is only used by the Blender preview.
  - If you ran `rig_preview.py`, set the crank's rotation back to 0 before exporting. Better still, reopen the file.
- **Apply scale on every part (Ctrl+A → Scale), but not location.** The origins are the pivots, so they must stay where you set them.
- Empties come in as empty GameObjects, which is what the pins and flames need.
- Materials are replaced in code for now (placeholder steel and glowing flames). The 128 px textures come later.
- Put the files in `GrandEngine/Assets/_Game/Resources/Relic/`, named `RelicArm_<side>.fbx`.
- **To watch it run:** open `Assets/_Game/RelicPreview.unity` and press Play.
  - Hold **Space** to rev.
  - **0–4** sets the fire tier.
  - **Q/E** orbits the camera, **W/S** zooms.

## 6. Checklist before you hand it over

- [ ] The square is 31 × 31 m, centred on the origin, with ground at Z 0.
- [ ] Each mouth is centred on a tile column, at least 1.0 m wide and 1.2 m tall, with its floor at 0 to 0.12 m, and named `Mouth_<side>_<n>`.
- [ ] Each lever box is reachable: the player stands within 1.6 m of the edge, or on the platform.
- [ ] Each crank's origin is on its axis and its local Y is the axis, with rotation applied.
- [ ] Each piston's origin is at the wrist pin, directly above the crank axis.
- [ ] Each rod's origin is at the big end, with local +Z along the rod.
- [ ] The crank is at rotation 0 when you export (the code measures the rod length from the model).
- [ ] Each flame empty is at its stack lip with +Z pointing out.
- [ ] `rig_preview.py` runs on your model and nothing stretches or flies off.
- [ ] There's a `Cut_<side>` mesh for each engine, with `cut_hatch` on the cut faces.
