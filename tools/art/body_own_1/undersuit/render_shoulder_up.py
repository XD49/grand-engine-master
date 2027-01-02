# SUIT SHOULDER-PAD arms-raised renders (30/60/90 deg; side, front-high, back-high): render_wrinkle3.py (same studio, textures, weave, game view) with the close-up list replaced by shoulder
# close-ups in the game poses: idle (front 3/4 both sides, back), aiming, run, both arms raised. Same env as render_wrinkle3.
import os, re
HERE = os.path.dirname(os.path.abspath(__file__))
SHOTS = '''    variant(k)
    def sh(nm, side, az, el=.12, d=.42):
        p = jp(side + "Arm"); shot(f"{k}_{nm}", (p.x, p.y, p.z + .02), az, d, 600, 600, el)
    for deg in (30, 60, 90):
        rest(); turn("mixamorig:LeftArm", (0, 1, 0), -deg); turn("mixamorig:RightArm", (0, 1, 0), deg)
        sh(f"up{deg}_Ls", "Left", 90, .25); sh(f"up{deg}_Lf", "Left", 20, .45); sh(f"up{deg}_Lb", "Left", 160, .45)
    rest()
'''
_t3 = open(HERE + "/render_wrinkle3.py", encoding="utf8").read()
EX = 'exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))'
assert _t3.count(EX) == 1
PATCH = ("import re as _re\n_i0 = _t.index('for k in VARS:\\n') + len('for k in VARS:\\n'); _i1 = _t.index('# ---- game distance')\n"
         "_t = _t[:_i0] + %r + _t[_i1:]\n" % SHOTS)
_t3 = _t3.replace(EX, PATCH + EX.replace("render_wrinkle3", "render_shoulder_up"))
exec(compile(_t3, HERE + "/render_shoulder_up.py", "exec"))
