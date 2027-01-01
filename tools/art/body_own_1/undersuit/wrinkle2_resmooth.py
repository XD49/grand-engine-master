# SUIT-WRINKLE-2: re-smooth a finished cloth run without running it again (wrinkle2_sim.py saved the raw fold offsets per vertex, in
# each vertex's own frame). Rebuilds SuitHi_posed and SuitHi_rest with N smoothing passes and saves a new blend.
# Run: blender -b <Suit_wr2_sim_L*.blend> -P wrinkle2_resmooth.py -- <raw_offsets.npz> <passes> <out .blend>
import bpy, sys
import numpy as np
from mathutils import Vector as V
RAW, SM, OUTB = sys.argv[sys.argv.index("--") + 1:][:3]; SM = int(SM)
D = np.load(RAW); loc = D["loc"].copy(); EH = D["EH"]
c = np.zeros(len(loc)); np.add.at(c, EH[:, 0], 1); np.add.at(c, EH[:, 1], 1)
for _ in range(SM):
    s = np.zeros_like(loc); np.add.at(s, EH[:, 0], loc[EH[:, 1]]); np.add.at(s, EH[:, 1], loc[EH[:, 0]]); loc = .5 * loc + .5 * s / np.maximum(c, 1)[:, None]
for name, P, F in (("SuitHi_posed", D["P0"], D["F0"]), ("SuitHi_rest", D["P1"], D["F1"])):
    o = bpy.data.objects[name]; R = P + np.einsum("nij,ni->nj", F, loc); iw = o.matrix_world.inverted()
    for v, r in zip(o.data.vertices, R): v.co = iw @ V(r.tolist())
    o.data.update()
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True); print("RESMOOTH", SM, OUTB)
