# blender -b --factory-startup -P render_cloth.py -- <out> <1|2> signs|mast|far|farmast       ART-CLOTH-2 stills with the cloth of ../v01 or ../v02: close, at 15 m in day fog; far = near file against far file. Blender, not the game
import sys, os; HC2 = os.path.dirname(os.path.abspath(__file__)); AX = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [f"{HC2}/../v0{AX[1]}"]; import spec, torn; cut_ = sys.argv[:sys.argv.index("--")+1]; V_ = AX[1]
def run(p, end, args): sys.argv = cut_+args; sys.path[:0] = [os.path.dirname(p)]; s = open(p, encoding="utf8").read(); globals()["__file__"] = p; exec(compile(s[:s.index(end)], p, "exec"), globals())
if AX[2] in ("signs", "far", "slope"):
    run(HC2+"/../../SmallSigns/v03/render_signs3.py", 'if W3 == "close"', [AX[0], "none"])
    if V_ == "2": sys.path[:0] = [HC2+"/../../SmallSigns/v04"]; import signs4; NN.update(signs3.NAME3)          # the new files: the chute's deeper snow, the soldier 5 cm further out
    if AX[2] == "slope":
        for k in ("chute", "camp"): lay3(k, slope=12.); air3("clear"); aim((-5.5, -7.5, 1.9), (0, 0, 1.2), 55); shoot(f"{OUT}/{k}_slope_{V_}.png")
    if AX[2] == "signs":
        C = dict(camp=((2.6, -1.4), dict(hole=((-.9, -1.75, 1.45), (-.55, .6, 1.15), 50), tear=((1.15, -1.5, 1.5), (.75, .6, 1.2), 50))), chute=((-1.7, -.9), dict(tear=((-.3, -3.0, 1.75), (.75, -.5, 2.6), 55))))
        for k, (man, cams) in C.items():
            lay3(k); body(*man, .4); air3("clear")
            for n, (c, t, f) in cams.items(): aim(c, t, f); shoot(f"{OUT}/{k}_{n}_{V_}.png")
            air3("game"); aim((-2., -15, 1.75), (0, 0, 1.6), 45); shoot(f"{OUT}/{k}_15_{V_}.png")
    if AX[2] == "far":
        for k in ("camp", "chute"):
            ds = [int(q) for q in AX[3:]]; O_ = {d: [] for d in ds}
            for t in ALL:
                for f in (0, 1):
                    lay3(k, True, t, bool(f)); air3("game")
                    for d in ds: aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/f{f}_{d}.png") ; os.replace(f"{OUT}/f{f}_{d}.png", f"{OUT}/f_{d}_{f}.png")
                [O_[d].append(change(f"{OUT}/f_{d}_0.png", f"{OUT}/f_{d}_1.png")[2]) for d in ds]
            for d in ds: print("FAR", k, d, "m: worst %.1f" % max(O_[d]), "over 3:", sum(q > 3 for q in O_[d]), "of", len(O_[d]))
else:
    run(HC2+"/../../CrashMast/v06/render_mast6.py", 'if W6 == "look"', [AX[0], "none", "S", "3"])
    if AX[2] == "mast":
        st6(1); q = body(-3.6, 9.2, .4); q.location.z = G(-3.6, 9.2); air("clear"); sync6(); t = G(0, 11.5)
        aim((3.5, 6.5, t+5.5), (3.6, 12, t+8.3), 50); shoot(f"{OUT}/mast_close_{V_}.png"); air("game"); sync6(); aim((6.5, 25.5, G(6.5, 25.5)+1.75), (1.5, 12, t+8.5), 62); shoot(f"{OUT}/mast_15_{V_}.png")
    else:
        W = {}
        for t in [22.5*i for i in range(16)]:
            for f in (0, 1):
                st6(1, t, bool(f), True); day(); sync6()
                for d in map(int, AX[3:]): cy = AT.y-d; aim((AT.x, cy, float(low(np.array(AT.x), np.array(cy))[0])+UP+1.7), (AT.x, AT.y, UP+20), 70); shoot(f"{OUT}/r_{d}_{f}.png")
            for d in AX[3:]: W.setdefault(d, []).append(change(f"{OUT}/r_{d}_0.png", f"{OUT}/r_{d}_1.png")[2])
        for d in W: print("RING S 3", d, "m: worst %.1f" % max(W[d]), "over 3:", sum(q > 3 for q in W[d]))
