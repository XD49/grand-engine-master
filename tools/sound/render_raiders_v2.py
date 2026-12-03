# Sound: raider redo v2 (director 12-02: "realistic, dangerous", not comic). Real recordings, layered and processed.
# Sources: Freesound CC0 picks + Sonniss GDC 2017 Part 3 (licence log rows fs-*, sn-*), decoded to mono 44.1 kHz WAVs
# in a cache folder (outside the repo) with short names, see SRC_NOTE at the bottom of the README section in 08.
# Usage: python tools/sound/render_raiders_v2.py <cache dir> <out dir> [--game <game dir>]
# Rules kept: the Knocker charge tell is exactly 0.6 s, knocks at 0 / 0.2 / 0.4 s (Locked C4); the Glowplug tell is 0.5 s with
# 3 steps at 0 / 0.167 / 0.333 s and the dodge click at 0.500 s. Size B: Knocker body -8 st. The hidden breath layer
# (DECIDED, director 12-03) is pitched down, low-passed and sits under the metal: felt, never heard as an animal.
import sys, os, wave, numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

SR = 44100
CACHE, OUT = sys.argv[1], sys.argv[2]
rng = np.random.default_rng(49)
_c = {}

def load(name):
    if name not in _c:
        w = wave.open(os.path.join(CACHE, name + ".wav"))
        _c[name] = np.frombuffer(w.readframes(w.getnframes()), np.int16).astype(float) / 32768
    return _c[name]

def seg(name, t0, dur=None):
    x = load(name); a = int(t0 * SR); b = len(x) if dur is None else min(len(x), a + int(dur * SR))
    return x[a:b].copy()

def hit(name, t0, dur, pre=0.005):  # a cut that starts just before an onset, with short fades
    return fade(seg(name, max(0, t0 - pre), dur), 0.002, min(0.05, dur / 4))

def fade(x, a=0.005, b=0.02):
    n = len(x); ia, ib = min(n, int(a * SR)), min(n, int(b * SR))
    if ia: x[:ia] *= np.linspace(0, 1, ia)
    if ib: x[n - ib:] *= np.linspace(1, 0, ib)
    return x

def pitch(x, st):  # varispeed: lower = slower and longer, like a bigger body
    r = 2 ** (st / 12); n = int(len(x) / r)
    return np.interp(np.arange(n) * r, np.arange(len(x)), x)

def glide(x, st0, st1):  # varispeed with a pitch that moves from st0 to st1 over the clip
    out = []; pos = 0.0; n = len(x)
    while pos < n - 1:
        u = pos / n; out.append(np.interp(pos, np.arange(n), x)); pos += 2 ** ((st0 + (st1 - st0) * u) / 12)
    return np.array(out)

def filt(x, kind, f, order=2):
    return sosfilt(butter(order, f, kind, fs=SR, output="sos"), x)

lp = lambda x, f: filt(x, "low", f); hp = lambda x, f: filt(x, "high", f)
bp = lambda x, lo, hi: filt(x, "band", [lo, hi])
def sat(x, d): return np.tanh(x * d) / np.tanh(d)
def db(v): return 10 ** (v / 20)
def pk(x): return x / (np.abs(x).max() + 1e-12)

def sub(f0, dur, drop=0.5, dec=0.18):  # a low thump that drops in pitch: weight a laptop can still feel (2nd harmonic)
    t = np.arange(int(dur * SR)) / SR; f = f0 * (drop + (1 - drop) * np.exp(-t / 0.08))
    ph = 2 * np.pi * np.cumsum(f) / SR; e = np.exp(-t / dec) * (1 - np.exp(-t / 0.002))
    return (np.sin(ph) + 0.35 * np.sin(2 * ph)) * e

def verb(x, t60=1.2, wet=0.18, damp=2500):  # an open, cold outdoor space: short early bounces and a dark tail
    n = int(t60 * SR); t = np.arange(n) / SR; ir = rng.standard_normal(n) * np.exp(-6.9 * t / t60)
    ir = lp(ir, damp); ir[: int(0.012 * SR)] *= 0.2; ir /= np.sqrt((ir ** 2).sum())
    y = fftconvolve(x, ir)[: len(x) + n]; z = np.zeros(len(y)); z[: len(x)] = x
    return z + wet * y

def breath(name, t0, dur, st=-12, cut=600, g=-15):  # the hidden layer: pitched down, dark, low in the mix
    return lp(hp(pitch(seg(name, t0, dur), st), 45), cut) * db(g)

def sumx(*xs):  # add layers of different lengths (varispeed changes length)
    y = np.zeros(max(len(x) for x in xs))
    for x in xs: y[: len(x)] += x
    return y

def mix(n_s):
    return np.zeros(int(n_s * SR))

def put(buf, x, t, g=0.0):
    a = int(t * SR); b = min(len(buf), a + len(x))
    if b > a: buf[a:b] += x[: b - a] * db(g)
    return buf

def page_level(x):  # page clips: gated RMS -20 dBFS, peaks capped at -1 dBFS (same as Part 3/4)
    blk = 2048; e = np.array([np.sqrt((x[i:i + blk] ** 2).mean()) for i in range(0, len(x) - blk, blk)])
    g_rms = np.sqrt((e[e > e.max() * db(-30)] ** 2).mean()); y = x * (db(-20) / g_rms)
    p = np.abs(y).max()
    if p > db(-1): y = db(-1) * np.tanh(y / db(-1))  # soft-clip the few peaks over -1 dBFS
    return y

def write(path, x, peak_norm=False):
    if peak_norm: x = x / np.abs(x).max() * db(-1)
    y = np.clip(np.round(x * 32767), -32767, 32767).astype(np.int16)
    w = wave.open(path, "wb"); w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(y.tobytes()); w.close()
    r = np.sqrt((x ** 2).mean()); print(f"{os.path.basename(path):34s} {len(x)/SR:5.2f} s  RMS {20*np.log10(r+1e-12):6.1f}  peak {20*np.log10(np.abs(x).max()+1e-12):5.1f} dBFS")

KB = -8  # size B: the 5 m Knocker body, 8 semitones lower

# ---------------- the Knocker: heavy iron, hydraulics, a big body breathing inside it ----------------
def knock(g=1.0, ragged=0.0):
    k = pitch(hit("plate_hard", 0.05, 0.7), KB) * 1.0
    body = pitch(hit("fs813053", 0.02, 0.9), -4) * 0.8                          # a big robot footfall under the plate
    ring = lp(pitch(hit("fs244983", 0.12, 0.8), KB - 4), 1800) * 0.35           # pipe ring, very low
    tak = hp(hit("parry", 0.10, 0.06), 1500) * 0.9                                # the bright iron edge that cuts through
    n = max(len(k), len(body), len(ring)); y = np.zeros(n)
    for z in (k, body, ring): y[: len(z)] += z
    y[: len(tak)] += tak; s = sub(44, 0.45, 0.6, 0.16) * 0.9; y[: len(s)] += s
    if ragged: y = sat(y * (1 + ragged), 1.5)
    return sat(y * g, 1.3)

def debris(g=-12, which=0):
    src = [("scrap_pile", 0.77, 1.6), ("fs587443", 2.43, 1.8), ("fs675728", 3.42, 1.5)][which % 3]
    return hp(pitch(hit(*src), -3), 120) * db(g)

def knocker_tell_core():  # exactly 0.6 s; three knocks at 0, 0.2, 0.4, each harder; a breath drawn in under them
    y = mix(0.6)
    for t, g in [(0, 0.62), (0.2, 0.85), (0.4, 1.15)]:
        k = knock(g)[: int(0.19 * SR)].copy(); f = int(0.05 * SR); k[-f:] *= np.linspace(1, 0, f) ** 2; put(y, k, t)  # each knock stands alone
    put(y, fade(breath("fs275388", 0.11, 0.9, st=-12, cut=500, g=-14), 0.05, 0.1), 0.0)
    hyd = fade(lp(glide(seg("fs221925", 21.4, 0.9), -10, -4), 1400), 0.05, 0.05) * db(-20)   # hydraulics building pressure
    put(y, hyd, 0.0)
    fl = int(0.06 * SR); y[-fl:] *= np.linspace(1, 0, fl)
    return y

def knocker_approach():  # 7 s, far to near, one step per ~0.9 s, uneven
    n = 7.5; y = mix(n); t = 0.2; i = 0
    while t < 6.9:
        u = t / 6.9; s = knock(0.55 + 0.45 * u, 0.0); s = np.concatenate([s, np.zeros(SR)])
        d = debris(-14, i); s[int(0.05 * SR): int(0.05 * SR) + len(d)] += d[: len(s) - int(0.05 * SR)]
        cut = 350 + 9000 * u ** 2; s = lp(s, cut) * db(-16 * (1 - u))                   # far: only the low thump arrives
        put(y, s, t); t += 0.86 + 0.12 * rng.random(); i += 1
    bed = lp(pitch(seg("fs535073", 2.0, 4.5), -4), 900); bed = np.tile(bed, 3)[: len(y)] * db(-20) * np.linspace(0.3, 1, len(y))
    y += bed                                                                            # a bad bearing knocking inside it
    y += np.resize(breath("fs519599", 4.6, 6.0, st=-12, cut=380, g=-16), len(y)) * np.linspace(0.2, 1, len(y))
    return verb(y, 1.4, 0.2)

def knocker_tell_charge_hit():
    y = mix(4.2); put(y, knocker_tell_core(), 0.3)
    t = 0.9; gap = 0.3; i = 0                                                           # the charge: steps hammer faster
    while t < 2.5:
        put(y, np.concatenate([knock(0.8 + 0.2 * i / 8), np.zeros(1)]) , t, -2); put(y, debris(-16, i), t + 0.03)
        t += gap; gap = max(0.15, gap * 0.85); i += 1
    roar = lp(glide(seg("fs790822", 8.2, 1.8), -6, 2), 2500) * db(-10); put(y, fade(roar, 0.1, 0.2), 0.9)
    put(y, fade(breath("fs437111", 1.45, 1.5, st=-12, cut=550, g=-12), 0.1, 0.2), 0.95)    # the effort, felt in the low end
    hitv = sumx(pk(hit("fs430977", 1.10, 1.6)), 0.7 * pk(pitch(hit("fs244394", 0.03, 1.5), -3)), 0.6 * sub(38, 0.8, 0.5, 0.3))
    put(y, sat(hitv, 1.6), 2.55, 2); put(y, debris(-6, 1), 2.6)
    put(y, lp(pitch(seg("mr_drum", 6.6, 1.6), -5), 2500) * db(-6), 2.6)                # the ring after the blow
    return verb(y, 1.3, 0.16)

def knocker_wall_break():
    y = mix(4.0)
    ram = fade(glide(seg("fs790822", 0.21, 1.0), -4, 0), 0.02, 0.1); put(y, ram, 0.1, -4)            # hydraulic ram
    put(y, sat(sumx(pk(pitch(hit("fs814881", 0.05, 2.0), -6)), 0.8 * sub(40, 0.7, 0.5, 0.25)), 1.5), 0.9, 1)  # the punch
    put(y, fade(pitch(seg("fs675486", 16.6, 2.2), -3), 0.01, 0.4), 0.95, -3)                       # steel bending, tearing
    put(y, debris(-4, 0), 1.05); put(y, debris(-6, 2), 1.4); put(y, hp(hit("cans_tape", 0.0, 2.0), 300) * db(-12), 1.6)
    return verb(y, 1.4, 0.18)

def knocker_death():
    y = mix(6.0)
    for t, g, r in [(0.1, 0.8, 0.3), (0.62, 0.6, 0.6), (1.35, 0.9, 0.4)]: put(y, knock(g, r), t)   # ragged, missing
    put(y, knock(1.2, 0.2), 2.0, 1)                                                               # one last knock
    grind = fade(lp(pitch(seg("mr_shelf", 10.9, 1.5), -7), 3000), 0.05, 0.3); put(y, grind, 2.25, -4)  # pistons seize
    put(y, fade(lp(pitch(hit("fs530075", 0.01, 1.2), -10), 2500), 0.01, 0.3), 2.3, -6)
    hiss = fade(lp(seg("fs457294", 0.0, 3.5), 5000), 0.05, 1.5); put(y, hiss, 2.6, -8)              # the long hiss
    put(y, fade(breath("fs437111", 4.28, 2.5, st=-14, cut=450, g=-13), 0.1, 1.2), 2.6)             # its last breath out, felt
    put(y, debris(-10, 2), 2.4)
    return verb(y, 1.5, 0.2)

# ---------------- the Siphon: wet, a pump and a hose; a lantern of scrap glass ----------------
def lantern(dur, g=-10):
    x = np.concatenate([seg("fs104363", 0.0, 6.8), seg("fs259671", 3.5, 8.0)]); x = hp(x, 400)
    a = int(rng.random() * (len(x) - dur * SR - 1)); return x[a: a + int(dur * SR)] * db(g)

def scurry(dur, rate=7.0, g=-8):
    y = mix(dur); t = 0.0
    while t < dur - 0.2:
        src = [("chainmail", 0.05, 0.25), ("cans_tape", 0.5, 0.2), ("cans_tape", 1.84, 0.2)][int(rng.random() * 3)]
        put(y, hp(pitch(hit(*src), -2 - 3 * rng.random()), 150), t, g - 6 * rng.random()); t += (0.6 + 0.8 * rng.random()) / rate
    return y

def siphon_moving():
    y = scurry(3.4) + lantern(3.4, -12); y += np.resize(breath("fs257858", 1.2, 3.5, st=-9, cut=800, g=-20), len(y))
    return verb(y * np.hanning(len(y)) ** 0.3, 0.9, 0.15)

def siphon_steal(): # the key sound: a hose sucking fuel out, then a deep gurgle in the tank
    y = mix(3.2)
    suck = sumx(pitch(hit("fs344593", 0.61, 1.5), -5), 0.8 * pitch(hit("fs414694", 0.14, 1.2), -4))
    put(y, fade(lp(suck, 6000), 0.03, 0.2), 0.05, 0); put(y, pitch(hit("m_suck", 0.01, 0.45), -7), 0.1, -4)
    gur = sumx(pitch(hit("fs529300", 0.02, 2.4), -4), 0.7 * pitch(seg("burst_gurgle", 0.5, 2.0), -3) * db(14))
    put(y, fade(gur, 0.02, 0.3), 0.9, 2)
    pump = lp(seg("fs189314", 4.0, 3.0), 700); put(y, fade(pump, 0.2, 0.5), 0.0, -12)              # the pump in its body
    put(y, breath("fs257858", 3.27, 3.0, st=-10, cut=700, g=-17), 0.0)
    return verb(y, 0.9, 0.14)

def siphon_strike():
    y = mix(2.0)
    put(y, fade(hp(seg("burst_spray", 0.0, 0.6), 600), 0.002, 0.2) * db(10), 0.05)                  # spray jet
    put(y, fade(seg("fs457294", 5.85, 0.5), 0.002, 0.2), 0.05, -6)                                 # pressure hiss
    put(y, pitch(hit("m_squish", 0.17, 0.5), -6), 0.05, -2); put(y, pitch(hit("fs530075", 0.01, 0.5), -3), 0.08, -8)  # the hose whips
    put(y, hp(pitch(hit("chainmail", 0.05, 0.4), -4), 200), 0.12, -4)
    put(y, scurry(0.9, 12, -10), 0.7)                                                               # it scrapes back
    return verb(y, 0.8, 0.12)

def siphon_death():
    y = mix(3.2)
    splat = sumx(pitch(hit("m_chomp", 0.03, 1.0), -6), pitch(hit("m_squish", 0.17, 0.8), -8))
    put(y, sat(splat * 1.5, 1.4), 0.05); put(y, sub(70, 0.3, 0.5, 0.08) * 0.5, 0.05)
    put(y, fade(pitch(seg("fs202094", 0.0, 2.2), -5), 0.01, 0.6), 0.15, -2)                        # the tank gushes out
    put(y, fade(seg("burst_gurgle", 0.9, 2.2), 0.05, 0.5) * db(14), 0.3, -2)
    put(y, hp(hit("shards", 0.21, 1.5), 500) * db(6), 0.75, -2)                                     # the lantern glass, last
    return verb(y, 0.9, 0.14)

def siphon_swarm():
    y = mix(5.0)
    for k in range(8):
        m = siphon_moving(); put(y, pitch(m, rng.uniform(-2, 1.5)), rng.uniform(0, 1.6), -9 + rng.uniform(-3, 0))
    put(y, siphon_steal(), 1.4, -4)
    return y

# ---------------- the Glowplug: heat, pressure and a gas jet; the inhale before the pounce ----------------
def glowplug_tell_core(semis=0):  # semis: the second pouncer's tell is +3 st, same timing (only the sounds are re-pitched); 0.53 s: rising torch whine and sizzle in 3 steps (0 / 0.167 / 0.333), then the click at 0.500
    n = int(0.53 * SR); y = np.zeros(n)
    P = (lambda x: pitch(x, semis)) if semis else (lambda x: x)
    torch = fade(glide(seg("fs453408", 5.0, 1.2), -7 + semis, 3 + semis), 0.01, 0.03)[: int(0.5 * SR)]
    y[: len(torch)] += bp(torch, 900, 8000) * np.linspace(0.5, 1.0, len(torch)) * 1.5
    for i, t in enumerate([0, 0.167, 0.333]):
        sz = hp(P(seg("fs396240", 0.12 + 0.5 * i, 0.17)), 2500) * db(20 + 3 * i); a = int(t * SR); y[a: a + len(sz)] += sz[: n - a]
        tk = hp(P(hit("parry", 0.10, 0.03)), 2500) * db(-12 + 2 * i); y[a: a + len(tk)] += tk[: n - a]
    inh = breath("fs676477", 0.03, 0.5, st=-7 + semis, cut=900, g=-14); y[: len(inh)] += inh[:n]                    # the inhale, felt
    c = hp(P(hit("parry", 0.10, 0.03)), 1800) * 0.6; a = int(0.5 * SR); y[a: a + len(c)] += c[: n - a]          # the dodge cue
    y = np.tanh(y / np.percentile(np.abs(y), 99.5) * 0.7)  # tame the odd spark spike so the whole 0.5 s climb carries
    fl = int(0.03 * SR); y[-fl:] *= np.linspace(1, 0, fl)
    return y

def glowplug_tell_pounce():
    y = mix(2.6); put(y, glowplug_tell_core(), 0.2)
    burst = sumx(pk(hit("fs592572", 1.79, 1.2)), 0.6 * pk(lp(seg("fs490166", 0.97, 0.8), 6000)), 0.5 * sub(60, 0.4, 0.5, 0.12))
    put(y, sat(burst, 1.5), 0.72, -1); put(y, hp(hit("parry", 0.10, 0.2), 900), 0.73, -6)          # the pounce: fire and iron
    put(y, fade(hp(seg("fs396240", 1.6, 1.4), 2000), 0.01, 0.5) * db(6), 1.0, -4)                    # sparks trailing
    return verb(y, 1.0, 0.15)

# ---------------- the nest: a stolen engine that never finds its beat ----------------
def nest():
    n = 9.0; y = mix(n)
    eng = lp(np.concatenate([seg("bigblock", 2.0, 9.5)]), 1600)
    beat = 1 / 9.5; t = np.arange(len(eng)) / SR; gate = np.ones(len(eng)); k = 0; tt = 0.0
    while tt < n:                                                                                    # drop beats, unevenly
        if rng.random() < 0.3: a = int(tt * SR); gate[a: a + int(beat * SR * (1 + rng.integers(0, 3)))] = 0.08
        tt += beat * (1 + 0.15 * rng.standard_normal())
    gate = np.convolve(gate, np.ones(220) / 220, "same"); put(y, sat(eng * gate * 2.5, 1.6), 0, -2)
    put(y, np.resize(lp(pitch(seg("fs675725", 0.2, 8.5), -3), 1200), len(y)), 0, -12)            # its bearings knocking
    put(y, np.resize(lp(seg("fs189314", 9.0, 9.0), 900), len(y)), 0, -12)                           # wet churning
    put(y, fade(seg("fs365071", 0.4, 3.0), 0.3, 0.8), 3.0, -14); put(y, fade(seg("fs365071", 1.8, 3.0), 0.3, 0.8), 6.0, -16)
    for k in range(4): put(y, lantern(2.5, -16), rng.uniform(0, 6))
    put(y, np.resize(breath("fs519599", 9.2, 9.0, st=-12, cut=350, g=-18), len(y)), 0)
    z = verb(y, 1.8, 0.22); f = int(0.8 * SR); z[:f] *= np.linspace(0, 1, f)
    return z

# ---------------- the raid warning: the wind hushes, dust lifts, lanterns, then the Blow-by rolls in ----------------
def wind(n_s, seed=1):
    r = np.random.default_rng(seed); x = r.standard_normal(int(n_s * SR)); y = bp(x, 250, 1800)
    m = np.convolve(r.standard_normal(int(n_s * 40) + 10), np.ones(20) / 20, "same"); m = np.interp(np.arange(len(y)) / SR * 40, np.arange(len(m)), m)
    return y * (0.6 + 0.4 * m / (np.abs(m).max() + 1e-9))

def raid_warning(bed=True):  # bed=False: the game file; the game drops its own wind instead (README play rule)
    n = 11.0; y = mix(n); w = wind(n) * 0.25; t = np.arange(len(w)) / SR
    hush = 1 - 0.85 * np.clip((t - 2.0) / 0.6, 0, 1) * np.clip((7.2 - t) / 0.8, 0, 1)
    if bed: y += w * hush
    put(y, fade(hp(seg("fs675728", 3.4, 2.5), 500) * db(14), 0.3, 0.8), 4.3, -6)                   # dust and frost lift
    for k in range(5): put(y, lantern(2.0, -14), 5.2 + k * 0.35)
    roar = sumx(lp(seg("mach_far", 3.0, 6.0), 900) * db(8), lp(pitch(seg("tank", 16.0, 4.5), -5), 500) * db(14), hp(seg("cefa_rattle", 0.5, 6.0), 300) * db(-4))
    roar = fade(roar, 2.5, 0.3) * np.linspace(0.3, 1.2, len(roar)); put(y, sat(roar, 1.3), 6.4, -3)    # the Blow-by bank
    put(y, fade(lp(seg("fs453383", 10.0, 4.0), 3000) * db(20), 1.5, 0.5), 7.5, -10)                  # scrap rattling inside it
    put(y, np.resize(breath("fs519599", 12.4, 5.0, st=-12, cut=300, g=-16), int(4.5 * SR)) * np.linspace(0, 1, int(4.5 * SR)), 6.5)
    return verb(y, 2.0, 0.25)

CLIPS = [("raid_1_warning_v2", raid_warning), ("siphon_1_moving_v2", siphon_moving), ("siphon_2_stealing_v2", siphon_steal),
         ("siphon_3_strike_v2", siphon_strike), ("siphon_4_death_v2", siphon_death), ("siphon_5_swarm_v2", siphon_swarm),
         ("knocker_1_approach_v2", knocker_approach), ("knocker_2_tell_charge_hit_v2", knocker_tell_charge_hit),
         ("knocker_3_wall_break_v2", knocker_wall_break), ("knocker_4_death_v2", knocker_death),
         ("nest_1_missing_beats_v2", nest), ("glowplug_tell_pounce_v2", glowplug_tell_pounce)]

if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    av = sys.argv[3:]; gi = av.index("--game") if "--game" in av else -9
    only = [a for i, a in enumerate(av) if not a.startswith("--") and i != gi + 1]
    for name, fn in CLIPS:
        if only and name not in only: continue
        write(os.path.join(OUT, name + ".wav"), page_level(fn()))
    if "--warning-game" in sys.argv:  # the DECIDED raid warning v2 as a game file (12-03); never overwrites
        gd = sys.argv[sys.argv.index("--warning-game") + 1]; os.makedirs(gd, exist_ok=True); p = os.path.join(gd, "raid_warning.wav")
        if os.path.exists(p): print("raid_warning.wav exists, skipped")
        else: rng = np.random.default_rng(49); write(p, hp(raid_warning(bed=False), 30)[int(1.9 * SR):], True)  # starts 0.1 s before the wind drop
    if "--game" in sys.argv:  # game-ready candidates (not for the build until the director picks): mono, -1 dBFS peak
        gd = sys.argv[sys.argv.index("--game") + 1]; os.makedirs(gd, exist_ok=True)
        t = knocker_tell_core(); assert len(t) == int(0.6 * SR); write(os.path.join(gd, "knocker_charge_tell_v2.wav"), t, True)
        g = glowplug_tell_core(); write(os.path.join(gd, "glowplug_tell_v2.wav"), g, True)
        gb = glowplug_tell_core(3); assert len(gb) == len(g); write(os.path.join(gd, "glowplug_tell_b_v2.wav"), gb, True)  # second pouncer, +3 st
