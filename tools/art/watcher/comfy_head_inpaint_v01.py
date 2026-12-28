# Watcher v02: repaint one region (the head) of a finished SDXL picture, close up, then paste it back feathered.
# Crop a square around (cx, cy), upscale to 1024, inpaint an ellipse mask with SDXL (core nodes only), scale back, blend.
# python comfy_head_inpaint_v01.py <in.png> <out.png> <prompt.txt> <neg.txt> cx cy size [rx ry] [--seed N] [--denoise D]
import sys, os, json, time, uuid, shutil, argparse
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "comfy"))
from comfy_paint import post, get, COMFY
from PIL import Image, ImageDraw, ImageFilter

ap = argparse.ArgumentParser()
ap.add_argument("inp"); ap.add_argument("out"); ap.add_argument("prompt"); ap.add_argument("neg")
ap.add_argument("cx", type=int); ap.add_argument("cy", type=int); ap.add_argument("size", type=int)
ap.add_argument("rx", type=float, nargs="?", default=0.28); ap.add_argument("ry", type=float, nargs="?", default=0.34)
ap.add_argument("--seed", type=int, default=1); ap.add_argument("--denoise", type=float, default=0.8)
ap.add_argument("--steps", type=int, default=30); ap.add_argument("--cfg", type=float, default=6.5)
a = ap.parse_args()
if os.path.exists(a.out): print("EXISTS, not overwriting:", a.out); sys.exit()

src = Image.open(a.inp).convert("RGB"); S = a.size; R = 1024
box = (a.cx - S // 2, a.cy - S // 2, a.cx + S // 2, a.cy + S // 2)
crop = src.crop(box).resize((R, R), Image.LANCZOS)
mask = Image.new("L", (R, R), 0)
ImageDraw.Draw(mask).ellipse((R * (0.5 - a.rx), R * (0.5 - a.ry), R * (0.5 + a.rx), R * (0.5 + a.ry)), fill=255)
mask = mask.filter(ImageFilter.GaussianBlur(R * 0.03))
tag = "GEM_inp_" + uuid.uuid4().hex[:8]
crop.save(os.path.join(COMFY, "input", tag + ".png")); mask.save(os.path.join(COMFY, "input", tag + "_m.png"))
g = {
 "ck": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": "sd_xl_base_1.0.safetensors"}},
 "pos": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["ck", 1], "text": open(a.prompt, encoding="utf-8").read().strip()}},
 "neg": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["ck", 1], "text": open(a.neg, encoding="utf-8").read().strip()}},
 "img": {"class_type": "LoadImage", "inputs": {"image": tag + ".png"}},
 "msk": {"class_type": "LoadImageMask", "inputs": {"image": tag + "_m.png", "channel": "red"}},
 "enc": {"class_type": "VAEEncode", "inputs": {"pixels": ["img", 0], "vae": ["ck", 2]}},
 "nm": {"class_type": "SetLatentNoiseMask", "inputs": {"samples": ["enc", 0], "mask": ["msk", 0]}},
 "ks": {"class_type": "KSampler", "inputs": {"model": ["ck", 0], "seed": a.seed, "steps": a.steps, "cfg": a.cfg, "sampler_name": "dpmpp_2m",
        "scheduler": "karras", "positive": ["pos", 0], "negative": ["neg", 0], "latent_image": ["nm", 0], "denoise": a.denoise}},
 "dec": {"class_type": "VAEDecode", "inputs": {"samples": ["ks", 0], "vae": ["ck", 2]}},
 "save": {"class_type": "SaveImage", "inputs": {"images": ["dec", 0], "filename_prefix": tag}},
}
pid = post("/prompt", {"prompt": g, "client_id": str(uuid.uuid4())})["prompt_id"]
while True:
    h = get("/history/" + pid)
    if pid in h:
        if h[pid].get("status", {}).get("status_str") == "error": print("ERROR", json.dumps(h[pid]["status"])[:1500]); sys.exit(1)
        outs = [im for n in h[pid]["outputs"].values() for im in n.get("images", [])]
        if outs: break
    time.sleep(2)
res = Image.open(os.path.join(COMFY, "output", outs[0].get("subfolder", ""), outs[0]["filename"])).convert("RGB")
res.save(os.path.splitext(a.out)[0] + "_close.png")                       # the close-up itself (useful as a face sheet)
small = res.resize((S, S), Image.LANCZOS); m = mask.resize((S, S), Image.LANCZOS)
out = src.copy(); out.paste(small, box[:2], m); out.save(a.out); print("WROTE", a.out)
