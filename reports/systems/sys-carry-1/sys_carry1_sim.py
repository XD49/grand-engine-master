# SYS-CARRY-1: what a trip brings home. Reads weights.csv. Limit, places, loads and prices are proposals.
# From the game: walk in snow about 1.67 m/s; carried load -> speed 10 kg 1, 30 kg .75, 50 kg .5 (MoveSettings load);
# stamina .045 a kg over 20 a metre (MoveSettings.asset); sledge 15 kg, pull = weight x (.06 + .3 per m of loose snow) (LoopSettings).
import csv, math, sys
sys.path.insert(0, "../sys-vehicle-1")
from sys_vehicle1_sim import sled
I = {r["id"]: (float(r["weight"]), int(r["stack"])) for r in csv.DictReader(open("weights.csv", encoding="utf-8"))}
LIMIT, MOST, LOAD, WALK, SNOW, HANDLE = 50, 75, 35, 1.67, .2, 5      # HANDLE: s to pick up or put down one load
def wt(k): return sum(I[i][0] * n for i, n in k.items())
def places(k): return sum(math.ceil(n / I[i][1]) for i, n in k.items())
def share(kg): return 1 if kg <= 10 else 1 - (kg - 10) * .0125 if kg <= 50 else .5
KIT = dict(rifle=1, axe=1, rifle_mag=6, injector=2, tin=1, matches=10, clothes=1)
FREE = LIMIT - wt(KIT)
pull = lambda loads: (15 + LOAD * loads) * (.06 + .3 * SNOW)
def trip(m, out, home, loads): return m / out + m / home + 2 * HANDLE * loads
def show(nm, m, trips, out, home, loads):
    t = trips * trip(m, out, home, loads); print("   %-26s %2d trips, %5.1f min, %.1f game days" % (nm, trips, t / 60, t / 1200))
if __name__ == "__main__":
    print("kit %.1f, free %.1f; places in the kit without worn clothes %d" % (wt(KIT), FREE, places(KIT) - 1))
    prep = dict(tin=3, bar=10, matches=10, flare=5, flashbang=5, kindling=20, stick=20); print("extra for a long trip %.1f, %d places" % (wt(prep), places(prep)))
    print("free pack holds: %d sticks = %.1f logs split; sledge with 4 logs = 32 sticks; 4 crates = %d sticks" % (FREE / .5, FREE / .5 / 8, 4 * LOAD / .5))
    print("speed: log in arms %.2f, sledge full %.2f (pull %.1f), stamina a metre %.2f / %.2f" % (WALK * share(35), WALK * share(pull(4)), pull(4), max(0, 35 - 20) * .045, max(0, pull(4) - 20) * .045))
    A, S, O = WALK * share(35), WALK * share(pull(4)), WALK * .6
    print("crash night: 6 pieces, 7 m away"); show("one piece a trip", 7, 6, WALK, WALK, .5); show("all at once", 7, 1, WALK, WALK, 3)
    print("first tree: 8 logs, 130 m"); show("arms", 130, 8, WALK, A, 1); show("sledge", 130, 2, WALK, S, 4)
    loot = dict(metal=50, powder=16, component=10, shotgun=1, shotgun_shells=4, mod=2, coat=1, scrap_cloth=8, tin=3, bar=4, flare=3)
    L = wt(loot); print("wreck loot 600 m: %.1f weight, %d places" % (L, places(loot)))
    show("pack", 600, math.ceil(L / FREE), WALK, WALK, 0); show("pack, over the limit to 75", 600, math.ceil(L / (FREE + 25)), WALK, O, 0)
    show("pack and a crate in arms", 600, math.ceil(L / (FREE + LOAD)), WALK, A, 1); show("sledge and pack", 600, math.ceil(L / (FREE + 4 * LOAD)), WALK, S, 3)
    print("   if there were no top at 75: one slow trip %.1f min" % (trip(600, WALK, O, 0) / 60))
    N = 20 * 4; inp = int((FREE - 3) // 5); c = LOAD // 5; print("stone wall 10 x 2 m: %d blocks, %d weight, 800 m; pack holds %d, a crate %d" % (N, N * 5, inp, c))
    show("pack", 800, math.ceil(N / inp), WALK, WALK, 0); show("pack and a crate in arms", 800, math.ceil(N / (inp + c)), WALK, A, 1); show("sledge and pack", 800, math.ceil(N / (inp + 4 * c)), WALK, S, 4)
    M = 335; e, l, w = sled(4, M, loose=SNOW), sled(4, M + 140, loose=SNOW), sled(4, M + 140, 155, SNOW); print("   sled speeds empty %.1f loaded %.1f towing %.1f; towing 1 empty %.1f" % (e, l, w, sled(4, M, 15, SNOW)))
    show("motor sled", 800, math.ceil(N / (inp + 4 * c)), e, l, 4); show("motor sled towing sledge", 800, math.ceil(N / (inp + 8 * c)), sled(4, M, 15, SNOW), w, 8); show("crawler", 800, math.ceil(N / (inp + 12 * c)), 4, 4, 12)
    print("carry: pack %d, free %.0f, sledge %d, sled+sledge %d, crawler %d" % (LIMIT, FREE, 4 * LOAD, 8 * LOAD, 12 * LOAD))
