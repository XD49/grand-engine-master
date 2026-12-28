# ART-HAULER-TEX-1: all eight crash pieces in their own aircraft skin

The Nose, Mid and Tail each have their own skin. The engine, hull slice, propeller, fin and wing end share one.

![Nose](sheet_nose.jpg)
![Mid](sheet_mid.jpg)
![Tail](sheet_tail.jpg)
![Five small pieces](sheet_small.jpg)

## Weak points
- Nothing was tested in the game. These are Blender pictures.
- The game's steel shader cannot show the skins yet. See "Shader".
- The damage is painted, not modelled. From the side, close up, the relief is flat.
- The propeller's tips and hub still have small marks of the first kind. They are thin and do not show in the pictures.
- By the fire the insides still look brown. The paint is blue-grey; the orange light does the rest.
- The insides are busy. Ribs, blankets, pipes and boxes fill every wall.
- In white day light the hulls look a little blue.
- The top of the wing end lies under thick snow in these pictures, so its rivets and burnt end barely show there.
- The hull slice is small and torn on every side, so burnt metal covers much of it.
- All blades of the propeller share one picture, so they carry the same marks. Both sides of the fin share one picture too.
- Beams, torn strips and trims share small strips of the picture, so their detail repeats.
- Rivets are about one pixel wide. They vanish beyond a few metres.

## Painted marks, second version, 28 Dec
The director's change: all marks are yellow now, on dark steel, and a bit stronger. No red marks are left.

Weak points of the marks:
- They grew more than the order asked. The order was about a third stronger from 20 m. In the 20 m pictures the paint came out at 1.6 times on the Mid and 2.1 times on the Nose and the Tail (visible painted area times how yellow it is, against a hull without marks). Most of that is wider bands; each spot is only 13 to 32 percent stronger. The first try was 3 to 4 times and was toned down.
- By the fire the inside marks read yellow near the light. Far from it they still go brown.
- Small hatch rims still do not read from 20 m.
- The two kinds of mark now differ only by shape, because both are yellow.
- The wing end is still the weakest. Snow covers the top, and scrapes cover part of the new bar underneath.
- A small red pipe, a fire bottle and a few small red-brown rings on the fin stay as tiny red details.

What there is:
- Warning marks: slanted yellow and black bars on hull bands, side-door frames, roof hatches, hatch rims, step plates, floor edges, crate lids, the engine's front and the moving edges of wing and fin.
- Unit marks: plain yellow. The nose ring, the band round the Tail, the hull slice and the fin, and the stencil arrows.
- The steel directly beside each mark is darker.
- Less frost and soot lies over the marks. Scrapes, burns and torn edges still cut them away.
- Inside, the yellow is paler and has a dark edge.
- The arrows on the far side of the Mid moved to a clear spot, because a hatch cut them into something like a letter.
- There are no words and no numbers.

Only the four `_colour` maps changed. The `_normal` and `_mask` maps are the same pixel for pixel. The layout and the FBX files are unchanged. Nothing was tested in the game.

## Scrapes redone, 28 Dec
- The Lead saw pale upright bars on the Mid, the hull slice, the fin and a little on the Nose chin. They read as a stretched picture.
- They are now dragged metal, running along the hull: scuffed paint, chipped bare patches, single broken gouges, dents with dirt and packed snow.
- The plate under the Mid had the same bars and was redone too.
- Then the same was done on the wing end's underside and its hanging flap, the engine's lower side and the Tail's belly. On the wing end the marks run along its length, the way it slid.
- The first small-pieces sheet called a picture of the wing end "underside", but it showed the top. The new one is taken from below.
- Only those outside pictures changed. Every inside picture is the same, pixel for pixel. The layout and the FBX files did not change.

## What belongs to each piece
- Mid: wing roots, the cargo hold with its lashing gear, the side doors.
- Tail: the rear dome, the fin root, the torn front door frame.
- Engine: long opening covers, half-open cooling gills, two breathing pipes a side with smoke behind them, a burnt back end.
- Hull slice: the same frames, windows, blankets and floor as the hulls.
- Propeller: bare worn front edges, a rubber boot at the root, a dull yellow tip.
- Fin: rudder on hinges, a yellow band, scrapes and scorch at the broken foot.
- Wing end: covers and hinges on top, long scrapes at the tip underneath.
- No words, letters or numbers anywhere.

## Texture memory
Worked out from the picture sizes, not measured in the game. Three maps each, BC7, with mips.

| Set | Size | Memory |
|---|---|---|
| Nose | 2048 x 2048 | 16 MB |
| Mid | 2048 x 2048 | 16 MB |
| Tail | 2048 x 2048 | 16 MB |
| Five small pieces, shared | 2048 x 1024 | 8 MB |
| **Total** | | **56 MB** |

With a BC1 colour map the total is about 47 MB.

## Models
| Piece | Triangles | Material |
|---|---|---|
| Nose | 1369 | Hull_Skin_Nose |
| Mid | 1854 | Hull_Skin_Mid |
| Tail | 1075 | Hull_Skin_Tail |
| Engine | 386 | Hull_Skin_Small |
| Hull slice | 378 | Hull_Skin_Small |
| Propeller | 160 | Hull_Skin_Small |
| Fin | 138 | Hull_Skin_Small |
| Wing end | 108 | Hull_Skin_Small |

- Each new FBX was read back and compared with v01. Shape, solid and points are the same in all eight.
- Each has one material and one UV layer, called `skin` (UV0).
- The old corner colours (`Dirt`) and the old tile and macro layouts are not in the new files. Nothing here needs them.

## Shader: what the coder needs
Read from the shader's code, not tried in Unity.

1. `GE/Survival/WallPlate` lays its picture by world position. It needs a switch that reads UV0 instead, for all three maps.
2. The normal map must then use the model's own tangents, not the world directions. Green is up (+Y).
3. The large-scale macro picture must be off for these materials.
4. The corner colour (`Dirt`) must be ignored, because the mesh no longer has it.
5. Mask channels stay in the same order: R metal, G ledge, B may hold snow, A smoothness.
6. Lighting, weather snow and day air can stay as they are.
7. Check that weather snow stays off the inside floor. Mask B is zero there, but the shader adds snow by its own sum.
8. Import: colour as sRGB, mask as linear, normal as a normal map. Import tangents, or let Unity make them.

Until the switch exists, plain URP Lit can show the skins. It has no weather snow or day air, and needs metal and smoothness repacked.

## Files
- `ArtSource/Vehicles/HaulerPieces/v02_skin/fbx/`: the eight models.
- `ArtSource/Vehicles/HaulerPieces/v02_skin/tex/`: `Nose`, `Mid`, `Tail` and `Small`, each with `_colour`, `_normal` and `_mask`.
- `skin.py` makes the layout, `paint.py` the maps, `export.py` the FBX, `render.py` the pictures.
- The old before/after sheet of the Nose is `sheet.jpg`.
