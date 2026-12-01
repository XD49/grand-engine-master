# art-ps2-try, the full set (director, 2026-12-02): grime BETWEEN round 2 and round 3, "pull it back a little", then the full set.
# Art, 2026-12-02. Same water-flow method (make_ps2_bigtex_r2.py). Knobs halfway between round 2 (v15) and round 3 (v16).
# Full set = the four step risers (one per stroke), the bore tower on all four sides (order marks S1 / E3 / N4 / W2), the exhaust stack.
# Run: blender -b --factory-startup --python tools/blender/make_ps2_bigtex_r4.py [-- --sheets]
import os, sys
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_bigtex_r2 as M
M.VER = "v17"
M.T.VER = M.VER; M.T.TEX = os.path.join(M.S.OUT, "tex", M.VER); os.makedirs(M.T.TEX, exist_ok=True)
M.GAIN, M.DENS, M.LEN, M.OPAC, M.JOINT = 1.27, 0.1, 1.17, 0.9, 0.2      # r2: 1.0 0.0 1.0 0.85 0.0 / r3: 1.55 0.2 1.35 0.95 0.4
M.GRIME["rust"] = ("lerp", (0.40, 0.205, 0.095))                       # between r2's and r3's rust

def sheets():
    BT, T = M.BT, M.T
    stone_base = BT.hexc(M.S.R.PAL["stone"]); iron_base = BT.hexc("#77736E"); bronze_base = BT.hexc("#8C6A3C")
    st = BT.grain("stone", stone_base); ir = BT.grain("steel_lo", iron_base)
    out = {"step%d" % k: M.step_sheet(st, ir, k) for k in (1, 2, 3, 4)}
    tg = lambda: (BT.grain("stone", stone_base, 512, 1024), BT.grain("steel_lo", iron_base, 512, 1024), BT.grain("scrap", bronze_base, 512, 1024))
    for i, side in enumerate("SENW"):
        out["tower" if side == "S" else "tower_" + side] = M.tower_sheet(*tg(), seed=5 + i, side=side)
    out["steel"] = M.steel_sheet(BT.grain("steel_lo", iron_base))
    for k, a in out.items():
        p = os.path.join(T.TEX, "SHEET_%s.png" % k)
        if os.path.exists(p): os.remove(p)                           # T.save never overwrites
        T.save(a, "SHEET_%s" % k)
    import bpy
    return {k: bpy.data.images.load(os.path.join(T.TEX, "SHEET_%s.png" % k), check_existing=True) for k in out}

M.sheets = sheets
if __name__ == "__main__":
    if "--sheets" in sys.argv: sheets()
    else: M.run()
