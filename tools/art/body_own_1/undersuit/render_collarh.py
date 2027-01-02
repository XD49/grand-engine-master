# SUIT COLLAR-HEIGHT renders: render_wrinkle3.py with the ZIP-JOIN close shots (render_zip3), the collar close-ups (render_collarb),
# plus a look-down pose (lower back edge against the balaclava) and a high back view looking down into the collar.
# Same env as render_wrinkle3 (WR_VARS, WR_OUT, WR2_DIR, WR_WEAVE, WR_TILE).
import os
HERE = os.path.dirname(os.path.abspath(__file__))
COL = 'shot(f"{k}_collar", (0, -.09, 1.53), 0, .16, 600, 600, .05)'
ADD = ('shot(f"{k}_zbase", (0, -.11, 1.445), 20, .13, 600, 600, .08); shot(f"{k}_zlow", (0, -.155, 1.0), 25, .13, 600, 600, .08); '
       'shot(f"{k}_cback", (0, .0, 1.55), 180, .26, 600, 600, .08); shot(f"{k}_cbackq", (0, .0, 1.55), 140, .26, 600, 600, .10); '
       'shot(f"{k}_cside", (0, -.02, 1.55), 90, .26, 600, 600, .06); shot(f"{k}_cfront", (0, -.04, 1.55), 0, .26, 600, 600, .06); ' + COL)
UP = 'shot(f"{k}_up", (0, -.05, 1.56), 15, .30, 600, 600, .02); rest()'
UPN = (UP[:-7] + ' rest(); idle(); turn("mixamorig:Neck", (1, 0, 0), 15); turn("mixamorig:Head", (1, 0, 0), 30); '
       'shot(f"{k}_down", (0, -.02, 1.56), 160, .30, 600, 600, .30); shot(f"{k}_downs", (0, -.03, 1.56), 90, .30, 600, 600, .05); '
       'rest(); idle(); shot(f"{k}_chigh", (0, .0, 1.56), 180, .30, 600, 600, .55); rest()')
_t3 = open(HERE + "/render_wrinkle3.py", encoding="utf8").read()
EX = 'exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))'
assert _t3.count(EX) == 1
PATCH = ("for _a, _b in ((%r, %r), (%r, %r)):\n    assert _t.count(_a) == 1, _a; _t = _t.replace(_a, _b)\n" % (COL, ADD, UP, UPN))
_t3 = _t3.replace(EX, PATCH + EX.replace("render_wrinkle3", "render_collarh"))
exec(compile(_t3, HERE + "/render_collarh.py", "exec"))
