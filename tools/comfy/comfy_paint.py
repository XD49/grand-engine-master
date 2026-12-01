# ComfyUI client for concept paint-overs (work list #18). Art Director, 2026-12-01.
# Uses only the models already installed: Wan 2.2 TI2V 5B (a video model, run here as a single frame),
# umt5-xxl text encoder, Wan 2.2 VAE. No downloads.
#   i2i: our Blender grey box -> VAE encode -> partial denoise (keeps layout and shapes) -> painted frame
#   t2i: empty latent -> full denoise (text only, for mood)
# Needs the ComfyUI server running on 127.0.0.1:8188 (see reports/Art - Universe first look plan.md).
# Usage: python comfy_paint.py <i2i|t2i> <prompt.txt> <out.png> [--image grey.png] [--denoise 0.6] [--seed 1] [--steps 30]
import argparse, json, os, shutil, time, urllib.request, uuid

HOST = "http://127.0.0.1:8188"
COMFY = os.path.expanduser("~/Documents/ComfyUI")
NEG = ("skulls, gothic, candles, latin text, letters, words, watermark, logo, chrome, hot rod, sci-fi panels, neon, "
       "high poly, smooth subdivision surfaces, photoreal 4k, glossy modern render, anime, black metal, rust, "
       "blurry, motion blur, people crowd")

def post(path, data):
    r = urllib.request.Request(HOST + path, data=json.dumps(data).encode(), headers={"Content-Type": "application/json"})
    return json.loads(urllib.request.urlopen(r).read())

def get(path):
    return json.loads(urllib.request.urlopen(HOST + path).read())

def graph(a, prompt, img_name):
    g = {
        "unet": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan2.2_ti2v_5B_fp16.safetensors", "weight_dtype": "default"}},
        "clip": {"class_type": "CLIPLoader", "inputs": {"clip_name": "umt5_xxl_fp8_e4m3fn_scaled.safetensors", "type": "wan"}},
        "vae": {"class_type": "VAELoader", "inputs": {"vae_name": "wan2.2_vae.safetensors"}},
        "ms": {"class_type": "ModelSamplingSD3", "inputs": {"model": ["unet", 0], "shift": a.shift}},
        "pos": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["clip", 0], "text": prompt}},
        "neg": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["clip", 0], "text": NEG}},
        "ks": {"class_type": "KSampler", "inputs": {"model": ["ms", 0], "seed": a.seed, "steps": a.steps, "cfg": a.cfg,
               "sampler_name": "uni_pc", "scheduler": "simple", "positive": ["pos", 0], "negative": ["neg", 0],
               "latent_image": None, "denoise": a.denoise if a.mode == "i2i" else 1.0}},
        "dec": {"class_type": "VAEDecode", "inputs": {"samples": ["ks", 0], "vae": ["vae", 0]}},
        "save": {"class_type": "SaveImage", "inputs": {"images": ["dec", 0], "filename_prefix": "GEM_" + a.tag}},
    }
    if a.mode == "i2i":
        g["load"] = {"class_type": "LoadImage", "inputs": {"image": img_name}}
        g["scale"] = {"class_type": "ImageScale", "inputs": {"image": ["load", 0], "upscale_method": "lanczos", "width": 1280, "height": 704, "crop": "center"}}
        g["enc"] = {"class_type": "VAEEncode", "inputs": {"pixels": ["scale", 0], "vae": ["vae", 0]}}
        g["ks"]["inputs"]["latent_image"] = ["enc", 0]
    else:
        g["lat"] = {"class_type": "Wan22ImageToVideoLatent", "inputs": {"vae": ["vae", 0], "width": 1280, "height": 704, "length": 1, "batch_size": 1}}
        g["ks"]["inputs"]["latent_image"] = ["lat", 0]
    return g

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("mode", choices=["i2i", "t2i"]); ap.add_argument("prompt"); ap.add_argument("out")
    ap.add_argument("--image"); ap.add_argument("--denoise", type=float, default=0.6)
    ap.add_argument("--seed", type=int, default=1); ap.add_argument("--steps", type=int, default=30)
    ap.add_argument("--cfg", type=float, default=5.0); ap.add_argument("--shift", type=float, default=8.0)
    a = ap.parse_args()
    if os.path.exists(a.out):
        print("EXISTS, not overwriting:", a.out); return
    a.tag = os.path.splitext(os.path.basename(a.out))[0]
    prompt = open(a.prompt, encoding="utf-8").read().strip()
    img_name = None
    if a.mode == "i2i":
        img_name = "GEM_" + os.path.basename(a.image)
        shutil.copy(a.image, os.path.join(COMFY, "input", img_name))
    t0 = time.time()
    pid = post("/prompt", {"prompt": graph(a, prompt, img_name), "client_id": str(uuid.uuid4())})["prompt_id"]
    while True:
        h = get("/history/" + pid)
        if pid in h:
            st = h[pid].get("status", {})
            if st.get("status_str") == "error":
                print("ERROR", json.dumps(st)[:2000]); return
            outs = [im for n in h[pid]["outputs"].values() for im in n.get("images", [])]
            if outs: break
        time.sleep(2)
    src = os.path.join(COMFY, "output", outs[0].get("subfolder", ""), outs[0]["filename"])
    os.makedirs(os.path.dirname(a.out), exist_ok=True)
    shutil.copy(src, a.out)
    meta = dict(mode=a.mode, image=a.image, denoise=a.denoise, shift=a.shift, seed=a.seed, steps=a.steps, cfg=a.cfg, prompt=prompt,
                negative=NEG, model="wan2.2_ti2v_5B_fp16", seconds=round(time.time() - t0, 1))
    json.dump(meta, open(os.path.splitext(a.out)[0] + ".json", "w", encoding="utf-8"), indent=1)
    print("WROTE", a.out, meta["seconds"], "s")

if __name__ == "__main__":
    main()
