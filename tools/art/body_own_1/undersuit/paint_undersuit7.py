# SUIT-WRINKLE-1 (director, 2 Jan 2027: "I just realize that the suite. Is like its just noise. Can we find cloths wrinkle for bump normal
# map instead ?").  = paint_undersuit6.py with the suit cloth replaced:
#   OUT: the vertical heating channels (puff + stitch every 2.2 cm), the diamond quilting in the elbow/knee panels, and the causeless
#        colour noise (tri-planar Fabric061 photo x light from a random fbm fold field).
#   IN (a): folds placed by hand where a padded flight suit folds on a body, as a height field in body space (T-pose rest):
#        compression folds inside the elbows and behind the knees, pull lines armpit -> chest and across the shoulder blades, bunching
#        at the waist and the crotch, stacking above the ankle and wrist cuffs, drape on the back of the thigh; chest, shoulders and
#        kneecaps stay taut. Valleys get a little cavity shade in the albedo so the folds read at game distance.
#   KEPT: seams, panels, zip, pads, cuffs, wear at elbows/knees, the tint mask (T) and every other part.
#   (b) the weave is NOT painted here: it is a tiling detail normal (CC0 Poly Haven denim_fabric_05 twill), see suit_wrinkle1.py.
# Run: python paint_undersuit7.py <us6 work folder> PL_UnderSuit      env: UNDER_TEXDIR (out dir name), SUIT_RES (256 or 512)
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
_t = open(HERE + "/paint_undersuit6.py", encoding="utf8").read()
OLD_UNDER = """    ch = (u/.022) % 1; cd = ((u+v)/.020) % 1; ch = np.where(elbow | knee, np.minimum(cd, ((u-v)/.020) % 1), ch)   # heating channels; diamonds in the elbow and knee panels
    puff = np.sin(np.pi*ch); stitch = (ch < .07) | (ch > .93)
    m = is_("under", "pad") & ~is_("pad") | is_("under"); NEU = np.array((.66, .66, .66))
    put(m, NEU, cl("cloth", .14, .35)*(.90+.10*puff)*np.where(stitch, .80, 1)*np.where(seam, .52, 1)); h[m] = (puff*.0025-stitch*.0008-seam*.0022)[m]; rough[m] = .72; tm[m] = 1
"""
NEW_UNDER = """    # ---- SUIT-WRINKLE-1: folds with a cause (body space, T-pose rest; metres of height)
    K = float(os.environ.get("FOLD_K", 2.0))                                                          # depth: x2 after the first look (too faint)
    def rid(s, per): return (.5+.5*np.cos(2*np.pi*s/per))**1.5                                        # rounded crest, pinched valley
    def win(x, c, w): return np.exp(-((x-c)/w)**2)
    sd = np.where(p[:, 0] > 0, 0., 1.)                                                                 # left and right not mirrored
    Fh = np.zeros(len(p)); VN = np.zeros(len(p)); CN = np.zeros(len(p))
    def add(a, wgt, r):
        Fh[:] += a*K*wgt*r; VN[:] += wgt*(1-r); CN[:] += wgt*r**3                                      # height, plus 0..1 valley / crest weights for the painted shade
    zca = 1.449-(ax_-.186)*.125; yca = -.004-np.maximum(0, ax_-.458)*.146                               # arm centre line
    phi = np.arctan2(z_-zca, -(y_-yca)); frw = np.clip(np.cos(phi), 0, 1)**1.5                        # 0 = front of the arm (elbow crease side)
    xcl = np.where(z_ > .493, .122+(z_-.493)*-.0766, .122+(.493-z_)*.1077); ycl = np.where(z_ > .493, -.002+(z_-.493)*-.072, -.002+(.493-z_)*.138)
    psi = np.arctan2(ax_-xcl, y_-ycl); bkw = np.clip(np.cos(psi), 0, 1)**1.5                           # 0 = back of the leg (knee pit side)
    d = ax_-.458; add(.0042, arm_*frw*win(d, 0, .07), rid(d+.014*phi**2+.008*sd, .045))               # elbow crease: compression folds, curving round it
    dz = z_-.493; add(.0048, leg_*bkw*win(dz, 0, .08), rid(dz+.016*psi**2+.008*sd, .050))             # knee pit
    th = np.arctan2(1.33-z_, .175-ax_); r = np.hypot(.175-ax_, 1.33-z_); fr_ = tor_ & (y_ < -.015)      # armpit -> chest pull lines (fan)
    add(.0020, fr_*win(r, .085, .05)*win(th, .55, .35), rid(th+.05*sd, .19)**2)
    tb = np.arctan2(z_-1.33, .175-ax_); bk_ = tor_ & (y_ > .025)                                       # across the shoulder blades
    add(.0020, bk_*win(r, .09, .055)*win(tb, -.05, .30), rid(tb+.06*sd, .17)**2)
    add(.0026, tor_*win(z_, 1.045, .05)*(.55+.45*np.abs(nn[:, 0])), rid(z_+.010*np.sin(p[:, 0]*30+y_*20+sd*2), .050))   # waist bunching
    tc = np.arctan2(z_-.885, ax_); rc = np.hypot(ax_, z_-.885)                                          # crotch: short radial pulls up and out
    add(.0022, (tor_ | leg_)*(np.abs(y_) > .02)*win(rc, .065, .035)*win(tc, .75, .35), rid(tc+.08*sd, .22)**2)
    add(.0046, leg_*win(z_, .20, .065), rid(z_+.010*np.sin(psi*2+sd*2), .045))                            # stacking above the ankle cuffs
    add(.0040, arm_*win(ax_, .64, .05), rid(ax_+.009*np.sin(phi*2+sd*2), .040))                         # stacking above the wrist cuffs
    add(.0030, leg_*bkw*win(z_, .72, .09), rid(z_*.88+(ax_-xcl)*.47, .080))                              # drape on the back of the thigh
    m = is_("under", "pad") & ~is_("pad") | is_("under"); NEU = np.array((.66, .66, .66))
    put(m, NEU, (.95+.06*fbm(p, 2.5, 21))*(1-np.clip(VN, 0, 1)*.42+np.clip(CN, 0, 1)*.10)*np.where(seam, .52, 1)); h[m] = (Fh-seam*.0022)[m]; rough[m] = .74; tm[m] = 1
"""
assert _t.count(OLD_UNDER) == 1
_t = _t.replace(OLD_UNDER, NEW_UNDER)
_t = _t.replace('''     ('["CF_AmmoCase", "CF_Locker_Standing", "CF_Locker_Down"]', 'list(I["res"])')]''',
                '''     ('["CF_AmmoCase", "CF_Locker_Standing", "CF_Locker_Down"]', 'list(I["res"])'),
     ('res = I["res"][fam]; n = res*SS', 'res = int(os.environ.get("SUIT_RES", I["res"][fam])) if fam == "PL_UnderSuit" else I["res"][fam]; n = res*SS'),
     ('px = D[fam if fam != "CF_AmmoCase" else "CF_AmmoCase_Open"]["px_per_m"]', 'px = D[fam]["px_per_m"]*res/I["res"][fam]')]''')
assert 'SUIT_RES' in _t
exec(compile(_t, HERE + "/paint_undersuit6.py", "exec"))
