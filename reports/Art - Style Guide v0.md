# Art - Style Guide v0 (Art Director, 2026-12-01)

Draft for the director. Everything here is a proposal until the director says yes. Choices are given as options with a recommendation.

Contents: 1 Look · 2 Palette · 3 Forged steel · 4 Engine-God culture (options) · 5 Density budgets · 6 Staged workflow, naming, LODs · 7 `PH_` list · 8 Audit of what exists · 9 Decisions needed

---

## 1. The look in one line

**PS2 / Half-Life 1: few polygons, small realistic textures, sharp pixels, honest light.** The shapes read from far away (Factorio-style top view) and the textures give "real old steel" up close (third person, burn view).

Rules:
- **Nothing looks clean or new.** The director, 2026-12-23: "Currently everything looks too clean. That is all I ask." This is the bar for every asset and for the HUD. Dirt, rust, chips and frost each need a cause, and grime belongs from stage 1, not only stage 2.
- **Low poly, hard shapes.** Bevel by one chamfer, never by smoothing. Flat shading or hard-edge normals; smooth only on round things (pipes, flywheels).
- **Round things are polygons.** Cylinders 6–16 sides depending on size (see section 5). Never Unity's built-in sphere (515 verts) or capsule (550 verts) in final art.
- **Small realistic textures.** 128 × 128 px tiles (256 px atlas for characters), photo-like detail (hammer marks, scratches, grime), not hand-painted cartoon and not pixel art.
- **Sharp pixels.** Point (nearest) filtering, with mipmaps on so far textures don't shimmer. No anisotropic blur look.
- **PBR, but simple.** Albedo + normal + roughness per material. Metallic stays below 1 (0.5–0.8) so steel never mirrors a dark sky and turns black.
- **Light:** one warm key (the sun or the fire) and one cool fill, soft fog for depth. Post: light bloom on fire and beam only, mild tonemapping, a subtle vignette in the burn view. No film grain, no chromatic aberration, no PS1 vertex wobble (that is PS1, not PS2).
- **Fire is the colour.** The world is greys, umbers and steel; the bright colours belong to fire, ore, the beam and enemy eyes. That way the player's eye always goes to what matters.

## 2. Palette (sRGB hex, albedo values before lighting)

| Group | Token | Hex | Use |
|---|---|---|---|
| Steel | `steel` | `#6B6E78` | Forged steel base (current game steel 0.42/0.43/0.47 matches) |
| | `steel_hi` | `#8E9199` | Worn edges, machined faces |
| | `steel_lo` | `#4C4F57` | Recesses, undersides. **Darkest steel allowed** |
| | `blued` | `#4E5A6E` | Heat-blued parts (exhausts, stacks near the lip) |
| | `burnished` | `#A39784` | Polished wear on levers, rails, handles |
| Ground | `dust` | `#7A6C5A` | Main ground |
| | `sand` | `#9E8F73` | Paths, light patches |
| | `rock` | `#5F5A54` | Rocks, cliffs |
| Heat (emissive) | `ember` | `#FF7A26` | Flames tier 0–1, cut faces in x-ray |
| | `white_heat` | `#FFD98A` | Flame cores, beam core |
| | `top_blue` | `#73B3FF` | Top fire tier, the beam's outer glow |
| Enemies | `gleaner` | `#6A2E28` | Gleaner hide (lift from today's `#3D2121`) |
| | `eye` | `#F2F0E6` | Eyes/lanterns (emissive) |
| UI / instruments | `brass` | `#D8A24A` | Dial rims, needles |
| | `bone` | `#E6DDC8` | Dial faces, labels |
| Sky / fog | `haze` | `#3A3F46` | Background and fog colour (lift from today's near-black `#14171A`) |

**Never near-black rule:** no albedo darker than value 0.25 (`#404040`) on anything the player looks at. The only exceptions are bore liners and holes, which may go to 0.16. Black is only allowed as "unlit" for an emissive that is switched off.

## 3. Forged steel (the main material)

The relic is ancient, unbreakable, irreproducible old steel. Four finishes already exist as 128 px textures in `ArtSource/_RelicV8/tex` (gunmetal, hammered, blued, burnished). Proposal for how they are used:

| Finish | Where | Albedo | Rough | Metal |
|---|---|---|---|---|
| Hammered (main) | Big casings, blocks, decks | `steel` with hammer dimples in the normal map | 0.55 | 0.6 |
| Gunmetal | Machined parts: cranks, pistons, rods, flywheel faces | `steel_hi` | 0.35 | 0.75 |
| Blued | Hot parts: stacks, headers near the stack lip | `blued` | 0.4 | 0.7 |
| Burnished | Touched parts: levers, rails, steps, grips | `burnished` | 0.3 | 0.8 |
| Section hatch | The x-ray cut face | `ember` hatching, emissive | 0.8 | 0 |

Ageing on top (later, stage 2): grime in crevices (darkens no lower than `steel_lo`), soot above stacks, faint rust only on things the player built, never on the relic (the relic doesn't rust; that is the point of it).

## 4. Engine-God culture: how it looks (options)

Everything the ancient civilisation made is shaped by engine parts, the way real temples are shaped by trees or mountains. The relic's plus shape (four arms around the beam pit) is the holy sign.

- **A. Bore temples.** Buildings are cylinders: round towers like bores, domed tops like piston crowns, colonnades of crank-throws. Inside, a round shaft goes down. Strong silhouette from the top view.
- **B. Gear liturgy.** Circles and teeth: gear-toothed halos, rotary seals carved as doors, ring-shaped plazas that look like flywheels from above.
- **C. Firing-order script.** Writing and symbols are timing marks: dots and notches in the order 1-3-4-2, tick rings like dial faces, four-panel glyphs for the four strokes (intake, squeeze, fire, breathe). Cheap to make (decals on any surface), and it gives UI icons for free.
- **D. Exhaust cathedrals.** Tall soot-black-but-not-black stacks as spires, velocity-stack trumpets as bells, header pipes as flying buttresses. Dramatic on the skyline; heavier to model.

**Recommendation: A for buildings + C for symbols and carvings.** A reads clearly at Factorio distance; C costs almost nothing, ties the lore to the HUD (rev dial ticks = holy script), and suits the 128 px texture budget because marks are big and simple. B and D can return as one-off landmarks.

The plus sign, the 1-3-4-2 dot row and the four-stroke glyph are the three core symbols. Shape language: circles and plus signs = Engine God (holy, old). Boxes and bolted plates = the player's own builds (new, crude). Spikes and asymmetry = enemies.

## 5. Density budgets

Budgets are per metre, never per object, so a big creature or building gets more pixels and vertices in total and everything looks equally detailed.

### 5.1 How the camera sees the world (why these numbers)

Screen pixels per metre at 1080p, from today's camera code (`IsoCamera.cs`):

| View | Camera | Screen px per metre |
|---|---|---|
| Factory, zoomed out | ortho size 10 | ~54 |
| Factory, zoomed in | ortho size 6.8 | ~80 |
| Third person | 60° FOV, 3.8 m back | ~250 at the player |
| Aiming | 42° FOV, 2.2 m back | ~650 at the player |
| Burn view | 14 mm lens, the relic arm | 100–400 depending on depth |

For a PS2 feel a texel should cover **about 1–3 screen pixels** in the main views: visible, chunky, but not blurry blobs. In the factory view, 64 px/m is almost 1:1. In third person, 128 px/m gives about 2 screen pixels per texel: the PS2 look.

### 5.2 Texel density (texture pixels per metre)

**THE RULE, decided by the director, 2026-12-23: "64 for buildings and large areas, 128 for small props."**

| What | Texels per metre | Example |
|---|---|---|
| Buildings and large areas (walls, floors, hulls, ground) | **64 px/m** | 128 px covers 2 m |
| Small props (crates, lockers, tools, things he picks up) | **128 px/m** | 128 px covers 1 m |

- This is the finished number. It replaces the 2026-12-01 line (64 at stage 1, 128 at stage 2, for everything). A building does not go up to 128 at stage 2.
- Wall pieces stay fitted to the 1 m build grid. See `reports/art/art-mm-4/ART-MM-4.md`.
- Not decided: characters, enemies and other creatures, and where "small" ends.
**Open question for the director, NOT decided:** should 64 also be the rule for other buildings and props, or stay a wall rule?

| Stage | Texels per metre | Texture | What it means |
|---|---|---|---|
| **Stage 0, core** | none (flat colour from the palette). Optional 16 px/m checker to check the UV scale | none | Only the mechanic is being tested |
| **Stage 1** | the rule above | 128 px tileable materials (one tile = 2 m on buildings, 1 m on small props) | Readable material: steel looks like steel from the factory view |
| **Stage 2** | the rule above, no change | 256 px character atlases, 128 px trim sheets | Close-up quality for third person and the burn view |

Things held in the hand count as small props. Things the player never gets near (far cliffs, sky props) can stay at 32 px/m.

Comparisons (sources in section 10):
- **Half-Life 1 (1998):** 1 unit ≈ 1 inch (39.37 units per metre), default texture scale puts 1 texel on 1 unit, so the world is about **39 px/m**. A 128 px wall texture covers about 3.2 m.
- **PS2 era (2000–2006):** the Graphics Synthesizer has 4 MB of eDRAM for the framebuffer, Z-buffer and textures together, so textures were small and 4/8-bit palettised. Shadow of the Colossus used mostly 256² tiling textures for terrain and mostly **128²** (some 64²) for the colossi, using *more* textures rather than bigger ones.
- **Half-Life 2 (2004):** 512² textures over 128 units at 52.5 units per metre, so about **210 px/m**. That is the step past the look we want.
- **Modern games:** no formal standard. Common examples are 1024 px/m for first person, 512 px/m for third person and 256 px/m or less for top-down.

So 64 px/m sits just above Half-Life 1, and 128 px/m is PS2 territory, still well under Half-Life 2. Our 128 px tiles match the texture sizes Shadow of the Colossus actually used.

### 5.3 Vertex density (vertices per metre)

"Vertices per metre" is measured **along curves**: how far apart vertices are around a pipe, a flywheel or a creature's limb. Flat faces don't need vertices, so a big flat wall costs nothing extra; a big round thing gets more sides than a small one, so roundness looks the same at any size.

| Stage | Max spacing on curves | Sides for a cylinder (rule) | Average density check `√(verts ÷ area m²)` |
|---|---|---|---|
| **Stage 0** | 1 vertex per metre | circumference × 1, at least 6, at most 12 | ≤ 1.5 |
| **Stage 1** | 2 per metre | circumference × 2, at least 6, at most 16 | ≤ 3 |
| **Stage 2** | 3 per metre (characters and creatures: 4) | circumference × 3, at least 8, at most 32 | ≤ 5 (characters ≤ 15) |

Examples at stage 2: a 0.3 m pipe (circ. 1.9 m) → 8 sides. A 1 m tank → 10 sides. A 4 m flywheel (circ. 12.6 m) → 32 sides (capped). A player arm → 8 sides (the floor).

The average check is a quick audit number: total vertices divided by surface area, square-rooted. Small things are allowed above it because of the "at least 6/8 sides" floor; anything big that goes over it is too dense.

Comparisons (sources in section 10). No published guide gives polygons per metre; every studio set budgets per asset or per frame. So our per-metre numbers are derived from these real counts:
- **PS2 heroes:** Kratos (God of War II) 5,700 polygons, Silent Hill 2 characters about 6,000, Snake (MGS2) over 4,000. Half-Life 1 caps a model part at 4,080 triangles; community player models are often held to 1,500.
- **PS2 giants:** Shadow of the Colossus colossi are about 6,000–21,000 triangles each (Valus 19,144, Argus 21,256), so 3–4 times a hero while being many times bigger. **Big things got more polygons in total, but fewer per metre.**
- **Our targets at stage 2:** player **1,500–3,000 tris** (below PS2 heroes, above HL1), swarm enemies **500–1,500 tris** (dozens on screen at once), big creatures and bosses **up to 3–4× the player**. The curve rule above gives about this: thin limbs hit the "at least 8 sides" floor, and the 32-side cap keeps giants from growing without limit, like the colossi.
- **Today's relic arm** (director's model, exported): about 8,800 verts / 17,500 tris on 1,635 m², average density 2.3 → **stage 1–2 already**, and in the same range as a colossus, which is right for the hero piece.

### 5.4 Frame sanity

Whole visible scene target: ≤ 300k triangles and ≤ 300 draw calls at 1080p on a mid PC. The density rules keep us far below this; the check matters for the swarm fights (many enemies at once), where creatures must have LODs (section 6).

## 6. Staged workflow, naming and LODs

### 6.1 Stages

1. **Stage 0, core** (the mechanic). Size on the 1 m grid, collision, moving parts with their pivots, where the player stands and what they touch. Flat palette colours. Built in Blender (or code primitives while it's a quick test). This file is also the director's guide if they want to model the piece themself.
2. **Stage 1** only after stage 0 works in the game: more vertices up to stage-1 density, UVs at the texel rule in 5.2, stage-1 materials.
3. **Stage 2** only after stage 1 works: stage-2 vertex density, trim and more grime. Texel density stays at the rule in 5.2.
4. **Final** when the director touches it up or approves it. Only then does the `PH_` prefix go.

Pivots and names never change between stages, so code keeps working. Each stage is a new file; nothing is overwritten.

### 6.2 File and version naming

```
ArtSource/<Category>/<Asset>/
    PH_<Asset>_s0_v01.blend      stage 0, first version
    PH_<Asset>_s0_v02.blend      a fix: new version, the old one stays
    PH_<Asset>_s1_v01.blend      stage 1
    <Asset>_final_v01.blend      after director approval (PH_ dropped)
    renders/<Asset>_s1_v01_*.png check renders
    tex/T_<Material>_<map>_<px>.png   e.g. T_ForgedSteel_albedo_128.png
```

- Categories: `Relic`, `Buildings`, `Characters`, `Creatures`, `Props`, `Culture`, `FX`, `UI`.
- Maps: `albedo`, `normal`, `rough`, `emit`, `mask`.
- Materials in Unity: `M_<Material>` (e.g. `M_ForgedSteel_Hammered`).
- Blender's `.blend1` backups are not versions; they may be deleted.
- The director's files keep the director's names. The relic stays exactly as the rigging guide says (`Resources/Relic/RelicArm_<side>.fbx`); the art team never edits `ArtSource/_RelicReference/`.

### 6.3 Unity side

```
GrandEngine/Assets/_Game/Art/<Category>/<Asset>/
    <Asset>_LOD0.fbx   current stage
    <Asset>_LOD1.fbx   the stage before (reused as the lower LOD)
    <Asset>_LOD2.fbx   stage 0
```

**The stage chain is the LOD chain.** Because every stage is kept, the previous stage becomes the next LOD for free: a stage-2 asset ships with its stage-1 mesh as LOD1 and its stage-0 mesh as LOD2. Suggested LODGroup switches: LOD0 above 25% screen height, LOD1 above 8%, LOD2 below that, cull under 1% (only for small props and swarm creatures). The factory view mostly shows LOD1.

### 6.4 Version log

Each asset folder gets a one-line-per-version `log.md`: version, date, stage, verts, tris, area, density, texel density, who, what changed. The audit numbers come from a Blender script (to be added as `tools/blender/art_audit.py`; the version used for this report is a throwaway in the session scratchpad).

## 7. `PH_` placeholder list

Everything in the game today is a placeholder. Stage = where it stands on the scale above.

| PH name | What | Built from | Stage now |
|---|---|---|---|
| PH_Engineer | Player | Unity capsule, sphere, cubes (`Engineer.cs`) | pre-0 (code primitives) |
| PH_DropPod | Player drop pod and pod base | capsule, cylinder, boxes (`Fight.cs`, `Engineer.cs`) | pre-0 |
| PH_Siphon (was PH_Gleaner) | Enemy, swarmer | in game: code primitives (`Gleaner.cs`); stage 0 model ready in `ArtSource/Creatures/Siphon/` | pre-0 in game, s0 ready |
| PH_Knocker (was PH_GleanerBrute) | Enemy, tank | in game: cubes (`Gleaner.cs`); stage 0 model ready in `ArtSource/Creatures/Knocker/` | pre-0 in game, s0 ready |
| PH_Drill, PH_BigDrill | Mining drill (2×2, 3×3) | in game: boxes, cylinder head (`Deposit.cs`); stage 0 ready in `ArtSource/Buildings/Drill/`, `BigDrill/` | pre-0 in game, s0 ready |
| PH_Smelter, PH_Forge | Machines | in game: boxes (`Deposit.cs`); Smelter stage 0 ready in `ArtSource/Buildings/Smelter/` | pre-0 in game, Smelter s0 ready |
| PH_Assembler, PH_Lab | Machines | boxes (`Assembler.cs`, `Lab.cs`) | pre-0 |
| PH_Belt, PH_Splitter, PH_Crossing, PH_Inserter | Logistics | boxes (`Deposit.cs`, `Machines2.cs`); Belt and Inserter stage 0 ready in `ArtSource/Buildings/{Belt,Inserter}/` | pre-0 in game, Belt + Inserter s0 ready |
| PH_Rack, PH_ComboArm, PH_Chest | Storage and combo | boxes (`Machines2.cs`) | pre-0 |
| PH_Wall | Defence wall | in game: boxes (`Fight.cs`); stage 0 ready in `ArtSource/Buildings/Wall/` | pre-0 in game, s0 ready |
| PH_OreDeposit, PH_OreItem | Ore patches and carried items | random cubes (`Deposit.cs`) | pre-0 |
| PH_PowerPole | Power | `Power.cs` primitives | pre-0 |
| PH_LeverBox | Burn controls at each arm | boxes, sphere knob (`RelicBuild.cs`) | pre-0, mechanic proven, ready for stage 0 model |
| PH_RelicSteel | Relic materials | flat colour `0.42/0.43/0.47` in `RelicRig.cs` | stage 0 (texel); 128 px textures exist but aren't used |
| PH_SectionCut | X-ray cut colours | `Section.shader` | stage 0 |
| PH_FX_Fire, PH_FX_Sparks, PH_FX_Smoke | Stack fire, sparks, puffs | primitives (`Combo.cs`) + director's FlameMesh | pre-0 |
| PH_FX_Beam, PH_FX_Blast | Ship beam and explosion | `EngineCore.cs` Blast | pre-0 |
| PH_FX_Strike, PH_FX_Tracer, PH_FX_Surge | Fight FX | `Fight.cs`, `StrikeCall.cs`, `Surges.cs` | pre-0 |
| PH_Ground | Ground and grid | 2×2 px texture (`Bootstrap.cs`, `Grid.cs`) | pre-0 |
| PH_UI_BurnDial and all HUD | Rev dial, shift lights, windows | code-drawn (`Hud*.cs`) | pre-0 |
| PH_Icons | Tech and item icons | none yet | missing |

Not placeholders (director's own): the relic arm meshes, the Flame meshes and the "Camera ref" pose.

## 8. Audit of what exists

Measured with Blender 5.1 (read-only, nothing saved). Density = `√(verts ÷ surface m²)`. Texel density: no asset in the game has UV-mapped textures yet.

| Asset | Where | Stage | Verts / tris | Density (v/m) | Texels/m | Notes |
|---|---|---|---|---|---|---|
| Relic arm S (director) | `Resources/Relic/RelicArm_S.fbx` | hero, stage 1–2 | 8,766 / 17,472 | 2.3 avg (pipes 3.2, block 0.5) | none (flat steel) | On budget. Pipes are 92% of verts; fine. Steel is flat colour: first art win is putting the 128 px steel on it (needs UVs from the director or a box-projection shader) |
| Relic reference scene (director) | `_RelicReference/director_relic_upload1.blend` | stage 0 reference | 6,806 / 5,130 | 1.0 | — | Includes tiles, player and belt guides. Not touched |
| Relic V8 study | `_RelicV8/` | dropped design (V8 was a mistake) | 18,636 / 32,892 | headers 1.9–3.1 | 128 px textures made | Keep as archive. Its **textures** are the reusable part |
| Relic plus / styles / engine mockup | `_RelicPlus`, `_RelicStyles`, `_EngineMockup` | concept renders | mockup 21,658 / 42,472 | springs 53 (!) | — | Archive. Mockup valve springs are ~10× over any budget; never port them |
| Size reference | `_SizeReference/` | stage 0 blockout | 1,439 / 2,846 | 0.7–4 | — | Good stage-0 example (boxes on the grid) |
| Steel textures | `_RelicV8/tex/*.png` | stage 1–2 ready | 128 px | — | 64–128 depending on tiling | Not yet in Unity. Rename to `T_` convention when imported |
| All game buildings, player, enemies, FX | code in `Scripts/` | pre-stage 0 (code primitives) | cube 24, cylinder 88, sphere 515, capsule 550 verts each | spheres/capsules ~15–40 (too dense, too smooth) | none | Readable and playable. Spheres and capsules break the PS2 look most; first to replace |
| Colours in code | `Scripts/*.cs` | — | — | — | — | Near-black offenders: lever box gate/rail/knob/grip `0.12–0.15`, bore liner `0.16` (allowed), Gleaner `0.20–0.24`, background `0.08` |

## 9. Decisions needed from the director

1. **Culture look:** A (bore temples) + C (firing-order script) recommended; or pick another mix of A–D.
2. **Density numbers:** texels are DECIDED (2026-12-23, see 5.2). Still open: 2 v/m at stage 1 and 3 v/m at stage 2 (creatures 4). Yes, or tighter/looser?
3. **Palette lift:** raise the background to `haze` and lift Gleaners and lever-box parts off near-black. OK?
4. **First art job (proposal):** put the 128 px forged-steel finishes on the relic in Unity (material only, the director's meshes untouched), then stage-0 models for the lever box and the Gleaner.
5. **Giants and density:** strict "same density at every size" (a 30 m creature gets a huge budget), or the Shadow of the Colossus way (giants get more in total but less per metre, capped)? Recommend the capped way, as written in 5.3.
6. **AI textures:** ComfyUI is installed. Use it to draft 128 px tileable steel and stone textures that the team then cleans up in Photoshop, or keep every texture hand-made or procedural? Options only; it's the director's call.

## 10. Research sources

Phase 1 research (2026-12-01). "Search-extract" means the page blocked automated reading and the number came from the search result text.

| Fact | Number | Source |
|---|---|---|
| HL1 unit scale | 39.37 units/m, player 72 u tall | developer.valvesoftware.com/wiki/Unit_scales (search-extract); twhl.info VERC unit conversion (search-extract) |
| HL1 texture scale | 1 texel per unit → ~39 px/m | twhl.info (search-extract) |
| HL1 texture rules | 8-bit, 256 colours, sides multiple of 16, max 512² (often 256²), chrome 64² | developer.valvesoftware.com/wiki/WAD3; the303.org/tutorials/gold_texture.htm; the303.org/tutorials/gold_mdl.htm |
| HL1 model limits | 2,048 verts / 4,080 tris per part | the303.org/tutorials/gold_mdl.htm |
| HL1 player models | 1,500-poly cap on a community site | wootguy.github.io/pmodels/hl/download.html |
| HL2 density | 512² over 128 u, 16 u/ft → ~210 px/m | developer.valvesoftware.com (Dimensions, TGA pages; search-extract) |
| PS2 video memory | 4 MB eDRAM shared; 4/8-bit textures advised | psdevwiki.com/ps2/Graphics_Synthesizer |
| Kratos (GoW II) | 5,700 polys body, 1,200 face | blog.playstation.com, 2019-12-16 "polygonal evolution" |
| Silent Hill 2 characters | ~6,000 polys | silenthillmemories.net, Takayoshi Sato IGN interview 2001 |
| Snake (MGS2) | 4,000+ polys | gamingbolt.com MGS2 technical retrospective (secondary) |
| SotC colossi | ~6k–21k tris each; textures mostly 128², 16–29 per colossus | froyok.fr/blog/2012-10-breakdown-shadow-of-the-colossus-pal-ps2 (ripped data) |
| SotC average | ~20,000 tris per colossus | playstationlifestyle.net 2018 (Sony PR) |
| Modern texel density | 1024 / 512 / 256 px/m (1st / 3rd / top-down), no formal standard | help.maxon.net C4D texel density |

Not found, so not used: HL1 scientist/Barney/grunt counts, Ratchet, FFX, GTA San Andreas, Ico, God of War bosses.

## 11. Tools on this PC (art)

| Tool | Version | Use for |
|---|---|---|
| Blender | 5.1 (add-ons: BlenderKit, Meshy, Rokoko, iCrowds) | Modelling, UVs, rigging, renders, the audit script |
| Photoshop | 2026 and 2027 | Texture clean-up, 128 px tiles, palette reduction |
| Illustrator | 2026 and 2027 | Vector UI instruments and icons |
| After Effects, Premiere, Media Encoder | 2026 and 2027 | Trailers, FX flipbooks |
| ComfyUI | installed (GPU: RTX 5060 Ti 16 GB) | Optional: draft textures (decision 6) |
| Unity | 6000.6.10f1, URP 17.6, Cinemachine 3.1.8 | No ProBuilder, Shader Graph is part of URP, no VFX Graph package |
| Python | 3.11 (no numpy or PIL) | Small scripts; Blender's own Python does the heavy work |

Not installed: Substance Painter/Designer, a pixel-art app (the job description says to ask first), Krita, GIMP.
