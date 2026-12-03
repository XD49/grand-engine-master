"""Animation reference v05: the fixed IDLE (both feet planted, idle_v05/idle_pose_*_v05.png) through Wan 2.2 I2V 14B only (the director's pick).
  smash / punch : 3/4 view, WanFirstLastFrameToVideo with the idle as BOTH first and last frame (starts and ends in the idle), 81 frames @ 16 fps
  walk          : optional, side view with a locked side-on camera (GM's suggestion), start frame only
Same Wan 14B settings as v03: fp8_scaled high + low noise experts + lightx2v 4-step LoRAs, 2 + 2 steps euler, cfg 1, shift 5, 480 x 480.
Run: python comfy_video_idle_v05.py wan14b <smash|punch> <seed>
Writes (refuses to overwrite): animref2/refs5/wan14b_<move>_<view>_s<seed>/ frame_*.png, .mp4, job.json (prompt, minutes, peak VRAM MiB).
Prompts hold no names, paths or personal details.
"""
import json, os, sys, time, shutil, glob, urllib.request, uuid, subprocess, threading
HERE = os.path.dirname(os.path.abspath(__file__)); API = "http://127.0.0.1:8188"
COMFY_OUT = os.path.join(os.environ["USERPROFILE"], "Documents", "ComfyUI", "output")
model, move, seed = sys.argv[1], sys.argv[2], int(sys.argv[3]); view = "side" if move == "walk" else "threeq"
assert model == "wan14b" and move in ("smash", "punch")
SIZE = 480
tag = "%s_%s_%s_s%d" % (model, move, view, seed); OUT = os.path.join(HERE, "refs5", tag)
if os.path.exists(OUT): sys.exit("exists: never overwrite " + OUT)
START = END = os.path.join(HERE, "idle_v05", "idle_pose_%s_v05.png" % view)
use_end = move in ("smash", "punch") or "end" in sys.argv[4:]   # walk + "end": side idle as last frame too, so it must stay in profile
BASE = ("A heavy stocky rusted iron machine creature with a huge spiked hammer for its right arm and a small claw for its left arm, "
        "short thick legs. It has no neck and no snout: its face is one flat armored plate with a thin glowing red slit. It stays a rigid metal machine. ")
TAIL = (" It keeps facing the same direction the whole time and never turns toward the camera. Locked camera, static shot, the camera does not move "
        "and does not follow it. Plain flat grey background. Full body always in view. Slow heavy weighty motion.")
IDLE = ("It starts in a heavy idle: the huge hammer arm hangs down with the hammer block resting on the ground at its side, "
        "its body leaning a little to the other side to carry the weight, the claw arm hanging loose, both feet planted flat on the ground. ")
MOVES = {
    "smash": IDLE + "It heaves the hammer up off the ground, swings it high over its head, then brings it down in one heavy arc and smashes it into the ground "
             "in front of it, knees bending with the impact. Then it drags the hammer back and lets it settle to rest on the ground at its side, "
             "leaning exactly as at the start, both feet flat on the ground.",
    "punch": IDLE + "The hammer stays resting on the ground the whole time. It pulls its small claw arm back, then punches it straight forward hard, "
             "the forearm shooting out like a piston, holds it a moment, then pulls it back and lets the claw hang loose again, exactly as at the start. "
             "Both feet stay planted flat on the ground the whole time.",
    "walk": IDLE + "Seen exactly from the side. It walks slowly forward with heavy steps, dragging the hammer along the ground beside it, "
            "lifting each thick leg and planting it down, its body swaying with every step.",
    "walkend": IDLE + "Seen exactly from the side, always in profile. It walks in place on the spot with slow heavy steps, never moving toward the camera, "
               "the hammer scraping on the ground beside it, lifting each thick leg and planting it down, its body swaying with every step, "
               "then it stops in the same idle pose as at the start.",
}
NEG = ("camera movement, zoom, pan, cut, blurry, melting, morphing body, distorted limbs, extra limbs, extra arms, deformed, flicker, "
       "text, watermark, low quality, cartoon, human, person")
pos = BASE + MOVES["walkend" if (move == "walk" and use_end) else move] + TAIL

def call(path, data=None, ctype="application/json"):
    req = urllib.request.Request(API + path, data=data, headers={"Content-Type": ctype} if data else {})
    return json.loads(urllib.request.urlopen(req, timeout=120).read() or b"{}")
def upload(path, name):
    bnd = uuid.uuid4().hex
    body = (("--%s\r\nContent-Disposition: form-data; name=\"image\"; filename=\"%s\"\r\nContent-Type: image/png\r\n\r\n" % (bnd, name)).encode()
            + open(path, "rb").read() + ("\r\n--%s\r\nContent-Disposition: form-data; name=\"overwrite\"\r\n\r\ntrue\r\n--%s--\r\n" % (bnd, bnd)).encode())
    return call("/upload/image", body, "multipart/form-data; boundary=" + bnd)["name"]
img_s = upload(START, "kna_idle_%s_v05.png" % view); img_e = img_s if use_end else None
prefix = "kna_idle5/" + tag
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
r = call("/prompt", json.dumps({"prompt": G, "client_id": "kna-idle"}).encode())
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
json.dump(dict(model=model, move=move, view=view, seed=seed, frames=FR, fps=FPS, seconds_of_video=round(FR / FPS, 2), size=SIZE, end_frame=use_end, **INFO,
               prompt=pos, negative=NEG, wall_seconds=secs, minutes=round(secs / 60, 2), peak_vram_mib=peak[0], pngs=n),
          open(os.path.join(OUT, "job.json"), "w"), indent=1)
print("DONE", tag, round(secs / 60, 2), "min, peak VRAM", peak[0], "MiB,", n, "frames", flush=True)
