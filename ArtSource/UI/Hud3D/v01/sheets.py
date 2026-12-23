# python sheets.py <folder with the composed screens>  -> reports/art/art-hud-1/ and positions.csv / positions.md
import sys, os, json, csv; import compose as C, numpy as np; from PIL import Image, ImageDraw
S = sys.argv[1]+"/"; O = os.path.abspath(C.HERE+"/../../../../reports/art/art-hud-1")+"/"; os.makedirs(O, exist_ok=True); F_ = C.N.F; o = lambda n: Image.open(S+n+".png").convert("RGB"); KS = (("D", "drawn, UI-FRAME-1"), ("F", "rendered, full"), ("L", "rendered, light")); M = json.load(open("measured.json"))
def sheet(name, title, sub, rows, W=1080):
    H_ = 150+sum((r[1].height if not isinstance(r[1], str) else 46*len(r[1].split("\n")))+64 for r in rows); im = Image.new("RGB", (W, H_), (22, 25, 30)); d = ImageDraw.Draw(im); d.text((24, 20), title, font=F_(44), fill=(236, 240, 245)); d.text((24, 82), sub, font=F_(25, False), fill=(170, 178, 188)); y = 134
    for t, i in rows:
        d.text((24, y+10), t, font=F_(30), fill=(240, 172, 96)); y += 52
        if isinstance(i, str):
            for l in i.split("\n"): d.text((24, y+4), l, font=F_(27, False), fill=(226, 231, 237)); y += 46
        else: im.paste(i, (0, y)); y += i.height
        y += 12
    im.crop((0, 0, W, y+10)).save(O+name+".png", optimize=True); print(name, im.size)
fit = lambda i, w=1080: i.resize((w, round(i.height*w/i.width)), Image.LANCZOS)
def pair(a, b, g=12): h = max(a.height, b.height); im = Image.new("RGB", (a.width+b.width+g, h), (22, 25, 30)); im.paste(a, (0, 0)); im.paste(b, (a.width+g, 0)); return im
a = {k: M[k]["area"] for k in "DFL"}
sheet("1_drawn_against_rendered", "HUD hardware: drawn, then rendered", "A try, not decided. The item bar sits on the bottom edge in the two new ones.", [
    ("Cons first", f"Full covers {a['F'][0]:.1f} % of the screen. Drawn covers {a['D'][0]:.1f} %, light {a['L'][0]:.1f} %.\nIts rims grow 3 to 15 px past the drawn ones.\nFull pulls the eye to the edges more than light does.\nIce sits on every piece now, so ice alone no longer says 'cold'.\nLight numbers are weaker on snow. Table on sheet 4.")]
    + [(t, fit(o(k+"_day"))) for k, t in KS] + [("Item bar, 1.5 x: "+t, fit(o(k+"_day").crop((575, 900 if k == "D" else 980, 1295, 1000 if k == "D" else 1080)))) for k, t in KS]
    + [("Right corner, 2 x: "+t, o(k+"_day").crop((1420, 815, 1920, 1060)).resize((1000, 490), Image.LANCZOS)) for k, t in KS] + [("Left corner, 2 x: "+t, o(k+"_day").crop((20, 895, 540, 1055)).resize((1040, 320), Image.LANCZOS)) for k, t in KS])
sheet("2_four_lights", "The four stills", "White day, blizzard (drawn by the UI Designer), fire at night, dark night.", [(f"{n}: {t}", fit(o(f"{k}_{l}"))) for l, n in C.F.LIGHTS for k, t in KS[1:]])
sheet("3_pack_map_climb_prompt", "Pack, map, climbing, picking up", "Same places as UI-FRAME-1, except the item bar, now on the bottom edge.", [(f"{n}: {t}", fit(o(f"{k}_{f}"))) for f, n in (("pack", "Pack"), ("map", "Map on M")) for k, t in KS] + [(f"Climbing, then picking up: {t}", pair(o(k+"_climb").crop((760, 500, 1294, 800)), o(k+"_pick").crop((913, 430, 1447, 730)))) for k, t in KS])
rows = C.F.ROWS; W = 1080; im = Image.new("RGB", (W, 90+74*len(rows)), (28, 31, 37)); d = ImageDraw.Draw(im)
for i, (_, n) in enumerate(C.F.LIGHTS): d.text((440+i*170, 44), {"night by a fire": "fire"}.get(n, n), font=F_(30), fill=(236, 240, 245), anchor="mm")
for j, r in enumerate(rows):
    y = 90+74*j; d.line([(20, y), (W-20, y)], fill=(60, 64, 72)); d.text((24, y+37), r, font=F_(30, False), fill=(226, 231, 237), anchor="lm")
    for i, (l, _) in enumerate(C.F.LIGHTS): v = [M[k]["con"][f"{r}|{l}"] for k in "DFL"]; d.text((440+i*170, y+37), "%.1f %.1f %.1f" % tuple(v), font=F_(21), fill=(236, 240, 245), anchor="mm")
def nine(n, w):                                                          # stretch only the middle of a plate
    q = Image.open(f"png/{n}@2x.png"); e = 2*(14+44); m = q.crop((e, 0, q.width-28-36, q.height)); r = q.crop((q.width-28-36, 0, q.width, q.height)); out = Image.new("RGBA", (2*(w+28), q.height)); out.paste(q.crop((0, 0, e, q.height)), (0, 0)); out.paste(m.resize((out.width-e-r.width, q.height), Image.LANCZOS), (e, 0)); out.paste(r, (out.width-r.width, 0)); return out
st = Image.new("RGB", (W, 380), (176, 180, 184))
for i, n in enumerate(("prompt_plate", "prompt_plate_light")):
    for j, w in enumerate((162, 260)): q = nine(n, w); st.paste(q, (20+j*420, 10+i*185), q)
res = Image.new("RGB", (W, 330), (176, 180, 184)); x = 10
for k in (720, 1080, 1440, 2160): q = Image.open("png/injector_frame@2x.png"); z = k/2160; q = q.resize((round(q.width*z), round(q.height*z)), Image.LANCZOS); res.paste(q, (x, 20), q); ImageDraw.Draw(res).text((x+20, 250), f"{k}p", font=F_(26), fill=(20, 22, 26)); x += q.width+60
sheet("4_reading_and_scaling", "Reading strength, stretching, other screens", "Good is 4.5 for small text and 3 for the big number.", [("Each cell: drawn, full, light", im), ("Stretched for a longer word: 1 x, then 1.6 x", st), ("One picture file, four screen heights", res)])
for k, n in (("D", "drawn"), ("F", "full"), ("L", "light")): o(k+"_day").save(O+f"true_size_{n}.png", optimize=True)
# positions: left, top of each PNG on a 1920 x 1080 screen
B = 992; T = [("item_bar", 579, 909+C.DROP, "all the time", "light goes 6 px lower: top + 6"), ("slot_selected", 588, 915+C.DROP, "over the slot in his hand; slot n is + 75 px each", "light + 6"), ("gun_housing", 1568, 936, "all the time", "glass at + 194, + 12, size 106 x 80"), ("injector_frame", 1816, 860, "all the time", "glass at + 34, + 32, size 24 x 26"), ("clock_tab", 1806, 829, "while the injector waits", "also under the fed tile at 35, 979"), ("tile_frame", 40, 912, "one per state, + 76 px each", "in the pack: 54, 528, then + 88 down"), ("life_housing", 40, 1016, "all the time", "slot at + 9, + 6, size 340 x 12, as v05"), ("life_ice", 40, 1016, "show from the left: 358 x cold", "one file for both weights"), ("plus_plate", 401, 1016, "all the time", "one file for both weights"), ("climb_line", 1018, 616, "while he climbs", "slot at + 4, + 4, size 5 x 150"), ("prompt_plate", 1099, 536, "example place; moves with the thing", "made for 'search', stretch the middle"), ("hold_bar", 1100, 586, "under the prompt while held", "slot at + 4, + 4, 5 high"), ("pack_panel", 763, 516, "pack open", "slots at + 12, + 42, step 75"), ("hand_panel", 1179, 687, "pack open", "rows at + 16, + 42 and + 108, size 373 x 60"), ("list_panel", 40, 516, "pack open", "glass at + 467, + 15, size 80 x 28"), ("map_ring", 552, 68, "on M", "middle 960, 476; glass radius 376, not in the file")]
with open("positions.csv", "w", newline="") as f:
    w = csv.writer(f); w.writerow("piece,box_left,box_top,png_left,png_top,png_width,png_height,margin,has_light,when,note".split(","))
    for n, x, y, when, note in T: q = Image.open(f"png/{n}.png"); p = C.PAD[n]; w.writerow([n, x, y, x-p, y-p, q.width, q.height, p, "yes" if os.path.exists(f"png/{n}_light.png") else "no", when, note])
R = list(csv.reader(open("positions.csv"))); open("positions.md", "w").write("# Where each piece goes, 1920 x 1080\n\n`png/<piece>.png` is full weight, `png/<piece>_light.png` is light, `@2x` is double size for 4K.\nBox is the layout's own box from UI-FRAME-1. Every PNG has a clear margin round it, so place it at png left and png top.\n\n|"+"|".join(R[0])+"|\n|"+"---|"*len(R[0])+"\n"+"\n".join("|"+"|".join(r)+"|" for r in R[1:])+"\n")
