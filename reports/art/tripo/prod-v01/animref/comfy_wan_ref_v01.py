"""Animation reference workflow v01, step 2: one Wan 2.2 TI2V 5B image-to-video clip through the local ComfyUI HTTP API (127.0.0.1:8188).
Core nodes only: UNETLoader, ModelSamplingSD3, CLIPLoader(wan), VAELoader, CLIPTextEncode, LoadImage, ImageScale, Wan22ImageToVideoLatent,
KSampler, VAEDecode, SaveImage (frames) + CreateVideo/SaveVideo (mp4).
Run: python comfy_wan_ref_v01.py <move> <start: side|threeq> <seed> [frames=49] [size=480] [steps=20]
Writes (refuses to overwrite): animref/refs/<move>_<start>_s<seed>/frame_*.png, <move>_<start>_s<seed>.mp4, job.json (prompt, seed, seconds).
Prompts hold no names, paths or personal details.
"""
import json, os, sys, time, shutil, glob, urllib.request, uuid
HERE = os.path.dirname(os.path.abspath(__file__)); API = "http://127.0.0.1:8188"
COMFY_OUT = os.path.join(os.environ["USERPROFILE"], "Documents", "ComfyUI", "output")
move, start, seed = sys.argv[1], sys.argv[2], int(sys.argv[3])
frames = int(sys.argv[4]) if len(sys.argv) > 4 else 49
size = int(sys.argv[5]) if len(sys.argv) > 5 else 480
steps = int(sys.argv[6]) if len(sys.argv) > 6 else 20
tag = "%s_%s_s%d" % (move, start, seed); OUT = os.path.join(HERE, "refs", tag)
if os.path.exists(OUT): sys.exit("exists: never overwrite " + OUT)
BASE = ("A heavy stocky rusted iron machine creature with a huge spiked hammer for its right arm and a small claw for its left arm, "
        "short thick legs. It has no neck and no snout: its face is one flat armored plate with a thin glowing red slit. It stays a rigid metal machine. ")
TAIL = " It keeps facing the same direction the whole time and never turns around. Locked camera, static shot, the camera does not move. Plain flat grey background. Full body always in view. Slow heavy weighty motion."
MOVES = {
    "smash": "It slowly winds up, lifting the hammer arm high up and back over its shoulder, pauses, then swings the hammer down hard and smashes it "
             "into the ground in front of it, crouching with the impact, then slowly straightens back up to standing.",
    "walk": "It walks forward with slow heavy stomping steps, one leg then the other, the body rocking side to side, the hammer arm swinging a little.",
    "idle": "It stands in place breathing slowly, its body rising and sinking a little, the hammer arm hanging and swaying slightly, the claw twitching.",
    "hit": "It is struck hard from the front, recoils and staggers back half a step, its head snapping back, then steadies itself and returns to its stance.",
    "death": "It is struck, staggers, its knees buckle, and it slowly topples forward and crashes face down onto the ground, then lies still.",
    # round 2 (after s101-s108): shorter, one action per sentence, no outside object
    "smash2": "It raises the giant hammer straight up above its head with both shoulders. Then it slams the hammer straight down onto the ground "
              "in front of its feet with a heavy crash, bending its knees. Then it lifts the hammer back to its side.",
    "walk2": "It marches in place, lifting its right foot high and stomping it down, then lifting its left foot high and stomping it down, "
             "again and again, its whole body bobbing up and down with each heavy step.",
    "idle2": "It breathes heavily: its big chest and shoulders rise and fall slowly, the hammer arm sways a little forward and back.",
    "hit2": "It flinches backward as if punched in the chest: its upper body jerks back, it leans back for a moment, then it rocks forward "
            "again and settles into its stance. Nothing else enters the picture.",
    # round 3 (after s109-s113: hit2 and idle2 static, walk2 melted)
    "hit3": "A sudden blow knocks its head and shoulders backward; it rocks back on its heels, then leans forward again and stands still.",
    # v04 (director's 2nd attack): the small claw arm punches straight forward like a piston
    "punch": "It pulls its small claw arm back, then punches it straight forward hard, the forearm shooting out like a piston, "
             "holds it out for a moment, then pulls the arm back to its side. The big hammer arm stays still.",
    "walk3":"It takes four slow heavy steps forward, lifting each thick leg and planting it down, its body swaying side to side with every step.",
}
NEG = ("camera movement, zoom, pan, cut, blurry, melting, morphing body, distorted limbs, extra limbs, extra arms, deformed, flicker, "
       "text, watermark, low quality, cartoon, human, person")
pos = BASE + MOVES[move] + TAIL

def call(path, data=None, ctype="application/json"):
    req = urllib.request.Request(API + path, data=data, headers={"Content-Type": ctype} if data else {})
    return json.loads(urllib.request.urlopen(req, timeout=60).read() or b"{}")
# upload the start still
img_path = os.path.join(HERE, "start_%s_v01.png" % start); bnd = uuid.uuid4().hex
body = (("--%s\r\nContent-Disposition: form-data; name=\"image\"; filename=\"kna_start_%s.png\"\r\nContent-Type: image/png\r\n\r\n" % (bnd, start)).encode()
        + open(img_path, "rb").read() + ("\r\n--%s\r\nContent-Disposition: form-data; name=\"overwrite\"\r\n\r\ntrue\r\n--%s--\r\n" % (bnd, bnd)).encode())
up = call("/upload/image", body, "multipart/form-data; boundary=" + bnd)
prefix = "kna_ref/" + tag
G = {
    "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan2.2_ti2v_5B_fp16.safetensors", "weight_dtype": "default"}},
    "2": {"class_type": "ModelSamplingSD3", "inputs": {"model": ["1", 0], "shift": 8.0}},
    "3": {"class_type": "CLIPLoader", "inputs": {"clip_name": "umt5_xxl_fp8_e4m3fn_scaled.safetensors", "type": "wan", "device": "default"}},
    "4": {"class_type": "VAELoader", "inputs": {"vae_name": "wan2.2_vae.safetensors"}},
    "5": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": pos}},
    "6": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["3", 0], "text": NEG}},
    "7": {"class_type": "LoadImage", "inputs": {"image": up["name"]}},
    "8": {"class_type": "ImageScale", "inputs": {"image": ["7", 0], "upscale_method": "lanczos", "width": size, "height": size, "crop": "disabled"}},
    "9": {"class_type": "Wan22ImageToVideoLatent", "inputs": {"vae": ["4", 0], "width": size, "height": size, "length": frames, "batch_size": 1, "start_image": ["8", 0]}},
    "10": {"class_type": "KSampler", "inputs": {"model": ["2", 0], "seed": seed, "steps": steps, "cfg": 5.0, "sampler_name": "uni_pc", "scheduler": "simple",
                                                "positive": ["5", 0], "negative": ["6", 0], "latent_image": ["9", 0], "denoise": 1.0}},
    "11": {"class_type": "VAEDecode", "inputs": {"samples": ["10", 0], "vae": ["4", 0]}},
    "12": {"class_type": "SaveImage", "inputs": {"images": ["11", 0], "filename_prefix": prefix}},
    "13": {"class_type": "CreateVideo", "inputs": {"images": ["11", 0], "fps": 24.0}},
    "14": {"class_type": "SaveVideo", "inputs": {"video": ["13", 0], "filename_prefix": prefix, "format": "mp4", "codec": "auto"}},
}
t0 = time.time()
pid = call("/prompt", json.dumps({"prompt": G, "client_id": "kna-ref"}).encode())["prompt_id"]
print("QUEUED", tag, pid, flush=True)
while True:
    time.sleep(5)
    h = call("/history/" + pid)
    if pid in h:
        st = h[pid].get("status", {})
        if st.get("status_str") == "error" or not st.get("completed", False):
            print("FAILED", json.dumps(st)[:2000]); sys.exit(1)
        break
    if time.time() - t0 > 14 * 60:
        call("/interrupt", b"{}"); print("TIMEOUT: interrupted at 14 min"); sys.exit(2)
secs = round(time.time() - t0, 1)
os.makedirs(OUT)
for o in h[pid]["outputs"].values():
    for key in ("images", "gifs", "videos"):
        for f in o.get(key, []):
            src = os.path.join(COMFY_OUT, f.get("subfolder", ""), f["filename"])
            dst = os.path.join(OUT, f["filename"]) if f["filename"].endswith(".png") else os.path.join(OUT, tag + os.path.splitext(f["filename"])[1])
            shutil.copy2(src, dst)
n = len(glob.glob(os.path.join(OUT, "*.png")))
json.dump(dict(move=move, start=start, seed=seed, frames=frames, fps=24, size=size, steps=steps, cfg=5.0, sampler="uni_pc/simple", shift=8.0,
               prompt=pos, negative=NEG, seconds=secs, pngs=n), open(os.path.join(OUT, "job.json"), "w"), indent=1)
print("DONE", tag, secs, "s", n, "frames")
