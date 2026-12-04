# Art, 2026-12-03: DESIGN LANGUAGE v01, one page per side: the Ancients' tech and the Master's tech.
# The director on paint-overs v01: the detail scale made the engine look like a toy; "we need design system for ancient technology so we
# can design and let every one know just from 1 looks"; bronze age question; "too new... doesn't look like a ruined engine".
# Each page: shape, materials and colour, joins, motifs, DETAIL SCALE RULES tied to a 1.8 m person (drawn to scale), ageing and ruin,
# and 3 references (Codex mood images + Art pass) with what each one teaches.
# Run after the Art pass on the references:  python tools/art2d/compose_design_language_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
AP = os.path.join(ROOT, "reports", "art", "codex", "design_language")
OUTD = os.path.join(ROOT, "reports", "board", "img")
OUT = {"ancient": os.path.join(OUTD, "Art - Design language Ancient tech v01.png"),
       "master": os.path.join(OUTD, "Art - Design language Master tech v01.png")}
for p in OUT.values():
    if os.path.exists(p): raise SystemExit("EXISTS: " + p)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, PANEL = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (42, 42, 45)
hexc = lambda h: tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))

PAGES = {
 "ancient": {
  "title": "DESIGN LANGUAGE v01: THE ANCIENTS' TECH",
  "oneline": "One look tells you: huge carved stone, a few big round forms, dark bronze rings. Big, sparse, fitted, and very old.",
  "rules": [
   ("SHAPE", "Massive and monolithic; few parts, each one huge. Stepped profiles, slow curves, wide chamfers.\nThe circle is the main form (rings, drums, domes, round towers). Strict symmetry. No thin parts."),
   ("MATERIALS + COLOUR", "Dark grey-brown carved stone (about 85% of the surface). Dark bronze for rings, bands, caps,\ncrown ribs and the Governor balls (about 15%). Bronze cold = dark brown to near black."),
   ("JOINS", "Carved from solid, or fitted: blocks so tight no mortar shows. Bronze is CAST and keyed into the\nstone (collars, rings sunk in grooves). NO bolts, rivets, welds or straps, ever."),
   ("MOTIFS", "Only circles and plus signs (D8): one big glyph per face, cut deep. Timing-mark rows may run along\na band. No faces, no figures, no writing."),
   ("DETAIL SCALE RULES", "Ancient detail is BIG and SPARSE, at a person's height or bigger:\n- stone courses 2 m or more (taller than a person); blocks 3-5 m long\n- one glyph per face, 2-3 m across; nothing carved smaller than 0.5 m\n- bronze bands at least 0.6 m tall, plain\nAt 110 m only courses, glyphs and bands read. Small detail = wear only."),
   ("AGEING + RUIN", "Cracks follow the joints; missing blocks at edges and corners; fallen blocks at the foot, half in snow;\npartial collapse at corners; ice in cracks; snow on every ledge; soot above openings.\nBronze: dark in the cold; GREEN verdigris only where melt-water runs, with green streaks staining the\nstone below; rubbed to a polished shine where people touch or repair it."),
  ],
  "q": ("THE DIRECTOR'S QUESTION: would bronze be green by now?",
        "Yes, where water gets to it. The copper in bronze slowly turns to green verdigris with water, air and salt\n"
        "(the salt desert speeds it up). In cold, dry air it stays a dark brown-black skin for a very long time.\n"
        "So: mostly dark bronze; green in the drip lines, wet hollows and the stone stained below; bright only where rubbed."),
  "swatches": [("stone", "4B4540"), ("stone lit", "6E665E"), ("bronze cold", "3B2C20"), ("bronze rubbed", "9C6B3A"),
               ("verdigris", "4E8C74"), ("green stain", "6F8A7C"), ("snow", "E6E9EC")],
  "refs": [("codex_dl_ref1_fitted_stone_artpass_v01.png", "FITTED STONE: blocks taller than a person; the joints are the only lines. Big + sparse = huge."),
           ("codex_dl_ref2_cold_bronze_artpass_v01.png", "COLD BRONZE: dark skin, green only in the drip lines, green stain on the stone below, one rubbed spot."),
           ("codex_dl_ref3_snow_ruin_artpass_v01.png", "RUIN: the corner falls first; blocks lie at the foot, snow loads every ledge, ice in the cracks.")],
 },
 "master": {
  "title": "DESIGN LANGUAGE v01: THE MASTER'S TECH",
  "oneline": "One look tells you: thin grey steel frames, plates and straps added on, bolted and riveted, practical. Small, dense, new on old.",
  "rules": [
   ("SHAPE", "Thin, linear, braced: frames, struts, props, plates, straps, pipes, ladders, stairs. Built ON the Ancient\nstone, never instead of it. Practical and a little uneven; asymmetry is fine. No big curves."),
   ("MATERIALS + COLOUR", "Forged and rolled steel in mid greys, never near-black (PS2 rule). Timber for cribbing and props.\nYellow #F2B226 only on controls, plus the ONE engine mark: the black and yellow stripe band (L27)."),
   ("JOINS", "Everything shows how it is held: bolted, riveted, strapped, clamped, welded patch plates, wire lashing.\nThe joins ARE the Master's style; they wrap and clamp the old stone."),
   ("MOTIFS", "Only the black and yellow stripe band, on edges, steps and guards. No words, no stencils, no logos.\nCoats stay dark: the stripe band is the only yellow on a person."),
   ("DETAIL SCALE RULES", "Master detail is REAL SIZE, SMALL and DENSE, so it reads as texture, not as studs:\n- rivets 2-4 cm across at 10-15 cm pitch; bolt heads 5-8 cm\n- plates 1-2 m; straps 15-30 cm wide; frames and props 20-40 cm\nAt engine scale rivet rows read as fine lines. NEVER enlarge them to make them visible:\nthat is what made v01 look like a toy."),
   ("AGEING + RUIN", "Years, not ages: rust streaks under bolt and rivet rows, chipped grey paint, soot, frost on top.\nNew patches are cleaner than the old ones. Wear and polish where hands go: rails, levers, the hand-wheel."),
  ],
  "q": ("WHY v01 LOOKED LIKE A TOY",
        "Detail size tells the eye how big a thing is. v01 painted 30 cm bolt heads and 40 cm glyph rows all over a 25 m engine,\n"
        "so the eye read it as a 3-4 m model. Real rivets are 3 cm. Keep Master detail real size, keep Ancient detail\n"
        "bigger than a person, and the engine reads as huge again. The scale test sheet shows this on one corner."),
  "swatches": [("steel", "6E6F70"), ("steel dark", "4A4C4E"), ("rust", "7A4A2A"), ("timber", "6B5A44"),
               ("control yellow", "F2B226"), ("stripe black", "1E1E1E"), ("frost", "DDE3E8")],
  "refs": [("codex_dl_ref4_rivet_scale_artpass_v01.png", "RIVET SCALE: real rivets are a few cm; in rows they read as fine lines next to a person."),
           ("codex_dl_ref5_repair_on_ruin_artpass_v01.png", "NEW ON OLD: thin steel frames, straps and plates clamp the heavy cracked stone."),
           ("codex_dl_ref6_distance_read_artpass_v01.png", "DISTANCE: at about 100 m only big shapes, courses, bands and snow read; small detail melts.")],
 },
}

def person(d, x, y, h, col=(205, 205, 210)):
    """a 1.8 m figure, feet at (x, y), h px tall"""
    w = h * 0.26
    d.ellipse((x - w * 0.42, y - h, x + w * 0.42, y - h + w * 0.84), fill=col)
    d.rectangle((x - w / 2, y - h + w * 0.84, x + w / 2, y), fill=col)

def scale_diagram(side, W, H):
    im = Image.new("RGB", (W, H), PANEL); d = ImageDraw.Draw(im)
    pxm = (H - 120) / 6.0                                     # 6 m tall field
    gy = H - 50
    if side == "ancient":
        # left: v01 coarse (1 m blocks, 0.4 m glyphs) vs right: the rule (2 m courses, 4 m blocks, one 2.5 m glyph)
        for k, (x0, title, course, blen, glyph) in enumerate(((30, "v01: 1 m blocks, 0.4 m glyphs (toy)", 1.0, 1.2, 0.4),
                                                               (W // 2 + 15, "RULE: 2 m courses, 4 m blocks, one 2.5 m glyph", 2.0, 4.0, 2.5))):
            x1 = x0 + W // 2 - 60
            d.text((x0, 14), title, font=F(24, True), fill=AMB if k else DIM)
            d.rectangle((x0, gy - 5.0 * pxm, x1, gy), fill=hexc("4B4540"))
            z = 0.0; row = 0
            while z < 5.0 - 1e-6:
                zt = min(5.0, z + course); y0, y1 = gy - zt * pxm, gy - z * pxm
                d.line((x0, y0, x1, y0), fill=(30, 28, 26), width=3)
                off = (row % 2) * blen / 2 * pxm; xx = x0 - off
                while xx < x1:
                    if xx > x0: d.line((xx, y0, xx, y1), fill=(30, 28, 26), width=3)
                    xx += blen * pxm
                z = zt; row += 1
            if k == 0:
                for gx in range(int(x0 + 20), int(x1 - 20), int(0.9 * pxm)):
                    for gz in (1.4, 3.4):
                        r = glyph / 2 * pxm; cy = gy - gz * pxm
                        d.ellipse((gx - r, cy - r, gx + r, cy + r), outline=(120, 112, 104), width=2)
            else:
                r = glyph / 2 * pxm; cx, cy = (x0 + x1) / 2 + 40, gy - 2.6 * pxm
                d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=(130, 122, 112), width=6)
                d.line((cx - r * 0.6, cy, cx + r * 0.6, cy), fill=(130, 122, 112), width=6); d.line((cx, cy - r * 0.6, cx, cy + r * 0.6), fill=(130, 122, 112), width=6)
                d.rectangle((x0, gy - 5.0 * pxm, x1, gy - 4.3 * pxm), fill=hexc("3B2C20"))
                d.text((x1 - 300, gy - 4.95 * pxm), "bronze band 0.7 m", font=F(20, True), fill=(200, 170, 130))
            person(d, x0 + 70, gy, 1.8 * pxm)
            d.text((x0 + 100, gy - 1.8 * pxm - 4), "1.8 m", font=F(20, True), fill=TXT)
    else:
        # left: v01 studs (0.3 m bolt heads) vs right: the rule (3 cm rivets at 12 cm), same plate, same person
        for k, (x0, title, rd, pitch) in enumerate(((30, "v01: 30 cm bolt heads (toy)", 0.30, 0.9), (W // 2 + 15, "RULE: 3 cm rivets at 12 cm pitch", 0.03, 0.12))):
            x1 = x0 + W // 2 - 60
            d.text((x0, 14), title, font=F(24, True), fill=AMB if k else DIM)
            d.rectangle((x0, gy - 5.0 * pxm, x1, gy), fill=hexc("6E6F70"))
            for pz in (1.0, 2.5, 4.0):
                d.line((x0, gy - pz * pxm, x1, gy - pz * pxm), fill=(70, 72, 74), width=3)
                xx = x0 + pitch * pxm / 2
                while xx < x1:
                    for off in (0.18, -0.18):
                        cy = gy - (pz + off) * pxm; r = max(1.0, rd / 2 * pxm)
                        d.ellipse((xx - r, cy - r, xx + r, cy + r), fill=(60, 62, 64))
                    xx += pitch * pxm
            for px in range(int(x0 + 2.0 * pxm), int(x1), int(2.0 * pxm)):
                d.line((px, gy - 5.0 * pxm, px, gy), fill=(70, 72, 74), width=3)
            person(d, x0 + 70, gy, 1.8 * pxm, (70, 70, 74))
            d.rectangle((x0 + 70 - 0.26 * 1.8 * pxm / 2, gy - 1.25 * pxm, x0 + 70 + 0.26 * 1.8 * pxm / 2, gy - 1.12 * pxm), fill=AMB)
            d.text((x0 + 100, gy - 1.8 * pxm - 4), "1.8 m", font=F(20, True), fill=TXT)
    d.line((0, gy, W, gy), fill=(150, 150, 150), width=2)
    return im

for side, P in PAGES.items():
    W, PAD = 3200, 30
    LW = 1640; RX = PAD + LW + 40; RW = W - RX - PAD; RH = int(RW * 1024 / 1536)
    H = 230 + 3 * (RH + 100) + 40
    sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
    d.text((PAD, 24), P["title"], font=F(62, True), fill=AMB)
    d.text((PAD, 110), P["oneline"], font=F(32, True), fill=TXT)
    d.text((PAD, 160), "Art, 2026-12-03. Answers the director on paint-overs v01. GM's lore brief is pending; it gets folded into v02. Pick C (stone + bronze) kept.", font=F(24), fill=DIM)
    y = 230
    for k, v in P["rules"]:
        d.text((PAD, y), k, font=F(32, True), fill=AMB); y += 44
        d.multiline_text((PAD, y), v, font=F(26), fill=TXT, spacing=7); y += (v.count("\n") + 1) * 33 + 26
        if k == "DETAIL SCALE RULES":
            sd = scale_diagram(side, LW, 520); sheet.paste(sd, (PAD, y)); y += 520 + 30
    sx = PAD
    for n, h in P["swatches"]:
        d.rectangle((sx, y, sx + 210, y + 90), fill=hexc(h), outline=(90, 90, 92))
        d.text((sx, y + 98), "%s #%s" % (n, h), font=F(20), fill=DIM); sx += 232
    y += 150
    qt, qv = P["q"]
    qh = (qv.count("\n") + 1) * 33 + 80
    d.rectangle((PAD, y, PAD + LW, y + qh), fill=PANEL)
    d.text((PAD + 20, y + 14), qt, font=F(30, True), fill=AMB)
    d.multiline_text((PAD + 20, y + 58), qv, font=F(25), fill=TXT, spacing=7)
    y += qh
    ry = 230
    for f, cap in P["refs"]:
        im = Image.open(os.path.join(AP, f)).convert("RGB").resize((RW, RH), Image.LANCZOS)
        sheet.paste(im, (RX, ry))
        d.rectangle((RX + 8, ry + 8, RX + 24 + d.textlength("REFERENCE   Codex base + Art pass", font=F(22, True)), ry + 42), fill=(20, 20, 22))
        d.text((RX + 15, ry + 12), "REFERENCE   Codex base + Art pass", font=F(22, True), fill=TXT)
        d.text((RX, ry + RH + 12), "TEACHES: " + cap, font=F(25, True), fill=AMB)
        ry += RH + 100
    H2 = max(y, ry) + 30
    sheet = sheet.crop((0, 0, W, H2))
    os.makedirs(OUTD, exist_ok=True); sheet.save(OUT[side]); print("SHEET", OUT[side], sheet.size, "left column ends", y)
