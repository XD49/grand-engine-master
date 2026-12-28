# BACK-3 v02 board: heater approved (28 cm, panel widened, rotor dimmed) as one 1:1 pair; the director's life bar mix:
# A's frost look with the crystal edge, C's fat size, B's rime on the OUTSIDE edges, ice creeping in from the LEFT.
# Cold-hurt shrink: left anchor kept, bar shrinks from the right (opposite to the ice-in direction). 10 states at 1:1 + 3 frames.
# Run (repo root): python -I -X utf8 tools/art/back_heater_board_v04.py
import random
from PIL import Image, ImageDraw, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); glow, blizzard = g["glow"], g["blizzard"]; random.seed(7)
D = "ArtSource/Board/Cold/back_heater_v04"; R = D + "/renders"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
PAD, GP, W = 30, 14, 2336
sheet = Image.new("RGB", (W, 5000), (24, 26, 30)); d = ImageDraw.Draw(sheet)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
def txt(x, y, t, c=(222, 224, 228), f=fS): d.text((x, y), t, fill=c, font=f)
def save(im, nm): im.save(f"{D}/{nm}", quality=88); return nm
ld = lambda n: Image.open(n).convert("RGB")
txt(PAD, 24, "BACK-3 v02: heater approved (28 cm), and the director's mixed ice life bar", (240, 240, 240), fT)
txt(PAD, 82, "Game follow camera (boom 1.85 m, FOV 70, pitch 12); night lit only by the device; blizzard painted on.  Grey Body A in Blender Eevee.  The life bar is a 2D paint mock-up at true 1080p size.", (130, 136, 146), fK)
y = 130
txt(PAD, y, "Heater, 1:1 pixels of a 1080p screen, night, blizzard: 28 cm, pack panel widened, rotor glow dimmed so the ring carries the count", (236, 150, 44), fH); y += 46
x = PAD; P1 = []
for st in ("45", "5"):
    im = blizzard(ld(f"{R}/28_{st}_game_night.png").resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020))); sheet.paste(im, (x, y)); lab(x, y, f"28 cm, {st} %" + (" (alarm)" if st == "5" else "")); P1.append(save(im, f"s28_{st}_1to1.jpg")); x += 400 + GP
for st in ("45", "5"):
    im = glow(ld(f"{R}/28_{st}_close_night.png"), 1.0, 6).resize((400, 467)); sheet.paste(im, (x, y)); lab(x, y, f"close, {st} %"); P1.append(save(im, f"c28_{st}.jpg")); x += 400 + GP
txt(x + 10, y + 20, "Panel: a 32 x 31 cm steel plate"); txt(x + 10, y + 50, "behind the housing.")
txt(x + 10, y + 90, "Rotor glow about a third of v01:"); txt(x + 10, y + 120, "the ring is now the brightest part.")
txt(x + 10, y + 160, "Con: the rotor at 45 % now reads", (150, 156, 166)); txt(x + 10, y + 190, "as a dim brown disc, less 'alive'.", (150, 156, 166))
y += 520
# ---------------- life bar ----------------
txt(PAD, y, "Life bar: A's frost + crystal edge, C's fat size, B's rime on the outside edges, ice creeps in from the LEFT", (236, 150, 44), fH); y += 44
txt(PAD, y, "Rule: while the ice creeps you are not hurt.  Once it has swallowed the bar, cold hurts: the bar keeps its LEFT anchor and shrinks from the RIGHT, like any life bar.", (222, 224, 228)); y += 32
txt(PAD, y, "So ice-in (left to right) and cold damage (right to left) run opposite ways and cannot be confused; a wound is the same shrink with no ice.", (222, 224, 228)); y += 44
base = blizzard(ld(f"D:/Game Dev/Dopamine Factory/ArtSource/Board/Cold/back_heater_v03/renders/bare_game_night.png")).resize((1920, 1080), Image.LANCZOS)
RED = (138, 40, 34); ICE = (222, 232, 242)
X0, YC, L, T, S = 48, 1024, 340, 14, 4      # fat bar: 14 px tall at 1080p (v01 was 8)
def bar(im, life, ice, food=0.0, melt=False, alpha=1.0):
    if alpha <= 0: return im.copy()
    rnd = random.Random(int(life * 1000) + int(ice * 777) + (5 if melt else 0))
    cw, ch = 480, 110; oy = YC - ch // 2
    ov = Image.new("RGBA", (cw * S, ch * S), (0, 0, 0, 0)); dd = ImageDraw.Draw(ov)
    sx = lambda v: int(round(v * S)); x0, yc = X0, ch // 2; t2 = T / 2; xe = x0 + L * life
    dd.rectangle([sx(x0), sx(yc - t2), sx(x0 + L), sx(yc + t2)], fill=(255, 255, 255, 30))                       # empty track
    if food > 0: dd.rectangle([sx(xe), sx(yc - t2), sx(x0 + L * min(1, life + food)), sx(yc + t2)], fill=(205, 150, 140, 115))
    dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*RED, 235))
    for q in (0.25, 0.5, 0.75): dd.line([sx(x0 + L * q), sx(yc - t2 - 4), sx(x0 + L * q), sx(yc - t2 - 2)], fill=(255, 255, 255, 60), width=S)
    if ice > 0:
        xr = x0 + (xe - x0) * ice                                   # ice front, creeping in from the left
        dd.rectangle([sx(x0), sx(yc - t2), sx(xr), sx(yc + t2)], fill=(*ICE, 228))
        for _ in range(int(160 * (xr - x0) / L) + 4):              # faint crystal grain inside the ice
            cx = rnd.uniform(x0, xr); cy = rnd.uniform(yc - t2, yc + t2); ln = rnd.uniform(1.5, 4)
            dd.line([sx(cx), sx(cy), sx(cx + ln), sx(cy + rnd.uniform(-1.5, 1.5))], fill=(180, 196, 214, 150), width=S // 2)
        for edge, sg in ((yc - t2, -1), (yc + t2, 1)):            # B's rime growing OUTWARD from both long edges
            for _ in range(int(55 * (xr - x0) / L) + 3):
                cx = rnd.uniform(x0, xr); h = rnd.uniform(1.5, 5); w = rnd.uniform(0.6, 1.8)
                dd.polygon([(sx(cx - w), sx(edge)), (sx(cx + w), sx(edge)), (sx(cx + rnd.uniform(-1.2, 1.2)), sx(edge + sg * h))], fill=(*ICE, 205))
        if xr < xe - 0.5:                                           # A's crystal edge: needles pointing into the red
            for _ in range(9):
                cy = rnd.uniform(yc - t2, yc + t2); ln = rnd.uniform(3, 11)
                dd.polygon([(sx(xr), sx(cy - 1.4)), (sx(xr), sx(cy + 1.4)), (sx(xr + ln), sx(cy + rnd.uniform(-2, 2)))], fill=(*ICE, 220))
        if ice >= 1 and life < 1:                                   # frost dust left on the track where the bar shrank
            for _ in range(34):
                cx = rnd.uniform(xe, x0 + L); cy = rnd.uniform(yc - t2, yc + t2); r = rnd.uniform(0.4, 1.2)
                dd.ellipse([sx(cx - r), sx(cy - r), sx(cx + r), sx(cy + r)], fill=(*ICE, 100))
    if melt:                                                        # warming: the ice pulls back to the left; wet dark spots + drips where it left
        xr = x0 + (xe - x0) * ice
        for _ in range(9):
            cx = rnd.uniform(xr + 2, xe - 2); r = rnd.uniform(1.5, 4); dd.ellipse([sx(cx - r), sx(yc - 2), sx(cx + r), sx(yc + 2)], fill=(72, 18, 16, 210))
        for _ in range(5):
            cx = rnd.uniform(xr, xe); dd.line([sx(cx), sx(yc + t2), sx(cx), sx(yc + t2 + rnd.uniform(3, 8))], fill=(*ICE, 160), width=S)
    ov = ov.resize((cw, ch), Image.LANCZOS)
    out = im.convert("RGBA"); out.alpha_composite(ov, (0, oy)); return out.convert("RGB")
STATES = [("full, warm: faded out", 1.0, 0, 0, False, 0.0), ("full, warm: plain", 1.0, 0, 0, False, 1.0), ("ice 30 % in: not hurt", 1.0, 0.3, 0, False, 1.0),
          ("ice 70 % in: not hurt", 1.0, 0.7, 0, False, 1.0), ("fully iced, still full", 1.0, 1.0, 0, False, 1.0), ("cold hurts: shrinks from the right (70 %)", 0.7, 1.0, 0, False, 1.0),
          ("cold hurts: shrinks (40 %)", 0.4, 1.0, 0, False, 1.0), ("warming: ice melts back left", 0.4, 0.4, 0, True, 1.0), ("warm, eating: food refill", 0.4, 0, 0.25, False, 1.0),
          ("WOUND: plain red shrinks", 0.55, 0, 0, False, 1.0)]
TW, TH = 440, 100; crop = (10, 974, 450, 1074); P2 = []
for r in range(2):
    for c in range(5):
        i = r * 5 + c; lb, lf, ic, fd, ml, al = STATES[i]
        im = bar(base, lf, ic, fd, ml, al).crop(crop); x = PAD + c * (TW + GP); sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK); P2.append((save(im, f"bar_{i}.jpg"), lb))
    y += TH + 34
txt(PAD, y, "All tiles: 1:1 pixels of a 1080p screen, bottom-left corner, over the bare pack in a night blizzard.  Red kept dull (138, 40, 34).  Bar 340 x 14 px.", (130, 136, 146), fK); y += 30
txt(PAD, y, "Con: at 14 px tall it is the heaviest HUD item; the rime spikes add about 5 px above and below.  Faded out when full and warm, so most of the time it is gone.", (150, 156, 166)); y += 30
txt(PAD, y, "Con: the melt-back (wet spots, drips) is a 1-2 second moment; on a still it looks like damage marks.", (150, 156, 166)); y += 50
txt(PAD, y, "Enlarged x3 (for reading only): ice 70 % in, and cold hurting at 40 %", (240, 240, 240), fH); y += 44
for k, (lf, ic) in enumerate([(1.0, 0.7), (0.4, 1.0)]):
    im = bar(base, lf, ic).crop((30, 1000, 410, 1048)).resize((1140, 144), Image.LANCZOS); sheet.paste(im, (PAD + k * (1140 + GP), y)); P2.append((save(im, f"bar_x3_{k}.jpg"), "x3"))
y += 144 + 30
txt(PAD, y, "In the game frame (1080p scaled down): ice 70 % in, fully iced, cold hurting (50 %)", (240, 240, 240), fH); y += 44
FW, FH = 740, 416; x = PAD; P3 = []
for lb, lf, ic in [("ice 70 % in", 1.0, 0.7), ("fully iced", 1.0, 1.0), ("cold hurting, 50 %", 0.5, 1.0)]:
    im = bar(base, lf, ic).resize((FW, FH), Image.LANCZOS); sheet.paste(im, (x, y)); lab(x, y, lb); P3.append(save(im, f"frame_{lf}_{ic}.jpg")); x += FW + GP
y += FH + 40
sheet = sheet.crop((0, 0, W, y)); sheet.save(f"{D}/back_heater_v04.png"); sheet.save(f"{D}/back_heater_v04.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-3 v02</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{max-height:240px;max-width:100%}.c{color:#9aa0aa}.t{display:inline-block;margin:0 6px 10px 0;font-size:13px;color:#bbb}.t img{display:block;width:440px;max-width:100%}.w img{width:100%;max-width:1140px}</style>",
     "<h1>BACK-3 v02: heater approved (28 cm), and the mixed ice life bar</h1>",
     "<h2>Heater, 1:1 at night in a blizzard, 28 cm, panel widened, rotor dimmed</h2><div class=r>" + "".join(f"<img src='back_heater_v04/{n}'>" for n in P1) + "</div>",
     "<h2>Life bar: A's frost + crystal edge, C's fat size, B's rime outside, ice from the LEFT</h2><p>Ice creeps in left to right: not hurt yet. Fully iced: cold hurts and the bar shrinks from the RIGHT (left anchor kept). Opposite directions, so the two cannot be confused. A wound is the same shrink with no ice.</p><p class=c>Tiles are 1:1 pixels of a 1080p screen. Bar 340 x 14 px, dull red.</p><div>"
     + "".join(f"<span class=t><img src='back_heater_v04/{n}'>{lb}</span>" for n, lb in P2[:10]) + "</div>",
     "<h3>Enlarged x3: ice 70 % in, cold hurting at 40 %</h3><div class='r w'>" + "".join(f"<img src='back_heater_v04/{n}'>" for n, lb in P2[10:]) + "</div>",
     "<h3>In the game frame</h3><div class=r>" + "".join(f"<img src='back_heater_v04/{n}'>" for n in P3) + "</div>"]
open("ArtSource/Board/Cold/back_heater_v04.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
