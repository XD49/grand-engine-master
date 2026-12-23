# Exports graphs with no clicking.  python export_wallkinds.py [graph ...]   Colour, metal, rough and normal at 128 and 512 px from the same graph.
# Material Maker 1.8 opens a small window for a few seconds and needs the graphics card. It crashes at random, so each export is tried up to 8 times.
import subprocess, sys, os, time
HERE = os.path.dirname(os.path.abspath(__file__)); MM = os.environ.get("MM", "C:/Users/User/Tools/MaterialMaker/material_maker_1_8_windows/material_maker.exe")
for g in sys.argv[1:] or [f"{k}_{s}" for k in ("WoodStick", "WoodBark", "WoodEnd", "StoneBlock", "StoneColumn", "StoneWall") for s in ("Dry", "Frosted")]:
    for size in (128, 512):
        out = f"{HERE}/{size}"; os.makedirs(out, exist_ok=True); t = time.time()
        for n in range(1, 9):
            ok = subprocess.run([MM, "--export-material", "--size", str(size), "-o", out, f"{HERE}/{g}.ptex"], cwd=os.path.dirname(MM), stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode == 0
            if ok: break
        for f in os.listdir(out):                                      # keep our four files, drop the program's own set of the same pictures
            if f.startswith((g+"_", g+".")) and f.split("_")[-1] not in ("colour.png", "metal.png", "rough.png", "normal.png", "wear.png", "snowtop.png", "snowledge.png", "macro.png"): os.remove(f"{out}/{f}")
        print(g, size, "ok" if ok else "FAILED", f"try {n}", f"{time.time()-t:.1f} s", flush=True)
