# Day estimate for wood and stone in the game's own light (see ../v2_frontier/relight_unity.py).  python relight_kinds.py <coder's stills> <out folder>
import os, sys
ME = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, ME+"/../v2_frontier"); from relight_unity import *
S = lambda n, u, v: lin(take(tex(ME, n+"_colour"), u, v)); mac = .78+.44*take(tex(HERE, "IndustrialWall_macro"), wx/7.3, wy/7.3)[..., :1]; pf = np.where(px > 0, px-3, px+3); LD = ld("day_3m_now"); mid = lambda a: [round(float(v)) for v in srgb(a[220:480, 420:980].mean((0, 1)))*255]
for s in ("Dry", "Frosted"):
    lv = np.floor(wy)
    for k, a, b in (("Wood", S("WoodStick_"+s, wx/1.3333+lv*.375, wy/1.6+lv*.31), S("WoodBark_"+s, np.arcsin(np.clip(pf/.26, -1, 1))/6.2832+.3, py/1.6)), ("Stone", S("StoneBlock_"+s, wx/1.6, wy/1.6), S("StoneColumn_"+s, (.4+pf)/1.6, py/1.6)), ("Steel", wall(s, 1)/mac, wall(s, 1)/mac)):
        for x in (1, 2): r = np.where(mask[..., None], (LD/BROWN)[..., 1:2]*np.where(on[..., None], b, a)*mac*x, LD) if k != "Steel" else rel("day", np.where(on[..., None], b, a)*mac, x); out(f"{k}_{s}_day_x{x}", r); print(k, s, "light x", x, mid(r))
