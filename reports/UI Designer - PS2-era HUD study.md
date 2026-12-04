# PS2-era HUDs, and H2 worn steel at PS2 resolution (study + card revise 2)
**UI Designer**, 2026-12-03. For the director's note on card of-ui-hud-hand (revise, worn picked): *"I means the art direction is also pixelate ps2 style graphic. So this UI seem to high resolution too. Can you research ps2 style Ui ?"*
**Picture:** `reports/board/img/UI Designer - H2 PS2 resolution card.png`, plus the two frames at 1080p:
- `UI Designer - H2 PS2 P1 640x448 at 1080p.png`
- `UI Designer - H2 PS2 P2 960x540 at 1080p.png`

They're made by `tools/ui-mockups/wbps2.py` with PIL, pixel by pixel. There were no downloads; it uses only the approved fonts in `fonts/`.
**Sources:** three web searches, plus common knowledge of the games, marked "(memory)". The searches found little that is PS2-specific about HUDs, so the hard rules below come from TV-output facts, not from any one game.

## 1. What a PS2 HUD had to live with
- **The frame was 640 × 448 (NTSC)** or 640 × 512 (PAL) (ScummVM PS2 backend). Most games sent it out as **480i**: two fields of about 240 lines each, swapping (libretro / gametechwiki notes). Early PS2 games were known for flicker.
- **Interlace flicker:**
  - A 1-pixel horizontal line lives in only one field, so it flickers.
  - Hard bright-on-dark edges flicker most. A GDC 2001 talk on TV colour said to avoid sudden bright/dark changes.
  - A console UI guide said to avoid thin straight lines in bright-against-dark colours, and to test every font on a real TV.
  - The rule we take from this: **nothing thinner than 2 px, and no bright 1-px rules on dark.**
- **Overscan:** TVs cut the edges, so platforms asked for a safe area. Xbox used the middle 85 %; the PS2 rule was similar but isn't published in our sources. We run on monitors with no overscan, so HUD v1's 40 px margins (at 1080p) stay.
- **Fonts were bitmaps:** a texture atlas, each letter drawn as a small sprite (the PS2 Linux font tutorial). Fixed sizes, hand-cleaned pixels, and often a dark fringe or shadow so letters read over any scene.
- **Few colours, and dithering:** HUD art was often 4-bit or 8-bit palette textures to save the small video memory. Soft shading was faked with dither or with a few hand-placed tones. (memory)

## 2. How the well-known games kept it readable (memory, plus the sources where noted)
- **Less HUD:** Silent Hill 2 and Resident Evil 2/4 show little or nothing during play, so the character's body and the world carry state (bit-tech, Giant Bomb "No HUD"). This is the same as our ch 9 rule: the world shows it first.
- **Ornate but chunky:**
  - RE4's health and ammo sit in one round "watch" gauge (TheGamer).
  - God of War and Jak/Ratchet framed bars and counters in thick bevelled plates with heavy outlines.
  - Few elements, all large, at fixed corners. (memory)
- **Big type with a hard shadow or outline:** PS2 HUD text is large for the frame (about 14-20 px tall at 448), and bold, with a 1-2 px dark drop shadow or outline. (memory)
- **Material without noise:** frames look like metal or stone through 2-4 flat tones, a bevel highlight and a few rivets or chips. Photo texture is rare at HUD scale, because it turns to mush at 448 lines. (memory)

**What this means for H2 worn:** the worn look survives at PS2 resolution, but only as **a few flat tones + ordered dither + pixel chips + pixel rivets**. That is what the picture does.

## 3. The redo: H2 worn at the low grid
Rules used for both options:
- No anti-aliasing anywhere.
- **One 16-colour HUD palette:** ink, shadow, three paint tones, edge light, steel lo/hi, bone, dim bone, brass, dim brass, white-heat, cold, rust and danger red. These are our locked colours plus their dark and light steps.
- **Wear:**
  - ordered (Bayer 4 × 4) dither between three paint tones for the mottle;
  - a 1-px bevel and an ink outline;
  - bare-steel and rust pixel chips on the edges only;
  - a few 1-px scratches;
  - 2 × 2 px rivets.
- **Text** has a 1-px hard dark shadow. **Lines and arcs are at least 2 px** (the gauge arc is 4 px).
- **Locked layout and colours, mapped from 1080p by height:**
  - the hotbar stays A flat steel (no wear);
  - wear never touches numbers, bars, key letters or hints;
  - the RevGauge keeps the Lab look.
- **The scene** is Art's PS2 calib v4 in-game frame, resampled to the same grid, so the HUD sits on a PS2-style picture.

| | **P1: 640 × 448** | **P2: 960 × 540 (pick)** |
|---|---|---|
| What it is | The true PS2 frame | Half of 1080p: the same chunky pixels, a bit more of them |
| On a 1080p screen | x2.41: uneven pixels that shimmer when the camera moves, or x2 with black bars | **x2, every pixel even**; x4 on 4K, x1.33 on 720p |
| Smallest label | 11 px stencil: just holds, and "ORE" starts to break | 13 px stencil: clean |
| Numbers | 13-18 px bold | 16-21 px bold |
| Feel | Most authentic and chunkiest | Reads as PS2 next to the scene, and reads clearly in a fight |

**Pick: P2 (960 × 540).** It keeps every PS2 rule (bitmap text, palette, dither, chunky plates) but scales evenly on the screens players have. P1 is right only if the whole game renders at 448 lines (Art, Coder 1). If the 3D renders at full resolution with pixelated textures, a 448 HUD would look **lower-res than the world**.
**Open for Art + Coder 1:** what does the 3D render at? The HUD grid should match the world's pixel size, or be one step finer. If the game picks a low render target, the HUD uses that same grid.

**Update 2026-12-03 (director, Art's PS2 card "sharp"):** the screen stays at full resolution; only textures and models are PS2. So P1 (448) no longer fits, and P2 (a 960 × 540 grid shown x2) does.
**Pixel size vs texel size:** one HUD pixel (2 × 2 screen px at 1080p) should be about the size of one texture texel on a mid-distance object in the usual camera views. Art should measure the texel size on screen at that distance. If it's nearer 3 px, the HUD moves to a 640 × 360 grid (x3), still a whole-number scale.

## 4. Big Shoulders Stencil at PS2 size
Tested at 8-20 px with no anti-aliasing (scratch test, in the picture's tray plates):
- **Below 11 px it fails:** the stencil gaps close up and letters break ("ORE" reads "IIRE").
- **11-12 px just holds** (P1).
- **13 px and up reads cleanly** (P2).

The font still fits, used as stencil **labels only** (FUEL / ORE / BARS / CARRY). Numbers and sentences stay Barlow Condensed Bold/SemiBold, which also read from 11 px up. "until cold" goes back to Barlow lowercase: the stencil is too wide for the gauge at this size.

**A bitmap version, PROPOSED:** bake our own pixel font from the downloaded OFL file. That's no new download. Make two fixed sizes, 13 px (labels) and 26 px (L0 at 2 × 13), each hand-cleaned in a pixel editor so every stencil gap is one clean pixel.
- The OFL allows modified versions, and this font lists **no Reserved Font Name**.
- Still, name the baked one clearly (e.g. "GEM Stencil Pixel 13"), keep `OFL.txt` with it, and log it in `fonts/Fonts - licence log.md`.
- The same bake works for Barlow (13 / 16 / 21 px) and Big Shoulders Display (L0).
- In Unity, use a bitmap/point-filtered TMP atlas or a custom font asset, with no SDF smoothing.

## 5. Open
1. P1 or P2 (pick P2).
2. Yes/no to baking our own pixel cuts of the three fonts (no download; OFL kept).
3. Art + Coder 1: the 3D render resolution, so the HUD grid matches the world.

Sources:
- [ScummVM PS2 backend, Gs2dScreen.cpp (640 × 448 NTSC / 512 PAL)](https://sources.debian.org/src/scummvm/1.4.1-1/backends/platform/ps2/Gs2dScreen.cpp)
- [Emulation General wiki: Interlaced](https://emulation.gametechwiki.com/index.php/Interlaced)
- [libretro blog (PS2 480i output, flicker)](https://www.libretro.com/?p=50686)
- [Game Developer: GDC 2001, "What happened to my colors"](https://www.gamedeveloper.com/art/gdc-2001-what-happend-to-my-colors-)
- [Game Developer: Cross-platform user interface development (safe area, thin lines, test fonts on a TV)](https://gamedeveloper.com/design/cross-platform-user-interface-development)
- [PS2 Linux Programming: bitmap font](https://ps2-edu.tensioncore.com/font/font.html)
- [bit-tech: Thoughts on HUD design](https://bit-tech.net/blogs/gaming/pc/thoughts-on-huds/1)
- [Giant Bomb: No HUD](https://giantbomb.com/wiki/Concepts/No_HUD)
- [TheGamer: games with stylish UIs (RE4)](https://www.thegamer.com/games-with-stylish-great-user-interfaces-ui-hud-menus/)
