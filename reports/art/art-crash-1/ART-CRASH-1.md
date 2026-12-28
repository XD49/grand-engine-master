# ART-CRASH-1: crash-field props, grey box (stage 0)

Sheet: `ART-CRASH-1_sheet.png`.
Models: `ArtSource/Props/CrashField/v01_grey/` (one `.blend`, seven `.fbx`, and the scripts that build, render and lay out the sheet).

## Gaps and cons first

**All props**
- They have not been seen in Unity or in the real snow scene.
- The night row is my own guess at moonlight, with no fog, snowfall or fire light.
- They sit on flat ground, so each needs to be sunk a few centimetres into the snow, or given drifted snow, when placed.
- Many parts are separate closed shells pushed into each other: arms into the coat, latches into the case, the strap into the bag. That is fine for judging shape, but it is not a clean mesh.
- There are no UVs, no colliders and no distance versions.

**Kit bag**
- From 15 m it can also read as a rolled sleeping bag.
- The strap and the tied neck are what say "bag", and the strap is thin at that distance.
- The strap lies outside the bag, so the whole prop is 0.56 m deep and 0.42 m high. The bag body alone is about 0.37 x 0.34.

**Ammo case**
- It is the weakest at 15 m: a small dark box about 55 pixels wide on a 1080p screen.
- Nothing in the shape says "ammo" rather than "tools". That needs paint or a marking.
- The open case is empty. No ammo is modelled inside.

**Locker**
- On its back it can read as a chest from some sides. The slots and the handle on the door are what correct that.
- The door is joined to the body in one object, as asked, so it cannot swing in the game.
- The crushed top corner is too mild and hardly shows.
- The standing one stands upright by itself, which looks odd for a thrown locker. It should lean on something or be sunk in.

**Crewman**
- The slumped one needs something behind him. The pale wall on the sheet is only a stand-in and is not in the model.
- That wall is pale on purpose. Against a dark hull at night he will be much harder to see.
- The coat cannot come off: it is part of the body. If the body must look different after the player takes the coat, a second body without it is needed.
- From behind, a strip of bare neck shows above the slumped one's collar.
- On his side, the coat skirt looks stiff and boxy from behind.
- Both have the same build, so seven bodies in the field will look like copies.

## Triangle counts (measured)

| Model | Triangles | Limit | Size X x Y x Z (m) |
|---|---|---|---|
| CF_KitBag | 272 | 300 | 0.83 x 0.56 x 0.42 |
| CF_AmmoCase_Closed | 228 | 300 | 0.50 x 0.36 x 0.28 |
| CF_AmmoCase_Open | 292 | 300 | 0.50 x 0.48 x 0.53 |
| CF_Locker_Standing | 240 | 400 | 0.90 x 0.81 x 1.80 |
| CF_Locker_Down | 240 | 400 | 0.82 x 1.81 x 0.76 |
| CF_Crewman_Slumped | 848 | 900 | 1.02 x 1.34 x 0.91 |
| CF_Crewman_Side | 856 | 900 | 1.76 x 0.77 x 0.52 |

- The sizes include handles, straps, open doors and the bent rail.
- The locker body alone is 0.50 x 0.43 x 1.80.

## What I made
- **Kit bag:** slumped and flat underneath, pinched by two belts, with a tied neck at one end and one strap flopped onto the snow.
- **Ammo case:** two latches and the carry handle on the front, one long hinge at the back. The open lid leans back past upright.
- **Locker:** door ajar about 30 degrees, a shelf inside, and a mounting rail across the back with one end wrenched up.
- **Crewman:** knit cap, thick turned-up collar, belt, and a long coat skirt spread on the snow. No face. The slumped one also has a front flap.

## For the Coder
- Each FBX holds one object, with the origin on the ground at the centre of what touches it, scale 1, metres.
- The front faces -Y in Blender. The export settings are the ones most of our other Blender scripts use.
- I re-imported all seven into Blender: names, sizes, triangle counts and ground height match.
- For the slumped crewman, put the wall 0.74 m behind the origin (+Y in Blender).
- In the `.blend` the props stand in a row for viewing. The FBX files are at zero.

## What I would change next
1. Join the shells into one clean mesh each, and remove the hidden faces.
2. Kit bag: a wider strap and a stronger fold at the neck, so it reads at 15 m.
3. Ammo case: a pale painted band or stencil on the lid and front, so it reads as ammo.
4. Locker: a separate door, a harder crush on the top corner, and torn bolt holes on the rail.
5. Crewman: close the neck gap, soften the skirt, and make a body without the coat if the game needs one.
6. Crewman: a second head or arm pose, so seven bodies do not look the same.
7. Then UVs, and textures in the washed-out grey range.

## Questions for the Lead and director
1. Should the body look different after the coat is taken?
2. Should the locker door and the case lid move in the game, or do we swap the closed model for the open one?
