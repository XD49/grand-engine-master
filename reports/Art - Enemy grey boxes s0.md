# Art - Enemy grey boxes, stage 0 (work list #12)

Art Director, 2026-12-01. Free-lane task, owned by Art. Nothing is in the game's `Assets/` yet; the Coder or the Lead decides when to swap them in.

## Files
| Asset | Files | Verts / tris | Matches today's collider |
|---|---|---|---|
| **PH_Siphon** | `ArtSource/Creatures/Siphon/PH_Siphon_s0_v01.{blend,fbx}`, `renders/`, `log.md` | 168 / 280 | capsule r 0.45, h 1.3 (Gleaner.cs line 54) |
| **PH_Knocker** | `ArtSource/Creatures/Knocker/PH_Knocker_s0_v01.{blend,fbx}`, `renders/`, `log.md` | 176 / 304 | box 1.6 × 2 × 1.4 (Gleaner.cs line 44) |

Pictures:
- `renders/<Asset>_s0_v01_hero.png`: the model with today's collider as a white wire, and the Driver for scale.
- `renders/<Asset>_s0_v01_front.png` and `side.png`: x-ray views with the pivots as blue dots.
- `ArtSource/Creatures/renders/Creatures_s0_v01_factory.png`: 6 Siphons, a Knocker and the Driver at the game's factory zoom (about 54 px/m).

Generator: `tools/blender/make_creatures_s0.py`. It never overwrites; a fix becomes `_v02`.

## How it plugs in (for the Coder)
- **Axes:** built facing Blender −Y and exported like the relic (forward −Z, up Y). In Unity the creature faces **+Z**, the forward `LookRotation` uses, with its feet at the root's origin. On import, tick **Bake Axis Conversion**, or the root gets a −90° X rotation.
- **One object per moving part, origin = pivot**, so code can rotate parts the way it moves `body` today:

| Siphon part | Pivot | Use |
|---|---|---|
| `Body` | body centre, 0.58 m up | bob, lunge, turn (today's `body`) |
| `Leg_FL / FR / BL / BR` | hips | walk swing |
| `Tube` | front of the body | the siphon: bites and drinks ore |
| `Stalk` → `Lantern` | stalk base | sway; the lantern is its own object (glow material) |
| `Socket_Sack` → `Sack` | on the back, 0.98 m up | show or hide the sack and colour it by ore |

| Knocker part | Pivot | Use |
|---|---|---|
| `Hips` (empty) | 0.62 m up | the whole upper body turns and leans from here |
| `Leg_L / R` | hips | stomp |
| `Torso` | waist | lean into a smash |
| `Arm_L / R` → `Fore_L / R` → `Fist_L / R` | shoulder → elbow → wrist | the knock: raise and slam |
| `Head` → `Eye` | neck | the eye bar is its own object (glow material) |
| `Socket_Sack` → `Sack` | on the back, 1.98 m up | same as the Siphon |
| `Marker_Ring` | ground | the danger-red ring from the draft colour plan; hide it if the plan changes |

- **The sack** is a 1 m unit cube at scale 0.34, the same as today's primitive. `ShowSack()` can keep setting `localScale = 0.25 + 0.04 × load` and swapping the material.
- **Materials are named by job**, so swapping the colours is a material change only:
  - `M_PH_Hide`, `M_PH_HideDark` (Siphon);
  - `M_PH_KnockHide`, `M_PH_KnockDark` (Knocker);
  - `M_PH_Lantern`, `M_PH_Eye`, `M_PH_Ring` (glows);
  - `M_PH_Sack` (set by ore).
  The colours are the **draft** colour plan, which is not approved yet.
- **Sizes:**
  - **Siphon:** inside its capsule except the tube tip (reaches 0.17 m past the front, for biting) and the lantern top (1.43 m, the same as today's 1.41).
  - **Knocker:** the body is inside its box. The arms and fists reach ±1.18 m, the same as today's arms, so they go past the 1.6 m wide box just as they do now.

## Stage 0 numbers
- Cylinders have 6–8 sides, with flat shading and flat colours, and no UVs or textures (style guide 5.2, 5.3).
- Density √(verts ÷ area): Siphon 6.5, Knocker 2.8. That is above the stage-0 guide of 1.5, which is expected for small creatures because the 6-side minimum for cylinders dominates; the guide allows it.
- Both are far under the swarm budget (500–1,500 tris at stage 2).
- The stage-0 meshes become LOD2 later (style guide 6.3).

## Open
- Stage 1 only after stage 0 works in the game.
- Today's breach flag has no look of its own. That is on purpose: Systems' M1 has two enemies only.
