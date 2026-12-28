# CRASH-1 sheets: labels the Blender renders of tools/blender/make_ld_crashsite_v01.py (run that first, mode all).
# Out: ArtSource/Levels/CrashSite/v01/CrashSite_v01_plan.png, CrashSite_v01_still_A.png, CrashSite_v01_still_B.png
import json, math, os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "ArtSource", "Levels", "CrashSite", "v01")
D = json.load(open(os.path.join(OD, "points.json")))
V = json.load(open(os.path.join(OD, "_raw_plan.json")))
P = {p["name"]: p for p in D["points"]}
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/%s.ttf" % ("arialbd" if b else "arial"), s)
SNOW, INK, GREY, FIRE, MUTE = (233, 235, 236), (28, 30, 33), (95, 98, 102), (235, 110, 20), (120, 124, 130)
KIND_COL = {"fire": FIRE, "crew": (60, 64, 72), "axe": (150, 40, 30), "spawn": (20, 20, 20), "bench": (90, 80, 60), "loot": (40, 90, 120)}


def code(p):
    n = p["name"]
    if n.startswith("PT_Fire_"): return "F%d" % int(n[-2:])
    if n.startswith("PT_Crew_"): return "C%d" % int(n[-2:])
    return {"PT_Spawn": "S", "PT_Axe": "A", "PT_Bench": "B", "PT_Loot_Tail": "L1", "PT_Loot_Mid": "L2", "PT_Loot_Nose": "L3"}[n]


def w2p(v, x, y):
    s = v["ortho"] / max(v["W"], v["H"])
    return v["W"] / 2 + (x - v["cx"]) / s, v["H"] / 2 - (y - v["cy"]) / s


def layer(name):
    im = Image.open(os.path.join(OD, "_raw_plan_%s.png" % name)).convert("RGBA")
    bg = Image.new("RGBA", im.size, SNOW + (255,)); bg.alpha_composite(im); return bg


class Labels:
    def __init__(self, box): self.rects = []; self.box = box

    def free(self, r):
        x0, y0, x1, y1 = self.box
        if r[0] < x0 or r[1] < y0 or r[2] > x1 or r[3] > y1: return False
        return all(r[2] < q[0] or r[0] > q[2] or r[3] < q[1] or r[1] > q[3] for q in self.rects)

    def put(self, dr, x, y, text, font, col, cands):
        w, h = dr.textbbox((0, 0), text, font=font)[2:]
        for dx, dy in cands:
            r = (x + dx - (w if dx < 0 else 0) - 3, y + dy - h / 2 - 2, x + dx + (0 if dx < 0 else w) + 3, y + dy + h / 2 + 2)
            if self.free(r):
                self.rects.append(r); dr.rectangle(r, fill=(250, 250, 250, 225))
                dr.text((r[0] + 3, r[1] + 1), text, font=font, fill=col); return r
        return None

    def block(self, x, y, s): self.rects.append((x - s, y - s, x + s, y + s))


def dot(dr, x, y, p, r):
    c = KIND_COL[p["kind"]]
    if p["kind"] == "spawn":
        pts = [(x + r * 1.6 * math.cos(math.radians(90 + 72 * i)) * (1 if i % 1 == 0 else 1), y - r * 1.6 * math.sin(math.radians(90 + 72 * i))) for i in range(5)]
        star = []
        for i in range(10):
            rr = r * 1.7 if i % 2 == 0 else r * 0.7; a = math.radians(90 + 36 * i); star.append((x + rr * math.cos(a), y - rr * math.sin(a)))
        dr.polygon(star, fill=c, outline=(255, 255, 255))
    else:
        dr.ellipse((x - r, y - r, x + r, y + r), fill=c, outline=(255, 255, 255), width=2)


CANDS = [(14, 0), (-14, 0), (12, -18), (12, 18), (-12, -18), (-12, 18), (20, -32), (20, 32), (-20, -32), (-20, 32), (30, 0), (-30, 0)]

# ============================================================== plan sheet
Wc, Hc = 1720, 1600
S = Image.new("RGBA", (Wc, Hc), (246, 246, 244, 255)); dr = ImageDraw.Draw(S)
dr.text((20, 14), "CRASH-1  crash site grey-box v01  -  top-down plan (cut at 2.3 m so the insides show)", font=F(26, True), fill=INK)
dr.text((20, 48), "Real metres. Origin = spawn S. North up (Blender +Y = Unity +Z). Trail %.0f m, impact in the south, nose came to rest in the north." % D["trail_len"], font=F(17), fill=GREY)

# --- full plan, left
vf = V["full"]; ox, oy = 20, 84
S.alpha_composite(layer("full"), (ox, oy)); dr.rectangle((ox, oy, ox + vf["W"], oy + vf["H"]), outline=GREY)
LF = Labels((ox + 4, oy + 4, ox + vf["W"] - 4, oy + vf["H"] - 4))
# legend
lx, ly = ox + 18, oy + 130
dr.rectangle((lx - 8, ly - 8, lx + 236, ly + 226), fill=(250, 250, 250, 235), outline=GREY)
for i, (k, t) in enumerate((("spawn", "S  spawn (wake)"), ("axe", "A  axe"), ("fire", "F1-F8  fires (8)"), ("crew", "C1-C7  crew bodies (7)"),
                            ("bench", "B  bench / first craft"), ("loot", "L1-L3  far-end finds"))):
    dot(dr, lx + 8, ly + 10 + i * 32, dict(kind=k), 7); dr.text((lx + 24, ly + i * 32), t, font=F(17), fill=INK)
dr.text((lx - 2, ly + 194), "trees = stand-ins, not exported", font=F(15), fill=MUTE)
LF.rects.append((lx - 8, ly - 8, lx + 236, ly + 226))

for p in D["points"]:
    x, y = w2p(vf, p["x"], p["y"]); LF.block(ox + x, oy + y, 9)
for p in D["points"]:
    x, y = w2p(vf, p["x"], p["y"]); x += ox; y += oy
    dot(dr, x, y, p, 6 if p["kind"] != "spawn" else 7)
for p in D["points"]:
    if p["kind"] in ("crew",) and p["name"] in ("PT_Crew_02", "PT_Crew_03", "PT_Crew_06", "PT_Crew_07"): continue
    if p["kind"] == "loot": continue
    x, y = w2p(vf, p["x"], p["y"]); x += ox; y += oy
    LF.put(dr, x, y, code(p), F(17, True), KIND_COL[p["kind"]] if p["kind"] != "fire" else (190, 80, 10), CANDS)
# hull names + distances from the spawn
for name, (lx, ly) in (("TAIL", (16.5, -38.0)), ("HOLD (middle)", (15.0, 4.5)), ("NOSE", (24.0, 35.0)),
                       ("wing piece", (29.5, -5.0)), ("torn engine", (9.0, -22.0))):
    x, y = w2p(vf, lx, ly); LF.put(dr, ox + x, oy + y, name, F(17, True), INK, [(26, 0), (-26, 0), (24, -22), (-24, 22), (30, 20)])
x, y = w2p(vf, 17.0, -76.0); LF.put(dr, ox + x, oy + y, "impact (first touch)", F(16), GREY, [(30, 0), (-30, 0)])
x, y = w2p(vf, 22.5, 26.0); LF.put(dr, ox + x, oy + y, "berms of pushed snow", F(16), GREY, [(40, 0), (-40, 0), (40, -20)])
# scale bar + north
sx, sy = ox + 30, oy + vf["H"] - 40; s10 = 10 / (vf["ortho"] / max(vf["W"], vf["H"]))
dr.rectangle((sx, sy, sx + 2 * s10, sy + 6), fill=INK); dr.rectangle((sx + s10, sy, sx + 2 * s10, sy + 6), fill=(255, 255, 255), outline=INK)
dr.text((sx, sy + 10), "0     10     20 m", font=F(16), fill=INK)
nx, ny = ox + 50, oy + 70
dr.polygon([(nx, ny - 30), (nx - 11, ny), (nx + 11, ny)], fill=INK); dr.text((nx - 6, ny + 4), "N", font=F(18, True), fill=INK)
# --- spawn close-up, right top
vs = V["spawn"]; ox2, oy2 = 760, 84
S.alpha_composite(layer("spawn"), (ox2, oy2)); dr.rectangle((ox2, oy2, ox2 + vs["W"], oy2 + vs["H"]), outline=GREY)
dr.text((ox2 + 10, oy2 + 8), "SPAWN AREA  34 x 34 m", font=F(20, True), fill=INK)
LS = Labels((ox2 + 4, oy2 + 36, ox2 + vs["W"] - 4, oy2 + vs["H"] - 4))
sxp, syp = w2p(vs, 0, 0); sxp += ox2; syp += oy2
# eye order arrows from the spawn
EYE = [("1", P["PT_Fire_01"], "1st  the burning mouth of the hold (F1), 9 m"),
       ("2", P["PT_Axe"], "2nd  the axe on the snow, 4 m, body C1 beside it"),
       ("3", P["PT_Fire_04"], "3rd  far fire glows (F4 30 m south-east, F6 27 m north)"),
       ("4", P["PT_Bench"], "4th  the bench, seen when he walks to the hold, 12 m")]
for n_, p, t in EYE:
    x, y = w2p(vs, p["x"], p["y"]); x += ox2; y += oy2
    ang = math.atan2(y - syp, x - sxp); L = math.hypot(x - sxp, y - syp) - 22
    while not (ox2 + 30 < sxp + L * math.cos(ang) < ox2 + vs["W"] - 30 and oy2 + 40 < syp + L * math.sin(ang) < oy2 + vs["H"] - 30): L -= 5
    ex, ey = sxp + L * math.cos(ang), syp + L * math.sin(ang)
    dr.line((sxp + 18 * math.cos(ang), syp + 18 * math.sin(ang), ex, ey), fill=(40, 40, 40), width=3)
    dr.polygon([(ex + 12 * math.cos(ang), ey + 12 * math.sin(ang)), (ex + 10 * math.cos(ang + 2.4), ey + 10 * math.sin(ang + 2.4)),
                (ex + 10 * math.cos(ang - 2.4), ey + 10 * math.sin(ang - 2.4))], fill=(40, 40, 40))
    fr = {"1": 0.72, "2": 0.42, "3": 0.35, "4": 0.5}[n_]
    mx, my = sxp + fr * L * math.cos(ang) - 16 * math.sin(ang), syp + fr * L * math.sin(ang) + 16 * math.cos(ang)
    dr.ellipse((mx - 13, my - 13, mx + 13, my + 13), fill=(255, 255, 255), outline=(40, 40, 40), width=2)
    dr.text((mx - 5, my - 11), n_, font=F(18, True), fill=INK); LS.block(mx, my, 15)
for p in D["points"]:
    x, y = w2p(vs, p["x"], p["y"]); LS.block(ox2 + x, oy2 + y, 11)
for p in D["points"]:
    x, y = w2p(vs, p["x"], p["y"]); x += ox2; y += oy2
    if not (ox2 < x < ox2 + vs["W"] and oy2 < y < oy2 + vs["H"]): continue
    dot(dr, x, y, p, 9 if p["kind"] != "spawn" else 10)
    LS.put(dr, x, y, (p["label"] if p["label"].startswith(code(p) + " ") else "%s  %s" % (code(p), p["label"])), F(16, True) if p["kind"] in ("spawn", "axe") else F(16),
           KIND_COL[p["kind"]] if p["kind"] != "fire" else (190, 80, 10), CANDS + [(40, 30), (-40, -30), (40, -30), (-40, 30)])
for t, (lx, ly) in (("hold (walk in)", (16.5, 8.0)), ("wing stub, engine above", (15.5, -3.6))):
    x, y = w2p(vs, lx, ly); LS.put(dr, ox2 + x, oy2 + y, t, F(16, True), INK, [(0, 0), (20, 20), (-20, -20)])
x, y = w2p(vs, 20.5, 9.0); LS.put(dr, ox2 + x, oy2 + y, "way out 1.6 m", F(16), INK, [(14, -14), (14, 14), (-14, -14)])
ty = oy2 + vs["H"] - 4 - 4 * 26
dr.rectangle((ox2 + 8, ty - 6, ox2 + 520, oy2 + vs["H"] - 6), fill=(250, 250, 250, 235), outline=GREY)
for i, (n_, p, t) in enumerate(EYE): dr.text((ox2 + 16, ty + i * 26), t, font=F(17), fill=INK)

# --- tail + nose interiors, right bottom
for k, (nm, title, notes) in enumerate((
        ("tail", "TAIL  inside (walk in from the torn end, north)",
         ["4.0 m wide at the mouth, narrows to 1.8 m", "crate across halfway, 1.5 m gap", "dark far end: L1 arms locker (my pick)"]),
        ("nose", "NOSE  inside (walk in from the torn end, south)",
         ["door in the bulkhead 1.4 x 2.1 m", "corridor 1.4 m: bunk + radio rack, C7", "flight deck: 2 seats, C6, L3 (my pick)"]))):
    v = V[nm]; ox3, oy3 = 760 + k * 450, 84 + 900 + 16
    S.alpha_composite(layer(nm), (ox3, oy3)); dr.rectangle((ox3, oy3, ox3 + v["W"], oy3 + v["H"]), outline=GREY)
    LT = Labels((ox3 + 4, oy3 + 4, ox3 + v["W"] - 4, oy3 + v["H"] - 4))
    for p in D["points"]:
        x, y = w2p(v, p["x"], p["y"])
        if 0 < x < v["W"] and 0 < y < v["H"]: LT.block(ox3 + x, oy3 + y, 10)
    for p in D["points"]:
        x, y = w2p(v, p["x"], p["y"])
        if not (0 < x < v["W"] and 0 < y < v["H"]): continue
        x += ox3; y += oy3; dot(dr, x, y, p, 8)
        LT.put(dr, x, y, code(p), F(17, True), KIND_COL[p["kind"]] if p["kind"] != "fire" else (190, 80, 10), CANDS)
    by = oy3 + v["H"] + 6
    dr.text((ox3 + 4, by), title, font=F(16, True), fill=INK)
    for i, t in enumerate(notes): dr.text((ox3 + 4, by + 22 + i * 21), t, font=F(16), fill=GREY)
S.convert("RGB").save(os.path.join(OD, "CrashSite_v01_plan.png"))

# ============================================================== stills: number the eye order on the picture
EYEP, LENS = (0.0, 0.0, 1.7), 22.0


def proj(look, W, H, q):
    sub = lambda a, b: [a[i] - b[i] for i in range(3)]
    dot3 = lambda a, b: sum(a[i] * b[i] for i in range(3))
    cr = lambda a, b: [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]]
    nrm = lambda a: [c / math.sqrt(dot3(a, a)) for c in a]
    f = nrm(sub(look, EYEP)); r = nrm(cr(f, [0, 0, 1])); u = cr(r, f); d = sub(q, EYEP)
    zc = dot3(d, f)
    return W / 2 + dot3(d, r) / zc * (LENS / 36) * W, H / 2 - dot3(d, u) / zc * (LENS / 36) * W


STILLS = [("A", (10.0, -1.6, 1.0), "Still A  from the spawn, eye height 1.7 m, looking east: what he sees when he wakes",
           [("1", (7.2, -2.4, 2.2), "the burning mouth of the hold (F1)"), ("2", (3.6, -1.9, 0.1), "the axe"),
            ("C1", (5.6, -4.2, 0.3), "body C1"), ("3", (25.0, -16.5, 2.2), "far fire F4, 30 m: down the trail"),
            ("4", (10.6, 6.0, 1.0), "the bench (edge of view)")]),
          ("B", (12.0, -22.0, 1.2), "Still B  same spot, turned right (south-east): fire glows lead down the trail to the tail",
           [("F3", (10.8, -20.0, 1.8), "torn engine, 23 m"), ("F4", (25.0, -16.5, 1.9), "wing fuel, 30 m"),
            ("F1", (7.2, -2.4, 1.6), "")])]
for tag, look, title, marks in STILLS:
    im = Image.open(os.path.join(OD, "_raw_still_%s.png" % tag)).convert("RGBA"); W, H = im.size
    out = Image.new("RGBA", (W, H + 64), (246, 246, 244, 255)); out.alpha_composite(im, (0, 0)); d2 = ImageDraw.Draw(out)
    d2.text((16, H + 8), title, font=F(22, True), fill=INK)
    d2.text((16, H + 36), "Grey-box, overcast day, fog set to about 38 m. Orange cones = fire stand-ins (not exported). Inside the hulls the fog box glows; in game they are dark.",
            font=F(16), fill=GREY)
    for n_, q, t in marks:
        x, y = proj(look, W, H, q)
        if not (0 < x < W and 0 < y < H): continue
        y -= 34
        d2.ellipse((x - 17, y - 17, x + 17, y + 17), fill=(255, 255, 255, 235), outline=INK, width=2)
        fnt = F(18, True); tw = d2.textbbox((0, 0), n_, font=fnt)[2]
        d2.text((x - tw / 2, y - 11), n_, font=fnt, fill=INK)
        if t:
            tw2 = d2.textbbox((0, 0), t, font=F(17))[2]
            d2.rectangle((x + 22, y - 12, x + 30 + tw2, y + 12), fill=(250, 250, 250, 220)); d2.text((x + 26, y - 10), t, font=F(17), fill=INK)
    out.convert("RGB").save(os.path.join(OD, "CrashSite_v01_still_%s.png" % tag))
print("sheets written")
