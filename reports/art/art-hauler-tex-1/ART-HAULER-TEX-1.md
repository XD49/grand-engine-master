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

## Painted marks, third version, 29 Dec
The director's change: yellow is the unit's mark. Only a few places keep the black-and-yellow warning bars.

Weak points of the marks:
- Warning bars are now about one eighth of the painted area (12.6 percent, black included), less than the one fifth asked for. By piece set: Nose 12, Mid 16, Tail 10, small pieces 12 percent. This was counted while painting, before frost; burnt and scraped places were left out.
- Barred frames are hard to find in the pictures. The clear ones are the Mid's side door and the engine's front.
- The yellow reads stronger from 20 m than in the last version: about 1.5 times on the Nose and the Mid, 1.3 times on the Tail. Plain paint has no black in it. Each spot is about as bright as before.
- On the wing end, snow leaves only a patch of the top band.
- Far from the fire, the inside marks still go brown.

Warning bars, all that is left:
- Outside: one big side door on the Nose, two on the Mid, the roof hatches, the frame of the way into the Tail, and the engine's front.
- Inside: the floor at one door sill in each big hull, and the edge of the step plates.

Plain yellow, no black:
- Outside: the nose ring, one band round each hull, one band on the fin and across the wings, bigger arrows, and the frames of the other side doors.
- A few hatch outlines. Most hatches have no paint now.
- Inside: a stripe on some lining sheets, every third main frame, small arrows, two wall panel outlines, the inner door's posts and the crate lids.

There are no words and no numbers. An outline on the fin was removed because wear made it look like a letter.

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
