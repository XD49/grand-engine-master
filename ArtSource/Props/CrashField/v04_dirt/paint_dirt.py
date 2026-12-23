# Dirt pass on every crash prop.  python paint_dirt.py <work folder> [family ...]
# Runs ../v03_frontier/paint_frontier.py with one more layer, put on after the paint and before the snow. Models and UVs do not change; the pictures drop in by name.
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); SRC = HERE+"/../v03_frontier/paint_frontier.py"
DIRT = '''
    # ---- dirt: where nobody wipes, where hands go, where the fire and the ground reached it
    z = p[:, 2]; crn = np.clip((1-ao)*1.35-.12, 0, 1); n1, n2, n3 = fbm(p, 5, 90), fbm(p, 19, 93), fbm(p, 60, 96, 2); keep = np.abs(col-pale*.92).max(1) < .12; skin = is_("skin")
    def lay(k, rgb, r, md=.0):
        nonlocal col, rough, metal
        k = np.clip(k, 0, 1)*np.where(keep, .2, 1)*np.where(skin, .35, 1); col = col*(1-k[:, None])+np.array(rgb)*(.82+.36*n3)[:, None]*k[:, None]; rough = rough*(1-k)+r*k; metal = metal*(1-k)+md*k
    hard = is_("steel", "lid", "door", "doorin", "inner", "bare", "rail", "mag", "dark") if not crew and fam != "CF_KitBag" else np.zeros(len(p), bool); soft = ~hard
    tall = "Locker" in fam; reach = .42 if tall else .13; MUD, SPL, BNK = ((.400, .285, .185), (.36, .255, .165), (.335, .235, .150)) if not crew and fam != "CF_KitBag" else ((.345, .225, .125), (.27, .175, .100), (.225, .150, .092))   # dried mud is paler than dark steel and darker than cloth
    soot = step(.50, .74, fbm(p, 1.9 if tall else 3.2, 99, 2)*.8+n2*.2)*.62; lay(soot*np.where(hard, .55, .75), (.085, .083, .08), .92)                       # smoke from the crash, in big soft clouds
    grease = step(.56, .70, n1*.5+n2*.5)*(.55*hard+.5*soft); lay(grease, (.105, .095, .085), .42)                                                            # oil: dark and a little wet
    if tall: lay(step(1.0, .35, np.hypot((c[:, 0]+.13)/.10, (c[:, 2]-.95)/.17)+(n2-.5)*.9)*.75*is_("door"), (.10, .09, .08), .40)                             # hands, round the handle
    if fam == "CF_AmmoCase": lay(step(1.0, .4, np.hypot(c[:, 0]/.11, (c[:, 2]-.17)/.06)+(n2-.5)*.9)*.65*hard*(np.abs(f[:, 2]) < .6), (.10, .09, .08), .40)
    mud = step(1.0, .0, z/reach+(n1-.5)*1.5+(n2-.5)*.7); lay(mud*(.80 if tall or crew else .72), MUD, .95)                                    # ground thrown up from below, dried
    spl = (step(.66, .70, fbm(p, 42, 103, 2)) > .5) & (z < reach*2.2); lay(spl*.75, SPL, .95)                                                   # single splashes above it
    bank = step(.16, .62, crn+(n2-.5)*.55+.35*step(.022, .0, e)*hard*(fbm(c, 14, 106) > .5)); lay(bank*.75, BNK, .95)                           # packed into corners and seams
    if crew: lay(step(.52, .66, fbm(p, 7, 109, 2))*.68*soft, (.275, .185, .110), .95)                                                                          # clothes: worn-in stains, broken up
'''
src = open(SRC, encoding="utf8").read(); cut = "    # ---- light that is always there"; assert src.count(cut) == 1
src = src.replace('HERE = os.path.dirname(os.path.abspath(__file__))', 'HERE = os.path.dirname(os.path.abspath(SRC))').replace(cut, DIRT+cut).replace('OUT = HERE+"/tex"', 'OUT = HERE+"/../v04_dirt/tex"').replace('["CF_AmmoCase", "CF_Locker_Standing", "CF_Locker_Down"]', 'list(I["res"])')
exec(compile(src, SRC, "exec"))
