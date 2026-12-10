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

---

# Step 1b (wading snow, foot locking) — done, Coder 3, Thu 10 Dec 2026

Videos and stills in this folder are from the 1b code with **all layers on, foot locking included** (`ANIM-1_main.mp4` 28.7 s, `ANIM-1_layers.mp4` 45 s: layer 1 two ways, then 1, 2, 3 wading, 4, and 1b locking OFF/ON while running). Snow before/after: `layer3_ON_step1_before.png` (kneeling) vs `layer3_ON.png` and `05_wading_closeup.png`. Locking still: `layer5_OFF/ON.png`.

## How to play
Open `Survival_Anim`, press Play. WASD + Shift. F1 stride, F2 feet, F3 snow, F4 lean, F5 stride length, **F6 foot locking** (now ON by default), H the HUD. Batch: `AnimCheck.Check` (everything + video frames), `.CheckNoVideo`, and new **`.CheckLock`** (only the locking numbers and the slope toes, about 1 min). Encode: `blender -b --factory-startup -P tools/anim/make_video.py -- <frames folder> <out.mp4> 30`.

## Speeds, wading snow, prints (unchanged from the hand-over)
- The Anim scene walks at 1.5 m/s and runs at 4.0 m/s (`AnimValleySettings`).
- Wading (`SnowStepSettings`): sink counts only snow above 0.12 m, share 0.85; hips drop only 30% of the sink (max 0.15 m) so the body stays upright and the legs stand in the snow; swing foot lifted 1.3 × sink (high knees); steps shorten 0.9/m of sink, cadence makes up the speed; lean 8°/m.
- Prints: a foot landing in fresh snow presses the nearest 0.5 m grid vertex down (Core `GroundData.ChangeSnow`, existing API). It reads as a trench, not separate prints: real prints need a finer snow grid or a print decal.
- No trudge clip in UAL Standard. (UAL 2 is the next task, after the director's download yes.)

## Foot locking: how it works now
`BodyRig.Lock` (F6). The old lock held the **ankle**, detected plant from height only and released at 0.3 m pull; it made the run worse (0.39 → 0.62 m/s). Now:
1. **The toe is held, not the ankle.** The toe's offset from the ankle goal is measured from the bones after each IK pass. While planted, the ankle goal is put back from the held toe along the foot as it is turned now, so at heel-off the foot rolls over the toe instead of the toe sweeping back.
2. **Plant comes from the clip's own foot curve as it plays:** the animated toe is within 3.5 cm of the clip's lowest toe height (tracked per foot) **and** it moves over the ground slower than 45% of the body speed (min 0.35 m/s). That finds the 4-frame running stance (held 16% of the time running, 57-59% walking).
3. **Release on lift** (toe leaves the band ×1.6, or moves faster than 2.5 × the plant speed), or at 0.25 m pull (never reached in the check). The held-to-clip offset at release (mean 2-6 cm, max 7 cm) **fades while the foot swings** over 0.12 s; the foot follows its swing, it is never dragged back. No visible snap in the stills or the layer clip.
4. **No over-stretch:** the IK reaches its ankle goal exactly in every bare-ground case (miss 0.000 m); in snow the miss is 0.03 m because the wading rule keeps the hips up (the foot sits a little above its sunk ground, hidden in the snow; same with locking off).
5. **Toe kept out of slopes:** a foot that is down may not push its toe into the ground; if it would, it pitches up about the ankle (the held toe stays put).

## Downhill sole gap: it was the meter
The "5 cm / 13 cm off the ground" was a **measuring error**: the meter took its toe reference standing on the start point *in snow* (0.091 m) instead of on bare ground (**0.015 m**). On bare slopes that made every planted toe read 7 cm too low. Re-measured on bare ground at 19°: walking down, the lower toe sits **+0.012 m** over the ground on average (lowest +0.003); walking up **+0.002 m**. The close-up still `04_..._feet_ON.png` shows both soles on the slope. Nothing to fix in the feet.

## Meter changes (read before comparing with older numbers)
1. Toe reference measured on bare ground (above).
2. Slide counts only frames where the support foot was down **on this frame and the one before**: the frame a foot comes down in is its landing (it arrives at ~3 m/s), not a slide. With the old rule the landing frame alone made run flat swing between 0.07 and 0.22 m/s from run to run.
3. Runs measured for 3.5 s on the flat (was 1.6 s; ~22 contact frames instead of ~12).
4. Slope cases in the locking block are measured with snow off (snow hides the feet).
All OFF/ON pairs below are measured with the same meter.

## Numbers (planted-foot slide, m/s; all other layers on)
| Case | Lock OFF | Lock ON | Target |
|---|---|---|---|
| Walk 1.5, flat (shin-deep snow) | 0.205 | **0.047** | < 0.1 ✔ |
| Run 4.0, flat (shin-deep snow) | 0.333 | **0.000** | < 0.1 ✔ |
| Walk down 19° (bare) | 0.304 | **0.000** | |
| Run up 19° (bare) | 0.279 | **0.000** | |
| Core's walk 2.6, flat (all layers vs none) | 1.592 (none) | **0.000** | |
"0.000" means the held toe does not move between two planted frames: that is what locking does, by construction. The walk in snow keeps 0.05 m/s because the feet sit up to 3 cm above their sunk ground and some planted frames are before the lock catches. Stable over three runs (walk flat 0.043-0.047, run flat 0.000). All layers off → on: walk flat 1.052 → 0.044, run flat 0.189 → 0.000, walk up 1.140 → 0.000, walk down 1.191 → 0.000, run up 0.693 → 0.000. Full lines in `numbers.txt`.

## Checks
- `AnimCheck.Check`: **PASSED**, with new rules: locking walk and run on the flat under 0.1 m/s, toe walking down a slope within 3 cm of the ground. Play twice: same valley, layers as the asset (lock on), no edits.
- GE.Survival tests 59/59. Full EditMode suite on `knobs.csv` as committed: **677 passed, 0 failed, 1 skipped** (`PlayerText_HasNoCasinoWords`, skipped before too).
- **After merging the trunk at fa67c50e (S0-MOVE)**: suite 685 passed, 0 failed, 1 skipped; GE.Survival 67/67; AnimCheck PASSED again, locking off → on: walk flat 0.200 → 0.043, run flat 0.332 → 0.000, walk down 0.301 → 0.000, run up 0.310 → 0.037; toe walking down +0.012 m. Videos and stills are from this run. The Anim scene's Walker has no `IWalkRules` (old movement).
- Core changes: **none**. Everything is in `_Survival/Anim` (+ `tools/anim/make_video.py`: absolute paths, Blender 5.1 crashed on relative frame paths).

## What still looks wrong
1. **Prints read as a trench** (0.5 m grid), not separate footprints.
2. **Deep snow is code-made high knees on a walk clip**: better than kneeling, still not a real wade (arms and torso swing like a normal walk). UAL 2 check is next.
3. **Core's walk 2.6 m/s** still plays the jog at 0.8 cadence and 0.54 stride: no slide now, but it reads as a short shuffle-jog. Recommend Core walk ~1.5, run ~4 (S0-MOVE's call).
4. **Turns**: the body turns with the capsule; locked feet release when the toe moves off, so a fast turn does not twist the leg, but there is no turn-in-place step yet (not in this step).
5. The arm swing does not scale with the stride length.
6. The mannequin is 1.94 m against a 1.8 m capsule.

## What the real version costs (estimate, updated)
- Foot locking on Humanoid IK: **done here** (about 0.5 day). It holds up on these clips; with different clips the plant band and speed share may need a retune (they are on the settings asset).
- Proper clips (walk, jog, run, wade, start/stop, turn-in-place, slope variants) with contact curves: 1-2 weeks as a tree with sync markers, mocap or a paid pack.
- Animation Rigging (two-bone IK with hints, aim for the head): 2 days + Burst. Not needed for the feet now; worth it for hands on tools.
- Motion matching: 3-6 weeks, only with a big clip set.

# Step 2 (Art's three test bodies on the same code) — Coder 3, Thu 10 Dec 2026

## Watch first
- `ANIM-1_bodies.mp4` (57 s): the reference mannequin, then A, B, C2, each with the same camera on the same lines: walk, run (side, then front), up the 19° slope, knee-deep snow. The caption names the body.
- `bodies/worst_<body>.png` is the worst pose I found for each body. `bodies/<body>_1..5_*.png` are the same five moments for every body. `bodies/table.tsv` is the table below.

## How to play
Open `Survival_Anim`, press Play. **F7** cycles reference → A → B → C2 on the same Walker, with the same controller, clips and layers. F1-F6 and H work as before. The HUD shows the body's name.

## Import (step 1 of the brief)
All three bodies were imported the same way as the mannequin: Humanoid, avatar from this model, axis conversion baked. Tool: `Survival/Import ANIM-1 test bodies` (`AnimSceneTools.ImportBodies`). Each import starts from the file, so no old avatar pose carries over.

| body | avatar valid | bones mapped | not mapped (all optional) | hand work |
|---|---|---|---|---|
| A | yes, automatic | 52/55 | eyes, jaw | none |
| B | yes, automatic | 34/55 | eyes, jaw, middle/ring/little fingers (B has only thumb + index) | none |
| C2 | yes, automatic, but only 17/55 | 34/55 after the fix | eyes, jaw, middle/ring/little fingers | **yes, about 5 min:** the automatic map left out Chest, UpperChest, Neck, both toes and all fingers, even though C2 has those bones. Probably Unity skips bones that no mesh part is bound to. Fix: copy B's map, which uses the same skeleton and names. It is done in the import code, so it repeats. |

- **No T-pose enforcing was needed.** Sampling the walk clip, the automatic avatars put the hands at hip height and the head over the hips, within 2-6 cm of the mannequin. Art's Blender rest-pose corrections (22-33° on shoulders and upper arms) are not needed on the Unity side, because Humanoid maps the rest pose itself.
- I did try enforcing a T-pose in code (about 25 min). It turned the arms the wrong way (my bug), so I dropped it. Nothing of it is left in the code.
- **Untextured:** none of the three FBX files has embedded textures (A and B use material `tripo_mat_…`, C2 uses `c2_coat/hood/metal/boot/pad/pants`). All three come in grey. C2's materials are near-black in our light, which makes it hard to read.
- Heights from the mesh: A 1.81 m, B 1.81 m, C2 1.80 m, mannequin 1.83 m. All face the same way once Humanoid has them (the files face -Z in Unity; that makes no difference).

## Per-body numbers in code: none
The same code, controller, clips and settings run every body. The bodies list on the settings asset holds only a name and a model, with no numbers. Leg length, feet height and the toe offset are read from each body's own bones at run time.

## Numbers (`AnimCheck.CheckBodies`; also part of the full check). All layers and foot locking on; slide = planted-foot speed in m/s
| body | walk flat | run flat | walk down 19° | run up 19° | toe walking down | IK miss walk / run / slope (m) | hip drop walk / run | knee-deep snow: slide, hip drop, ankles under the snow | toe bone over the ground standing |
|---|---|---|---|---|---|---|---|---|---|
| reference | 0.045 | 0.000 | 0.000 | 0.000 | +0.013 | 0.034 / 0 / 0 | 0.10 / 0.10 | 0.104, 0.14, 0.06 | 0.014 |
| A | 0.048 | 0.000 | 0.000 | 0.000 | +0.009 | 0.028 / 0 / 0 | 0.10 / 0.10 | 0.134, 0.14, 0.05 | **0.045** |
| B | 0.048 | 0.000 | 0.000 | 0.000 | +0.012 | 0.030 / 0 / 0 | 0.10 / 0.10 | 0.124, 0.14, 0.07 | 0.034 |
| C2 | 0.045 | 0.000 | 0.000 | 0.000 | +0.012 | 0.030 / 0 / 0 | 0.10 / 0.10 | 0.125, 0.14, 0.07 | 0.034 |

Fault numbers read from the bones over a walk and a run on the flat:
- **Hand to the spine line, closest:** reference 0.27, A 0.27, B 0.29, C2 0.29 m. The bones never come near the body; where an arm goes into the coat, that is the coat's thickness.
- **Shoulders' height as a share of hips-to-head:** reference 0.86, A 0.73, B 0.79, C2 0.79. On A, B and C2 the shoulders are *lower*, not raised: the necks are longer.
- **Biggest bone speed against the body:** 4.7-8.5 m/s in all four. It is the running foot swing, and no body pops more than the reference.
- **Toes in bare ground:** 0.000 for all four.

After the trunk merge (82fa57d7, S0-MOVE-2) the post-merge rerun gave the same numbers within ±0.01. The full suite is 694 = 693/0/1; GE.Survival 75/75. The full AnimCheck PASSED; Play twice is clean.

## Visible faults, and whose they are
| body | what you see | whose |
|---|---|---|
| A | In the run, the coat's front panel tears into a stiff flap with hard edges between the legs (`worst_A.png`). The hood rim is thin and creases. | **Body (weights):** the automatic rig binds the coat panel to the legs. |
| A | Feet stand 3 cm higher on their toe bone than the others (toe 0.045 m over the ground), and the leg chain is short (0.74 m vs 0.78). | **Body (skeleton):** the toe and ankle joints sit high in the foot. The code copes (the toe offset is measured), but the sole is less exact. |
| B | The hose loop is pulled by the hand like a rigid stick when the arm swings back (`worst_B.png`). | **Body (weights):** the hose end is weighted to the hand. |
| B, C2 | The hands are mittens: thumb and index only. | **Body (skeleton):** fine under gloves; worth knowing before hand poses. |
| A, B | In the run, the elbow and forearm sink into the coat front and the belt pouches (`B_3_run_front.png`). | **Retarget / proportions:** the clip's arm swing was made for the slim mannequin, and the coat adds about 10 cm. Ours to fix if wanted: an arm-out offset in the IK pass, or a wider arm spread on the avatar. Either is one per-body number. |
| A, B, C2 | The hood and collar sit over the shoulder line, so the body reads as shrugged and stooped. | **Body (mesh):** the bones say the shoulders are not raised (above). |
| C2 | Rigid parts overlap at every joint in the run: shoulder pads into the hood, thigh into the hip block (`worst_C2.png`). Nothing ever stretches or tears. | **Body (by design):** closed rigid parts. Joints would need gap or ball shapes. |
| all | In knee-deep snow the ankles are 4-7 cm under the snow surface. | **Ours, on purpose:** wading. |
| all | No feet through bare ground, no pops beyond the reference. | — |

## Frank ranking
1. **B.** Its faults are all in the weights (hose, a little coat at the hip) and Art can fix them in Blender. The clean skeleton gives the most exact feet after the mannequin. Best base for the real character.
2. **A.** The same look, but the automatic rig tears the coat in the run, and its high toe joint and short leg make the feet less exact. Good enough for a quick look, not for the hero.
3. **C2.** As an animation test it is identical to B (same skeleton, same numbers), and it never tears. As a character it reads as a dark blob with overlapping joints, and its automatic map needed a hand fix. The method looks right for machines and robots, not for the player.

Our code did the same job on all four. Foot slide, IK miss, hip drop and wading match within 0.01 m/s, with no per-body numbers. The one fault on our side worth doing something about is arms against a bulky coat.

## Next (not done)
- Snow sink from Core's firm-height / loose-snow query (landed with S0-MOVE-2 in 82fa57d7) in place of the snow layer's own share of the depth. This is the Lead's "later" item; it is not done yet.
- UAL 2 (trudge, tool swing) waits for the director's yes on the download.

# Step 2b (review light, Core snow, arms clear the coat): Coder 3, Thu 10 Dec 2026

## Watch first
- `ANIM-1_bodies.mp4` (73 s, redone): all four bodies in the **review light**. For A, B and C2 a front run with **arms clear the coat OFF, then ON** follows each body's run.
- `bodies/<body>_6_run_front_arms_OFF.png` / `_ON.png`: before and after for the arms. All `bodies/*.png` stills are now in the review light.

## How to play (new keys)
- **F8** review light: bright overcast, light grey ground tint, no fog. Press again for the valley's dusk look.
- **F9** arms clear the coat. The HUD shows how far each hand moves out on this body.
- The other keys are unchanged.

## 1. Review light
- `AnimSettings.reviewLook` (a Core `LookSettings`) settings: grey sky 0.70, fog pushed to 400-600 m (none in view), a near-white sun at 1.0, ambient 0.75, bloom 0.15, exposure 0, snow tint 0.62 grey.
- Switching rebuilds the ground chunks, because the ground's colours are stored in its vertices. The edits (prints, pit, strips) stay.
- The body stills and the bodies video use it, and the check turns it off again afterwards. The step 1 videos keep the dusk look.
- Known gap: if the valley rebuilds itself while the review light is on, the ground goes back to dusk colours until you press F8 twice.

## 2. Snow sink from Core
- With `snow.coreFirm` on (the default), the scene sets `Walker.SinkInLooseSnow` and the chunks' `CollideOnFirm`.
- The mover stands on `FirmHeight`. The body puts the soles there too and reads its wading depth from `LooseDepth`, so body and mover agree.
- No hip drop for snow in this mode, because the mover itself is already down in the snow.
- The old own-share code stays behind the switch (`coreFirm` off).
- **Prints:** `AnimRig.Press(point, depth)` is the one small function to swap for Coder 4's trench / packing layer. For now it takes the loose snow out of the nearest grid point (`ChangeSnow`). The surface drops and the firm support stays, so the mover does not step up onto its own prints.
- **Side effect worth knowing:** with Core sinking, *all* natural snow is loose. The valley floor's 30-45 cm means the player wades everywhere until paths are packed. That is Core's rule, not ours, but it changes how every walk looks. The check now clears a 3 m strip along the flat and the slope test lines so those stay bare-ground measures (log line "bare strips"). The knee-deep strip is laid on purpose as before.
- The step 1 and step 2 numbers for "walk flat" were partly a wade in natural snow. That is why their IK miss was 0.03 and their hip drop 0.10. On the cleared strip the IK miss is 0.000 and the hip drop is 0.06 for the walk and 0.04 for the run.

## 3. Arms clear the coat
- **Measured, not typed:** each body's torso is measured from its own mesh in the rest pose (`TorsoShape`). It takes the vertices bound to hips, spine, chest or upper legs, in a band from the hips up to 0.65 of hips-to-neck, and uses the 97th percentile half-width per side plus front and back depth.
- Each hand moves out by how much wider that torso is than the reference's (+1 cm margin, at most 15 cm), on top of the hip drop and lean. The bodies were re-imported readable for this.

| body | torso half width L/R (m) | depth front/back (m) | hands out L/R (m) | forearm into torso, OFF → ON: deepest, frames >1 cm |
|---|---|---|---|---|
| reference | 0.151 / 0.151 | 0.154 / 0.071 | 0 / 0 | 0 → 0, 0% → 0% |
| A | 0.267 / 0.264 | 0.218 / 0.391 | 0.126 / 0.123 | **0.024 → 0.000, 36% → 0%** |
| B | 0.264 / 0.260 | 0.242 / 0.358 | 0.123 / 0.119 | 0 → 0 (by this measure) |
| C2 | 0.327 / 0.373 | 0.275 / 0.326 | 0.150 / 0.150 (capped) | 0.083 → 0.041, 63% → 51% |

- **A:** fixed. Its forearm no longer enters the coat.
- **B:** the torso measure never caught B's forearm going in, because it is an ellipse around the spine and the pouches on B's belt stick out of it. In the stills, ON still moves B's hands clear of the belt pouches (`B_6_*`). Judge it by eye.
- **C2:** halved, but not solved. Its blocky hip and shoulder parts are wider than 15 cm, the cap. Raising the cap makes the arms look ape-like, so I left it at 15 cm.
- **Frank view:** ON reads slightly wide-armed on A and B, about like a man in a thick parka. That is plausible, but it is a cheap global push and not a pose. The real fix is a clip made for a bulky body, or arm IK with collision against a torso capsule (about a day).

## Numbers after this round (`AnimCheck.CheckBodies`, then the full `CheckNoVideo`; all layers on, slide in m/s)
| body | walk flat | run flat | walk down | run up | toe walking down | IK miss walk/run/slope | hip drop walk/run | knee-deep snow: slide, hips, ankles under the surface |
|---|---|---|---|---|---|---|---|---|
| reference | 0.000 | 0.000 | 0.000 | 0.000 | +0.013 | 0 / 0 / 0 | 0.06 / 0.04 | 0.000, 0.04, 0.38 / 0.17 |
| A | 0.001 | 0.000 | 0.000 | 0.000 | +0.009 | 0 / 0 / 0 | 0.06 / 0.04 | 0.000, 0.04, 0.37 / 0.15 |
| B | 0.000 | 0.000 | 0.000 | 0.000 | +0.011 | 0 / 0 / 0 | 0.06 / 0.04 | 0.000, 0.04, 0.39 / 0.25 |
| C2 | 0.000 | 0.000 | 0.000 | 0.000 | +0.011 | 0 / 0 / 0 | 0.06 / 0.04 | 0.000, 0.04, 0.39 / 0.26 |

- In snow, the ankles sit 0.4 m under the surface: the legs stand on the firm ground inside the loose snow, as Core says. One number per foot; the lower one is the foot in its swing.
- Full check: foot locking walk 0.277 → 0.000 and run 0.280 → 0.000 on the flat. Layers summary: walk flat 1.053 → 0.000. Play twice is SAME with 0 edits. **PASSED.**
- EditMode: 695 = 694 passed / 0 failed / 1 skipped (+1 new test, the torso inside/outside measure).

## Textures
Not here yet. When Art sends textured B (with the hose weights fixed), the swap is to drop the FBX at `Bodies/B/BodyB.fbx` and run `Survival/Import ANIM-1 test bodies`.

# Step 2c (Art's fixed exports, textures, arm spread in degrees): Coder 3, Thu 10 Dec 2026
- **New exports in:** Art's fixed A, B (hoses and side cables now rigid on UpperChest) and C2 were copied from `ArtSource/Characters/AnimCheck`. All three are valid Humanoids again, with no per-body numbers (A 52/55, B 34/55, C2 34/55 bones).
- **Textures:** the import now builds one URP Lit material per body from the `_basecolor.png` beside the FBX and remaps the FBX's material to it (`Body*_mat.mat`). A and B are textured. C2 has no texture and stays grey. A and B use the same 2048 map.
- **Arm spread, in degrees:** our measured spread (hands out by the torso width over the reference's) works out to **A 12.6 / 12.5°, B 12.8 / 12.6°, C2 15.3 / 15.5° (capped)**. Art's Blender test found 10° fixed the jog and sprint. So it is the same fix, derived from each avatar's chest width, done in code (F9) rather than in the Avatar muscle range. The muscle-range route would change the clip's whole arm swing, not just push it out.
- **Before/after on B in the review light:** `bodies/B_6_run_front_arms_OFF.png` → `_ON.png`. With OFF, the right forearm and fist tuck against the belt pouches. With ON, both hands swing clear of the coat.
- **Numbers (rerun on the new exports):** slide 0.000 on all four bodies, IK miss 0, toe walking down +0.009 to +0.012. Forearm into torso: A 0.031 → 0.000 (33% → 0% of frames), C2 0.083 → 0.041, B 0 → 0 by the ellipse measure. CheckBodies and the full check both PASSED, Play twice SAME. EditMode 695 = 694/0/1.
- **Frank:** textured B reads very dark in the review light (black gear, the near-white sun at 1.0). That is fine for judging shape. For the dusk look, Art may want a lighter base colour, per the washed-out-look rule.

# Step 2d (arms turn out only beside the hip, why B reads black, prints on Core SnowPrints): Coder 3, Thu 10 Dec 2026

## Watch first
- `ANIM-1_arms_before.mp4` → `ANIM-1_arms_after.mp4`: front view, walk then run, on the mannequin, A, B and C2. Before = the old constant hand push (elbows out like carrying buckets). After = the new upper-arm turn.
- Stills, front view, 3x2 frames per sheet, layer OFF vs ON: `bodies/arms_before/` and `bodies/arms_after/`, `<body>_{walk|run}_front_arms_{OFF|ON}.png`.
- `06_prints_trench.png`: the snow trench made by the new fine prints.

## 1. Arm spread, redone
- The torso is now measured per side: a 24-sector rim (97th percentile of the mesh in the band 15-65% up the torso), instead of one ellipse. Thin sectors fall back to the ellipse.
- Each frame, after the animation: the elbow, mid forearm, wrist and fist are tested against that rim. Only if one is inside it, the **upper arm turns out** just enough to clear it plus 1.5 cm (elbow stays close, the arm turns from the shoulder). It turns out at once and eases back in.
- The push fades to 0 over the last 35% of the torso depth, front and back, so a hand in front of or behind the body is left alone. The old hand-IK push is gone.
- Cap 20°. Settings in `AnimSettings.asset` → Arms. No per-body numbers.
- **Mannequin: 0.0° on every frame, so it is unchanged.**
- Forearm into the torso, layer off → on (walk + run, flat):

| body | deepest in (m) | frames > 1 cm in | most turned out L/R |
|---|---|---|---|
| mannequin | 0.000 → 0.000 | 0% → 0% | 0.0 / 0.0° |
| A | 0.151 → 0.051 | 94% → 51% | 20 / 20° (cap) |
| B | 0.087 → 0.024 | 52% → 1% | 20 / 16.8° |
| C2 | 0.182 → 0.085 | 98% → 59% | 20 / 20° (cap) |

- **Frank:** B is fixed. A and C2 hit the 20° cap and still clip on about half the frames: their coats are wider than an arm swing allows. Raising the cap brings back the bucket look. The real fix for these is an arm-swing clip that keeps the hands further out (UAL 2, item 3) or a slimmer coat at the hip.

## 2. Why textured B reads almost black
- **Ours, checked and correct:** the map is sRGB, the project is linear, the shader is URP Lit, smoothness 0.15, metallic 0. Tripo gave only a colour map, so there is no normal map to get wrong.
- **Ours, fixed:** the review sun sat behind the body, so the front was in shade. It now sits over the camera's shoulder (`reviewSunFromCamera`, pitch 40°, yaw 35°). B's screen brightness went from 0.059 to 0.125 (a white body in the same light: 0.38 → 0.60).
- **The texture itself (Art):** B's base colour has a linear albedo median of **0.021** (mean 0.064, 90th percentile 0.162). That is close to coal. It keeps only 16-30% of the light a white body gets. No light setting fixes that. Suggest a base colour around 0.15-0.25 linear for the gear, per the washed-out-look rule. A uses the same map, so it has the same issue.

## 3. UAL 2 (trudge + tool swing)
- **Not started.** It needs the director's yes to download (about 17 MB, CC0, from itch.io). I asked in my chat and there is no answer yet.

## 4. Prints on Core SnowPrints (move3 merged)
- Trunk `2c544c11` (S0-MOVE-3) is merged in.
- `AnimRig.Press(ankle, ball of foot)` now presses a heel-to-tip box through `SnowPrints.PressBox` down to the sole height (with `finePrints` on; the old `ChangeSnow` path stays behind the setting). The box shape comes from the foot bones (heel 35%, tip 45%, width 45% of the foot length). No body numbers.
- Snow ON run: 31 prints, 103 fine points pressed.
- **Frank:** at 0.1 m cells the prints read as wedge-shaped cuts, not boot shapes (`06_prints_trench.png`). That is the grid size, not the press. A soft edge (press falloff) would help. That is a Core call, so I left it.

## Numbers and checks
- Full `AnimCheck.Check` with videos: **PASSED, 0 errors.** Slide 0.000 on all bodies. Foot lock 0.000. Play twice: SAME, 0 edits. Main video 28.7 s, bodies 77.9 s.
- Anim tests 12/12 (two new: clearance only beside the torso and only as much as needed; the rim catches what sticks out of the ellipse).
- Full EditMode suite on knobs.csv as committed (`_Game/Resources/Data/knobs.csv`, unchanged): **701 = 700 passed / 0 failed / 1 ignored.**

## Core changes
- None. SnowPrints is used as move3 left it.

# Step 2e (the director's notes on the bodies video): Coder 3, Thu 10 Dec 2026

## Watch first
- `ANIM-1_feel.mp4` (default body A2b, review light). It covers deep snow at 0.30 / 0.50 / 0.75 m with the gait OFF then ON, the code-made plough against the UAL 2 clip, the dark texture against the light one, the run with heavy OFF then ON, and the walk at load 0 / 0.5 / 1.
- Contact sheets (6 moments per stride) in `feel/`:
  - `A_deep_<cm>_gait_{OFF|ON}` and `A2_...` for deep snow.
  - `A2b_plough_{code|clip}_{side|front}` for the plough.
  - `A2b_run_heavy_{OFF|ON}` and `A_run_heavy_...` for the run.
  - `A2b_walk_load_{0|50|100}` for the load.
  - `A2b_texture_{dark|light}` for the texture.
- `ANIM-1_main.mp4` and `ANIM-1_bodies.mp4` are re-made, and the main one now uses A2b.

## How to play (new keys)
| Key | What it does |
|---|---|
| F7 | Cycles reference, A, A2, A2b, B, C2. Play starts on **A2b** (`defaultBody`). |
| F10 | Deep snow gait (capped lift + plough). Off = the old high knees. |
| F11 | Heavy run. |
| - / = | Pack load / fatigue, 0..1 in quarters (`feel.load`, default 0.5; the game can drive it later). |
| F12 | UAL 2 plough clip. |
| T | Light / Art's own texture. |

## (a) Deep snow: "the foot rises too high to be physically possible"
**Cause:** the old high knees lifted the swinging foot 1.3 × the sink on top of the clip's own swing. In 0.5 m of loose snow the sole rose to **1.9 knee heights** and the knee came **0.37 m over the hip**.

**Fix:**
- A swinging sole never rises above the standing leg's knee height. The knee bone over the sole is measured from each body's own leg bones in the rest pose.
- When the loose snow is deeper than the foot can clear, the walk blends into a **plough**:
  - no lift, and the sole stays under the snow's surface (at most 0.6 of the loose depth over the firm ground);
  - steps 0.6 of their length;
  - the body leans 10° more forward, and the shoulders twist up to 7° against the leading leg.
- The blend is by loose depth over the knee height, from 0.55 (start) to 0.9 (full). No per-body numbers.

**Numbers, 0.5 m loose snow, OFF → ON:**

| body | swinging sole (knee heights) | knee over hip (m) | slide |
|---|---|---|---|
| A2 | 1.92 → 0.57 | +0.37 → −0.24 | 0.000 |
| B | 1.97 → 0.59 | +0.37 → −0.29 | 0.000 |
| mannequin | 1.68 → 0.50 | +0.32 → −0.26 | 0.000 |

At 0.75 m the same holds: sole 0.56, knee −0.25.

**For Coder 4: where the switch happens.**

| | loose depth / leg length | A2 (leg 0.76 m, knee 0.45 m) |
|---|---|---|
| plough starts | **0.31-0.34** | 0.25 m |
| plough full | **0.51-0.56** | 0.40 m |

Put the extra drag into the movement rule over this same depth / leg band. I did not change Core.

**Frank:**
- The mover still walks 1.5 m/s in deep snow, so the short plough steps run at the cadence cap (×2.1). It looks busy, not heavy. Once Core slows the walker in deep snow (about 0.5-0.7 m/s at full plough would read right), the cadence drops on its own.
- Side view in deep snow hides the legs under the snow surface. That is correct, but it is hard to judge. The front sheets show more.

## (b1) Heavy run (F11)
- Hips bounce **0.23 → 0.12 m**; hips sit lower (0.65-0.77 m over the root instead of 0.64-0.87 m).
- Steps are 0.85 of their length (shorter flight), and the upper body leans 7° forward.
- Arms swing 0.6 of the clip's swing.
- "No foot held" frames: 67% → 58%.
- **Frank:** the clip's high heel kick behind is still there (`A2b_run_heavy_ON`), and that is most of what still reads as floaty. The next step would be to cap the back foot's height when running, like the deep-snow cap. Not done this round.

## (b2) Walk under a load (- / =)
- `feel.load` 0..1: the upper body leans forward from the spine (up to 12°), the hips sit up to 3% of the leg lower, steps are up to 8% shorter, and the arms swing up to 35% less.
- It applies walking and running, and the game can drive it later (pack weight, fatigue).

## Bodies
- **A2** (A's weights, B's foot joints): Humanoid 52/55, the same foot numbers as A and B. Slide 0.000, toe walking down +0.011, IK miss 0, toes in the ground 0.000.
- **A2b** (cables cut free): the same. It is the default.
- Arms on A2b: forearm into the torso 0.145 → 0.061 m, 94% → 46% of frames, at the 20° cap. The coat is wider than an arm swing allows.
- **Textures:** Art's new real PNGs were re-copied for A, A2, A2b and B. A2/A2b wear `BodyA2_basecolor_light.png` by default; T switches to Art's own dark map. The light map reads grey and sits in the scene (`A2b_texture_light`).

## Item 3: UAL 2 (downloaded by the Lead on the director's yes)
- `Reference/UAL2_Standard_RM.fbx` and `UAL2_License_CC0.txt` (CC0).
- 43 clips. The ones that fit:

| want | clip |
|---|---|
| trudge / wade | `Zombie_Walk_Fwd_Loop` (0.95 m/s) |
| loaded walk | `Walk_Carry_Loop` (0.56 m/s, arms carry in front) |
| tired walk | none made for it; Walk_Carry or the zombie walk come closest |
| tool swing | `TreeChopping_Loop` (0.97 s); also `Farm_Harvest`, `Melee_Hook`, `Sword_Regular_A/B/C`, `OverhandThrow` |
| heavy run | none (so the heavy run stays code-made) |

- The zombie walk is now blended into the walk slot by a `Plough` parameter (`AnimSceneTools.AddUal2`, F12).
- **Side by side** (`A2b_plough_clip_*` against `A2b_plough_code_*`): the clip hunches the whole body forward like a zombie, and its feet **slide 0.42-0.58 m/s**. Its contact does not match our plant detection, because its feet hardly lift.
- The code-made plough slides **0.000** and keeps the person upright.
- **My call:** keep the code-made plough as default. The zombie walk is off on F12 for the director to compare. The tool swing (TreeChopping) is for the gathering work, not wired yet.

## Checks
- Full `AnimCheck.Check` with videos: **PASSED**, 0 errors, Play twice SAME.
- `CheckDeep`: **PASSED**.
- EditMode suite on knobs.csv as committed: **701 = 700 passed / 0 failed / 1 ignored.**

## Core changes
- None.

## Trunk issue, not ours
- `_Survival/World/WorldStreamer.cs:122` has `void Start(long k)`. Unity logs "Script error (WorldStreamer): Start() can not take parameters" on every import.

# Step 2f (heavy run cap + shuffle, the trench made visible, S0-MOVE-4's real deep-snow rule, plough quality): Coder 3, Thu 10 Dec 2026
Trunk 65b1aee0 (S0-MOVE-4) merged in, no conflicts. The full EditMode suite is **708 tests: 707 passed, 0 failed, 1 skipped**. GE.Survival is **89/89**. AnimCheck.Check **PASSED** with 0 errors, and AnimCheck.CheckDeep **PASSED** with 0 errors. `knobs.csv` is as committed.

## 1. Videos under 25 MB
- `tools/anim/make_video.py` takes a size cap, with a default of 22 MB. It encodes 1280x720 and picks the bitrate from the length.
- All four videos are re-made with it: main, layers, bodies, feel.

## 2a. Heavy run (F11)
- **Lean cap:** the torso (hips to neck) leans at most `runLeanCapDeg` 12° forward of this body's own rest pose, measured from the bind pose, so there is no per-body number.
  - A clip that dives further is taken back.
  - The head and neck turn back up by `headUpShare` 0.8 of the over-lean, so the eyes stay level.
- **Shuffle:** bounce kept 0.45 → 0.15 and run stride 0.85 → 0.72.
  - The feet rise only `runFootLift` 0.45 of the clip's rise, and never more than `runFootCapShare` 0.4 of the knee height.
  - The lowest `runFootFreeShare` 0.15 of the knee height stays exactly as the clip has it. Without that, lowering the whole swing broke the foot lock: run flat with the lock on slid 0.29 m/s and the check failed. With it, the plant and the release are the clip's own.

| A2b, 4 m/s | heavy run off | heavy run on |
|---|---|---|
| hip bounce | 0.227 m | **0.066 m** |
| highest sole (of the knee height) | 0.95 | **0.40** |
| torso lean, mean / max over the rest pose | 10° / 13° | 11° / **12° (cap)** |
| head turned back up | 8° | 10° |
| cadence / stride | x0.82 / x0.82 | x1.19 / x0.57 |

- Foot lock with the lock on, per body:
  - walk flat 0.000;
  - run flat 0.019-0.031 m/s, against 0.36-0.57 with the lock off;
  - walk down 0.000;
  - run up 0.000.
- **Frank:** the "both soles off the ground" count reads 100% with the heavy run both off and on, so that meter is not trustworthy, and I did not use it. The sole height and the bounce above are the real numbers. The still is `feel/A2b_run_heavy_side`.

## 2b. Why there was no trench, and the fix
- **Cause:** AnimCheck switched `pressPrints` off for the stills and the video passes, so nothing was ever cut.
- **Fix:** prints are now on in those passes and cleared per body.
- While ploughing (Plough > 0.05), each foot also cuts the fine layer every 4 cm of travel, down to its sole (`ploughTrench`, width `ploughWidthShare` 0.8 of the foot length).
- The new stills are `bodies/<body>_7_trench` (behind and above, 0.5 m of snow) and `feel/A2b_trench_thigh`.
- **Frank:** the cut is clearly visible now, but it reads as a row of deep post-holes, one per step, not a continuous ploughed furrow. The swing between plants cuts too little. Linking the holes into a furrow is the next job if the director wants that look.

## 3. Deep-snow speed: S0-MOVE-4's real rule (the stand-in is deleted)
- Following Coder 4's list:
  - the player Walker gets a `MoveBody` with `MoveSettings.asset` (AnimSettings.move);
  - `Spec = player.Copy()`, with `leg` = **this body's own hip height** (leg length + ankle height, 0.76-0.83 m);
  - `Data` = the valley ground; `Pack` = a new `MovePack`;
  - `Walker.Rules = MoveBody`;
  - switch: `snow.moveRules` (on).
- `SnowDragStandIn` and its test are removed.
- **Not given to Move:** Anim's `SnowPrints`. Move's disc cut would wipe the foot prints, so the trench is cut by the feet instead (2b).
- **Two fixes this needed:**
  1. **The gait read the snow the mover had just packed.** Move packs its own path into the ground (CellEdit.Packed), so the snow under the body read only 0.08 m at 0.5 m of snow, and the plough gait switched off while Move was fully ploughing.
     - Now the body also reads `MoveBody.Loose`: the footprint read under the feet and ahead, the same number that slows it (`BodyRig.PushLoose`).
     - At 0.5 m, A2b's plough went 0.01 → 1.00.
  2. **The checks reused packed snow.** Packing stays in the ground between passes, so later bodies walked on the first body's path.
     - `SetSnowStrip` now unpacks the strip, so every pass starts on fresh snow.
- The HUD shows the S0-MOVE speed share, the plough drag and stamina.

## 4. Plough quality: knee and thigh, A2b, side view, 4 moments across one stride
- The sheets are `feel/A2b_plough_knee_side.png` and `feel/A2b_plough_thigh_side.png`.
- Top row: as seen. Bottom row: the snow hidden, with an orange line at the **untouched** snow's top (read 1 m to the side, because the body packs its own path) and a grey line at the firm ground.

| depth | loose / leg | speed | S0-MOVE share | plough drag | effort | cadence | stride | swinging sole under the snow top | shin leads |
|---|---|---|---|---|---|---|---|---|---|
| knee 0.45 m | 0.59 | **0.68 m/s** | x0.46 | 1.00 | 3.9 | **x2.10** | x0.32 | at least **0.01 m** (just under) | 100% |
| thigh 0.64 m | 0.84 | **0.44 m/s** | x0.30 | 1.00 | 5.5 | **x2.10** | x0.21 | at least **0.11 m** | 100% |

- Deep strips, all bodies, with the gait on:
  - 0.30 m: 1.06-1.14 m/s;
  - 0.50 m: 0.65-0.72 m/s, plough drag 1.00;
  - 0.75 m: 0.30-0.40 m/s.
- **Frank:**
  - At both depths the cadence sits at its cap, x2.10, with very short strides. At 0.3-0.4 m/s that is quick little steps, not the slow exhausted drag the director described.
  - The next tuning is to bring the plough cadence down with speed (raise `ploughStride` 0.6, or cap the cadence by speed) so the steps get slower and longer as the snow deepens.
  - At knee depth the foot only just stays under the surface (0.01 m).

## Core changes
None. Anim's three asmdefs reference `GE.Survival.Move`.

## For Coder 4
- In Anim the plough band now reads `MoveBody.Loose` and `Plough`.
- Packing lives in the ground's edit layer, so a fresh `MovePack` does not clear a path. A tool that resets passes has to unpack the points itself, as `SetSnowStrip` now does.
