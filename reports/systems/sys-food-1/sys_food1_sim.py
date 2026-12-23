# SYS-FOOD-1: one rule. A tin is heated and eaten at a burning fire. "Fed": +C degrees and +2 stamina a second for LAST seconds away from the fire.
# Rates from the game: 0.104 warmth/s a degree; climb 6.5/s, run 1.667/s, rest +5/s after 2 s, bar 100, health 1.5 x the loss. The coat (+3) is on.
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "sys-wreck-1"))
from sys_wreck1_sim import world, run
K, HX, DT, COAT, HEAT_S, STAM = 0.104, 1.5, 0.05, 3.0, 20.0, 2.0
G = world(); base, gm, hm, REF = G["loss"], G["gm"], G["hm"], G["REFILL"]

def shiver(loss, coat, C, last):               # full bar to 45
    w, t = 100.0, 0.0
    while w > 45: w -= (loss - K * (coat + (C if t < last else 0))) * DT; t += DT
    return t
def wall(walk, last, cost=6.5):                # climbing seconds from a full bar, after `walk` s of walking from the fire
    st, t = 100.0, 0.0
    while st > 0: st -= (cost - (STAM if walk + t < last else 0)) * DT; t += DT
    return t

def evening(route, C, last, eat_before=(), wait=(), fight=None, coat_on=True):
    s, w, coat, hp, shv, out = 0.0, 100.0, 0.0, 0.0, 0.0, []
    for n, (names, end, dur) in enumerate(route):
        if n in wait: s += HEAT_S              # he stands at the fire until the tin is hot
        t = dur + (20 if fight == n else 0); x = 0.0; low = w; fed = n in eat_before
        s0 = s
        while x < t:
            if coat_on and any("coat" in a for a in names) and x > t * 0.6: coat = COAT
            l = max(0.0, base(s + x) - K * (coat + (C if fed and x < last else 0)))
            if w <= 0: hp += HX * l * DT
            else: w = max(0.0, w - l * DT)
            shv += DT * (w < 45); x += DT
        s += t; q = (100 - w) / (REF + K * coat); out.append((hm(gm(s0)), round(t), round(w), round(q), "FED" if fed else "")); w = 100.0; s += q
    return dict(hp=round(hp), shiver=round(shv), done=hm(gm(s)), trips=out)

if __name__ == "__main__":
    for C in (0, 3, 4, 5, 6, 8):
        for last in (60, 90, 120):
            if C == 0 and last > 60: continue
            print("+%d deg %d s:" % (C, last), " ".join("%s %.0f(no coat %.0f)" % (n, shiver(L, 3, C, last), shiver(L, 0, C, last)) for n, L in (("21:00", 1.65), ("23:00", 1.9), ("blizzard", 3.0))))
    print("slower drain x0.7 instead:", " ".join("%s %.0f" % (n, 55 / (.7 * (L - .312))) for n, L in (("21:00", 1.65), ("23:00", 1.9), ("blizzard", 3.0))))
    for last in (60, 90, 120): print("last", last, "climb after a walk of", {k: round(wall(k, last), 1) for k in (0, 15, 30, 45, 60, 68, 75, 90)}, "run", round(wall(0, last, 1.667)))
    for who, lim, fi in (("careful", 45.0, 3), ("greedy", -10.0, 2)):
        r = run(lim, 0, 0); rt = [(l[1], l[2], l[3]) for l in r["log"] if l[1]]; print(who, "ends", [q[1] for q in rt])
        for nm, eb, wt in (("no food", (), ()), ("eats before 4", (3,), ()), ("waits 20 s, eats before 3", (2,), (2,))):
            for f in (None, fi): print("  ", nm, "+patrol" if f else "", evening(rt, 4, 90, eb, wt, f))
