# The same body as check_walk.py on 18 slopes, with the slope limit at 55 degrees (the game's) and at 89. Writes check_slopes.json here.
#   blender -b --factory-startup -P check_slopes.py -- <walks_seed1_holds_and_way_lost.txt> <scratch folder>
# "to N" = the direction the ground rises to, in the models' own axes (Blender): 0 = +x, 90 = +y. The nose opens towards -y, its right wall is on the +x side.
import os; H_ = os.path.dirname(os.path.abspath(__file__)); s = open(H_+"/check_walk.py", encoding="utf8").read(); i = s.index("w.wexstep=False; E=[]"); exec(compile(s[:i], "check_walk.py", "exec"))
CO0 = co.copy(); PL = plans(); OUT_ = {}; L = {55: math.cos(math.radians(55)), 89: math.cos(math.radians(89))}
SL = [("seed 1", None), ("flat", (0, 0))]+[("%g to %d" % (t, k*45), (math.tan(math.radians(t))*math.cos(k*math.pi/4), math.tan(math.radians(t))*math.sin(k*math.pi/4))) for t in (13.3, 27) for k in range(8)]
def run(kind, lim, ways, g=None):
    if g is None: co[:] = CO0; a = adj
    else: co[:] = [CO0[0], g[0], g[1], 0, 0, 0]; a = (0, 0, 0)
    w = PX(laid(kind, a)); w.wexstep = False; w.lim = L[lim]; ar = st = 0; at = []
    for s0, pts in ways:
        ok, q, p, T = go(w, s0, pts, 20); ar += bool(ok); k = [x for x in q if x[0] == "STOP"]; st += bool(k); at += [show(k[:1])] if k else []
    return {"arrive": ar, "stop": st, "of": len(ways), "first stops": at[:3]}
# The walks end at (-22.6, -154.3): the log has no foot of his further in, so the ground this body walks on is only known up to there.
for k, lim in (("v03", 55), ("v05", 55), ("v03", 89), ("v05", 89)):
    R = {n: run(k, lim, [(s0, pts) for _, s0, pts in PL[:10]], g) for n, g in SL}; OUT_["%s, limit %d" % (k, lim)] = dict(R, all={"arrive": sum(x["arrive"] for x in R.values()), "stop": sum(x["stop"] for x in R.values()), "of": 180})
    print("SLOPES", k, lim, " ".join("%s %d/%d;" % (n, x["arrive"], x["stop"]) for n, x in R.items()), OUT_["%s, limit %d" % (k, lim)]["all"], flush=True); json.dump(OUT_, open(H_+"/check_slopes.json", "w"), indent=1)
