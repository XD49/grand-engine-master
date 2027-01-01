# BODY-OWN-1 / UNDER-2 paint.   CW=orange|blue|red  python paint_undersuit2.py <work folder> [family ...]   -> <work>/tex_<CW>/<fam>_A/_N/_MS.png
# The crash-field frontier painter (ArtSource/Props/CrashField/v03_frontier/paint_frontier.py) WITHOUT the dirt pass and WITHOUT the washed-out
# range: a clean, bright quilted suit. Quilting = stitched channels with a puff between them (albedo + height), piped side seams in the trim colour,
# wear only at knees, elbows and cuffs. Skin (face, scalp stubble, feet) = the CC0 MakeHuman 1.1 skin photo carried through the guide meshes that
# make_undersuit2.py saved (guide_<fam>.npz: the fitted hm08 surface with its own UVs); eyes painted on the eyeballs.
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + "/../../../.."); FR = ROOT + "/ArtSource/Props/CrashField/v03_frontier"
W_ = os.path.abspath(sys.argv[1]).replace("\\", "/"); CW = os.environ.get("CW", "orange"); os.makedirs(f"{W_}/tex_{CW}", exist_ok=True)
SKIN = "D:/Game Dev/art-out/body-own-1/src/mh_skins/middleage_lightskinned_male_diffuse.png"
ADD = '''
    wear = fam.startswith("PL_"); z_ = p[:, 2]; ax_ = np.abs(p[:, 0]); arm_ = (ax_ > .235) & (z_ > 1.2); leg_ = z_ < .90
    CWS = {"orange": ((.80, .36, .10), (.15, .15, .16)), "blue": ((.10, .27, .60), (.60, .62, .64)), "red": ((.58, .085, .065), (.075, .075, .08))}
    MAIN, TRIM = map(np.array, CWS[CW])
    # quilted channels: rings round the limbs, bands round the body, 5 cm apart; a puff between two stitch lines
    along = np.where(arm_, ax_, z_); t = (along/.05) % 1; puff = np.sin(np.pi*t); stitch = (t < .06) | (t > .94)
    m = is_("under", "pad"); put(m, MAIN, (cl("cloth", .14, .45))*(.80+.20*puff)*np.where(stitch, .62, 1)); h[m] = (puff*.0045-stitch*.0015)[m]; rough[m] = .72
    pipe = m & (np.abs(p[:, 1]+.012) < .004) & ~arm_ & (ax_ > .05); col[pipe] = TRIM*.95; h[pipe] = .003                          # side and leg seams, piped
    top = m & arm_ & (np.abs(p[:, 1]+.004) < .004); col[top] = TRIM*.95; h[top] = .003                                              # sleeve seam
    rub = (m & leg_ & (np.abs(z_-.50) < .06) & (p[:, 1] < -.02)) | (m & arm_ & (np.abs(ax_-.47) < .04))                              # knees and elbows
    rub = rub & (fbm(p, 14, 130, 2) > .45); g_ = col[rub].mean(1, keepdims=True); col[rub] = col[rub]*.62+(g_*1.15+.04)*.38
    m = is_("under", "pad") & (((ax_-.218)/.088)**2+((z_-1.472)/.048)**2 < 1) & (np.abs(p[:, 1]) < .075)   # shoulder cap: one clean oval, not the reduced mesh's faces
    dq = ((((p[:, 1]+p[:, 2])/.030) % 1 < .08) | (((p[:, 1]-p[:, 2])/.030) % 1 < .08)); put(m, TRIM, (.90+.2*fbm(p, 18, 7))*(1-.40*dq)); h[m] = (.002-.003*dq)[m]; rough[m] = .6
    m = is_("rib"); put(m, TRIM, cl("knit", .10, .8)*(.84+.22*(np.sin(np.arctan2(p[:, 1], p[:, 0])*60+p[:, 0]*300) > 0))); h[m] = .0015*(np.sin(np.arctan2(p[:, 1], p[:, 0])*60+p[:, 0]*300) > 0)[m]
    cuff = m & ((z_ < .2) | (ax_ > .70)) & (fbm(p, 20, 131, 2) > .5); col[cuff] = col[cuff]*.7+.3*(col[cuff].mean(1, keepdims=True)*1.2+.05)   # worn cuffs
    m = is_("glove"); put(m, TRIM, cl("knit", .07, .6)*(.92+.08*fbm(p, 40, 132))); h[m] = fh[m]*.15; rough[m] = .8
    m = is_("zipper"); put(m, (.10, .10, .10)); tz = m & ((p[:, 2]/.0045) % 1 < .5); col[tz] = (.55, .54, .50); metal[tz] = .8; rough[tz] = .35
    m = is_("plug"); put(m, (.07, .06, .055), .9+.2*fbm(p, 30, 9)); rough[m] = .45; pin = m & (p[:, 0] < -.177) & (np.abs(p[:, 2]-.985) < .012) & (np.abs(p[:, 1]+.010) < .010); col[pin] = (.62, .48, .22); metal[pin] = .85
    m = is_("hair"); put(m, (.075, .060, .050), .75+.5*fbm(p, 90, 133, 2)); h[m] = fbm(p, 120, 134)[m]*.0015; rough[m] = .85
    if os.path.exists(f"{W}/guide_{fam}.npz"):                      # skin photo through the guide (nearest point on the fitted hm08 surface -> its UV)
        from scipy.spatial import cKDTree
        G = np.load(f"{W}/guide_{fam}.npz"); GP, GU = G["pos"].astype(float), G["uv"].astype(float); ph_ = np.asarray(Image.open(SKIN).convert("RGB"), float)/255
        m = is_("skin"); q = p[m]; _, cand = cKDTree(GP.mean(1)).query(q, 8); best = np.full(len(q), 9.); uv_ = np.zeros((len(q), 2))
        for j in range(8):
            a, b, c3 = (GP[cand[:, j], k] for k in range(3)); e0, e1, d_ = b-a, c3-a, q-a
            d00, d01, d11, d20, d21 = (e0*e0).sum(1), (e0*e1).sum(1), (e1*e1).sum(1), (d_*e0).sum(1), (d_*e1).sum(1); den = np.maximum(d00*d11-d01*d01, 1e-12)
            v = ((d11*d20-d01*d21)/den).clip(0, 1); w = ((d00*d21-d01*d20)/den).clip(0, 1); s_ = np.maximum(v+w, 1); v, w = v/s_, w/s_; u = 1-v-w
            dist = np.linalg.norm(a*u[:, None]+b*v[:, None]+c3*w[:, None]-q, axis=1); ok = dist < best; best[ok] = dist[ok]
            U3 = GU[cand[:, j]]; uv_[ok] = (U3[:, 0]*u[:, None]+U3[:, 1]*v[:, None]+U3[:, 2]*w[:, None])[ok]
        Hh, Ww = ph_.shape[:2]; col[m] = ph_[((1-uv_[:, 1])*(Hh-1)).astype(int).clip(0, Hh-1), (uv_[:, 0]*(Ww-1)).astype(int).clip(0, Ww-1)]*1.05; rough[m] = .55
        print("SKIN", fam, "guide miss mm p50/p95", *np.round(np.percentile(best, [50, 95])*1000, 1))
        if os.path.exists(f"{W}/head_info.json") and "Head" in fam:
            for ec in json.load(open(f"{W}/head_info.json"))["eyes"].values():
                d3 = p-np.array(ec); r3 = np.linalg.norm(d3, axis=1); k = is_("skin") & (r3 < .0135); cs = -d3[:, 1]/np.maximum(r3, 1e-6)
                col[k] = (.72, .68, .62); col[k & (cs > .86)] = (.24, .20, .15); col[k & (cs > .965)] = (.03, .03, .03); rough[k] = .15
'''
src = open(FR + "/paint_frontier.py", encoding="utf8").read()
R = [("HERE = os.path.dirname(os.path.abspath(__file__))", f'HERE = r"{FR}"'), ('OUT = HERE+"/tex"', f'OUT = r"{W_}/tex_{CW}"'),
     ("    # ---- metal\n", ADD + "    # ---- metal\n"), ('crew = "Crewman" in fam', 'crew = "PL_" in fam'), ('coat = crew and "NoCoat" not in fam', "coat = False"),
     ("    g = col.mean(1, keepdims=True); col = g+(col-g)*.75; col = .02+col*.96", "    if not wear: g = col.mean(1, keepdims=True); col = g+(col-g)*.75; col = .02+col*.96"),
     ("    col *= (.50+.50*ao**1.1)[:, None]", "    col *= ((.66+.34*ao**1.1) if wear else (.50+.50*ao**1.1))[:, None]"),
     ("    snow = (sv > thr", "    if wear: sv = sv-9\n    snow = (sv > thr"), ("    rime = ~snow & ~hide", "    rime = (not wear) & ~snow & ~hide"),
     ('["CF_AmmoCase", "CF_Locker_Standing", "CF_Locker_Down"]', 'list(I["res"])')]
for a, b in R: assert src.count(a) == 1, a; src = src.replace(a, b)
src = src.replace("import sys, os, json", f"import sys, os, json\nCW = {CW!r}; SKIN = {SKIN!r}", 1)
exec(compile(src, FR + "/paint_frontier.py", "exec"))
