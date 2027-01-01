# MASK-3 gate picture (phone, 1080 wide): knit balaclava + goggles as two swappable parts, goggles to ref 4's measured proportions
# (shown side by side at the same head width, with the fractions), suit-colour views, game distance, four suit/balaclava colour pairs.
# The reference stays on disk, never in git; phone frame cropped away.
# Run: python -I phone_mask3.py <work dir> <ref dir>
import sys
from PIL import Image, ImageDraw
_src = open(__file__.replace("phone_mask3.py", "phone_mask1b.py"), encoding="utf8").read()
exec(_src.split("# references:")[0])
def rowN(names, label, n, crops=None, h=None):
    cw = 1080 // n; ims = []
    for i, nm in enumerate(names):
        im = Image.open(f"{R}/{nm}.png").convert("RGB")
        if crops and crops[i]: im = im.crop(crops[i])
        ims.append(fit(im, cw - 4, h or cw - 4))
    out = Image.new("RGB", (1080, max(i.height for i in ims) + 40), BG); d = ImageDraw.Draw(out); d.text((14, 6), label, font=F3, fill=TX)
    for i, t in enumerate(ims): out.paste(t, (i * cw + 2 + (cw - 4 - t.width) // 2, 38))
    return out
parts = [text_block([(F1, TX, "MASK-3: knit balaclava + goggles, two swappable parts"),
    (F2, DIM, "Director: join a (tucked inside), knit in the suit colour, goggles to the ref's proportions, balaclava colour chosen apart from the suit."),
    (F2, RED, "WEAK POINTS FIRST"),
    (F3, RED, "Seen at 3/4, the far lens stands off the side of the head like a disc: it follows the band round the temple and its rim is thick."),
    (F3, RED, "The crown is still a little faceted (24 columns); the egg is rounder than MASK-2 but not yet the ref's smooth dome."),
    (F3, RED, "Rib: stitch Vs are in the normal map but only read up close; at game distance the knit is colour only."),
    (F3, RED, "Orange knit on an orange suit still melts together from behind; the black collar and the strap separate them. The colour choice now fixes that for anyone who wants it."),
    (F3, RED, "Budget: 968 tris for both parts (balaclava 552 + goggles 416), over the ~700 of MASK-2, because the lenses are bigger and finer."),
    (F3, GRN, "No bare neck, gap or clipping at a 60 degree turn + nod and looking up.")])]
# ref vs ours at the same head width (silhouette at lens height), lens centres level
ref = Image.open(f"{RD}/ref4_knit_balaclava_goggle_band.jpg").convert("RGB")
rs, rcx, rcy = 793, 651, 1075; rc = ref.crop((rcx - int(.65 * rs), rcy - int(.75 * rs), rcx + int(.65 * rs), rcy + int(.62 * rs)))
ours = Image.open(f"{R}/o_ff.png").convert("RGB"); os_, ocx, ocy = 408, 320, 350
oc = ours.crop((ocx - int(.65 * os_), ocy - int(.75 * os_), ocx + int(.65 * os_), ocy + int(.62 * os_)))
cmp_ = Image.new("RGB", (1080, 520), BG); d = ImageDraw.Draw(cmp_)
cmp_.paste(fit(rc, 300, 320), (10, 40)); cmp_.paste(fit(oc, 300, 320), (320, 40))
d.text((14, 6), "REF (small) | OURS, same head width, front", font=F3, fill=TX)
tab = [("fraction of head width", "ref", "ours"), ("band width", ".96", "1.00"), ("band top above lens centre", ".31", ".29"),
       ("band bottom under the lens", ".29", ".27"), ("lens width (rim)", ".36", ".37"), ("lens height (rim)", ".39", ".38"),
       ("gap between the lenses", ".11", ".10"), ("studs per temple", "2", "2")]
for i, (a, b_, c) in enumerate(tab):
    f_ = F4 if i else F4; col = DIM if i == 0 else TX
    d.text((640, 44 + i * 34), a, font=f_, fill=col); d.text((955, 44 + i * 34), b_, font=f_, fill=col); d.text((1015, 44 + i * 34), c, font=f_, fill=GRN if i else col)
d.text((640, 330), "Head width = silhouette at lens height.", font=F4, fill=DIM)
d.text((640, 360), "MASK-2 had small round lenses", font=F4, fill=DIM); d.text((640, 388), "far apart in a thin band.", font=F4, fill=DIM)
d.text((14, 440), "Ours in shape: rounded-square lens with a soft teardrop to the outer corner, our own rim, studs and strap; no marks.", font=F4, fill=DIM)
d.text((14, 470), "The band rises over the nose and narrows to the temples, as in the ref.", font=F4, fill=DIM)
parts.append(cmp_)
CL = (40, 20, 600, 600)
parts.append(rowN(["o_f", "o_q", "o_s", "o_b"], "SUIT COLOUR, CLOSE: front | 3/4 | side | back", 4, [CL] * 4))
parts.append(rowN(["o_turn", "o_turnb", "o_up"], "COLLAR CHECK (join a, tucked inside): turned 60 + nod | from behind | looking up", 3, [CL] * 3, 330))
GC = (760, 300, 1160, 800)
parts.append(rowN(["o_game_b", "o_game_bq", "p1_game_b"], "GAME DISTANCE, WHITE DAY: behind | 3/4 behind | behind, own knit colour", 3, [GC] * 3, 440))
parts.append(rowN(["p1_bust", "p2_bust", "p3_bust", "p4_bust"], "SUIT + BALACLAVA CHOSEN APART (four pairs)", 4, [(0, 0, 640, 800)] * 4, 330))
parts.append(text_block([(F2, GRN, "TWO PARTS, EACH SWAPPABLE ALONE, PER PLAYER"),
    (F3, TX, "Balaclava: PL_Balaclava_01, id HEAD.BALACLAVA.KNIT_01, 552 tris; 256 set: colour, tint mask, roughness, metal, normal. Its own colour input (BalaclavaTint), not the suit's."),
    (F3, TX, "Goggles (band, lenses, studs, strap): PL_Goggles_01, id EYES.GOGGLES.BAND_01, 416 tris, 100% on the head bone; 256 set: colour, roughness, metal (normal flat for now)."),
    (F3, TX, "The head mesh hides while a balaclava is worn (the cover-worn switch). Suit colour, balaclava colour and both ids are per player (co-op)."),
    (F3, DIM, "Next if wanted: thinner lens rim at the temple side, smoother crown, then more balaclava and goggle designs on the same two slots.")]))
out = Image.new("RGB", (1080, sum(p.height for p in parts)), BG); y = 0
for p in parts: out.paste(p, (0, y)); y += p.height
out.save(W + "/MASK3_gate_phone.jpg", quality=88); print("SAVED", W + "/MASK3_gate_phone.jpg", out.size)
