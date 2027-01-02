# HEADLAMP-1 sheet renders: render_wrinkle3.py (same studio, suit textures, weave, game view) with the close-up list replaced by head
# shots of PL_HeadLamp_01 over the knit balaclava + M goggles: front, 3/4, side, back, head turned (2 views), looking down, lamp lit.
# Run: WR_TILE=49.2 WR_WEAVE=.25 WR2_DIR=<suit tex dir> WR_VARS=w2_256 WR_OUT=<sub> blender -b HeadLamp_v01.blend -P render_headlamp1.py -- <art-out>/wr1
import os
HERE = os.path.dirname(os.path.abspath(__file__)); US = os.path.normpath(HERE + "/../body_own_1/undersuit")
SHOTS = '''    variant(k)
    h = pose("idle"); c = (h.x, h.y, .90)
    for nm_, az in (("f", 0), ("q", 35)): shot(f"{k}_{nm_}", c, az, 1.95, 560, 1000, .05)
    rest(); idle(); H = (0, -.03, 1.70)
    for nm_, az, el in (("hl_front", 0, .05), ("hl_q", 35, .08), ("hl_side", 90, .05), ("hl_back", 180, .08), ("hl_qb", 135, .25), ("hl_top", 20, .9)):
        shot(f"{k}_{nm_}", H, az, .30, 600, 600, el)
    turn("mixamorig:Neck", (0, 0, 1), 25); turn("mixamorig:Head", (0, 0, 1), 35); turn("mixamorig:Head", (1, 0, 0), 15)
    shot(f"{k}_hl_turn", (0, -.05, 1.66), 20, .32, 600, 600, .10); shot(f"{k}_hl_turnq", (0, -.05, 1.66), 60, .32, 600, 600, .10)
    rest(); idle(); turn("mixamorig:Neck", (1, 0, 0), 15); turn("mixamorig:Head", (1, 0, 0), 25)
    shot(f"{k}_hl_down", (0, -.06, 1.64), 30, .32, 600, 600, .10)
    rest(); idle()
    lm = bpy.data.materials["PL_HeadLamp_01_Lens"].node_tree.nodes["Principled BSDF"]; lm.inputs["Emission Strength"].default_value = 12.0
    shot(f"{k}_hl_on", H, 25, .30, 600, 600, .05); lm.inputs["Emission Strength"].default_value = 0.0
'''
_t3 = open(US + "/render_wrinkle3.py", encoding="utf8").read()
EX = 'exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))'
assert _t3.count(EX) == 1
PATCH = ("_i0 = _t.index('for k in VARS:\\n') + len('for k in VARS:\\n'); _i1 = _t.index('# ---- game distance')\n"
         "_t = _t[:_i0] + %r + _t[_i1:]\n" % SHOTS)
_t3 = _t3.replace(EX, PATCH + EX)
exec(compile(_t3, US + "/render_wrinkle3.py", "exec"), {"__file__": US + "/render_wrinkle3.py", "__name__": "__main__"})   # the chain finds clips by its own path
