# ART-BEAT-PLACEHOLDERS-1: 20 test markers

![the 20 kinds](sheet.jpg)

*Blender, not the game. Nothing was tried in Unity. These are test markers on purpose: plain and clean.*

## Cons first

1. **At 80 m the fog takes most of the colour.** What is left is a pale tint. He will know a marker first by its shape, then by its colour.
2. **The small ones are tiny at 80 m:** 14 to 21 pixels tall on a 1920 wide screen. He can tell them apart there, but he has to look.
3. **K07, the slab, is the weakest.** It is 0.45 m high, so 6 pixels at 80 m, and any bump of snow in front hides it.
4. **The four tall ones glow by their material only.** They light nothing around them. K20 is a dark green and glows least. Set the strength in the game.
5. **I did not test them at night,** or on steep ground.

## The 20 kinds

| Id | Shape | Colour | Made by | Height m | Width m | Triangles | Glows |
|---|---|---|---|---|---|---|---|
| K01 | box | red orange #FF4600 | people | 1.6 | 1.6 | 12 |  |
| K02 | post | cyan #00FFFF | people | 2.0 | 0.5 | 12 |  |
| K03 | drum | yellow #FFFF00 | people | 1.5 | 1.1 | 52 |  |
| K04 | cone | pale pink #FFBEFF | people | 2.0 | 2.5 | 26 |  |
| K05 | table | amber #FFBE00 | people | 1.25 | 2.0 | 60 |  |
| K06 | reel | dark blue #004682 | people | 1.65 | 1.9 | 164 |  |
| K07 | slab | purple #8200BE | people | 0.45 | 2.0 | 12 |  |
| K08 | cross | bright green #00FF00 | people | 2.0 | 1.9 | 36 |  |
| K09 | steps | blue #4682FF | people | 5.5 | 7.2 | 60 |  |
| K10 | arch | grey teal #46BEBE | people | 6.89 | 7.0 | 184 |  |
| K11 | ball | green #00BE46 | nature | 1.5 | 2.0 | 196 |  |
| K12 | funnel | hot pink #FF00BE | nature | 1.75 | 2.1 | 80 |  |
| K13 | mushroom | violet #8200FF | nature | 1.85 | 2.1 | 138 |  |
| K14 | spikes | sky blue #00BEFF | nature | 2.0 | 2.5 | 60 |  |
| K15 | ring | magenta #FF00FF | nature | 5.95 | 6.5 | 432 |  |
| K16 | diamond | brown #BE8200 | nature | 6.5 | 5.4 | 8 |  |
| K17 | needle | lilac #BE82FF | nature | 15.0 | 2.47 | 8 | yes |
| K18 | hourglass | dusty rose #BE4682 | nature | 11.0 | 4.8 | 32 | yes |
| K19 | fork | pale lime #BEFF82 | nature | 12.83 | 6.86 | 88 | yes |
| K20 | ball on a pole | olive green #468200 | nature | 12.0 | 4.4 | 224 | yes |

Twelve are small, four are big (K09, K10, K15, K16) and four are tall (K17 to K20).

## Can two be mixed up?

I drew each one alone, 80 m away in the day fog, turned 0, 30, 60 and 90 degrees. Then I compared all 190 pairs by colour and by outline.

- **No pair is close in both.** "Close" has no fixed limit here, so these are the nearest pairs in both: the cone and the steps (colour difference 14, outline overlap 71 %), and the arch and the ball (12 and 64 %). A colour difference of 2 to 3 is just seen side by side.
- The pairs with the closest colours have quite different outlines, 38 % overlap at most.
- **This holds for 80 m only.** At 120 m, by the Checker's count, the mushroom and the ring are at 8 and 55 %, and the reel and the steps at 8 and 56 %. The small markers are only 4 to 14 pixels tall there.
- **I tested the four glowing ones without their glow.** The Checker drew them glowing at strength 1, and the result is the same.
- The closest pair by outline is the box and the ball, 81 %. One is red, the other green.
- The closest pair by colour is the table and the diamond. One is a small table, the other is five times as tall.
- My first colours were bad. Brown, navy, wine, dark green and black all became the same grey in the fog. I picked new ones by how they look at 80 m.
- The arch and the ring are crossed pairs. A single one looked like a post from the side.

## For the coder

- Files: `ArtSource/Props/BeatKinds/v01/fbx/K01.fbx` to `K20.fbx`. One mesh each, one material `MK_Kxx`, no texture.
- **Set the colours from `kinds.json`.** They are screen colours (sRGB). The files carry the same numbers, but I have not seen how Unity reads them.
- The pivot is at the foot. The shape goes on 0.5 m under it. **K09 and K10 go 2 m under,** because they are 7 m wide and would hang in the air on a slope.
- Every mesh is closed, so it can be its own collider.
- Any turn is fine.
