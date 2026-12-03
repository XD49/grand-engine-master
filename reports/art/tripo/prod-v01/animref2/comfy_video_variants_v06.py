"""Animation reference v06: 4 Wan 2.2 I2V 14B variants per move from the director-approved idle v05 (idle_v05/idle_pose_*_v05.png, office/art 35ecaf85).
Director: "we can afford to have multiple generations as an option for our animation, and choose the best one."
  smash / punch : 3/4 view, idle as BOTH first and last frame (WanFirstLastFrameToVideo), 81 frames @ 16 fps
  walk          : side view, idle as first and last frame (walks in place, stays in profile)
Each variant v1-v4 has its own seed and slightly different prompt wording (GM's verdict on v05 folded in).
Same Wan 14B settings as v05: fp8_scaled high + low noise experts + lightx2v 4-step LoRAs, 2 + 2 steps euler, cfg 1, shift 5, 480 x 480. Own GPU, no credits.
Run: python comfy_video_variants_v06.py <smash|punch|walk> <1-4>
Writes (refuses to overwrite): animref2/refs6/wan14b_<move>_<view>_v<n>_s<seed>/ frame pngs, .mp4, job.json (prompt, GPU minutes, peak VRAM MiB).
Prompts hold no names, paths or personal details.
"""
import json, os, sys, time, shutil, glob, urllib.request, uuid, subprocess, threading
HERE = os.path.dirname(os.path.abspath(__file__)); API = "http://127.0.0.1:8188"
COMFY_OUT = os.path.join(os.environ["USERPROFILE"], "Documents", "ComfyUI", "output")
model, move, var = "wan14b", sys.argv[1], int(sys.argv[2]); view = "side" if move == "walk" else "threeq"
assert move in ("smash", "punch", "walk") and var in (1, 2, 3, 4)
seed = {"smash": 610, "punch": 620, "walk": 630}[move] + var
SIZE = 480
tag = "%s_%s_%s_v%d_s%d" % (model, move, view, var, seed); OUT = os.path.join(HERE, "refs6", tag)
if os.path.exists(OUT): sys.exit("exists: never overwrite " + OUT)
START = END = os.path.join(HERE, "idle_v05", "idle_pose_%s_v05.png" % view)
use_end = True                                                  # every move starts and ends in the approved idle
BASE = ("A heavy stocky rusted iron machine creature with a huge spiked hammer for its right arm and a small claw for its left arm, "
        "short thick legs. It has no neck and no snout: its face is one flat armored plate with a thin glowing red slit. It stays a rigid metal machine. ")
TAIL = (" It keeps facing the same direction the whole time and never turns toward the camera. Locked camera, static shot, the camera does not move "
        "and does not follow it. Plain flat grey background. Full body always in view. Slow heavy weighty motion.")
IDLE = ("It starts in a heavy idle: the huge hammer arm hangs down with the hammer block resting on the ground at its side, "
        "its body leaning a little to the other side to carry the weight, the claw arm hanging loose, both feet planted flat on the ground. ")
SM = [  # GM: keep the forward lift and the straight-overhead top; downswing straight down in front on the hammer side, no body twist
    "It heaves the hammer forward off the ground, raises it straight up high over its head with its torso leaning back, holds it there for a moment, then brings it "
    "straight down in front of itself and smashes it flat into the ground, knees bending with the impact. Then it drags the hammer back along the ground and lets it "
    "settle to rest at its side, leaning exactly as at the start, both feet flat on the ground.",
    "First the hammer block lifts off the ground, then the arm swings it up until it points straight at the sky. The body leans back under the weight. The hammer "
    "falls straight down in front of it on the same side, without the body turning, and slams flat onto the ground; the torso folds forward over it and the small "
    "claw swings back for balance. A short hold, then it drags the hammer back to rest on the ground at its side, both feet planted the whole time.",
    "Slowly it lifts the huge hammer up over its head, arm straight up, torso leaning back, claw hanging loose. Then a fast heavy drop: the hammer comes straight down "
    "in front of it and crashes flat into the ground. It stays bent over the hammer for a moment, knees bent, then pulls the hammer back along the ground to rest "
    "at its side, exactly as at the start. Its feet never move.",
    "It drags the hammer forward, heaves it up and raises it high above its head, pausing at the top. Then it slams it straight down onto the ground in front of it "
    "in one hard chop, its whole upper body folding forward over the hammer, without twisting or turning away. It holds the impact, then slowly drags the hammer "
    "back and lets it rest on the ground at its side, both feet flat on the ground.",
]
PU = [  # GM: v05 was a floaty reach; want chamber back by the hip, torso turns to the claw side, fast jab, short hold, back; hammer stays rested
    "The hammer stays resting on the ground the whole time. It pulls its small claw arm far back beside its hip, turns its upper body toward the claw side, then jabs "
    "the claw straight forward fast and hard, the forearm shooting out like a piston to full reach. It holds it out for a moment, then pulls it back and lets the "
    "claw hang loose again, exactly as at the start. Both feet stay planted flat on the ground.",
    "The heavy hammer stays planted on the ground as a counterweight. The small claw arm cocks back tight by its side, the body winds up and twists toward that side, "
    "then the claw snaps forward in a sudden hard punch, fully extended. A short hold at full reach, then the claw draws back and hangs loose as at the start. "
    "Its feet never move.",
    "With the hammer resting on the ground, it draws its small claw arm back behind it, leans its torso into the punch and fires the claw forward in one quick sharp "
    "strike, arm fully straight. It freezes at full reach for a moment, then pulls the claw back and relaxes into the idle again. Both feet flat on the ground "
    "the whole time.",
    "The hammer arm stays down, its hammer block resting on the ground. It chambers its small claw back by its hip, then lunges its upper body forward and punches "
    "the claw out fast like a piston, hitting hard at full reach, holds it there, and pulls it back to hang loose exactly as at the start. Both feet stay planted.",
]
WK = [  # GM look call: a lopsided 3-beat "crutch walk": left foot, right foot, then the hammer swings forward and plants like a third foot
    "Seen exactly from the side, always in profile. It walks in place on the spot with a heavy lopsided limp: one thick leg steps, then the other, then the huge "
    "hammer lifts a little, swings forward and plants on the ground like a third foot, taking its weight, again and again. Its head stays low, the claw swings loose. "
    "It never moves toward the camera and ends in the same idle pose as at the start.",
    "Seen exactly from the side, always in profile. It limps forward on the spot like a gorilla on its knuckles: left foot, right foot, then it leans onto the huge "
    "hammer, which swings forward and plants on the ground like a crutch. Every step lands heavily. It stays in the same place and ends in the same idle pose.",
    "Seen exactly from the side, always in profile. A slow, heavy three-beat walk in place: step, step, then the hammer swings forward and thuds down onto the "
    "ground like a third leg, its body dipping onto it. The claw arm swings loosely, the head stays low and forward. It never turns and ends in the idle pose as at the start.",
    "Seen exactly from the side, always in profile. It walks on the spot with heavy stomping steps, using its huge hammer like a walking stick: after every two "
    "steps the hammer lifts, swings forward and plants on the ground to carry its weight. Feet plant flat and heavy. It stays in place and ends in the idle pose.",
]
MOVES = {"smash": IDLE + SM[var - 1], "punch": IDLE + PU[var - 1], "walk": IDLE + WK[var - 1]}
NEG = ("camera movement, zoom, pan, cut, blurry, melting, morphing body, distorted limbs, extra limbs, extra arms, deformed, flicker, "
       "text, watermark, low quality, cartoon, human, person")
pos = BASE + MOVES[move] + TAIL

def call(path, data=None, ctype="application/json"):
    req = urllib.request.Request(API + path, data=data, headers={"Content-Type": ctype} if data else {})
    return json.loads(urllib.request.urlopen(req, timeout=120).read() or b"{}")
def upload(path, name):
    bnd = uuid.uuid4().hex
    body = (("--%s\r\nContent-Disposition: form-data; name=\"image\"; filename=\"%s\"\r\nContent-Type: image/png\r\n\r\n" % (bnd, name)).encode()
            + open(path, "rb").read() + ("\r\n--%s\r\nContent-Disposition: form-data; name=\"overwrite\"\r\n\r\ntrue\r\n--%s--\r\n" % (bnd, bnd)).encode())
    return call("/upload/image", body, "multipart/form-data; boundary=" + bnd)["name"]
def blender_running():   # the GPU is shared: wait until no Blender render is on it before queueing a clip
    return "blender.exe" in subprocess.run(["tasklist", "/FI", "IMAGENAME eq blender.exe"], capture_output=True, text=True).stdout.lower()
tw = time.time()
while blender_running():
    if time.time() - tw > 3 * 3600: sys.exit("blender still running after 3 h, not queueing")
    time.sleep(20)
print("GPU free of Blender after %.1f min wait" % ((time.time() - tw) / 60), flush=True)
img_s = upload(START, "kna_idle_%s_v05.png" % view); img_e = img_s if use_end else None
prefix = "kna_var6/" + tag
def img(nid, name): return {nid: {"class_type": "LoadImage", "inputs": {"image": name}},
                            nid + "s": {"class_type": "ImageScale", "inputs": {"image": [nid, 0], "upscale_method": "lanczos", "width": SIZE, "height": SIZE, "crop": "disabled"}}}
def save(images, fps): return {"90": {"class_type": "SaveImage", "inputs": {"images": images, "filename_prefix": prefix}},
                               "91": {"class_type": "CreateVideo", "inputs": {"images": images, "fps": float(fps)}},
                               "92": {"class_type": "SaveVideo", "inputs": {"video": ["91", 0], "filename_prefix": prefix, "format": "mp4", "codec": "auto"}}}
G = {}
if model == "wan5b":
    FR, FPS, INFO = 121, 24, dict(quant="fp16", steps=30, cfg=5.0, sampler="uni_pc/simple", shift=8.0)
    G.update(img("7", img_s)); G.update({
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan2.2_ti2v_5B_fp16.safetensors", "weight_dtype": "default"}},
        "2": {"class_type": "ModelSamplingSD3", "inputs": {"model": ["1", 0], "shift": 8.0}},
        "3": {"class_type": "CLIPLoader", "inputs": {"clip_name": "umt5_xxl_fp8_e4m3fn_scaled.safetensors", "type": "wan", "device": "default"}},
        "4": {"class_type": "VAELoader", "inputs": {"vae_name": "wan2.2_vae.safetensors"}},
        "5": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": pos}},
        "6": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": NEG}},
        "9": {"class_type": "Wan22ImageToVideoLatent", "inputs": {"vae": ["4", 0], "width": SIZE, "height": SIZE, "length": FR, "batch_size": 1, "start_image": ["7s", 0]}},
        "10": {"class_type": "KSampler", "inputs": {"model": ["2", 0], "seed": seed, "steps": 30, "cfg": 5.0, "sampler_name": "uni_pc", "scheduler": "simple",
                                                    "positive": ["5", 0], "negative": ["6", 0], "latent_image": ["9", 0], "denoise": 1.0}},
        "11": {"class_type": "VAEDecode", "inputs": {"samples": ["10", 0], "vae": ["4", 0]}}})
    G.update(save(["11", 0], FPS))
elif model == "wan14b":
    FR, FPS, INFO = 81, 16, dict(quant="fp8_scaled + lightx2v 4-step LoRA", steps="2 high + 2 low", cfg=1.0, sampler="euler/simple", shift=5.0)
    G.update(img("7", img_s))
    if use_end: G.update(img("8", img_e))
    G.update({
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan22_14b_fp8\\wan2.2_i2v_high_noise_14B_fp8_scaled.safetensors", "weight_dtype": "default"}},
        "1b": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan22_14b_fp8\\wan2.2_i2v_low_noise_14B_fp8_scaled.safetensors", "weight_dtype": "default"}},
        "1l": {"class_type": "LoraLoaderModelOnly", "inputs": {"model": ["1", 0], "lora_name": "wan22_14b_lightx2v\\wan2.2_i2v_lightx2v_4steps_lora_v1_high_noise.safetensors", "strength_model": 1.0}},
        "1bl": {"class_type": "LoraLoaderModelOnly", "inputs": {"model": ["1b", 0], "lora_name": "wan22_14b_lightx2v\\wan2.2_i2v_lightx2v_4steps_lora_v1_low_noise.safetensors", "strength_model": 1.0}},
        "2": {"class_type": "ModelSamplingSD3", "inputs": {"model": ["1l", 0], "shift": 5.0}},
        "2b": {"class_type": "ModelSamplingSD3", "inputs": {"model": ["1bl", 0], "shift": 5.0}},
        "3": {"class_type": "CLIPLoader", "inputs": {"clip_name": "umt5_xxl_fp8_e4m3fn_scaled.safetensors", "type": "wan", "device": "default"}},
        "4": {"class_type": "VAELoader", "inputs": {"vae_name": "wan21_vae\\wan_2.1_vae.safetensors"}},
        "5": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": pos}},
        "6": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": NEG}},
        "9": ({"class_type": "WanFirstLastFrameToVideo", "inputs": {"positive": ["5", 0], "negative": ["6", 0], "vae": ["4", 0], "width": SIZE, "height": SIZE,
                                                                    "length": FR, "batch_size": 1, "start_image": ["7s", 0], "end_image": ["8s", 0]}} if use_end else
              {"class_type": "WanImageToVideo", "inputs": {"positive": ["5", 0], "negative": ["6", 0], "vae": ["4", 0], "width": SIZE, "height": SIZE,
                                                           "length": FR, "batch_size": 1, "start_image": ["7s", 0]}}),
        "10": {"class_type": "KSamplerAdvanced", "inputs": {"model": ["2", 0], "add_noise": "enable", "noise_seed": seed, "steps": 4, "cfg": 1.0, "sampler_name": "euler",
                                                            "scheduler": "simple", "positive": ["9", 0], "negative": ["9", 1], "latent_image": ["9", 2],
                                                            "start_at_step": 0, "end_at_step": 2, "return_with_leftover_noise": "enable"}},
        "10b": {"class_type": "KSamplerAdvanced", "inputs": {"model": ["2b", 0], "add_noise": "disable", "noise_seed": seed, "steps": 4, "cfg": 1.0, "sampler_name": "euler",
                                                             "scheduler": "simple", "positive": ["9", 0], "negative": ["9", 1], "latent_image": ["10", 0],
                                                             "start_at_step": 2, "end_at_step": 4, "return_with_leftover_noise": "disable"}},
        "11": {"class_type": "VAEDecode", "inputs": {"samples": ["10b", 0], "vae": ["4", 0]}}})
    G.update(save(["11", 0], FPS))
elif model == "ltx23":
    FR, FPS, INFO = 121, 24, dict(quant="fp8 (distilled)", text_encoder="gemma 3 12B fp8_scaled", steps=8, cfg=1.0, sampler="euler_ancestral, manual sigmas",
                                  guide_strength=0.7)
    CK = "ltx23_fp8\\ltx-2.3-22b-distilled-fp8.safetensors"
    G.update(img("7", img_s))
    if use_end: G.update(img("8", img_e))
    G.update({
        "1": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": CK}},
        "2": {"class_type": "LTXVAudioVAELoader", "inputs": {"ckpt_name": CK}},
        "3": {"class_type": "LTXAVTextEncoderLoader", "inputs": {"text_encoder": "gemma3_12b_fp8\\gemma_3_12B_it_fp8_scaled.safetensors", "ckpt_name": CK, "device": "default"}},
        "5": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": pos}},
        "6": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": NEG}},
        "12": {"class_type": "LTXVConditioning", "inputs": {"positive": ["5", 0], "negative": ["6", 0], "frame_rate": float(FPS)}},
        "13": {"class_type": "EmptyLTXVLatentVideo", "inputs": {"width": SIZE, "height": SIZE, "length": FR, "batch_size": 1}},
        "14": {"class_type": "LTXVPreprocess", "inputs": {"image": ["7s", 0], "img_compression": 25}},
        "15": {"class_type": "LTXVAddGuide", "inputs": {"positive": ["12", 0], "negative": ["12", 1], "vae": ["1", 2], "latent": ["13", 0], "image": ["14", 0],
                                                       "frame_idx": 0, "strength": 0.7}},
    })
    last = "15"
    if use_end:
        G["16"] = {"class_type": "LTXVPreprocess", "inputs": {"image": ["8s", 0], "img_compression": 25}}
        G["17"] = {"class_type": "LTXVAddGuide", "inputs": {"positive": ["15", 0], "negative": ["15", 1], "vae": ["1", 2], "latent": ["15", 2], "image": ["16", 0],
                                                           "frame_idx": -1, "strength": 0.7}}
        last = "17"
    G.update({
        "20": {"class_type": "LTXVEmptyLatentAudio", "inputs": {"audio_vae": ["2", 0], "frames_number": FR, "frame_rate": FPS, "batch_size": 1}},
        "21": {"class_type": "LTXVConcatAVLatent", "inputs": {"video_latent": [last, 2], "audio_latent": ["20", 0]}},
        "22": {"class_type": "RandomNoise", "inputs": {"noise_seed": seed}},
        "23": {"class_type": "CFGGuider", "inputs": {"model": ["1", 0], "positive": [last, 0], "negative": [last, 1], "cfg": 1.0}},
        "24": {"class_type": "SamplerEulerAncestral", "inputs": {"eta": 0.0, "s_noise": 1.0}},
        "25": {"class_type": "ManualSigmas", "inputs": {"sigmas": "1., 0.99375, 0.9875, 0.98125, 0.975, 0.909375, 0.725, 0.421875, 0.0"}},
        "26": {"class_type": "SamplerCustomAdvanced", "inputs": {"noise": ["22", 0], "guider": ["23", 0], "sampler": ["24", 0], "sigmas": ["25", 0], "latent_image": ["21", 0]}},
        "27": {"class_type": "LTXVSeparateAVLatent", "inputs": {"av_latent": ["26", 1]}},
        "28": {"class_type": "LTXVCropGuides", "inputs": {"positive": [last, 0], "negative": [last, 1], "latent": ["27", 0]}},
        "29": {"class_type": "VAEDecodeTiled", "inputs": {"samples": ["28", 2], "vae": ["1", 2], "tile_size": 768, "overlap": 64, "temporal_size": 4096, "temporal_overlap": 64}},
    })
    G.update(save(["29", 0], FPS))
else: sys.exit("model?")

peak = [0]; stop = [False]
def watch():
    while not stop[0]:
        try:
            v = int(subprocess.run(["nvidia-smi", "--query-gpu=memory.used", "--format=csv,noheader,nounits"], capture_output=True, text=True).stdout.split()[0])
            peak[0] = max(peak[0], v)
        except Exception: pass
        time.sleep(1)
threading.Thread(target=watch, daemon=True).start()
t0 = time.time()
r = call("/prompt", json.dumps({"prompt": G, "client_id": "kna-var6"}).encode())
if "prompt_id" not in r: print("REJECTED", json.dumps(r)[:3000]); sys.exit(1)
pid = r["prompt_id"]; print("QUEUED", tag, pid, flush=True)
while True:
    time.sleep(5)
    h = call("/history/" + pid)
    if pid in h:
        st = h[pid].get("status", {})
        if st.get("status_str") == "error" or not st.get("completed", False):
            stop[0] = True; print("FAILED", json.dumps(st)[:3000]); sys.exit(1)
        break
    if time.time() - t0 > 60 * 60:
        call("/interrupt", b"{}"); stop[0] = True; print("TIMEOUT: interrupted at 60 min"); sys.exit(2)
stop[0] = True; secs = round(time.time() - t0, 1)
os.makedirs(OUT)
for o in h[pid]["outputs"].values():
    for key in ("images", "gifs", "videos"):
        for f in o.get(key, []):
            src = os.path.join(COMFY_OUT, f.get("subfolder", ""), f["filename"])
            dst = os.path.join(OUT, f["filename"]) if f["filename"].endswith(".png") else os.path.join(OUT, tag + os.path.splitext(f["filename"])[1])
            shutil.copy2(src, dst)
n = len(glob.glob(os.path.join(OUT, "*.png")))
json.dump(dict(model=model, move=move, view=view, variant=var, seed=seed, idle_source="office/art 35ecaf85 idle_v05", wallet="own GPU, no credits", frames=FR, fps=FPS, seconds_of_video=round(FR / FPS, 2), size=SIZE, end_frame=use_end, **INFO,
               prompt=pos, negative=NEG, wall_seconds=secs, minutes=round(secs / 60, 2), peak_vram_mib=peak[0], pngs=n),
          open(os.path.join(OUT, "job.json"), "w"), indent=1)
print("DONE", tag, round(secs / 60, 2), "min, peak VRAM", peak[0], "MiB,", n, "frames", flush=True)
