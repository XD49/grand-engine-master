# Belt levels v01 (log)

**Brief.** The director asked: "Do we have options for belt to be place in different height?" Systems answered with Belt levels v01 (office/systems 40cf8048). It proposes 2 levels: the ground, and one raised deck at 2.2 m clear, reached by a 1-tile bucket lift at each end (no ramps). Art shows the proposal and the height options side by side.

Eevee only, blockout. The grey-box Master (1.8 m) is a PLACEHOLDER.

## The proposal (main scene)
- In-belt → Turntable → **up lift** (1 tile; the Turntable drops into its ground-side hopper at 0.85 m) → **deck span**, 4 tiles → **down lift** (chute) → out-belt → catch bin.
- Under the span: a crossing belt, the Master walking, a wall (1.5 m, assumed), and a second Turntable. The tiles under the span stay buildable.
- The deck is a Warren truss, one tile per module, with joint plates so it tiles.
- The lifts are a closed chain with 16 buckets, seamless over the 7.5 s loop.

## Height options (strip)
| | Height | How you get up | Turntable | Walk |
|---|---|---|---|---|
| A | ground 0.12 m (today) | none | grabs and drops at 0.12 m | walk over it; it cannot cross another belt |
| B | raised 0.62 m | 2-tile ramps, 14° (belt pieces v02) | reaches 0.62 m | too low to walk under, too high to step over: a wall |
| C | deck 2.2 m on ramps (NOT proposed, red) | 3-tile ramps, 37.5°: ore slides back, 6 tiles lost (1 tile = 65°) | ground ends only | walk under |
| D | deck 2.2 m on lifts (Systems' pick) | 1-tile bucket lift each end, span 1–5 tiles | feeds or takes from a lift's ground side; never the deck | walk under |

## Build view
At 35° the deck hides about 3 tiles behind it. The deck and the lift heads have their own fade-ready materials, so they can use the same occlusion fade as the engine body (shown solid and at alpha 0.3).

## Checks (`meta_v01.json`)
- Deck underside 2.20 m: **PASS**. Nothing hangs lower over the span.
- Slat top 2.42 m, truss top 2.66 m, lift top 2.94 m.
- Headroom: 0.40 m over the Master; 0.875 m over the Turntable's peak (1.325 m).
- Each lift sits inside one tile.
- The lift chain runs at 0.65 m/s, 3.8 s up. This is for the look only; the sim's transit time is Systems' call.

## Simplified / assumed
- The deck stream follows the Turntable's rate.
- The wall height (1.5 m) is assumed.

## Outputs
- **Sheet:** `belt_levels_v01_sheet.png`.
- **Loops** (7.5 s, 15 fps): `belt_levels_third_v01.gif/.mp4` (the proposal, third-person) and `belt_levels_feed_v01.gif/.mp4` (the Turntable feeding the up lift).
- **Stills:** `third_v01.png`, `feed_v01.png`, `opt_{a,b,c,d}_v01.png`, `build_solid_v01.png`, `build_fade_v01.png`.
- **Scripts:**
  - `belt_levels_v01.py` reuses sections of `../turntable-v04/turntable_v04.py` (materials, belt, Master, Turntable, light).
  - `compose_v01.py`.
- The .blend file, the frame folders and the render log stay out of git.
