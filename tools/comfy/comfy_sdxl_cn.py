# ComfyUI client: SDXL + ControlNet-Union paint-over (work list #21). Art Director, 2026-12-01.
# Models (downloaded with the director's OK): checkpoints/sd_xl_base_1.0.safetensors,
#   controlnet/xinsir_union_sdxl_promax.safetensors. Core ComfyUI nodes only, no custom nodes.
# Our Blender grey box locks the shapes through the ControlNet (canny edges made in ComfyUI, or a depth render from
# Blender); the model then paints at full strength. Optional --init also starts from the grey box colours (img2img).
# Needs the ComfyUI server on 127.0.0.1:8188 (see reports/Art - Universe first look plan.md).
# Usage: python comfy_sdxl_cn.py <prompt.txt> <out.png> --image grey.png [--cn canny|depth] [--strength 0.7]
#        [--end 0.8] [--init] [--denoise 0.85] [--seed 1] [--steps 30] [--cfg 6]
import argparse, json, os, shutil, time, urllib.request, uuid
from comfy_paint import post, get, COMFY, NEG

W, H = 1344, 768                                       # SDXL native 16:9-ish

def graph(a, prompt, img):
    g = {
        "ck": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": "sd_xl_base_1.0.safetensors"}},
        "pos": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["ck", 1], "text": prompt}},
        "neg": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["ck", 1], "text": NEG}},
        "load": {"class_type": "LoadImage", "inputs": {"image": img}},
        "scale": {"class_type": "ImageScale", "inputs": {"image": ["load", 0], "upscale_method": "lanczos", "width": W, "height": H, "crop": "center"}},
        "cn": {"class_type": "ControlNetLoader", "inputs": {"control_net_name": "xinsir_union_sdxl_promax.safetensors"}},
        "cnt": {"class_type": "SetUnionControlNetType", "inputs": {"control_net": ["cn", 0],
                "type": "depth" if a.cn == "depth" else "canny/lineart/anime_lineart/mlsd"}},
        "apply": {"class_type": "ControlNetApplyAdvanced", "inputs": {"positive": ["pos", 0], "negative": ["neg", 0],
                  "control_net": ["cnt", 0], "image": ["hint", 0], "strength": a.strength, "start_percent": 0.0,
                  "end_percent": a.end, "vae": ["ck", 2]}},
        "ks": {"class_type": "KSampler", "inputs": {"model": ["ck", 0], "seed": a.seed, "steps": a.steps, "cfg": a.cfg,
               "sampler_name": "dpmpp_2m", "scheduler": "karras", "positive": ["apply", 0], "negative": ["apply", 1],
               "latent_image": None, "denoise": a.denoise if a.init else 1.0}},
        "dec": {"class_type": "VAEDecode", "inputs": {"samples": ["ks", 0], "vae": ["ck", 2]}},
        "save": {"class_type": "SaveImage", "inputs": {"images": ["dec", 0], "filename_prefix": "GEM_" + a.tag}},
    }
    g["hint"] = ({"class_type": "Canny", "inputs": {"image": ["scale", 0], "low_threshold": 0.15, "high_threshold": 0.35}}
                 if a.cn == "canny" else {"class_type": "ImageScale", "inputs": {"image": ["scale", 0], "upscale_method": "lanczos", "width": W, "height": H, "crop": "center"}})
    if a.init:
        g["enc"] = {"class_type": "VAEEncode", "inputs": {"pixels": ["scale", 0], "vae": ["ck", 2]}}
        g["ks"]["inputs"]["latent_image"] = ["enc", 0]
    else:
        g["lat"] = {"class_type": "EmptyLatentImage", "inputs": {"width": W, "height": H, "batch_size": 1}}
        g["ks"]["inputs"]["latent_image"] = ["lat", 0]
    return g

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("prompt"); ap.add_argument("out"); ap.add_argument("--image", required=True)
    ap.add_argument("--cn", choices=["canny", "depth"], default="canny"); ap.add_argument("--strength", type=float, default=0.7)
    ap.add_argument("--end", type=float, default=0.8); ap.add_argument("--init", action="store_true")
    ap.add_argument("--denoise", type=float, default=0.85); ap.add_argument("--seed", type=int, default=1)
    ap.add_argument("--steps", type=int, default=30); ap.add_argument("--cfg", type=float, default=6.0)
    a = ap.parse_args()
    if os.path.exists(a.out):
        print("EXISTS, not overwriting:", a.out); return
    a.tag = os.path.splitext(os.path.basename(a.out))[0]
    prompt = open(a.prompt, encoding="utf-8").read().strip()
    img = "GEM_" + os.path.basename(a.image); shutil.copy(a.image, os.path.join(COMFY, "input", img))
    t0 = time.time()
    pid = post("/prompt", {"prompt": graph(a, prompt, img), "client_id": str(uuid.uuid4())})["prompt_id"]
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
    os.makedirs(os.path.dirname(os.path.abspath(a.out)), exist_ok=True); shutil.copy(src, a.out)
    meta = dict(model="sd_xl_base_1.0 + xinsir_union_sdxl_promax", image=a.image, cn=a.cn, strength=a.strength, end=a.end,
                init=a.init, denoise=a.denoise, seed=a.seed, steps=a.steps, cfg=a.cfg, prompt=prompt, negative=NEG,
                seconds=round(time.time() - t0, 1))
    json.dump(meta, open(os.path.splitext(a.out)[0] + ".json", "w", encoding="utf-8"), indent=1)
    print("WROTE", a.out, meta["seconds"], "s")

if __name__ == "__main__":
    main()
