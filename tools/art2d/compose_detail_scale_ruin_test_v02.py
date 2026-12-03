# Art, 2026-12-03: DETAIL SCALE AND RUIN TEST v02. Adds the director's CARVING RULE (L37): the chisel line stays human and fixed,
# only the carving size changes (1 m, 5 m, a 12 m Run wall). The 3 detail scales from v01 stay beside it (same ruin: collapsed + patched)
# so the director can compare the rule with the other options. The pyramid volume is free (D10), so the ruin may break the steps.
# Run after the Art pass:  python tools/art2d/compose_detail_scale_ruin_test_v02.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
AP = os.path.join(ROOT, "reports", "art", "codex", "design_language")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Detail scale and ruin test v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
ROWS = [
 ("THE NEW TEST: CARVING SIZE, with the chisel line FIXED at human size (L37). Ruin: collapsed + patched. 2 m courses.",
  [("codex_carving_k1_artpass_v01.png", "K1  SMALL: 1 m carvings"), ("codex_carving_k2_artpass_v01.png", "K2  LARGE: one 5 m Turn per face"),
   ("codex_carving_k3_artpass_v01.png", "K3  GIANT: a 12 m Run wall (PROPOSED)")]),
 ("FOR COMPARISON (from v01): the 3 DETAIL SCALES, same ruin (collapsed + patched).",
  [("codex_corner_s1_patched_artpass_v01.png", "S1  COARSE: the v01 toy scale"), ("codex_corner_s2_patched_artpass_v01.png", "S2  THE RULE (v01 pick)"),
   ("codex_corner_s3_patched_artpass_v01.png", "S3  MONUMENTAL")]),
 ("THE BASE and THE LOCK MAP: blue = free to reshape (pyramid volume, D10); orange = locked.",
  [(os.path.join(RD, "ART_EngineCorner_corner_v01.png"), "Grey box v07, towers 19.5 m (Eevee)"), (os.path.join(RD, "ART_EngineLockMap_corner_v01.png"), "Lock map, corner (Eevee)"),
   (os.path.join(RD, "ART_EngineLockMap_far_v01.png"), "Lock map, 110 m front (Eevee)")]),
]
NOTE = {"K1": "Calm, but 1 m marks barely read at engine size",
        "K2": "Drift: a big Turn on EVERY block = wallpaper, not a mural",
        "K3": "ART PICK: one giant Run wall on one face, fine hand cuts",
        "S1": "Toy (v01): 30 cm bolt heads", "S2": "v01 pick: courses + patched ruin", "S3": "Calm, almost blank close up"}
PAD, CW, CH, HEAD = 24, 1100, 733, 250
W = PAD + 3 * (CW + PAD)
H = HEAD + len(ROWS) * (44 + CH + PAD) + 190
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "DETAIL SCALE AND RUIN TEST v02: the carving rule on one corner of the engine   (Codex base + Art pass)", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 96),
    "Director 12-03: \"we can have big stone carving.. but the detail must stay human size.. the line thickness of the carving is consistent.. as if humans actually made this giant stone carving mural\".\n"
    "So the new row keeps ONE chisel line (about 4 cm, a finger deep) and changes only how big the carving is. The v01 detail scales stay below for comparison.\n"
    "The stepped pyramid volume is now free (D10): the ruin may break and shift the steps. Locked parts (orange in the lock map) keep their shape. Mural content: GM's Run walls, PROPOSED.", font=F(27), fill=TXT, spacing=8)
y = HEAD
for title, tiles in ROWS:
    d.text((PAD, y), title, font=F(30, True), fill=AMB)
    for i, (f, lab) in enumerate(tiles):
        x = PAD + i * (CW + PAD)
        im = Image.open(f if os.path.isabs(f) else os.path.join(AP, f)).convert("RGB")
        s = min(CW / im.width, CH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
        d.rectangle((x, y + 44, x + CW - 1, y + 44 + CH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (CW - im.width) // 2, y + 44 + (CH - im.height) // 2))
        t = lab + ("" if os.path.isabs(f) else "   Codex base + Art pass")
        tw = d.textlength(t, font=F(24, True)); d.rectangle((x + 8, y + 52, x + 22 + tw, y + 88), fill=(20, 20, 22)); d.text((x + 15, y + 56), t, font=F(24, True), fill=TXT)
        n = NOTE.get(lab[:2])
        if n:
            nw = d.textlength(n, font=F(22, True)); d.rectangle((x + 8, y + 44 + CH - 44, x + 22 + nw, y + 44 + CH - 8), fill=(20, 20, 22))
            d.text((x + 15, y + 44 + CH - 40), n, font=F(22, True), fill=AMB)
    y += 44 + CH + PAD
READ = ("READ: with the chisel line fixed, carving SIZE is free and only the giant size reads as 'humans made this': K3's 12 m Run wall is one rosette from far and thousands of hand cuts up close.\n"
        "K2 shows the risk: when a big mark repeats on every block it turns into wallpaper and the engine looks printed. Rule of thumb: ONE giant carving per face, the rest plain dressed stone.\n"
        "ART PICK: K3 (one giant Run wall per main face) + S2 courses and the COLLAPSED + PATCHED ruin from v01. K1 is the default for small parts (doors, plinths). Codex redraws the steps freely;\n"
        "the steps are free now (D10), the towers, flywheels and stairs are not (orange). Mural content is GM's PROPOSED Run walls. Codex base + Art pass (texel 2 px), Art, 2026-12-03. Prompts CV_* in the Art source log.")
d.multiline_text((PAD, H - 175), READ, font=F(25), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
