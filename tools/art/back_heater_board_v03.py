# BACK-3 board: (1) director's heater = rotor behind a grille + ring of 12 coil segments that FADE one at a time,
# 22 vs 28 cm, full / 45 / 5 / 0 %, fade stages, 1:1; (2) first phase with no machine: a dull RED life bar where white ICE
# creeps in (cold) before it hurts; 3 ice treatments as true-size 1080p strips of states; wound vs cold; food refill.
# Run (repo root): python -I -X utf8 tools/art/back_heater_board_v03.py
import random, math
from PIL import Image, ImageDraw, ImageFilter, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); glow, blizzard = g["glow"], g["blizzard"]; random.seed(7)
D = "ArtSource/Board/Cold/back_heater_v03"; R = D + "/renders"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
PAD, GP = 30, 14; W = 2336
sheet = Image.new("RGB", (W, 9000), (24, 26, 30)); d = ImageDraw.Draw(sheet)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
def txt(x, y, t, c=(222, 224, 228), f=fS): d.text((x, y), t, fill=c, font=f)
ld = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def save(im, nm): im.save(f"{D}/{nm}", quality=88); return nm
P1, P2 = [], []
txt(PAD, 24, "BACK-3 v01: rotor + fading coil ring on the back, and the red life bar with creeping ice", (240, 240, 240), fT)
txt(PAD, 82, "Part 1 = the heater (the director's pick: 2's rotor look + 1's coil ring).  Part 2 = the first phase, no machine: cold is told by ice creeping over the red life bar.", (170, 176, 186))
txt(PAD, 116, "Game follow camera (boom 1.85 m, pivot 1.8 m up + 0.4 m right, FOV 70, pitch 12).  Night: only the device's own light + a faint moon; blizzard painted on.  Grey Body A in Blender Eevee, not Unity; not in motion.", (130, 136, 146), fK)
y = 170
# ---------------- PART 1 ----------------
txt(PAD, y, "PART 1  Heater: rotor behind the grille (working) + 12 coil segments round it; the burning segment fades smoothly before the next starts", (236, 150, 44), fH); y += 48
GW, GH = 560, 315
for k, (st, lb) in enumerate([("full", "full"), ("45", "45 %"), ("5", "5 %: ALARM"), ("0", "empty")]):
    im = blizzard(ld(f"22_{st}_game_night").resize((GW, GH), Image.LANCZOS)); x = PAD + k * (GW + GP); sheet.paste(im, (x, y)); lab(x, y, f"22 cm, {lb}, night, blizzard"); P1.append(save(im, f"g22_{st}.jpg"))
y += GH + 10
CW2, CH2 = 270, 315; x = PAD
for st, lb in [("full", "full"), ("45", "45 %"), ("5", "5 % alarm"), ("0", "empty")]:
    im = glow(ld(f"22_{st}_close_night"), 1.0, 6).resize((CW2, CH2)); sheet.paste(im, (x, y)); lab(x, y, f"close, {lb}"); P1.append(save(im, f"c22_{st}.jpg")); x += CW2 + GP
im = glow(ld("22_45_game_day").resize((GW, GH), Image.LANCZOS), 0.6, 4); sheet.paste(im, (x, y)); lab(x, y, "day, 45 %"); P1.append(save(im, "g22_45_day.jpg")); x += GW + GP
txt(x, y, "Amount: count the full segments, then read how far", (222, 224, 228)); txt(x, y + 30, "the burning one has faded (finer than 1/12).", (222, 224, 228))
txt(x, y + 66, "Rotor: amber glow + blurred blades = working;", (222, 224, 228)); txt(x, y + 96, "dark and still = empty.", (222, 224, 228))
txt(x, y + 132, "Alarm (last segment): segment + rotor turn dull red,", (236, 150, 44)); txt(x, y + 162, "rotor stops; in game both pulse slowly (about 1 Hz).", (236, 150, 44))
txt(x, y + 198, "Charging at a fire: segments fill back clockwise,", (236, 190, 120)); txt(x, y + 228, "each fading UP from dark to amber; rotor spins up.", (236, 190, 120))
txt(x, y + 264, "Con: the bright rotor competes with the ring for the eye.", (150, 156, 166))
y += CH2 + 24
txt(PAD, y, "The fine read: segment 6 at three fade stages (5.9, 5.5, 5.15 of 12 segments), close-up", (240, 240, 240), fH); y += 44
MW = 360; x = PAD
for k, lb in [("fadeA", "just started fading (49 %)"), ("fadeB", "half faded (46 %)"), ("fadeC", "nearly dark (43 %)")]:
    im = glow(ld(f"{k}_macro_night"), 0.9, 5).resize((MW, MW), Image.LANCZOS); sheet.paste(im, (x, y)); lab(x, y, lb); P1.append(save(im, f"m_{k}.jpg")); x += MW + GP
txt(x + 10, y + 20, "A segment dims and reddens like a cooling coil,"); txt(x + 10, y + 50, "amber -> ember red -> dark, before the next one starts.")
txt(x + 10, y + 90, "At 1:1 the three middle stages read as 'bright / dull / almost gone';", (150, 156, 166)); txt(x + 10, y + 120, "a finer split than that needs the close camera.", (150, 156, 166))
y += MW + 24
txt(PAD, y, "1:1 pixels of a 1080p screen, night, blizzard: 22 cm vs 28 cm, at 45 % and at 5 % (alarm)", (236, 150, 44), fH); y += 46; x = PAD; strips = []
for sz in ("22", "28"):
    for st in ("45", "5"):
        im = blizzard(ld(f"{sz}_{st}_game_night").resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020))); sheet.paste(im, (x, y)); lab(x, y, f"{sz} cm, {st} %"); P1.append(save(im, f"s{sz}_{st}_1to1.jpg")); x += 400 + GP
txt(x + 10, y + 20, "28 cm: segments about 1.3x larger, easier to count;"); txt(x + 10, y + 50, "it overhangs the pack's centre panel slightly")
txt(x + 10, y + 80, "(the panel is about 26 cm wide)."); txt(x + 10, y + 120, "My lean: 28 cm, with the panel widened to match.", (236, 150, 44))
y += 520
# ---------------- PART 2 ----------------
txt(PAD, y, "PART 2  First phase: just the body, no machine on the pack. Cold = white ice creeping over a dull red life bar", (236, 150, 44), fH); y += 44
txt(PAD, y, "Rule: while the ice is creeping you are not hurt.  When it has swallowed the whole bar, cold starts to hurt and the iced bar shrinks.  With the heater, its charge is spent first, then the ice creeps.", (222, 224, 228)); y += 40
base = blizzard(ld("bare_game_night")).resize((1920, 1080), Image.LANCZOS)
RED = (138, 40, 34); ICE = (222, 232, 242)
X0, YC, L, T, S = 48, 1024, 340, 8, 4
def bar(im, life, ice, var, food=0.0, melt=False, alpha=1.0):
    """life 0..1 (length), ice 0..1 (how far the ice has crept; 1 = whole bar), var A/B/C."""
    if alpha <= 0: return im.copy()
    rnd = random.Random(int(life * 1000) + int(ice * 777) + ord(var) + (5 if melt else 0))
    cw, ch = 480, 110; oy = YC - ch // 2
    ov = Image.new("RGBA", (cw * S, ch * S), (0, 0, 0, 0)); dd = ImageDraw.Draw(ov)
    sx = lambda v: int(v * S); x0, yc = X0, ch // 2; t2 = T / 2
    xe = x0 + L * life
    dd.rectangle([sx(x0), sx(yc - t2), sx(x0 + L), sx(yc + t2)], fill=(255, 255, 255, 34))          # empty track
    if food > 0: dd.rectangle([sx(xe), sx(yc - t2), sx(x0 + L * min(1, life + food)), sx(yc + t2)], fill=(205, 150, 140, 120))
    dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*RED, 235))                    # life (dull red)
    for q in (0.25, 0.5, 0.75): dd.line([sx(x0 + L * q), sx(yc - t2 - 3), sx(x0 + L * q), sx(yc - t2 - 1)], fill=(255, 255, 255, 60), width=S)
    if ice > 0:
        if var == "A":     # frost creeps in from the full end (right) towards the left; crystal edge
            xl = xe - (xe - x0) * ice
            dd.rectangle([sx(xl), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*ICE, 225))
            for _ in range(int(40 * (xe - xl) / L) + 6):   # crystals poking out of the iced part
                cx = rnd.uniform(xl, xe); cy = yc + rnd.choice((-1, 1)) * t2; h = rnd.uniform(1.5, 4.5); w = rnd.uniform(0.8, 2)
                dd.polygon([(sx(cx - w), sx(cy)), (sx(cx + w), sx(cy)), (sx(cx + rnd.uniform(-1, 1)), sx(cy + (h if cy > yc else -h)))], fill=(*ICE, 200))
            for _ in range(7):   # leading edge needles pointing into the red
                cy = rnd.uniform(yc - t2, yc + t2); ln = rnd.uniform(3, 9)
                dd.polygon([(sx(xl), sx(cy - 1.2)), (sx(xl), sx(cy + 1.2)), (sx(xl - ln), sx(cy + rnd.uniform(-1.5, 1.5)))], fill=(*ICE, 215))
            if life < 1 and ice >= 1:   # frost dust left on the empty track where the bar has shrunk
                for _ in range(26):
                    cx = rnd.uniform(xe, x0 + L); cy = rnd.uniform(yc - t2, yc + t2); r = rnd.uniform(0.4, 1.1)
                    dd.ellipse([sx(cx - r), sx(cy - r), sx(cx + r), sx(cy + r)], fill=(*ICE, 110))
        if var == "B":     # rime grows from the bar's top and bottom edges inward along the whole length
            th = t2 * ice
            for edge, sgn in ((yc - t2, 1), (yc + t2, -1)):
                dd.rectangle([sx(x0), sx(min(edge, edge + sgn * th)), sx(xe), sx(max(edge, edge + sgn * th))], fill=(*ICE, 230))
                for _ in range(int(60 * life) + 4):
                    cx = rnd.uniform(x0, xe); h = rnd.uniform(1, 2 + 4 * ice); w = rnd.uniform(0.6, 1.6)
                    dd.polygon([(sx(cx - w), sx(edge)), (sx(cx + w), sx(edge)), (sx(cx), sx(edge - sgn * h))], fill=(*ICE, 190))
            if ice >= 1: dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*ICE, 235))
        if var == "C":     # a fat ice sheath grows from the left anchor over the bar; needles on its leading edge
            xr = x0 + (xe - x0) * ice; sh = t2 + 3.5
            dd.rounded_rectangle([sx(x0 - 3), sx(yc - sh), sx(xr), sx(yc + sh)], radius=sx(3), fill=(200, 218, 236, 110), outline=(*ICE, 230), width=S)
            for _ in range(9):
                cy = rnd.uniform(yc - sh, yc + sh); ln = rnd.uniform(3, 10)
                dd.polygon([(sx(xr), sx(cy - 1.4)), (sx(xr), sx(cy + 1.4)), (sx(xr + ln), sx(cy + rnd.uniform(-2, 2)))], fill=(*ICE, 220))
    if melt:   # warming: ice pulls back, wet dark patches + drips where it left
        for _ in range(10):
            cx = rnd.uniform(x0, xe - (xe - x0) * ice if var == "A" else xe); r = rnd.uniform(1.5, 4)
            dd.ellipse([sx(cx - r), sx(yc - 1.5), sx(cx + r), sx(yc + 1.5)], fill=(70, 18, 16, 200))
        for _ in range(4):
            cx = rnd.uniform(x0, xe); dd.line([sx(cx), sx(yc + t2), sx(cx), sx(yc + t2 + rnd.uniform(3, 7))], fill=(*ICE, 160), width=S)
    ov = ov.resize((cw, ch), Image.LANCZOS)
    if alpha < 1: ov.putalpha(ov.getchannel("A").point(lambda v: int(v * alpha)))
    out = im.convert("RGBA"); out.alpha_composite(ov, (0, oy)); return out.convert("RGB")
STATES = [("full, warm: faded out", 1.0, 0, 0, False, 0.0), ("full, warm: plain", 1.0, 0, 0, False, 1.0), ("ice 30 % in: not hurt", 1.0, 0.3, 0, False, 1.0),
          ("ice 70 % in: not hurt", 1.0, 0.7, 0, False, 1.0), ("fully iced, still full", 1.0, 1.0, 0, False, 1.0), ("iced + shrinking (70 %)", 0.7, 1.0, 0, False, 1.0),
          ("iced + shrinking (40 %)", 0.4, 1.0, 0, False, 1.0), ("warming: ice melts back", 0.4, 0.45, 0, True, 1.0), ("warm, eating: food refill", 0.4, 0, 0.25, False, 1.0),
          ("WOUND: plain red shrinks", 0.55, 0, 0, False, 1.0)]
VARS = [("A", "A. Frost creeps in from the full end (right) towards the left, crystal edge (my pick)",
         "Reads as a fuse burning towards the start; the iced bar is white, so cold and wound never look alike; frost dust stays where it shrank.",
         "Con: ice and shrink both run right-to-left, so 'still creeping' vs 'hurting' is told by whether any red is left, not by direction."),
        ("B", "B. Rime grows from the bar's top and bottom edges inwards, along the whole length",
         "Reads as the whole bar freezing over; the red narrows to a thread, then vanishes.",
         "Con: at 1:1 the 30 % and 70 % states differ by a pixel or two of thickness; the weakest amount read."),
        ("C", "C. A fat ice sheath grows over the bar from the left, needles on its front",
         "The iced bar is visibly thicker than a red wound bar, so the tell is shape as well as colour; red still glows through the ice.",
         "Con: the sheath is a second, bigger shape in the HUD corner; busiest of the three.")]
TW, TH = 440, 100; crop = (10, 974, 450, 1074)
for v, title, how, con in VARS:
    txt(PAD, y, title, (236, 150, 44) if v == "A" else (240, 240, 240), fH); y += 40
    for r in range(2):
        for c in range(5):
            i = r * 5 + c; lb, lf, ic, fd, ml, al = STATES[i]
            im = bar(base, lf, ic, v, fd, ml, al).crop(crop); x = PAD + c * (TW + GP)
            sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK); P2.append((v, save(im, f"bar{v}_{i}.jpg"), lb))
        y += TH + 34
    txt(PAD, y, how); txt(PAD, y + 30, con, (150, 156, 166)); y += 76
txt(PAD, y, "All tiles: 1:1 pixels of a 1080p screen, bottom-left corner, over the bare pack in a night blizzard.  Red kept dull (138, 40, 34), the one HUD colour.", (130, 136, 146), fK); y += 40
txt(PAD, y, "In the game frame (variant A, 1080p scaled down): ice 70 % in, fully iced, iced and shrinking", (240, 240, 240), fH); y += 44
FW, FH = 740, 416; x = PAD
for lb, lf, ic in [("ice 70 % in", 1.0, 0.7), ("fully iced", 1.0, 1.0), ("iced, shrinking", 0.5, 1.0)]:
    im = bar(base, lf, ic, "A").resize((FW, FH), Image.LANCZOS); sheet.paste(im, (x, y)); lab(x, y, lb); P2.append(("F", save(im, f"frame_{lf}_{ic}.jpg"), lb)); x += FW + GP
y += FH + 20
txt(PAD, y, "Bare pack: the body still shows breath and (later) shake/frost, but the bar is the one clear tell.  With the heater (part 1), its ring empties first; only then does the ice start to creep.", (222, 224, 228)); y += 50
sheet = sheet.crop((0, 0, W, y)); sheet.save(f"{D}/back_heater_v03.png"); sheet.save(f"{D}/back_heater_v03.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-3</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{max-height:240px;max-width:100%}.c{color:#9aa0aa}.g{color:#ecbe78}.t{display:inline-block;margin:0 6px 10px 0;font-size:13px;color:#bbb}.t img{display:block;width:440px;max-width:100%}</style>",
     "<h1>BACK-3: rotor + fading coil ring, and the red life bar with creeping ice</h1>",
     "<p class=c>Game follow camera; night lit only by the device; blizzard painted on; grey Body A in Blender Eevee; not in motion. The life bar is a 2D paint mock-up at true 1080p size.</p>",
     "<h2>Part 1: the heater</h2><p>Rotor behind the grille = working (glow + spin). 12 coil segments round it; the burning one fades smoothly amber to dark before the next starts. Alarm at the last segment: segment + rotor dull red, rotor stops, both pulse slowly in game.</p><p class=g>Charging at a fire: segments fill back clockwise, each fading up from dark; rotor spins up.</p>",
     "<div class=r>" + "".join(f"<img src='back_heater_v03/{n}'>" for n in P1[:9]) + "</div>",
     "<h2>The fine read: one segment at three fade stages</h2><div class=r>" + "".join(f"<img src='back_heater_v03/{n}'>" for n in P1[9:13]) + "</div>",
     "<h2>1:1, night, blizzard: 22 cm (45 %, 5 %) then 28 cm (45 %, 5 %)</h2><p>My lean: 28 cm with the pack panel widened to match.</p><div class=r>" + "".join(f"<img src='back_heater_v03/{n}'>" for n in P1[13:]) + "</div>",
     "<h2>Part 2: first phase, no machine. Ice creeps over the red life bar</h2><p>While the ice creeps you are not hurt. When it has swallowed the bar, cold hurts and the iced bar shrinks. A wound is a plain red bar shrinking, no ice.</p>"]
for v, title, how, con in VARS:
    h.append(f"<h3>{title}</h3><p>{how}</p><p class=c>{con}</p><div>" + "".join(f"<span class=t><img src='back_heater_v03/{n}'>{lb}</span>" for vv, n, lb in P2 if vv == v) + "</div>")
h.append("<h3>In the game frame (variant A)</h3><div class=r>" + "".join(f"<img src='back_heater_v03/{n}'>" for vv, n, lb in P2 if vv == "F") + "</div>")
open("ArtSource/Board/Cold/back_heater_v03.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
