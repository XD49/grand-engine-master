# ART-PILOT-1 paint.  python paint_pilot.py <work folder> [family ...]
# The crash field's own paint (../../CrashField/v03_frontier + v04_dirt) with the pilot's parts added: suit, helmet, goggles, mask, belts, under-clothes.
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); CF = HERE+"/../../CrashField"; DF = open(CF+"/v04_dirt/paint_dirt.py", encoding="utf8").read(); PIL = HERE.replace("\\", "/")
ADD = '''
    wear = fam.startswith("PL_"); quilt = np.zeros(len(p))
    if wear: q_ = np.where(np.abs(p[:, 0]) > .26, np.abs(p[:, 0]), p[:, 2]); quilt = np.abs(((q_/.110) % 1)-.5)*2          # stitched rows across the limb and the body
    m = is_("suit"); put(m, (.375, .362, .335), cl("cloth", .22, 1.1)*(1-.20*step(.84, .98, quilt))); h[m] = fh[m]-(step(.7, 1., quilt)*.006)[m]; k = m & (e < .010) & (not wear); col[k] *= .70
    k = m & (fbm(p, 9, 120, 2)*.7+fbm(p, 30, 121)*.3 > .60); col[k] = np.array((.47, .455, .425))*(.9+.2*fbm(p, 40, 122))[k][:, None]                          # rubbed pale on the folds
    m = is_("strap"); put(m, (.56, .54, .48), (1+(tri("cloth", .10)-1)*.9)*(.80+.3*fbm(p, 9, 4))); k = m & (e < .009); col[k] *= .62
    m = is_("under"); put(m, (.60, .595, .57), cl("knit", .3, 1.4)*(.90+.14*(np.sin(p[:, 2]*150) > 0))); h[m] = fh[m]
    m = is_("sock"); put(m, (.60, .585, .55), cl("knit", .2, 1.4))
    m = is_("helmet"); put(m, (.30, .30, .295), (.82+.36*fbm(p, 9, 6))*(1+(tri("forge", .4)-1)*.6)); rough[m] = .58; k = m & (fbm(p, 14, 123, 2) > .60); col[k] = (.40, .395, .385)
    m = is_("mask"); put(m, (.135, .135, .135), .85+.3*fbm(p, 20, 3)); rough[m] = .62
    m = is_("goggle"); put(m, (.10, .105, .115), .9+.2*fbm(p, 30, 5)); rough[m] = .28
'''
SNOW = '''
    if wear: sv = sv-9                                               # the player's own clothes: the game puts snow on him, not the picture
'''
DF = DF.replace("HERE = os.path.dirname(os.path.abspath(__file__))", f'HERE = r"{PIL}/../../CrashField/v04_dirt"', 1).replace('HERE+"/../v04_dirt/tex"', f'"{PIL}/tex"')
DF = DF.replace("exec(compile(src, SRC", '''a1 = "    # ---- metal\\n"; a2 = "    snow = (sv > thr"; assert src.count(a1) == 1 and src.count(a2) == 1
src = src.replace(a1, ADD+a1).replace(a2, SNOW+a2).replace('crew = "Crewman" in fam', 'crew = "Pilot" in fam or "PL_" in fam').replace('coat = crew and "NoCoat" not in fam', 'coat = crew and "NoSuit" not in fam').replace("<module>", "")
exec(compile(src, SRC''')
exec(compile(DF, "paint_dirt", "exec"))
