# SUIT COLLAR-BACK renders: render_zip3.py plus collar close-ups from the back, back 3/4, side and front.
# Same env as render_wrinkle3 (WR_VARS, WR_OUT, WR2_DIR, WR_WEAVE, WR_TILE).
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_z = open(HERE + "/render_zip3.py", encoding="utf8").read()
A0 = 'shot(f"{k}_zbase", (0, -.11, 1.445), 20, .13, 600, 600, .08); '
A1 = A0 + ('shot(f"{k}_cback", (0, .0, 1.55), 180, .26, 600, 600, .08); shot(f"{k}_cbackq", (0, .0, 1.55), 140, .26, 600, 600, .10); '
           'shot(f"{k}_cside", (0, -.02, 1.55), 90, .26, 600, 600, .06); shot(f"{k}_cfront", (0, -.04, 1.55), 0, .26, 600, 600, .06); ')
assert _z.count(A0) == 1; _z = _z.replace(A0, A1).replace("render_zip3", "render_collarb")
exec(compile(_z, HERE + "/render_collarb.py", "exec"))
