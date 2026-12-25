# ART-SIDES-1: machines are poured, rebels are bolted

Built in Blender at the game's own resolution. Eevee with ray tracing. Not concept art, not in Unity.

## Weak points first

1. **The game cannot place most of these pieces yet.** Its build code places pieces one cell wide. All four poured pieces cover more than one cell. The bolted wall, doorway and post are one cell wide but two levels high.
2. **The game has no doorway piece at all.** Both doorways here are new.
3. **The poured floor is 0.3 m thick.** The game's floor is 0.08 m. The extra goes down below the level, and the runner lip stands 0.05 m above it.
4. **The works still looks a little like a bunker.** It is low, thick and has long slots. Nothing in the scene says "foundry" except the light and the metal runner in the floor.
5. **The dugout is not really dug in.** Snow is banked against three sides, but it stands on the ground like a hut.
6. **The rebel walls repeat.** In these scenes each piece slides its sheet and cloth pattern so neighbours differ. The game would need to do the same.
7. **The rebel cloth is stiff.** Its torn edge is a zigzag of a few triangles.
8. **The poured inside faces look rumpled close to the light.** The steel bump is too strong on the gate's inner side at night.
9. **The giant looks best from behind and at night.** From the front by day the cloth is mostly hidden and it reads as a machine more than a mourner.
10. **The giant's cloth looks thin and plain from behind.** It has few folds. The fire in the night picture is a rough stand-in.
11. **The giant is a grey shape only.** It has no texture, no cut into pieces and no collision.
12. **The man is the grey stand-in body.** The snow banks are scene dressing, not the game's snow.

## The picture that matters most

![Both sides by day](both_day.jpg)
![Both sides at night](both_night.jpg)

Left is poured: heavy, dark, one mass, warm light from inside.
Right is bolted: thin frame, patched sheet, cloth, one blue-green band, cold white light.

## Each side alone

![Machine works, day](works_day.jpg)
![Machine works, night](works_night.jpg)
![Rebel dugout, day](shelter_day.jpg)
![Rebel dugout, night](shelter_night.jpg)

The buildings use only the kit pieces below.

## The kit

![Poured pieces](kit_poured.jpg)
![Bolted pieces](kit_bolted.jpg)

Grid: read from `GridBuild.cs` on `survival/build-1`. One cell is 1 m, one level is 1 m, and a wall stands in the middle of its cell.
Sizes are width x height in metres. Floors are width x depth.

| Piece | Size | Triangles | Textures used |
|---|---|---|---|
| Poured wall | 2 x 3 | 42 | PourConcrete, CastSteel |
| Poured floor with runner | 2 x 2 | 58 | PourConcrete, CastSteel |
| Poured doorway (opening 2 x 3) | 4 x 4 | 60 | PourConcrete, CastSteel |
| Poured pier | 1 x 4 | 70 | CastSteel |
| Bolted wall | 1 x 2 | 192 | SalvageSheet, Canvas, FrameSteel, Tape |
| Bolted floor | 1 x 1 | 120 | SalvageSheet, FrameSteel, Tape |
| Bolted doorway | 1 x 2 | 112 | FrameSteel, Canvas, Band, Tape |
| Bolted post | 1 x 2 | 114 | FrameSteel, Band, Tape |

The lit parts are plain glowing colours with no texture.
The bolted pieces cost more because every frame bar and bolt plate is real shape.

| Texture | Pixels | Covers |
|---|---|---|
| PourConcrete | 128 x 256 | 2 x 4 m |
| CastSteel | 128 x 128 | 2 x 2 m |
| SalvageSheet | 128 x 128 | 2 x 2 m |
| Canvas | 128 x 128 | 2 x 2 m |
| FrameSteel, Band, Tape | 64 x 64 each | 1 x 1 m |

Everything is 64 pixels a metre. There are no small props here, so nothing uses 128.

## The rebel war machine, grey shape only

![From behind](giant_back_day.jpg)
![Night, with a fire under it](giant_night.jpg)
![Under it](giant_under_day.jpg)
![Front](giant_front_day.jpg)
![Side](giant_side_day.jpg)

It is about 11.5 m high, and 13.6 m with the aerials.
It died kneeling, one knee down and one hand on the ground.
The hood is empty, and torn cloth hangs down its back to the snow.
The way through is between the hand and the knee.
Triangles: 2,701 for the body, 16 for the aerials, 1,755 for the cloth.

## Checked and not checked

- Every picture here was opened after rendering.
- The kit was exported to FBX but not opened in Unity.
- Walking under the giant was judged by eye against the 1.79 m man, not tested in play.

## Files

- `ArtSource/Buildings/TwoSides/v01/`: `TwoSides_Kit_v01.blend`, `.fbx`, `tex/`, scripts
- `ArtSource/Props/WarMachine/v01/`: `WarMachine_v01.blend`, `.fbx`, script
