# python sheets.py <folder with the composed screens>  -> reports/art/art-hud-1/ and positions.csv / positions.md
import sys, os, json, csv; import compose as C, numpy as np; from PIL import Image, ImageDraw
S = sys.argv[1]+"/"; O = os.path.abspath(C.HERE+"/../../../../reports/art/art-hud-1")+"/"; os.makedirs(O, exist_ok=True); F_ = C.N.F; o = lambda n: Image.open(S+n+".png").convert("RGB"); KS = (("D", "drawn, UI-FRAME-1"), ("F", "full"), ("L", "light")); M = json.load(open("measured.json"))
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
a = {k: M[k]["area"] for k in "DFL"}; SNOW = (176, 180, 184)
def on(n, crop): q = Image.open(f"png/{n}@2x.png").crop(crop); im = Image.new("RGB", q.size, SNOW); im.paste(q, (0, 0), q); return im
def col(*L, g=12): w = max(i.width for i in L); im = Image.new("RGB", (w, sum(i.height+g for i in L)-g), (22, 25, 30)); y = 0; [(im.paste(i, (0, y)), y := y+i.height+g) for i in L]; return im
cr = lambda i, b, k=2: i.crop(b).resize(((b[2]-b[0])*k, (b[3]-b[1])*k), Image.LANCZOS)
P = Image.open(S+"prop_front.png"); P = P.crop(P.getbbox()); P = P.resize((round(P.width*1000/P.height), 1000), Image.LANCZOS); x = P.width+40; m = Image.new("RGB", (1080, 1020), SNOW); m.paste(P, (20, 10), P); q = Image.open("png/pack_panel@2x.png").crop((0, 20, 1080-x, 680)); m.paste(q, (x, 0), q); q = Image.open("png/gun_housing@2x.png").crop((0, 10, 1080-x, 268)); m.paste(q, (x, 720), q)
LK = Image.open(S+"prop_front.png").crop((330, 330, 560, 640)).resize((530, 714), Image.LANCZOS); bg = Image.new("RGB", LK.size, SNOW); bg.paste(LK, (0, 0), LK); hd = on("pack_panel", (520, 60, 840, 491)).resize((530, 714), Image.LANCZOS)
sheet("1_beside_the_locker", "HUD metal beside our real locker", "CF_Locker_Standing_Closed from the crash field, dark steel paint. Same light on both.", [
    ("Cons first", "The HUD is much sharper than the locker, as it is seen up close.\nChips have a crisp lip here and are soft on the locker.\nThe locker is now the cleaner of the two: it needs dirt.\nThe locker has bigger bare patches."),
    ("Locker, pack panel, gun block. HUD: 4K file at 100 %", m), ("Closer: locker door, then pack panel at 1.7 x", pair(bg, hd, 20))])
D, X, Mp, Pk, Cl = (o("F_"+n) for n in ("day", "pack", "map", "pick", "climb"))
sheet("2_every_piece_100", "Every piece at 100 %", "Full weight. 100 % is one picture pixel for one pixel on a 1080p screen.", [
    ("Item bar, 100 %", D.crop((520, 950, 1400, 1080))), ("Item bar, 2 x, left then right", col(cr(D, (536, 985, 1076, 1080)), cr(D, (880, 985, 1420, 1080)))),
    ("Gun block, injector, clock, 100 % then 3 x", col(D.crop((1560, 850, 1920, 1080)), cr(D, (1560, 850, 1920, 1080), 3))),
    ("State tiles, clock, life bar, 100 % then 2 x", col(D.crop((0, 930, 420, 1080)), cr(D, (0, 930, 420, 1080)))),
    ("Pack panel, 100 %", X.crop((730, 490, 1190, 890))), ("By hand panel, 100 %", X.crop((1150, 660, 1610, 890))), ("State list, 100 %", X.crop((0, 490, 600, 800))),
    ("Map ring, top, 100 %", Mp.crop((540, 50, 1390, 330))), ("Map ring, 3 x", cr(Mp, (1140, 90, 1420, 330), 3)),
    ("Prompt plate and hold bar, 100 % then 3 x", col(Pk.crop((1080, 520, 1290, 615)), cr(Pk, (1080, 520, 1290, 615), 3))), ("Climb line, 100 % and 3 x", pair(Cl.crop((960, 600, 1090, 790)), cr(Cl, (960, 600, 1090, 790), 3)))])
E3 = (("drawn, UI-FRAME-1", o("D_day")), ("first round, full", Image.open(S+"V1_day.png").convert("RGB")), ("before the dirt pass, full", o("V2_day")), ("now, full", D), ("now, light", o("L_day")))
sheet("3_on_the_edges", "Everything stands on its edge", "Item bar, gun block, injector, state row, life bar, state list.", [
    ("Cons first", f"Full covers {a['F'][0]:.1f} % of the screen. First round 7.2 %, drawn {a['D'][0]:.1f} %, light {a['L'][0]:.1f} %.\nSo full still hides a little more than the drawn one.\nThe state row touches the left edge, not the bottom:\nthe life bar and the food clock are under it.\nThe lower icicles of the life bar are off the screen.\nThe pack stays put, so the gap above the bar grew.")]
    + [(t, fit(i)) for t, i in E3] + [("Bottom left, 2 x: "+t, cr(i, (0, 895, 540, 1080))) for t, i in E3] + [("Bottom right, 2 x: "+t, cr(i, (1380, 820, 1920, 1080))) for t, i in E3])
sheet("4_four_lights", "The four stills", "White day, blizzard (drawn by the UI Designer), fire at night, dark night.", [(f"{n}: {t}", fit(o(f"{k}_{l}"))) for l, n in C.F.LIGHTS for k, t in KS[1:]])
sheet("5_pack_map_climb_prompt", "Pack, map, climbing, picking up", "The state list now hangs on the left edge. The rest is where UI-FRAME-1 had it.", [(f"{n}: {t}", fit(o(f"{k}_{f}"))) for f, n in (("pack", "Pack"), ("map", "Map on M")) for k, t in KS] + [(f"Climbing, then picking up: {t}", pair(o(k+"_climb").crop((760, 500, 1294, 800)), o(k+"_pick").crop((913, 430, 1447, 730)))) for k, t in KS])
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
sheet("6_reading_and_scaling", "Reading strength, stretching, other screens", "Good is 4.5 for small text and 3 for the big number.", [("Each cell: drawn, full, light", im), ("Stretched for a longer word: 1 x, then 1.6 x", st), ("One picture file, four screen heights", res)])
for k, n in (("D", "drawn"), ("F", "full"), ("L", "light")): o(k+"_day").save(O+f"true_size_{n}.png", optimize=True)
# positions: left, top of each PNG on a 1920 x 1080 screen
T = [("item_bar", 579, 1005, "all the time", "runs off the bottom edge"), ("slot_selected", 588, 1011, "over the slot in his hand", "slot n is + 75 px each; its lower edge is on the screen edge"), ("gun_housing", 1611, 980, "all the time", "runs off right and bottom; glass at + 194, + 12, size 106 x 80"), ("injector_frame", 1858, 904, "all the time", "runs off right; glass at + 34, + 32, size 24 x 26"), ("clock_tab", 1847, 873, "while the injector waits", "also under the fed tile, at -1, 1019"), ("tile_a", 0, 952, "first state", "in the pack list: 14, 528"), ("tile_b", 76, 952, "second state", "in the pack list: 14, 616"), ("tile_c", 152, 952, "third state", "in the pack list: 14, 704; a fourth starts at a again, + 76"), ("life_housing", 0, 1056, "all the time", "runs off left and bottom; slot at + 9, + 6, size 340 x 12, as v05"), ("life_ice", 0, 1056, "show from the left: 358 x cold", "one file for both weights"), ("plus_plate", 361, 1055, "all the time", "one file for both weights"), ("climb_line", 1018, 616, "while he climbs", "slot at + 4, + 4, size 5 x 150"), ("prompt_plate", 1099, 536, "example place; moves with the thing", "made for 'search', stretch the middle"), ("hold_bar", 1100, 586, "under the prompt while held", "slot at + 4, + 4, 5 high"), ("pack_panel", 763, 516, "pack open", "slots at + 12, + 42, step 75"), ("hand_panel", 1179, 687, "pack open", "rows at + 16, + 42 and + 108, size 373 x 60"), ("list_panel", 0, 516, "pack open", "runs off left; glass at + 467, + 15, size 80 x 28"), ("map_ring", 552, 68, "on M", "middle 960, 476; glass radius 376, not in the file")]
with open("positions.csv", "w", newline="") as f:
    w = csv.writer(f); w.writerow("piece,box_left,box_top,png_left,png_top,png_width,png_height,margin,has_light,when,note".split(","))
    for n, x, y, when, note in T: q = Image.open(f"png/{n}.png"); p = C.PAD[n]; w.writerow([n, x, y, x-p, y-p, q.width, q.height, p, "yes" if os.path.exists(f"png/{n}_light.png") else "no", when, note])
R = list(csv.reader(open("positions.csv"))); open("positions.md", "w").write("# Where each piece goes, 1920 x 1080\n\n`png/<piece>.png` is full weight, `png/<piece>_light.png` is light, `@2x` is double size for 4K.\nBox is the piece without its rims. Pieces on an edge run past the screen: let the screen cut them. Every PNG has a clear margin round it, so place it at png left and png top.\n\n|"+"|".join(R[0])+"|\n|"+"---|"*len(R[0])+"\n"+"\n".join("|"+"|".join(r)+"|" for r in R[1:])+"\n")
