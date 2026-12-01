# Board pictures for card art-concept (work list #18): each test image at 1000 px, plus a 2x2 compare.
# Run: blender -b --factory-startup --python tools/blender/make_concept_cards.py   (never overwrites)
import bpy, os, sys
sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
SRC = os.path.join(V.ROOT, "ArtSource", "Concept", "T18_StoneCircle")
IMG = os.path.join(V.ROOT, "reports", "board", "img")
PICS = [("T18_blockout_v01.png", "Art - concept 0 grey box input.png"),
        ("meshy_t2i_v01/image_0.png", "Art - concept 1 AI from text.png"),
        ("meshy_i2i_v01/image_0.png", "Art - concept 2 AI paint-over.png"),
        ("T18_npr_v01.png", "Art - concept 3 Blender painterly.png")]
outs = []
for src, dst in PICS:
    p = os.path.join(IMG, dst); outs.append(p)
    if os.path.exists(p): print("EXISTS", p); continue
    im = bpy.data.images.load(os.path.join(SRC, src)); im.scale(1000, 563)
    im.filepath_raw = p; im.file_format = "PNG"; im.save(); print("WROTE", p)
g = os.path.join(IMG, "Art - concept compare 2x2.png")
if not os.path.exists(g): V.grid2x2(outs, g)
