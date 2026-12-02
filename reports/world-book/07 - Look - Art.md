# World Book 7: Look
**Lead:** Art (Office Art Director). **Cross-check:** GM. Draft, 2026-12-02.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**. This chapter is the one page every picture in the book obeys. Chapters 1–5 hold each subject's sheet; this chapter gathers the rules and points to the sheets. How pictures are made is in chapter 7b (`07b - How Art makes pictures - Art.md`).

**Picture:** `reports/board/img/Art - Ch7 look at a glance v03.png` (2D, Pillow; no GPU; v03 = the 12-03 metal order, dark bronze swatches; v02 = new value floor + amber lanterns DECIDED). Script: `tools/art2d/draw_ch7_look_v03.py`. v01, v02 kept.

## 1. The look in five lines
1. **A cold desert** (art-first-look A): greys, umbers, steel, frost. Bright colour belongs to fire, ore, the beam and enemy light only.
2. **Light only from heat:** engine mouths and vents, lanterns, the tell, the beam. No glow from below.
3. **PS2, made real** (art-ps2-calib round 4, art-ps2-fullset): photo-sourced 128 px tiles, 16 colours, point filtered, grime baked per model at "between" strength.
4. **Low poly, hard shapes:** one chamfer, never smoothing; cylinders 6–16 sides.
5. **Two worlds on one object:** huge plain Ancient stone, iron and dark bronze, with the Master's small busy bolted steel fixed onto it.

## 2. Palette (Locked families, values in World palette v01)
- **Board:** `reports/board/img/Art - World palette v01.png` (ch 1). It holds the 5 sky states and the 5 families (Ancient, the Master's, enemies, heat and light, ground and weather).
- **One colour, one job** (art-colours, Locked): yellow `#F2B226` = yours; rust red `#6A2E28` = hostile; danger red `#FF3B2E` = the Knocker only; tell orange `#FF7040`; working green `#5ED16A`; damaged = soot + hot cracks `#FF5A2E`; wrecked = slag `#5E4E44`, never black.
- **Sky** (art-palette, Locked): dawn, day, dusk, night, plus deep night (flashlight + enemy lanterns).
- **Value floor** (DECIDED 12-02, director, on the board): nothing the player looks at is darker than **`#383838`** (value 0.22). It was `#404040`; the director lowered it so the raiders can stay as dark as they are.
- **Siphon lanterns amber `#FFB04A`** (DECIDED 12-02, director, on the board). They are never the tell orange `#FF7040`, so a pounce warning never hides in a string of lanterns. The tell orange is the Glowplug's warning and nothing else.

### Value check (sheet row 1)
Every palette colour drawn as a grey bar against the floor line (v02: `#383838`).
- **GAP 7-1: DECIDED (director, 12-02): lower the floor, keep the raiders dark.** The raider body stays **`#6A2E28`** (value 0.23, now over the floor). The recess `#4A2620` (0.18) is still under it, so it is used only in cracks and seams smaller than a hand, never on a face. Art's lift to `#7A3A30` is dropped. The old question, kept for the record: the locked enemy body **`#6A2E28`** and the recess **`#4A2620`** are **below the value floor** as flat albedo. Two ways out:
  - **A (Art recommends):** lift the enemy base to `#7A3A30` (the same hue, just over the floor) and keep `#6A2E28` for worn-in shadow paint only. The Knocker stays `#7A3A2E`.
  - B: allow enemies under the floor as an exception, since they always carry a light.
  The director chose neither: lower the floor instead.

## 3. Materials (sheet row 2)
**Metal order (look rule, 12-03):** Ancient stone and cast iron first, then dark bronze; brass only where hands wear it. Bronze and brass are no longer one family. Picture: `reports/board/img/Art - WB ch1 three materials v03.png`. The bronze values below are new (12-03) and on the ch7 sheet v03.

| Family | Material | Values | Where |
|---|---|---|---|
| Ancient structure | stone + cast iron | `#8A8070`, `#5C5852`, shade `#6E6862` | steps, walls, towers; cut C script |
| Ancient holy / working | dark bronze | `#6E5236`, `#5A4230`, worn `#86673F`; verdigris `#6F8A72` in recesses only | wheels, grates (the Inspection Port), crown, the Lectern body |
| Ancient, touched by hands | brass, only where hands wear it | brass `#B08A48`, worn `#D8A24A` | the Lectern's lever, quadrant and rails, a crank's rubbed edge, the bar shelf top, the tray rims; never a whole part |
| The Master's | bolted steel | `#6B6E78`, hi `#8E9199`, yours `#F2B226`, stencil `#1E1E1E` | every build: plates, bolts, welds, hazard stripes |
| Raiders' | rust + stolen scrap | `#6A2E28`, worn `#8A4A3A`, blued `#4E5A6E`, burnished `#A39784` | hoses, pistons, sacks, lantern glass |
| Land | dust, frost, salt, coolant | dust `#7A6C5A`, frost cap `#D8DCE0`, salt `#ECE8DC`, coolant green `#9FC2A0` | ground, frost crust, salt pans, springs |

**Meeting rules (PROPOSED, ch 2 and ch 3 Art):**
1. Never two families on one part.
2. Steel is **bolted onto** stone, with a yellow/black band at the join; never carved into it.
3. The Master never uses the Ancients' bronze or brass. Raiders never use clean steel or Ancient shapes (until GM GAP 3 decides who the Siphons are).
4. Ancient = huge and plain; the Master's = small, steel and busy.
5. Dark bronze is always darker than the brass, and brass appears only where hands wear it, so the thing you operate is the brightest metal on a face.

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
**DECIDED (director, 12-02 18:08Z, on Art's PS2 card): "sharp".** The game screen stays at full resolution. The PS2 look lives in the **textures and models only**: the route of picture 1 on the test sheet, never a low-resolution screen.
Director's note: *"Yes but the UI has to replicate the pixelate styles of the texture too."*

**Picture:** `reports/board/img/Art - PS2 pixel test v01.png` (2D pass on the Glowplug v06 Eevee render, no GPU). Script: `tools/art2d/draw_ps2_pixel_test_v01.py`. Panel 1 is the chosen route. Panels 2 and 3 (low-res screen, screen colour cut) are not chosen.

**The PS2 rules, all per texture and per model (Locked in §4, restated):**
- Small tiles: 128 px per metre, 1 m base tiles and 4 m detail sheets.
- 16 colours per texture.
- Hard texture pixels: point filter, with no smoothing on textures.
- Chunky lines: any thin detail painted into a texture (cracks, rime, stencils, scratches) is at least 1 texel wide, drawn as clusters, never hairlines.
- Low poly, hard shapes: one chamfer; cylinders 6–16 sides.
- Grime baked per model.
- **No colour cut on the whole screen.** The test (panel 3) shows it bands the glow and turns "yours" yellow brown.

**The UI (director's note; UI's call):** the HUD copies the texture pixels.
- Art suggests UI art is pixel art drawn on the same texel grid as the world (1 UI pixel = 1 texel at the usual camera distance), with hard edges, a small palette and a pixel font.
- The screen itself stays sharp, so the HUD is crisp pixel art, not a blurred low-res layer.

**The Eevee renders and the paint-over:**
- The Eevee renders stay Art's tool for checking shapes, sizes and light, rendered with point-filtered PS2 textures.
- The old AI paint-over (soft, photo-like) is the wrong finish. It stays for idea pictures only, marked "reference".
- **DECIDED (director, 12-03): Codex paint-overs and Codex design rounds are a regular concept step.** Codex works from an existing render or a written brief, with no GPU. Every Codex image that goes to the director gets Art's grade to our palette plus the PS2 pass (small palette, hard pixels, chunky lines) and is labelled **"Codex base + Art pass"**. Raw Codex images are ideas only, never game assets, and every kept one is logged in `reports/Art - source log.md`. The v01 paint-over test (Glowplug, Knocker) showed hard edges and true shapes, but colours off our palette, so the grade is never skipped.

**Board pictures: the PS2 pass, matched to the decision.**
- A final-look or key picture is rendered at full resolution with the PS2 texture set, point texture filtering (Closest) and no texture smoothing.
- There is no screen pixelation step. Each sheet is moved over when it is next touched; nothing is redone now.
- Flat diagrams may keep a pixel-grid style. The World Book samples (size ladder, lights, Burnout) are diagrams, not game shots.

**Glow and small things:**
- Glow is a few soft sprite halos, not modern bloom (fits "bloom on fire and the beam only").
- The Siphon lantern stays small at the iso camera, so a lantern glow sprite is still recommended (ch 5 gap 4).

**Not chosen (kept for the record):** a low-resolution game screen. Art proposed 480 lines, and on 12-03 checked 960 x 540 (an even half of 1080p, one grid with UI's HUD). Both are dropped by the "sharp" decision.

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
| Knocker design A (one giant hammer arm) | `Art - Knocker codex design explore v01.png`, `Art - Knocker A refined v01.png` | 5 | **DECIDED** (director 12-03), Codex base + Art pass |
| Knocker A s1 overlap check (arm vs right leg) | `Art - Knocker A s1 v01.png`, `Art - Knocker A overlap check v01.png` | 5 | s1 v01 = CHANGE (director 12-03); fix PROPOSED, v02 at the next GPU OK |
| Siphon design A (gorilla hunch, stalk lantern) | `Art - Siphon codex design explore v01.png`, `Art - Siphon A refined v01.png` | 5 | **DECIDED** (director 12-03), Codex base + Art pass |
| Glowplug design A (low wolf, fins on the spine) | `Art - Glowplug codex design explore v01.png`, `Art - Glowplug A refined v01.png` | 5 | **DECIDED** (director 12-03), Codex base + Art pass |
| Seizer design B (crab, arms raised) | `Art - Seizer codex design explore v01.png` | 5 | **DECIDED** (director 12-03); fight = parts |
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
6. ~~PS2 pixel look (§4b)~~ DECIDED 12-02: sharp screen; PS2 look in textures and models only. The HUD copying the texture pixels is UI's to design.
