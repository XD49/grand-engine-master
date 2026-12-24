# blender -b --factory-startup -P render15.py -- <out folder>      a long bend with one look of the 15 degree pieces against two looks in turn, then both at the swap
import sys, os; H15 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H15+"/../v14_turn15"]; os.environ["MORE14"] = "../v15_turn15b/CliffTurn15_v15.blend ../v15_turn15b/CliffTurn15Far_v15.blend"; import render14 as RR; from render14 import *
TWO = [True]
def wall(P):
    k = {15: 0, -15: 0}; d = EYE[1]
    for i, (c, h, a) in enumerate(P):
        EYE[1] = 1e9 if i < 2 or i > len(P)-3 else d      # the outer columns stay near in both pictures: this short test wall has open ends, the real one does not
        t = {15: "Turn15_Out", -15: "Turn15_In"}.get(a)
        if t: t += "B" if TWO[0] and k[a] % 2 else ""; k[a] += 1
        for r in range(3): piece(f"Steep_{t}_Row{r+1}" if t else "Steep_"+(MID[r][i % 3] if r < 2 else "Top_"+TOP[i % 10]), c, h, 2*r, 8*r)
        piece("Snow_Cap_"+(t or TOP[i % 10]), c, h, 4, 16)
    EYE[1] = d
RR.wall = wall; OUTB, INB = (0, 0, 0, 15, 15, 15, 15, 15, 15, 0, 0, 0), (0, 0, 0, -15, -15, -15, -15, -15, -15, 0, 0, 0)
if __name__ == "__main__":
    lift(0); R(1920, 1080)
    for nm, seq, e, g in (("out", OUTB, (0, -62, 4), (0, 0, 11)), ("in", INB, (0, -62, 4), (0, 0, 11))):
        for two in (0, 1):
            TWO[0] = two; P = scene(seq); air("clear"); aim(e, g, 85); shoot(f"{OUT}/{nm}_{two}.png"); air("game"); aim(e, g, 85); shoot(f"{OUT}/{nm}_{two}_fog.png")
        TWO[0] = 1
        for i in (4,):
            air("clear"); c, h, a = P[i]; q = math.radians(h+a/2); n = V((-math.sin(q), math.cos(q), 0)); s = V((math.cos(q), math.sin(q), 0)); bd = body(*(c-n*4-s*3)[:2], 0); bd.location.z = .12; aim(tuple(c-n*22+V((0, 0, 4))), tuple(c+V((0, 0, 11))), 70); shoot(f"{OUT}/{nm}_near.png"); aim(tuple(c+n*15-s*9+V((0, 0, 29))), tuple(c+n*3+s*2+V((0, 0, 23.5))), 70); shoot(f"{OUT}/{nm}_top.png")
        for v, an in (("front", 90), ("side45", 45), ("side20", 20) if nm == "out" else ("side65", 65), ("side135", 135)):      # from 20 degrees the In bend shows its open back, which the hill covers in the game
            a = math.radians(an); e2 = (-210*math.cos(a), -210*math.sin(a)-10, 3)
            for t, d in (("near", 1e9), ("far", 1.)):
                scene(seq, e2, d); air("game"); aim(e2, (0, 0, 12), 70)
                for z in (0, 20, 30, 40): lift(z); shoot(f"{OUT}/far_{nm}_{v}_{z}_{t}.png")
            print("SWAP", nm, v, "210 m |", " | ".join("foot %d: %.1f" % (z, change(f"{OUT}/far_{nm}_{v}_{z}_near.png", f"{OUT}/far_{nm}_{v}_{z}_far.png")[2]) for z in (0, 20, 30, 40)), flush=True); lift(0)
