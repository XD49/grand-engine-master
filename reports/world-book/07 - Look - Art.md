# World Book 7: Look
**Lead:** Art (Office Art Director). **Cross-check:** GM. Draft, 2026-12-02.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**. This chapter is the one page every picture in the book obeys. Chapters 1–5 hold each subject's sheet; this chapter gathers the rules and points to the sheets. How pictures are made is in chapter 7b (`07b - How Art makes pictures - Art.md`).

**Picture:** `reports/board/img/Art - Ch7 look at a glance v02.png` (2D, Pillow; no GPU; v02 = new value floor + amber lanterns DECIDED). Script: `tools/art2d/draw_ch7_look_v02.py`. v01 kept.

## 1. The look in five lines
1. **A cold desert** (art-first-look A): greys, umbers, steel, frost. Bright colour belongs to fire, ore, the beam and enemy light only.
2. **Light only from heat:** engine mouths and vents, lanterns, the tell, the beam. No glow from below.
3. **PS2, made real** (art-ps2-calib round 4, art-ps2-fullset): photo-sourced 128 px tiles, 16 colours, point filtered, grime baked per model at "between" strength.
4. **Low poly, hard shapes:** one chamfer, never smoothing; cylinders 6–16 sides.
5. **Two worlds on one object:** huge plain Ancient stone and bronze, with the Master's small busy bolted steel fixed onto it.

## 2. Palette (Locked families, values in World palette v01)
- **Board:** `reports/board/img/Art - World palette v01.png` (ch 1). It holds the 5 sky states and the 5 families (Ancient, the Master's, enemies, heat and light, ground and weather).
- **One colour, one job** (art-colours, Locked): yellow `#F2B226` = yours; rust red `#6A2E28` = hostile; danger red `#FF3B2E` = the Knocker only; tell orange `#FF7040`; working green `#5ED16A`; damaged = soot + hot cracks `#FF5A2E`; wrecked = slag `#5E4E44`, never black.
- **Sky** (art-palette, Locked): dawn, day, dusk, night, plus deep night (flashlight + enemy lanterns).
- **Value floor** (DECIDED, director 12-02): nothing the player looks at is darker than **`#383838`** (value 0.22). It was `#404040`; the director lowered it so the raiders can stay as dark as they are.
- **Siphon lanterns amber `#FFB04A`** (DECIDED, director 12-02). They are never the tell orange `#FF7040`, so a pounce warning never hides in a string of lanterns. The tell orange is the Glowplug's warning and nothing else.

### Value check (sheet row 1)
Every palette colour drawn as a grey bar against the floor line (v02: `#383838`).
- **GAP 7-1: DECIDED (director, 12-02): lower the floor, keep the raiders dark.** The raider body stays **`#6A2E28`** (value 0.23, now over the floor). The recess `#4A2620` (0.18) is still under it, so it is used only in cracks and seams smaller than a hand, never on a face. Art's lift to `#7A3A30` is dropped. The old question, kept for the record: the locked enemy body **`#6A2E28`** and the recess **`#4A2620`** are **below the value floor** as flat albedo. Two ways out:
  - **A (Art recommends):** lift the enemy base to `#7A3A30` (the same hue, just over the floor) and keep `#6A2E28` for worn-in shadow paint only. The Knocker stays `#7A3A2E`.
  - B: allow enemies under the floor as an exception, since they always carry a light.
  The director chose neither: lower the floor instead.

## 3. Materials (sheet row 2)
| Family | Material | Values | Where |
|---|---|---|---|
| Ancient structure | stone + cast iron | `#8A8070`, `#5C5852`, shade `#6E6862` | steps, walls, towers; cut C script |
| Ancient holy / working | bronze + brass | `#A57A3E`, `#7A5A30`, Lectern brass `#B08A48`, worn `#D8A24A`; verdigris `#6F8A72` in recesses only | wheels, grates, crown, shelf top |
| The Master's | bolted steel | `#6B6E78`, hi `#8E9199`, yours `#F2B226`, stencil `#1E1E1E` | every build: plates, bolts, welds, hazard stripes |
| Raiders' | rust + stolen scrap | `#6A2E28`, worn `#8A4A3A`, blued `#4E5A6E`, burnished `#A39784` | hoses, pistons, sacks, lantern glass |
| Land | dust, frost, salt, coolant | dust `#7A6C5A`, frost cap `#D8DCE0`, salt `#ECE8DC`, coolant green `#9FC2A0` | ground, frost crust, salt pans, springs |

**Meeting rules (PROPOSED, ch 2 and ch 3 Art):**
1. Never two families on one part.
2. Steel is **bolted onto** stone, with a yellow/black band at the join; never carved into it.
3. The Master never uses brass. Raiders never use clean steel or Ancient shapes (until GM GAP 3 decides who the Siphons are).
4. Ancient = huge and plain; the Master's = small, steel and busy.
5. Bronze is always darker than the Lectern's brass, so the one thing you operate is the brightest metal on a face.

## 4. PS2 texture rules (Locked: art-density, art-ps2-calib, art-ps2-fullset, art-ps2-try)
**Method, in order:** real photo → graded to the palette → baked light → painted detail (what the mesh can't carry) → 128 px/m → 16 colours → point filter (mipmaps on) → one baked dirt map per model.

| Stage | Texels | Curves | Creatures | When |
|---|---|---|---|---|
| 0 | flat palette colour | 1 v/m (6–12 sides) | – | only the mechanic is tested |
| 1 | 64 px/m | 2 v/m (6–16 sides) | 4 v/m | after stage 0 works in the game |
| 2 | 128 px/m | 3 v/m | 4 v/m | after stage 1 works |

- Things only seen close (the player, the lever box): stage 2 as soon as they leave stage 0. Far props may drop to 32 px/m.
- **Tiles:** 1 m base tiles (128 px) for small parts, floors and creatures; **4 m detail sheets** (512 px) for any face wider than about 3 m, so big walls don't become even noise.
- **Grime:** starts at an element (ledge, clamp, vent, course lip) and is baked from the model's own shape. No floating decals. Strength = "between round 2 and round 3".
- **Rust** runs down and back on creatures (they live outside, belly to the ground).
- **PBR, simple:** albedo + normal + roughness; metallic 0.5–0.8 so steel never mirrors a black sky.
- **No fur, skin or organic textures** anywhere. Creatures are scrap made into animal shapes.

### 4b. Director's note 12-02: "the art direction is also pixelate PS2 style graphic"
**Picture:** `reports/board/img/Art - PS2 pixel test v01.png` (2D pass on the Glowplug v06 Eevee render, no GPU). Script: `tools/art2d/draw_ps2_pixel_test_v01.py`.

**How it sits with this chapter:**
- **The textures are already PS2** (line 3 of §1 and §4: 128 px tiles, 16 colours, point filter). The director's word *pixelate* adds the **screen**: the whole frame should look low resolution, with hard pixel edges and no smoothing.
- **The Eevee renders and the paint-over are only how Art makes pictures** (ch 7b). They never were the in-game look.
  - The AI paint-over (soft, photo-like) is now clearly the wrong finish. It stays for idea pictures only, marked "reference".
  - The Eevee renders stay for checking shapes, sizes and light.

**What it changes (PROPOSED):**
1. **In the game (Tech's call):** render at a low internal resolution, Art proposes **480 lines** (about 854 x 480), then point-scale it to the screen. No anti-aliasing and no smoothing filter.
   - **540 lines check (12-03, for UI's 960 x 540 HUD grid): yes, 540 works as well as 480, and better.**
     - It is exactly half of 1080p, so every game pixel becomes an even 2 x 2 block, and 4 x 4 at 4K.
     - 480 lines scale by 2.25 at 1080p, so pixels come out uneven sizes and shimmer when the camera moves.
     - 540 is only about 12% finer than 480, so the frame still reads clearly as pixelated. The small-things rule (item 4) stays as written.
   - **Art's proposal is now 960 x 540, one grid for the game and the HUD.** The PS2 pixel test v01 was made at 480 lines; the look is the same.
2. **No colour cut on the whole screen.** The test (panel 3) shows that a 32-colour screen cut bands the glow and turns "yours" yellow brown. Colour limits stay per texture (16 colours), as locked.
3. **Board pictures:** every final-look or key picture gets a "PS2 pass": 480 lines, point-scaled, with no AA, like panel 2. The current sheets are not redone now; the pass is applied when each is next touched.
4. **Small things need size:** at 480 lines, a Siphon lantern at the iso camera is 1–2 pixels. The lantern glow sprite (ch 5 gap 4) becomes a must. Thin lines (hoses, the rime flecks in the heat carry-over option A) must be at least 1 game pixel, so draw the rime as chunky clusters.
5. **Glow:** PS2-style glow is a few soft sprite halos, not modern bloom. This fits the locked rule "bloom on fire and the beam only".
6. **HUD:** open question for UX. Art suggests a HUD drawn sharp at full screen resolution with a pixel-style font, so it stays readable on small screens.

**What does not change:** the palette, the value floor, the light rules, the low-poly shapes and the culture styles.

## 5. Culture styles (Locked: art-culture)
| Style | Root | Shape rule | Where |
|---|---|---|---|
| **A Bore temples** | cylinder bore | round towers, dome caps, ring bands, one dark door | Wilds, Deep; small shrines at Home |
| **B Gear liturgy** | flywheel + teeth | round plazas with a toothed rim; toothed halos; seal doors cut with the plus | Outskirts, Deep |
| **C Firing-order script** | timing ring | dots and notches only, 1-3-4-2 dot groups; cut or stamped, never painted | everywhere; densest at the edge |

PROPOSED (ch 2 Art): only circles and the plus, no figures; verdigris only in recesses; scale tells age. Full sheet: ch 2 row 2.

## 6. Light (Locked)
- One warm key (sun or fire) + one cool fill + soft fog. Bloom on fire and the beam only. Mild tonemapping.
- Light sources allowed: engine mouths and vents, the dot rows, the crown and beam, enemy lanterns and eyes, the tell, the player's flashlight (deep night).
- PROPOSED: **warm light = engine + lanterns, nothing else**. DECIDED (director 12-02): at night, **amber = Siphon**, orange = a pounce is coming.
- PROPOSED: heat shimmer over the south mouths only (Sound agreed).

## 7. Sheet index (sheet row 3)
| Subject | Sheet | Chapter | State |
|---|---|---|---|
| Home at dusk (key image) | `Art - Ch1 key image v01.png` | 1 | paint-over v02 s11, reference only |
| World palette | `Art - World palette v01.png` | 1 | Locked + PROPOSED |
| Five ages, styles A/B/C, tally wall, service plate | `Art - Ch2 history and the Ancients v02.png` | 2 | DRAFT |
| The Grand Engine: stages, face, materials, wear | `Art - Ch3 the Grand Engine v02.png` | 3 | DRAFT |
| Regions, court, Gasket, Blow-by, barrier | `Art - Ch4 places v02.png` | 4 | DRAFT |
| Line-up, swarm, Knocker, nest | `Art - Ch5 creatures v02.png` | 5 | DRAFT |
| Glowplug stage 1 | `Art - Glowplug s1 v02.png` | 5a | Eevee, DRAFT |
| Frozen ore patches | `Art - Frost crust step 5 ore patches.png` | 4 | Locked, in game |
| Lever box, Inspection Port | `Art - Lever box game model s0.md`, `Art - Inspection Port game model s0.md` | 3 | Locked, in game |
| Sky states, deep night | `Art - palette v2 day and night sky.png`, `Art - palette v2 deep night mockup.png` | 1 | Locked |
| PS2 method | `Art - PS2 calib v2 how a texture is made.png`, `Art - PS2 texture full set.png` | 7 | Locked |

## 8. GAPS
1. ~~GAP 7-1~~ DECIDED 12-02: floor lowered to `#383838`; raider body stays `#6A2E28` (§2).
2. **Missing sheets:** Siphon stage 1, Knocker stage 1, **the Master** (no sheet at all yet), points of interest (caravan, shrine, spring), the Cold Smoke edge, a 3D court top view. All need a GPU clearance.
3. ~~The lantern colour~~ DECIDED 12-02: amber `#FFB04A`.
4. **Stage 1 creature atlas size:** the Style Guide says 256 px atlases for characters at stage 2; stage 1 creatures have no atlas rule yet. Art proposes 256 px at 64 px/m for anything over 1.5 m (Knocker), 128 px under it.
5. **Ground textures** (dust, salt, frost crust in the open) exist only on ore patches. The open ground at Home needs its own tile set.
6. **PS2 pixel look (§4b):** internal resolution (Tech; Art proposes 960 x 540, the same grid as UI's HUD) and the HUD style (UX) are open.
