# CRASH-1 v02 sheets: labels the Blender renders of tools/blender/make_ld_crashsite_v02.py (run that first, mode all).
# Out: ArtSource/Levels/CrashSite/v02/CrashSite_v02_plan.png, CrashSite_v02_night_A.png, CrashSite_v02_night_trail.png
import json, math, os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "ArtSource", "Levels", "CrashSite", "v02")
D = json.load(open(os.path.join(OD, "points.json")))
V = json.load(open(os.path.join(OD, "_raw_plan.json")))
P = {p["name"]: p for p in D["points"]}
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/%s.ttf" % ("arialbd" if b else "arial"), s)
SNOW, INK, GREY, FIRE, MUTE = (233, 235, 236), (28, 30, 33), (95, 98, 102), (235, 110, 20), (120, 124, 130)
KIND_COL = {"fire": FIRE, "crew": (60, 64, 72), "axe": (150, 40, 30), "spawn": (20, 20, 20), "bench": (90, 80, 60), "loot": (40, 90, 120), "log": (120, 100, 70)}


def code(p):
    n = p["name"]
    if n.startswith("PT_Fire_"): return "F%d" % int(n[-2:])
    if n.startswith("PT_Crew_"): return "C%d" % int(n[-2:])
    if n.startswith("PT_Log_"): return "W%d" % int(n[-2:])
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
Wc, Hc = 1720, 1800
S = Image.new("RGBA", (Wc, Hc), (246, 246, 244, 255)); dr = ImageDraw.Draw(S)
dr.text((20, 14), "CRASH-1  crash site grey-box v02  -  night start, fires as stepping stones", font=F(26, True), fill=INK)
dr.text((20, 48), "Real metres. Origin = spawn S. North up (Blender +Y = Unity +Z). Trail %.0f m. Plan cut at 2.3 m so the insides show. Dashed = fire-to-fire hops." % D["trail_len"], font=F(17), fill=GREY)

# --- full plan, left
vf = V["full"]; ox, oy = 20, 84
S.alpha_composite(layer("full"), (ox, oy)); dr.rectangle((ox, oy, ox + vf["W"], oy + vf["H"]), outline=GREY)
LF = Labels((ox + 4, oy + 4, ox + vf["W"] - 4, oy + vf["H"] - 4))
# legend
lx, ly = ox + 18, oy + 130
dr.rectangle((lx - 8, ly - 8, lx + 250, ly + 258), fill=(250, 250, 250, 235), outline=GREY)
for i, (k, t) in enumerate((("spawn", "S  spawn (wake)"), ("axe", "A  axe"), ("fire", "F1-F8  fires (8)"), ("crew", "C1-C7  crew bodies (7)"),
                            ("bench", "B  bench: first weapon made"), ("loot", "L1-L3  far-end finds"), ("log", "W1-W6  fallen logs"))):
    dot(dr, lx + 8, ly + 10 + i * 32, dict(kind=k), 7); dr.text((lx + 24, ly + i * 32), t, font=F(17), fill=INK)
dr.text((lx - 2, ly + 226), "trees = stand-ins, not exported", font=F(15), fill=MUTE)
LF.rects.append((lx - 8, ly - 8, lx + 250, ly + 258))

HC = (200, 95, 20)
for h in D["hops"]:
    a, b = P[h["a"]], P[h["b"]]
    x0, y0 = w2p(vf, a["x"], a["y"]); x1, y1 = w2p(vf, b["x"], b["y"]); x0 += ox; x1 += ox; y0 += oy; y1 += oy
    n_ = int(math.hypot(x1 - x0, y1 - y0) / 8)
    for i in range(0, n_, 2):
        dr.line((x0 + (x1 - x0) * i / n_, y0 + (y1 - y0) * i / n_, x0 + (x1 - x0) * (i + 1) / n_, y0 + (y1 - y0) * (i + 1) / n_),
                fill=HC if h["visible"] else (200, 0, 0), width=3)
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
EYE = [("1", P["PT_Fire_01"], "1st  F1 at the hold's mouth, 8 m: the only light"),
       ("2", P["PT_Axe"], "2nd  the axe in F1's light, 4 m, body C1 beside it"),
       ("3", P["PT_Fire_02"], "3rd  the next fires: F2 10 m past F1, F3 18 m south"),
       ("4", P["PT_Log_01"], "4th  log W1, 9 m from F1: the first drag")]
for n_, p, t in EYE:
    x, y = w2p(vs, p["x"], p["y"]); x += ox2; y += oy2
    ang = math.atan2(y - syp, x - sxp); L = math.hypot(x - sxp, y - syp) - 22
    while not (ox2 + 30 < sxp + L * math.cos(ang) < ox2 + vs["W"] - 30 and oy2 + 40 < syp + L * math.sin(ang) < oy2 + vs["H"] - 30): L -= 5
    ex, ey = sxp + L * math.cos(ang), syp + L * math.sin(ang)
    dr.line((sxp + 18 * math.cos(ang), syp + 18 * math.sin(ang), ex, ey), fill=(40, 40, 40), width=3)
    dr.polygon([(ex + 12 * math.cos(ang), ey + 12 * math.sin(ang)), (ex + 10 * math.cos(ang + 2.4), ey + 10 * math.sin(ang + 2.4)),
                (ex + 10 * math.cos(ang - 2.4), ey + 10 * math.sin(ang - 2.4))], fill=(40, 40, 40))
    fr = {"1": 0.72, "2": 0.42, "3": 0.9, "4": 0.5}[n_]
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
for t, (lx, ly) in (("hold (walk in)", (16.5, 8.0)), ("wing stub above", (13.5, -6.0))):
    x, y = w2p(vs, lx, ly); LS.put(dr, ox2 + x, oy2 + y, t, F(16, True), INK, [(0, 0), (20, 20), (-20, -20)])
x, y = w2p(vs, 20.5, 9.0); LS.put(dr, ox2 + x, oy2 + y, "way out 1.6 m", F(16), INK, [(14, -14), (14, 14), (-14, -14)])
ty = oy2 + vs["H"] - 4 - 4 * 26
dr.rectangle((ox2 + 8, ty - 6, ox2 + 500, oy2 + vs["H"] - 6), fill=(250, 250, 250, 235), outline=GREY)
for i, (n_, p, t) in enumerate(EYE): dr.text((ox2 + 16, ty + i * 26), t, font=F(17), fill=INK)

# --- tail + nose interiors, right bottom
for k, (nm, title, notes) in enumerate((
        ("tail", "TAIL  inside (walk in from the torn end, north)",
         ["4.0 m wide at the mouth, narrows to 1.8 m", "crate across halfway, 1.5 m gap", "dark far end: L1 ammo + one weapon part"]),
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
# --- hop table (left, under the full plan) + log table (right, under the interiors)
NM = lambda n: "spawn" if n == "PT_Spawn" else code(P[n])
tx, ty = 20, 84 + 1400 + 18
dr.text((tx, ty), "Fire stepping stones (line of sight checked, standing 1.5 m from the fire, eye 1.7 m)", font=F(17, True), fill=INK)
for i, h in enumerate(D["hops"]):
    flag = "" if h["dist"] <= 30 else "   OVER 30 m"
    vis = "seen" if h["visible"] else "BLOCKED by " + ", ".join(h["blocked_by"])
    dr.text((tx, ty + 28 + i * 24), "%s -> %s" % (NM(h["a"]), NM(h["b"])), font=F(17), fill=INK)
    dr.text((tx + 150, ty + 28 + i * 24), "%5.1f m" % h["dist"], font=F(17, True), fill=INK)
    dr.text((tx + 240, ty + 28 + i * 24), vis + flag, font=F(17), fill=INK if h["visible"] else (200, 0, 0))
dr.text((tx, ty + 28 + 8 * 24 + 4), "North: S-F1-F2-F6-F7 (nose).  South: F1-F3-F4 / F3-F5-F8 (tail, impact). No hop over 30 m.", font=F(16), fill=GREY)
lx2, ly2 = 760, 84 + 900 + 16 + 450 + 92
dr.text((lx2, ly2), "Fallen dead logs to drag to a fire (MRK_Log_ stand-ins)", font=F(17, True), fill=INK)
for i, p in enumerate([q for q in D["points"] if q["kind"] == "log"]):
    dr.text((lx2, ly2 + 26 + i * 23), "%s  %s" % (code(p), p["label"]), font=F(16), fill=INK)
S.convert("RGB").save(os.path.join(OD, "CrashSite_v02_plan.png"))

# ============================================================== stills: number the eye order on the picture
LENS = 22.0


def proj(EYEP, look, W, H, q):
    sub = lambda a, b: [a[i] - b[i] for i in range(3)]
    dot3 = lambda a, b: sum(a[i] * b[i] for i in range(3))
    cr = lambda a, b: [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]]
    nrm = lambda a: [c / math.sqrt(dot3(a, a)) for c in a]
    f = nrm(sub(look, EYEP)); r = nrm(cr(f, [0, 0, 1])); u = cr(r, f); d = sub(q, EYEP)
    zc = dot3(d, f)
    return W / 2 + dot3(d, r) / zc * (LENS / 36) * W, H / 2 - dot3(d, u) / zc * (LENS / 36) * W


Q = lambda n, z: (P[n]["x"], P[n]["y"], z)
STILLS = [("A", "night_A", (0.0, 0.0, 1.7), (10.0, -1.6, 1.0),
           "Night A  20:00, from the spawn, eye 1.7 m, looking east: what he sees when he wakes",
           [("1", Q("PT_Fire_01", 2.4), "F1, the only light"), ("2", Q("PT_Axe", 0.1), "the axe"),
            ("C1", Q("PT_Crew_01", 0.3), "body C1"), ("3", Q("PT_Fire_02", 1.9), "F2, next fire"),
            ("F4", Q("PT_Fire_04", 2.0), "F4, 30 m")]),
          ("C", "night_trail", (17.0, -7.0, 1.7), (17.5, -40.0, 1.2),
           "Night trail  standing in the trail 7 m south of the hold, looking south down it",
           [("F3", Q("PT_Fire_03", 1.9), "torn engine, 14 m"), ("F5", Q("PT_Fire_05", 1.7), "tail break, 25 m"),
            ("F4", Q("PT_Fire_04", 2.0), "wing fuel, 12 m"), ("T", (16.0, -38.0, 4.5), "tail silhouette")])]
for tag, outname, EYEP, look, title, marks in STILLS:
    im = Image.open(os.path.join(OD, "_raw_still_%s.png" % tag)).convert("RGBA"); W, H = im.size
    out = Image.new("RGBA", (W, H + 64), (246, 246, 244, 255)); out.alpha_composite(im, (0, 0)); d2 = ImageDraw.Draw(out)
    d2.text((16, H + 8), title, font=F(22, True), fill=INK)
    d2.text((16, H + 36), "Grey-box, night, no moon: the fires are the only light (fog about 38 m). Orange cones = fire stand-ins, not exported.",
            font=F(16), fill=GREY)
    for n_, q, t in marks:
        x, y = proj(EYEP, look, W, H, q)
        if not (0 < x < W and 0 < y < H): continue
        y -= 34; x = max(x, 24)
        d2.ellipse((x - 17, y - 17, x + 17, y + 17), fill=(255, 255, 255, 235), outline=INK, width=2)
        fnt = F(18, True); tw = d2.textbbox((0, 0), n_, font=fnt)[2]
        d2.text((x - tw / 2, y - 11), n_, font=fnt, fill=INK)
        if t:
            tw2 = d2.textbbox((0, 0), t, font=F(17))[2]
            d2.rectangle((x + 22, y - 12, x + 30 + tw2, y + 12), fill=(250, 250, 250, 220)); d2.text((x + 26, y - 10), t, font=F(17), fill=INK)
    out.convert("RGB").save(os.path.join(OD, "CrashSite_v02_%s.png" % outname))
print("sheets written")
