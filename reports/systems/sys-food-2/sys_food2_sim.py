# SYS-FOOD-2: the full food system against the evenings, a fight, a climb, a 300 m walk and the blizzard. Every food number is a proposal.
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "sys-food-1"))
from sys_food1_sim import shiver, evening, run, K, HX
# name: (hot degrees, hot stamina/s, hot health, hot s), (cold: 0 degrees, stamina/s, health, s)
FOOD = {"tin": ((4, 2, 40, 90), (0, 1, 20, 45)), "ration bar": ((2, 1.5, 30, 90), (0, 1.5, 25, 75)),
        "officer's ration": ((4, 2, 60, 240), (0, 1, 30, 120)), "fish": ((4, 2, 40, 90), (0, .5, 10, 45))}
HEAL, FREE, HALF, MPS = 0.5, 0.67, 50.0, 1.67          # food health/s; the fire's health/s today; the fire's new cap; walking m/s in snow
DT = 0.05
def climb(st, last, delay=0):
    s, t = 100.0, 0.0
    while s > 0: s -= (6.5 - (st if t + delay < last else 0)) * DT; t += DT
    return t
def walk(felt, metres, C, last):                       # felt = after clothes; returns warmth left, metres where the bar empties, cold health lost
    w = 100.0; t = 0.0; hp = 0.0; empty = shv = None; T = metres / MPS
    while t < T:
        l = max(0, -K * (felt + (C if t < last else 0)))
        if w <= 0: hp += l * HX * DT
        else: w = max(0, w - l * DT)
        if w < 45 and shv is None: shv = t * MPS
        if w <= 0 and empty is None: empty = t * MPS
        t += DT
    return "warmth %.0f, shivers at %s m, empty at %s m, health -%.0f" % (w, shv and round(shv), empty and round(empty), hp)
def heal(h, points, cap):                              # at a fire: free up to the cap, then the meal's points
    t = max(0, cap - h) / FREE; h = max(h, cap); g = min(points, 100 - h); return round(h + g), round(t + g / HEAL)
if __name__ == "__main__":
    print("CLIMB none %.1f" % climb(0, 0), {n: tuple(round(climb(x[1], x[3]), 1) for x in v) for n, v in FOOD.items()})
    print("OPEN, coat +3 (21:00, 23:00, blizzard)", [round(shiver(L, 3, 0, 0)) for L in (1.65, 1.9, 3.0)], {n: [round(shiver(L, 3, v[0][0], v[0][3])) for L in (1.65, 1.9, 3.0)] for n, v in FOOD.items()})
    for nm, felt in (("day flat, coat +3", -3), ("day flat, made clothes +6", 0), ("day high ground, made clothes, -6 (my guess)", -6), ("21:00, made clothes", -1.65 / K + 6)):
        print("WALK 300 m", nm, round(felt, 1)); print("   no food / cold food:", walk(felt, 300, 0, 0))
        for n, v in FOOD.items(): print("  ", n, "hot:", walk(felt, 300, v[0][0], v[0][3]))
    print("FIGHT: ends at 30 health, then at a fire (health, seconds)"); print("   today", heal(30, 0, 100), "| fire to half only", heal(30, 0, HALF))
    for n, v in FOOD.items(): print("  ", n, "hot", heal(30, v[0][2], HALF), "cold", heal(30, v[1][2], HALF))
    print("   healed inside a 20 s fight:", 20 * HEAL)
    for who, lim, fi in (("careful", 45.0, 3), ("greedy", -10.0, 2)):
        rt = [(l[1], l[2], l[3]) for l in run(lim, 0, 0)["log"] if l[1]]
        for f in (None, fi):
            for nm, eb, wt in (("no food or cold tin", (), ()), ("hot, tin set down early", (3,), ()), ("waits 20 s, hot before 3", (2,), (2,))):
                e = evening(rt, 4, 90, eb, wt, f); print("EVENING", who, "+patrol" if f else "", nm, "| cold health", e["hp"], "shiver", e["shiver"], "done", e["done"])
