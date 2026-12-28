# ANIM-1 round 6: AI reference videos (Wan 2.2 TI2V 5B, local ComfyUI)

## Settings (all clips)
- Model wan2.2_ti2v_5B_fp16 + umt5_xxl_fp8_e4m3fn_scaled + wan2.2_vae (installed, nothing downloaded)
- 1280x704, 121 frames, 24 fps (5.0 s), KSampler uni_pc / simple, 20 steps, cfg 5, ModelSamplingSD3 shift 8
- About 9-10 min per clip on the RTX 5060 Ti (first clip 560 s)
- i2v start images: A2b with the light texture, mid-stride frame of the UAL walk, Blender Eevee, camera 9.5 m away, 82 mm, 2.2 m high, tilted 7.5 deg down; plain grey ground or a white snow plane at 0.62 m (thigh) or a 30% water plane
- Start images: ComfyUI/input/r6_{side|q}_{ground|snow_thigh|snow_knee|water_thigh|water_knee}.png; script tools in the scratchpad (gen.py, sheet.py, start.py)
- Negative prompt: camera movement, pan, zoom, cut, multiple people, extra limbs, merged/swapping legs, morphing, blurry, text, frozen, sliding feet, running, jumping, saturated

## Prompts
Shared parts: MAN = "One man in a heavy grey hooded winter coat, gas mask and a large metal tank backpack"; END = "Whole body in frame from head to feet, static locked-off camera, no camera movement, plain overcast light grey sky, soft even flat light, realistic[, slow motion feel]."
- m1 SNOW: "Side view. MAN wades from the left side of the frame toward the right through deep snow that reaches his upper thighs. He leans far forward and pushes each leg slowly through the heavy snow, arms held out to the sides for balance, body swaying, exhausted, slow heavy steps, snow breaking and piling around his legs. Flat white snow field. END"
- m1 WATER: same with "through clear shallow water up to his thighs, his legs clearly visible through the clear water ... against the water ... small ripples. Flat grey ground."
- m1 MIME: "Side view. On bare flat grey ground, MAN walks ... as if wading through deep snow: he lifts each knee very high, swings the leg forward and plants it heavily, leans far forward, arms held out to the sides for balance, body swaying, exhausted, very slow heavy steps. END"
- q takes: "Side view." replaced by "Front three-quarter view."

## Motion 1: thigh-deep wade (done 15:50; each clip 550-560 s; all mp4 0.3-0.6 MB)
| clip | seed | start | verdict |
|---|---|---|---|
| m1_snow_side_t2v_s1 | 303 | text | BEST SNOW. Reads as a real wade: knee drives up, snow sprays, slow, leaning. Cons: off-model man (darker coat, single round tank), arms forward not out, feet always hidden, little forward travel, frame cut just below the knees by the snow. Eye reference only, not convertible. |
| m1_snow_side_i2v_s2 | 202 | A2b snow | Our model, but he sinks lower and lower and barely moves; legs hidden; mush near the snow line. |
| m1_snow_side_i2v_s1 | 101 | A2b snow (old waist-deep camera) | Snow came up to the waist; dark leg blobs appear and vanish at the snow line. Reject. |
| m1_snow_q_i2v_s1 | 101 | A2b snow q | Sinks into the snow over the clip, dark lumps for legs. Reject. |
| m1_mime_side_i2v_s1 | 101 | A2b ground | BEST LEGS-VISIBLE. Our model, crouched leaning slow step, no leg swaps seen. Cons: knee lift is low (a crouched shuffle, not a wade), walks in place (no left-to-right travel), arms do not go out. |
| m1_mime_side_i2v_s2 | 202 | A2b ground | Same gait; body turns toward camera after 2.6 s (subject drift). Second. |
| m1_mime_q_i2v_s1 | 101 | A2b ground q | Deep crouch shuffle, turns during the clip. Usable as a 3/4 look only. |
| m1_mime_side_t2v_s1 | 303 | text | Plain normal walk, not a wade; off-model. Reject. |
| m1_water_side_i2v_s1 / s2 | 101 / 202 | A2b water | Water does not read (our 30% plane looks like ghost legs); gait is a normal walk with splashes; s2 turns. Reject. |

General: i2v keeps our proportions and the pack but makes timid motion and keeps him in place; text-only moves better but changes the man.

## Round 6b: director says the wade is too slow (16:00)
- fps check: every saved mp4 is 24 fps, 121 frames, 5.04 s, which is Wan 2.2 5B's native rate. Not a playback bug; the model generated slow motion.
- Step count in m1_snow_side_t2v_s1 (frames every 0.25 s): knee drives at about 0.25, 1.5, 2.5, 3.5 and 4.5 s, so about 1.0-1.25 s per drive. But from 2 s on the near leg stays in front and kicks again and again: it is a stuck kick, not alternating legs. About 2 real steps (1 cycle) in 5 s, with no forward travel. The snow spray floats, which is what reads as slow motion.
- Retimed, resampled to 24 fps: m1_snow_side_t2v_s1_x1.5.mp4 (3.4 s, about 0.8 s per drive) and _x2.0.mp4 (2.5 s, about 0.6 s per drive). Frank read: x1.5 is the most believable of the two; x2 makes the spray and the arms twitch like fast-forward. Neither fixes the missing alternation or travel, so a cycle still cannot be cut from it.
- Prompt changes for 6b: "Real-time footage at normal speed, not slow motion", "wide side view", "travels across the frame from the left edge toward the right edge", "taking many continuous steps, about one step per second, never stopping", "brisk steady pace", man smaller in frame. Added to the negative: slow motion, slow-mo, standing still, static pose, walking in place, pausing. Shift 8 and cfg 5 kept; the workflow has no other motion strength control.

### 6b takes (text-only, 1280x704, 121 f, 24 fps, 20 steps, cfg 5, shift 8; time 550 s alone, about 1100 s with the GPU shared)
Prompt core (m1c): "Real-time footage at normal speed, not slow motion. Side view, static tripod camera, no camera movement; the man walks past the camera from left to right. In thigh-deep snow, a man in a heavy grey hooded winter coat and gas mask with a large backpack wades forward with alternating legs, left leg then right leg then left leg, taking many continuous steps, about one step per second, never stopping. Each step he drives his knee up and forward out of the snow, swings the leg forward and plunges it down, leaning forward, arms out to the sides for balance, snow spraying from his legs. Heavy and effortful but a brisk steady pace. Medium-wide shot: the man fills about half the height of the frame, whole body from head to boots always in frame. Plain overcast white sky, soft even light, documentary realism." The legs version swaps the snow for "On bare flat grey concrete ground ... in dark trousers and boots, legs fully visible ... as if wading through thigh-deep snow ... drives his knee up to his waist ... stamps it down".
| clip | seed | steps in 5 s / step time | verdict |
|---|---|---|---|
| m1c_snow_t2v_s707 | 707 | about 8-9 / 0.55 s | BEST WADE SO FAR. Real time, alternating legs, folds forward with arms out at 2.5-3.5 s, snow shin to thigh deep. Cons: faster than a real thigh-deep wade (should be 1.0-1.4 s), faces left, walks on the spot, man about 45% of frame height, off-model. |
| m1c_snow_t2v_s606 | 606 | about 9 / 0.5 s | Real time, alternating, but snow only shin deep, reads as a brisk walk; faces left, on the spot. Legs partly visible. |
| m1c_legs_t2v_s606 | 606 | about 9 / 0.5 s | Ordinary walk, no high knees; small; faces left. Reject. |
| m1b_snow_t2v_s505 | 505 | n/a | "Wide" made him tiny (about 10% of height) and nearly still. Reject. |
| m1b_legs_t2v_s505 | 505 | about 10 / 0.5 s | Walks across the frame in real time, but tiny (about 80 px). Proof that travel is possible, useless for conversion. |
| m1c_legs_t2v_s707 | 707 | about 6 / 0.5 s, stops 2.0-3.5 s | Normal walk, low knees, stops and stoops mid-clip. Reject. |
| m1c_legs_i2v_s606 | 606 | about 8 / 0.6 s | A2b start (our man, our pack). Real time, alternating legs, no swaps seen, slight lean, but low knees: it is a tired walk, not a wade; walks on the spot, faces right. Good candidate for motion 3 (loaded walk) rather than the wade. |
| m1_mime_side_t2v_s2 | 404 | - | Orphan of the stopped batch, not judged. |
Lesson: "real-time / many steps / never stopping" fixes the slow motion, but the 5B model then gives an ordinary walk rhythm; it will not hold a 1+ s heavy step or a waist-high knee.

## Motion 2: knee-deep trudge (real-time prompt)
| clip | seed | steps / step time | verdict |
|---|---|---|---|
| m2_snow_t2v_s606 | 606 | about 9 / 0.5 s | Same as m1c s606: shin-deep brisk walk on the spot, faces left, slight lean, little knee lift. Seed sets the look more than the prompt does. Weak. |
| m2_snow_t2v_s707 | 707 | about 9 / 0.55 s | BEST m2 SNOW. Faces right, snow knee deep, knee lifts out of the snow each step, forward lean, real time, alternating. Cons: man small (about 20% of frame height), off-model, a bit faster than the 0.8-1.0 s target, legs half hidden. |
| m2_legs_t2v_s606 | 606 | about 9 / 0.5 s | Ordinary walk, faces right, no knee lift. Reject. |

## Motion 3: loaded walk on firm ground (real-time prompt)
| clip | seed | steps / step time | verdict |
|---|---|---|---|
| m3_loaded_t2v_s707 | 707 | about 9 / 0.55 s | Faces right, hunched under a big pack, short strides, close to the 0.6 s target. Small (about 20% of frame height), off-model. |
| m3_loaded_t2v_s606 | 606 | about 9 / 0.5 s | Small, upright normal walk, faces left. Weak. |
| m1c_legs_i2v_s606 | 606 | about 8 / 0.6 s | (from the wade queue) OUR A2b, real time, alternating, slight lean; the best m3 candidate so far. |
| m3_loaded_i2v_s606 | 606 | about 4 / 0.6 s, then stops | OUR A2b, real time, slight lean; walks 0-2.25 s then stands feet together to the end. Weaker than m1c_legs_i2v_s606. |
| m2_legs_i2v_s606 | 606 | about 5 / 0.6 s | A2b start; near-identical to m1c_legs_i2v_s606 (same seed + start frame): ordinary walk, knees low, no knee-deep gait. Reject as m2. |

## Round 6c: Wan 2.2 14B T2V (approved download, 10 Dec)
Setup: stock two-stage (high-noise model steps 0..half, low-noise model the rest), KSamplerAdvanced euler/simple, shift 8, umt5_xxl fp8, wan_2.1 VAE, 832x480, 81 frames, saved at 16 fps (5.06 s). Plain = 20 steps cfg 3.5; LoRA = lightx2v 4-step v1.1 (high + low), 4 steps cfg 1. Script scratchpad r6/gen14.py.
Times (GPU to itself): LoRA about 160 s per clip; plain about 1150 s per clip (7x).
| clip | mode | steps / step time | verdict |
|---|---|---|---|
| w14_snow_lora_s11 | LoRA | about 4 / 0.7 s, then stops | Big (about 70% of frame), strong knee drive, real time. "Tripod" in my prompt put a tripod in shot; he stops at it from 3 s; blue sky, hard sun. LoRA did not flatten the motion. |
| w14_snow_plain_s11 | plain | about 3 / 1.0 s, then nearly frozen from 3.25 s | BEST WADE SO FAR. Overcast white, deep snow, heavy lean, arms out, trailing leg dragged out of the snow, about 1.0 s per step (on target). Cons: snow spray hides the knees, motion dies in the last 1.75 s, off-model, about 65% of frame. Same (tripod) prompt as the LoRA take, yet no tripod. |
| w14b_snow_lora_s11 | LoRA, fixed prompt | about 5 / 0.6 s, frozen mid-stride from 3.5 s | No tripod now. Walks in from the left and travels across the frame (good for root motion), strong knee drive, but the snow is only shin-deep, steps too quick, and the LoRA again ignores 'overcast white' (dramatic cloud sky, backlit). Same freeze after about 3 s as both s11 takes: a 14B pattern at 81 frames. |
| w14_legs_lora_s11 | LoRA, tripod prompt, legs | about 5 / 0.7 s, stops from 3.6 s | Small (about 40% of frame), ordinary walk, low knees; odd striped ground. Reject. |
| w14b_legs_lora_s11 | LoRA, fixed prompt, legs | about 8 / 0.6 s, whole clip | Keeps walking the whole clip (good) but an ordinary walk, low knees, small, sunny sky. Not the wade gait. Reject. |

### 6c search (LoRA, 4 steps, about 160 s each; LoRA ignores "overcast", so motion only)
| clip | steps / step time | verdict |
|---|---|---|
| w14c_A_lora_s33 | about 4 / 0.9 s, slows from 3.6 s | Deep plunging steps, knee drive, but small (about 35%), high camera angle, hard sun. |
| w14c_B_lora_s33 | about 5 / 0.9 s, keeps stepping to 5 s | Knee-deep, knees clearly visible lifting high, little spray. Small (about 35%), high camera angle, hard sun. Candidate for plain. |
| w14c_L_lora_s33 | about 8 / 0.6 s | Ordinary walk on ice. Reject. |
| w14c_A_lora_s44 | about 4 / 0.7 s, frozen from 3.6 s | Deep plunging steps, knee lifts visible; small, high angle. |
| w14c_B_lora_s44 | about 4 / 0.7 s, frozen from 3.6 s | Knee lifts visible, sunny cloud sky, small. Freezes like most 14B takes. |
| w14c_L_lora_s44 | about 8 / 0.6 s | Ordinary brisk walk on ice. Reject. The "mimed on bare ground" prompt fails on both seeds: the model turns it into a normal walk. The knee-deep B prompt is the better legs-visible route. |
| w14c_A_lora_s55 | about 4 / 0.9 s, holds from 3.6 s | BEST LoRA. Bigger (about 55%), near-white scene, deep plunging steps, knee lifts and legs mostly visible, heavy lean, arms out. Same late freeze. Sent to plain. |
| w14c_B_lora_s55 | about 6 / 0.8 s, keeps going | More upright, smaller gestures. Second choice. |
| w14c_A_plain_s55 | plain 20 steps, 1160 s | about 4 / 0.9-1.0 s, holds from 3.5 s | IMPROVEMENT on the approved take: same gait family, overcast white scene, about 65% of frame, knees visible as they drive up (less spray), trailing leg drags out, arms out, heavy lean. Cons: still freezes after about 3.4 s, camera slightly above and a touch three-quarter, off-model. Converter files: w14c_wade_s55_conv_full5s.mp4, w14c_wade_s55_conv_loop3.mp4 (0-3.4 s x3). |
| w14c_B_plain_s33 | plain 20 steps, 1190 s | about 4 / 1.0 s, frozen from 3.5 s | BEST LEGS-VISIBLE so far: snow only boot-deep, both legs fully visible, high knee lift every step, alternating, about 1.0 s per step. Cons: small (about 45% of frame), arms tucked in rather than out, more upright than the approved take, on the spot, freezes after 3.4 s, off-model. Converter files: w14c_wadelegs_s33_conv_full5s.mp4, w14c_wadelegs_s33_conv_loop3.mp4. |

## Round 6e (11 Dec 00:05): knee-deep trudge + loaded walk on the 14B
Prompts in the scratchpad batch14e.sh (T = shin-deep trudge, 0.9 s steps asked; W = loaded walk on packed snow, 0.6 s steps asked). LoRA 4-step about 160-190 s, plain 20-step about 1290 s.
| take | setting | steps / pace | verdict |
|---|---|---|---|
| w14e_T_lora_s33 | LoRA | about 3 strides, about 0.5 s | clear trailing-foot drag, lean, low arms; sunny; freezes 3.25 s |
| w14e_T_lora_s44 | LoRA | about 0.6 s | shin-deep, legs visible; freezes 3.0 s |
| w14e_T_lora_s55 | LoRA | about 0.5-0.6 s | best lean + visible legs -> picked for plain |
| w14e_T_lora_s66 | LoRA | about 0.6 s | different suit (khaki), knees-deep drag; freezes 3.25 s |
| w14e_W_lora_s33 | LoRA | about 0.5 s | one man, legs fully visible, hands on straps, about 4 s of motion -> picked for plain |
| w14e_W_lora_s44 | LoRA | about 0.6 s | sunset sky; freezes 3.25 s |
| w14e_W_lora_s55 | LoRA | - | REJECT: two men |
| w14e_T_plain_s55 | plain | about 0.6-0.75 s, moves till 3.25 s | overcast white, shin-deep, lean mild, small (about 40% of frame), feet partly in snow. Converter: w14e_trudge_s55_conv_full5s / _loop3 (0-3.25 s) |
| w14e_W_plain_s33 | plain | about 0.5 s, moves till 3.5 s | BEST WALK: overcast, legs and boots fully visible on packed snow, hands at straps, slight lean. Converter: w14e_walk_s33_conv_full5s / _loop3 (0-3.5 s) |
Still true: every 14B take freezes after about 3-3.5 s; none reaches the slow 0.8-1.0 s trudge pace.
