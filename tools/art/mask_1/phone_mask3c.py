# MASK-3c gate picture (phone, 1080 wide): goggle size ladder S / M / L (Lead's fractions of head width), same balaclava,
# front + 3/4 close and behind at game distance per size. Ref 4 shown small for the idea only (phone frame cropped, never in git).
# Run: python -I phone_mask3c.py <work dir> <ref dir>
import sys
from PIL import Image, ImageDraw
_src = open(__file__.replace("phone_mask3c.py", "phone_mask1b.py"), encoding="utf8").read()
exec(_src.split("# references:")[0])
SIZES = [("S", ".24", ".24", ".36", ".12", "near real snow / welding goggles"), ("M", ".28", ".28", ".42", ".11", "middle"), ("L", ".32", ".33", ".48", ".10", "upper end")]
MEAS = {"S": (".24", ".24", ".36", ".12"), "M": (".28", ".28", ".42", ".11"), "L": (".31", ".34", ".48", ".10")}
parts = [text_block([(F1, TX, "MASK-3c: goggle size ladder S / M / L"),
    (F2, DIM, "Director on MASK-3: \"Too big. Alot smaller\". Same balaclava, same finish as MASK-3b (wrap, rim sunk in a thick band, dark frosted glass, smooth crown); only the size changes."),
    (F2, RED, "WEAK POINTS FIRST"),
    (F3, RED, "S: with the band still running to the temples, the small lenses read like two portholes in a wide dark blindfold; the band dominates the face."),
    (F3, RED, "From behind at game distance the three sizes look the same: only the band and strap show. The size choice is a face-and-3/4 choice."),
    (F3, RED, "Smaller lenses give the glass even fewer texture pixels: the rime ring is coarse on S."),
    (F3, RED, "Close views are cut at the crown so the goggles stay large in the frame."),
    (F3, GRN, "Each size is its own 404-tri goggles object on the head bone; balaclava 552. The two parts, ids and colour inputs are as built.")])]
hdr = Image.new("RGB", (1080, 230), BG); d = ImageDraw.Draw(hdr)
ref = fit(Image.open(f"{RD}/ref4_knit_balaclava_goggle_band.jpg").convert("RGB").crop((260, 510, 1045, 1925)), 110, 200); hdr.paste(ref, (14, 14))
d.text((140, 14), "Ref 4 now gives only the idea: one padded band, two lenses, studs.", font=F4, fill=DIM)
d.text((140, 50), "Fractions of head width (silhouette at lens height), measured on the model:", font=F4, fill=TX)
d.text((140, 84), "size    lens w    lens h    band h    gap", font=F4, fill=DIM)
for i, (nm, *_r) in enumerate(SIZES):
    m = MEAS[nm]; d.text((140, 116 + i * 32), f"{nm}         {m[0]}        {m[1]}        {m[2]}       {m[3]}", font=F4, fill=TX)
d.text((620, 116), "asked: S .24/.24/.36/.12", font=F4, fill=DIM); d.text((620, 148), "M .28/.28/.42/.11", font=F4, fill=DIM); d.text((620, 180), "L .32/.33/.48/.10", font=F4, fill=DIM)
parts.append(hdr)
COLW = 360; CL = (40, 20, 600, 600); GC = (760, 300, 1160, 800)
def col(nm, lw, lh, bh, gp, note):
    c = Image.new("RGB", (COLW, 1560), BG); dd = ImageDraw.Draw(c)
    dd.text((10, 6), f"{nm}", font=F1, fill=TX); dd.text((60, 14), f"lens {lw} x {lh}", font=F3, fill=TX)
    dd.text((10, 60), f"band {bh}  gap {gp}", font=F3, fill=TX); dd.text((10, 94), note, font=F4, fill=DIM)
    y = 130
    for n, cr, h in ((f"{nm}_ff", CL, 340), (f"{nm}_gq", CL, 340), (f"{nm}_game_b", GC, 360), (f"{nm}_game_bq", GC, 360)):
        im = fit(Image.open(f"{R}/{n}.png").convert("RGB").crop(cr), COLW - 8, h); c.paste(im, (4 + (COLW - 8 - im.width) // 2, y)); y += im.height + 6
    return c.crop((0, 0, COLW, y))
cols = [col(*s) for s in SIZES]; H = max(c.height for c in cols)
row = Image.new("RGB", (1080, H + 40), BG); dr = ImageDraw.Draw(row); dr.text((14, 6), "front | 3/4 | behind at game distance | 3/4 behind (white day)", font=F3, fill=DIM)
for i, c in enumerate(cols): row.paste(c, (i * COLW, 40))
parts.append(row)
parts.append(text_block([(F2, GRN, "MY PICK: M."),
    (F3, TX, "M reads as goggles on a head at both distances; S turns the band into a blindfold, L starts to swallow the face again."),
    (F3, TX, "If he likes S, I would narrow the band at the temples for it so the lenses lead, not the band (needs your OK: it changes the band rule)."),
    (F3, DIM, "Balaclava PL_Balaclava_01 (HEAD.BALACLAVA.KNIT_01, BalaclavaTint) and goggles EYES.GOGGLES.BAND_01 unchanged; the picked size becomes PL_Goggles_01.")]))
out = Image.new("RGB", (1080, sum(p.height for p in parts)), BG); y = 0
for p in parts: out.paste(p, (0, y)); y += p.height
out.save(W + "/MASK3c_gate_phone.jpg", quality=88); print("SAVED", W + "/MASK3c_gate_phone.jpg", out.size)
