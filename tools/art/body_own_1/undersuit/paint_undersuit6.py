# BODY-OWN-1 / UNDER-5 paint (UNDER-4's with the cap rim and stitches on the new teardrop cap; UNDER-4 was UNDER-3's, lids: no pink within 3.2 cm of the eye).   python paint_undersuit3.py <work folder> [family ...]   -> <work>/tex/<fam>_A/_N/_MS.png + _T (tint mask)
# The crash-field frontier painter (ArtSource/Props/CrashField/v03_frontier/paint_frontier.py) WITHOUT the dirt pass and WITHOUT the washed-out
# range: a clean, bright quilted suit. Quilting = stitched channels with a puff between them (albedo + height), piped side seams in the trim colour,
# wear only at knees, elbows and cuffs. Skin (face, scalp stubble, feet) = the CC0 MakeHuman 1.1 skin photo carried through the guide meshes that
# make_undersuit2.py saved (guide_<fam>.npz: the fitted hm08 surface with its own UVs); eyes painted on the eyeballs.
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + "/../../../.."); FR = ROOT + "/ArtSource/Props/CrashField/v03_frontier"
W_ = os.path.abspath(sys.argv[1]).replace("\\", "/"); os.makedirs(f"{W_}/" + os.environ.get("UNDER_TEXDIR", "tex"), exist_ok=True)
SKIN = os.environ.get("UNDER_SKIN", "D:/Game Dev/art-out/body-own-1/src/mh_skins/middleage_lightskinned_male_diffuse.png")   # UNDER-4: other CC0 faces by env
TEXD = os.environ.get("UNDER_TEXDIR", "tex")
ADD = """
    wear = fam.startswith("PL_"); z_ = p[:, 2]; y_ = p[:, 1]; ax_ = np.abs(p[:, 0]); arm_ = (ax_ > .235) & (z_ > 1.2); leg_ = z_ < .90; tor_ = ~arm_ & ~leg_; tm = np.zeros(len(p))
    # ONE neutral suit: value only; the game tints it per player through the _T mask (suit cloth = 1; trims, leather, zip, skin = 0)
    zc = 1.44-(ax_-.2)*.06; a_arm = np.arctan2(z_-zc, y_); a_leg = np.arctan2(y_+.01, ax_-.118)
    u = np.where(arm_, a_arm*.05, np.where(leg_, a_leg*.065, np.where(np.abs(nn[:, 0]) > .72, y_, p[:, 0]))); v = np.where(arm_, ax_, z_)
    front, back = y_ < -.035, y_ > .030; L_ = lambda d, w=.0035: np.abs(d) < w
    xp = .095+.30*np.maximum(0, z_-1.25)
    seam = (tor_ | leg_) & L_(y_+.012) & (ax_ > .05)                                                    # side seams, inside and outside leg seams
    seam |= tor_ & (front | back) & L_(ax_-xp) & (z_ > .99) & (z_ < 1.47)                               # princess seams, front and back
    seam |= tor_ & front & L_(z_-(1.36-.25*ax_)) & (ax_ > .012); seam |= tor_ & back & L_(z_-(1.40+.20*ax_))   # chest and back yokes, angled
    seam |= tor_ & L_(ax_-(.18-(z_-1.33)*.53), .004) & (z_ > 1.33) & (z_ < 1.50)                        # raglan sleeve seams
    seam |= tor_ & front & L_(z_-(.93+.45*ax_)) & (ax_ < .17) & (ax_ > .012)                            # front hip yoke, a V to the crotch
    seam |= arm_ & L_(y_+.004) & (z_ > zc)                                                              # sleeve top seam
    ab = np.abs(np.arctan2(z_-zc, y_)); de = np.sqrt(((ax_-.458)/.055)**2+(ab/1.0)**2); elbow = arm_ & (de < 1); seam |= arm_ & (np.abs(de-1) < .07)
    af = np.abs(np.arctan2(ax_-.118, -(y_+.01))); dk = np.sqrt(((z_-.49)/.075)**2+(af/1.0)**2); knee = leg_ & (dk < 1); seam |= leg_ & (np.abs(dk-1) < .06)
    ch = (u/.022) % 1; cd = ((u+v)/.020) % 1; ch = np.where(elbow | knee, np.minimum(cd, ((u-v)/.020) % 1), ch)   # heating channels; diamonds in the elbow and knee panels
    puff = np.sin(np.pi*ch); stitch = (ch < .07) | (ch > .93)
    m = is_("under", "pad") & ~is_("pad") | is_("under"); NEU = np.array((.66, .66, .66))
    put(m, NEU, cl("cloth", .14, .35)*(.90+.10*puff)*np.where(stitch, .80, 1)*np.where(seam, .52, 1)); h[m] = (puff*.0025-stitch*.0008-seam*.0022)[m]; rough[m] = .72; tm[m] = 1
    k = m & (elbow | knee); col[k] *= (1.06+.10*fbm(p, 30, 140, 2))[k][:, None]                          # rubbed a little paler where it bends
    m = is_("pad"); xq = (ax_-.222)/.080; yq = (y_+.004)/.064; t_ = np.arctan2(yq, xq)                  # UNDER-5: the cap's teardrop (make_undersuit5.caps)
    for _ in range(2): c_ = np.cos(t_); ci_ = np.maximum(0, -c_); f_ = 1-.22*np.maximum(0, c_)-.50*ci_*ci_; t_ = np.arctan2(yq/f_, xq)
    r_ = np.sqrt(xq**2+(yq/f_)**2)
    put(m, (.30, .195, .12), (.86+.28*fbm(p, 22, 141))*(1+(tri("felt", .3)-1)*.25)); rough[m] = .52; h[m] = (-.0012*(L_(ax_-.195, .002) | L_(ax_-.250, .002)))[m]
    col[m & (r_ > .93)] *= .62; th = m & (np.abs(r_-.86) < .03) & (((t_*26/np.pi) % 1) < .55); col[th] = (.62, .56, .44); h[th] = .0008   # stitched rim
    m = is_("rib"); kn = (np.sin(np.arctan2(y_, p[:, 0])*60+p[:, 0]*300) > 0); put(m, (.13, .13, .14), cl("knit", .10, .8)*(.84+.22*kn)); h[m] = .0015*kn[m]
    cuff = m & ((z_ < .2) | (ax_ > .70)) & (fbm(p, 20, 131, 2) > .5); col[cuff] = col[cuff]*.75+.25*(col[cuff].mean(1, keepdims=True)*1.3+.05)
    m = is_("glove"); put(m, (.13, .13, .14), cl("knit", .07, .6)*(.92+.08*fbm(p, 40, 132))); h[m] = fh[m]*.15; rough[m] = .8
    m = is_("zipper"); put(m, (.10, .10, .10)); tz = m & ((z_/.0045) % 1 < .5); col[tz] = (.55, .54, .50); metal[tz] = .8; rough[tz] = .35
    m = is_("plug"); put(m, (.07, .06, .055), .9+.2*fbm(p, 30, 9)); rough[m] = .45; pin = m & (p[:, 0] < -.177) & (np.abs(z_-.985) < .012) & (np.abs(y_+.010) < .010); col[pin] = (.62, .48, .22); metal[pin] = .85
    for gname, gpart in ((fam, "skin"), (fam+"_ear", "ear")):
      if not os.path.exists(f"{W}/guide_{gname}.npz") or not is_(gpart).any(): continue
      if True:                                                       # skin photo through the guide (nearest point on the fitted hm08 surface -> its UV)
        from scipy.spatial import cKDTree
        G = np.load(f"{W}/guide_{gname}.npz"); GP, GU = G["pos"].astype(float), G["uv"].astype(float); ph_ = np.asarray(Image.open(SKIN).convert("RGB"), float)/255
        m = is_(gpart); q = p[m].copy()
        if "Head" in fam and gpart == "skin": q[:, 0] = -np.abs(q[:, 0])            # one clean half, mirrored (the photo's right cheek carries a UV-seam crack on our head)
        _, cand = cKDTree(GP.mean(1)).query(q, 8); best = np.full(len(q), 9.); uv_ = np.zeros((len(q), 2))
        for j in range(8):
            a, b, c3 = (GP[cand[:, j], k] for k in range(3)); e0, e1, d_ = b-a, c3-a, q-a
            d00, d01, d11, d20, d21 = (e0*e0).sum(1), (e0*e1).sum(1), (e1*e1).sum(1), (d_*e0).sum(1), (d_*e1).sum(1); den = np.maximum(d00*d11-d01*d01, 1e-12)
            vv = ((d11*d20-d01*d21)/den).clip(0, 1); w = ((d00*d21-d01*d20)/den).clip(0, 1); s_ = np.maximum(vv+w, 1); vv, w = vv/s_, w/s_; uu = 1-vv-w
            dist = np.linalg.norm(a*uu[:, None]+b*vv[:, None]+c3*w[:, None]-q, axis=1); ok = dist < best; best[ok] = dist[ok]
            U3 = GU[cand[:, j]]; uv_[ok] = ((U3[:, 0]*uu[:, None]+U3[:, 1]*vv[:, None]+U3[:, 2]*w[:, None])*.85+U3.mean(1)*.15)[ok]   # pulled inside its island: no bleed from the photo's UV seams
        Hh, Ww = ph_.shape[:2]; sk = ph_[((1-uv_[:, 1])*(Hh-1)).astype(int).clip(0, Hh-1), (uv_[:, 0]*(Ww-1)).astype(int).clip(0, Ww-1)]*1.05
        if "Feet" in fam: gr = step(.0012, .0035, best); sk *= (1-.5*gr)[:, None]; hh = h[m]; hh -= .0015*gr; h[m] = hh        # grooves where the fused toes bridge a gap
        col[m] = sk; rough[m] = .55
        print("SKIN", fam, "guide miss mm p50/p95", *np.round(np.percentile(best, [50, 95])*1000, 1))
        if os.path.exists(f"{W}/head_info.json") and "Head" in fam and gpart == "skin":
            REF = np.median(col[m], 0)
            for ec in json.load(open(f"{W}/head_info.json"))["eyes"].values():
                d3 = p-np.array(ec); r3 = np.linalg.norm(d3, axis=1); cs = -d3[:, 1]/np.maximum(r3, 1e-6)
                lid = is_("skin") & (r3 >= .0135) & (r3 < .024); lu = col[lid].mean(1, keepdims=True); col[lid] = col[lid]*.45+REF*(lu/REF.mean())*.55   # lids: the face's own skin tone, no raw pink
                lid = is_("skin") & (r3 >= .0135) & (r3 < .032); c_ = col[lid]; red = c_[:, 0]-c_[:, 1:].mean(1); r0 = REF[0]-REF[1:].mean()   # UNDER-4: anything pinker than the face round the eye -> face tone
                kk = np.clip((red-r0)/.05, 0, 1)*np.clip((.032-r3[lid])/.008, 0, 1); lu = c_.mean(1, keepdims=True); col[lid] = c_*(1-kk[:, None])+REF*(lu/REF.mean())*kk[:, None]
                k = is_("skin") & (r3 < .0135); col[k] = (.80, .77, .72); col[k & (cs > .86)] = (.33, .27, .19); col[k & (cs > .965)] = (.03, .03, .03); rough[k] = .15
"""
src = open(FR + "/paint_frontier.py", encoding="utf8").read()
R = [("HERE = os.path.dirname(os.path.abspath(__file__))", f'HERE = r"{FR}"'), ('OUT = HERE+"/tex"', f'OUT = r"{W_}/{TEXD}"'),
     ("    # ---- metal\n", ADD + "    # ---- metal\n"), ('crew = "Crewman" in fam', 'crew = "PL_" in fam'), ('coat = crew and "NoCoat" not in fam', "coat = False"),
     ("    g = col.mean(1, keepdims=True); col = g+(col-g)*.75; col = .02+col*.96", "    if not wear: g = col.mean(1, keepdims=True); col = g+(col-g)*.75; col = .02+col*.96"),
     ("    col *= (.50+.50*ao**1.1)[:, None]", "    col *= np.where(is_(\"skin\", \"ear\"), 1.0, (.66+.34*ao**1.1) if wear else (.50+.50*ao**1.1))[:, None]"),
     ('    S = {"A": sheet(col), "X": sheet(np.stack([rough, metal, h], 1))}; k = M.copy()', '    S = {"A": sheet(col), "X": sheet(np.stack([rough, metal, h, tm], 1))}; k = M.copy()'), ('S["X"][~k] = (.8, 0, 0)', 'S["X"][~k] = (.8, 0, 0, 0)'), ('sv(np.dstack([rm[..., 1]]*3+[1-rm[..., 0]]), "MS")', 'sv(np.dstack([rm[..., 1]]*3+[1-rm[..., 0]]), "MS"); sv(np.dstack([rm[..., 3]]*3), "T")'),
     ("    snow = (sv > thr", "    if wear: sv = sv-9\n    snow = (sv > thr"), ("    rime = ~snow & ~hide", "    rime = (not wear) & ~snow & ~hide"),
     ('["CF_AmmoCase", "CF_Locker_Standing", "CF_Locker_Down"]', 'list(I["res"])')]
for a, b in R: assert src.count(a) == 1, a; src = src.replace(a, b)
src = src.replace("import sys, os, json", f"import sys, os, json\nSKIN = {SKIN!r}", 1)
exec(compile(src, FR + "/paint_frontier.py", "exec"))
