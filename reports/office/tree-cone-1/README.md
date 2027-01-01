# TREE-CONE-1: a planted tree's stem mesh is freed with the tree

**NOT RUN IN UNITY YET.** Proven by reading and by the compile outside Unity only (93 of 93 assemblies). The proof run is on the list: the count of "tree cone" meshes over ten minutes of forest walk, before and after.

## What was found (memory walk, 1 January, 30 minutes of forest walk, editor in batch mode)

| minute | 5 | 10 | 15 | 20 | 25 | 30 | after 2 min standing |
|---|---|---|---|---|---|---|---|
| "tree cone" meshes | 0 | 3,632 | 5,497 | 7,190 | 8,928 | 10,668 | 10,669 |

About 350 more every minute of walk, 30 MB after half an hour, none ever freed.

## Cause

`FireScene/WoodAxe.cs`, `Plant`: every planted tree gets a stem mesh of its own (`Cone`). A mesh is not freed when the object that shows it is destroyed. Planted trees are destroyed in eight places of five files (the forest's real trees near him coming and going, a felled tree, the wreck's logs and snags, a rebuilt stand), and none of them freed the mesh.

## The mend (one file, 6 lines in, 1 out, no switch)

The stem carries a small owner (`StemMesh`) that frees its mesh when the stem goes: one place, whoever takes the tree away. The same form as the stubs' `OwnMesh` in `DeadForestView.cs` and `MeshOwner` in `MoveRig.cs`.

- Not shared by size: the sizes differ from tree to tree, and `DeadForestView.Tone` writes each tree's bark places into its stem mesh.
- A copy made of a stem (`Instantiate`) does not own the first one's mesh and cannot free it.
- Nobody takes a stem's mesh for another object (searched the game code).
- Nothing he sees changes.

## Not tested

- Nothing in Unity: no play, no gate.
- Trial merge with `survival/tree-health-1` (ecbb05c4c): clean, no clash.
