# Art, 2026-12-03: CARVING STYLE STUDY v01. How Ancient carving looks, before GM's content arrives.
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
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Carving style study v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95)
# key, file, title, crop centre (x, y as a fraction of the image), notes (lines)
ROWS = [
 ("R0", "codex_carving_runwall_artpass_v01.png", "R0  CONTROL: the Run wall as it is now (sparse rings on plain stone)", (0.30, 0.62), ["Calm and readable: one idea, lots of plain stone.", "Too sparse to carry a whole civilization's story.", "Keep it as the Run wall KIND (a god's heartbeat);", "it is one of GM's four kinds, not the whole style."]),
 ("D1", "codex_cstyle_d1_artpass_v01.png", "D1  GLYPH BLOCKS (density and framing in the spirit of Mesoamerican relief)", (0.5, 0.72), ["Dense, 'book of stone': the strongest 'old script'.", "Reads as text: perfect for service plates and", "the codex 'unread -> read' moment.", "From far: a grey texture, no single shape.", "RISK: a stepped-cross block reads close to a real", "Andean sign; drop stepped crosses from the set.", "Drift: a few blocks repeat (Codex)."]),
 ("D2", "codex_cstyle_d2_artpass_v01.png", "D2  REGISTERS (long bands read left to right, in the spirit of Assyrian relief)", (0.5, 0.72), ["Calm, orderly, reads left to right like a scroll.", "Good for 'how-to' sequences and tally fields.", "Weakest from far: just stripes.", "Marks are spaced out; could be denser.", "Low risk: only our own marks."]),
 ("D3", "codex_cstyle_d3_artpass_v01.png", "D3  DEEP ALL-OVER RELIEF (covered edge to edge, in the spirit of Khmer relief)", (0.5, 0.72), ["The richest 'ancient wonder' read; huge depth.", "Rings inside rings: the engine itself as a carving.", "From far: big circles still read.", "RISK: so many arcs it can read as gears or a", "circuit board (sci-fi); needs more hand wear.", "Hard to read as a clue: no clear order."]),
 ("D4", "codex_cstyle_d4_artpass_v01.png", "D4  FRAMED HYBRID, figures A: people as notches (GM's pick)", (0.5, 0.72), ["ART PICK. One giant ring (a Run wall) in a stepped", "frame of glyph blocks, notch rows below.", "From far: ONE ring in a square = the circle+plus.", "Up close: hand-cut ticks, a frame you can read.", "Takes D1's density for the frame and D3's depth", "for big hero walls. Fits all four carving kinds.", "People as notch rows: spooky, very 'other'."]),
 ("D4B", "codex_cstyle_d4b_artpass_v01.png", "D4-B  FRAMED HYBRID, figures B: simple stylised figures   NEEDS FIGURES (director to decide)", (0.5, 0.78), ["Figures tell the story much faster (tenders at work).", "But it reads Egyptian/Assyrian, less 'ours'.", "RISK: spoked wheels read close to a religious", "wheel sign; use the Turn (4 spokes) instead.", "Faceless, strict profile, same chisel line.", "If B or C: figures only in the low bands,", "never in the rings."]),
 ("PL", "codex_cstyle_plan_artpass_v01.png", "THE GREAT PLAN (floor, GM PROPOSED) in the hybrid style: frost hides the outer rings", (0.62, 0.52), ["GM's Great Plan, PROPOSED: the Turn at the centre,", "four arms to four doors, rings, notch fields.", "Reads at once from above; a huge game moment.", "RISK: arms running PAST the ring to the doors =", "the sun-cross shape (same as emblem A). Fix: keep", "the doors INSIDE the outer ring (emblem G logic).", "Drift: frost should hide the outer rings more."]),
]
READ = ("READ: all five directions use only our marks and keep one human chisel line. The dense ones (D1 glyph blocks, D3 deep relief) give the 'like Mayan' richness; the calm ones (R0, D2) read best as one idea.\n"
        "ART PICK: D4 FRAMED HYBRID, figures A. One giant ring in a stepped frame reads as the circle+plus from 110 m, and up close as thousands of hand cuts in a readable order. Use D1's density\n"
        "for service plates and frames, D3's depth only on hero walls, D2's bands for how-to sequences and tally fields. Figures: A (notches) keeps the Ancients strange; B tells it faster but reads borrowed.\n"
        "Watch: no stepped crosses (D1), no spoked wheels (D4-B), and the Great Plan's doors stay inside its outer ring (sun-cross risk). Content is PLACEHOLDER until GM's carvings. Prompts CS_* in the Art source log.")
PAD, TW, TH, NW, HEAD = 24, 960, 640, 760, 300
W = PAD + 3 * (TW + PAD) + NW + PAD
H = HEAD + len(ROWS) * (48 + TH + PAD) + 260
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "CARVING STYLE STUDY v01: how Ancient carving looks   (Codex base + Art pass; content is PLACEHOLDER)", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 96),
    "Director 12-03: the carvings are the game's main storytelling, and must \"look like ancient carving, like Mayan or something\". GM writes what they say (story arc v01, PROPOSED); "
    "this sheet is only HOW they look.\n"
    "\"Like Mayan\" = density and framing only. Every mark here is our own: circles, quartered circles, plus signs, rings, tick rings, notch rows, stepped frames. No real glyph, no real monument.\n"
    "The signed chisel line (L37) holds in every style: one hand cut, about 4 cm, at every size. Columns: the giant wall with a 1.8 m person | close up (crop) | from 110 m.\n"
    "GM's four carving kinds: service plates (small, by each machine), seal-door rings, Run walls, the Great Plan (floor). The figures rule is OPEN: A notches (GM pick), B simple figures, C one late wall.",
    font=F(27), fill=TXT, spacing=8)

def tile(im, x, y, label=None):
    s = min(TW / im.width, TH / im.height); im = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 8, y + 8, x + 20 + tw, y + 40), fill=(20, 20, 22)); d.text((x + 14, y + 11), label, font=F(22, True), fill=TXT)

y = HEAD
for key, f, title, (cx, cy), notes in ROWS:
    p = os.path.join(AP, f)
    col = RED if key == "D4B" else AMB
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
    d.text((x2 + 14, y + 56), "From 110 m (true size, then 3x)" if key != "PL" else "Far (true size at 5.5x distance, then 3x)", font=F(22, True), fill=TXT)
    nx = PAD + 3 * (TW + PAD)
    d.multiline_text((nx, y + 56), "\n".join(notes), font=F(24), fill=TXT, spacing=8)
    y += 48 + TH + PAD
d.multiline_text((PAD, H - 245), READ, font=F(26), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
