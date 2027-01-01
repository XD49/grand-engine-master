# SUIT-WRINKLE-1 + ZIPPER (director: "make sure the suite zipper go all the way up so the suite be able to take off realistically").
# = paint_undersuit7.py (folds with a cause) plus:
#   * the front zip runs ALL the way: painted tape + teeth from the crotch end (z .885) up the chest, across the gap over the modelled
#     zip tube's top (1.44) and up the FRONT OF THE TALL COLLAR to its top edge. The collar keeps its height and outline; its knit stops
#     either side of a flat, stiff tape (no rib on the tape), teeth raised in the height (-> normal map), a dark split line between them.
#   * the cloth answers the zip: short pull lines running in toward it on the chest and belly; folds die out on the stiff tape.
# The pull tab is mesh (zip_tab_wr1.py); it is not painted here.
# Run: python -I paint_undersuit8.py <us6 work folder> PL_UnderSuit      env: UNDER_TEXDIR, SUIT_RES, FOLD_K
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_t = open(HERE + "/paint_undersuit7.py", encoding="utf8").read()
# 1. folds: pull lines toward the zip, nothing on the tape
OLD = "    m = is_(\"under\", \"pad\") & ~is_(\"pad\") | is_(\"under\"); NEU = np.array((.66, .66, .66))\n    put(m, NEU, (.95"
NEW = """    frz = tor_ & (y_ < -.02) & (z_ > .95) & (z_ < 1.42)                                              # pull lines in toward the zip (chest and belly)
    add(.0008, frz*win(ax_, .028, .016)*win(z_, 1.22, .10), rid(z_+.55*ax_+.004*sd, .045)**2)   # subtle: the first try read as fish bones
    tape = (y_ < -.02) & (ax_ < .013); Fh[:] = Fh*(1-tape); VN[:] = VN*(1-tape); CN[:] = CN*(1-tape)     # tape: flat and stiff
""" + OLD
_s = _t.index('NEW_UNDER = """') ; _e = _t.index('"""', _s + 15)
body = _t[_s:_e]; assert body.count(OLD) == 1; body = body.replace(OLD, NEW); _t = _t[:_s] + body + _t[_e:]
# 2. the zip itself, painted after paint_undersuit6's zipper line (and over the collar's knit)
ZOLD = """    m = is_("zipper"); put(m, (.10, .10, .10)); tz = m & ((z_/.0045) % 1 < .5); col[tz] = (.55, .54, .50); metal[tz] = .8; rough[tz] = .35
"""
ZNEW = ZOLD + """    fz = (y_ < -.02) & (np.abs(nn[:, 1]) > .35)                                                      # front-facing
    zr = fz & (((z_ > .885) & (z_ < 1.00)) | ((z_ > 1.425) & is_("under")) | is_("rib") & (z_ > 1.46))    # crotch end, the gap over the tube, the collar front
    tp = zr & (ax_ < .011); th_ = zr & (ax_ < .0045); sp = zr & (ax_ < .0009)
    put(tp, (.11, .11, .115)); rough[tp] = .55; tm[tp] = 0; h[tp] = .0004                              # tape: dark woven, flat
    tt = th_ & ((z_/.0042) % 1 < .55); col[tt] = (.58, .57, .53); metal[tt] = .85; rough[tt] = .32; h[tt] = .0014; h[th_ & ~tt] = .0008   # teeth, raised
    col[sp] = (.05, .05, .05); h[sp] = .0002                                                            # the split between the two rows
    se = zr & (np.abs(ax_-.0115) < .0012); col[se] *= .55; h[se] = -.0004                              # stitched tape edge
    stop = fz & (np.abs(z_-.888) < .004) & (ax_ < .006); col[stop] = (.50, .49, .46); metal[stop] = .8; h[stop] = .0016   # bottom stop at the crotch end
"""
_t = _t.replace("exec(compile(_t, HERE + \"/paint_undersuit6.py\", \"exec\"))", "_t = _t.replace(" + repr(ZOLD) + ", " + repr(ZNEW) + ")\nassert 'stop = fz' in _t\nexec(compile(_t, HERE + \"/paint_undersuit6.py\", \"exec\"))")
assert "stop = fz" in _t
exec(compile(_t, HERE + "/paint_undersuit7.py", "exec"))
