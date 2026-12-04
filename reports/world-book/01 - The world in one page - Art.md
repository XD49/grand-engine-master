# World Book 1: The world in one page (Art layer)
**Art:** Office Art Director, 2026-12-02, v0. Goes with GM's `01 - The world in one page.md` (GM leads). Tags as in that chapter: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.
Pictures so far: **key image v01** `board/img/Art - Ch1 key image v01.png` (DRAFT, AI paint-over = reference only) and **world palette v01** `board/img/Art - World palette v01.png`.

---

## 1. Locked: the look rules this page stands on
| Rule | Decision | Locked by |
|---|---|---|
| Era | PS2 look, not PS1; concept art not too high-res; textures **not too real** | 12-01 (director), art-ps2-calib |
| Texture method | Level B, simple real, lightly painted; **photo-sourced**, the model's missing detail painted in, low res; grime follows water flow and the architecture | 12-01 art-ps2-calib, art-ps2-try |
| Engine look | Full set at "between" grime (tex v17) **is** the engine's PS2 look | 12-02 art-ps2-fullset |
| Density | Stage 1 = 64 px/m, 2 verts/m; stage 2 = 128 px/m, 3 verts/m (creatures 4) | 12-01 art-density |
| Sky | Palette v2: 4 sky states + a 5th, **deep night** (flashlight, enemy lanterns) | 12-01 art-palette |
| Land | **A cold world**, a cold desert on purpose; what makes it worth exploring is still open | 12-01 gm-environment, art-first-look |
| Heat | **Frost = heat, radial** from the engine, south fan first; soft noisy edge with the mid tone **on** the build line | 12-02 heat = build area, art-frozen-ground v04, frost-edge |
| Ground near the engine | B1 crystal crust + a bit of B3 frost crown; O1 blob ore patches | 12-02 art-frost-crust-r3, art-frost-r4 |
| Culture | A Bore temples + B Gear liturgy + C Firing-order script | 12-01 art-culture |
| Engine shape | Pyramid (P1 direction), starts as a ruin and rebuilds; grey box v07c approved | 12-01 eng-throne-pyramid; 12-02 ld-greybox-v07 |
| Raid weather | The Blow-by = **A, one dense dark rolling bank** | 12-02 art-blowby-look |
| Light | Engine fire only **inside** the engine (mouths, pit, stacks); "glow from below" was turned down | 12-01 eng-throne-surround |

## 2. The world in one picture (PROPOSED key image)
One frame that the whole book opens on. GM's brief, made concrete:

- **Where:** Home at dusk, from the south-west, about 60 m out and 12 m up. That's high enough to read the warm circle as a shape on the ground.
- **Centre:** the Grand Engine as the stepped **pyramid** (grey box v07c shape), **mostly ruin**. One face (south) is lit and working, and the other three are cold and frost-capped. This shows "it rebuilds side by side" in one picture.
- **Fire:** only in the south face's mouths, the Pulpit's Inspection Port and the stacks. Never a pool of light on the ground.
- **The ground tells the rule:**
  - a **south fan** of thawed dust (warm ring) with the soft frost edge on the build line;
  - crystal crust beyond it;
  - blob ore patches, one ring-0 patch inside the warm fan (locked "reach some ore in the beginning").
- **Horizon:**
  - **the Cold Smoke** as a low brown-black wall all round (smoke band `#6B5A4A`);
  - one tall dark shape inside it, the **God Engine's shadow** (R1, locked);
  - no sun disc in the smoke.
- **People:** the Master as a small figure on the Pulpit stair, for scale (1.8 m against a 13 m crest).
- **Method (locked mix, art-concept):** method 2, paint over our own grey-box render (v07c + an O1 ore patch + a frost mask), then ComfyUI SDXL + ControlNet depth at PS2 level B. It's a reference painting, not a game frame.
- **Size:** 1600 × 900 for the book, plus a 1000 px card crop.

## 3. Palette for the whole world (PROPOSED: gathers locked values in one table)
| Group | Swatches | Source |
|---|---|---|
| Ground, Home (warm) | dust `#7A6C5A`, sand `#9E8F73`, rock `#5F5A54` | Style Guide v0 (locked palette) |
| Ground, frozen | frost crust over dust; frost white kept **≤ `#D8DCE0`** so the night stays darker than the frost (PROPOSED) | frost v04 look |
| Sky | dawn / day / dusk / night / deep night, top and horizon pairs | palette v2 (locked) |
| The Cold Smoke | smoke band `#6B5A4A`; fog per sky state | palette v2 |
| Heat (emissive) | ember `#FF7A26`, white heat `#FFD98A`, top blue `#73B3FF` | Style Guide v0 |
| Ancient metals | stone `#8A8070`, cast iron `#5C5852`, bronze `#A57A3E` (dark `#7A5A30`, worn `#C99A52`, from the Inspection Port game model s0; always darker than the lever box brass), aged brass `#B08A48`, burnished brass `#D8A24A` | stone/iron/aged brass are PROPOSED (`Art - Offering Table v02.png`); bronze = `Art - Inspection Port game model s0.md`; brass `#D8A24A` is Style Guide |
| The Master's work | steel `#6B6E78`, hi `#8E9199`, lo `#4C4F57`; "yours" signal yellow `#F2B226` | Style Guide v0, grey-box colour plan |
| Enemies | rust red `#6A2E28` (Knocker `#7A3A2E`), tell orange `#FF7040`, danger red `#FF3B2E` (Knocker only) | grey-box colour plan (locked) |
| Never | albedo darker than `#404040` on anything the player looks at | Style Guide v0 |

## 4. Materials: three families that never mix (chapter 1, truth 3, in paint)
| Family | Materials | Shapes and marks | Wear (PS2 method) |
|---|---|---|---|
| **Ancient** (the god, temples, the engine) | cut stone, cast iron, bronze, aged brass | circles, plus signs, tick rings, the 1-3-4-2 dot script; heavy, symmetric | water-flow grime from every ledge and spout; brass polished only where hands rub; verdigris in recesses |
| **The Master's** (factory, belts, drills, walls) | bolted steel plate, welds | boxes, bolts, plain stencils, **no script** | oil and soot at joints; scratches on edges you touch; never rust-red (red belongs to enemies) |
| **Enemies** (Siphon, Glowplug, Knocker) | scrap: rusted sheet, cable, stolen parts | spikes, asymmetry, one light each | rust red base; the only lights are lanterns and the tell |

**PROPOSED rule:** brass belongs to the Ancients alone. The Master's machines never get brass trim, so the eye reads "old god" vs "my machine" at once. Brass is held darker than "yours" yellow (see the Offering Table v02 check strip).

## 5. Sheets this chapter needs (plan)
| # | Sheet | Method | GPU? | Status |
|---|---|---|---|---|
| 1-A | Key image (§2) | grey-box render + ComfyUI paint-over | **yes** | **v01 done** 2026-12-02 (DRAFT; breaks listed on the sheet: glow from the stair not the mouths, figure not yellow) |
| 1-B | World palette board (§3) as swatches + 5 sky thumbnails | 2D (Python/PIL) | no | **v01 done** 2026-12-02 |
| 1-C | Three material families (§4) side by side: one Ancient, one Master, one enemy piece at the same camera | Eevee | **yes** | script to write first |
| 1-D | Region strip v04: v03 relabelled (Cold Smoke) with the pyramid in panel 1 | paint-over | **yes** | after 1-A |

## 6. GAPS (listed, not fixed)
1. **Old pictures with retired names or shapes.** Don't use these in the book as they are. **12-03: names fixed in relabelled copies** (2D text fixes, `tools/art2d/relabel_old_pictures_v01.py`; originals kept); shapes inside renders still need a GPU paint-over:
   - `board/img/Mechanist - world cross-section.png`: says **"the Waking Engine"** and "each arm you wake"; the engine is a box, not the pyramid. **Fixed:** `Art - world cross-section relabelled v01.png` (the Grand Engine, each face you open, the box redrawn as a small stepped pyramid).
   - `board/img/Mechanist - lore timeline.png`, `Mechanist - lore region map.png`: "Waking Engine", "Grand Ignition" (GM's gap 1). **Fixed:** `Art - lore timeline relabelled v01.png`, `Art - lore region map relabelled v01.png` (the Grand Engine, the Great Burnout, the Cold Smoke).
   - `board/img/Art - first look v03 region strip.png`: panel 5 says **"The Last Exhaust"** (now the Cold Smoke); panel 1 shows the old relic engine, not the pyramid. **Name fixed:** `Art - first look v03 region strip relabelled v01.png`. **Panel 1: needs GPU** (sheet 1-D, region strip v04).
   - `board/img/Art - first look v03 Home dusk and stalled.png`, `... v02 Home dusk and stalled.png`: the old relic engine shape (round drums, big wheels), not the pyramid. No retired words. **Needs GPU** (a new paint-over on the pyramid); not run.
   - `board/img/Art - Glowplug v0.png`: labels the player **"Driver"**; shows a 4 m leap (locked: pounce from up to 10 m). **Fixed:** `Art - Glowplug v0 relabelled v01.png` (the Master; the 4 m leap marked as the grey box's, locked now up to 10 m).
2. **"What makes the world interesting to explore?"** (12-01 art-first-look) is still unanswered. The key image shows Home only. Chapter 4 (Places) must answer it with the GM.
3. **Land before/after** (lush, water, utopia at the end) is **parked** by the working plan, so the book shows only the cold "before".
4. **Deep night vs frost.** Bright frost can out-shine a dark night sky. The PROPOSED cap in §3 needs a check in a night render.

## 7. Notes for the other layers
- **Sound:** the key image is silent-looking on purpose (still air at Home, smoke wall far off). If Sound wants a visible cue for the "engine never silent" rule, Art can add a heat shimmer over the south mouths only.
- **UI:** none of these colours is a UI colour except "yours" yellow and danger red. The UI keeps its instrument brass on the Style Guide's `#D8A24A`.
