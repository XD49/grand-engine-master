# The massif: how its height is drawn

Part of [LD-HANDOVER-1](README.md). Counted on the new 12 km land, not the game's land. Every number is the Level Designer's own, tuned by eye and by counting 50 seeds.

The point lists are in [massif_points.json](massif_points.json). This page says how to use them.

## Words used here

- **S(a, b, x)** is the smooth step: 0 below a, 1 above b, and t² (3 − 2t) between, with t = (x − a) / (b − a).
- **N(wave)** is the game's own fractal noise, 3 octaves, times 2.2, so about −1 to 1. "Wave" is the size of its bumps in m. **F(wave, octaves)** is the same noise without the 2.2.
- Each noise has its own seed number: the land's seed plus the number in brackets.
- Heights are in m over the lowest river gap. The start lies about 20 m up.

## Axes

1. The massif's middle lies 1700 m from the middle of the world. Its bearing is one random number from the seed, times 360°.
2. **u** runs along the massif. **w** runs across it, away from the middle of the world. The start lies on the side of **negative w**: 2470 to 3320 m from the middle of the massif on the 50 seeds. Copy the signs exactly, or the mountain comes out mirrored:
   - a = the bearing of the massif from the middle of the world. It turns from +x toward +z.
   - dx, dz = the spot minus the middle of the massif.
   - u = dx × sin(a) − dz × cos(a)
   - w = dx × cos(a) + dz × sin(a)
3. The back and the wings are stretched. For |u| over 600 m use 600 + (|u| − 600) / 1.5. For w over 500 m use 500 + (w − 500) / 2. The unstretched values are **u0** and **w0**.
4. Slopes on the stretched parts are multiplied by **ks** = 1 + the larger of S(500, 1000, w0) and 0.5 × S(600, 1100, |u0|).

## Noises

| Name | Noise |
|---|---|
| b1, b2 | N(900), seeds +91 and +92 |
| s1, s2 | N(260), seeds +94 and +95 |
| roll | N(420), seed +96 |
| flute | 1 − 3 × \|F(210, 2)\|, seed +98 |

## Height, step by step

**1. The foot.** e = √((u / 2600)² + (w / W)²) × (1 + 0.16 b1) + 0.03 s1. W is 1400 for w above 0, else 1450. foot = 1 − S(0.98, 1.24 + 0.12 b2, e). Where foot is 0 there is no massif.

**2. The broad base.** The base v is foot × (1 − 0.6 × mouth) × the sum of these, in m:

- 338
- \+ 80 × S(−500, 0, w)
- − 150 × S(450, 1150, −w) × (1 − 0.85 × S(900, 1350, |u0|))
- \+ 45 × (1 − S(0.25, 0.9, e))
- \+ 26 × roll
- \+ 70 × S(0.72, 0.95, 1 − 2.4 × |F(1100, 3)|), seed +97

mouth = S(500, 950, −w) × (1 − S(450, 1000, |u0|)). It keeps the ground before the pocket low, so he sees into it.

**3. The ridges.** Each ridge is a "roof": a line of points with heights. A spot takes the height of the nearest point on the line, minus the slope times its distance. The highest roof wins. That is **top**.

Roofs are read at the bent spot uu = u + 70 b1 + 55 s1 and ww = w + 70 b2 + 55 s2.

| Roof | Slope, m down per m | Read at |
|---|---|---|
| Ridge4 | ks × (1.4 + 0.2 s1) | uu, ww |
| Arm41 | ks × (1.2 + 0.2 s2) | uu, ww |
| Arm42 | ks × (1.2 + 0.2 s1) | uu, ww |
| Front1 | ks × 0.9 | uu, ww |
| Back4 | ks × 0.95 | uu, ww |
| Front3 | ks × 0.85 | uu, ww |
| Spur4 | 1.4 | the same bend on u0, w0 |

**4. The crown.** A pyramid with four sides, 1100 m high, at u0 = 0 and w0 = 250. With p = u0 + 14 s1 and q = w0 − 250 + 14 s2, take c = the larger of |0.82 p + 0.57 q| and |−0.57 p + 0.82 q|. Its height is 1100 − 1.4 × min(c, 120) − 1.12 × max(0, c − 120). It joins **top** as one more roof.

**5. The crest goes up and down.** Add crest × S(520, 700, top) to top. The crest is the sum of:

- 95 × N along u only (wave 420, 2 octaves, seed +99) × S(150, 600, |u0|)
- − 70 × S(0.72, 0.95, 1 − 2.4 × |F(380, 1)| along u, seed +100) × S(150, 600, |u0|)
- 38 × N(120, 2 octaves, seed +101, read at u and w / 2) × S(100, 300, |u0|)

**6. The faces.** Add (16 × flute + 14 s2 + 26 s1 + 30 b1) × S(0, 60, top − v) × (1 − S(990, 1060, top)) to top.

**7. Join base and ridges.** New v = half of (v + top + √((v − top)² + 900)). Where foot is under 1, v is at most foot × 480.

**8. The flat floors.** Each floor is a line of points with a floor height and a half width. Inside the width the land takes the floor's height. It runs out over the rim. Do them in this order:

| Floor | Rim, m | Read at | Extra |
|---|---|---|---|
| Bowl (the mother's pocket) | 150 | uu, ww | + 4 × roll |
| HighBowl | 70 | uu, ww | + 4 × roll |
| Basin41, Basin42 | 80 | uu, ww | + 4 × roll |
| Col4 | 45 | u, w | |
| TopShelf | 45 | u0 + 35 b1 + 27.5 s1, w0 + 35 b2 + 27.5 s2 | only where w0 is over 310 |
| Low2, Low3 | 190 | u, w | |

**9. The cliff band.** Within 430 m of (u0 = 0, w0 = 200), fading out to 520 m, all ground over 985 m goes up by the smaller of 24 m and its height over 985. So 24 m of height becomes a cliff of 48 m.

**10. "Hold".** Each spot also gets a number from 0 to 1 that says how flat it must stay. It is the largest floor share at that spot. In the cliff band it is at least 0.9. On open base ground, 25 m or more above the ridges, it is at least 0.35.

## How the massif goes into the land

**Before the rivers cut:**

- on = the larger of S(150, 330, v) and S(0.3, 0.7, hold).
- The ground starts at v or higher.
- The uplift grows by v × 3 / 400 per unit of time. So the massif keeps rising against the rivers.
- Rock on the upper massif is harder. Rivers cut up to 70 % slower there, from S(330, 520, v).
- The steepest hillside is 37° on the land and 46° on the massif. It goes to 60° at v = 520 m, and to 77° above 625 m.
- The ground never rises more than 4 m over v where on = 1.

**After the rivers and the ice:** the ground goes back to between v − cut and v + 4 m, as far as "on" says. The cut is 45 m on slopes and 3 m on flats, by hold. Then one blur pass. Then hollows on the massif are filled.

**The land's edge goes round the massif:** land reaches 2975 m out from a line 1575 m to each side of its middle, give or take 150 m.
