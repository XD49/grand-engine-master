# SYS-CARRY-1: what a trip brings home. Reads weights.csv. Limit, places, loads and prices are proposals. Version 3: limit 500 on Valheim's scale.
# From the game: walk in snow about 1.67 m/s; carried load -> speed 10 kg 1, 30 kg .75, 50 kg .5 (MoveSettings load);
# stamina .045 a kg over 20 a metre (MoveSettings.asset); sledge 15 kg, pull = weight x (.06 + .3 per m of loose snow) (LoopSettings).
import csv, math, sys
sys.path.insert(0, "../sys-vehicle-1")
from sys_vehicle1_sim import sled
I = {r["id"]: (float(r["weight"]), int(r["stack"])) for r in csv.DictReader(open("weights.csv", encoding="utf-8"))}
LIMIT, MOST, PLACES, LOAD, KG, WALK, SNOW, HANDLE = 500, 600, 40, 200, 35, 1.67, .2, 5      # LOAD: pack weight of one load; KG: its weight in the haul and vehicle sums; HANDLE: s to pick up or put down one load
ON = {"rifle", "axe", "clothes", "coat", "pickaxe"}                # worn, or in the two gun places and the tool place: no weight
def wt(k): return sum(I[i][0] * n for i, n in k.items())
def places(k): return sum(math.ceil(n / I[i][1]) for i, n in k.items())
def add(*ks): return {i: sum(k.get(i, 0) for k in ks) for i in {i for k in ks for i in k}}
def share(kg): return 1 if kg <= 10 else 1 - (kg - 10) * .0125 if kg <= 50 else .5
KIT = dict(rifle_mag=6, injector=2, tin=1, matches=10)
FREE = LIMIT - wt(KIT)
pull = lambda loads: (15 + KG * loads) * (.06 + .3 * SNOW)
def trip(m, out, home, loads): return m / out + m / home + 2 * HANDLE * loads
def show(nm, m, trips, out, home, loads):
    t = trips * trip(m, out, home, loads); print("   %-28s %2d trips, %5.1f min, %.1f days of 30 min" % (nm, trips, t / 60, t / 1800))
def fill(nm, k, extra=0): print("%-34s weight %5.1f of %d (%.0f%%), places %d of 30 or 40" % (nm, wt(k), LIMIT, 100 * wt(k) / LIMIT, places(k) + extra))
if __name__ == "__main__":
    HANDS = 3                                                        # two guns and a tool stand in the bar: places, no weight
    prep = dict(tin=3, bar=10, matches=10, flare=5, flashbang=5, kindling=20, stick=20)
    small = dict(powder=16, component=10, shotgun=1, shotgun_shells=4, mod=2, coat=1, scrap_cloth=8, tin=3, bar=4, flare=3)
    small2 = dict(powder=16, component=10, pistol=1, pistol_mag=4, mod=2, coat=1, scrap_cloth=8, tin=3, bar=4, blanket=1, core=1, officer=1, coal=5)
    first = dict(stick=40, kindling=20, cobble=10, reeds=6, tin=2, bar=3, scrap_cloth=8, component=10, powder=5, flare=1, blanket=1, coat=1, metal=8)
    print("kit %.1f, free %.1f" % (wt(KIT), FREE))
    fill("first day", add(KIT, first), HANDS); fill("long trip + one wreck, no metal", add(KIT, prep, small), HANDS); fill("... + a second wreck, no metal", add(KIT, prep, small, small2), HANDS)
    fill("first day + one wreck, no metal", add(KIT, first, small), HANDS)
    room = LIMIT - wt(add(KIT, small)); print("   wreck from home: kit and small loot %.1f, then %d metal; empty pack %d metal" % (wt(add(KIT, small)), room // I["metal"][0], FREE // I["metal"][0]))
    left = LIMIT - wt(add(KIT, prep, small)); print("   after one wreck, room for %.0f metal" % (left // I["metal"][0]))
    fd = LIMIT - wt(add(KIT, first, small)); print("   wreck at the end of the first day: %.0f free, %d metal, %d left, %d more trips on foot" % (fd, fd // I["metal"][0], 40 - fd // I["metal"][0], math.ceil((40 - fd // I["metal"][0]) / (FREE // I["metal"][0]))))
    for L0 in (300, 400, 500, 600): print("   limit %3d: one wreck fills %.0f%%, two %.0f%%, sledge carries %.1f x the free pack" % (L0, 100 * wt(add(KIT, prep, small)) / L0, 100 * wt(add(KIT, prep, small, small2)) / L0, 4 * LOAD / (L0 - wt(KIT))))
    print("free pack: %d sticks, %d metal, %d stone; a crate %d sticks, %d metal, %d stone" % (tuple(FREE // I[i][0] for i in ("stick", "metal", "stone")) + tuple(LOAD // I[i][0] for i in ("stick", "metal", "stone"))))
    A, S, O = WALK * share(35), WALK * share(pull(4)), WALK * .6
    print("first tree: 8 logs, 130 m"); show("arms", 130, 8, WALK, A, 1); show("sledge", 130, 2, WALK, S, 4)
    METAL = 40; L = wt(small) + METAL * I["metal"][0]; print("wreck loot 600 m: small %.1f, with %d metal %.1f" % (wt(small), METAL, L))
    show("pack", 600, math.ceil(L / FREE), WALK, WALK, 0); show("pack, over the limit to 600", 600, math.ceil(L / (FREE + MOST - LIMIT)), WALK, O, 0)
    show("pack and a crate in arms", 600, math.ceil(L / (FREE + LOAD)), WALK, A, 1); n = math.ceil((L - FREE) / (LOAD // I['metal'][0] * I['metal'][0])); show("sledge and pack, %d crates" % n, 600, 1 if n <= 4 else 2, WALK, WALK * share(pull(n)), n)
    N, w = 20 * 3, I["stone"][0]; inp, c = int(FREE // w), int(LOAD // w)
    for m in (300, 800):
        print("stone wall 10 x 2 m: %d blocks, %d weight, %d m; pack holds %d, a crate %d" % (N, N * w, m, inp, c))
        show("pack", m, math.ceil(N / inp), WALK, WALK, 0); show("pack and a crate in arms", m, math.ceil(N / (inp + c)), WALK, A, 1); show("sledge and pack", m, math.ceil(N / (inp + 4 * c)), WALK, S, 4)
        M = 335; e, l, t = sled(4, M, loose=SNOW), sled(4, M + 140, loose=SNOW), sled(4, M + 140, 155, SNOW)
        show("motor sled", m, math.ceil(N / (inp + 4 * c)), e, l, 4); show("motor sled towing sledge", m, math.ceil(N / (inp + 8 * c)), sled(4, M, 15, SNOW), t, 8); show("crawler", m, math.ceil(N / (inp + 12 * c)), 4, 4, 12)
