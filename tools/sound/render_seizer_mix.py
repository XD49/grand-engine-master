"""Sound (office), 2026-12-03, EXPLORE / PROPOSED: Seizer MIX sounds (concept 13 hulk + B's arms; Systems' Seizer fight v2 section 8).
- the tail ramp breaking (`seizer_ramp_hp` 30): the scrap plank and ladder the Siphons climb snap and drop off; Siphons on it fall;
- the tail sweep (`seizer_tail_tell_s` 1.0, then a 4 m arc behind): the tail lifts for exactly 1.0 s (the warning), then sweeps.
Two takes of each. Metal only, no open roar; the hidden breath is felt, never heard as an animal (08 section 5).
Built only from files already logged (Freesound CC0, Sonniss GDC 2017 Part 3) and synth, like the Seizer set v2.
Usage: python tools/sound/render_seizer_mix.py <decoded source dir> <out dir> [--game <dir>]
Page clips: gated RMS -20 dBFS, peaks <= -1. --game also writes the game-ready parts (mono, -1 dBFS peak).
"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R
import render_seizer_places as S
from render_raiders_v2 import SR, seg, fade, pk, pitch, glide, lp, hp, bp, sat, db, sub, verb, breath, sumx, mix, put, page_level, write, lantern

rng = np.random.default_rng(1313)

def snap(st=-4, g=0.0):  # a hard metal snap (Systems: "Sound: a hard metal snap" for every part break)
    a = pk(pitch(R.hit("plate_hard", 0.05, 0.5), st)); b = 0.7 * pk(pitch(R.hit("fs814881", 0.05, 0.6), st - 2))
    c = 0.6 * hp(R.hit("parry", 0.10, 0.10), 1500); d = 0.5 * sub(55, 0.3, 0.6, 0.1)
    return sat(sumx(a, b, c, d), 1.6) * db(g)

def ladder_fall(dur=1.6, g=0.0):  # a scrap ladder clattering down the hull: rungs knocking, rattles, a last landing
    y = mix(dur + 0.8); t = 0.0; k = 0
    while t < dur:
        src = [("chainmail", 0.05, 0.25), ("cans_tape", 0.5, 0.2), ("cans_tape", 1.84, 0.2)][k % 3]
        put(y, hp(pitch(R.hit(*src), -4 - 2 * rng.random()), 200), t, -4 - 3 * rng.random())
        put(y, pitch(R.hit("plate_hard", 0.05, 0.25), -2 - 4 * rng.random()) * db(-10), t + 0.03)
        t += 0.07 + 0.12 * rng.random(); k += 1
    put(y, S.step(-6)[: int(1.2 * SR)], dur, -6)                                       # it lands
    return y * db(g)

def siphon_fall(g=-8):  # a Siphon knocked off the spine: lantern swinging, a scrabble, a small iron thud below (they die)
    y = mix(1.4); put(y, lantern(0.6, -10), 0.0); put(y, R.scurry(0.4, rate=12), 0.0, -4)
    put(y, sumx(pk(pitch(R.hit("plate_hard", 0.05, 0.3), 2)) * 0.6, 0.4 * sub(70, 0.2, 0.6, 0.08)), 0.75, -2)
    put(y, hp(R.hit("parry", 0.10, 0.05), 2000), 0.76, -16)
    return y * db(g)

def ramp_break(take, bed=True):  # 4.5 s (bed = its engine under it, for the page clip only; the game file is the break alone)
    n = 4.5; y = mix(n)
    if take == "A":   # one big snap, the plank tears off, the ladder clatters down, two Siphons fall
        put(y, snap(-4, 0), 0.2)
        put(y, fade(lp(pitch(S.seg("fs675486", 16.6, 0.9), -1), 4000), 0.01, 0.3), 0.25, -4)   # bolts tearing out
        put(y, ladder_fall(1.4, 0), 0.6)
        put(y, siphon_fall(), 0.5); put(y, siphon_fall(-10), 0.9)
        for k in range(4): put(y, R.debris(-10 - 2 * k, k % 3), 0.35 + 0.25 * k)
    else:             # B: two snaps (top bracket, then the foot), a heavier plank drop, a longer clatter
        put(y, snap(-2, -2), 0.15); put(y, snap(-6, 0), 0.65)
        put(y, fade(lp(glide(S.seg("fs675486", 10.0, 1.4), -1, -6), 3000), 0.02, 0.4), 0.2, -5)  # the plank bends, then lets go
        put(y, sat(sumx(pk(pitch(S.loudest("fs430977", 1.4), -4)), 0.7 * sub(40, 0.7, 0.5, 0.25)), 1.4), 1.3, -2)  # plank hits the ground
        put(y, ladder_fall(1.8, -2), 0.9)
        put(y, siphon_fall(), 0.7); put(y, siphon_fall(-9), 1.0); put(y, siphon_fall(-12), 1.25)
        for k in range(5): put(y, R.debris(-9 - 2 * k, k % 3), 0.7 + 0.3 * k)
    if bed: put(y, S.missing_engine(n, miss=0.3) * db(-14), 0, -6)                        # its engine under it, a beat missing
    return verb(y, 1.8, 0.2)

def tail_tell(take):  # EXACTLY 1.0 s (seizer_tail_tell_s): the tail lifts; strain builds; the sweep starts as it ends
    n = int(1.0 * SR); y = np.zeros(n)
    hyd = fade(lp(glide(S.seg("fs221925", 21.4, 1.3), -12, -3 if take == "A" else -1), 1800), 0.05, 0.05)[:n]
    y[: len(hyd)] += hyd * np.linspace(0.4, 1.0, len(hyd)) * db(-2)                    # hydraulics lifting the tail, pitch rising
    cr = lp(pitch(S.loudest("mr_shelf", 1.0, t_from=2.0), -6 if take == "A" else -4), 2000)[: int(0.8 * SR)]
    y[int(0.1 * SR): int(0.1 * SR) + len(cr)] += cr * db(-6)                           # iron joints creaking under the weight
    for i, t in enumerate([0.0, 0.33, 0.66] if take == "A" else [0.0, 0.5]):              # chain links pulling tight: the count
        c = hp(pitch(R.hit("chainmail", 0.05, 0.2), -3 + 2 * i), 400) * db(-4 + 2 * i); a = int(t * SR); y[a: a + len(c)] += c[: n - a]
    inh = breath("fs437111", 4.28, 1.0, st=-14, cut=350, g=-10)[:n]; y[: len(inh)] += inh * np.linspace(0, 1, len(inh))  # felt, drawn in
    y = np.tanh(y / (np.abs(y).max() + 1e-9) * 1.2); fl = int(0.02 * SR); y[-fl:] *= np.linspace(1, 0.6, fl)
    return y

def whoosh(dur=0.6, f0=250, f1=1400, g=0.0):  # a huge mass of scrap moving through air: band-passed noise swept up then down
    n = int(dur * SR); x = rng.standard_normal(n); t = np.linspace(0, 1, n); y = np.zeros(n); blk = 512
    for i in range(0, n, blk):
        u = t[i]; f = f0 + (f1 - f0) * np.sin(np.pi * u); y[i:i + blk] = x[i:i + blk]
        y[i:i + blk] = bp(x[max(0, i - 2048): i + blk], max(60, f * 0.5), f * 1.6)[-len(y[i:i + blk]):]
    return y * np.sin(np.pi * t) ** 1.5 * db(g)

def tail_swing(take):  # 1.6 s: the sweep itself (25 dmg, 4 m arc behind), chains whipping, scrap scraping the ground
    n = 1.6; y = mix(n)
    put(y, whoosh(0.55 if take == "A" else 0.75, 180, 1200 if take == "A" else 900), 0.0, 2)
    for k in range(5): put(y, hp(pitch(R.hit("chainmail", 0.05, 0.2), -1 - k), 400), 0.05 + 0.08 * k, -6)  # chains whipping round
    scrape = fade(lp(pitch(S.seg("mr_shelf", 10.9, 0.8), -5), 3000), 0.05, 0.3)                           # the tail tip scraping the ground
    put(y, scrape, 0.15, -4)
    if take == "A": put(y, sat(sumx(pk(pitch(S.loudest("fs430977", 1.0), -6)), 0.6 * sub(45, 0.5, 0.5, 0.2)), 1.4), 0.5, -4)  # it lands hard
    else: put(y, S.step(-8)[: int(1.0 * SR)], 0.68, -6)                                                   # B: a heavier, later stop
    return y

def tail_sweep(take):  # page clip, 4 s: its engine; the 1.0 s tell; the sweep
    n = 4.0; y = mix(n); put(y, S.missing_engine(n, miss=0.3), 0, -16)
    put(y, tail_tell(take), 0.8, -2); put(y, tail_swing(take), 1.8, 0)
    return verb(y, 1.6, 0.18)

CLIPS = [("seizer_mix_ramp_break_A", lambda: ramp_break("A")), ("seizer_mix_ramp_break_B", lambda: ramp_break("B")),
         ("seizer_mix_tail_sweep_A", lambda: tail_sweep("A")), ("seizer_mix_tail_sweep_B", lambda: tail_sweep("B"))]

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True)
    for name, fn in CLIPS: write(os.path.join(out, name + ".wav"), page_level(hp(fn(), 30)))
    if "--game" in sys.argv:  # game-ready candidates (PROPOSED, not for the build until the director picks): mono, -1 dBFS peak
        gd = sys.argv[sys.argv.index("--game") + 1]; os.makedirs(gd, exist_ok=True)
        for tk in ("A", "B"):
            t = tail_tell(tk); assert len(t) == SR; write(os.path.join(gd, f"seizer_tail_tell_{tk}.wav"), hp(t, 30), True)
            write(os.path.join(gd, f"seizer_tail_swing_{tk}.wav"), hp(tail_swing(tk), 30), True)
            write(os.path.join(gd, f"seizer_ramp_break_{tk}.wav"), hp(ramp_break(tk, bed=False), 30), True)
