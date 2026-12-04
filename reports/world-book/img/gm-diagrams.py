# GM flat diagrams for World Book ch6 + ch11. PIL only, CPU only.
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = r"D:/Game Dev/Grand Engine Master"
OUT = ROOT + "/wt-gm/reports/world-book/img"
ART = ROOT + "/wt-art/reports/board/img"
GMI = ROOT + "/wt-gm/reports/board/img"
os.makedirs(OUT, exist_ok=True)

BG = "#232325"; PANEL = "#2E2E32"; PANEL2 = "#38383D"; LINE = "#55555C"
TXT = "#E6E2DA"; MUTED = "#9C978E"; STEEL = "#7C8590"; STONE = "#6B655C"
BRONZE = "#8C6A3E"; AMBER = "#FFB04A"; HUD_RED = "#E8553C"; YEL = "#F2B226"
VIOLET = "#A86CFF"; RUST = "#7A3A30"; GREEN_OK = "#7FA86A"; ICE = "#9FB4C2"
CHIP = {"Locked": ("#3F5A3A", "#CFE3C4"), "DECIDED": ("#3F5A3A", "#CFE3C4"),
        "PROPOSED": ("#5A4A2A", "#F0D9A8"), "OPEN": ("#4A3440", "#E9C6D6"),
        "PARTLY": ("#4A4230", "#E8DCB4")}

def F(size, bold=False):
    return ImageFont.truetype("C:/Windows/Fonts/" + ("arialbd.ttf" if bold else "arial.ttf"), size)

def tw(d, s, f):
    b = d.textbbox((0, 0), s, font=f); return b[2] - b[0]

def wrap(d, s, f, w):
    out, line = [], ""
    for word in s.split():
        t = (line + " " + word).strip()
        if tw(d, t, f) <= w: line = t
        else: out.append(line); line = word
    if line: out.append(line)
    return out

def text_block(d, xy, s, f, w, fill=TXT, gap=6):
    x, y = xy
    for ln in wrap(d, s, f, w):
        d.text((x, y), ln, font=f, fill=fill); y += f.size + gap
    return y

def chip(d, x, y, label, kind=None):
    kind = kind or label.split()[0]
    bg, fg = CHIP.get(kind, (PANEL2, TXT)); f = F(20, True)
    w = tw(d, label, f) + 24
    d.rounded_rectangle((x, y, x + w, y + 32), 6, fill=bg); d.text((x + 12, y + 5), label, font=f, fill=fg)
    return x + w

def header(d, W, title, sub):
    d.text((48, 36), title, font=F(44, True), fill=TXT)
    d.text((48, 92), sub, font=F(24), fill=MUTED)
    d.line((48, 134, W - 48, 134), fill=LINE, width=2)

def footer(d, W, H, s="GM flat diagram, 2026-12-03. Plain shapes only: no stripes, no glow rings."):
    d.text((48, H - 44), s, font=F(18), fill=MUTED)

def crop_fit(path, box_frac, size):
    im = Image.open(path).convert("RGB"); W, H = im.size
    l, t, r, b = box_frac
    im = im.crop((int(l * W), int(t * H), int(r * W), int(b * H)))
    # cover-fit to size
    tw_, th = size; s = max(tw_ / im.width, th / im.height)
    im = im.resize((max(tw_, int(im.width * s)), max(th, int(im.height * s))), Image.LANCZOS)
    x = (im.width - tw_) // 2; y = (im.height - th) // 2
    return im.crop((x, y, x + tw_, y + th))

# ---------------------------------------------------------------- 1 name wall
def name_wall():
    W, H = 1500, 1700
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    header(d, W, "Names: the name wall", "Plain engine words for what you see. Mythic names only for the Ancients.")
    tiles = [
        ("The God Engines", "The world's first gods: engines that ran before anyone counted.", "Locked", ART + "/Art - God Engine v2 silhouettes in fog.png", (0.51, 0.08, 0.99, 0.5)),
        ("The Grand Engine", "The Ancients' masterpiece. Four faces, one stepped temple.", "Locked", ART + "/Art - Throne pyramid P1 growth.png", (0.67, 0.09, 0.995, 0.40)),
        ("The Great Burnout", "They drove the gods past the redline. Cylinders burst.", "Locked", ART + "/Art - WB ch1 Great Burnout v01.png", (0.15, 0.05, 0.85, 0.95)),
        ("The Cold Smoke", "The gods' last breath: a brown-black wall at the edge.", "Locked", ART + "/Art - Smoke front looks v0.png", (0.01, 0.12, 0.33, 0.30)),
        ("The Gasket", "The old seal round the court. Its openings are gates.", "Locked", ART + "/Art - Gasket port B v1.png", (0.02, 0.12, 0.33, 0.6)),
        ("The Blow-by", "Raids: the smoke leaking in, like burnt gas past a ring.", "Locked", ART + "/Art - Smoke front looks v0.png", (0.34, 0.39, 0.66, 0.59)),
        ("Siphon", "A siphon drains. It steals fire by lantern light.", "Locked", ART + "/Art - Siphon final look v01.png", (0.0, 0.1, 0.575, 0.42)),
        ("Knocker", "A knock pounds. It hammers the walls.", "Locked", ART + "/Art - Knocker final look v03.png", (0.0, 0.1, 0.575, 0.42)),
        ("The Seizer", "An engine seizes. The giant that guards the nest.", "DECIDED", ART + "/Art - Seizer final look v01.png", (0.0, 0.1, 0.575, 0.42)),
    ]
    cols, gx, gy = 3, 48, 170; tw_ = (W - 2 * gx - 2 * 24) // 3; pic_h = 300; th = pic_h + 170
    for i, (name, lore, st, path, box) in enumerate(tiles):
        c, r = i % cols, i // cols
        x = gx + c * (tw_ + 24); y = gy + r * (th + 24)
        d.rounded_rectangle((x, y, x + tw_, y + th), 10, fill=PANEL)
        try:
            pic = crop_fit(path, box, (tw_ - 24, pic_h)); im.paste(pic, (x + 12, y + 12))
        except Exception as e:
            d.rectangle((x + 12, y + 12, x + tw_ - 12, y + 12 + pic_h), fill=PANEL2)
            d.text((x + 24, y + 24), "missing: " + os.path.basename(path), font=F(16), fill=MUTED)
            print("WARN", e, file=sys.stderr)
        d.text((x + 16, y + pic_h + 24), name, font=F(32, True), fill=TXT)
        text_block(d, (x + 16, y + pic_h + 68), lore, F(20), tw_ - 32, MUTED, 4)
        chip(d, x + 16, y + th - 46, st)
    footer(d, W, H, "GM, 2026-12-03. Crops of Art's existing pictures. Chips: Locked / DECIDED (the Seizer, of-gm-names-4).")
    im.save(OUT + "/gm-name-wall.png")

# ---------------------------------------------------- 2 face / arm / side / gate
def face_arm_side_gate():
    W, H = 1560, 1400
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    header(d, W, "Face, arm, side, gate", "Top-down, not to scale. DECIDED (of-gm-names-3).")
    cx, cy = 560, 720
    # Gasket wall: square with 4 gates (gaps) mid-side
    R = 430; g = 60; wt = 22
    for (x0, y0, x1, y1) in [
        (cx - R, cy - R, cx - g, cy - R + wt), (cx + g, cy - R, cx + R, cy - R + wt),
        (cx - R, cy + R - wt, cx - g, cy + R), (cx + g, cy + R - wt, cx + R, cy + R),
        (cx - R, cy - R, cx - R + wt, cy - g), (cx - R, cy + g, cx - R + wt, cy + R),
        (cx + R - wt, cy - R, cx + R, cy - g), (cx + R - wt, cy + g, cx + R, cy + R)]:
        d.rectangle((x0, y0, x1, y1), fill=STONE)
    # stepped pyramid: 3 nested squares
    for k, col in enumerate(["#4A4A50", "#5A5A61", "#6C6C74"]):
        s = 210 - k * 55; d.rectangle((cx - s, cy - s, cx + s, cy + s), fill=col)
    d.rectangle((cx - 40, cy - 40, cx + 40, cy + 40), fill=BRONZE)
    # one face highlighted: the east face (right edge of pyramid)
    d.rectangle((cx + 196, cy - 210, cx + 214, cy + 210), fill=AMBER)
    # Inspection Port on the east face
    d.ellipse((cx + 222, cy - 14, cx + 250, cy + 14), outline=TXT, width=4)
    # arm (lore only): 4 bores inside east quarter, dashed outline
    bx = cx + 70
    for j in range(4):
        yy = cy - 120 + j * 80
        d.ellipse((bx - 22, yy - 22, bx + 22, yy + 22), outline=ICE, width=4)
    for yy in range(cy - 160, cy + 170, 18):
        d.line((bx - 44, yy, bx - 44, yy + 9), fill=ICE, width=3); d.line((bx + 44, yy, bx + 44, yy + 9), fill=ICE, width=3)
    # side arrow east
    ax0, ax1, ay = cx + R + 30, cx + R + 150, cy + 170
    d.line((ax0, ay, ax1, ay), fill=TXT, width=8); d.polygon([(ax1 + 26, ay), (ax1, ay - 18), (ax1, ay + 18)], fill=TXT)
    # gate highlight east
    d.rectangle((cx + R - wt - 6, cy - g, cx + R + 6, cy + g), outline=YEL, width=4)
    # compass
    d.text((cx - 10, cy - R - 60), "N", font=F(30, True), fill=MUTED)
    # callouts (right column)
    L = [
        (AMBER, "FACE = the building", "One of four faces of the Grand Engine: the thing you open, climb and work."),
        (ICE, "ARM = lore only", "Four cylinders behind each face. Named in the codex, never on the HUD."),
        (TXT, "SIDE = a direction", "\"East side open.\" A side is where, not what."),
        (YEL, "GATE = a Gasket opening", "Four gates, 25 m wide. Raiders come through them."),
        (TXT, "PORT = Inspection Port only", "The round port on a face. No other opening is a port."),
    ]
    x = 1150; y = 200
    d.text((x, 160), "Key", font=F(26, True), fill=MUTED)
    for col, a, b in L:
        d.rectangle((x, y + 6, x + 22, y + 28), fill=col)
        d.text((x + 34, y), a, font=F(22, True), fill=TXT)
        y = text_block(d, (x + 34, y + 32), b, F(19), 340, MUTED, 4) + 26
    d.text((ax0, ay + 30), "EAST", font=F(24, True), fill=TXT)
    d.text((cx - R, cy + R + 24), "Stone = the Gasket (square court, not a ring)", font=F(20), fill=MUTED)
    footer(d, W, H)
    im.save(OUT + "/gm-face-arm-side-gate.png")

# ------------------------------------------------------------ 3 on-screen words
def onscreen_words():
    W, H = 1080, 1500
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    header(d, W, "Words on screen", "The five raid lines, in order. Locked (UI).")
    rows = [
        ("H", "To arms", "The call. Press H to answer.", TXT),
        (None, "Get to the east seal", "Where to go: a side, not a part.", TXT),
        (None, "Hold the east seal", "What to do when you get there.", TXT),
        (None, "SEAL CRACKS", "The only line in capitals: the alarm.", HUD_RED),
        (None, "Quiet again", "The raid is over.", TXT),
    ]
    y = 190; bw = W - 96
    for i, (key, line, note, col) in enumerate(rows):
        d.rounded_rectangle((48, y, 48 + bw, y + 200), 10, fill=PANEL)
        d.text((76, y + 20), f"{i + 1}", font=F(24, True), fill=MUTED)
        # HUD banner mock: dark band with plain text
        bx = 130; d.rectangle((bx, y + 40, 48 + bw - 30, y + 120), fill="#1A1A1C")
        tx = bx + 30
        if key:
            d.rounded_rectangle((tx, y + 56, tx + 50, y + 104), 6, outline=TXT, width=3)
            d.text((tx + 15, y + 62), key, font=F(32, True), fill=TXT); tx += 76
        d.text((tx, y + 58), line, font=F(40, True), fill=col)
        d.text((bx, y + 140), note, font=F(22), fill=MUTED)
        y += 224
    footer(d, W, H, "GM, 2026-12-03. Text only; the HUD look is UI's. No \"!\", no numbers, no odds.")
    im.save(OUT + "/gm-onscreen-words.png")

# ------------------------------------------------------------ 4 decision tiles
def decision_tiles():
    W, H = 1080, 1900
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    header(d, W, "Answer these first", "Five answers unlock the most work. One tap each.")
    tiles = [
        ("D1", "One engine voice, or four?", "Lore: 4 arms x 4 cylinders. Sound today: one 6-cylinder voice.",
         "One voice; each woken arm adds weight", ["One voice", "Four voices"], "OPEN", STEEL),
        ("D4", "Who are the Siphons?", "It decides their look, their sound trace and the Seizer's lore.",
         "The Ancients' last tenders, who kept one rite: stealing fire", ["Last tenders", "Born of the blast"], "OPEN", AMBER),
        ("S1", "Two clocks: heat and faces", "Heat grows per ship stage; faces open per tier.",
         "Systems' options card (lore carries either)", ["Keep apart", "Tie them"], "OPEN", ICE),
        ("D15+16", "Enemy colour and lantern amber", "Enemy rust sits under the value floor.",
         "Lift rust to #7A3A30; amber = Siphon at night", ["Yes, both", "Not yet"], "OPEN", RUST),
        ("C2", "The reward line", "\"East side open.\" is decided. The x3 roll is not.",
         "Flat reward; odds never on screen", ["Flat reward", "Keep the roll"], "PARTLY decided", YEL),
    ]
    y = 170; th = 320
    for code, q, ctx, pick, btns, st, col in tiles:
        d.rounded_rectangle((48, y, W - 48, y + th), 12, fill=PANEL)
        d.rectangle((48, y, 60, y + th), fill=col)
        d.text((84, y + 22), code, font=F(24, True), fill=MUTED)
        chip(d, W - 48 - 24 - (tw(d, st, F(20, True)) + 24), y + 20, st, st.split()[0])
        d.text((84, y + 58), q, font=F(36, True), fill=TXT)
        yy = text_block(d, (84, y + 108), ctx, F(22), W - 180, MUTED, 4)
        d.text((84, yy + 8), "GM pick: " + pick, font=F(22, True), fill=TXT)
        bx = 84
        for k, b in enumerate(btns):
            f = F(24, True); w = tw(d, b, f) + 48
            if k == 0: d.rounded_rectangle((bx, y + th - 76, bx + w, y + th - 24), 8, fill="#4A4A52")
            else: d.rounded_rectangle((bx, y + th - 76, bx + w, y + th - 24), 8, outline=LINE, width=3)
            d.text((bx + 24, y + th - 66), b, font=f, fill=TXT); bx += w + 16
        y += th + 20
    footer(d, W, H, "GM, 2026-12-03. Layout sketch for UI; questions from World Book ch11. Left button = GM pick.")
    im.save(OUT + "/gm-decision-tiles.png")

# ------------------------------------------------------------ 5 two clocks
def two_clocks():
    W, H = 1500, 1100
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    header(d, W, "Two clocks", "Heat and faces grow on separate clocks. They are not one to one (S1, OPEN).")
    # clock 1: heat per ship stage
    x0, x1 = 120, W - 120
    y1 = 400
    d.text((x0, y1 - 210), "Clock 1: HEAT grows with each shipping stage", font=F(30, True), fill=AMBER)
    d.line((x0, y1, x1, y1), fill=LINE, width=6)
    radii = [50, 65, 80, 95, 110]
    for i, r in enumerate(radii):
        x = x0 + i * (x1 - x0) // 4
        hgt = 30 + (r - 50) * 2
        d.rectangle((x - 34, y1 - hgt, x + 34, y1), fill=AMBER)
        d.text((x - 30, y1 + 16), f"stage {i}", font=F(22, True), fill=TXT)
        d.text((x - 30, y1 + 46), f"{r} m", font=F(22), fill=MUTED)
    d.text((x0, y1 + 90), "Ship the stage's quota: warm ground reaches +15 m. It never shrinks.", font=F(22), fill=MUTED)
    # clock 2: faces per tier
    y2 = 800
    d.text((x0, y2 - 150), "Clock 2: FACES open one per tier", font=F(30, True), fill=ICE)
    steps = [("Tier done", "earns a pry bar"), ("Hold E: Pry open the seal", "starts a breach fight"),
             ("Win the fight", "the face opens"), ("Its quarter", "rolls out at 2 m/s")]
    bw = (x1 - x0 - 3 * 40) // 4
    for i, (a, b) in enumerate(steps):
        x = x0 + i * (bw + 40)
        d.rounded_rectangle((x, y2 - 90, x + bw, y2 + 40), 10, fill=PANEL)
        d.rectangle((x, y2 - 90, x + bw, y2 - 80), fill=ICE)
        text_block(d, (x + 18, y2 - 66), a, F(23, True), bw - 36, TXT, 4)
        d.text((x + 18, y2 + 2), b, font=F(20), fill=MUTED)
        if i < 3:
            ax = x + bw + 6; d.polygon([(ax, y2 - 40), (ax, y2 - 10), (ax + 28, y2 - 25)], fill=MUTED)
    d.text((x0, y2 + 70), "Heat lights only the open faces' quarters. Lore can carry either: the faces are the rite, the stages are the god's strength.",
           font=F(22), fill=MUTED)
    d.text((x0, y2 + 130), "Question for Systems' card: keep the clocks apart, or tie them?", font=F(26, True), fill=TXT)
    footer(d, W, H, "GM, 2026-12-03. Numbers from World Book ch3/ch4 (R 50 -> 110, +15 per stage). Bars, not rings.")
    im.save(OUT + "/gm-two-clocks.png")

# ------------------------------------------------------------ 6 reward line
def reward_line():
    W, H = 1400, 1000
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    header(d, W, "The reward line: before and after", "C2. Partly decided.")
    def banner(y, s, col, struck=False, size=44):
        d.rectangle((120, y, W - 120, y + 110), fill="#1A1A1C")
        f = F(size, True); x = (W - tw(d, s, f)) // 2
        d.text((x, y + 30), s, font=f, fill=col)
        if struck:
            d.line((x - 10, y + 58, x + tw(d, s, f) + 10, y + 58), fill=HUD_RED, width=6)
    d.text((120, 180), "Before (today's build)", font=F(26, True), fill=MUTED)
    banner(225, "X SIDE OPEN!  BOUNTY: n ore x3!", "#C9B27A", True)
    d.text((120, 350), "Breaks four rules: live odds, casino words, capitals with \"!\", too many words.", font=F(22), fill=MUTED)
    # arrow
    d.polygon([(W // 2 - 30, 410), (W // 2 + 30, 410), (W // 2, 460)], fill=MUTED)
    d.text((120, 480), "After", font=F(26, True), fill=MUTED)
    banner(525, "East side open.", TXT)
    chip(d, 120, 650, "DECIDED", "DECIDED"); d.text((260, 652), "Breach line (Home; queued for Coder 1).", font=F(22), fill=MUTED)
    banner(710, "Nest cleared.", TXT)
    chip(d, 120, 835, "PROPOSED", "PROPOSED"); d.text((280, 837), "Nest twin: no number, no \"!\".", font=F(22), fill=MUTED)
    d.text((120, 890), "Still OPEN: keep the x3 roll, or a flat reward? Either way, the odds never go on screen.", font=F(24, True), fill=TXT)
    footer(d, W, H)
    im.save(OUT + "/gm-reward-line.png")

for fn in (name_wall, face_arm_side_gate, onscreen_words, decision_tiles, two_clocks, reward_line):
    fn(); print("ok", fn.__name__)
