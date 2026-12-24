# UI-TOP-BUILD-1: build sheet for the top of the screen

UI Designer, 24 Dec 2026. For Coder 6. It replaces the state row over the life bar.

Decided by the director on 24 December: layout C, wanted line 8 px, times as a line, what hurts nearest to the ring, bad left, good right. The ring and the halo were his picks before that.

| Picture | Use |
|---|---|
| [1_measures.png](1_measures.png) | Every size and place |
| [2_cases.png](2_cases.png) | Eight cases to compare your screen with |
| [3_sprites.png](3_sprites.png) | All 32 sprites |

## Faults and open points first

- **Not tried in Unity.** I built the top again from these sprites and numbers in Python. It matches UI-TOP-4. The halo formula has never run as a shader.
- **The wanted line is settled (24 December): the old version of UI-TOP-3, 8 px, no shade, no gutter.** His words: "No dark drop shadow. It looks more like light." Section 3 is corrected for it. `2_cases.png` and the UI-TOP-4 screens still show the shade: do not match the line to them.
- **If the gutter is picked:** its metal is `steeltex(300, 160, 4)`, one picture pixel per screen pixel at 1080p. It is 19 px wide round the line. The inner 13 px are darkened to 0.42, and a lighter rim runs along both edges. The exact numbers are in `tools/ui-mockups/ui_top_4.py`, under `MODE[0] == 'steel'`.
- **The list of eight signs is not decided** (SYS-STATE-1). Build from a list, so a sign can be added or cut.
- **"The Watcher is blind" is redrawn.** He saw the broken pieces in UI-TOP-2. The darker shade round them is new.
- **Some values have no giver yet:** wanted, locked on, blind, oiled, burning. A value nobody gives is not drawn, as in your plan.
- The font B612 is still a stand-in.
- I turn the wind blocks as a flat picture, so their light turns with them. I see no fault in the pictures. Look at it moving.

## Rules for all numbers

- Px on a 1920 x 1080 screen, from its top left. As in `HudLook`.
- Everything is pinned to the **top middle**, and scales with the screen height.
- All sprites are cut at twice the size. **A sprite of 72 px is 36 px on a 1080 screen.**
- Sprites are sRGB with straight alpha. No mip maps are needed at 1080p and up.

## What lies over what

From back to front:

1. The world. The HUD never darkens it (see section 3).
2. The halo: rays and wanted line, one layer of light.
3. The rail.
4. The signs.
5. The ring.
6. The wind blocks.
7. The ring's glass.
8. The number.

## 1. The ring

| Part | Sprite | x, y | Size | Note |
|---|---|---|---|---|
| Ring | `ring` | 864, -24 | 192 x 174 | Its middle is at 960, 60 |
| Wind blocks | `wind_1` to `wind_4`, `wind_1_lee` to `wind_4_lee` | 864, -24 | 192 x 174 | Turn round 960, 60. In the picture that is 96, 84, so the Unity pivot is (0.5, 0.517) |
| Glass | `ring_glass` | 864, -24 | 192 x 174 | Never turns |
| Number | B612 Bold, 27 px | middle at 961, 61 | | See below |

**Number:** the felt temperature, whole degrees, with sign and degree mark: `−18°`, `0°`, `+4°`.
- Use the real minus sign (U+2212).
- 0 and under: (228, 234, 240). Over 0: amber (244, 176, 96).
- The value is `FeltC`. Change it only when it is 0.7 away from what is shown, so it does not flicker (my first number).

**Wind blocks:** the sprites point up. Up means the wind comes from ahead.
- Turn by the angle **from where he looks to where the wind comes from**, clockwise. 90 = from the right, 180 = from behind.
- The game gives where the wind blows **to**. Turn that round by 180.
- The angle follows the camera, not the body.

| Blocks | Wind in the open, m/s (my first numbers) | Example in today's settings |
|---|---|---|
| none | under 0.75 | clear, 0.5 |
| 1 | 0.75 to 3 | calm, 1 |
| 2 | 3 to 7 | snowfall, 5 |
| 3 | 7 to 11 | |
| 4 | 11 and over | blizzard, 15 |

- Use `OpenWindMs`, the wind without shelter.
- When the sign "sheltered" is on, use the `_lee` sprites. The tooth and the blocks are all grey then. Their number still shows the wind in the open. **Corrected 24 Dec:** case 8 in `2_cases.png` showed them white by mistake. Pictures in `ui-top-4` and `ui-signs-1` with all eight signs still do. The text is right.
- Go down a step only a little under its line, so it does not flicker:
  - 4 to 3 blocks: under 10.5 m/s. 3 to 2: under 6.5. 2 to 1: under 2.5.
  - **1 to none: under 0.6 m/s.** So clear weather, 0.5 m/s, always shows none.
  - **Corrected 24 Dec.** The old rule said 0.5 m/s under every line. For the first block that was 0.25, so a block stayed on in clear weather. The Checker found it. 0.6 is my number, not tried in the game.

## 2. The signs and the rail

| | x | y | Size |
|---|---|---|---|
| First sign on the left, its **right** side | 864 | 3 | 36, or 45 for one that hurts |
| First sign on the right, its **left** side | 1056 | 3 | 36 |
| Next sign, outwards | gap of 3 | 3 | |
| Rail, left side | from 6 px past the last sign to 894 | -9 | 18 high |
| Rail, right side | from 1026 to 6 px past the last sign | -9 | 18 high |

- A side with no signs has no rail.
- `rail` is a sliced sprite: border 14 px of the file on all four sides, which is 7 px on the screen.
- With all eight signs the rail runs from x 648 to 1176. The last signs end at 654 and 1170.

**The order rule.** From the ring outwards:

| Side | Order |
|---|---|
| **Left, bad** | burning, frostbite, wet, oiled, too heavy |
| **Right, good** | heated, sheltered, fed |

- The order is fixed. The time a state came does not matter.
- A sign that ends leaves no hole. The others slide in.

**The eight signs:**

| State | Sprite | Size | Plate | Mark | Time line |
|---|---|---|---|---|---|
| Burning | `sign_burn` | 45 | `plate_45_b` | `mark_hurts` | no |
| Frostbite | `sign_frost` | 45 | `plate_45_a` | `mark_hurts` | no |
| Wet | `sign_wet` | 36 | `plate_36_c` | `mark_holds` | no |
| Oiled | `sign_oil` | 36 | `plate_36_a` | `mark_holds` | of 90 s |
| Too heavy | `sign_load` | 36 | `plate_36_b` | `mark_holds` | no |
| Heated | `sign_fire` | 36 | `plate_36_b` | none | no |
| Sheltered | `sign_roof` | 36 | `plate_36_c` | none | no |
| Fed | `sign_fed_hot` or `sign_fed_cold` | 36 | `plate_36_a` | none | of that meal's own time |

- When each state goes on and off is in [SYS-STATE-1](../../systems/sys-state-1/SYS-STATE-1.md), section 8.
- No names and no numbers on the signs.

**Inside one sign, from its own top left:**

| Part | 36 px sign | 45 px sign |
|---|---|---|
| Plate | 0, 0, 36 x 36 | 0, 0, 45 x 45 |
| Sign, with 14 px of air round it | -14, -14, 64 x 64 | -14, -14, 73 x 73 |
| Mark at the top | 4, 4, 28 x 7 | 5, 5, 35 x 9 |
| Dark strip under the time line | 4, 28, 28 x 4, (8, 8, 8) at 85 % | none |
| Time line | 4, 29, 28 x 2 when full | none |

**Time line:**
- Its length is time left divided by **the full time it began with**. Its left end stays.
- Good: amber (244, 176, 96). Bad: (222, 230, 238).
- Eating again starts it full again.

## 3. The wanted halo

| The Watcher | What he sees |
|---|---|
| Wanted is 0 | No halo |
| Wanted over 0, not locked on (wandering, turning, lost, searching) | The line alone. No rays |
| Locked on | The line brighter, with rays. The world gets darker too, but not by the HUD |
| Blind, 10 s | No line. `halo_blind` at 840, 0, 240 x 180 |

- The line is 8 px wide, 83 px from the middle of the ring.
- It starts straight down and grows up both sides. At 0 it covers 12 degrees to each side, at 100 it covers 130.
- **It has to be a small shader,** because its length changes. One picture on 510, 0, 900 x 560.
- `halo_noise` lies at 840, 0, 240 x 180. Outside it use 0.5. Red is `n1`, green is `n2`.
- `halo_rays` is read by the angle: `u = (atan2(y, x) + pi) / (2 pi)`.
- Import both as data (not sRGB), without compression. `halo_rays` repeats from left to right.

```
// p = px at 1080 from the middle of the ring, y DOWN.  level = 0..1.  k = screen height / 1080
// clip = saturate.  One layer, one colour: 246 250 255 (0..255, sRGB).  It only adds light, it never darkens
r    = length(p)
an   = abs(degrees(atan2(p.x, p.y)))          // 0 = straight down, 180 = straight up
end  = 12 + 118 * level
on   = clip((end - an) * k / 2.5)
d    = max(abs(r - 83) - 4, 0)                // px beside the line
line = clip((4 - abs(r - 83)) * k + 0.5) * on * (0.90 + 0.16 * n1)

// locked on
ray  = halo_rays(u)
a    = max(line, 0.42 * exp(-d / 5) * on)                 // the line and its glow
     + 0.40 * exp(-max(r - 60, 0) / (4 + 5 * level))
     + clip((r - 87) / 3) * exp(-max(r - 83, 0) / (6 + 125 * level * ray * ray)) * 0.50 * sqrt(level)
if (r > 87) a *= clip((450 - abs(p.x)) / 260) * clip((500 - p.y) / 200)

// not locked on.  bright = 1 on a white sky, 0 at night
a    = line * lerp(0.68, 1, bright) + 0.16 * (1 - bright) * exp(-d / 4) * on

alpha = clip(a)
```

- One layer, normal alpha blending. `n2` is not used any more.
- **Checked in Python, at 1080p:** the same as the old picture to 1 of 255, at 35, 60 and 100. One case differs on purpose: hiding on a white day, where the old picture had a thin dark rim. It is gone too.
- **The price:** hiding on a white day, the line is weak against the sky. He chose that.
- The colours are blended in sRGB, like the pictures. In a linear project the glow and rays will look different. Compare with the "before" rows of `reports/ui/ui-top-4/5_the_line_by_day.png` and tell me if they do.

**The darker world while locked on: the HUD must not do it.** The Watcher's light code already does (`WatchBeamRig.Dim`, branch `survival/watch-beam-1`).
- By day it takes the world to 0.55. It keeps the pool of light bright, and it does not darken under a roof. At night it does not darken.
- If the HUD darkened too, the day would fall to about 0.33 and the pool would go dark.
- My pictures were made with 0.60 by day and 0.72 at night. So the world in them does not match the game exactly, least of all at night. Compare the HUD, not the world.

## 4. When something changes

The pictures were on sheet 4 of UI-TOP-3. All speeds are my first numbers, so please make them settings.

| What | How |
|---|---|
| Burning or frostbite comes | It appears at 72 px with `plate_45_lit` over its plate, tinted (238, 88, 70) at 90 %. The sign is nearly black (14, 14, 14) and the mark is hidden. By 0.3 s the red is gone. At 0.9 s it shrinks, and at 1.1 s it is 45 px |
| Wet, oiled or too heavy comes | It appears at 54 px. From 0.3 to 0.6 s it shrinks to 36. No light |
| Heated, sheltered or fed comes | It just appears |
| A sign ends | It fades in 0.2 s |
| The others move | They slide in 0.2 s |
| Wanted changes | The line follows smoothly, at most the full length in 1 s |

- While a new sign is large, the others make room for its real size.
- Scale the whole sign from its top edge, so it stays on the rail.

**Not yet, please.** Two proposals he has not answered: the time line blinking in its last ten seconds, and good signs fading when he aims.

## 5. Light on the metal

If the rest of the HUD is tinted by the light, use the same numbers here. If it is not, leave all of this white.

| | Day, blizzard | By the fire | Dark night |
|---|---|---|---|
| Ring, glass, wind blocks, rail, plates | 1, 1, 1 | 0.90, 0.85, 0.81 | 0.72, 0.75, 0.80 |
| Signs, marks, number, time line | 1 | 1 | 0.95 |
| Wind blocks, on top of that | 1 | 1 | 1.18 |

The halo is never tinted.

## 6. What it means for the HUD you have

| Part today | Change |
|---|---|
| `fed plate`, `heated plate`, `sheltered plate` and their signs | Leave the bottom left. They are the signs at the top now |
| `fed clock plate`, `fed clock` | Go. The time line replaces them |
| Life and warmth bars | Stay as they are. They are the only things in the bottom left |
| `injector clock` | Stays at the injector, with its number |

**New values for `HudState`:** felt temperature, wind angle, wind in the open, burning, frostbite, wet, too heavy, oiled with time left and full time, full time of the meal, wanted 0 to 1, locked on, blind.

## 7. Where the files are

- **Sprites:** `reports/ui/ui-top-build-1/sprites/`. The names above have `@2x.png` at the end. Only `halo_rays.png` has not.
- **Number font:** already in `GrandEngine/Assets/_Survival/Hud/Fonts/B612-Bold.ttf`, on your branch.
- **The whole screen to compare with:** `reports/ui/ui-top-4/`, 1080p and 4K, on four backgrounds.
- **How I cut and checked them:** `tools/ui-mockups/ui_top_build.py`.

| Sprite | File size, px | On a 1080 screen |
|---|---|---|
| `ring`, `ring_glass`, 8 x `wind_` | 384 x 348 | 192 x 174 |
| `rail` | 138 x 138, sliced | as long as needed, 18 high |
| `plate_36_a, b, c` | 72 x 72 | 36 x 36 |
| `plate_45_a, b, c`, `plate_45_lit` | 90 x 90 | 45 x 45 |
| `sign_wet, oil, load, fire, roof, fed_hot, fed_cold` | 128 x 128 | 64 x 64 with the air |
| `sign_burn`, `sign_frost` | 146 x 146 | 73 x 73 with the air |
| `mark_holds` | 56 x 14 | 28 x 7 |
| `mark_hurts` | 70 x 18 | 35 x 9 |
| `halo_blind`, `halo_noise` | 480 x 360 | 240 x 180 |
| `halo_rays` | 2048 x 4 | read by angle |

## 8. Done when

1. Your screen matches the eight cases in `2_cases.png`, at 1920 x 1080, except the shade behind the wanted line.
2. At 2560 x 1080 and 1280 x 720 the top stays in the middle and on the edge.
3. Turning the camera turns the wind blocks the right way: with the wind in his back, the tooth is at the bottom.
4. Two states that come and go ten times keep their order and leave no hole.
5. With nothing to show, only the ring and its number are there.

## Checked

- Rebuilt from the sprites, against UI-TOP-4 in 4K, four backgrounds, four levels. The ring and halo differ by 1.7 of 255 at most on average.
- The signs differ more, on purpose. Each sign now keeps its own plate. In UI-TOP-4 the plate depended on the place.
- Locks: white light only for the Watcher. Red only for what hurts. No names on the screen. No casino words.
- Read, not run: Coder 6's `HudState`, `HudLook` and `HudParts`, and the wind values on `survival/one-1`.
