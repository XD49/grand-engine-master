# python sheets.py <folder with screens>  -> reports/art/art-hud-2/, positions.csv, positions.md
import hud3 as C, sys, os, csv, json, time; U = C.U; F_ = C.N.F; from PIL import Image, ImageDraw; S = sys.argv[1]+"/"; O = os.path.abspath(C.HERE+"/../../../../reports/art/art-hud-2")+"/"; os.makedirs(O, exist_ok=True); BG = (22, 25, 30); W = 1080
o = lambda n: Image.open(S+n+".png").convert("RGB"); B = {l: o("F_"+l) for l in ("day", "bliz", "fire", "dark")}; G = {l: o("G_"+l) for l in B}; NM = dict(day="White day", bliz="Blizzard", fire="Night by a fire", dark="Dark night"); fit = lambda i, w=W: i.resize((w, round(i.height*w/i.width)), Image.LANCZOS); cr = lambda i, b, k=2: i.crop(b).resize((round((b[2]-b[0])*k), round((b[3]-b[1])*k)), Image.LANCZOS)
def col(*L, g=10): im = Image.new("RGB", (max(i.width for i in L), sum(i.height+g for i in L)-g), BG); y = 0; [(im.paste(i, (0, y)), y := y+i.height+g) for i in L]; return im
def row(*L, g=16): im = Image.new("RGB", (sum(i.width+g for i in L)-g, max(i.height for i in L)), BG); x = 0; [(im.paste(i, (x, 0)), x := x+i.width+g) for i in L]; return im
def save(im, n):
    for _ in range(8):
        try: im.save(O+n+".png", optimize=True); print(n, im.size); return
        except OSError: time.sleep(1.5)
    raise SystemExit("could not write "+n)
def sheet(name, title, rows):
    im = Image.new("RGB", (W, 20000), BG); d = ImageDraw.Draw(im); d.text((24, 20), title, font=F_(42), fill=(236, 240, 245)); y = 96
    for t, i in rows:
        d.text((24, y+8), t, font=F_(29), fill=(240, 172, 96)); y += 52
        for l in (i.split("\n") if isinstance(i, str) else ()): assert d.textlength(l, font=F_(27, False)) < W-40, l; d.text((24, y+2), l, font=F_(27, False), fill=(226, 231, 237)); y += 42
        if not isinstance(i, str): im.paste(i, (0, y)); y += i.height
        y += 16
    save(im.crop((0, 0, W, y)), name)
_, old, tops = U.before(); lo, ro, mi = (0, 860, 540, 1080), (1380, 860, 1920, 1080), (560, 960, 1360, 1080)
A = json.load(open(C.HERE+"/measured.json"))["area"]
sheet("1_grid_before_after", "One grid", [("Cons first", "The life bar is 243 px long. It was 340.\nThe rifle is smaller, and so is the red rounds number.\nThe cables and hoses that stuck out are gone.\nThe left corner now has more in it than before."),
    ("Before: %d different top edges" % len(tops), fit(old)), ("Now: 3 top edges", fit(U.ruler(G["day"].copy()))), ("Now, left corner, 2 x, with the grid", cr(U.ruler(G["day"].copy()), lo)), ("Now, right corner, 2 x, with the grid", cr(U.ruler(G["day"].copy()), ro)),
    ("Before, without lines", fit(B["day"])), ("Now, without lines", fit(G["day"])), ("Left corner, 2 x: before, now", col(cr(B["day"], lo), cr(G["day"], lo))), ("Right corner, 2 x: before, now", col(cr(B["day"], ro), cr(G["day"], ro)))])
sheet("2_four_lights", "Before and after in four lights", [(f"{NM[l]}: before, then now", col(fit(B[l]), fit(G[l]))) for l in B]+[(f"{NM[l]}, 2 x: left, then right", col(cr(G[l], lo), cr(G[l], ro))) for l in B])
st = lambda n, l, k: cr(o(f"T_{n}_{l}"), (0, 990, 340, 1080), k)
def states(l):
    im = Image.new("RGB", (W, 4*106), BG); d = ImageDraw.Draw(im)
    for i, n in enumerate(("full", "half", "low", "empty")): im.paste(o(f"T_{n}_{l}").crop((0, 985, 340, 1080)), (220, i*106)); d.text((24, i*106+48), n, font=F_(30), fill=(236, 240, 245), anchor="lm")
    return im
sheet("3_glass_bars", "Life and warmth as glass tubes", [("Cons first", "He must learn it: red is life, amber is warmth.\nThe marks are thin. They cut the tube in eighths, no number.\nThe pale edge is only 2 px wide.\nFrost hides the marks where it is thick."), ("At 100 %, white day", states("day")), ("At 100 %, dark night", states("dark")),
    ("How low reads", "A pale edge shows the level, by brightness and not by colour alone.\nIt falls below the red and white line at a quarter.\nLife turns from dark red to bright red.\nWarmth turns pale, and frost covers the rest of the tube.\nAt zero warmth, frost reaches the life tube too."), ("3 x: full, half, low, empty", col(*[st(n, "day", 3) for n in ("full", "half", "low", "empty")]))])
cb = (900, 560, 1160, 800); lab = lambda k: row(*[cr(o(f"G_climb_{k}_{n}"), cb, 2) for n in ("ok", "low")]); bb = (780, 940, 1140, 1080)
sheet("4_stamina_options", "Stamina: the line, or glass", [("Cons first", "The glass by his hands is 20 px wide. The line is 12.\nThe glass on the item bar is far from his hands.\nHe would look down while he climbs."), ("A. Decided line by his hands. 62 %, then 22 %", lab("line")), ("B. The same place, in glass. 62 %, then 22 %", lab("hand")), ("C. Glass on the item bar. 62 %, then 22 %", col(*[cr(o(f"G_climb_bar_{n}"), bb, 3) for n in ("ok", "low")])),
    ("My pick: B", "It stays by his hands, and it matches the other bars.\nC gives a fourth top edge, at 975."), ("A, B, C on the whole screen", col(*[fit(o(f"G_climb_{k}_ok")) for k in ("line", "hand", "bar")]))])
P, M, K = o("G_pack"), o("G_map"), o("G_pick")
sheet("5_pack_map_pick", "Pack, map and picking up", [("Cons first", "30 places make the pack 150 px taller. It hides more of him.\nThe item pictures are still stand-ins, now with dirt on them."), ("Pack open: 30 places, and 10 on the bar", fit(P)), ("Pack, closer", cr(P, (570, 490, 1350, 1080), W/780)), ("State list, 100 % then 2 x", col(P.crop((0, 760, 540, 1080)), cr(P, (0, 760, 540, 1080)))), ("Map", fit(M)), ("Picking up, 3 x", cr(K, (1080, 540, 1320, 640), 3))])
NG = o("G_nogun_day"); C._pc.clear(); K_ = C.KIND.copy(); C.KIND.clear(); U._worn.clear(); C.F_OLD = U.screen("day"); C.KIND.update(K_); U._worn.clear(); ib = (582, 1005, 1338, 1080)
sheet("6_no_gun_and_item_dirt", "No gun in hand, and dirty items", [("Cons first", "The injector keeps its place, so it stands alone.\nThe still behind the HUD has a gun in it. Look at the HUD only."), ("White day", fit(NG)), ("Dark night", fit(o("G_nogun_dark"))), ("Right corner, 2 x", cr(NG, ro)), ("Items: before, now", col(cr(C.F_OLD, ib, W/756), cr(NG, ib, W/756)))])
save(G["day"], "true_size_day"); save(G["dark"], "true_size_dark")
# where each picture goes
RX = U.RX; T = [("item_bar", 582, 1005, "always", "bottom centre"), ("slot_selected", 588, 1011, "over the slot in his hand", "+75 px for each slot"), ("life_block", 0, 1005, "always", "bottom left"), ("liquid_life", 12, 1019.5, "life above 25 %", "cut to 243 x life. The last 9 px of the picture are the round end: keep them as a cap"), ("liquid_life_low", 12, 1019.5, "life 25 % or less", "same"), ("glass_life", 12, 1017, "always", "over the liquid"), ("liquid_warmth", 12, 1049.5, "warmth above 25 %", "cut to 243 x warmth, same cap"), ("liquid_warmth_low", 12, 1049.5, "warmth 25 % or less", "same"), ("glass_warmth", 12, 1047, "always", "over the liquid"),
    ("frost", 12, 1047, "warmth below 98 %", "over the glass. Clear up to 7 px after the level, then fades in over 20 px. Also on the life tube (top 1017) at zero warmth"), ("gun_block", RX, 1005, "gun in hand", "bottom right"), ("tile_a", 0, 930, "first state", "bottom left"), ("tile_b", 75, 930, "second state", "bottom left. A fourth state uses this one again, at 225"), ("tile_c", 150, 930, "third state", "bottom left"), ("injector_tile", 1851, 930, "always", "bottom right"), ("injector_feet", 1851, 930, "gun in hand", "bottom right. Under injector_tile. Hide it together with gun_block"), ("clock_tab", 1851, 894, "injector waits", "bottom right. The fed clock is the same picture at 0, 894"),
    ("pack_panel", 582, 615, "pack open", "bottom centre"), ("list_panel", 0, 774, "pack open", "bottom left"), ("map_ring", 552, 93, "on M", "middle. File is in ../v02/png"), ("climb_line", 1029, 630, "climbing", "option A. Example place"), ("stamina_hand", 1025, 623, "climbing", "option B. Liquid and glass top 633, 138 high, filled from below, round end at the top"), ("stamina_bar", 813, 975, "climbing", "option C. Liquid and glass left 827, 266 long"), ("prompt_plate", 1113, 555, "near a thing", "example place"), ("hold_bar", 1113, 609, "holding the key", "example place")]
with open("positions.csv", "w", newline="") as f:
    w = csv.writer(f); w.writerow("piece,box_left,box_top,png_left,png_top,png_width,png_height,margin,when,note".split(","))
    for n, x, y, a, b in T: q = Image.open(C.path(n)); p = C.PAD[n]; w.writerow([n, x, y, x-p, C.R(y)-p, q.width, q.height, p, a, b])
R = list(csv.reader(open("positions.csv"))); open("positions.md", "w").write("# Where each picture goes, 1920 x 1080\n\n`png/<piece>.png`, and `@2x` for 4K. Box is the metal; the picture is bigger by its margin on each side.\nBoxes are the UI Designer's `reports/ui/ui-grid-1/positions.json`, but the pack is 150 px taller: six rows, slot tops 555 + 75 per row, title strip 513 to 549. Texts are there too.\nLayers of a tube, bottom to top: block, liquid, glass, frost.\n\n|"+"|".join(R[0])+"|\n|"+"---|"*len(R[0])+"\n"+"\n".join("|"+"|".join(r)+"|" for r in R[1:])+"\n")
# item pictures with their dirt, for the slots (59 px and @2x)
os.makedirs("png/items", exist_ok=True); import numpy as np
for n in C.KIND:
    for k, t in ((1, ""), (2, "@2x")): c, a = C.picture(n, (118 if n == "rifle_side" else 50 if n == "injector" else 59)*k); Image.fromarray(np.dstack([np.clip(c, 0, 255), a*255]).round().astype("u1"), "RGBA").save(f"png/items/{n}{t}.png")
