# Art, 2026-12-04: CARVING STYLE STUDY v02 (figures in every direction, director 12-04; faceless figures SIGNED L38). How Ancient carving looks, before GM's content arrives.
# Director 12-03: carvings are the main storytelling; "it needs to look like ancient carving, like Mayan or something".
# 4 style directions (in the SPIRIT of dense relief traditions: density and framing only, never a real glyph or monument)
# + the current Run wall as the control, + figure options A (notches, GM pick) vs B (simple figures) side by side,
# + the Great Plan floor in the hybrid style. All content is neutral PLACEHOLDER marks. The signed chisel-line rule (L37) holds.
# Each row: the giant wall with a 1.8 m person | close up (crop of the same image) | how it reads from 110 m (downscaled by 20/110).
# Run after the Art pass:  python tools/art2d/compose_carving_style_study_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
AP = os.path.join(ROOT, "reports", "art", "codex", "design_language")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Carving style study v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95)
# key, file, title, crop centre (x, y as a fraction of the image), notes (lines)
ROWS = [
 ("D1", "codex_cstyle2_d1_artpass_v01.png", "D1  GLYPH BLOCKS + figures   scene: TENDING (1st wall)", (0.5, 0.5), ["Each block: a ring and two figures tending it.", "Reads as a 'book of stone' of daily work.", "Figures stay tiny, all one size, in profile.", "From far: a grey grid; no single shape.", "Drift: every block is the same (Codex); the real", "set needs many different blocks (GM content).", "Best for service plates, not hero walls."]),
 ("D2", "codex_cstyle2_d2_artpass_v01.png", "D2  REGISTERS + figures   scene: THE CITY (2nd wall)", (0.5, 0.6), ["Long bands, read left to right like a scroll.", "Figures in rows carry stones and fire between", "the rings: the city at work.", "Best for sequences: how-to, the city growing.", "Weakest from far: stripes.", "Drift: every band repeats (Codex); real bands", "would each tell the next step."]),
 ("D3", "codex_cstyle2_d3_artpass_v01.png", "D3  DEEP ALL-OVER RELIEF + figures   scene: THE PUSH (arms raised under a tightening ring)", (0.3, 0.6), ["The richest 'ancient wonder' read.", "Hundreds of figures, arms raised, fill the wall", "under one huge tightening ring: the push.", "Strongest mood of the five; from far the figures", "become a texture and the ring reads alone.", "Hard to read as an exact clue.", "Use only on hero walls."]),
 ("D4", "codex_cstyle2_d4_artpass_v01.png", "D4  FRAMED HYBRID + figures   scene: THE BURNOUT (ART PICK)", (0.5, 0.45), ["ART PICK (kept from v01). One giant ring in a", "glyph-block frame; figures in the ring bands and", "in the low registers. The crack runs through the", "ring = the Burnout. From far: ONE ring in a square.", "Up close: a story told by tiny workers.", "Fits all four carving kinds."]),
 ("LAST", "codex_cstyle2_last_artpass_v01.png", "THE LAST WALL (framed hybrid): one figure alone at a lever, a bronze chisel in the last notch", (0.5, 0.75), ["GM's last wall: the whole city at work above,", "and below, in a big empty stepped panel, ONE", "figure alone at a lever (the Master's own pose).", "The emptiness is the message.", "A real bronze chisel left in the last notch", "(top right of the ring).", "RISK: the stepped panel is near a stepped-cross", "outline; keep it plain, never a cross."]),
]
READ = ("READ: every direction now carries faceless figures (L38, SIGNED): profile, a plain circle head, one hand-span size, always at work, cut with the same 4 cm chisel line. No letters, no real glyphs.\n"
        "Scenes follow GM's mural order (PROPOSED, D13): tending, the city, the push, the Burnout, the last wall. ART PICK stays D4 FRAMED HYBRID: one ring in a frame from 110 m, a worker story up close.\n"
        "Use D1 blocks for service plates, D2 bands for the city and how-to sequences, D3 depth only on hero walls (the push). The last wall's empty panel with one figure is the strongest single image.\n"
        "Watch: no stepped crosses, no spoked wheels, the Great Plan's doors stay inside its outer ring. Codex drift: repeated blocks and figure sizes vary a little (fix in the real carving). Prompts CS2_* in the source log.")
PAD, TW, TH, NW, HEAD = 24, 960, 640, 760, 300
W = PAD + 3 * (TW + PAD) + NW + PAD
H = HEAD + len(ROWS) * (48 + TH + PAD) + 260
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "CARVING STYLE STUDY v02: every direction with figures   (Codex base + Art pass; mural order PROPOSED)", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 96),
    "Director 12-04: \"we have to add human or people figures into the mural too; only dots don't answer that.\" Faceless figures: SIGNED (locks v07, L38). The emblem stays a pure shape.\n"
    "GM's figure rules (look brief v03 rule 7): whole figures in strict profile, faceless, a plain circle for a head, always the same hand-span size, always at work. No letters, no real glyphs.\n"
    "Each direction shows one scene of GM's mural order (PROPOSED): tending, the city, the push, the Burnout, the last wall. One human chisel line (L37), about 4 cm, everywhere.\n"
    "Columns: the giant wall with a 1.8 m person | close up (crop) | from 110 m. v01 (no figures) is kept as a version.",
    font=F(27), fill=TXT, spacing=8)

def tile(im, x, y, label=None):
    s = min(TW / im.width, TH / im.height); im = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 8, y + 8, x + 20 + tw, y + 40), fill=(20, 20, 22)); d.text((x + 14, y + 11), label, font=F(22, True), fill=TXT)

y = HEAD
for key, f, title, (cx, cy), notes in ROWS:
    p = os.path.join(AP, f)
    col = AMB
    d.text((PAD, y), title, font=F(30, True), fill=col)
    if not os.path.exists(p):
        d.text((PAD, y + 60), "MISSING: " + f, font=F(28, True), fill=RED); y += 48 + TH + PAD; continue
    im = Image.open(p).convert("RGB")
    tile(im, PAD, y + 48, "Giant wall, 1.8 m person   Codex base + Art pass")
    cw, ch = im.width // 3, im.height // 3
    x0 = min(max(0, int(cx * im.width - cw / 2)), im.width - cw); y0 = min(max(0, int(cy * im.height - ch / 2)), im.height - ch)
    tile(im.crop((x0, y0, x0 + cw, y0 + ch)), PAD + TW + PAD, y + 48, "Close up (3x crop of the same image)")
    far = im.resize((max(1, int(im.width * 20 / 110)), max(1, int(im.height * 20 / 110))), Image.LANCZOS)
    x2 = PAD + 2 * (TW + PAD); d.rectangle((x2, y + 48, x2 + TW - 1, y + 48 + TH - 1), fill=(24, 24, 26))
    sheet.paste(far, (x2 + 20, y + 48 + 60))
    big = far.resize((far.width * 3, far.height * 3), Image.NEAREST)
    big = big.crop((0, 0, min(big.width, TW - 340), min(big.height, TH - 70)))
    sheet.paste(big, (x2 + TW - big.width - 16, y + 48 + 60))
    d.text((x2 + 14, y + 56), "From 110 m (true size, then 3x)" , font=F(22, True), fill=TXT)
    nx = PAD + 3 * (TW + PAD)
    d.multiline_text((nx, y + 56), "\n".join(notes), font=F(24), fill=TXT, spacing=8)
    y += 48 + TH + PAD
d.multiline_text((PAD, H - 245), READ, font=F(26), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
