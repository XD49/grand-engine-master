# SUIT ZIP-JOIN base paint: paint_undersuit9.py (no painted folds) with the zip TAPE painted the whole way, crotch end to collar top
# (before: only the crotch end, the gap over the old chest tube and the collar front; the chest beside the tube had no tape).
# Teeth are mesh now (zip_strip_wr3.py, one strip from the bottom stop to the slider); the painted tape is what shows either side.
# Run: python -I paint_undersuit10.py <us6 work folder> PL_UnderSuit      env: UNDER_TEXDIR, SUIT_RES
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_t = open(HERE + "/paint_undersuit8.py", encoding="utf8").read()
ZR_OLD = '((z_ > 1.425) & is_("under"))'
assert _t.count(ZR_OLD) == 1; _t = _t.replace(ZR_OLD, '((z_ > .885) & is_("under"))')      # tape on the chest cloth too
OFF_OLD = "Fh[:] += a*K*wgt*r; VN[:] += wgt*(1-r); CN[:] += wgt*r**3"                              # = paint_undersuit9: no painted folds
_t = _t.replace('exec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))',
                '_t = _t.replace(' + repr(OFF_OLD) + ', "return")\nassert \"wgt*r**3\" not in _t\nexec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))')
exec(compile(_t, HERE + "/paint_undersuit10.py", "exec"))
