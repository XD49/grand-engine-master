# MASK-3d gate picture (final M head cover, Lead's finish pass + handover). Layout: weak points, goggles large, close views,
# collar check on the final mesh, game distance in the white day with fog, four colour pairs, parts + handover.
# Run: python -I phone_mask3d.py <work dir> <ref dir>
import sys
from PIL import Image, ImageDraw
_src = open(__file__.replace("phone_mask3d.py", "phone_mask1b.py"), encoding="utf8").read()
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
parts = [text_block([(F1, TX, "MASK-3d: head cover final (M), ready for the Coder"),
    (F2, DIM, "Director: \"I like M\". Lead's finish: round rim, 512 goggles, crown, rib depth; then the handover."),
    (F2, RED, "WEAK POINTS FIRST"),
    (F3, RED, "Tris 1012 (balaclava 552 + goggles 460): over the old 968 cap by 44. The 16-sided rim is the cost."),
    (F3, RED, "From above, the ribs still meet in a star at the crown. It now reads as a knit cap's crown, no blotch, but it is there."),
    (F3, RED, "The rim outline is rounder but still shows corners against the light at the temple side."),
    (F3, RED, "The knit silhouette is still faceted on the back of the head in the side view (24 columns)."),
    (F3, RED, "The glass reflection is painted; the real one depends on the game's light probes."),
    (F3, GRN, "Knit at 256 now carries the rib: deeper stitches, uneven, darker valleys; stripes read at game distance. No 512 needed (numbers below).")])]
parts.append(rowN(["o_gq", "o_gs", "o_top"], "GOGGLES LARGE: 3/4 | side | crown from above", 3, None, 360))
CL = (40, 20, 600, 600)
parts.append(rowN(["o_f", "o_q", "o_s", "o_b"], "CLOSE: front | 3/4 | side | back", 4, [CL] * 4))
parts.append(rowN(["o_turn", "o_turnb", "o_up"], "COLLAR CHECK, FINAL MESH: turned 60 + nod | from behind | looking up", 3, [CL] * 3, 330))
GC = (660, 200, 1260, 900)
parts.append(rowN(["o_game_b", "o_game_bq", "p1_game_b"], "GAME DISTANCE, WHITE DAY + FOG: behind | 3/4 behind | behind, own knit colour", 3, [GC] * 3, 420))
parts.append(rowN(["p1_bust", "p2_bust", "p3_bust", "p4_bust"], "SUIT + BALACLAVA CHOSEN APART (four pairs)", 4, [(0, 0, 640, 800)] * 4, 330))
parts.append(text_block([(F2, GRN, "HANDOVER (on disk: art-out/body-own-1/mask3d/handover/)"),
    (F3, TX, "PL_Balaclava_01.fbx: HEAD.BALACLAVA.KNIT_01, 552 tris, 256 set (colour, tint mask, rough, metal, normal), own BalaclavaTint input; Head/Neck/Spine2 weights."),
    (F3, TX, "PL_Goggles_01.fbx: EYES.GOGGLES.BAND_01, 460 tris, 512 set, 100% Head, no tint."),
    (F3, TX, "Both with the mixamorig armature, ids as FBX custom properties; re-imported and checked. Cover-worn switch: PL_UnderHead off while the balaclava is worn."),
    (F3, TX, "One-page note HANDOVER_MASK3d.md + HANDOVER_facts.json beside the FBX files."),
    (F3, DIM, "512 for the balaclava, if wanted: 5 maps x 512 = about 1.7 MB per player compressed with mips, against about 0.43 MB at 256.")]))
out = Image.new("RGB", (1080, sum(p.height for p in parts)), BG); y = 0
for p in parts: out.paste(p, (0, y)); y += p.height
out.save(W + "/MASK3d_gate_phone.jpg", quality=88); print("SAVED", W + "/MASK3d_gate_phone.jpg", out.size)
