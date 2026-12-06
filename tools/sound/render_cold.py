"""Sound, 2026-12-06, PROPOSED: the M1 cold and lamp set. numpy only (FFT filters), seeded, byte-identical. Light on CPU, no sound device.
Usage: python tools/sound/render_cold.py <out dir> [--force]   (WAV files baked at -1 dBFS peak; previews are made by cut_cold_previews.py)
Locks followed: see ArtSource/Sound/ColdSet/README.md. Lesson from the director's hits answer (12-06): no clear musical pitch, noise and impact only."""
import os, sys, wave
import numpy as np
SR = 44100
rng = np.random.default_rng(1207)

def band(x, lo=None, hi=None, soft=0.25):  # FFT band filter with smooth edges (lo/hi in Hz)
    n = len(x); X = np.fft.rfft(x); f = np.fft.rfftfreq(n, 1 / SR); g = np.ones_like(f)
    if lo: g *= 1 / (1 + (lo / np.maximum(f, 1e-3)) ** 4)
    if hi: g *= 1 / (1 + (np.maximum(f, 1e-3) / hi) ** 4)
    return np.fft.irfft(X * g, n)
def noise(n): return rng.standard_normal(n)
def env(n, a, d): t = np.arange(n) / SR; return (1 - np.exp(-t / max(a, 1e-5))) * np.exp(-t / d)
def put(b, x, t, g=1.0):
    a = int(t * SR); n = min(len(x), len(b) - a)
    if n > 0: b[a:a + n] += x[:n] * g
def tick(f1, f2, d, g=1.0):  # a small hard click: band noise, very short
    n = int(.03 * SR); return band(noise(n), f1, f2) * env(n, .0002, d) * g
def rattle(parts, f1, f2, d):  # inharmonic bits of ring: sum of short decaying sines at random frequencies (none sustained)
    n = int(.12 * SR); t = np.arange(n) / SR; y = np.zeros(n)
    for _ in range(parts): y += np.sin(2 * np.pi * rng.uniform(f1, f2) * t + rng.uniform(0, 6.28)) * np.exp(-t / rng.uniform(d * .4, d)) * rng.uniform(.3, 1)
    return y
def thump(n, f, d, g=1.0):  # low muffled body: low-passed noise burst, no sine
    return band(noise(n), 25, f) * env(n, .003, d) * g

# 1 lamp
def lamp_off():
    y = np.zeros(int(.2 * SR)); put(y, tick(1800, 6500, .004), 0, 1.0); put(y, tick(900, 4000, .006), .045, .8)   # toggle snap, latch
    put(y, rattle(4, 2500, 7000, .01), .005, .06); put(y, thump(int(.1 * SR), 400, .02), .045, .5)
    put(y, band(noise(int(.1 * SR)), 2500, 7500) * env(int(.1 * SR), .002, .03), .08, .06)   # cage tinks as it cools
    return y
def lamp_on():
    y = np.zeros(int(.26 * SR)); put(y, tick(900, 4000, .006), 0, .8); put(y, tick(1800, 6500, .004), .04, 1.0)     # latch, snap
    put(y, rattle(4, 2500, 7000, .01), .045, .06); put(y, thump(int(.16 * SR), 350, .05), .05, .7)               # a soft warm puff as the wick/filament takes
    put(y, band(noise(int(.2 * SR)), 300, 1800) * env(int(.2 * SR), .03, .06), .06, .25)
    return y

# 2 the fire goes out
def fire_out():  # 1.1 s: the flame gutters (flicker fades), a soft whoomp of air, a last settling tick of iron
    n = int(1.1 * SR); t = np.arange(n) / SR; y = np.zeros(n)
    fl = band(noise(n), 150, 2500) * (.6 + .4 * np.sin(2 * np.pi * (14 - 8 * t) * t)) * np.exp(-t / .38)       # flicker slowing as it dies
    y += fl * .8; put(y, thump(int(.5 * SR), 160, .12), 0.28, 1.2)                                              # the draught as it collapses
    put(y, band(noise(int(.35 * SR)), 2000, 7000) * env(int(.35 * SR), .004, .05), .02, .15)                    # last sparks
    for tt, g in ((.55, .35), (.8, .22), (.98, .15)): put(y, tick(700, 3500, .01), tt, g)                       # the iron contracting
    return y

# 3 building freezes / thaws
def freeze_a(v):  # A "thin ice crack": a bright sharp crack, a fast skittering fracture, a tiny glassy rattle (0.3 s)
    n = int(.3 * SR); y = np.zeros(n)
    put(y, tick(2500, 9000, .006), 0, 1.0); put(y, rattle(7, 3000, 9000, .015), 0, .12)
    for k in range(4 + v): put(y, tick(2000 + 400 * k, 8500, .004 + .003 * rng.random(), ), .02 + .035 * k + rng.uniform(0, .02), .55 - .08 * k)
    put(y, band(noise(int(.18 * SR)), 3500, 9000) * env(int(.18 * SR), .004, .04), .05, .08)
    return y
def freeze_b(v):  # B "dull frost crunch": a low packed-snow crunch and a muffled split, much less bright (0.35 s)
    n = int(.35 * SR); y = np.zeros(n)
    put(y, thump(int(.2 * SR), 500, .04), 0, 1.6); put(y, tick(600, 3000, .012), 0.005, .9)
    for k in range(5 + v): put(y, band(noise(int(.03 * SR)), 400, 3500) * env(int(.03 * SR), .0008, .008), .03 + .04 * k + rng.uniform(0, .02), .55 - .07 * k)
    put(y, thump(int(.2 * SR), 180, .07), .1, .5)
    return y
def thaw(v):  # 0.5 s: soft drips and a slow wet creak as ice lets go
    n = int(.5 * SR); y = np.zeros(n)
    for k in range(5): put(y, band(noise(int(.04 * SR)), 900 + 300 * rng.random(), 4500) * env(int(.04 * SR), .0006, .01), .02 + .09 * k + rng.uniform(0, .04), .5 - .06 * k)
    t = np.arange(int(.35 * SR)) / SR; put(y, band(noise(len(t)), 400, 2500) * env(len(t), .06, .12) * (.5 + .5 * np.sin(2 * np.pi * (9 + v) * t)), .05, .2)
    put(y, thump(int(.15 * SR), 300, .03), .0, .4)
    return y

# 4 full freeze: one heavy event (3.6 s)
def full_freeze():
    n = int(3.6 * SR); t = np.arange(n) / SR; y = np.zeros(n)
    put(y, thump(int(2.2 * SR), 120, .5), 0, 3.0)                                                    # the heavy low fall, noise only
    put(y, thump(int(1.2 * SR), 300, .18), .04, 1.6)
    put(y, band(noise(n), 40, 220) * env(n, .12, 1.0) * (.5 + .5 * np.cos(2 * np.pi * 6 * t / 3.6)), 0, .7)   # the deep settling rumble
    for k in range(28):                                                                                # sheet ice cracking across, slowing and dropping
        tt = .05 + 2.6 * (k / 28) ** 1.6; f = 4500 - 2500 * tt / 3
        put(y, band(noise(int(.06 * SR)), f * .5, f * 1.6) * env(int(.06 * SR), .0006, .012 + .01 * tt), tt, .5 * np.exp(-tt / 1.6) + .06)
    put(y, band(noise(int(2.6 * SR)), 1500, 6500) * env(int(2.6 * SR), .05, .6), .1, .05)             # a long hiss of breath turning to frost
    return y

# 5 the jump start catches after the crank from zero (1.8 s): ice breaking off, fast firing, then the engine takes
def jump_catch():
    n = int(1.8 * SR); y = np.zeros(n)
    for k, tt in enumerate((0, .17, .30, .40, .48)):                                                  # cylinders catching, quicker each time
        put(y, thump(int(.3 * SR), 220 + 40 * k, .06), tt, 1.4 + .15 * k); put(y, tick(1200, 5000, .005), tt, .35)
    put(y, thump(int(1.4 * SR), 140, .3), .55, 1.2)                                                   # the engine takes: a heavy low swell
    put(y, band(noise(int(1.2 * SR)), 60, 400) * env(int(1.2 * SR), .25, .5), .5, .6)
    for k in range(18): put(y, band(noise(int(.05 * SR)), 2500, 8000) * env(int(.05 * SR), .0006, .01), .15 + .07 * k + rng.uniform(0, .03), .35 * np.exp(-k / 8))   # frost shedding
    return y

# 6 cold air bed: a seamless 8 s loop (periodic by construction)
def cold_bed():
    n = 8 * SR; t = np.arange(n) / n
    x = band(noise(n), 90, 900); x2 = band(noise(n), 700, 3500)
    g1 = .65 + .35 * np.sin(2 * np.pi * 1 * t + 1.0) * np.sin(2 * np.pi * 3 * t + .3)                   # slow gusts; whole cycles, so the loop is seamless
    g2 = .4 + .6 * (.5 + .5 * np.sin(2 * np.pi * 2 * t + 2.2)) ** 2
    y = x * g1 + .18 * x2 * g2
    return y

def finish(x, peak=.891, remove_dc=True):
    if remove_dc: x = x - x.mean()
    return x / (np.abs(x).max() + 1e-12) * peak
def write(p, x):
    with wave.open(p, "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(x, -1, 1) * 32767).astype(np.int16).tobytes())
def check(name, x):
    m = len(x) if len(x) < 16384 else 16384; seg = x[:m]
    s = np.abs(np.fft.rfft(seg * np.hanning(m), 16384)) ** 2; f = np.fft.rfftfreq(16384, 1 / SR); k = (f > 100) & (f < 10000)
    sb, fb = s[k], f[k]; sm = np.convolve(sb, np.ones(81) / 81, "same"); pk = 10 * np.log10(np.max(sb[40:-40] / (sm[40:-40] + 1e-18)))
    print(f"{name}: narrow-peak {pk:.1f} dB (a tone is 30+), centroid {np.sum(fb * sb) / np.sum(sb):.0f} Hz, peak bin {fb[np.argmax(sb)]:.0f} Hz, len {len(x) / SR:.2f}s")

JOBS = {"lamp_off": lamp_off, "lamp_on": lamp_on, "cold_fire_out": fire_out, "full_freeze": full_freeze, "jump_start_catch": jump_catch, "cold_air_bed_loop": cold_bed}
for i in range(3): JOBS[f"freeze_a_{i + 1:02d}"] = (lambda i=i: freeze_a(i)); JOBS[f"freeze_b_{i + 1:02d}"] = (lambda i=i: freeze_b(i)); JOBS[f"thaw_{i + 1:02d}"] = (lambda i=i: thaw(i))

if __name__ == "__main__":
    out = sys.argv[1]; force = "--force" in sys.argv; os.makedirs(out, exist_ok=True)
    for nm, fn in JOBS.items():
        x = fn(); check(nm, x); p = os.path.join(out, nm + ".wav")
        if os.path.exists(p) and not force: print("  exists, skipped"); continue
        write(p, finish(x))
