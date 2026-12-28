# SYS-FOOD-2: the full food system against the evenings, a fight, a climb, a 300 m walk and the blizzard. Every food number is a proposal.
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "sys-food-1"))
from sys_food1_sim import shiver, evening, run, K, HX
# name: (hot degrees, stamina/s, seconds), (cold: 0 degrees, stamina/s, seconds). The time runs from the moment he eats.
FOOD = {"tin": ((4, 2, 90), (0, 1, 90)), "ration bar": ((2, 2, 90), (0, 1, 90)), "officer's ration": ((4, 2, 240), (0, 1, 240))}
FOODHP, WARMK, FIRE, MPS = 0.4, 0.04, 17.0, 1.67   # food health/s while fed; health/s per felt degree above 0; felt at a fire (1.75 warmth/s / 0.104); m/s in snow
BITE, PER_S, BREAKER, INJ, INJ_S = 14.0, 3 / 1.0, 45.0, 50.0, 2.5   # first raid: 3 bite tickets, 0.4 s wind-up + 0.6 s rest each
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
def warm(felt): return min(1.0, max(0.0, WARMK * felt))
def heal(h, felt, C=0, last=0, food=False, T=1e9):     # health after T seconds, or seconds to full
    t = 0.0
    while h < 100 and t < T: h += (warm(felt + (C if t < last else 0)) + (FOODHP * food if t < last else 0)) * DT; t += DT
    return round(h), round(t)
if __name__ == "__main__":
    print("CLIMB none %.1f" % climb(0, 0), {n: tuple(round(climb(x[1], x[2]), 1) for x in v) for n, v in FOOD.items()})
    print("OPEN coat", {n: [round(shiver(L, 3, v[0][0], v[0][2])) for L in (1.65, 1.9, 3.0)] for n, v in FOOD.items()})
    print("health in one meal", {n: [round(v[0][2] * FOODHP), round(v[1][2] * FOODHP / 2)] for n, v in FOOD.items()})
    print("RETURN health/s by felt:", {f: round(warm(f), 2) for f in (-6, 0, 4, 10, 17, 20, 23, 30)})
    for nm, felt in (("fire, coat (20)", FIRE + 3), ("fire, bare (17)", FIRE), ("weak fire (8)", 8), ("flat day, made clothes (0)", 0), ("night in the open", -10)):
        print("FROM 30:", nm, "| no food", heal(30, felt, T=600), {n: ("hot", heal(30, felt, v[0][0], v[0][2], True, 600), "cold", heal(30, felt, 0, v[1][2], 0.5, 600)) for n, v in FOOD.items()})
    print("SWARM: bites to die", 100 / BITE, "seconds caught by 3:", round(100 / (BITE * PER_S), 1), "| one injector =", round(INJ / BITE, 1), "bites =", round(INJ / BREAKER, 1), "breaker hits | heals", INJ / INJ_S, "/s against", round(BITE / 2.1, 1), "/s one machine,", round(3 * BITE / 2.1, 1), "/s three machines,", BITE * PER_S, "/s three biting and more waiting | extra seconds when caught:", round(INJ / (BITE * PER_S), 1))
    for gap in (None, 30, 15, 10, 6):                  # the 120 s thaw at the fire; one bite every `gap` s; warmth healing with and without a 5 s wait after a hurt
        n = 0 if not gap else 120 // gap; r = warm(FIRE + 3); print("THAW 120 s, bite every", gap, "s:", n, "bites =", n * BITE, "| fire heals, no wait", round(120 * r), ", with a 5 s wait", round((120 - 5 * n) * r))
    for who, lim, fi in (("careful", 45.0, 3), ("greedy", -10.0, 2)):
        rt = [(l[1], l[2], l[3]) for l in run(lim, 0, 0)["log"] if l[1]]
        for f in (None, fi):
            for nm, eb, wt, last in (("eats on leaving, trip 4", (3,), (), 90), ("eats on arrival 18 s early", (3,), (), 72), ("waits 20 s, trip 3", (2,), (2,), 90)):
                e = evening(rt, 4, last, eb, wt, f); print("EVENING", who, "+patrol" if f else "", nm, "| cold health", e["hp"], "shiver", e["shiver"])
    for felt in (-6, -9.9): print("WALK 300", felt, {n: walk(felt, 300, v[0][0], v[0][2]) for n, v in FOOD.items()}, "| tin eaten 40 s before leaving:", walk(felt, 300, 4, 50))
