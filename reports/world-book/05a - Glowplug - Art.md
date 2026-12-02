# World Book 5a: the Glowplug (Art layer)
**Art:** Office Art Director, 2026-12-02, v0. Goes with GM's `05a - Glowplug (sample entry).md` (GM leads). Tags: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.
The only picture so far is the grey box `board/img/Art - Glowplug v0.png` (shape and size). The stage 1 sheet below needs Eevee, so it waits for GPU clearance; the script is written first.

---

## 1. Locked (what the look must obey)
| What | Decision | Locked by |
|---|---|---|
| Name on screen | Glowplug | 12-01 gm-hunter-name |
| Body colour family | Enemy rust red `#6A2E28`; warm red = hostile | 12-01 art-colours (grey-box colour plan) |
| Tell light | Enemy light / the tell = orange `#FF7040` | same |
| Danger red | `#FF3B2E` belongs to **the Knocker only** | same |
| Pounce | 25 damage from up to **10 m**; hp 6; fights at 5–15 m | 12-02 sys-fight-numbers-v1 |
| Night | Deep night state: enemies may carry lights | 12-01 art-palette |
| Density | Creatures: stage 1 = 64 px/m, **4 verts/m** (creature rate) | 12-01 art-density |
| Texture method | PS2 level B, photo-sourced, painted detail, grime that follows the form | art-ps2-calib, art-ps2-fullset |

## 2. Shape (grey box v0 kept, two PROPOSED changes)
- **Kept:** a flat arrow, 1.8 m nose to tail and 0.9 m high, against the Siphon's tall hunch. The head is a real glow plug: hex body, threads, a tip. Four coiled-piston legs and a cut-cable tail with copper ends. Back fins are bent scrap plates.
- **PROPOSED A (answers GM gap 5, the close bite; GM agrees 2026-12-02):** the forelegs end in **hooked piston rods**, two hooks each, made from snapped con-rod ends. They read as claws at 5 m without being animal paws. The 20 dps close claw comes from these.
- **PROPOSED B (the tell must read from the iso camera):** a **heat collar** of three thin cooling rings behind the plug tip, 0.25 m across.
  - When it's cold they're rust, the same as the body.
  - In the tell they light from the tip back, ring by ring, over the 0.5 s crouch.
  - From the high camera the tip alone is only a few pixels; the rings make the tell a short "fuse" you can see from above.

## 3. Palette (PROPOSED values inside the locked families)
| Part | Colour | Note |
|---|---|---|
| Body plates | `#6A2E28` base, `#8A4A3A` worn edges, `#4A2620` recesses | the recess stays above the `#404040` floor in value |
| Legs (pistons) | blued steel `#4E5A6E`, burnished `#A39784` on the piston rods | stolen machine parts, so the Master's steel shows through the rust |
| Plug head | dull iron `#5C5852`, hex flats `#7E7A72` | a stolen **Ancient** part: the one piece of cast iron on it |
| Tail cable | dark rubber `#4A4646`, copper ends `#D9773A` | the copper matches the copper bar colour |
| Eyes | dim ember `#B8452E`, low emissive (GM agrees 2026-12-02) | **not** danger red (Knocker only) and **not** the tell orange; they read at night, never as a threat light |
| The tell | tip `#FF7040` → `#FFD98A` at peak; collar rings `#FF7040` | locked tell orange, then white heat at the leap |
| Death | a crack of `#FFD98A` from the tip, then a spark streak in ember `#FF7A26` toward the engine | GM lore: the stolen heat runs home |

## 4. Materials and wear (PS2 method)
- **Body plates:** a photo of rusted sheet steel, cut down to 64 px/m. Paint in the rivets and weld beads the mesh can't carry. Rust **runs down and back** (it lives outside and runs on its belly), with frost caught in the fin roots.
- **Soot cone** behind the plug tip: the heat stains the plates. It's painted in, not a decal on top (the "floating grime" lesson, art-ps2-calib round 3).
- **Plug head:** the cleanest part, worn bright on the hex flats where it scrapes the ground after a missed pounce (the stuck pose: nose in the dirt).
- **No fur, skin or organic textures.** It's scrap made into an animal shape, and it never becomes an animal.

## 5. Sheet plan (stage 1, the one picture the entry needs)
One 1600 × 1000 sheet, the same layout as the GM's asks:

| Panel | Content | Camera |
|---|---|---|
| 1 | Side view line-up: Master (1.8 m), Siphon, Glowplug, Knocker, on a 1 m grid | ortho side |
| 2 | Pounce strip, 3 frames: **crouch** (collar lighting) → **leap** (white-hot tip, 10 m arc) → **stuck** (nose in the dirt, tip dark) | third-person camera, 1.7 m eye |
| 3 | A pack of 3 circling at 6–8 m, one in the tell | game iso camera |
| 4 | Deep night: the same pack. Eyes only; then one tell lights the frame | iso, palette v2 deep night |
| 5 | Death: the crack and the spark streak running toward the engine | third-person |
| 6 | Swatches (§3) and a 64 px/m texture crop | 2D |

- **Render:** Eevee + ray tracing (`scene.render.engine = "BLENDER_EEVEE"`, `scene.eevee.use_raytracing = True`). Workbench only for a grey-box check.
- **Script:** `tools/blender/make_glowplug_sheet_s1_v01.py`. To write next; **not run** until the Office Lead clears the GPU.
- **Model:** `ArtSource/Creatures/Glowplug/PH_Glowplug_s1_v01.blend` (new version; the grey box stays as s0).

## 6. GAPS (listed, not fixed)
1. `board/img/Art - Glowplug v0.png` labels the player **"Driver"** and shows a **4 m** leap. Locked: from up to 10 m. The v0 picture stays as history; the s1 sheet replaces it in the book.
2. ~~Red eyes vs danger red~~ **Closed with GM (2026-12-02):** dim ember `#B8452E`; danger red stays the Knocker's alone. Still PROPOSED for the director's card.
3. **The tell at iso distance:** the locked tell is a head glow. Is it readable from the factory camera? PROPOSED B (the collar) is Art's answer; it needs the bot or the director to see it in play.
4. **Sound sync:** the collar lights ring by ring over 0.5 s. Sound's rising hiss (GM hook) should rise on the same three steps, so the eye and the ear count the same fuse. Sound to confirm.
