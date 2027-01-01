# MASK-1b gate picture (phone, 1080 wide): the director's three reference shapes made our own, side by side,
# each with its reference small beside it (shape + coverage only; the reference pictures stay on disk, never in git).
# Run: python -I phone_mask1b.py <work dir> <ref dir>
import sys
from PIL import Image, ImageDraw, ImageFont
W, RD = sys.argv[1], sys.argv[2]; R = W + "/r"
def font(s):
    for f in ("C:/Windows/Fonts/segoeui.ttf", "C:/Windows/Fonts/arial.ttf"):
        try: return ImageFont.truetype(f, s)
        except OSError: pass
    return ImageFont.load_default()
F1, F2, F3, F4 = font(44), font(30), font(26), font(21)
BG = (24, 25, 27); TX = (232, 232, 228); DIM = (170, 172, 168); RED = (240, 120, 100); GRN = (150, 220, 150)
def wrap(s, f, w):
    out, cur = [], ""
    for wd in s.split(" "):
        t = (cur + " " + wd).strip()
        if f.getlength(t) > w and cur: out.append(cur); cur = wd
        else: cur = t
    return out + [cur]
def text_block(lines, w=1080, pad=28):
    h = pad + sum((f.size + 12) * len(wrap(s, f, w - 2 * pad)) for f, c, s in lines)
    im = Image.new("RGB", (w, h + pad), BG); d = ImageDraw.Draw(im); y = pad
    for f, c, s in lines:
        for ln in wrap(s, f, w - 2 * pad): d.text((pad, y), ln, font=f, fill=c); y += f.size + 12
    return im
COL = 360
def fit(im, w, h):
    s = min(w / im.width, h / im.height); return im.resize((int(im.width * s), int(im.height * s)))
def tile(name, crop, h=360):
    if "game" in name: crop = (760, 300, 1160, 800)
    im = Image.open(f"{R}/{name}.png").convert("RGB").crop(crop); return fit(im, COL - 6, h)
def row(names, label, crop, h=360):
    ims = [tile(n, crop, h) for n in names]; H = max(i.height for i in ims) + 44
    im = Image.new("RGB", (1080, H), BG); d = ImageDraw.Draw(im); d.text((14, 6), label, font=F3, fill=DIM)
    for i, t in enumerate(ims): im.paste(t, (i * COL + 3 + (COL - 6 - t.width) // 2, 40))
    return im
# references: the head region of each (display coords x1.086 = original px)
REFS = [("ref1_full_hood_goggles.jpg", (250, 280, 980, 1000)), ("ref2_metal_dome_fins.jpg", (110, 380, 1240, 1500)), ("ref3_black_half_shell.jpg", (300, 500, 800, 1240))]
parts = [text_block([(F1, TX, "MASK-1 (changed): his three shapes, made ours"),
    (F2, DIM, "Same body, head x0.92, approved collar untouched. Bare skin = stock face 5 at 256, PS2 smooth. Option 2 has NO fins (director)."),
    (F2, RED, "WEAK POINTS FIRST"),
    (F3, RED, "All: no normal map yet; each texture is one 256 set (colour, tint mask, roughness, metal)."),
    (F3, RED, "1: the hood edge under the jaw is ragged where it meets the collar. The cheeks still read a little skull-like. The breathing panel reads as a flat dark plate (its ribs do not show). The tear is too small to read."),
    (F3, RED, "1: from behind at game distance, pale reads as a white bald head and suit tint melts into the suit."),
    (F3, RED, "2: up close the steel reads cast more than hammered. The weld bead front to back barely shows. Without fins the back view is a plain dome."),
    (F3, RED, "3: the shell bulges over the nose line. The perforated eye band is too dark to read. From behind, black shell + dark cap read as black hair."),
    (F3, GRN, "Head turned 60 degrees + nod: no gap at the collar on all three (each cover copies the neck's bone weights).")])]
hdr = Image.new("RGB", (1080, 250), BG); d = ImageDraw.Draw(hdr)
for i, ((fn, cr), (t, s)) in enumerate(zip(REFS, (("1 FULL COVER", "668 tris | no skin"), ("2 STEEL DOME", "360 tris | no fins"), ("3 BROW SHELL", "540 tris | shell + cap")))):
    ref = fit(Image.open(f"{RD}/{fn}").convert("RGB").crop(cr), 130, 170); hdr.paste(ref, (i * COL + 12, 64))
    d.text((i * COL + 12, 8), t, font=F2, fill=TX); d.text((i * COL + 152, 70), "his ref", font=F4, fill=DIM); d.text((i * COL + 152, 100), s.split(" | ")[0], font=F4, fill=TX); d.text((i * COL + 152, 130), s.split(" | ")[1], font=F4, fill=DIM)
parts.append(hdr)
CL = (40, 20, 600, 600); GC = (760, 300, 1160, 800)
parts.append(row(["1p_f", "2_f", "3_f"], "CLOSE FRONT", CL))
parts.append(row(["1p_q", "2_q", "3_q"], "3/4 FRONT", CL))
parts.append(row(["1p_s", "2_s", "3_s"], "SIDE", CL))
parts.append(row(["1p_game_b", "2_game_b", "3_game_b"], "FROM BEHIND, GAME DISTANCE (white day, fog)", GC, 420))
parts.append(row(["1p_game_bq", "2_game_bq", "3_game_bq"], "3/4 BEHIND, GAME DISTANCE", GC, 420))
parts.append(row(["1p_b", "2_b", "3_b"], "BACK, CLOSE", CL))
parts.append(row(["1p_turn", "2_turn", "3_turn"], "HEAD TURNED 60 + NOD (collar check)", CL))
parts.append(row(["1t_f", "1t_q", "1t_game_b"], "OPTION 1 IN THE SUIT TINT (front, 3/4, behind at game distance)", CL))
parts.append(text_block([(F2, GRN, "MY PICK: 2, the steel dome."),
    (F3, TX, "From behind at game distance it is the only one that reads as a piece of kit, not a bald head or black hair."),
    (F3, TX, "The hard edge hides the eyes for good while the nose, mouth and jaw keep him human: mystery without a blank face."),
    (F3, TX, "Forged, frosted steel is our world, and at 360 tris it is the cheapest of the three."),
    (F3, TX, "Fixes: stronger hammer marks and the weld bead, and one raised band or rivet line for the back view now the fins are gone."),
    (F3, DIM, "Second: 1 pale. It is the most unsettling and fits 'no skin at all', but from behind it is a white egg."),
    (F3, DIM, "3: I chose a close knit cap for the back of the head over a short crop painted on skin: a crop on this bald mesh reads painted at 256."),
    (F3, DIM, "Files: art-out/body-own-1/mask1b (Mask1b_options.blend, tex/, r/). Scripts: tools/art/mask_1 (make_mask1b, render_mask1b, phone_mask1b).")]))
H = sum(p.height for p in parts); out = Image.new("RGB", (1080, H), BG); y = 0
for p in parts: out.paste(p, (0, y)); y += p.height
out.save(W + "/MASK1b_gate_phone.jpg", quality=90); print("saved", out.size)
