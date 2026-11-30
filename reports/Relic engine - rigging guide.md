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

Each of the four engines is a V8 with one crank, eight pistons, eight rods, one flywheel and eight stacks with fire. Name each engine by side, `Engine_S`, `Engine_N`, `Engine_E` and `Engine_W`, and put the parts inside it:

```
Engine_S                (empty; origin anywhere, usually the arm's centre on the ground)
├─ Block_S              static: casing, heads, bellhousing, pipes (anything that doesn't move)
├─ Crank_S              spins about its own local Y axis
│  ├─ Pin_S_1 … Pin_S_4 empties at each crank pin centre, children of the crank
│  └─ Flywheel_S        child of the crank (spins with it), or a separate object on the same axis
├─ Piston_S_1L … 4L     origin on the wrist pin; slides along its cylinder's axis
├─ Piston_S_1R … 4R
├─ Rod_S_1L … 4R        origin on the crank pin; local +Z points along the rod to the wrist pin
├─ Flame_S_1L … 4R      empty at each stack's lip, +Z (Blender) pointing out of the stack
│  └─ FlameMesh_…       the fire itself, child of the empty
└─ Cut_S                the section-cut version of the near bank (see section 4)
```

Numbering: cylinder 1 is nearest the centre pit. **L** is the bank leaning left when you stand at the lever looking toward the pit, and **R** leans right. Cylinders 1L and 1R share Pin 1, as on a real V8.

### Pivots: the part that matters

1. **Crank:** set the origin on the crank axis and apply rotation and scale (Ctrl+A → Rotation & Scale), so the object's local Y is the crank axis. Code only ever sets the angle about local Y.
   - Model the crank so its local Y points from the bellhousing toward the pit. This can be any direction in the world; just apply the rotation afterwards.
2. **Pins:** place one empty at the centre of each crank pin (the offset journal the rod hangs on), then parent it to the crank. Keep the offset from the crank axis to the pin's centre the same for all four; this is the throw. The example file uses 0.5 m. The four pins sit at 0°, 90°, 270° and 180° around the axis, as on a real cross-plane V8.
3. **Pistons:** set each piston's origin on the wrist pin (where the rod's small end attaches), with the piston at its rest pose anywhere in its bore. Code reads the line from the crank axis to this origin as the cylinder's axis, so **the origin must sit on the bore's centre line**. Rotation can be anything; code only moves the piston along that line.
4. **Rods:** set the origin at the centre of the big end (on the crank pin), with the rod modelled along local +Z and its length to the wrist pin as a custom property `rod_length` on the crank (1.6 m in the example). Code places the rod on its pin and aims +Z at the wrist pin.
5. **Flywheel:** set its origin on the crank axis. Parenting it to the crank is simplest.
6. **Flames:** use an empty at the stack lip with Blender +Z pointing out of the stack. The fire mesh is a child of it, modelled at full size (the biggest fire you'd ever want). Code scales the empty from 0 up to 1, so the fire grows out of the lip.

Check: the rod length must be bigger than the throw plus the piston's sideways offset, or the piston can't reach. The usual ratio is rod = 3 to 3.5 × throw.

### Try it in Blender

The file's `RIG_EXAMPLE` collection is a small working rig, built off to the east so it never overlaps your model. Open the Text Editor, pick `rig_preview.py`, press **Run Script**, then play the timeline (Space). It uses the same maths the game will use. If you name your own parts the same way (`Crank`, `Pin_<n>`, `Piston_<n><side>`, `Rod_<n><side>`, `Flame_<n><side>`), the script drives your model too. That's the quickest way to test your pivots before export.

## 3. How the code will drive it

This is my side; it's here so you know what each name feeds.

- **Crank angle:** each frame, `angle += speed × dt`, where speed comes from the engine's rev. It runs slow at idle, fast at the top, and drops to zero when the side stalls. The flywheel turns with it.
- **Pistons:** for each piston, take its pin's position, project it onto the bore line, and slide the piston to the point that is exactly `rod_length` from the pin. This is the standard slider-crank, solved exactly, so it never stretches.
- **Rods:** placed on their pin, aimed at their piston.
- **Fire:** each cylinder fires as its piston passes the top. The cross-plane order is 1-8-4-3-6-5-7-2. The flame empty is scaled up quickly, then shrinks.
  - Fire size and colour come from rev, so idle gives small puffs.
  - The fire tier (from the shift streak, 0 to 4) adds height and changes colour. At the top tier every stack burns at once.
- **Ship moment:** at the hold before the beam fires, the crank spins up hard and all 32 stacks fire together.

Shaking, glow and sound are added by code, so you don't need to model them.

## 4. The section cut (F view)

Code can't cut meshes at runtime cheaply, so the cut view is a swap. When F glides the camera in, the near bank's whole casing hides and a pre-cut version appears in its place.

- **`Block_S`** is the normal engine.
- **`Cut_S`** is a copy of the casing for the near bank (the one the camera sees), already sliced through the cylinder centres. Cap the cut faces with a separate material named `cut_hatch`, which I'll give a hatched texture.
- The pistons, rods and crank are the same moving objects in both views. Don't duplicate them.
- In my V8 test, the cut is a plane through one bank's cylinder axes, with everything on the near side removed. The camera looks at it about 45° down. A Boolean Difference with a big box does it. Apply the modifier before export.

Name the near-bank parts so code knows which to hide: anything under `Block_S` named `*_Near` hides when the cut shows.

## 5. Export to Unity

- Export each engine as its own FBX, or all four in one; both work.
- Use **File → Export → FBX** with these settings:
  - Selected objects.
  - Apply Scalings: **FBX All**.
  - Forward: **-Z Forward**. Up: **Y Up**.
  - Apply Transform: **on**.
  - Leave "Add Leaf Bones" off; no armature is used.
- **Before export, apply scale on every part (Ctrl+A → Scale)**, but **not location**: the origins are the pivots, so they must stay where you set them.
- Empties export as empty GameObjects, which is what the pins and flames need.
- Leave the materials as they are: I'll rebuild them in Unity with the 128 px textures and point filtering.
- Put the files in `GrandEngine/Assets/_Game/Art/Relic/`. On import, if anything comes in 100× too big or rotated 90°, the export settings above weren't used.

## 6. Checklist before you hand it over

- [ ] The square is 31 × 31 m, centred on the origin, with ground at Z 0.
- [ ] Each mouth is centred on a tile column, at least 1.0 m wide and 1.2 m tall, with its floor at 0 to 0.12 m, and named `Mouth_<side>_<n>`.
- [ ] Each lever box is reachable: the player stands within 1.6 m of the edge, or on the platform.
- [ ] Each crank's origin is on its axis and its local Y is the axis, with rotation applied.
- [ ] Each piston's origin is on the bore centre line, at the wrist pin.
- [ ] Each rod's origin is at the big end, with local +Z along the rod.
- [ ] `rod_length` is set on each crank.
- [ ] Each flame empty is at its stack lip with +Z pointing out.
- [ ] `rig_preview.py` runs on your model and nothing stretches or flies off.
- [ ] There's a `Cut_<side>` mesh for each engine, with `cut_hatch` on the cut faces.
