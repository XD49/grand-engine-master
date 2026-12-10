# ANIM-1 step 1: character check (game side) — Coder 3, Thu 10 Dec 2026

Branch `survival/anim`. Folder `GrandEngine/Assets/_Survival/Anim` (own asmdef, references Core only), scene `Assets/_Survival/Scenes/Survival_Anim.unity`, settings `Anim/Settings/AnimSettings.asset`. No old code touched.

## Watch first
- `ANIM-1_main.mp4` — 28.7 s, captioned: idle, walk, stop, run, turn, stop, up a 19° slope, down it, across a 0.28 m pit edge, through 0.5 m (knee-deep) snow. All layers on.
- `ANIM-1_layers.mp4` — 39 s. First, layer 1 two ways for the director to judge: **cadence only** vs **cadence + stride length**, at a slowed walk (0.7 m/s, as snow would slow you) and at Core's walk (2.6 m/s); stills `layer1_slow_*` / `layer1_core_*`. Then each layer 3 s OFF, 3 s ON (1 stride while running, 2 feet walking across the slope, 3 snow in knee-deep snow, 4 lean running uphill).
- Still pairs `layer1_OFF/ON.png` … `layer4_OFF/ON.png`.
- Feet close-up on the slope: `03_feet_on_slope_closeup_feet_OFF.png` / `04_..._feet_ON.png` (camera in front, slope falls left-right; OFF = downhill foot floats in the air, ON = both soles on the slope, uphill knee bent, hips down 0.10 m).

## How to play
Open `Survival_Anim` and press Play. WASD + Shift as in the valley. **F1** stride, **F2** feet, **F3** snow, **F4** lean (on/off), **F5** stride length (off = cadence only), **H** HUD (layer states, speed, gait, cadence, stride length, hip drop, sink, lean, live foot slide). The F-keys change a Play copy only; the asset is never written by playing.
Batch check (exits by itself): `-executeMethod GE.Survival.Anim.EditorTools.AnimCheck.Check` (with video frames) or `.CheckNoVideo`. Encode: `blender -b --factory-startup -P tools/anim/make_video.py -- <frames folder> <out.mp4> 30`.

## How it works
- The Walker (Core capsule) decides where the character is. The body is a child, root motion off: it never moves the mover.
- Unity 6000.6.10f1: no motion matching built in; Animation Rigging is not in the manifest (it would pull Burst). Used: an Animator controller made by an editor tool + Humanoid IK (`OnAnimatorIK`). No new package.
- **Layer 1 stride**: a 1D tree idle / walk / jog / sprint. Picks the clip nearest the speed (switch at the geometric mean of two clip speeds, which is where people switch walk→run, ~2 m/s), then covers the rest half by cadence (playback rate 0.7–1.4) and half by stride length (the IK puts each foot further along / closer in; the hips drop so the leg still reaches). Clip speeds are **calibrated from the planted foot**, not the clip's root average: the jog's real planted-foot speed is 1.17× its root average — that alone was most of the run's slide.
- **Layer 2 feet**: each foot goes to its own ground height (GroundData), keeping its animated swing height; the hips drop so the lower foot reaches; soles tilt to the ground normal (max 35°) while planted.
- **Layer 3 snow**: feet sink 75% of the snow depth (max 0.6 m), hips drop with them, the swinging foot is lifted out (0.9 × sink), body leans forward 12°/m of sink; no sole tilt in a print. **No trudge clip** in the set; the closest is `Crouch_Fwd_Loop` (not used — it reads as sneaking, not wading).
- **Layer 4 lean**: leans into the slope along the way you go, 0.35°/° uphill, half that downhill, max 12°. **Wind lean skipped**: wind lives in the Snow assembly (`SnowRig` / `WeatherState`) and this folder references Core only; reading it would need Snow to publish wind through Core (or Anim to reference Snow).

## Numbers (foot slide = planted foot speed along the ground; 0 is perfect)
| Case | Layers OFF | Layers ON |
|---|---|---|
| Walk 1.5 m/s, flat | 1.05 m/s | 0.23 m/s |
| Run 4.6 m/s, flat | 1.26 | 0.40 |
| Walk up 19° | 1.20 | 0.18 |
| Walk down 19° | 1.16 | 0.26 |
| Run up 19° | 1.51 | 0.41 |
| Core's walk 2.6 m/s, flat | 1.57 | 0.26 |
Stride layer alone, walk flat: 1.06 → 0.31.

**Cadence only vs cadence + stride length** (snow layer off): at 0.7 m/s, cadence ×0.76 slides 0.13 m/s, vs cadence ×0.87 + steps ×0.87 slides 0.14. At 2.6 m/s (a jog), cadence ×0.44 slides 0.23, vs cadence ×0.66 + steps ×0.66 slides 0.24. **Both remove the slide equally**; the difference is only how it looks. Cadence only at 2.6 m/s plays the jog at 44% speed (slow motion). With stride length the steps shorten and the cadence stays at 0.7–1.4. **Stride scaling works with Humanoid IK**: no knee pops or foot flips in these clips. Its limits: longer steps (×1.2 and up) drop the hips so the leg reaches, which reads as a slight crouch, and the arm swing does not scale with the steps. Default: cadence + stride length (F5 to compare live). Feet layer: standing across the slope, OFF the downhill foot hangs in the air; ON both feet reach (hips −0.10 m). Knee-deep (0.5 m) snow: planted ankle 0.25 m under the snow top, hips −0.44 m. Play twice: same valley, layers as the asset has them, no edits. Tests: GE.Survival 59/59.
Full numbers: `numbers.txt`.

## What still looks wrong
1. **Speeds**: Core's walk 2.6 m/s is a slow jog — no walk or run clip covers it, so it plays as a jog at 0.66× cadence and short strides (it reads as a shuffle-jog). This scene uses a real walk (1.5 m/s). Recommend Core walk ~1.4–1.6, run ~3.5–4.6 — S0-MOVE's call.
2. **Shin-deep snow everywhere**: the valley's normal 0.35 m snow means the body always walks sunk 0.26 m with the hips down: on "flat" ground it looks like a crouched run. With snow off it walks upright. Needs a snow-packing rule (S0-MOVE packed paths) or a smaller sink share for thin snow.
3. **Run still slides 0.4 m/s**: the jog's stance speed is not constant through the step; one number per clip can't match it. Fix = per-frame foot locking (the real version below).
4. **Deep snow reads as kneeling from a low camera**: no trudge clip, the shins vanish into the snow and the lifted swing foot shows. A wading clip would fix most of it.
5. **Turns**: the body turns with the capsule (540°/s); no turn-in-place or lean into turns (not in this step).
6. Down a slope the planted sole sits 5 cm off the ground (the downhill step lands before the IK catches it).
7. The mannequin is 1.94 m against a 1.8 m capsule (scaled by the Humanoid, fine for checking).

## What the real version costs (estimate)
- Per-frame foot locking (plant detection from the clip's foot curves, hold the planted foot in world space, blend out on lift): 2–3 days. Takes the run slide to near 0.
- Proper clips: walk, jog, run, trudge/wade, start/stop, turn-in-place, slope up/down variants — mocap or a paid pack, 1–2 weeks to set up as a tree with sync markers.
- Animation Rigging (two-bone IK with hints, multi-aim for head) instead of Humanoid IK: 2 days + the Burst package in the manifest.
- Motion matching (third-party, e.g. a paid asset, or our own): 3–6 weeks; only worth it with a big clip set.

## Reference body and licence
Quaternius **Universal Animation Library [Standard]**, `Anim/Reference/UAL1_Standard_RM.fbx` (with its Mannequin mesh), from quaternius.itch.io, free download without an account. Licence **CC0 1.0** (`Anim/Reference/UAL1_License_CC0.txt`). Clips used: Idle_Loop, Walk_Loop, Jog_Fwd_Loop, Sprint_Loop.
