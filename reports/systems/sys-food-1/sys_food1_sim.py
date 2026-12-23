# SYS-FOOD-1: three ways for food to work, on the same two evenings, a climb and a run. Coat +3 is on (decided 12-23).
# Rates from the game: 0.104 warmth/s a degree; climb 6.5/s, holding still 2/s, run 1.667/s, rest +5/s after 2 s, bar 100, health 1.5 x the loss.
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "sys-wreck-1"))
from sys_wreck1_sim import world, run
K, HX, COAT, DT = 0.104, 1.5, 3.0, 0.05
# every number here is a proposal
class Food:
    def __init__(s, kind, heat=1.0): s.k, s.t, s.used, s.heat = kind, 0.0, 0.0, heat
    def step(s, need):                         # -> (degrees, stamina a second) for this DT. need: the body is losing warmth or stamina
        if s.k == "A":                         # hot food: a clock of 30 s x how hot it still was
            s.t += DT; return (8.0, 2.0) if s.t <= 30 * s.heat else (0, 0)
        if s.k == "B":                         # fuel: 40 s of burning, only while the body is losing
            if need and s.used < 40: s.used += DT; return (5.0, 1.5)
            return (0, 0)
        if s.k == "C":                         # loan: 60 stamina now, +8 for 20 s, then 40 s of -3 and stamina back at a third
            s.t += DT; return (8.0, 0) if s.t <= 20 else (-3.0, 0) if s.t <= 60 else (0, 0)
        return (0, 0)
    slump = property(lambda s: s.k == "C" and 20 < s.t <= 60)

def shiver(loss, kind, at=0.0):                # seconds from a full bar to 45, food eaten `at` seconds in
    w = 100.0; t = 0.0; f = Food(kind)
    while w > 45:
        c = f.step(True)[0] if t >= at else 0
        w -= (loss - K * (COAT + c)) * DT; t += DT
    return t
def best(loss, kind): return max((shiver(loss, kind, a), a) for a in range(0, 60, 1)) if kind == "C" else (shiver(loss, kind), 0)

def climb(kind, at=0.0, start=100.0, cost=6.5):
    st, t = start, 0.0; f = Food(kind); given = False
    while st > 0 and t < 400:
        r = 0
        if kind and t >= at:
            if kind == "C" and not given: st = min(100, st + 60); given = True
            r = f.step(True)[1]
        st = min(100, st - (cost - r) * DT); t += DT
    return t
def bclimb(kind, start=100.0, cost=6.5): return max(climb(kind, a, start, cost) for a in range(0, 61)) if kind == "C" else climb(kind, 0, start, cost)

def rest_needed(kind, total=30.0):             # `total` s of climbing with one ledge after 15 s: how long he must stand there
    for k in range(0, 1200):
        rest = k * 0.1; st, t, f, ok, given = 100.0, 0.0, Food(kind), True, False
        while t < total + rest:
            up = t < 15 or t >= 15 + rest
            if kind == "C" and not given and t >= 10: st = min(100, st + 60); given = True
            r = f.step(up or st < 100)[1] if kind and (kind != "C" or given) else 0
            if up: st -= (6.5 - r) * DT
            else:
                back = 5.0 if t - 15 >= 2 else 0.0
                st = min(100, st + (back / 3 if f.slump else back) * DT + r * DT)
            t += DT
            if st < 0: ok = False; break
        if ok: return rest
    return None

G = world(); base, gm, hm, REF = G["loss"], G["gm"], G["hm"], G["REFILL"]
def evening(route, kind, fight=None):          # eats when an outing would drop him under 45; A must have warmed 15 s by a fire first
    s, w, coat, hp, tins, warm, ate = 0.0, 100.0, 0.0, 0.0, 0, 0.0, []; f = None; shv = 0.0; low = 100.0; warm_s = 0.0
    for n, (names, end, dur) in enumerate(route):
        t = dur + (20 if fight == n else 0)
        cold = 100 - sum(max(0, base(s + i) - K * coat) for i in range(int(t)))
        can = kind and tins and cold < 45 and (kind != "A" or warm >= 15)
        at = {"A": 0, "B": 0, "C": max(0, t - 20)}.get(kind, 0)
        x = 0.0
        while x < t:
            if can and x >= at: f = Food(kind); tins -= 1; ate.append(hm(gm(s + x))); can = False
            if not coat and any("coat" in a for a in names) and x > t * 0.6: coat = COAT
            c = f.step(True)[0] if f else 0
            l = max(0.0, base(s + x) - K * (coat + c))
            if c < 0: l = max(0.0, base(s + x) - K * coat) - K * c
            if w <= 0: hp += HX * l * DT
            else: w = max(0.0, w - l * DT)
            shv += DT * (w < 45); low = min(low, w); x += DT
        tins += sum(a == "hold: crewman, coat" for a in names[:1]) + sum("pilot" in a for a in names)
        s += t; q = 0.0
        while w < 100: w += (REF + K * (coat + (f.step(False)[0] if f else 0))) * DT; q += DT; s += DT
        warm = q if tins else 0
    return dict(hp=round(hp), shiver=round(shv), low=round(low), ate=ate, tins=tins, done=hm(gm(s)))

if __name__ == "__main__":
    N = (("no food", None), ("A hot", "A"), ("B fuel", "B"), ("C loan", "C"))
    for nm, L in (("21:00", 1.65), ("23:00", 1.9), ("blizzard", 3.0)):
        print(nm, " | ".join("%s %.1f s" % (n, best(L, k)[0]) for n, k in N))
    print("climb from full:", " | ".join("%s %.1f" % (n, bclimb(k)) for n, k in N))
    print("climb, starting at 71 (warmth 14):", " | ".join("%s %.1f" % (n, bclimb(k, 71)) for n, k in N))
    print("hang still from full:", " | ".join("%s %.1f" % (n, bclimb(k, 100, 2.0)) for n, k in N))
    print("run from full:", " | ".join("%s %.1f" % (n, bclimb(k, 100, 1.667)) for n, k in N))
    print("30 s climb, rest on one ledge:", " | ".join("%s %s" % (n, rest_needed(k)) for n, k in N))
    print("the Lead's first idea, faster refill only: climb 15.4 (no refill on a wall); rest x2:", 2 + 95 / 5, "->", 2 + 95 / 10)
    for sh in (1, .5, .3): print("A at heat", sh, "21:00 seconds", end=" "); f0 = 1.65 - K * COAT; d = 30 * sh; a = (f0 - K * 8) * d; print("%.1f" % (d + (55 - a) / f0), "climb %.1f" % (min(d, 1e9) + (100 - 4.5 * d) / 6.5 if 4.5 * d < 100 else 100 / 4.5))
    CF = 100 / (240 * 1.9 / K)
    print("tin cools: % a second per degree of cold", round(CF * 1, 4) if 0 else round(CF, 5), {f: (round(100 / (CF * f)), max(0, round(100 - CF * f * 240))) for f in (5, 10, 18.3, 29)}, "= (s to cold, % left after 4 min)")
    for who, lim, fi in (("careful", 45.0, 3), ("greedy", -10.0, 2)):
        r = run(lim, 0, 0); rt = [(l[1], l[2], l[3]) for l in r["log"] if l[1]]
        for fg in (None, fi):
            for n, k in N: print(who, "+patrol" if fg else "", n, evening(rt, k, fg))
