"""Sound (office), 2026-12-03, DRAFT: the four first-hour beats that had no sound yet
(reports/explore/Sound - First hour beats.md): the crank ratchet (and first catch), the breach (pry bar), the mended cue,
and the stage-gift engine step. Built only from files already logged (Freesound CC0, Sonniss GDC 2017 Part 3), our own
EngineSet files (eng_cold_cough, eng_ignite_rumble) and synth. No downloads. No horn, chime or fanfare (Locked rules).
Usage: python tools/sound/render_first_hour.py <decoded source dir> <out dir> [--force]
v01 names; an existing file is never overwritten unless --force is given. Page clips: gated RMS -20 dBFS, peaks <= -1.
"""
import os, sys, wave
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R
import render_seizer_places as S
from render_raiders_v2 import SR, seg, fade, pk, pitch, glide, lp, hp, bp, sat, db, sub, verb, sumx, mix, put, page_level, write, wind

rng = np.random.default_rng(6501)
ENG = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "ArtSource", "Sound", "EngineSet")

def own(name):  # our own EngineSet game file, mono 16-bit
    w = wave.open(os.path.join(ENG, name + ".wav")); x = np.frombuffer(w.readframes(w.getnframes()), np.int16).astype(float) / 32768
    x = x.reshape(-1, w.getnchannels()).mean(1)
    if w.getframerate() != SR: x = np.interp(np.arange(int(len(x) * SR / w.getframerate())) * w.getframerate() / SR, np.arange(len(x)), x)
    return x

def idle_bed(n_s, st=0, cut=1200):  # the running engine at idle, from the BigBlock recording (after its own start)
    return S.loop(lp(pitch(seg("bigblock", 2.0, 8.0), st), cut), n_s)

def clicks(dur, r0, r1, st=4, g=-6):  # a pawl ratchet: iron clicks whose rate goes from r0 to r1 per second
    y = mix(dur + 0.2); t = 0.0
    while t < dur:
        r = r0 + (r1 - r0) * t / dur
        put(y, hp(pitch(R.hit("plate_hard", 0.05, 0.04), st + rng.random()), 1500), t, g - 3 * rng.random())
        t += 1.0 / r
    return y

def snap(st=-4, g=0.0):  # a hard metal snap (the same recipe as the Seizer MIX part breaks)
    a = pk(pitch(R.hit("plate_hard", 0.05, 0.5), st)); b = 0.7 * pk(pitch(R.hit("fs814881", 0.05, 0.6), st - 2))
    c = 0.6 * hp(R.hit("parry", 0.10, 0.10), 1500); d = 0.5 * sub(55, 0.3, 0.6, 0.1)
    return sat(sumx(a, b, c, d), 1.6) * db(g)

def steam(dur=0.8, g=-8):  # a short steam vent: band-passed noise, fast attack, falling away
    n = int(dur * SR); x = rng.standard_normal(n); e = (1 - np.exp(-np.arange(n) / (0.01 * SR))) * np.exp(-np.arange(n) / (0.25 * SR))
    return hp(lp(x, 7000), 1800) * e * db(g)

# ---------------- 1. the crank: three pulls on the flywheel; two fail with a cough; the third catches ----------------
def crank_pull(strain=0.0):  # 1.8 s: the flywheel groans round; the pawl ratchets; a heavy turn underneath
    y = mix(2.2)
    groan = fade(lp(glide(seg("fs675486", 10.0, 1.8), -8 + strain, -5 + strain), 1500), 0.15, 0.4)
    put(y, groan, 0.0, -4)
    put(y, clicks(1.6, 6, 14, st=2 + strain), 0.05, 0)
    turn = lp(glide(seg("mach_hyd", 4.0, 1.8), -10, -6), 600); put(y, fade(turn, 0.2, 0.4), 0.0, 2)
    put(y, sub(40, 1.2, 0.7, 0.5), 0.1, -6)
    return y

def fh_crank_ratchet():  # 14 s: the dead engine in the wind; crank, cough; crank, cough; crank, it catches in 1-3-4-2
    n = 14.0; y = mix(n); t = np.arange(int(n * SR)) / SR
    put(y, lp(wind(n, 7), 1800) * (0.5 + 0.5 * np.clip((9.6 - t) / 1.0, 0, 1)), 0, -10)   # the wind ducks when it catches
    put(y, S.frost_ticks(2.0, 2, -24, 1800), 0.2)
    cough = own("eng_cold_cough")
    put(y, crank_pull(0), 1.0); put(y, cough, 2.9, -6)
    put(y, crank_pull(1), 4.4); put(y, cough, 6.3, -3)
    put(y, crank_pull(2), 7.6)
    for k, (cyl, st) in enumerate([(1, 0), (3, 1), (4, -2), (2, -1)]):                    # the first fires catch in order
        put(y, sumx(pk(pitch(R.hit("plate_hard", 0.05, 0.2), -10 + st)) * 0.5, sub(55 + 4 * st, 0.3, 0.5, 0.12)), 9.5 + 0.17 * k, -2)
    ig = own("eng_ignite_rumble"); put(y, fade(ig[: int(3.6 * SR)], 0.01, 1.2), 9.6, 0)
    put(y, fade(idle_bed(4.0), 1.5, 0.5), 10.0, -8)
    return verb(y, 1.4, 0.18)

# ---------------- 2. the breach: the pry bar levers an Ancient lock; it gives; steam; wave 2 is harder ----------------
def pry(strain):  # one breach: the lever creaks under load, then the lock snaps, steam vents, bits fall
    dur = 1.6 + 0.6 * strain; y = mix(dur + 2.5)
    creak = fade(lp(glide(S.loudest("mr_shelf", dur, t_from=2.0), -6 + strain, -2 + 2 * strain), 2500), 0.1, 0.1)
    put(y, creak, 0.0, -4)
    put(y, clicks(dur * 0.9, 3, 9 + 4 * strain, st=-2, g=-12), 0.2)                       # the iron bites and slips
    put(y, lp(glide(seg("fs675486", 16.6, dur), -4, -1), 3000), 0.0, -8)
    put(y, snap(-6 + strain, 0), dur)
    put(y, steam(0.9, -6), dur + 0.05)
    for k in range(3): put(y, R.debris(-12 - 2 * k, k % 3), dur + 0.15 + 0.2 * k)
    return y

def fh_breach():  # 10 s: wave 1, a pause, wave 2 more strained (one per wave, no horn)
    n = 10.0; y = mix(n); put(y, lp(wind(n, 11), 1600), 0, -16)
    put(y, pry(0.0), 0.4); put(y, pry(1.0), 5.0)
    return verb(y, 1.6, 0.2)

# ---------------- 3. mended: a cracked, cold engine; hammer and wrench; a cough; a small catch; the idle whole ----------------
def fh_mended():  # 13 s
    n = 13.0; y = mix(n); t = np.arange(int(n * SR)) / SR
    put(y, lp(wind(n, 23), 1800) * (0.45 + 0.55 * np.clip((9.0 - t) / 1.5, 0, 1)), 0, -10)  # the wind ducks again at the end
    put(y, S.frost_ticks(6.0, 3, -22, 2000), 0.0)                                          # cooling ticks on the cracked engine
    for k, (tt, st) in enumerate([(0.8, -4), (1.3, -5), (1.75, -3), (2.6, -6), (3.0, -4)]):   # hammer blows on the cracked part
        put(y, sumx(pk(pitch(R.hit("plate_hard", 0.05, 0.4), st)), 0.4 * sub(70, 0.15, 0.6, 0.06)), tt, -4 - k % 2)
    put(y, clicks(0.9, 9, 9, st=0, g=-10), 3.7)                                           # the wrench tightens the bolts
    put(y, lp(glide(seg("fs221925", 21.4, 0.8), -6, -4), 1800), 3.7, -12)
    put(y, own("eng_cold_cough"), 5.2, -6)                                                 # one cough
    for k, st in enumerate([0, 1, -2, -1]):                                                # a small catch in 1-3-4-2
        put(y, sumx(pk(pitch(R.hit("plate_hard", 0.05, 0.2), -10 + st)) * 0.4, sub(55 + 4 * st, 0.3, 0.5, 0.12)), 6.6 + 0.2 * k, -4)
    ig = own("eng_ignite_rumble"); put(y, fade(lp(ig[: int(2.2 * SR)], 2500), 0.01, 0.9), 6.6, -6)   # a mini ignition, ~-6
    put(y, fade(idle_bed(5.5), 1.2, 0.8), 7.5, -6)                                         # the idle comes back whole
    put(y, steam(1.2, -14), 7.4)
    return verb(y, 1.4, 0.18)

# ---------------- 4. stage gift: one step up in the engine's own voice; a heavier clunk and an extra firing layer ----------------
def fh_stage_step():  # 10 s: idle; the clunk at 3.0; a deeper layer joins the idle and stays
    n = 10.0; y = mix(n); t = np.arange(int(n * SR)) / SR
    put(y, idle_bed(n), 0, -4)
    clunk = sat(sumx(pk(pitch(R.hit("plate_hard", 0.05, 0.5), -9)), 0.8 * pk(pitch(R.hit("fs814881", 0.05, 0.5), -10)),
                     0.7 * sub(45, 0.6, 0.6, 0.25)), 1.4)
    put(y, clunk, 3.0, 0)
    deep = idle_bed(n, st=-5, cut=600) * np.clip((t - 3.1) / 1.2, 0, 1)                   # the new, deeper firing layer
    put(y, deep, 0, -3)
    put(y, steam(1.0, -12), 3.05)
    return verb(y, 1.2, 0.15)

CLIPS = [("fh_crank_ratchet_v01", fh_crank_ratchet), ("fh_breach_v01", fh_breach),
         ("fh_mended_v01", fh_mended), ("fh_stage_step_v01", fh_stage_step)]

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True); force = "--force" in sys.argv
    for name, fn in CLIPS:
        p = os.path.join(out, name + ".wav")
        if os.path.exists(p) and not force: print(f"{name}: exists, skipped (use --force or a new version name)"); continue
        write(p, page_level(hp(fn(), 30)))
