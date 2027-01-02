# SUIT-IN-1: Art's maps into what the stock lit material reads. Colour, normal and mask go over as they are.
# _MS = metal in R, smoothness in A (Art's own file where there is one; else from _M and _R, smoothness = 1 - roughness).
# It prints each piece's mean smoothness: the camera's close-up fade keeps one number for the whole piece (BodyLookTools).
# Run: python pack_maps.py <body-own-1 folder> <out folder>
import os, sys, shutil
import numpy as np
from PIL import Image
B, OUT = sys.argv[1:3]; CH = B + "/wr2/handover_ch"
SETS = {"PL_UnderSuit": CH + "/tex_256", "PL_UnderHands": B + "/us6/tex", "PL_BareFeet": B + "/us6/tex",
        "PL_Balaclava_01": CH + "/balaclava_hem/tex", "PL_Goggles_01": B + "/mask3f/handover/tex"}
os.makedirs(OUT, exist_ok=True)
for n, d in SETS.items():
    for m in "AN": shutil.copyfile(f"{d}/{n}_{m}.png", f"{OUT}/{n}_{m}.png")
    t = np.asarray(Image.open(f"{d}/{n}_T.png").convert("L"))
    if t.max() > 0: Image.fromarray(t).save(f"{OUT}/{n}_T.png")          # an all black mask: the piece takes no tint
    if os.path.exists(f"{d}/{n}_MS.png"): shutil.copyfile(f"{d}/{n}_MS.png", f"{OUT}/{n}_MS.png")
    else:
        metal = np.asarray(Image.open(f"{d}/{n}_M.png").convert("L")); px = np.zeros(metal.shape + (4,), np.uint8)
        px[..., 0] = metal; px[..., 3] = 255 - np.asarray(Image.open(f"{d}/{n}_R.png").convert("L")); Image.fromarray(px, "RGBA").save(f"{OUT}/{n}_MS.png")
    ms = np.asarray(Image.open(f"{OUT}/{n}_MS.png").convert("RGBA")); print(f"{n}: smoothness mean {ms[..., 3].mean() / 255:.3f}, most {ms[..., 3].max() / 255:.3f}; tint mask {'yes' if t.max() > 0 else 'none'}")
shutil.copyfile(CH + "/PL_SuitWeave_DN.png", OUT + "/PL_SuitWeave_DN.png")
