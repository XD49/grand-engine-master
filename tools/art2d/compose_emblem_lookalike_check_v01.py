# Art, 2026-12-04: EMBLEM G LOOK-ALIKE CHECK v01. Director picked G (the broken ring): "I like it. Please make sure it doesnt resemble anything".
# Offline check by eye only: nothing is uploaded to any site or service. Generic symbol forms are drawn here from simple geometry or typed
# from the Windows symbol font (Segoe UI Symbol). Trademarked game, tech and car logos are NAMED in the notes, never drawn.
# Rows: G at real sizes | closest generic look-alikes side by side with G (rated) | other families checked (text) | small tweaks, drawn.
# A real trademark clearance by a lawyer is still needed before release (the director's call later).
# Run:  python tools/art2d/compose_emblem_lookalike_check_v01.py
import os, math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Emblem G look-alike check v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
SYM = lambda s: ImageFont.truetype("C:/Windows/Fonts/seguisym.ttf", s)
BG, TXT, AMB, DIM, PANEL, BONE, INK = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (42, 42, 45), (216, 210, 196), (20, 20, 20)
RC = {"HIGH": (235, 95, 80), "MED-HIGH": (235, 130, 80), "MED": (242, 178, 38), "LOW-MED": (200, 200, 120), "LOW": (130, 210, 130)}

def rot(pts, k):
    a = k * math.pi / 2; c, s = math.cos(a), math.sin(a); return [(x * c - y * s, x * s + y * c) for x, y in pts]
def bar(w, r0, r1): return [(-w / 2, -r0), (w / 2, -r0), (w / 2, -r1), (-w / 2, -r1)]

def draw(key, S, ink=INK, bg=BONE, ss=4):
    """one mark in an S x S tile (supersampled). keys: G and its tweaks, and the generic reference forms."""
    B = S * ss; im = Image.new("RGB", (B, B), bg); d = ImageDraw.Draw(im); R = B / 2 * 0.92; cx = cy = B / 2
    P = lambda pts: [(cx + x * R, cy + y * R) for x, y in pts]
    W = lambda w: max(1, int(round(w * R)))
    def disc(r, col=ink): d.ellipse((cx - r * R, cy - r * R, cx + r * R, cy + r * R), fill=col)
    def ring(r, w, col=ink): d.ellipse((cx - r * R, cy - r * R, cx + r * R, cy + r * R), outline=col, width=W(w))
    def arcs(r, w, span=42, off=24):
        for k in range(4):
            a0 = -90 + k * 90 + off; d.arc((cx - r * R, cy - r * R, cx + r * R, cy + r * R), a0, a0 + span, fill=ink, width=W(w))
    def line(x0, y0, x1, y1, w): d.line(P([(x0, y0), (x1, y1)]), fill=ink, width=W(w))
    if key == "G":            # the pick, exactly as emblem v01
        arcs(.80, .13); [d.polygon(P(rot(bar(.30, .30, .99), k)), fill=ink) for k in range(4)]; ring(.26, .10); disc(.09)
    elif key == "G1":         # solid hub: no bullseye centre
        arcs(.80, .13); [d.polygon(P(rot(bar(.30, .30, .99), k)), fill=ink) for k in range(4)]; disc(.27)
    elif key == "G2":         # arms stop at the outer edge of the arcs: the outline is a circle, nothing sticks out like reticle ticks
        arcs(.80, .13); [d.polygon(P(rot(bar(.30, .30, .865), k)), fill=ink) for k in range(4)]; ring(.26, .10); disc(.09)
    elif key == "G4":         # G1 + shorter arcs (wide gaps that stay open at 16 px); arms still run out past the arcs
        arcs(.80, .14, span=32, off=29); [d.polygon(P(rot(bar(.30, .30, .99), k)), fill=ink) for k in range(4)]; disc(.27)
    elif key == "reticle":    # a generic telescopic-sight / crosshair reticle
        ring(.80, .05); [line(*xy, .05) for xy in ((0, -.99, 0, -.25), (0, .25, 0, .99), (-.99, 0, -.25, 0), (.25, 0, .99, 0))]; disc(.04)
    elif key == "reticle_thick":   # a game-HUD crosshair: broken ring, thick ticks, centre dot
        arcs(.62, .09, span=50, off=20); [d.polygon(P(rot(bar(.12, .40, .95), k)), fill=ink) for k in range(4)]; disc(.07)
    elif key == "target":     # a generic bullseye target
        ring(.85, .14); ring(.55, .14); disc(.22)
    elif key == "suncross":   # the generic ring-cross (Celtic / sun cross) geometry: our own option A shape
        ring(.74, .13); [d.polygon(P(rot(bar(.30, .18, .99), k)), fill=ink) for k in range(4)]
    elif key == "G16blur":    # G at 16 px, then blown up: does it close up into the ring-cross?
        sm = draw("G", 16, ink, bg, 4); return sm.resize((S, S), Image.NEAREST)
    elif key == "redcross":   # a thick plus (medical / protective emblem form), drawn in ink only
        [d.polygon(P(rot(bar(.36, 0, .80), k)), fill=ink) for k in range(4)]
    elif key == "dpad":       # a generic direction pad
        [d.polygon(P(rot(bar(.36, 0, .92), k)), fill=ink) for k in range(4)]; disc(.15, bg); disc(.10)
    elif key == "crossroads": # the generic crossroads warning sign: a plus inside a triangle
        d.polygon(P([(0, -.95), (.95, .72), (-.95, .72)]), outline=ink, width=W(.09))
        line(0, -.45, 0, .55, .12); line(-.38, .07, .38, .07, .12)
    elif key == "balken":     # a straight-armed thick plus with a light edging (military aircraft-marking form)
        [d.polygon(P(rot(bar(.48, 0, .86), k)), fill=(150, 150, 150)) for k in range(4)]
        [d.polygon(P(rot(bar(.30, 0, .80), k)), fill=ink) for k in range(4)]
    return im.resize((S, S), Image.LANCZOS)

def glyph(ch, S):
    im = Image.new("RGB", (S, S), BONE); d = ImageDraw.Draw(im); f = SYM(int(S * 0.78))
    l, t, r, b = d.textbbox((0, 0), ch, font=f); d.text(((S - (r - l)) / 2 - l, (S - (b - t)) / 2 - t), ch, font=f, fill=INK); return im

PAD, T = 24, 300
COMP = [   # (reference image key or glyph, label, rating, note lines)
 ("reticle_thick", "Game-HUD crosshair (generic)", "MED-HIGH", ["Same layout: a ring broken at 4 points, a thick tick", "in each gap, a dot in the middle. At a glance in a", "shooter-style HUD, G reads as 'aim here'.", "Fix: G1 (solid hub) + G4 (wider gaps)."]),
 ("reticle", "Telescopic sight reticle (generic)", "MED", ["Thin ring, 4 lines to a centre dot. G's thick arms", "and thick arcs pull it away, but the centre ring +", "dot is the sight cue. Fix: G1 (solid hub)."]),
 ("U+2316", "Unicode U+2316 POSITION INDICATOR", "MED-HIGH", ["The closest Unicode sign: circle crossed by 4", "short lines. Same reading as the crosshair.", "Fix: G1 + G4."]),
 ("target", "Bullseye target (generic)", "LOW-MED", ["Only G's hub (ring + dot) matches. A solid hub", "(G1) removes it completely. (A big retail chain's", "logo is a bullseye: named, not drawn.)"]),
 ("suncross", "Ring-cross / sun cross (generic form)", "MED", ["The ring-cross is listed in hate-symbol references", "(e.g. ADL database) when used by extremists; also", "a Christian Celtic cross. G avoids it by the broken", "ring, BUT see the 16 px test: the gaps can close."]),
 ("G16blur", "G at 16 px (real pixels, blown up)", "MED", ["At 16 px the four gaps are 1 px wide and the arcs", "nearly join: it drifts toward the ring-cross.", "Fix: G4's shorter arcs keep the gaps open", "at 16 px, so it never closes into a ring."]),
 ("U+271C", "Unicode U+271C HEAVY OPEN CENTRE CROSS", "LOW-MED", ["Thick plus with an open centre: like G's arms +", "hub without the arcs. Generic sign, no owner.", "The arcs keep G distinct."]),
 ("dpad", "Direction pad (generic)", "LOW-MED", ["G's thick plus + hub hints a game controller.", "Not a risk (generic shape), just a 'gaming' read.", "The arcs and solid hub keep it an engine."]),
 ("redcross", "Thick plus (medical / protective emblem form)", "LOW", ["Protected when it is RED ON WHITE (Red Cross,", "Geneva rules). G is never red-on-white: keep the", "bronze / gold / bone palette. Already a rule."]),
 ("balken", "Thick plus with light edging (military marking form)", "LOW", ["Black straight-armed plus with a light edge is a", "military aircraft marking. G has arcs + hub; just", "never draw G black with a white edge on its own."]),
 ("crossroads", "Crossroads warning road sign", "LOW", ["Plus in a triangle. No triangle, no thin cross:", "no conflict."]),
 ("U+2629", "Unicode U+2629 CROSS OF JERUSALEM", "LOW", ["Crossed bars at the arm ends. G's arms are", "plain square ends. Keep them plain (rule)."]),
]
TEXT_ONLY = [
 "Hate symbols checked by name (reference: ADL hate symbol database, from memory, nothing searched or uploaded): the ring-cross / sun cross (see above, MED at 16 px),",
 "  the 'black sun' (a wheel of hooked rays: LOW, G has no hooks), the hooked cross (LOW only while the arcs NEVER touch the arms: keep the gaps), wolf's hook, runes (no match).",
 "Religious: Celtic cross (as ring-cross), consecration cross, Jerusalem cross, cross pattee / Maltese (flared arms: G's are straight: LOW). Dharma wheel (spokes: G has 4 arms, no rim: LOW).",
 "Medical: red cross (above), the snake staff, the star of life (6 arms: LOW). Military: sight reticles (above), map grid / target reference marks (MED, same as crosshair), roundels (LOW).",
 "Road signs: crossroads, hospital, no-entry, roundabout (3 arrows on a ring: LOW). Unicode: U+2316, U+271B/271C, U+2295, U+2BD0 (square position indicator), U+1F3AF (target emoji).",
 "Logos (named, never drawn): game - shooter HUD crosshairs in general (MED, same as above), a hero-shooter's broken-ring logo (LOW-MED: a broken ring round a different centre shape),",
 "  a science-lab game's segmented-ring logo (LOW: 8 curved blades, no plus); console makers' marks (LOW). Tech: a retail bullseye (hub only), a power-tool brand's ring + armature (LOW).",
 "  Car makers: quartered roundels (LOW for G; our option D was the close one), stars and rings (no match). No logo found that is a THICK PLUS + FOUR SEPARATE ARCS + HUB.",
]
W = 4200
H = 600 + 3 * (T + 170) + 290 + (T + 230) + (T + 150) + 320
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "EMBLEM G LOOK-ALIKE CHECK v01: what the broken ring could be mistaken for, and small fixes", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 100),
    "Director 12-04 picked G: \"I like it. Please make sure it doesnt resemble anything\". This is an OFFLINE check by eye: nothing was uploaded to any site or service. Generic symbol forms are drawn\n"
    "here from simple shapes or typed from the Windows symbol font; trademarked logos are only NAMED in the notes. Ratings: how fast a stranger could mistake G for it, at a glance and at 16 px.\n"
    "This is not a legal search: a real trademark clearance by a lawyer is still needed before release (the director's call later).", font=F(28), fill=TXT, spacing=8)
# G at real sizes
y = 250
d.text((PAD, y), "G AS PICKED (emblem v01)", font=F(30, True), fill=AMB)
x = PAD; y += 46
for S in (170, 64, 32, 16):
    sheet.paste(draw("G", S), (x, y + (170 - S))); d.text((x, y + 178), "%d px" % S, font=F(22), fill=DIM); x += S + 30
for S in (32, 16):
    sheet.paste(draw("G", S).resize((S * 5, S * 5), Image.NEAREST), (x, y + 170 - S * 5 if S * 5 <= 170 else y)); d.text((x, y + 178), "%d px, blown up" % S, font=F(22), fill=DIM); x += S * 5 + 30
y = 600
d.text((PAD, y - 50), "CLOSEST LOOK-ALIKES, SIDE BY SIDE WITH G (most risky first)", font=F(32, True), fill=AMB)
cw = (W - PAD) // 4
for i, (ref, lab, rating, note) in enumerate(COMP):
    col, row = i % 4, i // 4
    x0 = PAD + col * cw; y0 = y + row * (T + 170)
    if row >= 3: break
    sheet.paste(draw("G", T // 2), (x0, y0 + 40));
    ri = glyph(chr(int(ref[2:], 16)), T // 2) if ref.startswith("U+") else draw(ref, T // 2)
    sheet.paste(ri, (x0 + T // 2 + 16, y0 + 40))
    d.text((x0, y0), lab, font=F(22, True), fill=TXT)
    d.text((x0 + T + 40, y0 + 40), rating, font=F(30, True), fill=RC[rating])
    d.multiline_text((x0, y0 + 40 + T // 2 + 10), "\n".join(note), font=F(20), fill=DIM, spacing=5)
y = y + 3 * (T + 170)
d.text((PAD, y), "OTHER FAMILIES CHECKED (no closer match found)", font=F(30, True), fill=AMB)
d.multiline_text((PAD, y + 46), "\n".join(TEXT_ONLY), font=F(22), fill=TXT, spacing=7)
y += 290
d.text((PAD, y), "SMALL TWEAKS (same idea, same arms, same arcs): each shown big, at 32 px and at 16 px blown up, next to the game-HUD crosshair", font=F(30, True), fill=AMB)
TW = [("G", "G as picked", "Crosshair MED-HIGH. 16 px: the gaps close, ring-cross MED."),
      ("G1", "G1  SOLID HUB", "No bullseye centre: the sight / target cue is gone. Crosshair -> MED."),
      ("G2", "G2  ARMS STOP AT THE RING   REJECTED", "Kills the reticle lines, BUT a cross inside a ring IS the sun-cross form (also on hate lists). Trades one risk for a worse one."),
      ("G4", "G4  G1 + SHORTER ARCS, WIDE GAPS  (ART PICK)", "Plus + four separate curved pieces + solid hub. Gaps stay open at 16 px. Crosshair LOW-MED, ring-cross LOW-MED.")]
y += 50
for i, (k, lab, note) in enumerate(TW):
    x0 = PAD + i * cw
    d.text((x0, y), lab, font=F(24, True), fill=(130, 210, 130) if k == "G4" else ((235, 95, 80) if k == "G2" else TXT))
    sheet.paste(draw(k, T // 2 + 40), (x0, y + 40))
    sheet.paste(draw(k, 32), (x0 + T // 2 + 60, y + 40)); d.text((x0 + T // 2 + 60, y + 76), "32 px", font=F(18), fill=DIM)
    sheet.paste(draw(k, 16).resize((80, 80), Image.NEAREST), (x0 + T // 2 + 60, y + 110)); d.text((x0 + T // 2 + 60, y + 194), "16 px x5", font=F(18), fill=DIM)
    sheet.paste(draw("reticle_thick", 80), (x0 + T // 2 + 160, y + 40)); d.text((x0 + T // 2 + 160, y + 124), "crosshair", font=F(18), fill=DIM)
    d.multiline_text((x0, y + T // 2 + 120), note.replace(". ", ".\n").replace(", BUT", ",\nBUT"), font=F(20), fill=DIM, spacing=5)
y += T + 230
# the lit progress check on G3 and the bronze/stone look (palette only, no new AI)
d.text((PAD, y), "G4 IN USE: the Turn meter (0-4 arms lit) and the brand colours, to check nothing breaks", font=F(30, True), fill=AMB)
x = PAD; y += 50
GOLD, UNLIT, BRONZE = (214, 160, 72), (74, 62, 52), (59, 44, 32)
for n in range(5):
    im = draw("G4", 160, ink=UNLIT, bg=(24, 24, 26))
    if n:   # light n arms: redraw them gold
        B = 160 * 4; big = Image.new("RGB", (B, B), (24, 24, 26)); dd = ImageDraw.Draw(big); R = B / 2 * 0.92; c = B / 2
        for k in range(4):
            a0 = -90 + k * 90 + 29; dd.arc((c - .80 * R, c - .80 * R, c + .80 * R, c + .80 * R), a0, a0 + 32, fill=UNLIT, width=int(.14 * R))
        for k in range(4):
            dd.polygon([(c + px * R, c + py * R) for px, py in rot(bar(.30, .30, .99), k)], fill=GOLD if k < n else UNLIT)
        dd.ellipse((c - .27 * R, c - .27 * R, c + .27 * R, c + .27 * R), fill=UNLIT); im = big.resize((160, 160), Image.LANCZOS)
    sheet.paste(im, (x, y)); d.text((x + 70, y + 166), str(n), font=F(26, True), fill=GOLD if n else DIM); x += 190
for ink, bg, lab in ((BONE, BRONZE, "bone on bronze"), (GOLD, (24, 24, 26), "gold on dark"), (INK, BONE, "ink on bone")):
    sheet.paste(draw("G4", 160, ink=ink, bg=bg), (x + 40, y)); d.text((x + 40, y + 166), lab, font=F(20), fill=DIM); x += 220
READ = ("READ: no logo or sign was found that is G's exact build (thick straight plus + four separate arcs + hub). The real risk is the CROSSHAIR / gun-sight read (ring broken at four points,\n"
        "a dot in the middle), and at 16 px, where the gaps close, the ring-cross. ART PICK: G4 = solid hub + shorter arcs with wide gaps. Same idea, no sight centre, never closes into a ring.\n"
        "Rejected: pulling the arms inside the ring (G2), which is the sun-cross form. Keep the rules: "
        "straight square-ended arms, arcs never touch the arms, never red-on-white, never thin lines. Before release: a lawyer's trademark clearance (director's call). Art, 2026-12-04.")
d.multiline_text((PAD, H - 180), READ, font=F(26), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
