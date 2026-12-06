"""Sound, 2026-12-06, PROPOSED: the hand crank and the stall restart (M1 "crank / stall"; Locked of-sys-jump-start A: a hand crank,
many taps, realistic). Pure synth with numpy only (no recordings, so no licence rows). Seeded: every render is byte-identical.
Usage: python tools/sound/render_crank.py <out dir> [--force]
Files (44.1 kHz mono 16-bit WAV, peak -1 dBFS; the game sets the level, see the README):
  crank_tap_01..04   one pull of the handle: creak, three pawl clicks, a dull compression thump (0.45 s)
  crank_tap_good     a pull right on the beat: same, firmer, with a bright steel tick on top (0.45 s)
  crank_slip         a missed or late pull: the pawl skips, a loose clatter and a short whirr down (0.6 s)
  crank_catch_01..04 one cylinder firing under the crank: a chuff, a dull bang, a coughing tail; each higher than the last (0.5 s)
  crank_die          it fires once more and dies back: the stall after a failed restart (1.1 s)
"""
import os, sys, wave
import numpy as np

SR = 44100
rng = np.random.default_rng(606)


def t_(d): return np.arange(int(d * SR)) / SR
def env(n, a, d):
    t = np.arange(n) / SR
    return (1 - np.exp(-t / max(a, 1e-4))) * np.exp(-t / d)
def lp(x, f):  # one-pole low-pass, applied twice
    a = np.exp(-2 * np.pi * f / SR)
    for _ in range(2):
        y = np.empty_like(x); s = 0.0
        for i, v in enumerate(x):
            s = a * s + (1 - a) * v; y[i] = s
        x = y
    return x
def hp(x, f): return x - lp(x, f)
def noise(n): return rng.standard_normal(n)
def ring(n, f, d, parts=(1, 2.76, 5.4), amp=(1, .5, .25)):  # struck steel: inharmonic partials, fast decay
    t = np.arange(n) / SR
    return sum(a * np.sin(2 * np.pi * f * p * (1 + rng.uniform(-.01, .01)) * t) for p, a in zip(parts, amp)) * np.exp(-t / d)
def put(buf, x, t, g=1.0):
    a = int(t * SR); n = min(len(x), len(buf) - a)
    if n > 0: buf[a:a + n] += x[:n] * g
def thump(f0, d, n, drop=.5):  # a dull low hit whose pitch falls
    t = np.arange(n) / SR
    return np.sin(2 * np.pi * (f0 * drop + f0 * (1 - drop) * np.exp(-t / .03)) * t) * np.exp(-t / d)
def click(f=3000, d=.006, g=1.0):
    n = int(.05 * SR); return (ring(n, f, d, (1, 2.3), (1, .4)) + .5 * hp(noise(n), 2000) * np.exp(-np.arange(n) / SR / .002)) * g
def creak(d, f0=380):  # a stick-slip handle creak: a few chirps with ragged amplitude
    n = int(d * SR); t = np.arange(n) / SR
    f = f0 * (1 + .6 * t / d) * (1 + .15 * np.sin(2 * np.pi * 37 * t))
    x = np.sin(2 * np.pi * np.cumsum(f) / SR) * (0.5 + .5 * np.sign(np.sin(2 * np.pi * 23 * t))) * np.hanning(n)
    return hp(x, 200) * .25 + hp(noise(n), 1500) * .04 * np.hanning(n)
def finish(x, path, peak=0.891):  # -1 dBFS peak
    x = x - np.mean(x); x = x / (np.abs(x).max() + 1e-12) * peak
    pcm = (np.clip(x, -1, 1) * 32767).astype(np.int16)
    with wave.open(path, "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(pcm.tobytes())


def tap(k=0, good=False):
    y = np.zeros(int(.45 * SR))
    put(y, creak(.22, 330 + 25 * k), 0.0, 1.0)
    for i, t in enumerate((.09, .15, .21)):               # the pawl on three teeth
        put(y, click(2600 + 300 * i + 90 * k, .005, 0.9 - .1 * i), t)
    put(y, thump(95 + 6 * k, .09, int(.3 * SR)), .22, 1.2 if good else .8)   # the compression stroke
    put(y, lp(noise(int(.25 * SR)), 900) * env(int(.25 * SR), .01, .06) * .5, .22)
    if good:
        put(y, ring(int(.25 * SR), 2100, .07) * .6, .22)  # a bright steel tick: "on the beat"
        put(y, thump(70, .12, int(.35 * SR)), .22, .5)
    return y


def slip():
    y = np.zeros(int(.6 * SR))
    put(y, creak(.15, 420), 0.0, .8)
    for t in (.08, .11, .135, .175, .22):                  # the pawl skipping over teeth
        put(y, click(rng.uniform(2200, 3600), .004, rng.uniform(.5, .9)), t)
    put(y, ring(int(.4 * SR), 540, .12, (1, 1.8, 3.1), (1, .6, .3)) * .35, .2)   # loose handle against its stop
    n = int(.35 * SR); t = np.arange(n) / SR
    w = hp(noise(n), 800) * np.exp(-t / .1) * np.sin(2 * np.pi * np.cumsum(900 - 700 * t / .35) / SR) * .4   # whirr down
    put(y, lp(w, 3500), .24)
    return y


def catch(k):
    d = .5; y = np.zeros(int(d * SR))
    f = 78 + 13 * k                                        # each cylinder that catches sits a little higher
    put(y, lp(noise(int(.12 * SR)), 700) * env(int(.12 * SR), .005, .04) * .8, 0.0)       # the intake chuff
    put(y, thump(f, .07 + .01 * k, int(.4 * SR)) * 1.3, .03)                              # the dull bang
    put(y, lp(noise(int(.35 * SR)), 450 + 80 * k) * env(int(.35 * SR), .02, .09) * .6, .05)   # the coughing tail
    put(y, ring(int(.2 * SR), 190 + 20 * k, .04, (1, 1.6), (1, .5)) * .25, .03)           # block ring
    put(y, click(1800, .004, .15), .02)
    return y


def die():
    y = np.zeros(int(1.1 * SR))
    put(y, catch(3), 0.0, 1.0)
    for t, g in ((.34, .6), (.66, .35)):                   # it fires twice more, weaker and slower
        put(y, catch(1), t, g)
    n = int(.6 * SR); tt = np.arange(n) / SR
    put(y, ring(n, 140, .15, (1, 2.1), (1, .4)) * .2, .75)                                # the last rock of the rotor
    put(y, hp(noise(n), 1500) * np.exp(-tt / .08) * .06, .75)
    return y


def main():
    out = sys.argv[1]; force = "--force" in sys.argv
    os.makedirs(out, exist_ok=True)
    jobs = {f"crank_tap_{i + 1:02d}.wav": (lambda i=i: tap(i)) for i in range(4)}
    jobs["crank_tap_good.wav"] = lambda: tap(1, True)
    jobs["crank_slip.wav"] = slip
    jobs.update({f"crank_catch_{i + 1:02d}.wav": (lambda i=i: catch(i)) for i in range(4)})
    jobs["crank_die.wav"] = die
    for name, fn in jobs.items():
        p = os.path.join(out, name)
        if os.path.exists(p) and not force: print("exists, skipped:", name); continue
        finish(fn(), p); print("wrote", name)


if __name__ == "__main__":
    main()
