"""Sound, 2026-12-06, PROPOSED: noise-and-impact replacements for the old tonal blips (Sfx.Klink, Bar, Ship, Research, Milestone, Stage, Surge, Craft, Chip, Hurt, Bite, Boom).
Same recipe as render_cold.py: numpy only, seeded, no musical note. Not for the shift rewards (director's picks of 12-02 stay).
Usage: python tools/sound/render_factory.py <out dir> [--force]"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_cold as C
from render_cold import band, env, put, tick, rattle, thump, finish, write, check, SR
C.rng = np.random.default_rng(1208); R = C.rng
def nz(n): return C.rng.standard_normal(n)

def klink(v, twin=False):  # an ore chunk knocked loose: a hard steel tick, a short clank body, rattling bits (0.2 s)
    y = np.zeros(int(.22 * SR)); put(y, tick(1500 + 300 * v, 7000, .005), 0, 1.0); put(y, rattle(6 + v, 1800, 6500, .02), 0, .1)
    put(y, band(nz(int(.1 * SR)), 300, 2200) * env(int(.1 * SR), .0015, .02), 0.003, .9)
    put(y, thump(int(.12 * SR), 600, .02), 0, .5)
    if twin: put(y, tick(2200, 8000, .005), .05, .8); put(y, rattle(8, 2500, 8000, .02), .05, .1); put(y, band(nz(int(.1 * SR)), 500, 3000) * env(int(.1 * SR), .001, .02), .05, .7)
    return y
def surge():  # a spark shower: many small steel ticks, thinning out (1.8 s)
    n = int(1.8 * SR); y = np.zeros(n)
    for k in range(70):
        tt = 1.5 * (k / 70) ** 1.5 + C.rng.uniform(0, .02); put(y, tick(1800, 9000, .004 + .004 * C.rng.random()), tt, .8 * np.exp(-tt / .9))
    put(y, thump(int(.4 * SR), 400, .1), 0, 1.2); put(y, band(nz(n), 2500, 9000) * env(n, .03, .4), 0, .12); return y
def bar(v):  # a bar lands on the shelf: a dull iron knock and a small slide (0.2 s)
    y = np.zeros(int(.22 * SR)); put(y, thump(int(.15 * SR), 700, .03), 0, 1.6); put(y, tick(700, 3500, .01), 0, .8)
    put(y, rattle(4, 1200, 4000, .03), 0, .08); put(y, band(nz(int(.08 * SR)), 1500, 5000) * env(int(.08 * SR), .004, .03), .035 + .01 * v, .2); return y
def ship():  # the load goes: a heavy latch release, a chain run, a long steam breath, a final clunk (1.0 s)
    n = int(1.0 * SR); y = np.zeros(n)
    put(y, thump(int(.3 * SR), 300, .08), 0, 1.6); put(y, tick(600, 3000, .012), 0, .9)
    for k in range(14): put(y, tick(800 + 80 * k, 4500, .006), .12 + .028 * k + C.rng.uniform(0, .01), .5)
    put(y, band(nz(int(.6 * SR)), 1500, 7000) * env(int(.6 * SR), .05, .18), .15, .22); put(y, thump(int(.25 * SR), 200, .05), .72, 1.2); return y
def research():  # a relay: two firm clacks, a short winding whirr that slows, a settle (0.5 s)
    y = np.zeros(int(.55 * SR)); put(y, tick(900, 4500, .008), 0, 1.0); put(y, thump(int(.1 * SR), 500, .02), 0, .6)
    put(y, tick(1200, 5000, .006), .09, .8)
    for k in range(9): put(y, tick(1500, 6000, .004), .2 + .22 * (k / 9) ** .6 * .3 + .03 * k, .35 * (1 - k / 11))
    put(y, thump(int(.12 * SR), 400, .03), .43, .5); return y
def milestone():  # a heavy bolt thrown: a thud, a ratchet that speeds up, a final clank (1.0 s)
    n = int(1.1 * SR); y = np.zeros(n); put(y, thump(int(.4 * SR), 260, .1), 0, 1.7); put(y, tick(700, 3500, .01), 0, 1.0)
    t = .15
    for k in range(12): put(y, tick(1400, 6500, .005), t, .55); t += .075 * (1 - k * .06)
    put(y, thump(int(.3 * SR), 350, .06), .85, 1.5); put(y, rattle(8, 1200, 6000, .04), .85, .2); return y
def stage():  # a long mechanical event: a deep thud, chain and gears running up, a heavy final lock (1.8 s)
    n = int(1.9 * SR); y = np.zeros(n); put(y, thump(int(.8 * SR), 150, .3), 0, 2.2); put(y, band(nz(n), 60, 500) * env(n, .2, .6), 0, .5)
    t = .2
    for k in range(20): put(y, tick(900, 5000, .006), t, .5); t += .06 * (1 - k * .02)
    put(y, thump(int(.6 * SR), 180, .12), 1.5, 2.0); put(y, rattle(10, 800, 5000, .05), 1.5, .2); return y
def craft():  # a small bright snip (0.1 s)
    y = np.zeros(int(.12 * SR)); put(y, tick(2500, 9000, .004), 0, 1.0); put(y, tick(1500, 6000, .004), .03, .6); return y
def chip(v):  # a pick swing biting stone: a short dry crack and a spray (0.12 s)
    y = np.zeros(int(.14 * SR)); put(y, tick(900 + 200 * v, 5500, .007), 0, 1.0); put(y, thump(int(.08 * SR), 500, .015), 0, .8)
    put(y, band(nz(int(.08 * SR)), 2000, 8000) * env(int(.08 * SR), .002, .02), .01, .3); return y
def hurt(v):  # the Master is struck: a dull body thump, a cloth/leather scuff, a short wheeze of breath (0.3 s)
    y = np.zeros(int(.32 * SR)); put(y, thump(int(.25 * SR), 220 + 30 * v, .06), 0, 2.0); put(y, band(nz(int(.2 * SR)), 300, 2500) * env(int(.2 * SR), .01, .05), 0, .7)
    put(y, band(nz(int(.15 * SR)), 1500, 5000) * env(int(.15 * SR), .02, .04), .05, .15); return y
def bite(v):  # a claw snap: a hard scrape and a clack (0.15 s)
    y = np.zeros(int(.17 * SR)); put(y, band(nz(int(.1 * SR)), 1500, 7000) * env(int(.1 * SR), .002, .025), 0, .9); put(y, tick(1800 + 300 * v, 7500, .005), .015, 1.0)
    put(y, thump(int(.1 * SR), 400, .02), .015, .5); return y
def boom():  # a big blast: sharp crack, a huge low body, a long falling roll of noise (2.0 s)
    n = int(2.2 * SR); y = np.zeros(n); put(y, band(nz(int(.15 * SR)), 800, 9000) * env(int(.15 * SR), .0004, .03), 0, 1.0)
    put(y, thump(int(1.6 * SR), 140, .3), 0, 3.2); put(y, band(nz(n), 30, 300) * env(n, .02, .7), 0, 1.0); put(y, band(nz(n), 300, 3000) * env(n, .05, .35), 0, .5)
    for k in range(12): put(y, thump(int(.2 * SR), 400, .05), .25 + .1 * k + C.rng.uniform(0, .05), .25 * np.exp(-k / 6)); return y

JOBS = {"ore_surge": surge, "ship_load": ship, "research_relay": research, "milestone_bolt": milestone, "stage_lock": stage, "craft_snip": craft, "boom_big": boom}
for i in range(3):
    JOBS[f"ore_klink_{i + 1:02d}"] = (lambda i=i: klink(i)); JOBS[f"bar_drop_{i + 1:02d}"] = (lambda i=i: bar(i)); JOBS[f"pick_chip_{i + 1:02d}"] = (lambda i=i: chip(i))
for i in range(2): JOBS[f"hurt_{i + 1:02d}"] = (lambda i=i: hurt(i)); JOBS[f"bite_{i + 1:02d}"] = (lambda i=i: bite(i))
JOBS["ore_klink_twin"] = lambda: klink(1, True)

if __name__ == "__main__":
    out = sys.argv[1]; force = "--force" in sys.argv; os.makedirs(out, exist_ok=True)
    for nm, fn in JOBS.items():
        x = fn(); check(nm, x); p = os.path.join(out, nm + ".wav")
        if os.path.exists(p) and not force: print("  exists, skipped"); continue
        write(p, finish(x))
