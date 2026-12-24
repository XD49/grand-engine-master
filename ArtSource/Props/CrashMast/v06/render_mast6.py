# blender -b --factory-startup -P render_mast6.py -- <out> look|day|ring <S|X> <rise> [distances]      the mast with the new cloth, beside v05's. Blender, not the game
import sys, os; HE6 = os.path.dirname(os.path.abspath(__file__)); ARG6 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HE6, HE6+"/../v05"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[ARG6[0], "none"]+ARG6[2:4]
from render_mast5 import *; import mast2, mast3, mast4; OLDRAG = mast2.rag; import mast6, torn
CM6 = {"Cloth_Torn_B": torn.material("Cloth_Torn_B", fm)}; W6, MODE6 = ARG6[1], [1]; mk5 = mast5.make5
def sync6():
    fogsync(); a, c = MATS["snow"].node_tree, CM6["Cloth_Torn_B"].node_tree
    for n in a.nodes:
        k = c.nodes.get(n.name)
        if k and n.type == "VALUE": k.outputs[0].default_value = n.outputs[0].default_value
        if k and n.type == "EMISSION": k.inputs[0].default_value = n.inputs[0].default_value; k.inputs[1].default_value = n.inputs[1].default_value
def mk(k, r, mats, link, dist=False):
    mast2.rag = mast6.note if MODE6[0] else OLDRAG; T, li, so = mk5(k, r, mats, link, dist)
    if MODE6[0]: c = torn.cloth_obj(mast6.cloths(k, r, dist), "cloth", CM6, link); T = [T[0]]+T[1:]+[c]
    return T, li, so
def st6(new, turn=0, d=False, flat=False):
    MODE6[0] = new; mast5.make5 = mk; st(1, turn, d, flat)
if W6 == "look":
    for new in (0, 1):
        st6(new); q = body(-3.6, 9.2, .4); q.location.z = G(-3.6, 9.2); air("clear"); sync6(); t = G(0, 11.5)
        for n, c, l, f in (("front", (-3, -10, t+1.5), (2.2, 13, t+8), 62), ("back", (9, 27, t+7.5), (1, 12, t+8.5), 62), ("cloth", (3.5, 3.5, t+4.5), (3.2, 12, t+8.5), 62)): aim(c, l, f); shoot(f"{OUT}/m_{n}_{new}.png")
if W6 == "day":
    def cam8(): day(); sync6(); aim((-30, -300, 1.7), (0, 0, UP+14), 70)
    st(""); cam8(); shoot(f"{OUT}/m_none.png"); n = RAW(f"{OUT}/m_none.png")[:560]
    for new in (0, 1): st6(new); cam8(); shoot(f"{OUT}/m_day{new}.png"); m = np.abs(n-RAW(f"{OUT}/m_day{new}.png")[:560]) >= 3; y, x = np.nonzero(m); print("DAY", LK5, RI5, "new" if new else "old", "300 m: pixels", int(m.sum()), "tall", int(np.ptp(y))+1)
if W6 == "ring":
    W = {}
    for t in [22.5*i for i in range(16)]:
        for f in (0, 1):
            st6(1, t, bool(f), True); day(); sync6()
            for d in map(int, ARG6[4:]): cy = AT.y-d; aim((AT.x, cy, float(low(np.array(AT.x), np.array(cy))[0])+UP+1.7), (AT.x, AT.y, UP+20), 70); shoot(f"{OUT}/r{d}_{t:g}_{f}.png")
        for d in ARG6[4:]: W.setdefault(d, []).append(change(f"{OUT}/r{d}_{t:g}_0.png", f"{OUT}/r{d}_{t:g}_1.png")[2])
    for d in W: print("RING", LK5, RI5, d, "m:", " ".join("%.1f" % q for q in W[d]), "worst %.1f" % max(W[d]), "over 3:", sum(q > 3 for q in W[d]))
