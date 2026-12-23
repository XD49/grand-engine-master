# MAT-WALL-1: the steel plate on one real wall, in Unity

Look first: `MAT-WALL-1_sheet.jpg` (phone sheet, mood picture beside each light). All stills: `stills/`.

## Gaps first
1. **By day it does not match the mood picture yet.** The wall goes nearly black and flat (about 24 of 255 bright; snow around it is near white). The mood picture's steel is blue-grey with light on its edges. Night with a fire is the strong case.
2. **The repeat shows.** Dry: mild. Frosted: plain to see. The short frosted ledge comes back every 1.6 m, four times on a 7 m wall, and the long ledge makes one white line along the whole wall. It still shows from 15 m.
3. **The bumps do little.** Turning the normal map off changes the wall by about 3 of 255 at night and 1.5 by day. Most of the relief you see is painted in the colour picture.
4. **The fire's shine is there, but blotchy.** It is a broad warm patch on the part nearest the fire, broken into small bright spots. It is not one long dull streak.
5. **No snow lies on the wall's top.** The top is bare steel in a white world. This needs the snow rule below (not built).
6. **The blizzard is thinner than the mood picture.** Weather was held at Blizzard and the flakes fall, but the far hills stay visible. I did not find out whether that is this start site's fog setting or my forcing the weather.
7. **The trial wall is not the shipped wall's mesh.** The game's wall parts are stretched cubes, so a texture would stretch. I swapped in boxes with metre-true mapping for the pictures only.
8. Frame time was not measured.

## Set-up
- Scene: `Survival_Loop` (the real world), opened in Play. Nothing saved: no scene and no default wall material changed.
- Wall: the game's own build wall, 7 x 2 pieces, 61 m from the start, player body beside it. To place it I loosened the flat-ground limit to 0.7 m in that Play only.
- Camera: the game's camera with its own picture settings (70 degrees), placed at 3 m and 15 m; "play" is over the shoulder. Screen words hidden.
- Fire: one real wood fire, 4.6 m from the wall's middle, 16 to 29 kW, soft shadows on.
- The world is paused while the wall's material is swapped, so the light is the same in each set of three.
- Extra stills: `*_top_*` (from above), `*_x_nobumps` (normal map off), `*_x_noshine` (shine off).

## Import choices
- 128 px, one tile = 1.6 m, so 80 px per metre.
- **Bilinear with mips, not point filtering.** That is how our 128 px bench is imported.
- The normal map is OpenGL style (+Y up), which is Unity's own. No flip needed.
- Metal and shine are packed into one mask picture (metal in red, shine in alpha).

## Answers
| Question | Answer |
|---|---|
| Does it tile visibly? | Dry: mildly. Frosted: yes, at 3 m and at 15 m. |
| Does the normal map read? | Weakly. Rivets and seams catch a little near the fire; by day almost nothing. |
| Does roughness catch the fire? | Yes. Near the fire the wall is 37 of 255 bright, and 23 with shine off. Broad, but spotty rather than a streak. |
| Texture memory | 53.5 KB per set (colour 10.7, normal 21.4, mask 21.4), so 107 KB for both. |
| Shader change | None for the plate itself: standard URP Lit. |

## What a shipped version would need (not built)
- **Mapping:** either metre-true UVs on the wall parts, or a small shader that maps by position in metres.
- **Snow on top faces:** URP Lit cannot do it, so it needs our own shader. The rule: where a face points up, blend to snow colour, rough and not metal, with a noisy edge. It needs one amount from 0 to 1 that the weather or a roof can set. If the shader also maps by position in metres, one shader solves both.
- **Repeat:** take the ledge frost out of the texture and let the snow rule draw it, or have a second plate without the short ledge and mix them by wall piece.

## My position
Worth carrying on: at night by a fire it is far closer to the mood picture than the brown wall. I would not put it on every wall yet. Fix the dark day look and the frosted ledge repeat first.
