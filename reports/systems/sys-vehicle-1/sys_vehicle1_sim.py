# Speeds are on coal (full pull) unless a line says logs.
# SYS-VEHICLE-1: what a ride costs in warmth, how far it reaches, and two builds of one frame. All vehicle numbers are proposals.
# From the game: wind chill (Snow/Felt.cs), 0.104 warmth/s a degree, shiver at 45, one game hour 75 s (a day is 30 real minutes: 20 light, 10 night), loose snow drag 0.3 per m (LoopSettings.sledgeMuPerM),
# a walk in snow about 1.67 m/s, breaker charge 12 m/s for 34 m, a bite 14 with a 1 s cycle and 3 biting at once.
import math
K, DAY_S, WALK = 0.104, 24 * 75, 1.67
def chill(air, v):
    k = v * 3.6
    if k < 4.8 or air > 10: return air
    p = k ** .16; return 13.12 + .6215 * air - 11.37 * p + .3965 * air * p
AIR = -6.0                                   # the day in the game since 19 Dec (cold_rules.py)
LIMIT = {3: 0, 6: 2, 9: 4}                   # approved 24 Dec: made clothes (+6) keep out wind up to 2 m/s, the suit (+9, a proposal) up to 4; the bite is whole 1 m/s later
def bite(v, gear): L = LIMIT.get(gear, 2); return 1. if L == 0 else min(1., max(0., v - L))
def ride(v, gear, heat=0): f = AIR + (chill(AIR, v) - AIR) * bite(v, gear) + gear + heat; d = max(0, -f * K); t = 55 / d if d else 9e9; return f, d, t, t * v
G, TRACK, SNOWMU, GRIP = 9.81, .12, .30, .50   # proposals: track drag on packed snow, extra per m of loose snow, grip of the track
def sled(kw, kg, tow=0, loose=.1, cap=10, grip=GRIP, up=0):
    a = math.radians(up); mu = TRACK + SNOWMU * loose; tm = .06 + SNOWMU * loose
    need = G * (kg * (mu * math.cos(a) + math.sin(a)) + tow * (tm * math.cos(a) + math.sin(a)))
    if need > grip * kg * G * math.cos(a): return 0.0
    return min(cap, kw * 1000 / need)
def steep(kw, kg, tow=0, loose=.1, grip=GRIP):
    a = 0
    while a < 45 and sled(kw, kg, tow, loose, 99, grip, a) > 1.5: a += .5
    return a
if __name__ == "__main__":
    for r in (2200, 4000): print("one way", r, "m: walk %.1f min = %.1f game days," % (r / WALK / 60, r / WALK / DAY_S), "at 8 m/s %.1f min, at 4 m/s %.1f min" % (r / 8 / 60, r / 4 / 60))
    for v in (0, 2, 4, 5.6, 8, 10):
        for g in (3, 6, 9): print("ride %4.1f m/s clothes +%d: feels %.1f, loses %.2f/s, shiver after %.0f s, %.0f m" % ((v, g) + ride(v, g)))
    for g, h in ((6, 0), (9, 0), (6, 6)):     # the 2.2 km road at 5.6 m/s, no stop: warmth empty, then health falls 1.5 x as fast (cold_rules.py)
        d = ride(5.6, g, h)[1]; T = 2200 / 5.6; e = 100 / d if d else 9e9; hp = 100 - max(0, T - e) * d * 1.5
        print("2.2 km at 5.6 m/s, clothes +%d, heater +%d: warmth empty after %.0f m, %s" % (g, h, min(9e9, e) * 5.6, "dead after %.0f m" % ((e + 100 / d / 1.5) * 5.6) if hp <= 0 else "arrives with %.0f warmth, %.0f health" % (max(0, 100 - T * d), min(100, hp))))
    R, KW, SLED = 90, 4, 180                 # rider kg, engine kW, bare sled kg
    A, B = SLED + R + 20 + 50 + 5, SLED + R + 30 + 15 + 20   # raider: mount, plating, light. hauler: heater, rack, winch
    for nm, m in (("bare", SLED + R), ("Raider", A), ("Hauler empty", B), ("Hauler 4 logs", B + 140)):
        v = sled(KW, m, loose=.3); print("%-14s %d kg: packed %.1f m/s, 0.3 m loose %.1f, 0.6 m loose %.1f, steepest %.0f deg (0.3 loose %.0f)" % (nm, m, sled(KW, m, loose=0), v, sled(KW, m, loose=.6), steep(KW, m, loose=0), steep(KW, m, loose=.3)))
        print("      + sledge with 4 logs in tow: packed %.1f, steepest %.0f" % (sled(KW, m, 155, 0), steep(KW, m, 155, 0)))
        for h in (0, 6): f, d, t, r = ride(v, 6 + h); print("      made clothes, heater +%d: feels %.1f, shiver after %s" % (h, f, "never" if d == 0 else "%.0f s, %.0f m" % (t, r)))
    for nm, m in (("Raider", A), ("Hauler 4 logs", B + 140)): print(nm, "up 10 / 15 deg in 0.3 m loose: %.1f / %.1f m/s" % (sled(KW, m, loose=.3, up=10), sled(KW, m, loose=.3, up=15)))
    for deg in (10, 15): print("up %d deg: swarm %.1f m/s, loaded Hauler with the sledge in tow %.1f" % (deg, 1.5 * 1.45 * (1 - .8 * math.tan(math.radians(deg))), sled(KW, B + 140, 155, .3, up=deg)))
    print("monorail: 2.2 km = %d pylons, %d loads, %.1f crawler trips; 600 m of height: rail at 40 deg, 5 m/s %.1f min; on foot on an even 20 deg path %.1f min" % (math.ceil(2200 / 30), 2 * math.ceil(2200 / 30), 2 * math.ceil(2200 / 30) / 12, 600 / math.sin(math.radians(40)) / 5 / 60, 600 / math.sin(math.radians(20)) / WALK / 60))
    mag, rps, dmg, rel, box = 45, 10, 10, 2, 10  # LoopGun rifle; box = magazines in one ammo box
    for nm, share, k in (("rifle in hand", 1, 1), ("turret by itself", .25, 1), ("turret, 4x mods", .25, 4)):
        t = mag / (rps * share) + rel
        print("%-17s %3.0f damage/s, a 40-health body every %.1f s, %d magazines last %.0f s" % (nm, mag * dmg * k / t, 40 / (mag * dmg * k / t), box, box * t))
    # turret by itself on fuel: game hours one load lasts, share of its full strength; it holds 2 loads; a day is 30 real minutes, the night 10 of them = 8 game hours
    hour, night = 30 * 60 / 24, 8; full = mag * dmg / (mag / (rps * .25) + rel)
    for nm, h, s in (("logs", 2, .5), ("coal", 8, 1), ("oil", 12, 1)):
        print("turret on %-4s one load %2d h = %3.0f s, full %2d h, a %d h night %.2f loads, %d refills, %.0f damage/s" % (nm, h, h * hour, 2 * h, night, night / h, max(0, math.ceil(night / (2 * h)) - 1), full * s))
    # one load is about 35 real kg here, for the pull. The pack scale of SYS-CARRY-1 calls the same load 200. They are two scales, not two loads.
    # fuel, one load of about 35 kg: name, share of the pull, times the range of logs (picked for play: logs 1, coal 2, oil 3)
    for nm, pull, far in (("logs", .7, 1), ("coal", 1, 2), ("oil", 1, 3)):
        k = KW * pull; f = lambda u: sled(k, B + 140, loose=.3, up=u)
        print("%-4s 4.4 km: sled %.1f loads, crawler %.1f, with a night %.1f of 12; Raider %.1f m/s, loaded Hauler %.1f, up 10 / 15 deg %.1f / %.1f, steepest loaded %.1f" % (nm, 4.4 / 2 / far, 8.8 / far, (8.8 + 8) / far, sled(k, A, loose=.3), f(0), f(10), f(15), steep(k, B + 140, loose=.3)))
    for kg, lab in ((155, "sledge 4 logs"),):
        for up in (0, 10):
            for lo in (0, .2): print("hand sledge pull", up, "deg loose", lo, "%.0f kg" % (kg * (.06 + .3 * lo + math.sin(math.radians(up)))))
    for hp in (200, 300, 800): print("frame", hp, "hp: bites", math.ceil(hp / 14), "seconds with 3 biting %.1f" % (hp / 42))
