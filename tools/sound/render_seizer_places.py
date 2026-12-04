"""Sound (office), 2026-12-03, EXPLORE / PROPOSED: the Seizer sound set and three place ambiences.
Built only from files already downloaded and logged (Freesound CC0, Sonniss GDC 2017 Part 3) plus synth.
Usage: python tools/sound/render_seizer_places.py <decoded source dir> <out dir> [clip names]
The source dir holds the decoded mono 44.1 kHz WAVs named as in render_raiders_v2.py (fs<id>.wav and the short Sonniss names).
Rules kept: the Seizer is a stolen engine missing beats (08 section 5.9); the hidden breath layer is felt, never heard as an
animal; no open roar; page clips at gated RMS -20 dBFS, peaks at most -1 dBFS.
"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R  # helpers only (reads the same two arguments)
from render_raiders_v2 import SR, seg, load, fade, pk, pitch, glide, lp, hp, bp, sat, db, sub, verb, breath, sumx, mix, put, page_level, write, lantern, wind

rng = np.random.default_rng(83)

def loudest(name, dur, pre=0.01, t_from=0.0, t_to=None):  # cut around the loudest hit in a file
    x = load(name); a = int(t_from * SR); b = len(x) if t_to is None else int(t_to * SR)
    i = a + int(np.argmax(np.abs(x[a:b]))); s = max(0, i - int(pre * SR))
    return fade(x[s:s + int(dur * SR)].copy(), 0.002, min(0.08, dur / 4))

def loop(x, n_s, xf=0.5):  # repeat a bed with crossfades so the seams don't click
    n = int(n_s * SR); f = int(xf * SR); out = np.zeros(n + len(x)); pos = 0; ramp = np.linspace(0, 1, f)
    while pos < n:
        y = x.copy(); y[:f] *= ramp; y[-f:] *= ramp[::-1]; out[pos:pos + len(y)] += y; pos += len(y) - f
    return out[:n]

def missing_engine(n_s, st=-5, cut=900, miss=0.35):  # the Seizer's voice: the nest's stolen engine, bigger and slower
    eng = lp(pitch(seg("bigblock", 2.0, 12.0), st), cut); eng = loop(eng, n_s, 0.4)
    beat = 1 / (9.5 * 2 ** (st / 12)); gate = np.ones(len(eng)); tt = 0.0
    while tt < n_s:
        if rng.random() < miss: a = int(tt * SR); gate[a:a + int(beat * SR * (1 + rng.integers(0, 3)))] = 0.06
        tt += beat * (1 + 0.18 * rng.standard_normal())
    gate = np.convolve(gate, np.ones(300) / 300, "same")
    return sat(eng * gate * 2.5, 1.6)

def step(g=0.0):  # a giant iron-on-ground slam: Gravitas bridge stomp, a big impact, sub thump, legs creaking, debris
    a = pitch(loudest("grav_xl", 1.6), -6); b = pitch(loudest("fs430977", 1.8), -5) * db(-4)
    c = sub(30, 0.9, 0.55, 0.3) * db(-2); creak = lp(pitch(loudest("mr_shelf", 1.2, t_from=2.0), -7), 1500) * db(-14)
    deb = hp(pitch(loudest("fs587443", 1.8, t_from=1.0), -4), 120) * db(-12)
    tak = hp(R.hit("parry", 0.10, 0.08), 1500) * db(-6)                                     # the bright iron edge (08 5.7 rule 5)
    y = sumx(a, b, c, tak); y = put(np.concatenate([y, np.zeros(int(1.5 * SR))]), creak, 0.15); put(y, deb, 0.25)
    return sat(y * db(g), 1.4)

def seizer_steps():  # 9 s: it comes closer, one step every ~1.7 s, its missing-beat engine under it
    n = 9.0; y = mix(n); put(y, missing_engine(n) * np.linspace(0.4, 1, int(n * SR)), 0, -8)
    t = 0.6
    for k in range(5): put(y, step(), t, -2 + 1.5 * k - 6); t += 1.6 + 0.25 * rng.random()
    put(y, loop(breath("fs437111", 0.5, 4.0, st=-14, cut=300, g=-17), n), 0)          # the hidden breath, felt not heard
    return verb(y, 2.2, 0.22)

def seizer_seize():  # 9 s: the hooked arms clamp; your machine grinds, slows and stops; then it is freed and catches again
    n = 9.0; y = mix(n)
    put(y, missing_engine(n, cut=700) , 0, -14)
    mach = loop(lp(seg("fs790822", 20.0, 6.0), 4000), 4.6)                                 # the grabbed machine, running
    put(y, mach, 0.0, -6)
    clamp = sumx(pitch(loudest("fs833566", 2.5), -6), lp(pitch(loudest("mr_drum", 2.5), -3), 2500) * db(-4), sub(38, 0.6, 0.6, 0.2) * db(-3))
    put(y, sat(clamp, 1.5), 1.2, -1)                                                        # the deep metal clang of the clamp
    dying = glide(lp(seg("fs790822", 26.0, 4.5), 3000), 0, -14); dying *= np.linspace(1, 0.1, len(dying))
    put(y, dying, 1.4, -6)                                                                  # your machine grinds, slows, stops
    put(y, fade(hp(seg("fs530075", 0.0, 1.2), 400), 0.01, 0.4), 1.5, -10)
    put(y, fade(glide(seg("fs221925", 4.0, 3.5), 0, -5), 0.1, 0.6), 1.6, -12)              # hydraulics bearing down
    put(y, pitch(loudest("fs244394", 1.0), -3), 6.4, -6)                                   # freed: a hard release
    catch = fade(lp(seg("fs149193", 0.2, 2.4), 3500), 0.15, 0.4)                            # it catches and runs again (relief, no reward)
    put(y, catch, 6.7, -8)
    return verb(y, 1.6, 0.2)

def seizer_firebox():  # 9 s close up: a forced-draught fire, a little out of tune with itself (the violet flame burns wrong)
    n = 9.0; y = mix(n)
    f1 = loop(lp(seg("fs173991", 10.0, 8.0), 2500), n); f2 = loop(lp(pitch(seg("fs173991", 30.0, 8.0), 0.6), 2200), n)
    f3 = loop(bp(pitch(seg("fs490166", 2.0, 6.0), -7), 120, 1500), n)
    t = np.arange(int(n * SR)) / SR; wob = 1 + 0.15 * np.sin(2 * np.pi * 0.37 * t) * np.sin(2 * np.pi * 0.11 * t)
    put(y, (f1 + 0.8 * f2) * wob, 0, 2); put(y, f3 * (1.1 - 0.15 * wob), 0, -2)
    put(y, missing_engine(n, cut=600), 0, -10)
    for k in range(3): put(y, lantern(2.0, -18), 1.0 + 2.6 * k)                            # Siphons climbing it to feed it
    put(y, fade(lp(seg("burst_gurgle", 1.0, 2.0), 1800), 0.1, 0.5), 4.0, -14)              # a feed hose gurgling into the firebox
    put(y, loop(breath("fs437111", 3.0, 3.5, st=-15, cut=260, g=-18), n), 0)               # the hidden breath (drawing the fire)
    return verb(y, 1.4, 0.18)

def seizer_hit():  # 4.5 s: two hits on the firebox door (bright hollow clang + flame whoomph), then armour pings elsewhere
    n = 4.5; y = mix(n)
    for t in (0.2, 1.4):
        clang = sumx(pitch(loudest("fs244983", 1.0), -2), lp(pitch(loudest("mr_drum", 1.4), 2), 4000) * db(-6))
        put(y, sat(clang, 1.3), t, -3); put(y, fade(pitch(loudest("fs592572", 1.2), -4), 0.002, 0.4), t + 0.03, -5)
    for t in (2.7, 3.1, 3.5):
        put(y, hp(pitch(R.hit("parry", 0.10, 0.25), 7 + 2 * rng.random()), 1800), t, -10)  # thin ricochet pings (armour)
    put(y, missing_engine(n, cut=700), 0, -16)
    return verb(y, 1.3, 0.2)

def seizer_death():  # 16 s, redo 12-03 (director: "bigger.. giant death .. falling to the ground.. loud and rewarding... and scary")
    # it fights, chokes, its legs buckle, it tips and falls: one giant ground impact, a fire burst, debris rain, a last breath out
    n = 16.0; y = mix(n); t = np.arange(int(n * SR)) / SR
    eng = missing_engine(2.8, st=-5, miss=0.08) * np.linspace(0.5, 1.2, int(2.8 * SR))        # it fights to keep its rhythm
    put(y, fade(eng, 0.05, 0.1), 0, -8)
    put(y, fade(pitch(seg("fs675486", 16.6, 2.4), -4), 0.3, 0.3), 0.3, -12)                     # its frame straining
    put(y, lp(pitch(R.hit("fs592572", 1.79, 1.0), -4), 3000), 1.4, -12)                            # the violet firebox flares
    put(y, sat(sumx(pk(pitch(R.hit("fs814881", 0.05, 1.5), -6)), 0.8 * sub(40, 0.7, 0.5, 0.3)), 1.5), 2.8, -6)  # the choke
    die = fade(lp(glide(seg("bigblock", 2.0, 3.0), -5, -20), 700), 0.01, 0.6); put(y, sat(die * 2.5, 1.6), 2.85, -10)  # the engine winds down
    put(y, fade(lp(glide(seg("fs675486", 10.0, 4.0), -3, -11), 2500), 0.3, 0.8), 3.0, -4)      # a long iron groan, sinking
    put(y, step(-2), 3.6, -6); put(y, step(-1), 4.5, -5)                                        # one leg buckles, then the other
    put(y, fade(breath("fs437111", 4.28, 2.0, st=-15, cut=350, g=-12), 0.4, 0.4), 3.4)          # the hidden breath drawn in, felt
    air = lp(wind(1.6, 5), 500) * np.linspace(0, 1, int(1.6 * SR)) ** 2; put(y, air, 4.2, -6)    # air rushing as the mass tips over
    T = 5.8                                                                                      # THE GROUND IMPACT
    big = sumx(pk(pitch(loudest("grav_xl", 1.6), -10)), 0.9 * pk(pitch(loudest("fs430977", 1.8), -8)),
               0.8 * pk(pitch(R.hit("fs814881", 0.05, 2.0), -9)), 1.3 * sub(26, 2.2, 0.55, 0.7), 0.8 * sub(44, 0.9, 0.5, 0.3),
               0.5 * hp(R.hit("parry", 0.10, 0.12), 1200))
    put(y, sat(big, 2.2), T, 2)
    put(y, fade(lp(pitch(seg("mach_far", 2.0, 6.0), -12), 220), 0.02, 3.0), T, -2)             # the ground shakes on after it
    put(y, step(-3), T + 0.55, -6)                                                               # it bounces once
    put(y, sat(sumx(pk(lp(pitch(R.hit("fs592572", 1.79, 1.4), -5), 3500)), 0.5 * pk(lp(seg("fs490166", 0.97, 1.2), 4000))), 1.4), T + 0.05, -4)  # the firebox bursts open
    put(y, fade(lp(pitch(seg("mr_drum", 6.6, 1.6), -9), 1800), 0.01, 0.6), T + 0.02, -6)        # its iron hull rings
    put(y, fade(lp(seg("fs457294", 0.0, 4.0), 4000), 0.05, 2.0), T + 0.3, -12)                   # pressure escaping
    for k in range(12):                                                                          # debris raining down
        put(y, R.debris(-6 - 1.2 * k, k % 3), T + 0.15 + 0.32 * k + 0.12 * rng.random())
    put(y, fade(breath("fs437111", 1.45, 3.0, st=-17, cut=300, g=-8), 0.05, 2.2), T + 0.4)       # its last breath out: felt, scary, no roar
    put(y, lp(pitch(loudest("mr_shelf", 1.2, t_from=2.0), -9), 1500), 10.2, -16)                  # the wreck settles
    put(y, hp(R.hit("parry", 0.10, 0.06), 2000), 11.3, -26)
    crackle = loop(hp(lp(seg("fs173991", 25.0, 6.0), 3500), 800), 5.0) * np.linspace(0, 1, int(5.0 * SR))
    put(y, crackle, 11.0, -18)                                                                   # then the warm crackle of the crater
    return verb(y, 3.0, 0.28)

# ---------------- places, about 30 s each ----------------
def frost_ticks(n_s, rate, g, f_lo=2500):
    y = np.zeros(int(n_s * SR)); t = 0.0
    while t < n_s:
        t += rng.exponential(1 / rate); a = int(t * SR); m = int(0.012 * SR)
        if a + m < len(y): y[a:a + m] += rng.standard_normal(m) * np.exp(-np.arange(m) / (0.002 * SR)) * rng.uniform(0.3, 1)
    return hp(y, f_lo) * db(g)

def place_frost_line():  # 30 s walking out: the engine falls away over ~10 m, the wind rises, footsteps turn to frozen crunch
    n = 30.0; y = mix(n); t = np.arange(int(n * SR)) / SR; out = np.clip((t - 4) / 8, 0, 1)
    eng = loop(lp(seg("bigblock", 2.0, 10.0), 1200), n)                                      # stand-in for your engine behind you
    put(y, eng * (1 - out) ** 2 * (1 - 0.6 * np.clip((t - 4) / 8, 0, 1)), 0, -14)
    w = wind(n, 7); w2 = lp(wind(n, 8), 400)
    put(y, w * (0.25 + 0.75 * out), 0, -8); put(y, w2 * (0.3 + 0.7 * out), 0, -4)
    put(y, frost_ticks(n, 3, -22) * out, 0)                                                 # ice ticks
    put(y, lp(pitch(seg("mr_shelf", 5.0, 3.0), 5), 3000) * db(-30), 17.0)                   # hoarfrost creak, far
    put(y, lp(pitch(seg("mr_shelf", 12.0, 2.5), 4), 3000) * db(-32), 25.0)
    st = 0.4
    while st < n - 0.5:                                                                     # footsteps: dust, then frozen crunch
        crunch = np.clip((st - 6) / 6, 0, 1); m = int(0.18 * SR)
        e = np.exp(-np.arange(m) / (0.05 * SR)); grain = rng.standard_normal(m) * e
        s = (1 - crunch) * lp(grain, 1200) * 0.6 + crunch * hp(grain * (rng.random(m) > 0.7), 1500) * 1.4
        put(y, s, st, -18); st += 0.55 + 0.05 * rng.standard_normal()
    for k, b in enumerate([10.5, 15.0, 19.6, 24.0, 28.0]):                                   # the Driver's breath in the cold, more further out
        put(y, fade(lp(hp(rng.standard_normal(int(0.5 * SR)), 300), 2500) * np.hanning(int(0.5 * SR)), 0.05, 0.1), b, -24 + k)
    return verb(y, 1.2, 0.12)

def place_cold_smoke():  # 30 s inside: thick and close, highs gone, the far roar of the God Engines; things heard before seen
    n = 30.0; y = mix(n); t = np.arange(int(n * SR)) / SR
    roar = loop(bp(pitch(seg("mach_far", 2.0, 10.0), -7), 45, 500), n) + loop(bp(pitch(seg("tank", 16.0, 6.0), -9), 40, 300), n) * 0.7
    swell = 0.7 + 0.3 * np.sin(2 * np.pi * t / 17.0) ** 2
    put(y, roar * swell, 0, 4)                                                                # the endless low roar, felt more than heard
    put(y, lp(wind(n, 11), 700), 0, -4)                                                     # the smoke moving, muffled
    put(y, loop(breath("fs437111", 0.5, 6.0, st=-14, cut=220, g=-16), n) * swell, 0)        # "the God Engines' last breath"
    for tt in (6.0, 6.9, 7.7): put(y, lp(R.knock(0.6), 500), tt, -20)                        # something heavy knocking, far off, unseen
    for k in range(4): put(y, lp(lantern(2.2, -16), 1400), 15.0 + 0.5 * k)                   # a lantern rattle somewhere close
    put(y, lp(pitch(seg("fs675486", 20.0, 4.0), -9), 400) * db(-4), 22.0)                   # a deep iron groan, everywhere at once
    put(y, frost_ticks(n, 1.2, -30, 900), 0)
    return verb(lp(y, 2500), 3.0, 0.35, damp=1200)                                          # sound goes thick and close

def place_boiling_river():  # 30 s at a boiling coolant river: deep rolling boil, big bubbles bursting, steam, frost beyond
    n = 30.0; y = mix(n)
    put(y, loop(lp(pitch(seg("fs189314", 2.0, 12.0), -7), 700), n), 0, 0)                  # the river body, rolling
    put(y, loop(lp(pitch(seg("fs202094", 0.0, 2.2), -9), 900), n, 0.3), 0, 2)              # the boil, pitched down: big bubbles
    put(y, loop(pitch(seg("fs202094", 0.0, 2.2), -3), n, 0.3), 0, -10)
    for k in range(9): put(y, fade(lp(pitch(seg("burst_gurgle", rng.uniform(0, 3), 1.8), rng.uniform(-10, -6)), 1500), 0.05, 0.5), rng.uniform(0, 28), -8)
    for k in range(6): put(y, fade(lp(pitch(seg("fs529300", 0.0, 2.5), -6), 1800), 0.05, 0.5), rng.uniform(0, 28), -12)
    steam = loop(hp(seg("fs365071", 0.5, 7.0), 900), n); put(y, steam, 0, -16)              # steam off the water
    for tt in (5.0, 18.0): put(y, fade(seg("fs457294", 1.0, 4.0), 0.4, 1.5), tt, -18)      # a vent spitting from the bank
    put(y, lp(wind(n, 21), 1500), 0, -20); put(y, frost_ticks(n, 1.5, -30), 0)              # the cold just beyond
    return verb(y, 1.0, 0.12)

LOUDER = {"seizer_5_death": 4}  # dB over the page level: the director wants the kill loud

CLIPS = [("seizer_1_steps", seizer_steps), ("seizer_2_seize", seizer_seize), ("seizer_3_firebox", seizer_firebox),
         ("seizer_4_hit", seizer_hit), ("seizer_5_death", seizer_death),
         ("place_1_frost_line", place_frost_line), ("place_2_cold_smoke", place_cold_smoke), ("place_3_boiling_river", place_boiling_river)]

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True); only = sys.argv[3:]
    for name, fn in CLIPS:
        if only and name not in only: continue
        y = page_level(hp(fn(), 30))
        if name in LOUDER: y = db(-1) * np.tanh(y * db(LOUDER[name]) / db(-1))  # set louder on purpose, the peaks soft-clipped at -1 dBFS
        write(os.path.join(out, name + ".wav"), y)  # nothing below 30 Hz: speakers can't play it and it eats the level
