# The night set for joint-17: `airglow`, `airshafts`, `fireshadow`

Coder 7, 1 Jan. All three OFF by default. **Not yet applied on the final joint-16 commit** (not sent yet); this is the set as it stands on `survival/forest-look-1`.

## Weak points first

1. **The cost run was not alone** (one other editor open, no timing run). The two "today" rows differ by up to 0.5 ms in the median, so I give the minimum of 8 rounds, which is steadier. Read every number as plus or minus 0.2 ms.
2. **The depth texture alone is inside the noise on the home card.** I cannot give a real number for it from here.
3. **`airsnow` is left out**: the flakes move with the camera when he walks, unverified in motion.
4. **Shaft edges are softened in code but the shafts are faint in my stills**; I cannot show the edges are right. Judge in play.
5. The cost was measured before the two mends below. The mends change no sample count.

## Cost on the home PC (RTX 5060 Ti), one camera draw, night by the fire, game camera

Added ms over today (minimum of 8 rounds of 30 draws). `night_cost_split.csv` has median, min, max.

| Part | 1280x720 | 1920x1080 | 2560x1440 | Grows with screen pixels? |
|---|---|---|---|---|
| today (whole draw) | 6.22 | 6.37 | 6.97 | |
| (a) depth texture alone (today minus today with it off) | 0.0 | +0.2 | 0.0 | Yes in principle (one full-screen copy); too small to see here |
| bench shaders in, every lever off | +0.3 | +0.3 | +0.3 | No (fixed) |
| `airglow` | +0.2 | +0.5 | +1.0 | **Yes**: one full-screen pass |
| `airshafts` (glow included) | +0.3 | +0.5 | +0.8 | **Yes**: same pass, 32 depth reads a pixel |
| `fireshadow` | +0.2 | +0.3 | +0.4 | Mostly no: the fire lamps' shadow maps are a fixed size; one read per ground pixel |
| the set of three | +0.3 | +0.9 | +1.3 | **Yes**, through the full-screen pass |

The levers' rows include the fixed +0.3 of the bench shaders. That +0.3 is the bench's shader swap and should vanish when the lines live in the game's own shaders.

**The depth texture is already ON** in `PC_RPAsset` (`m_RequireDepthTexture: 1`), so the PC picture pays it today. It is OFF in `Mobile_RPAsset`. It is a new cost only if the laptop runs an asset with it off.

**To measure the same on the laptop:** bench mode `-flMode nightcost` (writes `cost.csv`: today, nodepth, control, each lever, the set, at three sizes). Run it alone.

## The two faults, mended

- **Warm tint over the whole frame in a night blizzard:** the glow's reach is now tied to the fog. Thick air swallows the light sooner, and the boost in thick fog is capped (1.8 to 1.3). In `night_set_blizzard.png` the glow is a ball round the fire. A faint warm haze remains right beside the fire at eye height.
- **Hard shaft edges:** the trunk test is now soft at the foot and the depth limit, and the ray is spread sideways, more the farther from the fire. Not proven in a still (weak point 4).

## Hooks in shared files, line by line (I edited none)

1. `Core/Shaders/GroundVertexLit.shader` (for `fireshadow` only):
   - declare `half4 _GEF_Snow;`
   - in the additional-lights loop, before the light's colour is used: `half sh = 1; if (_GEF_Snow.w > 0.5) { Light b = GetAdditionalLight(lightIndex, i.positionWS, half4(1, 1, 1, 1)); sh = b.shadowAttenuation; }` and multiply that light by `sh`
   - the pragmas for additional-light shadows, as in my copy `Look/Forest/Resources/ForestGround.shader` (lines marked FOREST-LOOK)
2. `Settings/PC_RPAsset.asset`: `m_RequireDepthTexture: 1`. Already so; nothing to change. Needed by `airglow` and `airshafts`.
3. `Settings/Mobile_RPAsset.asset`: depth texture is off. The air levers must stay off there, or it must be switched on.
4. `reports/gate/SWITCHES.md`: rows `look.airglow`, `look.airshafts`, `look.fireshadow`.
5. Build guard (`Loop/BuildKeep`): the shaders in `Look/Forest/Resources` must be kept in a build. Named only.

Nothing else: the air is one full-screen object of my own (`ForestLook`), made only when a switch is on.

## Pictures (home PC only, not in git)

`night_set_calm.png`, `night_set_blizzard.png`: top row the game camera, bottom row eye height; left to right today, glow with shafts, the set of three.
