# SUIT-WRINKLE-1 layer (b): the fabric weave as a small tiling DETAIL normal (Unity URP Lit: Detail Inputs > Normal Map, UV0 tiling).
# Source: Poly Haven "Denim Fabric 05" (CC0), a grey twill, nor_gl 1K (OpenGL +Y like our _N). Tiles seamlessly as downloaded.
# The photo is 0.27 m; we use it as a heavy canvas at 8 cm per tile (weave ~3x coarser than denim), 256 px, strength cut to 60 %.
# Run: python -I suit_wrinkle1.py <downloaded nor_gl jpg> <out folder>
import sys, os
import numpy as np
from PIL import Image
src, out = sys.argv[1], sys.argv[2]; os.makedirs(out, exist_ok=True)
a = np.asarray(Image.open(src).convert("RGB").resize((256, 256), Image.LANCZOS), float) / 255 * 2 - 1
a[..., :2] *= .6; a[..., :2] -= a[..., :2].mean((0, 1)); a /= np.linalg.norm(a, axis=2, keepdims=True)          # quieter, no overall tilt
Image.fromarray((np.clip(a * .5 + .5, 0, 1) * 255 + .5).astype(np.uint8)).save(out + "/PL_SuitWeave_DN.png", optimize=True)
print("WEAVE", out + "/PL_SuitWeave_DN.png", "tile m", .08, "UV tiling at 130 px/m on 256:", round(256 / 130 / .08, 1))
