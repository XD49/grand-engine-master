# ART-CLIFF-10: a second look for each wall that turns 15 degrees. The same scripts as ART-CLIFF-7 with other finished walls. blender -b --factory-startup -P turn15.py -- near    then    -- far
# Tops tried on the bare-hand test: Out holds with A and B, none with C. In holds with B, none with A and C.
import sys, os, runpy; H = os.path.dirname(os.path.abspath(__file__)); part = sys.argv[-1]
os.environ.setdefault("LOOKS15", str({"OutB": (15., ("Steep_A", "Steep_B", "Steep_Top_"+os.environ.get("TA", "C"))), "InB": (-15., ("Steep_C", "Steep_A", "Steep_Top_"+os.environ.get("TB", "A")))}))
O = os.environ.setdefault("OUT15", H); os.makedirs(O+"/fbx", exist_ok=True); os.environ["OUTF"] = O+"/fbx"; BL = os.environ.setdefault("BL15", O+"/CliffTurn15_v15"); sys.argv = sys.argv[:1]+(["--", BL+".blend"] if part == "near" else [])
runpy.run_path(H+"/../v14_turn15/"+("turn14.py" if part == "near" else "far14.py"), run_name="__main__")
