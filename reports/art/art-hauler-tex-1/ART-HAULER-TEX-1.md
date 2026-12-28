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

## Painted marks, 28 Dec
The director's colour choice: worn yellow warning marks lead, and red unit marks are fewer.

Weak points of the marks:
- The Tail still has more red than yellow. Its burnt front end and way in lost most of their yellow bars to soot.
- The wing end shows almost no marks in the pictures. Snow covers the top, and scrapes and scorch cover the underside.
- Inside, the marks are dim. By the fire the yellow turns the same brown as the walls, so it reads mostly on the crates and near the door.
- Seen from 20 m, only the hull bands, the arrows and the big side doors read. The small hatch rims do not.
- The scrapes cut some side-door frames in half.

What was painted:
- Yellow and black slanted bars: the band round the Nose and the Mid, side-door frames, roof hatches, walkway ends, many hatch rims, the step plates, floor edges, the big crates' lids, the engine's front, the wing and fin moving edges.
- Red: the nose ring, the band round the Tail, the hull slice and the fin, some hatch rims, stencil arrows, a stripe on the small crates, a few inside frames.
- No hatch carries both. There are no letters, numbers or words.
- The marks lie under the frost, rust, soot and scrapes.
- Counted on the four colour pictures, yellow with its black bars is about 65 percent of the new paint and red about 35 percent. This is an estimate from the changed pixels. Counting only the yellow half of the bars, yellow and red are near equal (about 67,000 and 53,000 pixels).

What changed for the coder:
- Only the four colour maps: `Nose_colour`, `Mid_colour`, `Tail_colour`, `Small_colour`.
- The normal and mask maps are the same, pixel for pixel. The layout and the FBX files did not change.

## What changed since the approved Nose
- The inside of the Nose is the same, pixel for pixel, except where a face uses the outside skin.
- Outside, all three hulls have stronger scrapes on the slide side, and wider soot and scorch at the torn edges. This was the Lead's note.
- The crash damage now shows from 20 m in the pictures.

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
- Fin: rudder on hinges, a red band, scrapes and scorch at the broken foot.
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
