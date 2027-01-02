# SUIT ZIP-JOIN renders: render_wrinkle3.py plus close shots of the two old break points (collar base; crotch end where the painted
# teeth met the old chest tube). Same env as render_wrinkle3 (WR_VARS, WR_OUT, WR2_DIR, WR_WEAVE, WR_TILE).
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_t3 = open(HERE + "/render_wrinkle3.py", encoding="utf8").read()
ADD = ('shot(f"{k}_collar", (0, -.09, 1.53), 0, .16, 600, 600, .05)',
       'shot(f"{k}_zbase", (0, -.11, 1.445), 20, .13, 600, 600, .08); shot(f"{k}_zlow", (0, -.155, 1.0), 25, .13, 600, 600, .08); '
       'shot(f"{k}_collar", (0, -.09, 1.53), 0, .16, 600, 600, .05)')
EX = 'exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))'
assert _t3.count(EX) == 1
_t3 = _t3.replace(EX, "assert _t.count(%r) == 1; _t = _t.replace(%r, %r)\n" % (ADD[0], ADD[0], ADD[1]) + EX.replace("render_wrinkle3", "render_zip3"))
exec(compile(_t3, HERE + "/render_zip3.py", "exec"))
