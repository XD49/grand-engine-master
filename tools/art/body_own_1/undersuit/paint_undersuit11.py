# SUIT ZIP-JOIN-2 base paint: paint_undersuit9.py (no painted folds) with NO painted zip tape or teeth anywhere (director preferred the
# old plain chest zip: the painted tape made the zip read wider). The zip is only the mesh strip (zip_strip_wr4.py).
# Run: python -I paint_undersuit11.py <us6 work folder> PL_UnderSuit      env: UNDER_TEXDIR, SUIT_RES
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_t = open(HERE + "/paint_undersuit8.py", encoding="utf8").read()
ZR_OLD = 'zr = fz & ((('
assert _t.count(ZR_OLD) == 1; _t = _t.replace(ZR_OLD, 'zr = fz & False & (((')                  # no tape, teeth, split or tape edge
OFF_OLD = "Fh[:] += a*K*wgt*r; VN[:] += wgt*(1-r); CN[:] += wgt*r**3"                              # = paint_undersuit9: no painted folds
_t = _t.replace('exec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))',
                '_t = _t.replace(' + repr(OFF_OLD) + ', "return")\nassert \"wgt*r**3\" not in _t\nexec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))')
exec(compile(_t, HERE + "/paint_undersuit11.py", "exec"))
