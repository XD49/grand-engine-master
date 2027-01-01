# BODY-OWN-1 / UNDER-1 phone sheets: three 1920-wide pictures with big labels from fit_undersuit.py's renders.
#   python sheet_undersuit.py <render folder> <out folder> <tris json: {"suit":n,...}>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; T = json.loads(sys.argv[3]); tot = sum(T.values())
F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
def sheet(name, tiles, labels, title, sub):
    W = 1920; th = int(W / len(tiles) * tiles[0].height / tiles[0].width); im = Image.new("RGB", (W, th + 190), (26, 27, 30)); d = ImageDraw.Draw(im)
    d.text((30, 18), title, font=F(56), fill=(240, 240, 240)); d.text((30, 90), sub, font=F(34), fill=(190, 190, 190))
    w = W // len(tiles)
    for i, (t, l) in enumerate(zip(tiles, labels)):
        t = t.convert("RGB").resize((w, th)); im.paste(t, (i * w, 190)); d.rectangle((i * w, 190 + th - 70, i * w + w, 190 + th), fill=(26, 27, 30)); d.text((i * w + 20, 190 + th - 62), l, font=F(46), fill=(255, 210, 120))
    im.save(f"{O}/{name}.jpg", quality=90); print("SHEET", name, im.size)
L = lambda n: Image.open(f"{R}/{n}.png")
t = L("tpose_q34"); sheet("UNDER1_a_tpose", [t], ["A1 heated under-suit, T pose"], "UNDER-1  the under-suit IS the body", f"{tot:,} tris: suit {T['suit']:,}, hood+face {T['head']}, gloves {T['hands']}, boots {T['boots']}")
sheet("UNDER1_b_poses", [L("pose_idle"), L("pose_run"), L("pose_aim")], ["IDLE", "RUN", "AIM"], "UNDER-1  in Coder 5's rifle clips", "skinned to the Mixamo skeleton, weights from our own inner body (no v03 surface)")
sheet("UNDER1_c_close", [L("close_headf"), L("close_hand"), L("close_foot")], ["HEAD", "HAND", "FOOT"], "UNDER-1  close up", f"hood + face {T['head']} tris, glove {T['hands'] // 2} tris each, boot {T['boots'] // 2} tris each")
