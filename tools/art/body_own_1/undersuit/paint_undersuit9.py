# SUIT-WRINKLE-2 base paint: paint_undersuit8.py (seams, stitches, full-length zip, tint mask) with ALL painted folds switched off.
# The folds now come from the cloth run, baked (wrinkle2_bake.py), and go on in wrinkle2_combine.py with AO, dirt, wear and frost.
# Run: python -I paint_undersuit9.py <us6 work folder> PL_UnderSuit      env: UNDER_TEXDIR, SUIT_RES
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_t = open(HERE + "/paint_undersuit8.py", encoding="utf8").read()
OFF_OLD = "Fh[:] += a*K*wgt*r; VN[:] += wgt*(1-r); CN[:] += wgt*r**3"
_t = _t.replace('exec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))',
                '_t = _t.replace(' + repr(OFF_OLD) + ', "return")\nassert \"wgt*r**3\" not in _t\nexec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))')
exec(compile(_t, HERE + "/paint_undersuit9.py", "exec"))
