"""Sound (office), 2026-12-03, EXPLORE / PROPOSED: cues for Systems' three dead-spot D1 fillers
(reports/explore/Sound - Dead spot D1 cues.md): the Snatch, the Cold Snap, the Spilled Hauler, plus the spill compass ping.
Built only from files already downloaded and logged (Freesound CC0, Sonniss GDC 2017 Part 3), our own EngineSet file
eng_ignite_rumble.wav, and synth. The compass ping is pure synth (no bell.wav: its licence is UNKNOWN).
Usage: python tools/sound/render_d1_cues.py <decoded source dir> <out dir> [clip names]
Stereo clips: the side a sound comes from is panned, so the director hears the direction. Page level: gated RMS -20 dBFS, peaks <= -1.
"""
import os, sys, wave
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R
import render_seizer_places as S
from render_raiders_v2 import SR, seg, fade, pitch, glide, lp, hp, sat, db, sub, verb, mix, put, page_level, lantern, wind

rng = np.random.default_rng(491)
HERE = os.path.dirname(os.path.abspath(__file__))
IGNITE = os.path.join(HERE, "..", "..", "ArtSource", "Sound", "EngineSet", "eng_ignite_rumble.wav")

def load_wav(p):  # our own game file, mono or stereo 16-bit
    w = wave.open(p); x = np.frombuffer(w.readframes(w.getnframes()), np.int16).astype(float) / 32768
    return x.reshape(-1, w.getnchannels()).mean(1)

def far(x, d):  # distance: quieter and duller further out (d 0 = close, 1 = far in the smoke)
    return lp(x, 6000 * (1 - d) + 700 * d) * db(-14 * d)

def ping(g=0.0):  # the spill compass ping, our own synth: a soft metal tick and two bright partials, short decay, slight fall
    n = int(0.9 * SR); t = np.arange(n) / SR; f = 1320 * (1 - 0.015 * (1 - np.exp(-t / 0.2)))
    ph = 2 * np.pi * np.cumsum(f) / SR; env = np.exp(-t / 0.22) * (1 - np.exp(-t / 0.002))
    y = (np.sin(ph) + 0.45 * np.sin(1.5 * ph) * np.exp(-t / 0.08) + 0.2 * np.sin(2.76 * ph) * np.exp(-t / 0.05)) * env
    tick = hp(R.hit("parry", 0.10, 0.03), 3000) * 0.25; y[: len(tick)] += tick
    return y * db(g)

def ping_dark(take, g=0.0):  # round 2 (director v13: "too bright"): lower, duller, more metal, less bell
    # inharmonic struck-metal partials (no pure 1:1.5 bell ratio), short decay, low-passed, with a real iron tick on top
    f0, ratios, tau, cut, st = (520, (1.0, 2.32, 3.17), 0.16, 2200, -6) if take == "A" else (330, (1.0, 1.71, 2.83, 4.1), 0.12, 1500, -10)
    n = int(0.7 * SR); t = np.arange(n) / SR; env0 = 1 - np.exp(-t / 0.002); y = np.zeros(n)
    for k, r in enumerate(ratios):
        f = f0 * r * (1 - 0.01 * (1 - np.exp(-t / 0.15)))                      # a slight fall, like the old one
        y += np.sin(2 * np.pi * np.cumsum(f) / SR + k) * np.exp(-t / (tau / (1 + 0.8 * k))) * (0.8 ** k)
    y = lp(y * env0, cut)
    tick = pitch(R.hit("plate_hard", 0.05, 0.12), st); tick = lp(tick, cut + 800) * (0.5 if take == "A" else 0.8)
    y[: len(tick)] += tick[:n]
    if take == "B": s = sub(f0 / 2, 0.25, 0.4, 0.03); y += np.pad(s, (0, max(0, n - len(s))))[:n]   # a low body under the knock
    return y / (np.abs(y).max() + 1e-9) * db(g)

def clink(kind, g=0.0):  # bars and gears: gears ring higher and brighter, copper bars duller
    if kind == "gear": x = hp(pitch(R.hit("parry", 0.10, 0.12), 5), 1500)
    elif kind == "gear_last": x = hp(pitch(R.hit("parry", 0.10, 0.18), 7), 1800) * db(2)
    else: x = lp(pitch(R.debris(0, 1)[: int(0.35 * SR)], 4), 2500)
    return fade(x, 0.001, 0.05) * db(g)

def stereo(layers, n_s):  # layers: (mono, pan -1 left .. 1 right); constant-power pan; one gain to page level
    n = int(n_s * SR); L = np.zeros(n); Rr = np.zeros(n); m = np.zeros(n)
    for x, p in layers:
        x = np.pad(x, (0, max(0, n - len(x))))[:n]; a = (p + 1) * np.pi / 4
        L += x * np.cos(a); Rr += x * np.sin(a); m += x * 0.7071
    st = np.stack([hp(L, 30), hp(Rr, 30)], 1); mid = st.mean(1); blk = 2048
    e = np.array([np.sqrt((mid[i:i + blk] ** 2).mean()) for i in range(0, len(mid) - blk, blk)])
    st *= db(-20) / np.sqrt((e[e > e.max() * db(-30)] ** 2).mean())        # gated RMS -20 dBFS on the mid, like page_level
    pk_ = np.abs(st).max()
    if pk_ > db(-1): st = db(-1) * np.tanh(st / db(-1))
    return st

def d1_snatch():  # 10 s: a raid from a new side (left), small and fast; bars grabbed off the shelf; the trail clinks into the smoke
    n = 10.0; side = mix(n); centre = mix(n)
    warn = R.raid_warning()[int(4.0 * SR): int(8.6 * SR)]                    # the usual raid warning: dust, lanterns, the Blow-by bank
    put(side, fade(warn, 0.3, 0.8), 0.0, -2)
    put(side, R.scurry(2.5, rate=10) + lantern(2.5, -12), 3.2, 0)           # Siphons pouring in: small and fast, no Knocker step
    for k in range(4): put(centre, clink("bar", -6 - 2 * k), 5.2 + 0.18 * k)  # bars snatched off the shelf
    put(centre, fade(hp(seg("fs675728", 3.4, 0.6), 700), 0.01, 0.3) * db(4), 5.3, -8)  # the sack swish
    run = R.scurry(2.0, rate=9); run *= np.linspace(1, 0.2, len(run)); put(side, lp(run, 2500), 5.6, -4)  # it runs for the smoke
    put(side, lp(wind(n, 3), 1500) * np.linspace(0.2, 0.6, int(n * SR)), 0, -22)
    trail = mix(n)
    for k, (tt, d) in enumerate([(7.4, 0.35), (8.3, 0.55), (9.1, 0.75)]): put(trail, far(clink("bar", -4), d), tt)  # the trail: follow by ear
    return stereo([(verb(side, 1.6, 0.22), -0.85), (verb(centre, 0.8, 0.12), 0.0), (verb(trail, 2.0, 0.3), -0.55)], n + 1.5)

def engine_idle(n_s, sag_at, sag_s, back_at=None):  # a running idle bed that sags (cools faster) and lifts a little back
    x = S.loop(lp(seg("bigblock", 2.0, 8.0), 1200), n_s); t = np.arange(len(x)) / SR
    s = np.clip((t - sag_at) / sag_s, 0, 1)
    if back_at is not None: s *= 1 - 0.5 * np.clip((t - back_at) / 2.0, 0, 1)
    out = np.zeros_like(x); blk = 2048                                         # pitch and brightness fall as it sags (block-wise)
    for i in range(0, len(x), blk):
        sg = s[i]; seg_ = x[i:i + blk] * (1 - 0.45 * sg); out[i:i + blk] = seg_
    lo = lp(out, 450); return out * (1 - s * 0.6) + lo * (s * 0.6)

def d1_cold_snap():  # 16 s, condensed: the snap bites (wind rises, frost creaks, the idle sags), two ships fight it, the cold lets go
    n = 16.0; y = mix(n); t = np.arange(int(n * SR)) / SR
    put(y, engine_idle(n, 1.5, 3.0, back_at=12.5), 0, -10)
    gust = lp(wind(n, 17), 2200) * (np.clip((t - 0.8) / 2.2, 0, 1) * np.clip((14.5 - t) / 1.5, 0, 1) * (0.7 + 0.3 * np.sin(2 * np.pi * t / 5.3) ** 2))
    put(y, gust, 0, 0)                                                        # the night bites: wind rises from nothing
    put(y, S.frost_ticks(n, 2.5, -24, 1800) * np.clip((t - 1.5) / 2.0, 0, 1) * np.clip((13.5 - t) / 1.0, 0, 1), 0)  # frost creaks across the edge
    ig = load_wav(IGNITE); ch = fade(lp(ig[: int(0.9 * SR)], 900), 0.01, 0.35)  # each ship: one warm low chuff (our eng_ignite_rumble, cut short)
    for tt in (6.5, 10.0): put(y, sat(ch * 1.6, 1.3), tt, 0)
    put(y, S.frost_ticks(0.3, 6, -18, 2500), 15.0)                            # one last tick: the cold lets go, no fanfare
    return verb(y, 1.6, 0.2)

def d1_hauler():  # 14 s: a metal groan from the right, out in the smoke; the compass ping; out past the edge, hand pickups; walk back
    n = 14.0; right = mix(n); centre = mix(n); t = np.arange(int(n * SR)) / SR
    groan = fade(lp(pitch(seg("fs675486", 10.0, 1.6), -2), 2000), 0.15, 0.5)  # a broken haul settling: iron, not a creature
    put(right, far(groan, 0.45), 0.3, 6)
    put(centre, ping(-4), 2.2); put(right, ping(-10), 2.2)                    # the spill compass ping (synth)
    out_ = np.clip((t - 3.5) / 1.5, 0, 1) * np.clip((12.8 - t) / 1.2, 0, 1)   # walking out past the warm edge: the wind is louder there
    put(centre, lp(wind(n, 29), 2000) * (0.15 + 0.85 * out_), 0, -4)
    put(centre, S.frost_ticks(n, 1.0, -26, 2000) * out_, 0)
    kinds = ["gear", "bar", "gear", "bar", "bar", "gear", "bar", "gear_last"]
    for k, kd in enumerate(kinds): put(centre, clink(kd, -4 if kd != "bar" else -2), 5.4 + 0.75 * k + 0.1 * rng.random())  # hand pickups
    return stereo([(verb(right, 2.2, 0.3), 0.75), (verb(centre, 1.2, 0.15), 0.0)], n + 1.0)

def d1_ping():  # the compass ping on its own, twice
    y = mix(2.0); put(y, ping(), 0.05); put(y, ping(-3), 1.05); return verb(y, 1.0, 0.15)

def d1_ping_dark(take):  # the round 2 ping on its own, twice (same layout as d1_ping)
    y = mix(2.0); put(y, ping_dark(take), 0.05); put(y, ping_dark(take, -3), 1.05); return verb(y, 1.0, 0.15)

CLIPS = [("d1_1_snatch", d1_snatch), ("d1_2_cold_snap", d1_cold_snap), ("d1_3_spilled_hauler", d1_hauler), ("d1_4_compass_ping", d1_ping),
         ("d1_4_compass_ping_r2_A", lambda: d1_ping_dark("A")), ("d1_4_compass_ping_r2_B", lambda: d1_ping_dark("B"))]

def write_st(path, x):
    if x.ndim == 1: x = np.stack([x, x], 1)
    y = np.clip(np.round(x * 32767), -32767, 32767).astype(np.int16)
    w = wave.open(path, "wb"); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes(y.tobytes()); w.close()
    print(f"{os.path.basename(path):28s} {len(x)/SR:5.2f} s  peak {20*np.log10(np.abs(x).max()+1e-12):5.1f} dBFS")

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True); only = sys.argv[3:]
    for name, fn in CLIPS:
        if only and name not in only: continue
        y = fn()
        if y.ndim == 1: y = page_level(hp(y, 30))
        write_st(os.path.join(out, name + ".wav"), y)
