# BODY-OWN-1 / UNDER-3 proof sheets: five 1920-wide pictures with big labels from fit_undersuit3.py's renders.
#   python sheet_undersuit3.py <render folder> <out folder> <tris json: {"suit":n,"head":n,"hands":n,"feet":n}>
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
sheet("UNDER3_a_tpose", [row([L("tpose_q34"), L("tpose_back")], ["FRONT 3/4", "BACK 3/4"])], "UNDER-3  made-garment panels, orange default",
      f"{tot:,} tris: suit {T['suit']:,}, head {T['head']} (ears + eyes), gloves {T['hands']}, feet {T['feet']}")
sheet("UNDER3_b_poses", [row([L("pose_idle"), L("pose_run"), L("pose_aim")], ["IDLE", "RUN", "AIM"])], "UNDER-3  in Coder 5's rifle clips", "skinned to the Mixamo skeleton, same weights method as UNDER-2")
sheet("UNDER3_c_neck_face", [row([L("close_neckf"), L("close_necks"), L("close_neckb"), L("close_neck_turn")], ["NECK FRONT", "NECK SIDE", "NECK BACK", "HEAD TURNED 60"]),
                             row([L("close_headf"), L("close_heads"), L("close_ear"), L("far_head")], ["FACE FRONT", "FACE SIDE", "EAR (MAKEHUMAN)", "GAME DISTANCE"])],
      "UNDER-3  neck, collar and face", "lower collar, neck runs 5 cm down inside it; human ears; lids in the face's own tone")
sheet("UNDER3_d_body", [row([L("close_shoulder_t"), L("close_shoulder_down"), L("close_shoulder_up"), L("close_hipf")], ["LEATHER CAP, T", "CAP, ARM DOWN", "CAP, ARM UP", "HIP FRONT"]),
                        row([L("close_hipb"), L("close_hip_run"), L("close_hand"), L("close_foot")], ["HIP BACK", "HIP IN RUN", "HAND", "TOES"])],
      "UNDER-3  shoulder caps, panels, feet", "modelled padded leather caps with a stitched rim; knee and elbow panels; grooved toes")
sheet("UNDER3_e_player_colours", [row([L("cw_orange"), L("cw_red"), L("cw_blue"), L("cw_black")], ["ORANGE (DEFAULT)", "RED", "BLUE", "BLACK"]),
                                  row([L("cwb_orange"), L("cwb_red"), L("cwb_blue"), L("cwb_black")], ["", "", "", ""])],
      "UNDER-3  player colour: ONE texture set + a tint", "grey suit albedo x tint through a mask; trims, leather caps, zip and skin keep their own colour")
