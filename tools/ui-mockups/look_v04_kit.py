"""Look pass v04 step 1: the input sheets for the Codex paint-over (4 runs), and the prompts.
Each sheet is 1536x1024. It holds the D1 pieces in their DEAD state (no text, no digits, no needles, unlit lamps),
except sheet B, which holds the lit parts (lamps, molten tube, hold rings). Codex repaints them as real materials;
look_v04.py cuts them apart by the same boxes and rebuilds the moments.
Run: python look_v04_kit.py  ->  _codex/ui_v04_in_<A|B|C|D>.png + prompt_ui_v04_<A|B|C|D>.txt"""
import os
from PIL import Image, ImageDraw
import look_v03 as V3
from look_v03 import W, H, forged, inset, lamp, tube, i_push, i_hold, needle_dial, new_glow, lit, LAMPS, INK, BONE_D, lever_glyph

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
CX = os.path.join(ROOT, "_codex")
BG = (38, 40, 44)

# where each piece sits: native box on the 1080p screen (or kit canvas) -> sheet origin, scale
A = {"push": ((590, 4, 1330, 171), (28, 24), 2), "hold": ((880, 171, 1040, 358), (60, 420), 2),
     "stall": ((666, 466, 1254, 594), (460, 440), 1.5)}
B_SCALE = 2          # sheet B is a 768x512 canvas drawn at 1x, scaled 2x
B = {"lamp13": [("amber", (40, 40)), ("red", (90, 40)), ("dead_amber", (140, 40)), ("dead_red", (190, 40)), ("cold", (240, 40))],
     "lamp11": [("amber", (40, 100)), ("dead_amber", (90, 100))],
     "tube": (40, 150, 496, 178), "body_tube": (40, 220, 330, 242),
     "ring_amber": (620, 110), "ring_red": (620, 300), "ring_r": 50}
C_SCALE = 1.9        # sheet C canvas 808x539 at 1x
C = {"hotbar": (12, 10, 796, 98), "bar": (12, 120, 712, 166), "tags": [(12, 190, 52, 218), (72, 190, 142, 218), (162, 190, 262, 218)],
     "body": (12, 240, 332, 312), "rounds": (360, 240, 640, 312), "toast": (12, 340, 418, 390), "pins": (440, 336, 770, 396)}
D = {"frame": (14, 14, 1522, 942), "compass": (426, 300, 1110, 358)}


def blank_mode(on):
    """dead plates: no letters, no digits, no needle."""
    if on:
        V3._engr, V3._drum, V3._needle = V3.engr, V3.drum, V3.needle_dial
        V3.engr = lambda *a, **k: None
        V3.drum = lambda d, x, y, s, *a, **k: V3._drum(d, x, y, "".join(c if c in ":." else " " for c in s), *a, **k)
        V3.needle_dial = lambda d, cx, cy, r, val, **k: V3._needle(d, cx, cy, r, None, **k)
    else:
        V3.engr, V3.drum, V3.needle_dial = V3._engr, V3._drum, V3._needle


def dial(d, cx, cy, r, frac, st):
    d.ellipse([cx - r - 6, cy - r - 6, cx + r + 6, cy + r + 6], fill=(40, 42, 46), outline=INK, width=2)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(16, 17, 20))
    if frac > 0:
        c = LAMPS[st]
        d.pieslice([cx - r + 3, cy - r + 3, cx + r - 3, cy + r - 3], -90, -90 + 360 * frac, fill=c["rim"])
        d.pieslice([cx - r + 7, cy - r + 7, cx + r - 7, cy + r - 7], -90, -90 + 360 * frac, fill=c["mid"])
        d.ellipse([cx - r + 18, cy - r + 18, cx + r - 18, cy + r - 18], fill=(16, 17, 20))
    for i in range(10):
        import math
        a = math.radians(-90 + 36 * i)
        d.line([(cx + (r - 1) * math.cos(a), cy + (r - 1) * math.sin(a)), (cx + (r - 9) * math.cos(a), cy + (r - 9) * math.sin(a))], fill=BONE_D, width=2)


def sheet_a():
    blank_mode(True)
    new_glow()
    scr = Image.new("RGB", (W, H), BG)
    i_push(scr, 0.0, "4:08", 0, 0, 0, dead=True)
    i_hold(scr, 0.0, "0:00")
    forged(scr, (670, 470, 1250, 590), 71)
    d = ImageDraw.Draw(scr, "RGBA")
    for i in range(10):
        lamp(d, W // 2 - 4.5 * 40 + i * 40, 562, 11, None)
    blank_mode(False)
    out = Image.new("RGB", (1536, 1024), BG)
    for k, (box, org, s) in A.items():
        cr = scr.crop(box)
        out.paste(cr.resize((round(cr.width * s), round(cr.height * s)), Image.NEAREST), org)
    return out


def sheet_b():
    new_glow()
    c = Image.new("RGB", (768, 512), BG)
    d = ImageDraw.Draw(c, "RGBA")
    for st, (x, y) in B["lamp13"]:
        lamp(d, x, y, 13, None if st.startswith("dead") else st, dark_tint=st.replace("dead_", "") if st.startswith("dead") else "amber")
    for st, (x, y) in B["lamp11"]:
        lamp(d, x, y, 11, None if st.startswith("dead") else st)
    G0 = V3.G["layer"]
    V3.G["layer"] = Image.new("RGB", (768, 512), 0)
    tube(c, d, B["tube"], 1.0)
    tube(c, d, B["body_tube"], 1.0, marks=4)
    dial(d, *B["ring_amber"], B["ring_r"], 1.0, "amber")
    dial(d, *B["ring_red"], B["ring_r"], 1.0, "red")
    c = ImageChops_add(c, V3.G["layer"])
    return c.resize((1536, 1024), Image.NEAREST)


def ImageChops_add(img, g):
    from PIL import ImageChops, ImageFilter
    return ImageChops.add(img, g.filter(ImageFilter.GaussianBlur(8)).point(lambda v: int(v * 0.5)))


def sheet_c():
    blank_mode(True)
    new_glow()
    V3.G["layer"] = Image.new("RGB", (808, 539), 0)
    c = Image.new("RGB", (808, 539), BG)
    x0, y0, x1, y1 = C["hotbar"]
    forged(c, C["hotbar"], 41, chamfer=10, rivet_step=130)
    d = ImageDraw.Draw(c, "RGBA")
    for i in range(10):
        x = x0 + 16 + i * (68 + 8)
        inset(d, (x, y0 + 12, x + 67, y0 + 72), fill=(30, 32, 36))
    forged(c, C["bar"], 13, chamfer=8, rivets=False)
    d = ImageDraw.Draw(c, "RGBA")
    for (a, b, e, f) in C["tags"]:
        d.rectangle([a, b, e, f], fill=(128, 98, 50), outline=INK, width=2)
        d.line([(a + 2, b + 2), (e - 2, b + 2)], fill=(206, 172, 108), width=2)
        d.ellipse([a + 3, b + 11, a + 7, b + 15], fill=(52, 40, 22))
    bx0, by0, bx1, by1 = C["body"]
    forged(c, C["body"], 23, chamfer=8, rivets=False)
    d = ImageDraw.Draw(c, "RGBA")
    d.rectangle([bx0 + 10, by0 + 8, bx0 + 70, by0 + 20], fill=(242, 178, 38), outline=INK)      # the Master's solid yellow chip
    tube(c, d, (bx0 + 16, by0 + 32, bx1 - 14, by0 + 54), 0.0, marks=4)
    rx0, ry0, rx1, ry1 = C["rounds"]
    forged(c, C["rounds"], 21, chamfer=8, rivets=False)
    d = ImageDraw.Draw(c, "RGBA")
    V3.drum(d, rx0 + 16, ry0 + 32, "00", ch=30, cw=21)
    for i in range(10):
        lamp(d, rx0 + 150 + i * 12, ry0 + 48, 4, None, bezel=False)
    forged(c, C["toast"], 24, chamfer=8, rivets=False)
    px0, py0, px1, py1 = C["pins"]
    forged(c, C["pins"], 9, chamfer=8, rivets=False)
    d = ImageDraw.Draw(c, "RGBA")
    for i in range(4):
        cx, cy = px0 + 110 + i * 54, (py0 + py1) // 2
        inset(d, (cx - 20, cy - 20, cx + 20, cy + 20), fill=(30, 32, 36))
    blank_mode(False)
    return c.resize((1536, 1024), Image.NEAREST)


def sheet_d():
    c = Image.new("RGB", (1536, 1024), BG)
    x0, y0, x1, y1 = D["frame"]
    forged(c, D["frame"], 81, chamfer=20, rivet_step=90)
    d = ImageDraw.Draw(c, "RGBA")
    inset(d, (x0 + 34, y0 + 34, x1 - 34, y1 - 34), fill=(20, 21, 24))
    forged(c, D["compass"], 91, chamfer=10, rivet_step=700)
    d = ImageDraw.Draw(c, "RGBA")
    a, b, e, f = D["compass"]
    inset(d, (a + 22, b + 10, e - 22, f - 10), fill=(20, 21, 24))
    return c


KEEP = ("KEEP: every plate, window, lamp, tube, dial and tag exactly where it is, the same size and the same outline; do not add, remove, "
        "move or resize any part, and do not add new parts. This sheet will be cut apart by pixel position. "
        "BACKGROUND: keep the background between the parts a flat, even dark grey #26282C with nothing on it, no shadow spill beyond 6 pixels. "
        "NO TEXT: no letters, no numbers, no symbols, no digits anywhere, and the windows stay empty. ")
LOOK = ("Repaint the attached flat UI kit sheet as finished, hand-painted game interface art made of real physical materials, at the "
        "quality bar of a top dark action RPG interface (real material, real ornament), seen straight on: "
        "forged dark grey steel with soft hammer marks, worn bright edges, fine scratches, a little rust bleed under some rivets, real depth with "
        "bevels, chamfers and soft cast shadows; domed rivets; dull aged bronze (never shiny gold) for end caps and tags; real thick glass with "
        "reflections and depth. ORNAMENT, used sparingly and cut shallow into the steel like an ancient machine maker's marks: rows of four small "
        "circles in a line, small plus-sign marks, and fine evenly spaced timing tick marks along an edge with one taller arrow tick. Nothing else: "
        "no gothic arches, no skulls, no faces, no figures, no filigree, no vines, no scrolls, no gears, no clockwork, no runes or letters. "
        "Mood: cold, heavy, ancient, worn; colours stay muted grey steel and dull bronze. ")


def out(name):
    return (f"OUTPUT: Output exactly one PNG file, exactly 1536 x 1024 pixels; save it in the current folder as {name}. "
            "Do not edit, crop or resize the file after saving, and make no other files.")


PROMPTS = {
    "A": LOOK + "The sheet shows three plates of one instrument panel: a long panel at the top with a horizontal sight-glass tube, a half-round "
         "needle dial, eight round lamps, small drum-counter windows and a small upright sight-glass; a round dial plate below left; a "
         "wide plate with ten round lamps on the right. All lamps are UNLIT dark glass with no glow; the tubes are empty dark glass; the dials "
         "are dark glass with no needle; the drum counter windows hold blank black rollers. Keep the thin red line at the top of the small "
         "upright glass. " + KEEP + out("ui_v04_A.png"),
    "B": LOOK + "The sheet shows the LIT parts of the same instruments: a row of round lamps (lit warm amber, lit deep red, then two unlit dark "
         "ones, then one lit cold white), two more round lamps (one lit amber, one unlit), a long horizontal sight-glass tube full of glowing "
         "molten amber, a shorter one also full of glowing amber, and two round dials whose ring is lit glass, one amber and one deep red, "
         "with a dark centre. Lit glass glows from inside with a hot pale centre and a soft glow that stays close to the part. " + KEEP + out("ui_v04_B.png"),
    "C": LOOK + "The sheet shows the bottom-of-screen parts: a long riveted strip holding ten empty square slot windows, a long blank plate, three "
         "blank bronze key tags of different widths, a plate with a small solid yellow chip and an empty horizontal sight-glass, a plate with "
         "a blank two-roller drum counter and ten tiny unlit lamps, a blank small plate, and a plate with four small square windows. "
         "Keep the small yellow chip solid #F2B226. " + KEEP + out("ui_v04_C.png"),
    "D": LOOK + "The sheet shows a heavy riveted frame for a map screen with a large empty dark window in the middle (keep the window flat and "
         "empty, #141518), and inside that window one separate small riveted strip with its own empty dark window (a compass strip). Put the "
         "ornament on the wide frame: timing tick marks along the inner edge and a row of four circles at the middle of the top and bottom bars. "
         + KEEP + out("ui_v04_D.png"),
}

if __name__ == "__main__":
    os.makedirs(CX, exist_ok=True)
    for k, f in (("A", sheet_a), ("B", sheet_b), ("C", sheet_c), ("D", sheet_d)):
        f().save(os.path.join(CX, f"ui_v04_in_{k}.png"))
        open(os.path.join(CX, f"prompt_ui_v04_{k}.txt"), "w", encoding="utf-8").write(PROMPTS[k])
    print("ok")
