"""Raiders anim s0 v02: one contact sheet per creature (a row per clip, 6 frames) + one GIF per clip.
Run with the ComfyUI venv python (Pillow; ffmpeg at C:/ffmpeg/bin) after make_raiders_anim_s0.py.
Writes into ArtSource/Creatures/<Name>/renders/: <Name>_anim_s0_v02_sheet.png, <Name>_<Clip>_s0_v02.gif. Never overwrites."""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
try: F = ImageFont.load_default(size=18); FS = ImageFont.load_default(size=14)
except TypeError: F = FS = ImageFont.load_default()
NOTE = {"Run": "in place, loop", "Attack": "", "Hit": "flinch", "Death": "collapse, holds the last frame"}
TELL = {"Siphon": "Attack: 0.3 s wind-up (rears, tube up) = the tell, then lunge + bite, back off",
        "Glowplug": "Attack: crouch + tip pulse 0.33 s = the tell, pounce ~1.3 m, lance strike, recover"}
for name in ("Siphon", "Glowplug"):
    rd = os.path.join(ROOT, "ArtSource", "Creatures", name, "renders"); fd = os.path.join(rd, "anim_s0_v02")
    M = json.load(open(os.path.join(fd, "meta.json")))
    sheet = os.path.join(rd, "%s_anim_s0_v02_sheet.png" % name)
    outs = [sheet] + [os.path.join(rd, "%s_s0_v02.gif" % c) for c in M["clips"]]
    for p in outs:
        if os.path.exists(p): sys.exit("exists: never overwrite " + p)
    W, Hh, N, HEAD, BAR = 320, 240, 6, 64, 24
    S = Image.new("RGB", (W * N, HEAD + len(M["clips"]) * (BAR + Hh)), (24, 22, 22)); d = ImageDraw.Draw(S)
    d.text((10, 8), "%s, stage 0 rig + hand-keyed clips (v02), %d tris, %d bones, 30 fps, in place" % (name, M["tris"], len(M["bones"])), fill=(242, 178, 38), font=F)
    d.text((10, 36), TELL[name], fill=(235, 225, 200), font=FS)
    y = HEAD
    for clip, c in M["clips"].items():
        short = clip.split("_")[1]
        d.rectangle((0, y, S.width, y + BAR), fill=(18, 18, 20))
        d.text((8, y + 4), "%s  %d f / %.2f s  %s" % (clip, c["frames"], c["seconds"], NOTE.get(short, "")), fill=(242, 178, 38), font=FS); y += BAR
        n = c["frames"]
        for j in range(N):
            f = round(j * n / (N - 1)) if not c["loop"] else round(j * n / N)
            im = Image.open(os.path.join(fd, "%s_f%03d.png" % (clip, f))).convert("RGB").resize((W, Hh), Image.LANCZOS)
            ImageDraw.Draw(im).text((6, Hh - 20), "f%d" % f, fill=(255, 255, 255), font=FS)
            S.paste(im, (j * W, y))
        y += Hh
        tmp = tempfile.mkdtemp(prefix="raid_")
        frames = range(n) if c["loop"] else list(range(n + 1)) + [n] * 10
        for i, f in enumerate(frames): shutil.copy(os.path.join(fd, "%s_f%03d.png" % (clip, f)), os.path.join(tmp, "g%03d.png" % i))
        out = os.path.join(rd, "%s_s0_v02.gif" % clip)
        subprocess.run([FF, "-loglevel", "error", "-framerate", "30", "-i", os.path.join(tmp, "g%03d.png"), "-filter_complex",
                        "split[a][b];[a]palettegen=max_colors=64[p];[b][p]paletteuse", "-loop", "0", out], check=True)
        shutil.rmtree(tmp); print("WROTE", out)
    S.save(sheet); print("WROTE", sheet, S.size)
