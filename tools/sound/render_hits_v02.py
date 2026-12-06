"""Sound, 2026-12-06, PROPOSED: hits v02 (director: v01 hits were "too pitchy, like an instrument"). numpy only, seeded.
Armour hit = broadband clank/spang: noise burst + dense inharmonic partials each dying in under 15 ms, a few rattle ticks.
Weak-spot hit = dull wet low punch made from filtered NOISE (no sine, no tone), a short squelch on top.
Usage: python tools/sound/render_hits_v02.py <out dir> [--force]   (also prints the pitch/peakiness check)"""
import os, sys, wave
import numpy as np
SR = 44100
rng = np.random.default_rng(1206)

def lp(x, f, n=2):
    a = np.exp(-2 * np.pi * f / SR)
    for _ in range(n):
        y = np.empty_like(x); s = 0.0
        for i, v in enumerate(x): s = a * s + (1 - a) * v; y[i] = s
        x = y
    return x
def hp(x, f): return x - lp(x, f)
def env(n, a, d): t = np.arange(n) / SR; return (1 - np.exp(-t / a)) * np.exp(-t / d)
def noise(n): return rng.standard_normal(n)
def put(b, x, t, g=1.0):
    a = int(t * SR); n = min(len(x), len(b) - a)
    if n > 0: b[a:a + n] += x[:n] * g

def armour(v):  # 0.16 s
    n = int(.16 * SR); y = np.zeros(n); t = np.arange(n) / SR
    y += hp(lp(noise(n), 8000), 1500) * env(n, .0003, .012)                      # the spang: broadband, fast
    for _ in range(14):                                                           # many inharmonic, short-lived bits of ring
        f = rng.uniform(1800, 7500); d = rng.uniform(.002, .012)
        y += np.sin(2 * np.pi * f * t + rng.uniform(0, 6.28)) * np.exp(-t / d) * rng.uniform(.04, .1)
    for k in range(3): put(y, hp(lp(noise(int(.02 * SR)), 6000), 2500) * env(int(.02 * SR), .0004, .004), .018 + .017 * k + .004 * v + rng.uniform(0, .006), .35 - .08 * k)
    return y

def weak(v):  # 0.2 s
    n = int(.2 * SR); y = np.zeros(n)
    y += lp(noise(n), 260 + 40 * v, 3) * env(n, .002, .05) * 5.5                  # the dull punch: low noise, no sine
    y += lp(hp(noise(n), 500), 1400) * env(n, .003, .028) * 1.4                   # the wet slap
    sq = lp(hp(noise(n), 700), 2200) * env(n, .008, .045) * (1 + .6 * np.sin(2 * np.pi * (55 + 12 * v) * np.arange(n) / SR)) * .5   # wet squelch (noise, amplitude flutter)
    put(y, sq, .012)
    return y

def finish(x, peak=.891):
    x = x - x.mean(); x = x / (np.abs(x).max() + 1e-12) * peak; return x
def write(p, x):
    with wave.open(p, "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(x, -1, 1) * 32767).astype(np.int16).tobytes())

def check(name, x):  # peakiness: strongest 1/6-octave... use narrow FFT bins: peak bin vs median of the band, and flatness
    s = np.abs(np.fft.rfft(x * np.hanning(len(x)), 8192)) ** 2; f = np.fft.rfftfreq(8192, 1 / SR)
    m = (f > 100) & (f < 10000); sb = s[m]; fb = f[m]
    sm = np.convolve(sb, np.ones(41) / 41, "same")                # a smooth envelope over ~215 Hz
    pk = 10 * np.log10(np.max(sb / (sm + 1e-18)))                 # how far one narrow line stands above its surroundings
    flat = 10 * np.log10(np.exp(np.mean(np.log(sb + 1e-18))) / np.mean(sb))
    cen = np.sum(fb * sb) / np.sum(sb)
    print(f"{name}: narrow-peak above surroundings {pk:.1f} dB (sine ~30+), flatness {flat:.1f} dB, centroid {cen:.0f} Hz, peak bin {fb[np.argmax(sb)]:.0f} Hz")

def demo():  # 10 hits/s: 6 armour, 6 weak, twice, with a gap
    y = np.zeros(int(5.4 * SR)); k = 0
    for rep in range(2):
        for j in range(12):
            x = armour(j % 3) if j < 6 else weak(j % 3); put(y, x * (.9 if j < 6 else 1.0), .3 + rep * 2.6 + .1 * j)
    return y

if __name__ == "__main__":
    out = sys.argv[1]; force = "--force" in sys.argv; os.makedirs(out, exist_ok=True)
    jobs = {f"hit_armour_v02_{i + 1:02d}": (lambda i=i: armour(i)) for i in range(5)}
    jobs.update({f"hit_weak_v02_{i + 1:02d}": (lambda i=i: weak(i)) for i in range(5)})
    raw = {}
    for nm, fn in jobs.items():
        x = fn(); raw[nm] = x; check(nm, x); p = os.path.join(out, nm + ".wav")
        if os.path.exists(p) and not force: print("exists:", nm); continue
        write(p, finish(x))
    d = demo(); write(os.path.join(out, "m1_hits_v02_demo.wav"), finish(d, .891 * .0 + .891) * 1.0)
    for nm, x in raw.items(): print(nm, "rms dB", round(20 * np.log10(np.sqrt(np.mean(x ** 2)) + 1e-12), 1), "peak dB", round(20 * np.log10(np.abs(x).max()), 1))
