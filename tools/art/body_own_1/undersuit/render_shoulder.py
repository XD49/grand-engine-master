# SUIT SHOULDER-CAP renders: render_wrinkle3.py (same studio, textures, weave, game view) with the close-up list replaced by shoulder
# close-ups in the game poses: idle (front 3/4 both sides, back), aiming, run, both arms raised. Same env as render_wrinkle3.
import os, re
HERE = os.path.dirname(os.path.abspath(__file__))
SHOTS = '''    variant(k)
    h = pose("idle"); c = (h.x, h.y, .90)
    for nm_, az in (("f", 0), ("b", 180), ("q", 35)): shot(f"{k}_{nm_}", c, az, 1.95, 560, 1000, .05)
    def sh(nm, side, az, el=.12):
        p = jp(side + "Arm"); shot(f"{k}_{nm}", (p.x, p.y, p.z - .02), az, .36, 600, 600, el)
    sh("sh_idleL", "Left", 35); sh("sh_idleR", "Right", -35); sh("sh_idleLb", "Left", 150); sh("sh_idleRb", "Right", -150)
    pose("crouch", .3); sh("sh_aimL", "Left", 40); sh("sh_aimR", "Right", -40)
    pose("run", .25); sh("sh_runL", "Left", 40); sh("sh_runR", "Right", -40)
    rest(); turn("mixamorig:LeftArm", (0, 1, 0), -60); turn("mixamorig:RightArm", (0, 1, 0), 60); sh("sh_upL", "Left", 30, .2); sh("sh_upR", "Right", -30, .2); rest()
'''
_t3 = open(HERE + "/render_wrinkle3.py", encoding="utf8").read()
EX = 'exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))'
assert _t3.count(EX) == 1
PATCH = ("import re as _re\n_i0 = _t.index('for k in VARS:\\n') + len('for k in VARS:\\n'); _i1 = _t.index('# ---- game distance')\n"
         "_t = _t[:_i0] + %r + _t[_i1:]\n" % SHOTS)
_t3 = _t3.replace(EX, PATCH + EX.replace("render_wrinkle3", "render_shoulder"))
exec(compile(_t3, HERE + "/render_shoulder.py", "exec"))
