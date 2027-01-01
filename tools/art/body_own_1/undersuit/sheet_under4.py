# UNDER-4 proof sheets: A = face (MakeHuman source vs ours in grey, then three CC0 faces at five angles), B = hair (two pieces, four angles, tints, game distance).
# python sheet_under4.py <work us4> <out folder>
import sys
from PIL import Image, ImageDraw, ImageFont
W, O = sys.argv[1], sys.argv[2]; F = ImageFont.truetype("arial.ttf", 22); S = ImageFont.truetype("arial.ttf", 17)
def tile(p, s): return Image.open(p).convert("RGB").resize((s, s))
def sheet(rows, s, title, out):
    H = 50 + sum(s + 30 for _ in rows); Wd = max(len(r[1]) for r in rows) * s; im = Image.new("RGB", (Wd, H), (30, 31, 33)); d = ImageDraw.Draw(im); d.text((10, 12), title, font=F, fill=(235, 235, 235)); y = 50
    for lab, cells in rows:
        d.text((10, y + 4), lab, font=S, fill=(200, 200, 200)); y += 30
        for i, (p, cap) in enumerate(cells):
            im.paste(tile(p, s), (i * s, y)); d.text((i * s + 6, y + s - 22), cap, font=S, fill=(20, 20, 20))
        y += s
    im.save(out, quality=88); print("SHEET", out, im.size)
ang = [("close_headf", "front"), ("close_headq", "3/4"), ("close_heads", "side"), ("close_head_turn", "head turned 60"), ("far_head", "game distance")]
g = [("h_src_0", "front"), ("h_src_35", "35"), ("h_src_90", "side"), ("h_src_150", "back")]
sheet([("MakeHuman CC0 source head (grey, before reduction)", [(f"{W}/lk/{a}.png", c) for a, c in g]),
       ("ours UNDER-4 (grey, 1362 tris + eyeballs 128)", [(f"{W}/lk/{a.replace('src', 'u4')}.png", c) for a, c in g]),
       ("face 1: middle-aged light skin (CC0 MakeHuman)", [(f"{W}/r/{a}.png", c) for a, c in ang]),
       ("face 2: old light skin (CC0 MakeHuman) - suit untinted", [(f"{W}/r_tex_old/{a}.png", c) for a, c in ang]),
       ("face 3: middle-aged dark skin (CC0 MakeHuman) - suit untinted", [(f"{W}/r_tex_dark/{a}.png", c) for a, c in ang])],
      330, "UNDER-4 a: face - one head, ears welded, no face seam, three CC0 skins", f"{O}/UNDER4_a_face.jpg")
H = f"{W}/hair2"
sheet([("messy medium (1598 tris: locks + hairline cards + under-shell)", [(f"{H}/h2_messy_medium_{a}.png", c) for a, c in (("0", "front"), ("35", "35"), ("90", "side"), ("160", "back"), ("far", "game distance"))]),
       ("long, tied (1459 tris: combed locks + band + 7-lock tail)", [(f"{H}/h2_long_{a}.png", c) for a, c in (("0", "front"), ("35", "35"), ("90", "side"), ("160", "back"), ("far", "game distance"))]),
       ("one strand texture, tinted in the material (no moire)", [(f"{H}/h2_messy_medium_t_{t}.png", t) for t in ("black", "blond", "grey")] + [(f"{H}/h2_long_t_{t}.png", "tied " + t) for t in ("black", "grey")])],
      330, "UNDER-4 b: hair - the two method pieces (cut-out alpha, needs two-sided in the game)", f"{O}/UNDER4_b_hair.jpg")
