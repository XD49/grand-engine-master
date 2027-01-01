# BODY-OWN-1 / UNDER-2 proof sheets: four 1920-wide pictures with big labels from fit_undersuit2.py's renders.
#   python sheet_undersuit2.py <render folder> <out folder> <tris json: {"suit":n,"head":n,"hair":n,"hands":n,"feet":n}>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; T = json.loads(sys.argv[3]); tot = T["suit"] + T["head"] + T["hands"] + T["feet"]
F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
def row(tiles, labels, W=1920):
    w = W // len(tiles); th = int(w * tiles[0].height / tiles[0].width); im = Image.new("RGB", (W, th), (26, 27, 30)); d = ImageDraw.Draw(im)
    for i, (t, l) in enumerate(zip(tiles, labels)):
        im.paste(t.convert("RGB").resize((w, th)), (i * w, 0)); d.rectangle((i * w, th - 62, i * w + w, th), fill=(26, 27, 30)); d.text((i * w + 16, th - 56), l, font=F(40 if len(tiles) < 5 else 30), fill=(255, 210, 120))
    return im
def sheet(name, rows, title, sub):
    H = 190 + sum(r.height for r in rows) + 6 * (len(rows) - 1); im = Image.new("RGB", (1920, H), (26, 27, 30)); d = ImageDraw.Draw(im)
    d.text((30, 18), title, font=F(56), fill=(240, 240, 240)); d.text((30, 90), sub, font=F(32), fill=(190, 190, 190)); y = 190
    for r in rows: im.paste(r, (0, y)); y += r.height + 6
    im.save(f"{O}/{name}.jpg", quality=90); print("SHEET", name, im.size)
L = lambda n: Image.open(f"{R}/{n}.png")
sheet("UNDER2_a_tpose", [row([L("tpose_q34"), L("tpose_back")], ["FRONT 3/4", "BACK 3/4"])], "UNDER-2  one-piece suit, bare head, bare feet",
      f"{tot:,} tris: suit {T['suit']:,}, head {T['head']}, gloves {T['hands']}, feet {T['feet']}  (+{T['hair']} hair cap variant)")
sheet("UNDER2_b_poses", [row([L("pose_idle"), L("pose_run"), L("pose_aim")], ["IDLE", "RUN", "AIM"])], "UNDER-2  in Coder 5's rifle clips", "skinned to the Mixamo skeleton; weights from our inner body, gloves keep the MakeHuman hand weights")
sheet("UNDER2_c_close", [row([L("close_headf"), L("close_heads"), L("close_hair"), L("close_shoulder_t")], ["FACE FRONT", "FACE SIDE", "HAIR CAP VARIANT", "SHOULDER T"]),
                         row([L("close_shoulder_down"), L("close_shoulder_up"), L("close_hipf"), L("close_hip_run")], ["SHOULDER ARM DOWN", "SHOULDER ARM UP", "HIP + CROTCH", "HIP IN RUN"]),
                         row([L("close_hipb"), L("close_hand"), L("close_palm"), L("close_foot")], ["HIP BACK", "HAND", "PALM", "BARE FOOT"])],
      "UNDER-2  close up", f"head {T['head']} tris with eyes, gloves {T['hands'] // 2} each, feet {T['feet'] // 2} each; skin = CC0 MakeHuman photo, painted down")
sheet("UNDER2_d_colourways", [row([L("cw_orange"), L("cw_blue"), L("cw_red")], ["ORANGE + CHARCOAL", "BLUE + LIGHT GREY", "MY PICK: RED + BLACK"])], "UNDER-2  three colourways", "clean quilted panels, piped seams, wear only at knees, elbows and cuffs")
