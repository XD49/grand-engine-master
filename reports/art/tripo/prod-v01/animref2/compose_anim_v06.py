"""Knocker A anim v06 (rig keyframe pass after the director's yes on the AI ref picks v02). Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in animref2:
  python compose_anim_v06.py clips  -> anim_v06/knocker_<action>_v06.gif + .mp4  (side | 3/4, floor line, per-frame check numbers)
  python compose_anim_v06.py sheet  -> anim_v06/knocker_anim_v06_sheet.png
Reads anim_v06/checks_anim_v06.json, stats_anim_v06.json and frames_v06/ written by knocker_anim_v06.py. Refuses to overwrite.
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "anim_v06"); FD = os.path.join(OUT, "frames_v06")
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
try: F = ImageFont.load_default(size=22); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
YEL, WHT, GRN, RED, BG, BAR = (242, 178, 38), (235, 225, 200), (90, 220, 120), (235, 70, 60), (30, 30, 34), (20, 20, 24)
CJ = json.load(open(os.path.join(OUT, "checks_anim_v06.json"))); SJ = json.load(open(os.path.join(OUT, "stats_anim_v06.json")))
SUM, CH, GP = CJ["summary"], CJ["frames"], SJ["ground_px_480"]
HIT = {"smash": SJ["hit_frames"]["smash"]["frame"], "punch": SJ["hit_frames"]["punch"]["frame"]}
def new(p):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
    return p
def bar(im, text, col=WHT, h=24):
    d = ImageDraw.Draw(im); d.rectangle((0, 0, im.width, h), fill=BAR); d.text((6, 3), text, fill=col, font=FS); return im
def label(action, f):
    """per-frame check line + whether the frame passes"""
    if action == "walk":
        r = CH["walk"][f]; parts = []; ok = True
        for k in ("R", "L"):
            L = r[k]
            if L["phase"] == "stance":
                parts.append("%s %s-contact err %.3f" % (k, L["mode"], L["contact_err"])); ok &= L["contact_err"] <= 0.01
            else:
                parts.append("%s swing clear %.2f" % (k, L["clearance"]))
        c = " CONTACT R fwd" if f == 0 else (" CONTACT L fwd" if f == 20 else (" HAMMER PLANTS" if f == 8 else ""))
        if r["hammer"] == "planted": parts.append("hammer planted, err %.3f low %.3f" % (r["ham_contact_err"], r["hammer_low"])); ok &= r["ham_contact_err"] <= 0.01 and abs(r["hammer_low"]) <= 0.01
        return "walk f%02d %.2fs%s | %s" % (f, f / 30, c, " | ".join(parts)), ok
    r = CH[action][f]; ok = r["feet_ok"] and r["hammer_ok"]
    t = "%s f%02d %.2fs | feet flat: %s (gap R %.3f L %.3f) | hammer low %.3f m" % (action, f, f / 30, "yes" if r["feet_ok"] else "NO", abs(r["gap_R"]), abs(r["gap_L"]), r["hammer_low"])
    if action in HIT and f == HIT[action]: t += "  << HIT"
    if action == "punch": t += " | reach %.2f m" % r["claw_reach"]
    return t, ok
def pair(action, f, w=480):
    S = Image.new("RGB", (w * 2, w + 24), BG); d = ImageDraw.Draw(S)
    for j, k in enumerate(("side", "threeq")):
        im = Image.open(os.path.join(FD, action, k, "f%03d.png" % f)).convert("RGB")
        ImageDraw.Draw(im).line((0, GP[k], im.width, GP[k]), fill=GRN, width=2); S.paste(im.resize((w, w), Image.LANCZOS), (j * w, 24))
    t, ok = label(action, f); return bar(S, t, GRN if ok else RED)
def ffm(tmp, fps, g, m):
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-filter_complex",
                    "split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0", g], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "18", m], check=True)
NFR = {"walk": 40, "smash": 53, "punch": 41}
mode = sys.argv[1]
if mode == "clips":
    for a, n in NFR.items():
        g, m = new(os.path.join(OUT, "knocker_%s_v06.gif" % a)), new(os.path.join(OUT, "knocker_%s_v06.mp4" % a)); tmp = tempfile.mkdtemp(prefix="kan5_")
        reps = 3 if a == "walk" else 1
        for i in range(n * reps): pair(a, i % n).save(os.path.join(tmp, "f%03d.png" % i))
        ffm(tmp, 30, g, m); shutil.rmtree(tmp); print("WROTE", g)
elif mode == "sheet":
    p = new(os.path.join(OUT, "knocker_anim_v06_sheet.png")); T = 240; N = 8; W = T * N
    rows = [("CRUTCH WALK (side): right foot 0, HAMMER PLANTS 8-16 as a third foot, left foot 20; 40-frame loop, 1.8 m/s at 1x (2.4 m/s at 1.33x)", "walk", "side", [0, 4, 8, 12, 16, 20, 26, 34]),
            ("crutch walk (3/4)", "walk", "threeq", [0, 4, 8, 12, 16, 20, 26, 34]),
            ("smash (side): idle 0, lift 12, overhead 18-23, falls 27, HIT 30 (hammer on the floor), hold 36, recover 42, idle 52", "smash", "side", [0, 12, 18, 23, 27, 30, 36, 52]),
            ("smash (3/4)", "smash", "threeq", [0, 12, 18, 23, 27, 30, 36, 52]),
            ("punch (side): pull back 10, coil 14, HIT 18 at full reach, hold to 28, back to idle 40", "punch", "side", [0, 10, 14, 16, 18, 23, 28, 40]),
            ("punch (3/4)", "punch", "threeq", [0, 10, 14, 16, 18, 23, 28, 40]),
            ("locked idle v05 (3/4), 90-frame breathing loop, hammer resting at 0", "idle", "threeq", [0, 15, 30, 45, 60, 75])]
    w, s, pu, idl = SUM["walk"], SUM["smash"], SUM["punch"], SUM["idle"]
    lines = [("Knocker A anim v06: keyed by hand in Blender from the director-approved AI reference picks v02 (smash: Wan v3 poses, punch: v2 reach pose; walk: GM's crutch walk, no clip).", YEL),
             ("Hammer rests at 0 (was 2 cm under): idle %.3f-%.3f m, smash start/end %.3f/%.3f m, punch min %.3f m. Smash HIT frame %d: hammer low %.3f m (frames 26-32: %s)." % (
                 idl["hammer_low_range"][0], idl["hammer_low_range"][1], s["start_end_hammer"][0], s["start_end_hammer"][1], pu["hammer_min"], HIT["smash"], s["hit_hammer_low"],
                 ", ".join("%.2f" % v for v in s["hit_frames_around"])), WHT),
             ("Smash: feet flat %d/%d frames, min knee bend %.1f deg (no knee bends backwards). Punch: feet flat %d/%d, reach at HIT %.2f m, held %s m (target 2.3 m), min knee %.1f deg." % (
                 s["feet_ok"], s["frames"], s["knee_min"], pu["feet_ok"], pu["frames"], pu["reach_at_hit"], "/".join("%.2f" % v for v in pu["reach_hold"]), pu["knee_min"]), GRN),
             ("Crutch walk (GM's 3-beat call): the hammer plants on the floor %d-%d like a third foot, its contact locked (on the floor within %.3f m, slides %.4f m/frame, sideways drift %.3f m); the body sways and leans onto it." % (
                 w["hammer_plant"][0], w["hammer_plant"][1], max(abs(x) for x in w["hammer_plant_low"]), w["hammer_plant_max_slide"], w["hammer_plant_x_drift"]), GRN),
             ("Feet: planted contact point locked (max error %.3f m, slide %.4f m/frame); a heavy settle after each of the 3 contacts; swing foot clears %.2f m; off the plant the hammer stays %.2f m+ clear." % (
                 w["max_contact_err"], w["max_slide_per_frame"], w["min_swing_clearance_mid"], w["hammer_swing_min"]), GRN),
             ("Rig limit, GM call 12-04 (no rig change): no ankle bone, so the long feet roll heel/toe in stance (max sole dip %.3f m), revisit only if it shows in game. Green line = floor; green bar = frame passes." % w["max_stance_gap"], WHT)]
    HEAD = 10 + len(lines) * 22 + 8; H = HEAD + len(rows) * (24 + T)
    SH = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(SH)
    for i, (t, col) in enumerate(lines): d.text((10, 6 + i * 22), t, fill=col, font=FS)
    y = HEAD
    for title, a, k, frs in rows:
        d.rectangle((0, y, W, y + 24), fill=BAR); d.text((6, y + 4), title, fill=YEL, font=FS)
        for i, f in enumerate(frs):
            im = Image.open(os.path.join(FD, a, k, "f%03d.png" % f)).convert("RGB")
            ImageDraw.Draw(im).line((0, GP[k], im.width, GP[k]), fill=GRN, width=3)
            SH.paste(im.resize((T, T), Image.LANCZOS), (i * T, y + 24))
            hit = a in HIT and f == HIT[a]; ok = label(a, f)[1] if a != "idle" else CH["idle"][f]["feet_ok"]
            d.rectangle((i * T, y + 24, i * T + 92, y + 44), fill=BAR)
            d.text((i * T + 4, y + 27), "f%02d%s" % (f, " HIT" if hit else ""), fill=(YEL if hit else (GRN if ok else RED)), font=FS)
        y += 24 + T
    SH.save(p); print("WROTE", p, SH.size)
