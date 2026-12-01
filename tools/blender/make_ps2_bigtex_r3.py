# art-ps2-try round 3. Director on round 2: "I like it a lot more now. Please make more grime (follow the same method)."
# Art, 2026-12-02. Same water-flow method and the same SE corner + door wall as round 2 (make_ps2_bigtex_r2.py), with more of it:
# stronger and wider streaks, longer runs, higher damp at the plinths, darker stains, and every course lip shedding a little water.
# Run: blender -b --factory-startup --python tools/blender/make_ps2_bigtex_r3.py
import os, sys
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_bigtex_r2 as M
M.VER = "v16"
M.T.VER = M.VER; M.T.TEX = os.path.join(M.S.OUT, "tex", M.VER); os.makedirs(M.T.TEX, exist_ok=True)
M.GAIN, M.DENS, M.LEN, M.OPAC, M.JOINT = 1.55, 0.2, 1.35, 0.95, 0.4
M.GRIME["rust"] = ("lerp", (0.34, 0.19, 0.1))                 # darker rust: at this strength the brighter one reads as paint
if __name__ == "__main__":
    if "--sheets" in sys.argv: M.sheets()
    else: M.run()
