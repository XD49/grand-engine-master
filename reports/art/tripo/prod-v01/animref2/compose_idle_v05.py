"""Knocker idle v05 sheets (both feet planted). Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in animref2:
  python compose_idle_v05.py loop   -> idle_v05/knocker_idle_loop_v05.gif + .mp4  (front | 3/4, floor line, per-frame feet numbers)
  python compose_idle_v05.py clips  -> idle_v05/wan14b_<smash|punch>_idle_v05.gif + .mp4 (from refs5/)
  python compose_idle_v05.py sheet  -> idle_v05/knocker_idle_v05_sheet.png (v04 vs v05 pose, loop strip, feet check, Wan smash + punch rows)
Refuses to overwrite.
"""
import os, sys, glob, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "idle_v05")
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
CONCEPT = os.path.join(HERE, "..", "..", "..", "codex", "codex_knocker_design3_artpass_v01.png")
try: F = ImageFont.load_default(size=22); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
YEL, WHT, GRN, RED = (242, 178, 38), (235, 225, 200), (90, 220, 120), (235, 70, 60)
def new(p):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
    return p
def bar(im, text, font=FS, h=24, col=WHT):
    d = ImageDraw.Draw(im); d.rectangle((0, 0, im.width, h), fill=(20, 20, 24)); d.text((6, 3), text, fill=col, font=font); return im
PJ = json.load(open(os.path.join(OUT, "idle_pose_v05.json"))); FJ = json.load(open(os.path.join(OUT, "feet_check_v05.json")))
SUM = FJ["summary"]
def floor(im, y, col=GRN):  # floor line across the image at pixel row y
    d = ImageDraw.Draw(im); d.line((0, y, im.width, y), fill=col, width=2); return im
def ffm(tmp, fps, g, m):
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-filter_complex",
                    "split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0", g], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "18", m], check=True)
LD = os.path.join(OUT, "frames_loop_v05")
def loop_frame(i, w=480):
    """front | 3/4 of loop frame i, cropped round the body, floor line, feet numbers"""
    r = FJ["frames"][i]; C = (80, 140, 560, 620)   # 640 px frames -> 480 crop
    S = Image.new("RGB", (w * 2, w + 24), (30, 30, 34))
    for j, k in enumerate(("front", "threeq")):
        im = Image.open(os.path.join(LD, k, "f%03d.png" % i)).convert("RGB")
        floor(im, SUM["ground_px_640"][k]).crop(C).resize((w, w), Image.LANCZOS)
        S.paste(im.crop(C).resize((w, w), Image.LANCZOS), (j * w, 24))
    t = "idle v05 %.2fs  |  feet on floor: R gap %.3f m, L gap %.3f m  |  soles flat: %s  |  hammer resting" % (
        i / 30, abs(r["gap_R"]), abs(r["gap_L"]), "yes" if r["ok"] else "NO")
    return bar(S, t, col=GRN if r["ok"] else RED)
mode = sys.argv[1]
if mode == "loop":
    g, m = new(os.path.join(OUT, "knocker_idle_loop_v05.gif")), new(os.path.join(OUT, "knocker_idle_loop_v05.mp4")); tmp = tempfile.mkdtemp(prefix="kna5_")
    for i in range(SUM["frames"]): loop_frame(i).save(os.path.join(tmp, "f%03d.png" % i))
    ffm(tmp, 30, g, m); shutil.rmtree(tmp); print("WROTE", g)
elif mode == "clips":
    for mv in ("smash", "punch"):
        d = sorted(glob.glob(os.path.join(HERE, "refs5", "wan14b_%s_*" % mv)))[0]; j = json.load(open(os.path.join(d, "job.json")))
        fr = sorted(glob.glob(os.path.join(d, "*.png"))); lab = "Wan 2.2 14B  %s  (3/4, fixed idle -> idle)" % mv
        g, m = new(os.path.join(OUT, "wan14b_%s_idle_v05.gif" % mv)), new(os.path.join(OUT, "wan14b_%s_idle_v05.mp4" % mv)); tmp = tempfile.mkdtemp(prefix="kna5_")
        for i, f in enumerate(fr): bar(Image.open(f).convert("RGB"), lab + "  %.1fs" % (i / j["fps"])).save(os.path.join(tmp, "f%03d.png" % i))
        ffm(tmp, j["fps"], g, m); shutil.rmtree(tmp); print("WROTE", g)
elif mode == "sheet":
    p = new(os.path.join(OUT, "knocker_idle_v05_sheet.png")); S = 384; W = S * 5
    def crop960(path, k, line=True, col=GRN):
        im = Image.open(path).convert("RGB")
        if line and PJ["ground_px"].get(k): floor(im, PJ["ground_px"][k], col)
        return im.crop((120, 120, 840, 900)).resize((S, int(S * 780 / 720)), Image.LANCZOS)
    c = Image.open(CONCEPT).convert("RGB").crop((130, 120, 790, 840)).resize((S, int(S * 720 / 660)), Image.LANCZOS)
    tiles = [(c, "concept: design3, LEFT figure", WHT),
             (crop960(os.path.join(HERE, "idle_pose_front_v03.png"), "front", col=RED), "v04 (was): RIGHT FOOT LIFTED", RED),
             (crop960(os.path.join(OUT, "idle_pose_front_v05.png"), "front"), "v05 front: both soles on the floor", GRN),
             (crop960(os.path.join(OUT, "idle_pose_threeq_v05.png"), "threeq"), "v05 3/4 (video start + end frame)", GRN),
             (crop960(os.path.join(OUT, "idle_pose_side_v05.png"), "side"), "v05 side", GRN)]
    TH = max(t.height for t, _, _ in tiles)
    clips = []
    for mv in ("smash", "punch"):
        d = sorted(glob.glob(os.path.join(HERE, "refs5", "wan14b_%s_*" % mv)))
        if d: clips.append((mv, json.load(open(os.path.join(d[0], "job.json"))), sorted(glob.glob(os.path.join(d[0], "*.png")))))
    HEAD = 118; T = W // 8; LH = 24 + 30 + 240 + 8
    H = HEAD + 24 + TH + LH + len(clips) * (24 + T)
    SH = Image.new("RGB", (W, H), (30, 30, 34)); d = ImageDraw.Draw(SH)
    st, kn = PJ["still"], PJ["knee_forward_deg"]
    lines = [("Knocker A idle v05: BOTH FEET PLANTED (director's fix to v04: the right foot was lifted; an idle can't have a foot off the ground)", YEL),
             ("Fix: each foot is now solved on its own (v04 only planted the lower foot). The hammer-side right leg stays straight and takes the weight; the left knee bends %.0f deg forward so its sole reaches the floor." % kn["L"], WHT),
             ("No ankle bone on the rig, so each shin is held level: the whole sole sits flat. Still pose: R gap %.3f m, L gap %.3f m; hammer block resting on the floor (%.2f m)." % (abs(st["gap_R"]), abs(st["gap_L"]), st["hammer_low"]), WHT),
             ("3 s breathing idle loop (90 frames @ 30 fps): only the upper body breathes and sways, legs locked. Checked EVERY frame: max foot gap R %.3f / L %.3f m, soles flat in %d/%d frames." % (
                 SUM["max_abs_gap_m"]["R"], SUM["max_abs_gap_m"]["L"], sum(r["ok"] for r in FJ["frames"]), SUM["frames"]), GRN if SUM["all_ok"] else RED),
             ("Green line = the floor. Wan 2.2 14B smash + punch re-run from the fixed idle (start and end frame), same settings as v04.", WHT)]
    for i, (t, col) in enumerate(lines): d.text((10, 6 + i * 22), t, fill=col, font=FS)
    y = HEAD; d.rectangle((0, y, W, y + 24), fill=(20, 20, 24))
    for i, (t, lab, col) in enumerate(tiles): SH.paste(t, (i * S, y + 24)); d.text((i * S + 6, y + 4), lab, fill=col, font=FS)
    y += 24 + TH; d.rectangle((0, y, W, y + 24), fill=(20, 20, 24))
    d.text((6, y + 4), "breathing idle loop v05 (front | 3/4 pairs at 0, 0.75, 1.5, 2.25 s): feet never move", fill=YEL, font=FS)
    for q in range(4):
        im = loop_frame(round(q * SUM["frames"] / 4)).resize((W // 4, 300 * 1), Image.LANCZOS) if False else loop_frame(round(q * SUM["frames"] / 4))
        im = im.crop((0, 24, im.width, im.height)).resize((W // 4, 240), Image.LANCZOS); SH.paste(im, (q * (W // 4), y + 24 + 30))
        d.text((q * (W // 4) + 6, y + 30), "%.2fs" % (q * 0.75), fill=WHT, font=FS)
    y += LH
    for mv, j, fr in clips:
        d.rectangle((0, y, W, y + 24), fill=(20, 20, 24))
        d.text((6, y + 4), "Wan 2.2 14B %s (3/4, fixed idle -> idle)   %.1f min, %d frames @ %d fps" % (mv, j["minutes"], j["frames"], j["fps"]), fill=YEL, font=FS)
        for k in range(8):
            n = round(k * (len(fr) - 1) / 7); SH.paste(Image.open(fr[n]).convert("RGB").resize((T, T), Image.LANCZOS), (k * T, y + 24))
            d.text((k * T + 4, y + 28), "%.1fs" % (n / j["fps"]), fill=(20, 20, 20), font=FS)
        y += 24 + T
    SH.save(p); print("WROTE", p, SH.size)
