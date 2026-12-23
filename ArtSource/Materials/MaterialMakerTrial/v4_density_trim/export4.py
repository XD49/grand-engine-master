# Exports graphs at the size that belongs to their density: name_40 = 64 px, name_80 = 128 px, name_160 = 256 px; a name without a number uses the size after the colon.  python export4.py name[:size] ...
import subprocess, sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); MM = os.environ.get("MM", "C:/Users/User/Tools/MaterialMaker/material_maker_1_8_windows/material_maker.exe"); out = HERE+"/tex"; os.makedirs(out, exist_ok=True)
for a in sys.argv[1:] or [f"{k}_{d}" for k in ("Plate", "Post", "WoodStick", "WoodBark", "StoneBlock", "StoneColumn") for d in (40, 64, 80, 160)]:
    g, _, size = a.partition(":"); size = size or str({"40": 64, "64": 102, "80": 128, "160": 256}[g.split("_")[-1]])
    for n in range(1, 9):
        ok = subprocess.run([MM, "--export-material", "--size", size, "-o", out, f"{HERE}/{g}.ptex"], cwd=os.path.dirname(MM), stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode == 0
        if ok: break
    for f in os.listdir(out):
        if f.startswith((g+"_", g+".")) and f.split("_")[-1] not in ("colour.png", "metal.png", "rough.png", "normal.png", "snowtop.png", "snowledge.png"): os.remove(f"{out}/{f}")
    print(g, size, "ok" if ok else "FAILED", f"try {n}", flush=True)
