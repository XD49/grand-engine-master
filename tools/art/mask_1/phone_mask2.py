# MASK-2 gate picture (phone, 1080 wide): knit balaclava with goggle band (director's ref 4, shape + coverage only, made ours)
# and the three collar joins as their own rows. The reference stays on disk, never in git; shown small, phone frame cropped away.
# Run: python -I phone_mask2.py <work dir> <ref dir>
import sys
from PIL import Image, ImageDraw
_src = open(__file__.replace("phone_mask2.py", "phone_mask1b.py"), encoding="utf8").read()
exec(_src.split("# references:")[0].replace("W, RD = sys.argv[1], sys.argv[2]", "W, RD = sys.argv[1], sys.argv[2]"))
COL5 = 216
def row5(names, label, crop):
    ims = [fit(Image.open(f"{R}/{n}.png").convert("RGB").crop(crop), COL5 - 4, COL5 - 4) for n in names]
    im = Image.new("RGB", (1080, COL5 + 40), BG); d = ImageDraw.Draw(im); d.text((14, 6), label, font=F3, fill=TX)
    for i, t in enumerate(ims): im.paste(t, (i * COL5 + 2, 38))
    return im
def row4(names, label, crops, h=380):
    ims = [fit(Image.open(f"{R}/{n}.png").convert("RGB").crop(c), 266, h) for n, c in zip(names, crops)]
    im = Image.new("RGB", (1080, max(i.height for i in ims) + 40), BG); d = ImageDraw.Draw(im); d.text((14, 6), label, font=F3, fill=TX)
    for i, t in enumerate(ims): im.paste(t, (i * 270 + 2 + (266 - t.width) // 2, 38))
    return im
parts = [text_block([(F1, TX, "MASK-2: knit balaclava + goggle band, three collar joins"),
    (F2, DIM, "His ref 4, shape and coverage only, made ours. Knit takes the suit colour (tint mask). Head x0.92, collar and body untouched. Rib modelled into the silhouette + 256 texture + normal map."),
    (F2, RED, "WEAK POINTS FIRST"),
    (F3, RED, "Rib: close up it reads as regular stripes more than knit (too even, no stitch depth); the rib is lost at game distance, only the overall colour stays."),
    (F3, RED, "Suit colour from behind: the knit still melts into the orange suit; only the dark strap and the black collar between them separate the head. The darker knit reads far better."),
    (F3, RED, "Head outline is faceted on top (20 columns) and a little tall, not the round egg of the ref."),
    (F3, RED, "Join b (flared over) makes a stiff cowl with a point at the back, not a soft roll. Join c's rolled edge is thin."),
    (F3, RED, "Band: flat dark fabric, padding only in shape; lenses are frosted grey but the rime at the rim is faint."),
    (F3, GRN, "All three joins: no bare neck, no gap, no clipping at a 60 degree turn + nod and looking up (knit copies the neck's bone weights).")])]
hdr = Image.new("RGB", (1080, 300), BG); d = ImageDraw.Draw(hdr)
ref = fit(Image.open(f"{RD}/ref4_knit_balaclava_goggle_band.jpg").convert("RGB").crop((260, 510, 1045, 1925)), 150, 270); hdr.paste(ref, (14, 14))
ours = fit(Image.open(f"{R}/ao_f.png").convert("RGB").crop((100, 40, 540, 600)), 210, 270); hdr.paste(ours, (180, 14))
d.text((410, 20), "his ref (small) | ours, join a", font=F3, fill=DIM)
for i, s in enumerate(("a  tucked inside the collar: 656 tris", "b  flared over the collar: 736 tris", "c  rolled edge on the rim: 776 tris",
                       "Textures: one 256 set each: colour,", "tint mask, roughness, metal, normal.", "Skin under the knit: hidden (cover-worn switch).")):
    d.text((410, 64 + i * 36), s, font=F3, fill=TX if i < 3 else DIM)
parts.append(hdr)
JC = (40, 20, 600, 600)
for k, lab in (("a", "JOIN a: TUCKED INSIDE   front | side | back | turned 60 + nod | looking up"),
               ("b", "JOIN b: FLARED OVER (like the ref)   front | side | back | turned | up"),
               ("c", "JOIN c: ROLLED EDGE ON THE RIM (ours)   front | side | back | turned | up")):
    parts.append(row5([f"{k}o_jf", f"{k}o_js", f"{k}o_jb", f"{k}o_turn", f"{k}o_up"], lab, JC))
GC = (760, 300, 1160, 800)
parts.append(row4(["ao_game_b", "bo_game_b", "co_game_b", "bo_game_bq"], "GAME DISTANCE, SUIT COLOUR: behind a | b | c | 3/4 behind b", [GC] * 4))
parts.append(row4(["ad_game_b", "bd_game_b", "bd_game_bq", "bd_q"], "SAME IN A DARK GREY KNIT: behind a | b | 3/4 behind b | close", [GC, GC, GC, (60, 30, 600, 640)]))
parts.append(row4(["ao_q", "ao_b", "bo_q", "co_q"], "CLOSE 3/4 AND BACK: a 3/4 | a back | b 3/4 | c 3/4", [(60, 30, 600, 640)] * 4, 300))
parts.append(text_block([(F2, GRN, "MY PICK FOR THE JOIN: a, tucked inside."),
    (F3, TX, "a holds best: the knit runs down inside the collar, so a turn, a nod or looking up can never show neck, and the collar stays our approved shape."),
    (F3, TX, "b reads best from behind (the flare adds a second knit ring over the collar) but looks like a stiff cowl; c is the middle road."),
    (F3, TX, "My colour advice: keep the suit colour as the option, but the back view only separates in a darker knit; the strap alone is not enough on orange."),
    (F3, DIM, "Next if chosen: softer round egg outline, deeper rib in the normal map, stronger rime on the lens rims and over the mouth.")]))
out = Image.new("RGB", (1080, sum(p.height for p in parts)), BG); y = 0
for p in parts: out.paste(p, (0, y)); y += p.height
out.save(W + "/MASK2_gate_phone.jpg", quality=88); print("SAVED", W + "/MASK2_gate_phone.jpg", out.size)
