# BODY-OWN-1 / UNDER-1 paint.  python paint_undersuit.py <work folder> [family ...]
# The pilot's paint (ArtSource/Props/CrashPilot/v01/paint_pilot.py = crash field frontier paint + dirt) with the A1 heated under-suit's parts:
# slate-blue quilted suit with heating channels, brown leather shoulder caps, olive knit hood / collar / cuffs, grey felt boots, rubber soles,
# wool glove liners, skin in the eye opening, zip, bakelite plug. Writes <work>/tex/<fam>_A / _N / _MS.png (Unity layout).
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + "/../../../.."); CF = ROOT + "/ArtSource/Props/CrashField"
DF = open(CF + "/v04_dirt/paint_dirt.py", encoding="utf8").read(); W_ = os.path.abspath(sys.argv[1]).replace("\\", "/"); os.makedirs(W_ + "/tex", exist_ok=True)
ADD = '''
    wear = fam.startswith("PL_"); z_ = p[:, 2]; ax_ = np.abs(p[:, 0]); arm_ = ax_ > .24; along = np.where(arm_, p[:, 0], z_)
    across = np.where(arm_, np.arctan2(p[:, 2]-1.41, p[:, 1]), np.arctan2(p[:, 1]+.03, p[:, 0]-np.sign(p[:, 0])*.11*(z_ < .95)))
    # A1 suit: slate-blue wool twill, quilted into heating channels that run ALONG the limb and round the body (every 4.2 cm)
    m = is_("under"); ch = np.abs((((np.where(arm_ | (z_ < .93), across*.055/np.pi*8, p[:, 2]/.042*1.0)) % 1)-.5))*2
    put(m, (.225, .245, .27), cl("cloth", .20, 1.0)*(1-.22*step(.86, .98, ch))); h[m] = (fh*.5-step(.80, 1., ch)*.0035)[m]
    k = m & (fbm(p, 9, 120, 2)*.7+fbm(p, 30, 121)*.3 > .62); col[k] = np.array((.30, .315, .33))*(.9+.2*fbm(p, 40, 122))[k][:, None]          # rubbed pale on the folds
    m = is_("pad"); dq = ((((p[:, 1]+p[:, 2])/.032) % 1 < .07) | (((p[:, 1]-p[:, 2])/.032) % 1 < .07)); put(m, (.20, .16, .12), (.85+.3*fbm(p, 18, 7))*(1-.35*dq)); h[m] = (-.002*dq)[m]; rough[m] = .62
    m = is_("rib"); put(m, (.31, .29, .21), cl("knit", .12, 1.3)*(.84+.22*(np.sin(np.where(arm_, across*24, across*40 + 0*z_)) > 0))); h[m] = fh[m]*.5
    m = is_("hood"); put(m, (.31, .29, .21), cl("knit", .10, 1.5)*(.90+.14*(np.sin(p[:, 0]*260) > 0))); h[m] = fh[m]*.4
    m = is_("liner"); put(m, (.30, .28, .24), cl("knit", .08, 1.2)); h[m] = fh[m]*.3
    m = is_("felt"); put(m, (.44, .42, .39), cl("felt", .25, 1.4)); h[m] = fh[m]*.6
    m = is_("sole"); put(m, (.10, .095, .09), .85+.3*fbm(p, 30, 8)); rough[m] = .75
    m = is_("zipper"); put(m, (.10, .10, .10)); t = m & ((p[:, 2]/.0045) % 1 < .5); col[t] = (.42, .41, .38); metal[t] = .7; rough[t] = .4
    m = is_("plug"); put(m, (.07, .06, .055), .9+.2*fbm(p, 30, 9)); rough[m] = .45; pin = m & (p[:, 0] < -.177) & (np.abs(p[:, 2]-.985) < .012) & (np.abs(p[:, 1]+.010) < .010); col[pin] = (.55, .43, .22); metal[pin] = .8
    m = is_("face"); put(m, (.47, .34, .27), .88+.2*fbm(p, 25, 10)); rough[m] = .55
    m = is_("face") & (ao < .62); col[m] *= (.35+.65*step(.30, .62, ao))[m][:, None]                                  # sockets and the brow's shadow, from the bake
'''
SNOW = '''
    if wear: sv = sv-9                                               # his own clothes: the game puts snow on him, not the picture
'''
DF = DF.replace("HERE = os.path.dirname(os.path.abspath(__file__))", f'HERE = r"{CF}/v04_dirt"', 1)
DF = DF.replace("exec(compile(src, SRC", '''a1 = "    # ---- metal\\n"; a2 = "    snow = (sv > thr"; assert src.count(a1) == 1 and src.count(a2) == 1 and src.count("    rime = ~snow & ~hide") == 1
src = src.replace(a1, ADD+a1).replace(a2, SNOW+a2).replace('crew = "Crewman" in fam', 'crew = "PL_" in fam').replace('coat = crew and "NoCoat" not in fam', 'coat = False').replace('OUT = HERE+"/../v04_dirt/tex"', 'OUT = r"''' + W_ + '''/tex"').replace("    rime = ~snow & ~hide", "    rime = (not wear) & ~snow & ~hide").replace("<module>", "")
exec(compile(src, SRC''')
exec(compile(DF, "paint_dirt", "exec"))
