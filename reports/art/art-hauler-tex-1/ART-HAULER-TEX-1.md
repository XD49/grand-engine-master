# ART-HAULER-TEX-1: the Nose in its own aircraft skin

One question for the director: is this the skin of a real aircraft? Mid, Tail and the five small pieces wait for the answer.

![before and new](sheet.jpg)

## Weak points
- By the fire the inside still looks brown. The paint is now blue-grey; the orange light does the rest. The grey test man turns tan in the same picture. A less orange fire would show more steel.
- The inside is busy. Ribs, blankets, pipes and boxes fill every wall.
- The relief is painted, not modelled. Close up and from the side the ribs and pipes are flat.
- Rivets are about one pixel wide. They show within a few metres and vanish further off.
- The torn beams, strips and trims share small strips of the picture, so their detail does repeat.
- The scraped chin is mostly hidden by the snow bank in the outside picture.
- The black line up the wall behind the fire is the unlit side of a raised frame, not paint.
- These are Blender pictures. Nothing was tested in the game.

## What is painted, and why it sits there
- Outside: skin plates end on the frames. Rivets run only on seams and frames. Service doors, fuel caps, small air holes, side doors with a dull red rim, a roof way out, window frames.
- Marks: a worn pale band with a red edge, a black patch before the glass, a dark walkway on the roof. No words, letters or numbers.
- Inside: ribs on the same frames as the outside rivets, padded blankets between them (some torn or gone), cable and pipe runs, junction boxes, breaker cabinets, a hard lower lining with a lashing rail and rings.
- The floor has its own skin: pressed tread, rail beds, tie-down rings, load lines, oil, old fire marks.
- Crash: long scrapes along the chin and the torn side, bare metal and soot at the torn edge, soot by the fires.
- Cold: frost on upward and windward faces and at the foot, packed snow on the roof, blown snow on the floor by the torn side.

## Cost
- One picture set of 2048 x 2048 for the whole Nose, inside and outside: colour, normal, mask.
- About 16 MB of texture memory in the game (three maps, BC7, with mips). It is about 13 MB with a BC1 colour map.
- Three hulls would be about 48 MB if each has its own.
- The hull runs at 64 px/m. A few small fittings are finer or stretched to fit.
- One material instead of five. Shape, solids, plates and points are unchanged, and no triangle was added.

## Shader
- **The game's steel shader (`GE/Survival/WallPlate`) cannot show it as it is.** It lays its picture by world position and ignores the model's own layout.
- It needs one switch: read the model's own layout (UV) instead of world metres, with the normal map following that layout, and the large-scale macro picture turned off.
- Its lighting, snow and day air can stay. The mask uses the same channel order: metal, ledge, snow, smoothness.
- The mask's snow channel is zero inside the hull, so the inside floor should stay clear of weather snow. The coder must check this, because the shader adds snow by its own sum.
- Plain URP Lit can show the skin today, but without the weather snow and the day air. It also needs metal and smoothness repacked into its own map.
- The corner colours (`Dirt`) are no longer needed. Dirt is in the picture.

## Files
- `ArtSource/Vehicles/HaulerPieces/v02_skin/`: `skin.py` (layout), `paint.py` (paints the maps), `render.py`, `tex/`.
- The FBX with the new layout is not exported yet. It follows a yes.
